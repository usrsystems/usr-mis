using System.Linq.Dynamic.Core;
using USR.ViewModels.ThirdParty;

namespace USR.Web.Areas.ThirdParty.Controllers
{
    [Authorize]
    [Area("ThirdParty")]
    public class EnumeratorsController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly GenericService _genericService;
        private readonly ILogService LogService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly EnumeratorService _enumeratorService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public EnumeratorsController(ApplicationDbContext context, EnumeratorService enumeratorService,
            IEmailService emailService, GenericService genericService, ILogService logService,
            IConfiguration configuration, IUserService userService
            , IDBService dbService, UserManager<ApplicationUser> userManager)
        {
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _genericService = genericService;
            LogService = logService;
            _context = context;
            _config = configuration;
            _userService = userService;
            _dbService = dbService;
            _userManager = userManager;

        }


        [Permission("THIRD PARTY ENUMERATORS:VIEW")]
        public async Task<IActionResult> Index(EnumeratorsListViewModel vm)
        {
            var userid = User.GetUserId();

            var partner = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["Info"] = "Only Third Party partners can view assigned Enumerators";
                return RedirectToAction("Index", "Households", new { area = "Thirdparty" });
            }
            else
            {
                Expression<Func<Enumerator, bool>> filter = x => true;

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
                        filter = filter.And(h => h.FirstName.ToLower().Contains(name) || h.LastName.ToLower().Contains(name) || h.MiddleName.ToLower().Contains(name));
                    }
                }

                var pageSize = vm.PageSize ?? 20;

                var page = vm.Page ?? 1;

                vm.Enumerators = await _context.Enumerators
                    .Include(i => i.ModifiedBy)
                    .Include(x => x.UserType)
                    .Include(i => i.Role)
                    .Include(i => i.Supervisor)
                    .Include(i => i.RegistrationCentre)
                    .Include(i => i.ApprovedBy)
                    .Where(x => x.PartnerId == partner.PartnerId)
                    .Where(filter)
                    .OrderByDescending(i => i.CreatedOn)
                    .ToPagedListAsync(page, pageSize);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Supervisors" || i.Name == "Third Party Enumerators").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);

            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var userid = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["MESSAGE"] = "Only Partners can register Partner Enumertors & Supervisors";
                return RedirectToAction("Index");
            }

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "UserTypes" && (i.Code == "ThirdPartyEnumerators" || i.Code == "ThirdPartySupervisors")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Supervisors" || i.Name == "Third Party Enumerators").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Third Party Supervisors" && i.PartnerId == partner.PartnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEnumeratorViewModel vm)
        {
            var userId = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["MESSAGE"] = "Only Partners can register Partner Enumerators & Supervisors";
                return View();
            }


            if (ModelState.IsValid)
            {
                bool hasError = false;

                if (await _context.Enumerators.AnyAsync(i => i.Email == vm.Email) || await _context.Users.AnyAsync(i => i.Email == vm.Email))
                {
                    TempData["MESSAGE"] = "Sorry, Email address already registered";
                    hasError = true;
                }
                var password = _enumeratorService.GeneratePin(4);
                if (!hasError)
                {

                    var guid = Guid.NewGuid().ToString();



                    var enumerator = new Enumerator();
                    new MapperConfiguration(cfg => { cfg.CreateMap<CreateEnumeratorViewModel, Enumerator>(); })
                        .CreateMapper().Map(vm, enumerator);

                    enumerator.PartnerId = partner.PartnerId;
                    enumerator.Username = _enumeratorService.GeneratePin(6);
                    enumerator.Email = vm.Email;
                    enumerator.SecurityStamp = guid;
                    enumerator.PasswordChangedOn = null;
                    enumerator.CreatedOn = DateTime.Now;
                    enumerator.CreatedById = User.GetUserId();
                    enumerator.PasswordHash = EasyMD5.Hash(password);
                    enumerator.IsActive = true;

                    await _genericService.AddAsync(enumerator);
                    var userRole = await _context.Roles
                        .Where(r => r.Id == enumerator.RoleId)
                        .Select(r => r.Name)
                        .FirstOrDefaultAsync();
                    if (userRole.Equals("THIRD PARTY SUPERVISORS"))
                    {
                        var regPoint = await _context.RegistrationCentres.FindAsync(enumerator.RegistrationCentreId);
                        regPoint.SupervisorId = enumerator.Id;
                        await _genericService.UpdateAsync(regPoint);
                    }

                    // For Online Users
                    if (vm.AccessTypeId == 325)
                    {
                        var user = new ApplicationUser();
                        new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<CreateEnumeratorViewModel, ApplicationUser>();
                        }).CreateMapper().Map(vm, user);


                        password = _dbService.GeneratePassword(6);
                        user.PasswordChangedOn = null;
                        user.CreatedOn = DateTime.Now;
                        user.LockoutEnabled = true;
                        user.PhoneNumberConfirmed = false;
                        user.EmailConfirmed = false;
                        user.CreatedById = User.GetUserId();
                        user.UserName = vm.Email;
                        user.UserStateId = vm.StateId;
                        user.UserRegionId = vm.RegionId;

                        var result = await _userManager.CreateAsync(user, password);
                        if (result.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(user, userRole);
                            user.RoleId = vm.RoleId;
                            enumerator.UserId = user.Id;
                            _context.Update(user);
                            user.LastPasswordChangedDate = null;


                            await _context.SaveChangesAsync();

                            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                            var callbackUrl = Url.Page(
                                "/Account/ConfirmEmail",
                                pageHandler: null,
                                values: new { area = "Identity", userId = user.Id, code = code },
                                protocol: Request.Scheme);
                            await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                            {
                                Email = new ConfirmEmail
                                {
                                    FirstName = user.FirstName,
                                    Password = password,
                                    PortalName = _config["HostingSettings:SystemName"]!,
                                    ConfirmationLink = callbackUrl ?? "",
                                    Title = "Welcome to " + _config["HostingSettings:SystemName"]!
                                },
                                To = user.Email,
                                Subject = "Welcome and Confirm your account",
                            });

                            TempData["Success"] = "Account created successfully and Activation Email sent.";
                            return RedirectToAction("Index");
                        }
                        AddErrors(result);
                    }
                    else
                    {
                        await _emailService.SendEmailAsync(new EmailViewModel<ConfirmPinEmail>
                        {
                            Email = new ConfirmPinEmail
                            {
                                FirstName = enumerator.FullName,

                                Pin = password,
                                UserGroup = enumerator.Role.Name,
                                UserName = enumerator.Username,
                                PortalName = _config.GetSection("HostingSettings:SystemName").Value,

                                Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                                PortalLink = _config.GetSection("HostingSettings:SystemLink").Value + "/mobileapp",
                            },
                            To = enumerator.Email,
                            Subject = "Your Secure PIN",
                        });
                    }

                    TempData["Success"] = "Account created successfully and PIN sent to the email.";

                    return RedirectToAction("Index");
                }

            }
            var accessLevel = User.GetAccessLevelId();
            Expression<Func<State, bool>> statesFilter = x => true;
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                statesFilter = statesFilter.Where(i => i.Id == User.GetStateId());
            }
            ViewData["UserAccessLevel"] = accessLevel;
            ViewData["StateId"] = new SelectList(await _context.States.Where(statesFilter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Third Party Supervisors" && i.PartnerId == partner.PartnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Supervisors" || i.Name == "Third Party Enumerators").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "UserTypes" && (i.Code == "ThirdPartyEnumerators" || i.Code == "ThirdPartySupervisors")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.UserTypeId);

            return View(vm);
        }


        [Permission("THIRD PARTY ENUMERATORS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["MESSAGE"] = "Only Partners can register Partner Enumertors & Supervisors";
                return View();
            }

            var enumerator = await _context.Enumerators
                .Include(i => i.RegistrationCentre.District.Region)
                .FirstOrDefaultAsync(i => i.Id == id && i.PartnerId == partner.PartnerId);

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
            vm.StateId = enumerator.RegistrationCentre.District.Region.StateId;
            vm.RegionId = enumerator.RegistrationCentre.District.RegionId;
            vm.DistrictId = enumerator.RegistrationCentre.DistrictId;

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "UserTypes" && (i.Code == "ThirdPartyEnumerators" || i.Code == "ThirdPartySupervisors")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Third Party Supervisors" && i.PartnerId == partner.PartnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Supervisors" || i.Name == "Third Party Enumerators").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);
            return View(vm);
        }

        [HttpPost]
        [Permission("THIRD PARTY ENUMERATORS:MODIFIER")]
        public async Task<IActionResult> Edit(CreateEnumeratorViewModel vm)
        {
            var userId = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["MESSAGE"] = "Only Partners can register Partner Enumertors & Supervisors";
                return View();
            }

            bool hasError = false;
            var enumerator = await _context.Enumerators.FindAsync(vm.EnumeratorId);
            if (await _context.Enumerators.AnyAsync(i => i.Email == vm.Email && i.Id != enumerator.Id))
            {
                TempData["Info"] = "Sorry, Email Address already registered";
                TempData["KEY"] = "danger";
                hasError = true;
            }
            if (ModelState.IsValid && !hasError)
            {

                if (enumerator == null)
                {
                    return NotFound();
                }

                enumerator.RoleId = vm.RoleId;
                enumerator.ModifiedById = userId;
                enumerator.ModifiedOn = DateTime.UtcNow;
                enumerator.FirstName = vm.FirstName;
                enumerator.MiddleName = vm.MiddleName;
                enumerator.LastName = vm.LastName;
                enumerator.IdNumber = vm.IdNumber;
                enumerator.Email = vm.Email;
                enumerator.UserTypeId = vm.UserTypeId;
                enumerator.ExpiryDate = vm.ExpiryDate;
                enumerator.SupervisorId = vm.SupervisorId;
                enumerator.RegistrationCentreId = vm.RegistrationCentreId;
                await _genericService.UpdateAsync(enumerator);
                if (await _context.Roles.Where(r => r.Id == enumerator.RoleId).Select(r => r.Name).FirstOrDefaultAsync() == "Supervisor")
                {
                    var regPoint = await _context.RegistrationCentres.FindAsync(enumerator.RegistrationCentreId);
                    regPoint.SupervisorId = enumerator.Id;
                    await _genericService.UpdateAsync(regPoint);
                }

                var accestype = await _context.SystemCodeDetailView.Where(x => x.Code == "Offline" && x.ParentCode == "AccessType").FirstOrDefaultAsync();
                // For Online Users
                if (vm.AccessTypeId == accestype.Id)
                {
                    var user = await _context.Users.FindAsync(enumerator.UserId);
                    if (user == null)
                    {
                        user = new ApplicationUser();
                        new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<CreateEnumeratorViewModel, ApplicationUser>();
                        }).CreateMapper().Map(vm, user);


                        var password = _dbService.GeneratePassword(6);
                        user.PasswordChangedOn = null;
                        user.CreatedOn = DateTime.Now;
                        user.LockoutEnabled = true;
                        user.PhoneNumberConfirmed = false;
                        user.EmailConfirmed = false;
                        user.CreatedById = User.GetUserId();
                        user.UserName = vm.Email;
                        user.UserStateId = vm.StateId;
                        user.UserRegionId = vm.RegionId;

                        var result = await _userManager.CreateAsync(user, password);
                        if (result.Succeeded)
                        {
                            await _userManager.AddToRoleAsync(user, await _context.Roles.Where(i => i.Id == vm.RoleId).Select(i => i.Description).FirstOrDefaultAsync());
                            user.RoleId = vm.RoleId;
                            enumerator.UserId = user.Id;
                            _context.Update(user);
                            user.LastPasswordChangedDate = null;


                            await _context.SaveChangesAsync();

                            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                            var callbackUrl = Url.Page(
                                "/Account/ConfirmEmail",
                                pageHandler: null,
                                values: new { area = "Identity", userId = user.Id, code = code },
                                protocol: Request.Scheme);
                            await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                            {
                                Email = new ConfirmEmail
                                {
                                    FirstName = user.FirstName,
                                    Password = password,
                                    PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                                    ConfirmationLink = callbackUrl,
                                    Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                                },
                                To = user.Email,
                                Subject = "Welcome and Confirm your account",

                            });

                            TempData["Success"] = "Account created successfully.";
                            return RedirectToAction("Index");
                        }
                        AddErrors(result);
                    }
                    else
                    {
                        var oldRoleId = user.RoleId;
                        var oldRole = await _context.Roles.FindAsync(oldRoleId);

                        new MapperConfiguration(cfg =>
                        {
                            cfg.CreateMap<EditUserViewModel, ApplicationUser>();
                        }).CreateMapper().Map(vm, user);
                        user.UserStateId = vm.StateId;
                        user.UserRegionId = vm.RegionId;
                        user.UserName = vm.Email;
                        user.NormalizedUserName = vm.Email.ToUpper();
                        user.Email = vm.Email;
                        user.NormalizedEmail = vm.Email.ToUpper();
                        user.ModifiedById = User.GetUserId();
                        user.ModifiedOn = DateTime.Now;

                        if (oldRole == null || !oldRole.Id.Equals(vm.RoleId))
                        {
                            if (oldRole != null)
                            {
                                await _userManager.RemoveFromRoleAsync(user, oldRole.Name);
                            }
                            user.RoleId = vm.RoleId;
                            await _userManager.AddToRoleAsync(user, await _context.Roles.Where(i => i.Id == vm.RoleId).Select(i => i.Description).FirstOrDefaultAsync());
                        }
                        await _genericService.UpdateAsync(user);
                    }

                }

                TempData["MESSAGE"] = "Account updated successfully";
                TempData["KEY"] = "success";
                return RedirectToAction(nameof(Index));
            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Third Party Supervisors" && i.PartnerId == partner.PartnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Supervisors" || i.Name == "Third Party Enumerators").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "UserTypes" && (i.Code == "ThirdPartyEnumerators" || i.Code == "ThirdPartySupervisors")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.UserTypeId);

            return View(vm);
        }

        [Permission("THIRD PARTY ENUMERATORS:MODIFIER")]
        public async Task<IActionResult> ChangePassword(int id)
        {
            var user = await _context.Enumerators.FindAsync(id);
            var model = new ResetPinViewModel { Email = user.Email, Code = user.FullName, Id = user.Id };
            return View(model);
        }

        [HttpPost]
        [Permission("THIRD PARTY ENUMERATORS:MODIFIER")]
        public async Task<IActionResult> ChangePassword(ResetPinViewModel model)
        {
            var password = model.Pin;
            if (string.IsNullOrEmpty(model.Pin))
            {
                password = _enumeratorService.GeneratePin(4);
            }

            var enumerator = await _context.Enumerators.Include(i => i.Role).SingleAsync(x => x.Id == model.Id);
            var hashedPassword = EasyMD5.Hash(password);
            //enumerator.PasswordChangedOn = DateTime.Now;
            enumerator.PasswordHash = hashedPassword;
            enumerator.PasswordChangedOn = DateTime.Now.AddDays(-90);
            await _genericService.UpdateAsync(enumerator);


            await _emailService.SendEmailAsync(new EmailViewModel<ChangePinEmail>
            {
                Email = new ChangePinEmail
                {
                    FirstName = enumerator.FirstName,
                    UserName = enumerator.Username,
                    UserGroup = enumerator?.Role?.Name,
                    Pin = password,
                    Title = $"Pin Changed {_config.GetSection("HostingSettings:SystemName").Value} ",
                },
                Subject = $"Pin Changed {_config.GetSection("HostingSettings:SystemName").Value} ",
                To = enumerator.Email,


            });

            TempData["MESSAGE"] = "The PIN reset successful and an email sent to the user.";
            return RedirectToAction(nameof(Index));



        }
        [Permission("THIRD PARTY ENUMERATORS:ACTIVATION")]
        public async Task<ActionResult> Activate(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var enumerator = await _context.Enumerators
                .Include(i => i.Role)
                .SingleAsync(i => i.Id == id);

            return View(enumerator);
        }
        [Permission("THIRD PARTY ENUMERATORS:ACTIVATION")]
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

        [Permission("THIRD PARTY ENUMERATORS:DEACTIVATION")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var enumerator = await _context.Enumerators
                .Include(i => i.Role)
                .SingleAsync(i => i.Id == id);
            return View(enumerator);
        }

        [Permission("THIRD PARTY ENUMERATORS:DEACTIVATION")]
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
        [Permission("THIRD PARTY ENUMERATORS:VIEW")]
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = await _context.Enumerators
                .Include(i => i.RegistrationCentre.District.Region.State)
                .Include(i => i.Role)
                .Include(i => i.AccessType)
                .SingleOrDefaultAsync(i => i.Id == id);

            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }


        [Permission("THIRD PARTY ENUMERATORS:APPROVAL")]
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

        [Permission("THIRD PARTY ENUMERATORS:ENTRY")]
        [HttpPost]
        public async Task<IActionResult> ResendActivationEmail(int id, ResendActivationLinkViewModel model)
        {
            try
            {
                var enumerator = await _context.Enumerators.Include(i => i.AccessType).SingleAsync(i => i.Id == id);

                if (enumerator.AccessType.Code.Equals("Online"))
                {
                    var password = _userService.GeneratePassword(8);
                    var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == enumerator.UserId);
                    var hashedPassword = _userManager.PasswordHasher.HashPassword(user, password);
                    user.PasswordChangedOn = DateTime.Now;
                    user.PasswordHash = hashedPassword;
                    user.PasswordChangedOn = null;
                    user.AccessFailedCount = 0;
                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = Url.Page("/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = user.Id, code = code },
                        protocol: Request.Scheme);

                    await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                    {
                        Email = new ConfirmEmail
                        {
                            FirstName = user.FirstName,

                            UserName = user.Email,
                            Password = password,
                            PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                            ConfirmationLink = callbackUrl,

                            Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                        },
                        To = user.Email,
                        Subject = "Welcome and Confirm your account",
                    });

                    TempData["MESSAGE"] = "Activation Email with Password has been sent Successfully";
                }
                else // Offline
                {
                    var password = _enumeratorService.GeneratePin(4);
                    var hashedPassword = EasyMD5.Hash(password);
                    enumerator.PasswordHash = hashedPassword;
                    enumerator.PasswordChangedOn = DateTime.Now.AddDays(-90);
                    await _genericService.UpdateAsync(enumerator);

                    await _emailService.SendEmailAsync(new EmailViewModel<ConfirmPinEmail>
                    {
                        Email = new ConfirmPinEmail
                        {
                            FirstName = enumerator.FirstName,
                            UserName = enumerator.Username,
                            Pin = password,
                            PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                            Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                        },
                        To = enumerator.Email,
                        Subject = "Welcome and Confirm your account",
                    });
                    TempData["MESSAGE"] = "Activation Email with PIN has been sent Successfully";
                }

                TempData["KEY"] = "success";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                TempData["Error"] = "The PIN Email has not been sent." + e.ToString();
            }
            return View(model);
        }


        [Permission("THIRD PARTY ENUMERATORS:APPROVAL")]
        public async Task<ActionResult> Approve(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = await _context.Enumerators.Include(i => i.RegistrationCentre.District.Region.State).SingleOrDefaultAsync(i => i.Id == id);


            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        [HttpPost]
        [Permission("THIRD PARTY ENUMERATORS:APPROVAL")]
        public async Task<ActionResult> ApproveConfirmed(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerator = await _context.Enumerators.Include(i => i.AccessType).SingleAsync(i => i.Id == id);
            enumerator.IsApproved = true;
            enumerator.ApprovedById = User.GetUserId();
            enumerator.ApprovedOn = DateTime.UtcNow;
            enumerator.IsActive = true;
            await _genericService.UpdateAsync(enumerator);

            //send email confirmation
            if (enumerator.AccessType.Code.Equals("Online"))
            {
                var user = await _context.Users
                    .SingleOrDefaultAsync(i => i.Id == enumerator.UserId);
                if (user != null)
                {
                    user.IsApproved = true;
                    user.ApprovedById = User.GetUserId();
                    user.ApprovedOn = DateTime.UtcNow;
                    user.IsActive = true;
                    await _genericService.UpdateAsync(user);

                    //send email confirmation
                    await _emailService.SendEmailAsync(new EmailViewModel<ApprovedEmail>
                    {
                        Email = new()
                        {
                            FirstName = user.FirstName,
                            PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                            Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                            PortalLink = _config.GetSection("HostingSettings:SystemLink").Value,
                            Approver = User.GetDisplayName()
                        },
                        To = user.Email,
                        Subject = "USR Account Approved",
                    });
                }


            }
            else
            {
                await _emailService.SendEmailAsync(new EmailViewModel<ApprovedEmail>
                {
                    Email = new ApprovedEmail
                    {
                        FirstName = enumerator.FirstName,
                        UserName = enumerator.Username,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                        PortalLink = _config.GetSection("HostingSettings:SystemLink").Value + "/mobileapp",
                        Approver = User.GetDisplayName()
                    },
                    To = enumerator.Email,
                    Subject = " MIS Account Approved",
                });

            }

            TempData["MESSAGE"] = "Account has been approved successfully";
            TempData["KEY"] = "success";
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

        [HttpGet]
        public async Task<IActionResult> AssignHouseholds(int id, ThirdPartyViewModel vm)
        {

            if (id == 0)
            {
                return NotFound();
            }

            vm.Enumerator = await _context.Enumerators
               .Include(i => i.ModifiedBy)
               .Include(i => i.Role)
               .Include(i => i.Supervisor)
               .Include(i => i.RegistrationCentre)
               .Include(i => i.ApprovedBy)
               .Where(x => x.Id == id)
               .OrderByDescending(i => i.CreatedOn)
               .FirstOrDefaultAsync();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AssignHouseholds(ThirdPartyViewModel vm)
        {
            if (vm.NoOfHouseholds > 0)
            {

                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    EnumeratorId = vm.Id,
                    NoOfHouseholds = vm.NoOfHouseholds
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("AssignThirdPartyEnumeratorHouseholds", parameterList, 0).ConfigureAwait(false);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Third Party Sample Households assigned Successfully";
                    TempData["KEY"] = "Success";
                    return RedirectToAction(nameof(ShowAssignedQaHouseholds), new { id = vm.Id });
                }
                else
                {
                    TempData["Error"] = "There was an issue assigning enumerator households.  \n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return RedirectToAction(nameof(ShowAssignedQaHouseholds), new { id = vm.Id });
                }
            }
            else
            {
                TempData["Error"] = "Please Indicate the No of Housheolds to be Assigned to the Enumerator\n";
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ShowAssignedQaHouseholds(int id, ThirdPartyViewModel vm)
        {
            var user = User.GetUserId();

            vm.Enumerator = await _context.Enumerators.Where(i => i.Id == id).FirstOrDefaultAsync();

            var partneruser = await _context.PartnerUsers.Include(x => x.Partner.PartnerType).Where(p => p.UserId == user).FirstOrDefaultAsync();

            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view Enumerator Households";
                return RedirectToAction(nameof(Index));
            }

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            Expression<Func<AssignedThirdPartyEnumeratorHouseholdsView, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.ApplicantFullName))
            {
                filter = filter.And(i => i.ApplicantFullName.Contains(vm.ApplicantFullName));
            }
            if (!string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            }
            if (!string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Srn == vm.Srn);
            }
            if (vm.DistrictId != null && vm.DistrictId > 0)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.StateId != null && vm.StateId > 0)
            {
                filter = filter.And(i => i.StateId == vm.StateId);
            }
            if (vm.CommunityId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null && vm.RegionId > 0)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
            }

            vm.EnumeratorAssignedHouseholds = await _context.AssignedThirdPartyEnumeratorHouseholdsView
                  .OrderByDescending(i => i.HouseholdId)
                  .Where(i => i.PartnerId == vm.Enumerator.PartnerId && i.EnumeratorId == id && i.Status == "Assigned")
                  .Where(filter)
                  .ToPagedListAsync(page, pageSize);


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            return View(vm);
        }



        [HttpGet]
        public async Task<IActionResult> RegisteredHouseholds(int id, ThirdPartyViewModel vm)
        {

            var user = User.GetUserId();

            vm.Enumerator = await _context.Enumerators.Where(i => i.Id == id).FirstOrDefaultAsync();

            var partneruser = await _context.PartnerUsers.Include(x => x.Partner.PartnerType).Where(p => p.UserId == user).FirstOrDefaultAsync();

            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view Enumerator Households";
                return RedirectToAction(nameof(Index));
            }

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            Expression<Func<RegisteredThirdPartyEnumeratorHouseholdsView, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.ApplicantFullName))
            {
                filter = filter.And(i => i.ApplicantFullName.Contains(vm.ApplicantFullName));
            }
            if (!string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            }
            if (!string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Srn == vm.Srn);
            }
            if (vm.DistrictId != null && vm.DistrictId > 0)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.StateId != null && vm.StateId > 0)
            {
                filter = filter.And(i => i.StateId == vm.StateId);
            }
            if (vm.CommunityId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null && vm.RegionId > 0)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
            }

            vm.RegisteredEnumeratorAssignedHouseholds = await _context.RegisteredThirdPartyEnumeratorHouseholdsView
                  .OrderByDescending(i => i.HouseholdId)
                  .Where(i => i.PartnerId == vm.Enumerator.PartnerId && i.EnumeratorId == id && i.Status == "Assigned")
                  .Where(filter)
                  .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(_context.States, "Id", "Name", vm.StateId);

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> UnAssignHousehold(int id, ThirdPartyViewModel vm)
        {
            vm.EnumeratorAssignedHousehold = await _context.AssignedThirdPartyEnumeratorHouseholdsView
                  .OrderByDescending(i => i.HouseholdId)
                  .Where(i => i.Status == "Assigned" && i.Id == id)
                  .FirstOrDefaultAsync();
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> UnAssignHouseholdConfirmed(int id, ThirdPartyViewModel vm)
        {
            vm.EnumeratorAssignedHousehold = await _context.AssignedThirdPartyEnumeratorHouseholdsView
                  .OrderByDescending(i => i.HouseholdId)
                  .Where(i => i.Status == "Assigned" && i.Id == id)
                 .FirstOrDefaultAsync();

            if (vm.EnumeratorAssignedHousehold == null)
            {
                return NotFound();
            }

            var parameterList = new
            {
                UserId = User.GetUserId(),
                EnumeratorId = vm.EnumeratorAssignedHousehold.EnumeratorId,
                Id = vm.Id
            };

            var response = await _genericService.QuerySingleOrDefaultAsync<int>("UnAssignThirdPartyEnumeratorHouseholds", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                TempData["MESSAGE"] = "Third Party Sample Households  has been unassigned Successfully. Please proceed to assign the Household to another Enumerator";
                TempData["KEY"] = "Success";
                return RedirectToAction(nameof(ShowAssignedQaHouseholds), new { id = vm.EnumeratorAssignedHousehold.EnumeratorId });
            }
            else
            {
                TempData["Error"] = "There was an issue unassigning enumerator households  \n" + response.Msg;
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(ShowAssignedQaHouseholds), new { id = vm.EnumeratorAssignedHousehold.EnumeratorId });
            }

        }
    }
}