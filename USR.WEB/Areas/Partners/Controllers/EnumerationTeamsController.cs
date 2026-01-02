using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.Services;

namespace USR.WEB.Areas.Partners.Controllers
{
    [Authorize]
    [Area("Partners")]
    public class EnumerationTeamsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;

        public EnumerationTeamsController(ApplicationDbContext context, IGenericService genericService, ISelectHelperService selectHelperService)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
        }

        // GET: Registration/EnumerationTeams
        public async Task<IActionResult> Index(TeamViewModel vm)
        {

            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();

            Expression<Func<EnumerationTeam, bool>> filter = i => i.PartnerId == User.GetPartnerId();
            int page = vm.Page ?? 1;
            int pageSize = vm.PageSize ?? 10;

            // Apply additional filters
            if (!string.IsNullOrEmpty(vm.TeamName))
            {
                filter = filter.And(i => i.TeamName.Contains(vm.TeamName));
            }


            var teamData = await _context.EnumerationTeams
            .Where(filter) // Apply the filter based on PartnerId and TeamName
            .Join(_context.EnumerationTeamMembers.Where(member => member.StatusId == 3394), // Filter by StatusId
                team => team.Id,
                member => member.TeamId,
                (team, member) => new { team, member })
            .GroupJoin(_context.Enumerators,
                x => x.member.EnumeratorId,
                enumerator => enumerator.Id,
                (x, enumerators) => new { x.team, x.member, enumerators })
            .SelectMany(x => x.enumerators.DefaultIfEmpty(), // Left join to handle null EnumeratorId
                (x, enumerator) => new { x.team, x.member, enumerator })
            .GroupJoin(_context.Users, // Join AspNetUsers to get names for outreach officers
                x => x.member.ApplicationUserId,
                user => user.Id,
                (x, users) => new { x.team, x.member, x.enumerator, users })
            .SelectMany(x => x.users.DefaultIfEmpty(), // Left join for outreach officer names
                (x, user) => new
                {
                    TeamId = x.team.Id,
                    TeamName = x.team.TeamName,
                    RoleName = x.enumerator != null ? x.enumerator.Role.Name : "Outreach Officer", // Determine role
                    FirstName = x.enumerator != null ? x.enumerator.FirstName : user.FirstName,
                    MiddleName = x.enumerator != null ? x.enumerator.MiddleName : user.MiddleName,
                    LastName = x.enumerator != null ? x.enumerator.LastName : user.LastName,
                    PartnerId = x.team.PartnerId // Capture PartnerId for the join
                })
            .GroupJoin(_context.Partners, // Join Partners to get PartnerName
                x => x.PartnerId,
                partner => partner.Id,
                (x, partners) => new { x, partners })
            .SelectMany(x => x.partners.DefaultIfEmpty(), // Left join for partner names
                (x, partner) => new
                {
                    x.x.TeamId,
                    x.x.TeamName,
                    x.x.RoleName,
                    x.x.FirstName,
                    x.x.MiddleName,
                    x.x.LastName,
                    PartnerName = partner != null ? partner.PartnerName : null // Get PartnerName
                })
            .GroupBy(x => new { x.TeamId, x.TeamName })
            .Select(g => new AllTeamViewModel
            {
                TeamId = g.Key.TeamId,
                TeamName = g.Key.TeamName,
                PartnerName = g.Select(x => x.PartnerName).FirstOrDefault(), // Get PartnerName from the grouped items
                SupervisorNames = g.Where(x => x.RoleName == "Supervisor")
                                   .Select(x => $"{x.FirstName} {x.MiddleName} {x.LastName}".Trim())
                                   .ToList(),
                EnumeratorNames = g.Where(x => x.RoleName == "Enumerator")
                                   .Select(x => $"{x.FirstName} {x.MiddleName} {x.LastName}".Trim())
                                   .ToList(),
                OutreachOfficerNames = g.Where(x => x.RoleName == "Outreach Officer")
                                         .Select(x => $"{x.FirstName} {x.MiddleName} {x.LastName}".Trim())
                                         .ToList()
            })
            .OrderBy(t => t.TeamId) // Ensure ordering for pagination
            .ToPagedListAsync(page, pageSize); // Execute and paginate

            // Return the data in your view model
            return View(teamData);
            // Don't forget to execute the query


        }

        // GET: Registration/EnumerationTeams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)  return NotFound();
            var enumerationTeam = await _context.EnumerationTeams
                .Include(e => e.CreatedBy)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Partner)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumerationTeam == null) return NotFound();
            else if (enumerationTeam.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to view this enumeration team.";
                return RedirectToAction(nameof(Index));
            }
            return View(enumerationTeam);
        }

        

        //[Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> Create(AddEnumerationTeamAndMembersandOutreachViewModel vm)
        {
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();

            var team = await _context.EnumerationTeams
                .Where(i => i.PartnerId == partnerId)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);

            vm.PageSize ??= 10;
            vm.Page ??= 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.Status.Code == "Approved")
                .ToListAsync(), "Id", "PartnerName");

            return View(new AddEnumerationTeamAndMembersandOutreachViewModel
            {
                Team = team,
                Enumerators = await _context.EnumerationTeamUsersView
                    .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                    .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value)
            });
        }


        public async Task<IActionResult> Navigate(AddEnumerationTeamAndMembersandOutreachViewModel vm)
        {
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();

            var team = await _context.EnumerationTeams
                .Where(i => i.PartnerId == partnerId)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);

            vm.PageSize ??= 10;
            vm.Page ??= 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.Status.Code == "Approved")
                .ToListAsync(), "Id", "PartnerName");

            return View(new AddEnumerationTeamAndMembersandOutreachViewModel
            {
                Team = team,
                Enumerators = await _context.EnumerationTeamUsersView
                    .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                    .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value)
            });
        }

        // POST: Registration/EnumerationTeams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int? id,AddEnumerationTeamAndMembersandOutreachViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var accessLevel = User.GetAccessLevelId();
                var partnerId = User.GetPartnerId();


                var teams = new List<EnumerationTeam>();

                var team = new EnumerationTeam
                {
                    PartnerId = User.GetPartnerId().Value,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.Now,
                    TeamName = vm.TeamName
                };

                teams.Add(team);

                var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);

                //Add the Members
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

                if (ModelState.IsValid)
                {
                    vm.SelectedRecordIds = vm.SelectedRecordIds
                        .Where(i => !memberEnumeratorIds.Contains(i))
                        .Distinct()
                        .ToList();
                    var enumeratorsToAdd = await _context.Enumerators
                        .Include(i => i.UserType)
                        .Include(i => i.TeamMembership.Where(m => m.Status.Description != "Removed"))
                        .Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToListAsync();
                    if (enumeratorsToAdd.Any(i => i.PartnerId != team.PartnerId))
                    {
                        TempData["Error"] = "Enumerators/supervisors cannot be added to teams of a different partner";

                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });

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

                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });
                    }
                    if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisors") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisors")) > maxSupervisors)
                    {
                        TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });

                    }
                    if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerators") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerators")) > maxEnumerators)
                    {
                        TempData["Error"] = $"Number of Enumerators in a team cannot exceed {maxEnumerators}";
                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });

                    }

                    if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisors") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisors")) < maxSupervisors)
                    {
                        TempData["Error"] = $"Number of supervisors in a team cannot be less than {maxSupervisors}";
                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });

                    }
                    if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerators") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerators")) < maxEnumerators)
                    {
                        TempData["Error"] = $"Number of Enumerators in a team cannot be less than {maxEnumerators}";
                        return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                        {
                            Team = team,
                            Enumerators = await _context.EnumerationTeamUsersView
                            .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                            .ToPagedListAsync(page, pageSize)
                        });

                    }

                    await _genericService.AddRangeAsync(teams);
                    var insertedTeamId = teams.Select(t => t.Id).ToList();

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
                }


                return RedirectToAction(nameof(Index));
            }else
            {
                var accessLevel = User.GetAccessLevelId();
                var partnerId = User.GetPartnerId();

                var team = await _context.EnumerationTeams
                    .Where(i => i.PartnerId == partnerId)
                    .FirstOrDefaultAsync();
                if (team == null) return NotFound();
                var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                    .Where(i => i.Status.Code != "Removed")
                    .Select(i => i.EnumeratorId);

                Expression<Func<EnumerationTeamUsersView, bool>> filter = x => x.PartnerId == partnerId;

                if (!string.IsNullOrEmpty(vm.Username))
                    filter = filter.And(i => i.Username == vm.Username);
                if (vm.RoleId != null)
                    filter = filter.And(i => i.RoleId == vm.RoleId);
                if (!string.IsNullOrEmpty(vm.Email))
                    filter = filter.And(i => i.Email.Contains(vm.Email));
                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                    filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
                if (!string.IsNullOrEmpty(vm.RoleId))
                    filter = filter.And(i => i.RoleId == vm.RoleId);
                if (!string.IsNullOrEmpty(vm.Name))
                {
                    var names = vm.Name.ToLower().Split(' ');
                    foreach (var name in names)
                    {
                        filter = filter.And(h => h.FirstName.ToLower().Contains(name) || h.LastName.ToLower().Contains(name) || h.MiddleName.ToLower().Contains(name));
                    }
                }

                vm.PageSize ??= 20;
                vm.Page ??= 1;

                ViewBag.PageSize = this.GetPager(vm.PageSize);
                ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
                ViewData["PartnerId"] = new SelectList(await _context.Partners
                    .Include(x => x.PartnerType)
                    .Include(x => x.Status)
                    .Where(i => i.Status.Code == "Approved")
                    .ToListAsync(), "Id", "PartnerName");

                return View(new AddEnumerationTeamAndMembersandOutreachViewModel
                {
                    Team = team,
                    Enumerators = await _context.EnumerationTeamUsersView
                        .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                        .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value)
                });
            }
                
        }


        //// POST: Registration/EnumerationTeams/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMembers(int? id, AddEnumerationTeamAndMembersViewModel vm)
        //{
        //    var accessLevel = User.GetAccessLevelId();
        //    var partnerId = User.GetPartnerId();

        //    var team = await _context.EnumerationTeams
        //        .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
        //        .ThenInclude(i => i.Enumerator)
        //        .ThenInclude(i => i.UserType)
        //        .Where(i => i.Id == id)
        //        .FirstOrDefaultAsync();
        //    if (team == null) return NotFound();
        //    else if (team.PartnerId != User.GetPartnerId())
        //    {
        //        TempData["Error"] = "You do not have permission to add members to this enumeration team.";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    var pageSize = vm.PageSize ?? 10;
        //    var page = vm.Page ?? 1;
        //    ViewBag.PageSize = this.GetPager(pageSize);
        //    vm.Team = team;
        //    ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, vm.RoleId);
        //    var memberEnumeratorIds = team.Members.Select(i => i.EnumeratorId).ToList();
        //    Expression<Func<Enumerator, bool>> filter = i => i.PartnerId == team.PartnerId && !memberEnumeratorIds.Contains(i.Id);
        //    if (!String.IsNullOrEmpty(vm.RoleId))
        //        filter = filter.And(i => i.RoleId == vm.RoleId);
        //    if (!String.IsNullOrEmpty(vm.Name))
        //        filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
        //    if (!String.IsNullOrEmpty(vm.PhoneNumber))
        //        filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
        //    if (!String.IsNullOrEmpty(vm.Username))
        //        filter = filter.And(i => i.Username == vm.Username);
        //    if (!String.IsNullOrEmpty(vm.Email))
        //        filter = filter.And(i => i.Email == vm.Email);
        //    vm.Enumerators = await _context.Enumerators
        //            .Include(i => i.Role)
        //            .Where(filter)
        //            .ToPagedListAsync(page, pageSize);
        //    if (ModelState.IsValid)
        //    {
        //        vm.SelectedRecordIds = vm.SelectedRecordIds
        //            .Where(i => !memberEnumeratorIds.Contains(i))
        //            .Distinct()
        //            .ToList();
        //        var enumeratorsToAdd = await _context.Enumerators
        //            .Include(i => i.UserType)
        //            .Include(i => i.TeamMembership.Where(m => m.Status.Description != "Removed"))
        //            .Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToListAsync();
        //        if (enumeratorsToAdd.Any(i => i.PartnerId != team.PartnerId))
        //        {
        //            TempData["Error"] = "Enumerators/supervisors cannot be added to teams of a different partner";
        //            return View(vm);
        //        }
        //        var activeMemberships = enumeratorsToAdd.Count(i => i.TeamMembership != null);
        //        if (activeMemberships > 0)
        //        {
        //            TempData["Error"] = $"{activeMemberships} enumerators/supervisors are already assigned to other teams";
        //            return View(vm);
        //        }
        //        var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
        //        int maxSupervisors, maxEnumerators;
        //        try
        //        {
        //            maxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
        //            maxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
        //        }
        //        catch
        //        {
        //            TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
        //            return View(vm);
        //        }
        //        if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisors") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisors")) > maxSupervisors)
        //        {
        //            TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
        //            return View(vm);
        //        }
        //        if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerators") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerators")) > maxEnumerators)
        //        {
        //            TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxEnumerators}";
        //            return View(vm);
        //        }
        //        var activeStatusId = await _context.SystemCodeDetailView
        //            .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active")
        //            .Select(i => i.Id)
        //            .FirstOrDefaultAsync();
        //        var teamMembers = new List<EnumerationTeamMember>();
        //        foreach (var enumeratorId in vm.SelectedRecordIds)
        //        {
        //            var member = new EnumerationTeamMember
        //            {
        //                EnumeratorId = enumeratorId,
        //                TeamId = team.Id,
        //                StatusId = activeStatusId,
        //                CreatedById = User.GetUserId(),
        //                CreatedOn = DateTime.Now
        //            };
        //            teamMembers.Add(member);
        //        }
        //        await _genericService.AddRangeAsync(teamMembers);
        //        TempData["Message"] = "Team members added successfully.";
        //        return RedirectToAction(nameof(Members), new { id = team.Id });
        //    }
        //    return View(vm);
        //}

        // GET: Registration/EnumerationTeams/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var enumerationTeam = await _context.EnumerationTeams.FindAsync(id);
            if (enumerationTeam == null) return NotFound();
            else if (enumerationTeam.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to edit this enumeration team.";
                return RedirectToAction(nameof(Index));
            }
            return View(new EditEnumerationTeamViewModel { TeamName = enumerationTeam.TeamName });
        }

        // POST: Registration/EnumerationTeams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditEnumerationTeamViewModel vm)
        {
            var team = await _context.EnumerationTeams.FindAsync(id);
            if (team == null) return NotFound();
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to edit this enumeration team.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                team.TeamName = vm.TeamName;
                await _genericService.UpdateAsync(team);
                return RedirectToAction(nameof(Details));
            }
            return View(vm);
        }

        // GET: Registration/EnumerationTeams/AddMembers/1
        public async Task<IActionResult> AddMembers(int id)
        {
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to add members to this enumeration team.";
                return RedirectToAction(nameof(Index));
            }
            var memberEnumeratorIds = team.Members.Select(i => i.EnumeratorId).ToList();
            var pageSize = 20;
            var page = 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
            return View(new AddEnumerationTeamMembersViewModel
            {
                Team = team,
                Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(i => i.PartnerId == team.PartnerId && !memberEnumeratorIds.Contains(i.Id))
                    .ToPagedListAsync(page, pageSize)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMembers(int? id, AddEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Enumerator)
                .ThenInclude(i => i.UserType)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to add members to this enumeration team.";
                return RedirectToAction(nameof(Index));
            }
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
                    .Include(i => i.TeamMembership.Where(m => m.Status.Description != "Removed"))
                    .Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToListAsync();
                if (enumeratorsToAdd.Any(i => i.PartnerId != team.PartnerId))
                {
                    TempData["Error"] = "Enumerators/supervisors cannot be added to teams of a different partner";
                    return RedirectToAction(nameof(Members), new { id = team.Id });
                }
                var activeMemberships = enumeratorsToAdd.Count(i => i.TeamMembership != null);
                if (activeMemberships > 0)
                {
                    TempData["Error"] = $"{activeMemberships} enumerators/supervisors are already assigned to other teams";
                    return RedirectToAction(nameof(Members), new { id = team.Id });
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
                    return RedirectToAction(nameof(Members), new { id = team.Id });
                }
                if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisors") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisors")) > maxSupervisors)
                {
                    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                    return RedirectToAction(nameof(Members), new { id = team.Id });
                }
                if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerators") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerators")) > maxEnumerators)
                {
                    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxEnumerators}";
                    return RedirectToAction(nameof(Members), new { id = team.Id });
                }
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
            //}
            //return View(vm);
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
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to view this enumeration team members.";
                return RedirectToAction(nameof(Index));
            }
            return View(new RemoveEnumerationTeamMembersViewModel
            {
                Team = team
            });
        }

        [HttpPost]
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
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to remove this member.";
                return RedirectToAction(nameof(Index));
            }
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
                TempData["Message"] = "Team members removed successfully.";
                return RedirectToAction(nameof(Members), new { id = team.Id });
            }
            return View("Members", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMemberStatus (int? id, RemoveEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var member = await _context.EnumerationTeamMembers
                .Include(i => i.Team)
                .Include(i => i.Enumerator).FirstOrDefaultAsync(i => i.Id == id);
            if (member == null) return NotFound();
            else if (member.Team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to edit this team member.";
                return RedirectToAction(nameof(Index));
            }
            if (vm.IsActive != null)
            {
                var statuses = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code != "Removed")
                    .ToListAsync();
                string statusCode = vm.IsActive == true ? "Active" : "Inactive";
                member.StatusId = statuses.Where(i => i.Code == statusCode).Select(i => i.Id).FirstOrDefault();
                await _genericService.UpdateAsync(member);
                TempData["Success"] = "Member Status updated successfully";
            }
            return RedirectToAction(nameof(Members), new { id = member.TeamId });
        }

        public async Task<IActionResult> PastMembers (int? id, PastEnumerationTeamMembersVm vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            else if (team.PartnerId != User.GetPartnerId())
            {
                TempData["Error"] = "You do not have permission to view this enumeration team members.";
                return RedirectToAction(nameof(Index));
            }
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
