namespace USR.WEB.Areas.ThirdParty.Controllers
{

    [Area("ThirdParty")]
    [Permission("THIRD PARTY USERS")]
    [Authorize]
    public class ThirdPartyUsersController : Controller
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

        public ThirdPartyUsersController(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager, IUnitOfWork uow, IEmailService emailService, IConfiguration configuration, EnumeratorService enumeratorService, IDBService dbService, ILogService logService, GenericService genericService, IUserService userService)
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


        [Permission("THIRD PARTY USERS:VIEW")]
        public async Task<ActionResult> Index(ListUserViewModel vm)
        {
            var user = User.GetUserId();
            var partner = await _context.PartnerUsers.FirstOrDefaultAsync(i => i.UserId == user);

            Expression<Func<PartnerUser, bool>> filter = x => true;

            if (partner != null)
            {
                filter = filter.And(i => i.PartnerId == partner.PartnerId);
            }
            else
            {
                filter = filter.And(x => x.Partner.PartnerType.Code == "QUALITYASSURANCE");
            }

            if (!string.IsNullOrEmpty(vm.Email))
            {
                filter = filter.And(i => i.User.UserName.Contains(vm.Email));
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(h => h.User.FirstName.ToLower().Contains(vm.Name.ToLower())
                    || h.User.MiddleName.ToLower().Contains(vm.Name.ToLower())
                    || h.User.LastName.ToLower().Contains(vm.Name.ToLower())
                );
            }
            if (vm.RoleName != null)
            {
                var usersInRoles = await _userManager.GetUsersInRoleAsync(vm.RoleName);
                var userIds = usersInRoles.Select(i => i.Id);
                filter = filter.And(i => userIds.Contains(i.UserId));
            }
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 20;

            ViewBag.PageSize = this.GetPager(vm.PageSize);


            vm.PartnerUsers = await _context.PartnerUsers
                    .Include(x => x.Partner)
                    .ThenInclude(x => x.PartnerType)
                    .Include(x => x.User)
                    .ThenInclude(x => x.Role)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize);

            var rolesArray = await _roleManager.Roles.OrderBy(i => i.Name).Select(i => new { i.Name }).ToListAsync();
            ViewData["Role"] = new SelectList(rolesArray, "Name", "Name");

            return View(vm);
        }


        [HttpGet]
        [Permission("THIRD PARTY USERS:CREATE")]
        public async Task<ActionResult> Create()
        {

            var user = User.GetUserId();

            var partner = await _context.PartnerUsers.FirstOrDefaultAsync(i => i.UserId == user);
            var rolesArray = await _roleManager.Roles.OrderBy(i => i.Name).ToListAsync();
            ViewData["Roles"] = new SelectList(rolesArray, "Name", "Name");
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            if (partner != null)
            {
                ViewBag.PartnerId = new SelectList(await _context.Partners.Where(i => i.Id == partner.PartnerId).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", partner.PartnerId);
            }
            else
            {
                ViewBag.PartnerId = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            }
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("THIRD PARTY USERS:CREATE")]
        public async Task<ActionResult> Create(RegisterViewModel vm)
        {

            var logedinuser = User.GetUserId();

            var partner = await _context.PartnerUsers.FirstOrDefaultAsync(i => i.UserId == logedinuser);

            if (partner == null)
            {
                partner = await _context.PartnerUsers.FirstOrDefaultAsync(i => i.Id == vm.PartnerId);
            }

            // Check User access levels
            var accessLevel = await _context.Roles.Include(i => i.AccessLevel).Where(i => i.Name == vm.RoleName).Select(i => i.AccessLevel.Code).FirstOrDefaultAsync();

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
                user.UserStateId = vm.StateId;
                user.UserRegionId = vm.RegionId;

                var result = await _userManager.CreateAsync(user, vm.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, vm.RoleName);
                    user.RoleId = await _context.Roles.Where(i => i.Name == vm.RoleName).Select(x => x.Id).SingleAsync();
                    _context.Update(user);
                    user.LastPasswordChangedDate = null;
                    _logService.FileLog("USRCred", "Email : " + user.Email + " \n PWD: " + vm.Password, false);
                    if (vm.RoleName.Equals("Third Party Supervisor") || vm.RoleName.Equals("Third Party Enumerator"))
                    {
                        var guid = Guid.NewGuid().ToString();

                        var password = _enumeratorService.GeneratePin(4);
                        var enumerator = new Enumerator();

                        new MapperConfiguration(cfg => { cfg.CreateMap<CreateEnumeratorViewModel, Enumerator>(); })
                            .CreateMapper().Map(vm, enumerator);

                        enumerator.Username = _enumeratorService.GeneratePin(6);
                        enumerator.RoleId = (await _context.Roles.SingleAsync(i => i.Name == vm.RoleName)).Id;
                        enumerator.Email = vm.Email;
                        enumerator.UserId = user.Id;
                        enumerator.SecurityStamp = guid;
                        enumerator.PasswordChangedOn = null;
                        enumerator.CreatedOn = DateTime.Now;
                        enumerator.CreatedById = User.GetUserId();
                        enumerator.PasswordHash = EasyMD5.Hash(password);
                        enumerator.IsApproved = true;
                        enumerator.IsActive = true;

                        await _genericService.AddAsync(enumerator);

                        if (await _context.Roles.Where(i => i.Id == enumerator.RoleId).Select(i => i.Name).FirstOrDefaultAsync() == "Third Party Supervisor")
                        {
                            var regPoint = await _context.RegistrationCentres.FindAsync(enumerator.RegistrationCentreId);
                            regPoint.SupervisorId = enumerator.Id;
                            await _genericService.UpdateAsync(regPoint);
                        }
                    }
                    else
                    {
                        var partnerUser = new PartnerUser
                        {
                            UserId = user.Id,
                            PartnerId = vm.PartnerId,
                            IsActive = true,
                            FirstName = vm.FirstName,
                            MiddleName = vm.LastName,
                            Surname = vm.MiddleName,
                            Telephone = vm.PhoneNumber,
                            Email = vm.Email

                        };
                        await _genericService.AddAsync(partnerUser);

                    }

                    // Save the changes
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
                            Password = vm.Password,
                            FirstName = user.FirstName,
                        }
                    });


                    TempData["Message"] = "User information saved and password sent to the email.";
                    return RedirectToAction("Index");
                }
            }
            var rolesArray = await _roleManager.Roles.OrderBy(i => i.Name).ToListAsync();

            ViewData["Roles"] = new SelectList(rolesArray, "Name", "Name", vm.RoleName);

            if (partner != null)
            {
                ViewBag.PartnerId = new SelectList(await _context.Partners.Where(i => i.Id == partner.PartnerId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", partner.PartnerId);
            }
            else
            {
                ViewBag.PartnerId = new SelectList(await _context.Partners.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
                ViewBag.RegionId = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                ViewBag.DistrictId = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                ViewBag.RegistrationCentreId = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPointId);

            }

            return View(vm);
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
                .FirstOrDefaultAsync(i => i.Id == id);

            if (user.RegistrationPointId != null)
                ViewBag.RegistrationCentre = await _context.RegistrationCentres.Where(i => i.Id == user.RegistrationPointId).Select(i => i.Name).FirstOrDefaultAsync();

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
            var rolesArray = await _context.Roles.OrderBy(i => i.Name).Select(i => new { i.Name }).ToListAsync();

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
                    user.NormalizedEmail = vm.Email.ToUpper();
                    user.ModifiedById = User.GetUserId();
                    user.ModifiedOn = DateTime.Now;

                    if (oldRole == null || !oldRole.Name.Equals(vm.RoleName))
                    {
                        if (oldRole != null)
                        {
                            await _userManager.RemoveFromRoleAsync(user, oldRole.Name);
                        }
                        user.RoleId = await _context.Roles.Where(i => i.Name == vm.RoleName).Select(i => i.Id).FirstOrDefaultAsync();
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




            var rolesArray = await _context.Roles.OrderBy(i => i.Name).Select(i => new { i.Name }).ToListAsync();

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
                    _logService.FileLog("USRCred", "Email : " + user.Email + " \n PWD: " + password, false);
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

                    });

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

        [Permission("USERS:MODIFIER")]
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

        [Permission("USERS:ENTRY")]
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
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                await _dbService.AuditTrailAsync(new AuditTrail
                {
                    UserId = $"{User.GetUserId()}",
                    //Key1 = user.Id,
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
                });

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
        [Permission("USERS:MODIFIER")]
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
                Subject = "Your Account has been Unlocked " + _config.GetSection("HostingSettings:SystemName").Value + " ",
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
            });


            TempData["MESSAGE"] = "Account has been approved successfully";
            TempData["KEY"] = "success";
            return RedirectToAction(nameof(Index));
        }
    }
}
