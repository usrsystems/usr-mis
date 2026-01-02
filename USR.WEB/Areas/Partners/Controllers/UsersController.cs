namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM USERS:VIEW")]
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

        public UsersController(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager, IUnitOfWork uow, IEmailService emailService, IConfiguration configuration, EnumeratorService enumeratorService, IDBService dbService, ILogService logService, GenericService genericService, IUserService userService)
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


        [Permission("FIRM USER MANAGEMENT:VIEW")]
        public async Task<ActionResult> Index(ListUserViewModel vm)
        {
            var partnerId = User.GetPartnerId();
            Expression<Func<PartnerUser, bool>> filter = x => x.PartnerId == partnerId;

            if (!string.IsNullOrEmpty(vm.Email))
            {
                filter = filter.And(i => i.User.UserName.Contains(vm.Email));
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(h => h.User.FirstName.ToLower().Contains(vm.Name.ToLower()) || h.User.MiddleName.ToLower().Contains(vm.Name.ToLower()) || h.User.LastName.ToLower().Contains(vm.Name.ToLower()));
            }
            if (vm.RoleCode != null)
            {
                var usersInRoles = await _userManager.GetUsersInRoleAsync(vm.RoleCode);
                var userIds = usersInRoles.Select(i => i.Id);
                filter = filter.And(i => userIds.Contains(i.UserId));
            }
            vm.Page ??= 1;
            vm.PageSize ??= 10;

            vm.PartnerUsers = await _context.PartnerUsers
                .Include(x => x.User.Role)
                .Where(filter)
                .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);

            ViewData["Role"] = new SelectList(await _roleManager.Roles.Select(i => new { i.Name }).OrderBy(i => i.Name).ToListAsync(), "Name", "Name", vm.RoleCode);
            ViewData["PageSize"] = this.GetPager(vm.PageSize);

            return View(vm);
        }


        [Permission("FIRM USERS:VIEW")]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            PartnerUserViewModel model = new PartnerUserViewModel
            {
                User = await _context.Users.Include(i => i.Role).Include(i => i.District.Region.State).Include(i => i.ApprovedBy).FirstOrDefaultAsync(i => i.Id == id),
                PartnerUser = await _context.PartnerUsers.Include(x => x.Partner).SingleOrDefaultAsync(x => x.UserId == id)
            };

            if (model.User.RegistrationPointId != null)
                ViewBag.RegistrationCentre = await _context.RegistrationCentres.Where(r => r.Id == model.User.RegistrationPointId).Select(r => r.Name).FirstOrDefaultAsync();

            return View(model);
        }

        [Permission("FIRM USERS:MODIFIER")]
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

            ViewBag.Roles = new SelectList(await _context.Roles.OrderBy(i => i.Name).Select(i => new { i.Name }).ToListAsync(), "Name", "Name", user.Role.Name);
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewBag.RegionId = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewBag.DistrictId = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewBag.RegistrationPointId = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPointId);

            return View(vm);
        }

        [HttpPost]
        [Permission("FIRM USERS:MODIFIER")]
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
                        user.RoleId = await _context.Roles.Where(i => i.Name == vm.RoleName).Select(i => i.Id).SingleAsync();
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




            var rolesArray = await _context.Roles.Select(i => new { i.Name }).OrderBy(i => i.Name).ToListAsync();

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


        [Permission("FIRM USERS:MODIFIER")]
        public async Task<ActionResult> ChangePassword(string id)
        {
            var user = await _context.Users.SingleAsync(i => i.Id == id);
            var model = new ResetPasswordViewModel { Email = user.Email, Id = id };
            return View(model);
        }

        [Permission("FIRM USERS:MODIFIER")]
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

        [Permission("FIRM USERS:MODIFIER")]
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
        [Permission("FIRM USERS:MODIFIER")]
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
        [Permission("FIRM USERS:MODIFIER")]
        public async Task<ActionResult> Unlock(string id)
        {
            var newId = _userService.UnLockUser(id);
            var password = _userService.GeneratePassword(8);
            var user = await _genericService.GetOneAsync<ApplicationUser>(x => x.Id == id);
            var hashedPassword = _userManager.PasswordHasher.HashPassword(user, password);
            user.PasswordChangedOn = DateTime.Now;
            user.PasswordHash = hashedPassword;
            user.PasswordChangedOn = null;

            await _genericService.UpdateAsync(user);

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



        [Permission("FIRM USERS:APPROVAL")]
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
        [Permission("FIRM USERS:APPROVAL")]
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
