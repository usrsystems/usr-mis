using System.Collections.Generic;
using USR.Business.Models;

namespace USR.Web.Areas.Admin.Controllers
{


    [Area("Admin")]
    [Authorize]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _uow;
        private readonly IEmailService _emailService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly EnumeratorService _enumeratorService;
        private readonly ILogService _logService;
        private readonly IConfiguration _config;
        private readonly GenericService _genericService;

        public UsersController(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            IUnitOfWork uow,
            IEmailService emailService
            , IConfiguration configuration
            , EnumeratorService enumeratorService
            , IDBService dbService
            , ILogService logService,
            GenericService genericService,
            IUserService userService
            )
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _uow = uow;
            _emailService = emailService;
            _dbService = dbService;
            _logService = logService;
            _config = configuration;
            _genericService = genericService;
            _userService = userService;
            _enumeratorService = enumeratorService;
        }


        public readonly List<string> _mobileRoles = new() { "Enumerator", "Supervisor" };

        public readonly string[] _partnerUsers = new string[]
        {
            "Data Collection Partner User",
            "DCDM",
            "QADM",
            "QA Partner User",
            "Partner User"
        };
        public readonly string[] _partnerDctUsers = new string[]
        {
            "Outreach Officer",
            "Supervisor",
            "Enumerator"
        };
        public readonly Dictionary<string, string[]> _partnerUsersCreationAllowList = new Dictionary<string, string[]>
        { // These are role Codes. No need to rename if changing Role.Name
            { "Ops Manager", new string[] { "Ops Spec", "DOC" } },
            { "Ops Spec", new string[] { "Ops Spec", "DOC" } },
            { "Data Collection Partner User", new string[] { "DCDM" } },
            { "QA Partner User", new string[] { "QADM" } },
            { "Security Firm User", new string[] { "Security Firm Representative" } }
        };

        public readonly Dictionary<string, string[]> _partnerTypeToUserGroups = new Dictionary<string, string[]>
        { // Mapping "Role.Code"s to the PartnerType.Code it has to be linked to 
            { "DATACOLLECTION", new string[] { "DCDM", "Data Collection Partner User" } },
            { "QUALITYASSURANCE", new string[] { "QADM", "QA Partner User" } }
        };


        [Permission("USERS:VIEW")]
        public async Task<ActionResult> Index(ListUserViewModel vm)
        {
            Expression<Func<ApplicationUser, bool>> filter = i => !_mobileRoles.Contains(i.Role.Code);

            if (!string.IsNullOrEmpty(vm.Email))
            {
                filter = filter.And(i => i.UserName.Contains(vm.Email));
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(h =>
                    h.FirstName.ToLower().Contains(vm.Name.ToLower())
                    || h.MiddleName.ToLower().Contains(vm.Name.ToLower()) ||
                    h.LastName.ToLower().Contains(vm.Name.ToLower())
                );
            }
            if (vm.RoleCode != null)
            {
                filter = filter.And(i => i.Role.Code == vm.RoleCode);
            }
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            Expression<Func<ApplicationRole, bool>> rolesFilter = x => true;

            var partnerId = User.GetPartnerId();
            if (partnerId != null)
            {
                var userRole = User.GetRoleCode();
                string[] partnerUsers = new string[] { };
                if (_partnerUsersCreationAllowList.ContainsKey(userRole))
                {
                    vm.CanManageRoles = _partnerUsersCreationAllowList.GetValueOrDefault(userRole);
                    partnerUsers = _partnerUsers.Where(i => vm.CanManageRoles.Contains(i)).ToArray();
                }
                filter = filter.And(i => _context.PartnerUsers
                    .Where(p => p.PartnerId == partnerId)
                    .Select(p => p.UserId).Contains(i.Id));
                rolesFilter = rolesFilter.And(x => partnerUsers.Contains(x.Code));
            }
            

            var model = new ListUserViewModel()
            {
                Users = await _context.Users
                .Include(x => x.Role)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize),
            };
            var rolesArray = await _roleManager.Roles
                .Where(i => !_mobileRoles.Contains(i.Code))
                .Where(rolesFilter)
                .Select(i => new { i.Code, i.Name })
                .OrderBy(i => i.Name)
                .ToListAsync();
            ViewData["Role"] = new SelectList(rolesArray, "Code", "Name");

            return View(model);
        }


        [Permission("USERS:ENTRY")]
        public async Task<ActionResult> Create()
        {
            RegisterViewModel vm = new();
            var partnerId = User.GetPartnerId();
            var userRole = User.GetRoleCode();
            var accessLevel = User.GetAccessLevelId();

            if (accessLevel.Equals("N"))
            {
                ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            }
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
                ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            }


            var partnerUsers = _partnerUsers;
            if (_partnerUsersCreationAllowList.ContainsKey(userRole))
            {
                partnerUsers = _partnerUsers.Where(i => _partnerUsersCreationAllowList.GetValueOrDefault(userRole).Contains(i)).ToArray();
            }

            var rolesArray = await _roleManager.Roles
                .Where(i => !_mobileRoles.Contains(i.Code))
                .Where(i => partnerUsers.Contains(i.Code) || partnerId == null)
                .Select(i => new { i.Code, i.Name })
                .OrderBy(i => i.Name)
                .ToListAsync();

            ViewData["Roles"] = new SelectList(rolesArray, "Code", "Name");
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, Name = i.PartnerName }).ToListAsync(), "Id", "Name", partnerId);
            ViewData["PartnerUsers"] = partnerUsers;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("USERS:ENTRY")]
        public async Task<ActionResult> Create(RegisterViewModel vm)
        {
            var partnerId = User.GetPartnerId();
            if (partnerId != null)
            {
                vm.PartnerId = partnerId;
            }
            else
            {
                if (_partnerUsers.Contains(vm.RoleCode) && vm.PartnerId == null)
                {
                    ModelState.AddModelError("PartnerId", "Please select Partner");
                }
                //if (!_partnerUsers.Contains(vm.RoleCode) && vm.PartnerId != null)
                //{
                //    ModelState.AddModelError("PartnerId", "Only Partner Users can have a partner");
                //}
            }
                
            var hasError = false;

            try
            {
                // Check User access levels
                var accessLevel = await _context.Roles
                    .Include(i => i.AccessLevel)
                    .Where(i => i.Code == vm.RoleCode)
                    .Select(i => i.AccessLevel.Code)
                    .SingleAsync();

                switch (accessLevel)
                {
                    // National Level
                    case "N" when (vm.StateId != null || vm.RegionId != null || vm.DistrictId != null):
                        hasError = true;
                        ModelState.AddModelError("", "A National user cannot have State / Region / District defined");
                        break;
                    // National Level
                    case "R":
                        {
                            if (vm.DistrictId != null)
                            {
                                hasError = true;
                                ModelState.AddModelError("DistrictId", "A Regional user cannot have District defined");
                            }
                            if (vm.RegionId == null)
                            {
                                hasError = true;
                                ModelState.AddModelError("RegionId", "Please select Region");
                            }

                            break;
                        }
                    // National Level
                    case "D" when vm.DistrictId == null:
                        hasError = true;
                        ModelState.AddModelError("DistrictId", "Please select District");
                        break;
                }
            }
            catch
            {
                hasError = true;
                ModelState.AddModelError("", "Please select a role");
            }
            var userRole = User.GetRoleCode();
            if (_partnerUsersCreationAllowList.ContainsKey(userRole))
            {
                if (!_partnerUsersCreationAllowList.GetValueOrDefault(userRole).Contains(vm.RoleCode))
                {
                    hasError = true;
                    ModelState.AddModelError("", "You are not allowed to create that user group");
                }
            }
            var roleToAdd = await _context.Roles.Where(i => i.Code == vm.RoleCode).FirstOrDefaultAsync();
            if (vm.PartnerId != null)
            {
                var partnerType = await _context.Partners.Where(i => i.Id == vm.PartnerId).Select(i => i.PartnerType.Code).FirstOrDefaultAsync();
                if (!_partnerTypeToUserGroups.GetValueOrDefault(partnerType).Contains(vm.RoleCode))
                {
                    hasError = true;
                    ModelState.AddModelError("", $"The selected partner cannot have users in the {vm.RoleCode} user group");
                }
            }
            
            //check duplicate emails and phone numbers
            if (_context.Users.Any(i => i.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "Email already exists");
            }
            if (_context.Users.Any(i => i.PhoneNumber == vm.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "Phone number already exists");
            }

            if (ModelState.IsValid && !hasError)
            {
                var user = new ApplicationUser();
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<RegisterViewModel, ApplicationUser>();
                }).CreateMapper().Map(vm, user);


                if (string.IsNullOrEmpty(vm.Password))
                    vm.Password = _dbService.GeneratePassword(6);

                user.PasswordChangedOn = null;
                user.CreatedOn = DateTime.Now;
                user.LockoutEnabled = true;
                user.PhoneNumberConfirmed = false;
                user.EmailConfirmed = false;
                user.CreatedById = User.GetUserId();
                user.UserName = vm.Email;
                user.DateOfBirth = vm.DateOfBirth;
                user.ExpiryDate = vm.ExpiryDate;
                user.UserStateId = vm.StateId;
                user.UserRegionId = vm.RegionId;
                user.IsActive = true;
                user.IsApproved = true;

                var result = await _userManager.CreateAsync(user, vm.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, roleToAdd.Name);
                    user.RoleId = roleToAdd.Id;
                    _context.Update(user);
                    user.LastPasswordChangedDate = null;

                  //  _logService.FileLog("USRCred", "Email : " + user.Email + " \n PWD: " + vm.Password, false);

                    if (vm.RoleCode.Equals("Supervisor") || vm.RoleCode.Equals("Enumerator"))
                    {
                        var guid = Guid.NewGuid().ToString();

                        var password = _enumeratorService.GeneratePin(4);
                        var enumerator = new Enumerator();
                        new MapperConfiguration(cfg => { cfg.CreateMap<CreateEnumeratorViewModel, Enumerator>(); }).CreateMapper().Map(vm, enumerator);

                        enumerator.Username = _enumeratorService.GeneratePin(6);
                        enumerator.RoleId = (await _context.Roles.SingleAsync(i => i.Name == vm.RoleCode)).Id;
                        enumerator.Email = vm.Email;
                        enumerator.UserId = user.Id;
                        enumerator.SecurityStamp = guid;
                        enumerator.PasswordChangedOn = null;
                        enumerator.DateOfBirth = vm.DateOfBirth;
                        enumerator.ExpiryDate = vm.ExpiryDate;
                        enumerator.CreatedOn = DateTime.Now;
                        enumerator.CreatedById = User.GetUserId();
                        enumerator.PasswordHash = EasyMD5.Hash(password);
                        enumerator.IsApproved = true;
                        enumerator.IsActive = true;

                        await _genericService.AddAsync(enumerator);

                        if ((await _context.Roles.FindAsync(enumerator.RoleId)).Name.Equals("Supervisor"))
                        {
                            var regPoint = await _context.RegistrationCentres.FindAsync(enumerator.RegistrationCentreId);
                            regPoint.SupervisorId = enumerator.Id;
                            await _genericService.UpdateAsync(regPoint);
                        }
                    }
                    else if (vm.PartnerId != null)
                    {
                        var partnerUser = new PartnerUser
                        {
                            PartnerId = vm.PartnerId.Value,
                            UserId = user.Id,
                            FirstName = vm.FirstName,
                            SecondName = vm.MiddleName,
                            ThirdName = vm.LastName,
                            FourthName = vm.FourthName,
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

                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = user.Id, code = code },
                        protocol: Request.Scheme);

                    await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                    {
                        Subject = "Welcome and Confirm your account",
                        FirstName = user.FirstName,
                        To = user.Email,
                        Email = new ConfirmEmail()
                        {
                            Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                            PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                            ConfirmationLink = callbackUrl,
                            UserName = user.UserName,
                            Password = vm.Password,
                            FirstName = user.FirstName,
                        }
                    });


                    TempData["Message"] = "User information saved and password sent to the email.";
                    return RedirectToAction("Index");
                }
                AddErrors(result);
            }
            var rolesArray = _roleManager.Roles
                .Where(i => !_mobileRoles.Contains(i.Code))
                .Where(i => _partnerUsers.Contains(i.Code) || partnerId == null)
                .OrderBy(i => i.Name).ToList();
           
            var partnerUsers = _partnerUsers;
            if (_partnerUsersCreationAllowList.ContainsKey(userRole))
            {
                partnerUsers = partnerUsers.Where(i => _partnerUsersCreationAllowList.GetValueOrDefault(userRole).Contains(i)).ToArray();
            }

            ViewData["Roles"] = new SelectList(rolesArray, "Code", "Name", vm.RoleCode);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, Name = i.PartnerName }).ToListAsync(), "Id", "Name");
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewBag.RegionId = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewBag.DistrictId = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["PartnerUsers"] = partnerUsers;
            return View(vm);
        }

        [Permission("USERS:ACTIVATION")]
        public async Task<ActionResult> Activate(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _context.Users
                .Include(i => i.Role)
                .SingleAsync(i => i.Id == id);

            return View(user);
        }

        [Permission("USERS:ACTIVATION")]
        [HttpPost]
        public async Task<ActionResult> ActivateConfirmed(string id)
        {
            try
            {
                var newId = await _userService.ActivateUser(id);
                //var password = _userService.GeneratePassword(8);
                var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == id);
                TempData["MESSAGE"] = "The User Activation was completed Successfully.";
                TempData["KEY"] = "success";

                await _emailService.SendEmailAsync(
                    new EmailViewModel<ActivateUserEmail>
                    {

                        Email = new ActivateUserEmail
                        {
                            FirstName = user.FirstName,
                            Title = $"Account Activated{_config.GetSection("HostingSettings:SystemName").Value}",
                            PortalLink = _config["HostingSettings:SystemName"]!
                        },
                        To = user.Email,
                        Subject = $"Account Activated {_config.GetSection("HostingSettings:SystemName").Value} ",
                        FirstName = user.FirstName,
                    });
            }
            catch (Exception)
            {
                TempData["MESSAGE"] = "The user was not Activated. Kindly try again later";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Index");
        }

        [Permission("USERS:DEACTIVATION")]
        public async Task<ActionResult> Deactivate(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _context.Users
                .Include(i => i.Role)
                .SingleAsync(i => i.Id == id);

            return View(user);
        }

        [Permission("USERS:DEACTIVATION")]
        [HttpPost]

        public async Task<ActionResult> DeactivateConfirmed(string id)
        {
            try
            {
                var newId = await _userService.DeactivateUser(id);
                var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == id);
                await _emailService.SendEmailAsync(
                    new EmailViewModel<DeactivateUserEmail>
                    {
                        Email = new DeactivateUserEmail
                        {
                            FirstName = user.FirstName,
                            Title = $"Account Deactivated{_config.GetSection("HostingSettings:SystemName").Value}",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = user.Email,
                        Subject = $"Account Deactivated {_config.GetSection("HostingSettings:SystemName").Value} ",
                        FirstName = user.FirstName,
                    });
                TempData["MESSAGE"] = "Account deactivation completed successfully.";
                TempData["KEY"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                TempData["KEY"] = "danger";
            }

            return RedirectToAction("Index");
        }

        [Permission("USERS:VIEW")]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(i => i.Role)
                .Include(i => i.District.Region.State)
                .Include(i => i.ApprovedBy)
                .SingleAsync(i => i.Id == id);
            if (user.RegistrationPointId != null)
                ViewBag.RegistrationCentre = await _context.RegistrationCentres
                    .Where(i => i.Id == user.RegistrationPointId)
                    .Select(i => i.Name)
                    .FirstAsync();

            return View(user);
        }

        [Permission("USERS:MODIFIER")]
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            ApplicationUser user = await _context.Users
                .Include(i => i.Role)
                .Include(i => i.District.Region)
                .SingleOrDefaultAsync(i => i.Id == id);

            if (user == null)
            {
                return NotFound();
            }
            var vm = new EditUserViewModel();

            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ApplicationUser, EditUserViewModel>();
            }).CreateMapper().Map(user, vm);

            vm.RegionId = user.UserRegionId;
            vm.StateId = user.UserStateId;
            var rolesArray = await _context.Roles.Where(i => !_mobileRoles.Contains(i.Name)).OrderBy(i => i.Name).ToListAsync();

            ViewBag.Roles = new SelectList(rolesArray, "Name", "Name", user.Role.Name);
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewBag.RegionId = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewBag.DistrictId = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewBag.RegistrationPointId = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPointId);

            return View(vm);
        }

        [HttpPost]
        [Permission("USERS:MODIFIER")]
        public async Task<IActionResult> Edit(EditUserViewModel vm)
        {
            var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == vm.Id);
            var oldRoleId = user.RoleId;
            var oldRole = await _context.Roles.FindAsync(oldRoleId);

            try
            {

                var accessLevel = await _context.Roles.Include(i => i.AccessLevel).Where(i => i.Name == vm.RoleName).Select(x => x.AccessLevel.Code).SingleAsync();
                var hasError = false;
                switch (accessLevel)
                {
                    // National Level
                    case "N" when (vm.StateId != null || vm.RegionId != null || vm.DistrictId != null):
                        hasError = true;
                        TempData["Info"] = "A National user cannot have State / Region / District defined";
                        break;
                    // National Level
                    case "R":
                        {
                            if (vm.DistrictId != null)
                            {
                                hasError = true;
                                TempData["Info"] = "A Regional user cannot have District defined";
                            }
                            if (vm.RegionId == null)
                            {
                                hasError = true;
                                TempData["Info"] = "Please select Region";
                            }

                            break;
                        }
                    // National Level
                    case "D" when vm.DistrictId == null:
                        hasError = true;
                        TempData["Info"] = "Please select District";
                        break;
                }
                if (ModelState.IsValid && !hasError)

                {
                    new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<EditUserViewModel, ApplicationUser>();
                    }).CreateMapper().Map(vm, user);
                    user.UserStateId = vm.StateId;
                    user.UserRegionId = vm.RegionId;
                    user.UserName = vm.Email;
                    user.NormalizedUserName = vm.Email.ToUpper();
                    user.Email = vm.Email;
                    user.IsLocked =false;
                    user.NormalizedEmail = vm.Email.ToUpper();
                    user.ModifiedById = User.GetUserId();
                    user.ModifiedOn = DateTime.Now;

                    if (oldRole == null || !oldRole.Name.Equals(vm.RoleName))
                    {
                        if (oldRole != null)
                        {
                            await _userManager.RemoveFromRoleAsync(user, oldRole.Name);
                        }
                        user.RoleId = (await _context.Roles.SingleAsync(i => i.Name == vm.RoleName)).Id;
                        await _userManager.AddToRoleAsync(user, vm.RoleName);
                    }
                    await _genericService.UpdateAsync(user);
                    await _dbService.AuditTrailAsync(new AuditTrail
                    {
                        UserId = $"{User.GetUserId()}",
                        TableName = "AspNetUsers",
                        ChangeType = "Update",
                        NewValue = $"{JsonConvert.SerializeObject(user)}",
                        Description = $"{JsonConvert.SerializeObject("User Modified Successfully")}"
                    }, true);
                    TempData["Message"] = "The User was modified successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["MESSAGE"] = "The User Editing failed. " + ex.Message;
                TempData["KEY"] = "danger";
            }




            var rolesArray = await _context.Roles.Where(i => !_mobileRoles.Contains(i.Name)).OrderBy(i => i.Name).ToListAsync();

            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Any())
            {
                var userRole = userRoles[0];
                ViewBag.Roles = new SelectList(rolesArray, "Name", "Name", userRole);

            }
            else
            {
                ViewBag.Roles = new SelectList(rolesArray, "Name", "Name");
            }
            return View(vm);
        }

        public async Task<ActionResult> ChangePassword(string id)
        {
            var user = await _context.Users.SingleAsync(i => i.Id == id);
            var model = new ResetPasswordViewModel { Email = user.Email, Id = id };
            return View(model);
        }

        [Permission("USERS:MODIFIER")]
        [HttpPost]
        public async Task<ActionResult> ChangePassword(ResetPasswordViewModel model)
        {
            var password = "";
            try
            {
                password = _userService.GeneratePassword(8);
                var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == model.Id);
                await _userManager.RemovePasswordAsync(user);
                var result = await _userManager.AddPasswordAsync(user, password);

                if (result.Succeeded)
                {
                    //_logService.FileLog("USRCred", "Email : " + user.Email + " \n PWD: " + password, false);
                    user.PasswordChangedOn = null;
                    user.LockoutEnabled = true;
                    user.AccessFailedCount = 0;
                    user.LockoutEnd = null;

                    _context.Users.Update(user);
                    await _context.SaveChangesAsync();
                    await _dbService.AuditTrailAsync(new AuditTrail
                    {
                        UserId = $"{User.GetUserId()}",
                        TableName = "AspNetUsers",
                        ChangeType = "Update",
                        NewValue = $"{JsonConvert.SerializeObject(user)}",
                        Description = $"{JsonConvert.SerializeObject("Password changed successfully")}",
                    }, true);

                    await _emailService.SendEmailAsync(new EmailViewModel<ChangePasswordEmail>
                    {
                        Email = new ChangePasswordEmail
                        {
                            FirstName = user.FirstName,
                            Password = password,
                            Title = $"Password Changed {_config.GetSection("HostingSettings:SystemName").Value}",
                            PortalLink = _config.GetSection("HostingSettings:SystemLink").Value
                        },
                        To = user.Email,
                        Subject = $"Password Changed {_config.GetSection("HostingSettings:SystemName").Value} -  Confirm your account",

                    }).ConfigureAwait(true);

                    TempData["Message"] = "Password reset successfully and an email sent to the user.";

                    return RedirectToAction(nameof(Index));
                }
                TempData["Error"] = result.ToString();
            }
            catch (Exception ex)
            {
                TempData["Error"] = password + " " + ex.ToString();
                return View("ChangePasswordError", new { model.Id });
            }
            return View("ChangePasswordError", new { model.Id });
        }

        [Permission("USERS:DEACTIVATION")]
        [HttpPost]
        public async Task<ActionResult> Lockout(string id)
        {
            var newId = _userService.LockUser(id);

            var u = await _userManager.FindByIdAsync(id);
            await _dbService.AuditTrailAsync(new AuditTrail
            {
                UserId = $"{User.GetUserId()}",
                TableName = "AspNetUsers",
                ChangeType = "Update",
                NewValue = $"{JsonConvert.SerializeObject(u)}",
                Description = "User Locked Out Successfully"
            }, true);

            return RedirectToAction("Details", new { id = newId });
        }

        [Permission("USERS:MODIFIER")]
        public async Task<ActionResult> ResendActivationEmail(string id)
        {
            var user = await _context.Users.FindAsync(id);
            var model = new ResendActivationLinkViewModel
            {
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber
            };
            return View(model);
        }

        [HttpPost]
        [Permission("USERS:MODIFIER")]
        public async Task<ActionResult> ResendActivationEmail(string id, ResendActivationLinkViewModel model)
        {
            try
            {
                var password = _userService.GeneratePassword(8);
                var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == id);
                var hashedPassword = _userManager.PasswordHasher.HashPassword(user, password);
                user.PasswordChangedOn = DateTime.Now;
                user.PasswordHash = hashedPassword;
                user.PasswordChangedOn = null;
                user.AccessFailedCount = 0;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user).ConfigureAwait(true);

                await _dbService.AuditTrailAsync(new AuditTrail
                {
                    UserId = $"{User.GetUserId()}",
                    TableName = "AspNetUsers",
                    ChangeType = "Update",
                    NewValue = $"{JsonConvert.SerializeObject(user)}",
                    Description = "User Resend Email Successfully"
                }, true);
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

                        UserName = user.Email,
                        Password = password,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        ConfirmationLink = callbackUrl,

                        Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                    },
                    To = user.Email,
                    Subject = "Welcome and Confirm your account",
                }).ConfigureAwait(true);

                TempData["MESSAGE"] = "The Email has been sent Successfully";
                TempData["KEY"] = "success";
            }
            catch (Exception e)
            {
                TempData["MESSAGE"] = "The Email has not been sent." + e.Message;
                TempData["KEY"] = "danger";
            }

            return View(model);
        }

        [HttpPost]
        [Permission("USERS:ACTIVATION")]
        public async Task<ActionResult> Unlock(string id)
        {
            var newId = _userService.UnLockUser(id);
            var password = _userService.GeneratePassword(8);
            var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == id);
            var hashedPassword = _userManager.PasswordHasher.HashPassword(user, password);
            user.PasswordChangedOn = DateTime.Now;
            user.PasswordHash = hashedPassword;
            user.PasswordChangedOn = null;

            _genericService.Update(user);

            var tEmail = new Thread(() => _emailService.SendEmailAsync(new EmailViewModel<UnlockUserEmail>
            {
                Email = new UnlockUserEmail
                {
                    FirstName = user.FirstName,
                    Password = password,
                    Title = "Your Account has been Unlocked" + _config.GetSection("HostingSettings:SystemName").Value,
                },
                To = user.Email,
                Subject = "Your Account has been Unlocked " + _config.GetSection("HostingSettings:SystemName").Value
+ " ",
            })
            );
            tEmail.Start();

            await _dbService.AuditTrailAsync(new AuditTrail
            {
                UserId = $"{User.GetUserId()}",
                TableName = "AspNetUsers",
                ChangeType = "Update",
                NewValue = $"{JsonConvert.SerializeObject(user)}",
                Description = $"{JsonConvert.SerializeObject("User Unlocked Successfully")}",
            }, true);
            return RedirectToAction("Details", new { id = newId });
        }
        public async Task<ActionResult> Approve(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var user = await _context.Users
                .Include(i => i.Role)
                .SingleAsync(i => i.Id == id);

            return View(user);
        }

        [HttpPost]
        [Permission("USERS:APPROVAL")]
        public async Task<ActionResult> ApproveConfirmed(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.SingleAsync(i => i.Id == id);
            user.IsApproved = true;
            user.ApprovedById = User.GetUserId();
            user.ApprovedOn = DateTime.UtcNow;
            await _genericService.UpdateAsync(user);

            //send email confirmation
            await _emailService.SendEmailAsync(new EmailViewModel<ApprovedEmail>
            {
                Email = new ApprovedEmail
                {
                    FirstName = user.FirstName,
                    PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                    Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                    PortalLink = _config.GetSection("HostingSettings:SystemLink").Value,
                    Approver = User.GetDisplayName()
                },
                To = user.Email,
                Subject = "USR Account Approved",
                FirstName = user.FirstName,
            }).ConfigureAwait(true);


            TempData["MESSAGE"] = "Account has been approved successfully";
            TempData["KEY"] = "success";
            return RedirectToAction(nameof(Index));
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