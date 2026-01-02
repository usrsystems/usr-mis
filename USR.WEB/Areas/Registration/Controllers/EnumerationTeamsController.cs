using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static USR.Web.Controllers.DataController;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class EnumerationTeamsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;
        private readonly IDBService _dbService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly IQRCodeGenerationService _qrService;
        private readonly ISelectHelperService _selectHelper;

        public EnumerationTeamsController(ApplicationDbContext context, IGenericService genericService, ISelectHelperService selectHelperService,
            IDBService dbService, EnumeratorService enumeratorService, IEmailService emailService, IConfiguration config, IQRCodeGenerationService qrService,
            ISelectHelperService selectHelper)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _config = config;
            _qrService = qrService;
            _selectHelper = selectHelper;
            _dbService = dbService;
        }

        // GET: Registration/EnumerationTeams
        [Permission("ENUMERATION TEAMS:VIEW")]
        [HttpGet]
        public async Task<IActionResult> Index(AllTeamViewModel vm)
        {

            Expression<Func<EnumerationTeamsView, bool>> filter = x => true;

            int page = vm.Page ?? 1;
            int pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(pageSize);
            var accessLevel = User.GetAccessLevelId();

            ViewData["UserAccessLevel"] = accessLevel;

            if (accessLevel.Equals("S"))
            {
                filter = filter.And(i => i.StateId == User.GetStateId());
            }
            var userPartnerId = User.GetPartnerId();
            if (userPartnerId != null)
                filter = filter.And(i => i.PartnerId == userPartnerId);
            else if (vm.PartnerId != null)
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            if (!String.IsNullOrEmpty(vm.TeamName))
                filter = filter.And(i => i.TeamName.Contains(vm.TeamName));
            if (!String.IsNullOrEmpty(vm.MemberName))
                filter = filter.And(i => i.EnumeratorNames.Contains(vm.MemberName) || i.SupervisorNames.Contains(vm.MemberName) || i.OutreachOfficerNames.Contains(vm.MemberName));

            vm.EnumerationTeamsView = await _context.EnumerationTeamsView
                .Where(filter)
                .OrderBy(t => t.TeamId)
                .ToPagedListAsync(page, pageSize);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Where(i => i.PartnerType.Code == "QUALITYASSURANCE" || i.PartnerType.Code == "DATACOLLECTION")
                .Select(i => new { i.Id, i.PartnerName })
                .ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            return View(vm);
        }



        // GET: Registration/EnumerationTeams
        [Permission("ENUMERATION TEAMS:VIEW")]
        public async Task<IActionResult> IndexV1(AllTeamViewModel vm)
        {

            Expression<Func<EnumerationTeam, bool>> filter = x => true;

            int page = vm.Page ?? 1;
            int pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(pageSize);
            var accessLevel = User.GetAccessLevelId();

            ViewData["UserAccessLevel"] = accessLevel;

            if (accessLevel.Equals("S"))
            {
                filter = filter.And(i => i.Id == User.GetStateId());
            }
            var userPartnerId = User.GetPartnerId();
            if (userPartnerId != null)
                filter = filter.And(i => i.PartnerId == userPartnerId);

            var memberActiveStatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active").Select(i => i.Id).FirstOrDefaultAsync();
            // Fetch the data with pagination
            var teamData = await _context.EnumerationTeams
                .Where(filter)
                .Select(team => new AllTeamViewModel
                {
                    TeamId = team.Id,
                    TeamName = team.TeamName,
                    PartnerName = team.Partner.PartnerName, 

                    SupervisorNames = team.Members
                        .Where(member =>
                            member.StatusId == memberActiveStatusId &&
                            member.Enumerator != null &&
                            member.Enumerator.Role.Name == "Supervisor")
                        .Select(member =>
                            $"{member.Enumerator.FirstName} {member.Enumerator.MiddleName} {member.Enumerator.LastName}".Trim())
                        .ToList(),

                    EnumeratorNames = team.Members
                        .Where(member =>
                            member.StatusId == memberActiveStatusId &&
                            member.Enumerator != null &&
                            member.Enumerator.Role.Name == "Enumerator")
                        .Select(member =>
                            $"{member.Enumerator.FirstName} {member.Enumerator.MiddleName} {member.Enumerator.LastName}".Trim())
                        .ToList(),

                    // 2. Outreach Officers (Link via ApplicationUser table)
                    // Check that the Enumerator link is null (since they are NOT Enumerators/Supervisors) 
                    // AND that the ApplicationUser link exists.
                    OutreachOfficerNames = team.Members
                        .Where(member =>
                            member.StatusId == memberActiveStatusId &&
                            member.Enumerator == null && // Must NOT be linked to an Enumerator/Supervisor
                            member.ApplicationUser != null)
                        .Select(member =>
                            $"{member.ApplicationUser.FirstName} {member.ApplicationUser.MiddleName} {member.ApplicationUser.LastName}".Trim())
                        .ToList()
                })
                .OrderBy(t => t.TeamId)
                .ToPagedListAsync(page, pageSize);

            // Return the data in your view model
            return View(teamData);
        }




        [Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        public async Task<IActionResult> AddNewMember(int id)
        {
            ViewBag.Title = "Create an Enumerator / Supervisor";
            HttpContext.Session.SetInt32("TeamId", id);

            var accessLevel = User.GetAccessLevelId();
            Expression<Func<State, bool>> filter = x => true;

            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                filter = filter.And(i => i.Id == User.GetStateId());
            }
            ViewData["UserTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "USERTYPES" && (i.Code == "Enumerators" || i.Code == "Supervisors")), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.Where(filter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            //ViewData = await _selectHelper.setServiceProviders(ViewData, null);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();

        }


        [HttpPost]
        [Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        public async Task<IActionResult> AddNewMember(int id, TeamRegisterEnumeratorViewModel vm)
        {

            if (ModelState.IsValid)
            {
                bool hasError = false;

                if (await _context.SelfRegisteredEnumerators.AnyAsync(i => i.IdNumber == vm.IdNumber))
                {
                    TempData["MESSAGE"] = "The ID number provided already exists with another Enumerator/Supervisor";
                    hasError = true;
                }
                if (await _dbService.EmailExistsInDB(vm.Email))
                {
                    TempData["MESSAGE"] = "Duplicate Email, Email address already registered";
                    hasError = true;
                }
                if (await _dbService.PhoneNumberExistsInDb(vm.PhoneNumber))
                {
                    TempData["MESSAGE"] = "Duplicate Phone Number, Phone number already registered";
                    hasError = true;
                }
                var pendingStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Pending")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();

                var partnerId = await _context.EnumerationTeams
                    .Where(et => et.Id == id)
                    .Select(et => et.PartnerId)
                    .FirstOrDefaultAsync();

                var districtId = await _context.EnumerationTeams
                    .Where(et => et.Id == id)
                    .Join(_context.Partners,
                        et => et.PartnerId,
                        p => p.Id,
                        (et, p) => p.DistrictId)
                    .FirstOrDefaultAsync();

                if (hasError == false)
                {
                    var enumerator = new SelfRegisteredEnumerator
                    {
                        StatusId = pendingStatusId
                    };
                    new MapperConfiguration(cfg => { cfg.CreateMap<TeamRegisterEnumeratorViewModel, SelfRegisteredEnumerator>(); }).CreateMapper().Map(vm, enumerator);
                    enumerator.Username = _enumeratorService.GeneratePin(6);
                    enumerator.Email = vm.Email;
                    enumerator.DistrictId = districtId;
                    enumerator.PartnerId = partnerId;
                    enumerator.Id = 0;
                    await _genericService.AddAsync(enumerator);
                    await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserEmail>
                    {

                        Email = new SelfRegisterUserEmail
                        {
                            FirstName = vm.FirstName,
                            Title = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value}",
                            PortalLink = _config["HostingSettings:SystemLink"]!,
                            PortalName = _config["HostingSettings:SystemName"]!,
                            Email = vm.Email,
                            FullName = vm.FullName,
                            QrCodeContentId = "image-code",
                            PhoneNumber = vm.PhoneNumber
                        },
                        To = vm.Email,
                        Subject = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value} ",
                        FirstName = vm.FirstName,
                        QRCode = await _qrService.GenerateQRCode(enumerator.Username),
                    });


                    var SelfId = await _context.SelfRegisteredEnumerators
                        .Where(e => e.Email == vm.Email)
                        .Select(e => e.Id)
                        .FirstOrDefaultAsync();

                    //Approve the account here.
                    var latestEndDate = await _context.RegistrationPlans
                        .Where(rp => rp.StatusId == 3)
                        .OrderByDescending(rp => rp.EndDate)
                        .Select(rp => rp.EndDate)
                        .FirstOrDefaultAsync();

                    var approvedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Approved")
                    .Select(i => i.Id)
                    .SingleOrDefaultAsync();

                    string ApprovalNotes = "System Approval";
                    var password = _enumeratorService.GeneratePin(4);
                    var passwordHash = EasyMD5.Hash(password);
                    var successAddingEnumerator = await _genericService.QuerySingleOrDefaultAsync<IdName>("ApproveSelfRegisteredDCTUser", new
                    {
                        UserId = User.GetUserId(),
                        StatusId = approvedStatusId,
                        Id = SelfId,
                        Notes = ApprovalNotes,
                        Password = password,
                        PasswordHash = passwordHash,
                        ExpiryDate = latestEndDate
                    });

                    if (successAddingEnumerator.Code == 200)
                    {
                        if (successAddingEnumerator.Data.Name == "Approved")
                        {
                            await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserApprovalEmail>
                            {
                                Email = new SelfRegisterUserApprovalEmail
                                {
                                    FirstName = vm.FirstName,
                                    Title = $"Account Approved successfully {_config.GetSection("HostingSettings:SystemName").Value}",
                                    PortalLink = _config["HostingSettings:SystemLink"]!,
                                    PortalName = _config["HostingSettings:SystemName"]!,
                                    Email = vm.Email,
                                    FullName = vm.FullName,
                                    PhoneNumber = vm.PhoneNumber,
                                    Approval = "Approved",
                                    QrCodeContentId = "image-code",
                                    Notes = ApprovalNotes,
                                    Password = password,
                                    UserName = successAddingEnumerator.Data.Id.ToString()
                                },
                                To = vm.Email,
                                Subject = $"Account Approved successfully {_config.GetSection("HostingSettings:SystemName").Value} ",
                                FirstName = vm.FirstName,
                                QRCode = await _qrService.GenerateQRCode(successAddingEnumerator.Data.Id.ToString())
                            });
                        }
                        else
                        {
                            await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserApprovalEmail>
                            {
                                Email = new SelfRegisterUserApprovalEmail
                                {
                                    FirstName = vm.FirstName,
                                    Title = $"Your Account Rejected {_config.GetSection("HostingSettings:SystemName").Value}",
                                    PortalLink = _config["HostingSettings:SystemLink"]!,
                                    PortalName = _config["HostingSettings:SystemName"]!,
                                    Email = vm.Email,
                                    FullName = vm.FullName,
                                    PhoneNumber = vm.PhoneNumber,
                                    Approval = "Rejected",
                                    Notes = ApprovalNotes,
                                    Password = password,
                                    QrCodeContentId = "image-code",
                                    UserName = successAddingEnumerator.Data.Id.ToString()
                                },
                                To = vm.Email,
                                Subject = $"Account Rejected {_config.GetSection("HostingSettings:SystemName").Value} ",
                                FirstName = vm.FirstName,
                                QRCode = await _qrService.GenerateQRCode(successAddingEnumerator.Data.Id.ToString())
                            });
                        }
                        TempData["Message"] = "Account created and approved successfully. An email has been sent to the enumerator/supervisor";
                    }
                    else
                    {
                        TempData["Error"] = successAddingEnumerator.Msg;
                    }
                    return RedirectToAction("AddMembers", "EnumerationTeams", new { id = id });


                }
                else
                {
                    TempData["Error"] = "Error Updating/Approving Enumerator";
                    return RedirectToAction("AddMembers", "EnumerationTeams", new { id = id });
                }
            }
            else
            {
                TempData["Error"] = "Error Updating/Approving Enumerator";
                return RedirectToAction("AddMembers", "EnumerationTeams", new { id = id });
            }
        }

        // POST: Registration/EnumerationTeams
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Permission("ENUMERATION TEAMS:VIEW")]
        //public async Task<IActionResult> Index(EnumerationTeamsListAdminVm vm)
        //{
        //    Expression<Func<EnumerationTeam, bool>> filter = x => true;
        //    var userPartnerId = User.GetPartnerId();
        //    if (userPartnerId != null)
        //        filter = filter.And(i => i.PartnerId == userPartnerId);
        //    if (!String.IsNullOrEmpty(vm.TeamName))
        //        filter = filter.And(i => i.TeamName.Contains(vm.TeamName));
        //    if (vm.PartnerId != null)
        //        filter = filter.And(i => i.PartnerId == vm.PartnerId);
        //    int page = vm.Page ?? 1;
        //    int pageSize = vm.PageSize ?? 20;
        //    ViewBag.PageSize = this.GetPager(vm.PageSize);
        //    vm.Teams = await _context.EnumerationTeams
        //        .Include(e => e.CreatedBy)
        //        .Include(e => e.ModifiedBy)
        //        .Include(e => e.Partner)
        //        .OrderByDescending(i => i.Id)
        //        .Where(filter)
        //        .ToPagedListAsync(page, pageSize);
        //    ViewData = await _selectHelperService.setPartners(ViewData, vm.PartnerId);
        //    return View(vm);
        //}

        // GET: Registration/EnumerationTeams/Details/5
        [Permission("ENUMERATION TEAMS:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerationTeam = await _context.EnumerationTeams
                .Include(e => e.CreatedBy)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Partner)
                .Include(e => e.EnumerationTeamAreas.Where(eta => eta.Status.Code == "Assigned")).ThenInclude(eta => eta.EnumerationArea)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumerationTeam == null)
            {
                return NotFound();
            }

            return View(enumerationTeam);
        }

        // GET: Registration/EnumerationTeams/Create
        [Permission("ENUMERATION TEAMS:ENTRY")]
        [HttpGet]
        public async Task<IActionResult> Create(int? PartnerId, string TeamName)
        {
            var userPartnerId = User.GetPartnerId();
            if (userPartnerId != null) PartnerId = userPartnerId;
            var vm = new AddEnumerationTeamMembersWithOutreachViewModel
            {
                TeamName = TeamName,
                PartnerId = PartnerId
            };
            if (PartnerId != null)
            {
                vm.PartnerId = PartnerId;
                vm.DCTUsers = await _context.UnassignedDCTUsersView.Where(i => i.PartnerId == PartnerId).ToListAsync();
            }

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                 .Include(x => x.PartnerType)
                 .Include(x => x.Status)
                 .Where(i => i.Status.Code == "Approved")
                 .Where(x => x.Id == userPartnerId || userPartnerId == null)
                 .ToListAsync(), "Id", "PartnerName", PartnerId);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:ENTRY")]
        public async Task<IActionResult> Create(AddEnumerationTeamMembersWithOutreachViewModel vm)
        {
            var userPartnerId = User.GetPartnerId();
            if (userPartnerId != null) vm.PartnerId = userPartnerId;

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                 .Include(x => x.PartnerType)
                 .Include(x => x.Status)
                 .Where(i => i.Status.Code == "Approved")
                 .Where(x => x.Id == userPartnerId || userPartnerId == null)
                 .ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            vm.DCTUsers = await _context.UnassignedDCTUsersView.Where(i => i.PartnerId == vm.PartnerId).ToListAsync();

            if (ModelState.IsValid)
            {
                var existingTeam = await _context.EnumerationTeams
                    .FirstOrDefaultAsync(t => t.TeamName == vm.TeamName && t.PartnerId == vm.PartnerId);

                int lastInsertedId;

                if (existingTeam == null)
                {
                    try
                    {
                        var enumeratorsToAdd = await _context.UnassignedDCTUsersView
                            .Where(i => i.PartnerId == vm.PartnerId && vm.SelectedEnumeratorIds.Contains((int)i.EnumeratorId))
                            .Where(i => i.RoleName != "Outreach Officer")
                            .ToListAsync();
                        var outreachOfficersToAdd = await _context.UnassignedDCTUsersView
                            .Where(i => i.PartnerId == vm.PartnerId && vm.SelectedOutreachOfficerIds.Contains(i.UserId))
                            .Where(i => i.RoleName == "Outreach Officer")
                            .ToListAsync();
                        var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS" || i.key == "TEAMS.MAX.OUTREACH.OFFICERS").ToListAsync();
                        int maxSupervisors, maxEnumerators, maxOutreachOfficers;
                        try
                        {
                            maxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                            maxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                            maxOutreachOfficers = maxSettings.Where(i => i.key == "TEAMS.MAX.OUTREACH.OFFICERS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                        }
                        catch
                        {
                            TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
                            return View(vm);
                        }

                        var team = new EnumerationTeam
                        {
                            CreatedById = User.GetUserId(),
                            CreatedOn = DateTime.Now,
                            TeamName = vm.TeamName,
                            PartnerId = (int) vm.PartnerId
                        };

                        if (enumeratorsToAdd.Where(i => i.RoleName == "Supervisor").Count() != maxSupervisors)
                        {
                            TempData["Error"] = $"Number of supervisors in a team must be {maxSupervisors}";
                            return View(vm);
                        }

                        if (enumeratorsToAdd.Where(i => i.RoleName == "Enumerator").Count() != maxEnumerators)
                        {
                            TempData["Error"] = $"Number of enumerators in a team must be {maxEnumerators}";
                            return View(vm);
                        }
                        if (outreachOfficersToAdd.Count() != maxOutreachOfficers)
                        {
                            TempData["Error"] = $"Number of Outreach Officers in the team must be {maxOutreachOfficers}";
                            return View(vm);
                        }

                        var activeStatusId = await _context.SystemCodeDetailView
                            .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active")
                            .Select(i => i.Id)
                            .FirstOrDefaultAsync();

                        await _genericService.AddAsync(team);
                        lastInsertedId = team.Id;
                        var teamMembers = new List<EnumerationTeamMember>();
                        foreach (var enumerator in enumeratorsToAdd)
                        {
                            if (enumerator.RoleName == "Enumerator" || enumerator.RoleName == "Supervisor")
                            {
                                var member = new EnumerationTeamMember
                                {
                                    EnumeratorId = (int)enumerator.EnumeratorId,
                                    TeamId = lastInsertedId,
                                    StatusId = activeStatusId,
                                    CreatedById = User.GetUserId(),
                                    CreatedOn = DateTime.Now
                                };
                                teamMembers.Add(member);
                            }
                        }
                        foreach (var officer in outreachOfficersToAdd)
                        {
                            teamMembers.Add(new EnumerationTeamMember
                            {
                                TeamId = team.Id,
                                ApplicationUserId = officer.UserId,
                                StatusId = activeStatusId,
                                CreatedById = User.GetUserId(),
                                CreatedOn = DateTime.Now
                            });
                        }
                        await _genericService.AddRangeAsync(teamMembers);

                        TempData["Message"] = "Team Created and members added successfully.";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "An error occurred while adding team members. Please try again.";
                        return View(vm);

                    }
                }
                else
                {
                    TempData["Error"] = "Team Name already exists. Please try again name.";

                    return View(vm);
                }
            }
            else
            {
                return View(vm);
            }

        }

        // GET: Registration/EnumerationTeams/Edit/5
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerationTeam = await _context.EnumerationTeams.FindAsync(id);
            if (enumerationTeam == null)
            {
                return NotFound();
            }
            return View(new EditEnumerationTeamViewModel { TeamName = enumerationTeam.TeamName });
        }

        // POST: Registration/EnumerationTeams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, EditEnumerationTeamViewModel vm)
        {
            var team = await _context.EnumerationTeams.FindAsync(id);
            if (team == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                team.TeamName = vm.TeamName;
                await _genericService.UpdateAsync(team);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // GET: Registration/EnumerationTeams/AddMembers/1
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        [HttpGet]
        public async Task<IActionResult> AddMembers(int? id, AddEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, vm.RoleId);
            Expression<Func<Enumerator, bool>> filter = i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id);
            if (!String.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.RoleId == vm.RoleId);
            if (!String.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
            if (!String.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            if (!String.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);
            if (!String.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Email == vm.Email);
            return View(new AddEnumerationTeamMembersViewModel
            {
                Team = team,
                Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize)
            });
        }



        // GET: Registration/EnumerationTeams/AddMembers/1
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AddTeamMembers(int? id)
        {

            if (id == null) return NotFound();

            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();


            if (team == null) return NotFound();

            var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);


            var pageSize = 10;
            var page = 1;
            ViewBag.PageSize = this.GetPager(pageSize);


            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.Status.Code == "Approved")
                .ToListAsync(), "Id", "PartnerName");

            return View(new AddEnumerationTeamAndMembersViewModel
            {
                Team = team,
                Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                    .ToPagedListAsync(page, pageSize)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AddMembers(int id, AddEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Enumerator)
                .ThenInclude(i => i.UserType)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            vm.Team = team;
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, vm.RoleId);
            var memberEnumeratorIds = team.Members.Select(i => i.EnumeratorId).ToList();
            Expression<Func<Enumerator, bool>> filter = i => i.PartnerId == team.PartnerId && !memberEnumeratorIds.Contains(i.Id);
            if (!String.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.RoleId == vm.RoleId);
            if (!String.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
            if (!String.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            if (!String.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);
            if (!String.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Email == vm.Email);
            vm.Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize);
            //if (ModelState.IsValid)
            try
            {

                vm.SelectedRecordIds = vm.SelectedRecordIds
                    .Where(i => !memberEnumeratorIds.Contains(i))
                    .Distinct()
                    .ToList();

                var enumeratorsToAdd = await _context.Enumerators
                    .Include(i => i.UserType)
                    .Include(i => i.TeamMembership.Where(m => m.Status.Code != "Removed"))
                    .Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToListAsync();

                if (enumeratorsToAdd.Any(i => i.PartnerId != team.PartnerId))
                {
                    TempData["Error"] = "Enumerators/supervisors cannot be added to teams of a different partner";
                    return View(vm);
                }
                var alreadyAssigned = enumeratorsToAdd.Count(i => i.TeamMembership.Any());
                if (alreadyAssigned > 0)
                {
                    TempData["Error"] = $"{alreadyAssigned} enumerators/supervisors are already assigned to other teams";
                    return View(vm);
                }
                var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
                int maxSupervisors, maxEnumerators;
                try
                {
                    maxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                    maxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                }
                catch
                {
                    TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
                    return View(vm);
                }


                int newSupervisors = enumeratorsToAdd.Count(i => i.UserType?.Code == "Supervisor");
                int existingSupervisors = team.Members.Count(i => i.Enumerator?.UserType?.Code == "Supervisor");

                if ((newSupervisors + existingSupervisors) > maxSupervisors)
                {
                    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                    return View(vm);
                }

                int newEnumerators = enumeratorsToAdd.Count(i => i.UserType?.Code == "Enumerator");
                int existingEnumerators = team.Members.Count(i => i.Enumerator?.UserType?.Code == "Enumerator");

                if ((newEnumerators + existingEnumerators) > maxEnumerators)
                {
                    TempData["Error"] = $"Number of enumerators in a team cannot exceed {maxEnumerators}";
                    return View(vm);
                }

                //if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisor") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisor")) > maxSupervisors)
                //{
                //    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                //    return View(vm);
                //}

                //if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerator") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerator")) > maxEnumerators)
                //{
                //    TempData["Error"] = $"Number of enumerators in a team cannot exceed {maxEnumerators}";
                //    return View(vm);
                //}

                var activeStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();

                var teamMembers = new List<EnumerationTeamMember>();
                foreach (var enumeratorId in vm.SelectedRecordIds)
                {
                    var member = new EnumerationTeamMember
                    {
                        EnumeratorId = enumeratorId,
                        TeamId = team.Id,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    };
                    teamMembers.Add(member);
                }
                await _genericService.AddRangeAsync(teamMembers);
                TempData["Message"] = "Team members added successfully.";

                return RedirectToAction(nameof(Members), new { id = team.Id });

            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while adding team members. Please try again.";

                return RedirectToAction(nameof(Members), new { id = team.Id });
            }

        }

        // GET: Registration/EnumerationTeams/Members
        public async Task<IActionResult> Members(int? id)
        {
            if (id == null) return NotFound();

            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.Enumerator)
                    .ThenInclude(i => i.Role)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.Status)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.ApplicationUser.Role)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            HttpContext.Session.SetInt32("MembersParterId", team.PartnerId);

            return View(new RemoveEnumerationTeamMembersViewModel
            {
                Team = team
            });
        }

        [HttpPost]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> RemoveMembers(int? id, RemoveEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Enumerator)
                .ThenInclude(i => i.Role)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Status)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            vm.Team = team;
            if (ModelState.IsValid)
            {
                var removedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Removed")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                var teamMembersToRemove = team.Members.Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToList();
                foreach (var member in teamMembersToRemove)
                {
                    member.StatusId = removedStatusId;
                    member.ModifiedById = User.GetUserId();
                    member.ModifiedOn = DateTime.Now;
                }
                _context.UpdateRange(teamMembersToRemove);
                await _context.SaveChangesAsync();
                await _context.ThirdPartySampleDetails // Unassign households
                    .Where(i => teamMembersToRemove.Select(t => t.Id).ToList().Contains((int)i.EnumerationTeamMemberId))
                    .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.EnumerationTeamMemberId, (int?) null));
                TempData["Message"] = "Team members removed successfully.";
                return RedirectToAction(nameof(Members), new { id = team.Id });
            }
            return View("Members", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> EditMemberStatus(int? id, RemoveEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var member = await _context.EnumerationTeamMembers.Include(i => i.EnumeratorId).FirstOrDefaultAsync(i => i.Id == id);
            if (member == null) return NotFound();
            if (vm.IsActive != null)
            {
                var activestatus = await _context.SystemCodeDetailView .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active").FirstOrDefaultAsync();
                member.StatusId = activestatus.Id;
                await _genericService.UpdateAsync(member);
                TempData["Success"] = "Member Status updated successfully";
            }
            return RedirectToAction(nameof(Members), new { id = member.TeamId });
        }

        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> PastMembers(int? id, PastEnumerationTeamMembersVm vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            vm.Team = team;
            Expression<Func<EnumerationTeamMember, bool>> filter = i => i.TeamId == id && i.Status.Code == "Removed";
            if (!String.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Enumerator.FirstName.Contains(vm.Name) || i.Enumerator.MiddleName.Contains(vm.Name) || i.Enumerator.LastName.Contains(vm.Name));
            if (!String.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Enumerator.Username.Contains(vm.Username));
            if (!String.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber.Contains(vm.PhoneNumber));
            if (!String.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Enumerator.Email.Contains(vm.Email));
            if (vm.StartDate != null)
                filter = filter.And(i => i.CreatedOn >= vm.StartDate);
            if (vm.EndDate != null)
                filter = filter.And(i => i.ModifiedOn <= vm.EndDate);
            if (!String.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.Enumerator.RoleId == vm.RoleId);

            vm.PastMembers = await _context.EnumerationTeamMembers
                .Include(i => i.Enumerator)
                .ThenInclude(i => i.Role)
                .Where(filter)
                .OrderByDescending(i => i.ModifiedOn)
                .ToPagedListAsync(page, pageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, vm.RoleId);
            return View(vm);
        }

        [Permission("OUTREACH OFFICERS:VIEW")]
        public async Task<IActionResult> OutreachOfficers(PagerFields vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            return View(await _context.Users
                .Include(i => i.District)
                .Include(i => i.PartnerUsers).ThenInclude(i => i.Partner)
                .Where(i => i.Role.Name == "Outreach Officer")
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize));
        }

        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AssignOutreachOfficers(int id)
        {
            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();

            var assignedOfficers = _context.EnumerationTeamMembers.Where(i => i.Status.Code != "Removed").Select(i => i.ApplicationUserId);
            var partnerUsers = _context.PartnerUsers.Where(i => i.PartnerId == team.PartnerId).Select(i => i.UserId);
            ViewBag.PageSize = this.GetPager(10);

            return View(new AssignOutreachOfficers
            {
                EnumerationTeam = team,
                OutreachOfficers = await _context.Users
                    .Include(i => i.District)
                    .Where(i => i.Role.Name == "Outreach Officer" && !assignedOfficers.Contains(i.Id) && partnerUsers.Contains(i.Id))
                    .OrderBy(i => i.FirstName)
                    .ToPagedListAsync(1, 10)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AssignOutreachOfficers(int id, AssignOutreachOfficers vm)
        {
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed" && m.ApplicationUser.Role.Name == "Outreach Officer"))
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            vm.EnumerationTeam = team;
            var assignedOfficers = _context.EnumerationTeamMembers.Where(i => i.Status.Code != "Removed").Select(i => i.ApplicationUserId);
            var partnerUsers = _context.PartnerUsers.Where(i => i.PartnerId == team.PartnerId).Select(i => i.UserId);

            var officerIdsToAdd = await _context.Users
                .Where(i => i.Role.Name == "Outreach Officer" && !assignedOfficers.Contains(i.Id) && vm.SelectedRecordIds.Contains(i.Id) && partnerUsers.Contains(i.Id))
                .Select(i => i.Id)
                .ToListAsync();
            if (officerIdsToAdd.Count == 0)
                ModelState.AddModelError("", "No unassigned outreach officers selected to add.");
            else
            {
                int maxOfficers;
                try
                {
                    maxOfficers = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAX.OUTREACH.OFFICERS").Select(i => int.Parse(i.Value)).FirstOrDefaultAsync();
                }
                catch
                {
                    TempData["Error"] = "Maximum number of outreach officers setting not correctly set. Please contact the administrator";
                    return View(vm);
                }

                if (team.Members.Count + officerIdsToAdd.Count > maxOfficers)
                {
                    ModelState.AddModelError("", $"Number of outreach officers in a team cannot exceed {maxOfficers}");
                }
            }
            if (ModelState.IsValid)
            {
                var activeStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active")
                    .Select(i => i.Id).FirstOrDefaultAsync();
                var officersToAdd = new List<EnumerationTeamMember>();
                foreach (var officerId in vm.SelectedRecordIds)
                {
                    officersToAdd.Add(new EnumerationTeamMember
                    {
                        TeamId = team.Id,
                        ApplicationUserId = officerId,
                        StatusId = activeStatusId
                    });
                }
                await _genericService.AddRangeAsync(officersToAdd);
                TempData["Message"] = $"{officersToAdd.Count} Outreach Officer(s) added to the enumeration team successfully.";
            }
            Expression<Func<ApplicationUser, bool>> filter = i => i.Role.Name == "Outreach Officer" && !assignedOfficers.Contains(i.Id) && partnerUsers.Contains(i.Id);
            if (!String.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name) || i.FourthName.Contains(vm.Name));
            if (!String.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.UserName.Contains(vm.Username));
            if (!String.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            if (!String.IsNullOrEmpty(vm.IdNumber))
                filter = filter.And(i => i.NationalIdNo.Contains(vm.IdNumber));
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            vm.OutreachOfficers = await _context.Users
                    .Include(i => i.District)
                    .Where(filter)
                    .OrderBy(i => i.FirstName)
                    .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        private async Task<bool> EnumerationTeamExists(int id)
        {
            return await _context.EnumerationTeams.AnyAsync(e => e.Id == id);
        }
    }
}
