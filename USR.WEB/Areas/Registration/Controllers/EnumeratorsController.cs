using BoldReports.Processing.ObjectModels;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;
using USR.Business.Models;
using USR.Services;
using USR.Web.Areas.Partners.Controllers;

namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    [Permission("ENUMERATORS & SUPERVISORS:VIEW")]
    public class EnumeratorsController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly GenericService _genericService;
        private readonly ILogService _logService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly EnumeratorService _enumeratorService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly IQRCodeGenerationService _qrService;
        private readonly ISelectHelperService _selectHelper;
        private readonly IUsersHelperService _usersHelperService;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        public EnumeratorsController(ApplicationDbContext context,
            IQRCodeGenerationService qrService,
            EnumeratorService enumeratorService,
            IEmailService emailService,
            GenericService genericService,
            ILogService logService,
            IConfiguration configuration,
            IUserService userService,
            IDBService dbService,
            UserManager<ApplicationUser> userManager,
            ISelectHelperService selectHelperService,
            IUsersHelperService usersHelperService,
            RoleManager<ApplicationRole> roleManager)
        {
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _genericService = genericService;
            _logService = logService;
            _context = context;
            _config = configuration;
            _userService = userService;
            _dbService = dbService;
            _userManager = userManager;
            _qrService = qrService;
            _selectHelper = selectHelperService;
            _usersHelperService = usersHelperService;
            _roleManager = roleManager;
        }
        [Permission("ENUMERATORS & SUPERVISORS:VIEW")]
        public async Task<IActionResult> Index(EnumeratorsListViewModel vm)
        {
            Expression<Func<EnumerationTeamUsersView, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();


            if (partnerId != null)
                filter = filter.And(i => i.PartnerId == partnerId);
            else if (vm.PartnerId != null)
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);
            if (vm.AccessTypeId != null)
                filter = filter.And(i => i.AccessTypeId == vm.AccessTypeId);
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
                    filter = filter.And(h =>
                       h.FirstName.ToLower().Contains(name)
                       || h.LastName.ToLower().Contains(name)
                       || h.MiddleName.ToLower().Contains(name)
                   );
                }
            }

            vm.Enumerators = await _context.EnumerationTeamUsersView
                .Where(filter).ToPagedListAsync(page, pageSize);


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            if (partnerId == null)
            {
                ViewData["PartnerId"] = new SelectList(await _context.Partners
                    .Include(x => x.PartnerType)
                    .Include(x => x.Status)
                    .Where(i => (i.PartnerType.Code == "DATACOLLECTION" || i.PartnerType.Code == "QUALITYASSURANCE") && i.Status.Code == "Approved")
                    .ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);

            return View(vm);
        }



        public async Task<IActionResult> ThirdPartyDevices(DataCollectionFirmDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);

            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices.Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.Partner)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        [Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();

            Expression<Func<State, bool>> filter = x => true;

            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                filter = filter.And(i => i.Id == User.GetStateId());
            }

            if (accessLevel.Equals("D"))
            {
                ViewData["PartnerId"] = new SelectList(await _context.Partners
                 .Include(x => x.PartnerType)
                 .Include(x => x.Status)
                 .Where(i => i.Status.Code == "Approved")
                 .Where(x => x.Id == partnerId)
                 .ToListAsync(), "Id", "PartnerName");

            }
            else
            {
                ViewData["PartnerId"] = new SelectList(await _context.Partners
                 .Include(x => x.PartnerType)
                 .Include(x => x.Status)
                 .Where(i => i.Status.Code == "Approved")
                 .ToListAsync(), "Id", "PartnerName");

            }

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "USERTYPES" && (i.Code == "Enumerators" || i.Code == "Supervisors" || i.Code == "Outreach Officer")).ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.Where(filter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }



        [HttpPost]
        [Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        public async Task<IActionResult> Create(SelfRegisterEnumeratorViewModel vm)
        {

            if (ModelState.IsValid)
            {
                bool hasError = false;
                if(!string.IsNullOrEmpty(vm.IdNumber))
                {
                    var validIdNumber = await _context.SelfRegisteredEnumerators.AsNoTracking().Where(x => x.IdNumber == vm.IdNumber).FirstOrDefaultAsync();
                    if (validIdNumber != null)
                    {
                        TempData["Error"] = "The ID number provided already exists with another Enumerator/Supervisor";
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (!string.IsNullOrEmpty(vm.Email))
                {
                    var validIdEmail = await _context.SelfRegisteredEnumerators.AsNoTracking().Where(x => x.Email == vm.Email).FirstOrDefaultAsync();
                    if (validIdEmail != null)
                    {
                        TempData["Error"] = "Duplicate Email, Email address already registered";
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                {
                    var validIdPhoneNumber = await _context.SelfRegisteredEnumerators.AsNoTracking().Where(x => x.PhoneNumber == vm.PhoneNumber).FirstOrDefaultAsync();
                    if (validIdPhoneNumber != null)
                    {
                        TempData["Error"] = "Duplicate Phone Number, Phone number already registered";
                        return RedirectToAction(nameof(Index));
                    }
                }
                var pendingStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Pending")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();

                var districtId = await _context.Partners
                    .Where(et => et.Id == vm.PartnerId)
                    .Select(et => et.DistrictId)
                    .FirstOrDefaultAsync();

                var latestEndDate = await _context.RegistrationPlans
                        .Where(rp => rp.StatusId == 3)
                        .OrderByDescending(rp => rp.EndDate)
                        .Select(rp => rp.EndDate)
                        .FirstOrDefaultAsync();
                var userTypes = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "USERTYPES" && new string[] { "Enumerators", "Supervisors", "Outreach Officer" }.Contains(i.Code)).ToListAsync();
                var userType = userTypes.Where(i => i.Id == vm.UserTypeId).Select(i => i.Name).FirstOrDefault(); // Note we are using Name (Supervisor, Enumerator, etc.)


                if (new string[] { "Enumerator", "Supervisor" }.Contains(userType))
                {
                    var enumerator = new SelfRegisteredEnumerator
                    {
                        StatusId = pendingStatusId
                    };
                    new MapperConfiguration(cfg => { cfg.CreateMap<SelfRegisterEnumeratorViewModel, SelfRegisteredEnumerator>(); }).CreateMapper().Map(vm, enumerator);
                    enumerator.Username = _enumeratorService.GeneratePin(6);
                    enumerator.Email = vm.Email;
                    enumerator.DistrictId = districtId;
                    //enumerator.PartnerId = partnerId;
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

                        TempData["Message"] = "Account created successfully. An email has been sent to the enumerator/supervisor";
                    }
                    else
                    {
                        TempData["Error"] = successAddingEnumerator.Msg;
                    }
                }
                if (userType == "Outreach Officer")
                {

                    var user = new ApplicationUser();
                    new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<SelfRegisterEnumeratorViewModel, ApplicationUser>();
                    }).CreateMapper().Map(vm, user);


                    var Password = _dbService.GeneratePassword(6);

                    user.PasswordChangedOn = null;
                    user.CreatedOn = DateTime.Now;
                    user.LockoutEnabled = true;
                    user.PhoneNumberConfirmed = false;
                    user.EmailConfirmed = false;
                    user.CreatedById = User.GetUserId();
                    user.UserName = vm.Email;
                    user.DateOfBirth = vm.DateOfBirth;
                    user.ExpiryDate = latestEndDate;
                    user.UserStateId = vm.StateId;
                    user.UserRegionId = vm.RegionId;
                    user.FourthName = vm.OtherName;
                    //To default approval on user creation
                    user.IsActive = true;
                    user.IsApproved = true;

                    var result = await _userManager.CreateAsync(user, Password);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, userType);
                        user.RoleId = await _context.Roles.Where(i => i.Name == userType).Select(x => x.Id).SingleAsync();
                        _context.Update(user);
                        user.LastPasswordChangedDate = null;

                       // _logService.FileLog("USRCred", "Email : " + user.Email + " \n PWD: " + Password, false);


                        if (vm.PartnerId != null)
                        {
                            var partnerUser = new PartnerUser
                            {
                                PartnerId = vm.PartnerId.Value,
                                UserId = user.Id,
                                FirstName = vm.FirstName,
                                SecondName = vm.MiddleName,
                                ThirdName = vm.LastName,
                                FourthName = vm.OtherName,
                                Email = vm.Email,
                                IsActive = true,
                                IsAdmin = false,
                                Telephone = vm.PhoneNumber
                            };
                            await _genericService.AddAsync(partnerUser);
                        }

                        await _context.SaveChangesAsync();
                        await _dbService.AuditTrailAsync(new AuditTrail
                        {
                            UserId = $"{User.GetUserId()}",
                            TableName = "AspNetUsers",
                            ChangeType = "Create",
                            NewValue = $"{JsonConvert.SerializeObject(user)}",
                            Description = $"{JsonConvert.SerializeObject("User Created Successfully")}"
                        }, true);
                        TempData["Message"] = $"Account created and approved successfully. An email has been sent to the {userType}";
                    }
                    else
                    {
                        TempData["Error"] = $"Error Updating/Approving ${userType}";
                        return RedirectToAction(nameof(Index));
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["Error"] = "Error Updating/Approving Enumerator";
                return RedirectToAction(nameof(Index));
            }
        }

        //[HttpPost]
        //[Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        //public async Task<IActionResult> Create(SelfRegisterEnumeratorViewModel vm)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        bool hasError = false;

        //        if (await _context.SelfRegisteredEnumerators.AnyAsync(i => i.IdNumber == vm.IdNumber))
        //        {
        //            TempData["MESSAGE"] = "The ID number provided already exists with another Enumerator/Supervisor";
        //            hasError = true;
        //        }
        //        if (await _dbService.EmailExistsInDB(vm.Email))
        //        {
        //            TempData["MESSAGE"] = "Duplicate Email, Email address already registered";
        //            hasError = true;
        //        }
        //        if (await _dbService.PhoneNumberExistsInDb(vm.PhoneNumber))
        //        {
        //            TempData["MESSAGE"] = "Duplicate Phone Number, Phone number already registered";
        //            hasError = true;
        //        }
        //        var pendingStatusId = await _context.SystemCodeDetailView
        //            .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Pending")
        //            .Select(i => i.Id)
        //            .FirstOrDefaultAsync();

        //        if (hasError == false)
        //        {
        //            var enumerator = new SelfRegisteredEnumerator
        //            {
        //                StatusId = pendingStatusId

        //            };
        //            new MapperConfiguration(cfg => { cfg.CreateMap<SelfRegisterEnumeratorViewModel, SelfRegisteredEnumerator>(); }).CreateMapper().Map(vm, enumerator);
        //            enumerator.Username = _enumeratorService.GeneratePin(6);
        //            enumerator.Email = vm.Email;
        //            await _genericService.AddAsync(enumerator);
        //            await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserEmail>
        //            {

        //                Email = new SelfRegisterUserEmail
        //                {
        //                    FirstName = vm.FirstName,
        //                    Title = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value}",
        //                    PortalLink = _config["HostingSettings:SystemLink"]!,
        //                    PortalName = _config["HostingSettings:SystemName"]!,
        //                    Email = vm.Email,
        //                    FullName = vm.FullName,
        //                    QrCodeContentId = "image-code",
        //                    PhoneNumber = vm.PhoneNumber
        //                },
        //                To = vm.Email,
        //                Subject = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value} ",
        //                FirstName = vm.FirstName,
        //                QRCode = await _qrService.GenerateQRCode(enumerator.Username),
        //            });
        //            TempData["Message"] = "Account created successfully, pending approval. An email has been sent to the enumerator/supervisor";
        //            return RedirectToAction("Index");

        //        }
        //    }
        //    var accessLevel = User.GetAccessLevelId();
        //    ViewData["UserAccessLevel"] = accessLevel;
        //    Expression<Func<State, bool>> statesFilter = x => true;
        //    if (accessLevel.Equals("S"))
        //    {
        //        statesFilter = statesFilter.And(i => i.Id == User.GetStateId());
        //    }
        //    ViewData["UserAccessLevel"] = accessLevel;
        //    ViewData["StateId"] = new SelectList(await _context.States.Where(statesFilter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
        //    ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
        //    ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
        //    ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "USERTYPES" && (i.Code == "Enumerators" || i.Code == "Supervisors")).ToListAsync(), "Id", "Description", vm.UserTypeId);
        //    ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
        //    ViewData = await _selectHelper.setServiceProviders(ViewData, null);

        //    return View(vm);
        //}


        [Permission("ENUMERATORS & SUPERVISORS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {
            var enumerator = await _context.Enumerators
                .FirstOrDefaultAsync(i => i.Id == id);
            if (enumerator == null)
            {
                return NotFound();
            }
            var vm = new CreateEnumeratorViewModel
            {
                EnumeratorId = id
            };
            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Enumerator, CreateEnumeratorViewModel>();
            }).CreateMapper().Map(enumerator, vm);

            var accessLevel = User.GetAccessLevelId();
            Expression<Func<State, bool>> statesFilter = x => true;
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                statesFilter = statesFilter.And(i => i.Id == User.GetStateId());
            }

            ViewData["UserAccessLevel"] = accessLevel;
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.UserTypeId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumerator.AccessTypeId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            var selectHelper = new SelectHelperService(_context);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => (i.PartnerType.Code == "DATACOLLECTION" || i.PartnerType.Code == "QUALITYASSURANCE") && i.Status.Code == "Approved")
                .ToListAsync(), "Id", "PartnerName", enumerator.PartnerId);

            ViewData = await selectHelper.setRegistrationPlans(ViewData, enumerator.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setRegistrationCentres(ViewData, vm.RegistrationPlanId, enumerator.RegistrationCentreId);


            return View(vm);
        }

        [HttpPost]
        [Permission("ENUMERATORS & SUPERVISORS:MODIFIER")]
        public async Task<IActionResult> Edit(CreateEnumeratorViewModel vm)
        {
            bool hasError = false;
            var enumerator = await _context.Enumerators.FirstOrDefaultAsync(i => i.Id == vm.EnumeratorId);
            var supervisorRoleId = await _context.Roles.Where(i => i.Name == "Supervisor").Select(i => i.Id).FirstOrDefaultAsync();
            if (enumerator == null)
            {
                TempData["Error"] = "Enumerator not found";
                return RedirectToAction(nameof(Index));
            }
            if (!string.IsNullOrEmpty(vm.Email))
            {
                if (await _context.Enumerators.AnyAsync(i => i.Email == vm.Email && i.Id != enumerator.Id))
                {
                    TempData["Info"] = "Duplicate Email, Email Address already registered";
                    TempData["KEY"] = "danger";
                    return View(vm);
                }
            }

            //check duplicate phone numbers
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
            {
                if (await _context.Enumerators.AnyAsync(i => i.PhoneNumber == vm.PhoneNumber && i.Id != enumerator.Id))
                {
                    TempData["MESSAGE"] = "Duplicate Phone Number, Phone number already registered";
                    return View(vm);
                }
            }

            if (ModelState.IsValid && !hasError)
            {

                if (enumerator == null)
                {
                    return NotFound();
                }

                if (vm.ExpiryDate == null)
                {
                    var passwordResetDays = int.Parse((await _context.SystemSettings.FirstOrDefaultAsync(x => x.key == "PASSWORD.EXPIRY.DAYS")).Value);
                    vm.ExpiryDate = DateTime.UtcNow.AddDays(passwordResetDays);
                }

                //role & user types
                var rolename = await _context.Roles.FirstOrDefaultAsync(x => x.Id == vm.RoleId);
                if (rolename != null && rolename.Name == "Enumerator")
                {
                    var usertype = await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators").FirstOrDefaultAsync();
                    enumerator.RoleId = rolename.Id;
                    enumerator.UserTypeId = usertype.Id;
                }
                else if (rolename != null && rolename.Name == "Supervisor")
                {
                    var usertype = await _context.SystemCodeDetailView.Where(i => i.Code == "Supervisors").FirstOrDefaultAsync();
                    enumerator.RoleId = rolename.Id;
                    enumerator.UserTypeId = usertype.Id;
                }


                var userId = User.GetUserId();
                enumerator.ModifiedById = userId;
                enumerator.ModifiedOn = DateTime.UtcNow;
                enumerator.FirstName = vm.FirstName;
                enumerator.MiddleName = vm.MiddleName;
                enumerator.LastName = vm.LastName;
                enumerator.IdNumber = vm.IdNumber;
                enumerator.Email = vm.Email;
                enumerator.RoleId = vm.RoleId;
                enumerator.ExpiryDate = vm.ExpiryDate;
                enumerator.PartnerId = vm.PartnerId;
                _context.Update(enumerator);
                await _context.SaveChangesAsync();

                TempData["MESSAGE"] = "Account updated successfully";
                TempData["KEY"] = "success";
                return RedirectToAction(nameof(Index));
            }

            var accessLevel = User.GetAccessLevelId();
            Expression<Func<State, bool>> filter = x => true;
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                filter = filter.And(i => i.Id == User.GetStateId());
            }

            ViewData["UserAccessLevel"] = accessLevel;
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.UserTypeId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
               .Include(x => x.PartnerType)
               .Include(x => x.Status)
               .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
               .ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            return View(vm);
        }

        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public async Task<IActionResult> ActivateLoc(int id)
        //{
        //    var model = await GenericService.GetOneAsync<EnumeratorLocation>(x => x.Id == id);

        //    return View(model);
        //}

        //[HttpPost]
        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public async Task<IActionResult> ActivateLoc(IdClass model)
        //{
        //    try
        //    {
        //        var userId = User.GetUserId();
        //        var enumeratorLocation = await GenericService.GetOneAsync<EnumeratorLocation>(x => x.Id == model.Id);
        //        enumeratorLocation.IsActive = true;
        //        GenericService.Update(enumeratorLocation);

        //        var auditTrailVm = new AuditTrailVm
        //        {
        //            UserId = $"{userId}",
        //            Key1 = enumeratorLocation.Id,
        //            TableName = "EnumeratorLocation",
        //            ModuleRightCode = "ENUMERATOR MANAGEMENT:MODIFIER",
        //            Record = $"{JsonConvert.SerializeObject(enumeratorLocation)}",
        //            WasSuccessful = true,
        //            Description = "Enumerator Activate Location Success"
        //        };
        //        LogService.AuditTrail(auditTrailVm);
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return RedirectToAction("Details", new { id = model.Id });
        //}

        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public async Task<IActionResult> DeActivateLoc(int id)
        //{
        //    var model = await GenericService.GetOneAsync<EnumeratorLocation>(x => x.Id == id);

        //    return View(model);
        //}

        //[HttpPost]
        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public async Task<IActionResult> DeActivateLoc(IdClass model)
        //{
        //    try
        //    {
        //        var userId = User.GetUserId();
        //        var enumeratorLocation = await GenericService.GetOneAsync<EnumeratorLocation>(x => x.Id == model.Id);
        //        enumeratorLocation.IsActive = false;
        //        GenericService.Update(enumeratorLocation);

        //        var auditTrailVm = new AuditTrailVm
        //        {
        //            UserId = $"{userId}",
        //            Key1 = enumeratorLocation.Id,
        //            TableName = "EnumeratorLocation",
        //            ModuleRightCode = "ENUMERATOR MANAGEMENT:MODIFIER",
        //            Record = $"{JsonConvert.SerializeObject(enumeratorLocation)}",
        //            WasSuccessful = true,
        //            Description = "Enumerator Location DeActivateLoc "
        //        };
        //        LogService.AuditTrail(auditTrailVm);
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e);
        //        throw;
        //    }
        //    return RedirectToAction("Details", new { id = model.Id });
        //}

        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public IActionResult Activate(int id)
        //{
        //    var newId = EnumeratorService.ActivateEnumerator(id);
        //    return RedirectToAction("Details", new { id = newId });
        //}

        [Permission("ENUMERATORS & SUPERVISORS:MODIFIER")]
        public async Task<IActionResult> ChangePassword(int id)
        {
            var user = await _context.Enumerators.FindAsync(id);
            var model = new ResetPinViewModel { Email = user.Email, Code = user.FullName, Id = user.Id };
            return View(model);
        }

        [HttpPost]
        [Permission("ENUMERATORS & SUPERVISORS:MODIFIER")]
        public async Task<IActionResult> ChangePassword(ResetPinViewModel model)
        {
            var password = model.Pin;
            if (string.IsNullOrEmpty(model.Pin))
            {
                password = _enumeratorService.GeneratePin(6);
            }

            //Password Reset Policy
            var passwordResetDays = int.Parse((await _context.SystemSettings.FirstOrDefaultAsync(x => x.key == "PASSWORD.EXPIRY.DAYS")).Value);

            var enumerator = await _context.Enumerators.Include(i => i.Role).SingleAsync(x => x.Id == model.Id);
            var hashedPassword = EasyMD5.Hash(password);
            enumerator.PasswordChangedOn = DateTime.UtcNow.AddDays(passwordResetDays);
            enumerator.PasswordHash = hashedPassword;
            await _genericService.UpdateAsync(enumerator);

            await _emailService.SendEmailWithImageAsync(new EmailViewModel<ChangePinEmail>
            {
                Email = new ChangePinEmail
                {
                    FirstName = enumerator.FirstName,
                    UserName = enumerator.Username,
                    UserGroup = enumerator?.Role?.Name,
                    QrCodeContentId = "image-code",
                    Pin = password,
                    Title = $"Pin Changed {_config.GetSection("HostingSettings:SystemName").Value} ",
                },
                Subject = $"Pin Changed {_config.GetSection("HostingSettings:SystemName").Value} ",
                To = enumerator.Email,
                QRCode = await _qrService.GenerateQRCode(enumerator.Username)

            });

            TempData["MESSAGE"] = "The PIN reset successful and an email sent to the user.";
            return RedirectToAction(nameof(Index));



        }
        [Permission("ENUMERATORS & SUPERVISORS:ACTIVATION")]
        public async Task<ActionResult> Activate(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var enumerator = await _context.Enumerators.Include(i => i.Role).SingleAsync(i => i.Id == id);
            return View(enumerator);
        }
        [Permission("ENUMERATORS & SUPERVISORS:ACTIVATION")]
        public async Task<IActionResult> ActivateConfirmed(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }
            var enumerator = await _context.Enumerators.FindAsync(id);
            var newId = await _enumeratorService.ActivateEnumerator(id);
            if (enumerator.UserId != null)
            {
                await _userService.DeactivateUser(enumerator.UserId);
            }

            TempData["Message"] = "Account Activated";
            return RedirectToAction("Index", new { id = newId });
        }

        [Permission("ENUMERATORS & SUPERVISORS:DEACTIVATION")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var enumerator = await _context.Enumerators.Include(i => i.Role).SingleAsync(i => i.Id == id);
            return View(enumerator);
        }

        [Permission("ENUMERATORS & SUPERVISORS:DEACTIVATION")]
        [HttpPost]

        public async Task<ActionResult> DeactivateConfirmed(int id)
        {
            try
            {
                var enumerator = await _context.Enumerators.FindAsync(id);
                if (enumerator.UserId != null)
                {
                    await _userService.DeactivateUser(enumerator.UserId);
                }
                await _enumeratorService.DeactivateEnumerator(enumerator.Id, User.GetUserId());
                TempData["MESSAGE"] = "Account deactivation completed successfully.";
                TempData["KEY"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "The User Deactivation failed.<br />" + ex.Message;
                TempData["KEY"] = "danger";
            }

            return RedirectToAction("Index");
        }
        [Permission("ENUMERATORS & SUPERVISORS:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var model = await _context.Enumerators
                .Include(i => i.RegistrationCentre.District.Region.State)
                .Include(i => i.Partner)
                .Include(i => i.Role)
                .Include(i => i.RegistrationCentre.Community.District.Region.State)
                .Include(i => i.AccessType)
                .FirstOrDefaultAsync(i => i.Id == id);

            model.EnumeratorQRCode = await _qrService.GenerateQRCodeBase64(model.Username);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [Permission("ENUMERATORS & SUPERVISORS:APPROVAL")]
        public async Task<IActionResult> ResendActivationEmail(int id)
        {
            var user = await _context.Enumerators.FindAsync(id);
            var model = new ResendActivationLinkViewModel
            {
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
            };
            return View(model);
        }

        [Permission("ENUMERATORS & SUPERVISORS:ENTRY")]
        [HttpPost]
        public async Task<IActionResult> ResendActivationEmail(int id, ResendActivationLinkViewModel model)
        {
            try
            {
                var enumerator = await _context.Enumerators.Include(i => i.AccessType).FirstOrDefaultAsync(i => i.Id == id);
                var password = _enumeratorService.GeneratePin(4);
                var hashedPassword = EasyMD5.Hash(password);
                enumerator.PasswordHash = hashedPassword;
                enumerator.PasswordChangedOn = DateTime.Now.AddDays(-90);
                await _genericService.UpdateAsync(enumerator);

                await _emailService.SendEmailWithImageAsync(new EmailViewModel<ConfirmPinEmail>
                {
                    Email = new ConfirmPinEmail
                    {
                        FirstName = enumerator.FirstName,
                        UserName = enumerator.Username,
                        QrCodeContentId = "image-code",
                        Pin = password,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                    },
                    To = enumerator.Email,
                    QRCode = await _qrService.GenerateQRCode(enumerator.Username),
                    Subject = "Welcome and Confirm your account",
                });
                TempData["MESSAGE"] = "Activation Email with PIN has been sent Successfully";


                TempData["KEY"] = "success";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                TempData["Error"] = "The PIN Email has not been sent." + e.ToString();
            }
            return View(model);
        }

        //[HttpPost]
        //[Permission("ENUMERATOR MANAGEMENT:MODIFIER")]
        //public IActionResult Unlock(int id)
        //{
        //    var newId = EnumeratorService.UnLockEnumerator(id);
        //    return RedirectToAction("Details", new { id = newId });
        //}
        [Permission("ENUMERATORS & SUPERVISORS:APPROVAL")]
        public async Task<ActionResult> Approve(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = await _context.Enumerators
                .Include(i => i.RegistrationCentre.District.Region.State)
                .SingleOrDefaultAsync(i => i.Id == id);


            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        [HttpPost]
        [Permission("ENUMERATORS & SUPERVISORS:APPROVAL")]
        public async Task<ActionResult> ApproveConfirmed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerator = await _context.Enumerators.Include(i => i.AccessType).Include(i => i.UserType)
                .SingleAsync(i => i.Id == id);
            enumerator.IsApproved = true;
            enumerator.ApprovedById = User.GetUserId();
            enumerator.ApprovedOn = DateTime.UtcNow;
            enumerator.IsActive = true;

            if (enumerator.UserType.Code.Equals("Supervisors"))
            {
                var roleName = "Supervisor";
                //check if user already exists
                var existingUser = await _userManager.FindByNameAsync(enumerator.Email);
                if (existingUser != null)
                {
                    await _userManager.AddToRoleAsync(existingUser, roleName);
                }

                //bad duplicate of Users/Create
                var password = _dbService.GeneratePassword(6);
                password = $"P{password}"; //added the capital P coz the _dbService.GeneratePassword method does not always have an
                                           //uppercase letter hence user creation fails coz pwd does not meet requirements
                var user = new ApplicationUser
                {
                    PasswordChangedOn = null,
                    CreatedOn = DateTime.Now,
                    LockoutEnabled = true,
                    PhoneNumberConfirmed = false,
                    EmailConfirmed = false,
                    CreatedById = enumerator.CreatedById,
                    Email = enumerator.Email,
                    UserName = enumerator.Username,
                    FirstName = enumerator.FirstName,
                    MiddleName = enumerator.MiddleName,
                    LastName = enumerator.LastName,
                    FourthName = "",
                    PhoneNumber = enumerator.PhoneNumber,
                    IsApproved = true,
                    IsActive = true,
                    ApprovedById = User.GetUserId(),
                    ApprovedOn = DateTime.UtcNow.AddHours(3)
                };

                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    enumerator.UserId = user.Id;
                    await _userManager.AddToRoleAsync(user, "Supervisor");
                    user.RoleId = await _context.Roles.Where(i => i.Name == roleName).Select(x => x.Id).SingleOrDefaultAsync();
                    _context.Update(user);
                    await _context.SaveChangesAsync();

                    user.LastPasswordChangedDate = null;
                    await _context.SaveChangesAsync();
                    await _logService.AuditTrailAsync(new AuditTrailVm
                    {
                        UserId = $"{User.GetUserId()}",
                        TableName = "User",
                        ModuleRightCode = "USER:MODIFIER",
                        Record = $"{JsonConvert.SerializeObject(user)}",
                        WasSuccessful = true,
                        Description = "User Modified Successfully"
                    });
                }
            }
            await _genericService.UpdateAsync(enumerator);
            await _emailService.SendEmailWithImageAsync(new EmailViewModel<ApprovedEmail>
            {
                Email = new ApprovedEmail
                {
                    FirstName = enumerator.FirstName,
                    UserName = enumerator.Username,
                    QrCodeContentId = "image-code",
                    PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                    Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                    PortalLink = _config.GetSection("HostingSettings:SystemLink").Value + "/mobileapp",
                    Approver = User.GetDisplayName(),
                    MISLink = _config.GetSection("HostingSettings:SystemLink").Value,
                    EnumeratorQRCode = await _qrService.GenerateQRCodeBase64(enumerator.Username)
                },
                To = enumerator.Email,
                QRCode = await _qrService.GenerateQRCode(enumerator.Username),
                Subject = "USR Account Approved",
            });

            TempData["MESSAGE"] = "Account has been approved successfully";
            TempData["KEY"] = "success";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Permission("ENUMERATORS & SUPERVISORS:BLACKLIST")]
        public async Task<IActionResult> BlackList(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var device = await _context.Enumerators
                .Include(d => d.Partner)
                .FirstOrDefaultAsync(m => m.Id == id);
            device.BlackListReasons = "";
            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATORS & SUPERVISORS:BLACKLIST")]
        public async Task<IActionResult> BlackList(int id, BlackListEnumeratorViewModel vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var enumerator = await _context.Enumerators.FindAsync(vm.Id);

                enumerator.ModifiedById = User.GetUserId();
                enumerator.ModifiedOn = DateTime.UtcNow;
                enumerator.DeactivatedById = User.GetUserId();
                enumerator.DeactivatedOn = DateTime.UtcNow;
                enumerator.BlackListReasons = vm.Remarks;
                enumerator.Blacklisted = true;
                enumerator.IsActive = false;
                await _genericService.UpdateAsync(enumerator);
                TempData["Message"] = "Enumerator blacklisted successfully";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }

            base.Dispose(disposing);
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}