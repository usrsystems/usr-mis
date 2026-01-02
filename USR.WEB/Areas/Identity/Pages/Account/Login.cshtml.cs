using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace USR.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IDBService _dbService;
        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger,ApplicationDbContext context,IDBService dbService,
            ILogService logService,
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
            _dbService = dbService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        [LocalizedModel]
        public class InputModel : LoginLabels
        {
            [Display(Name = "Login")]
            public string Title { get; set; }

            [Display(Name = "Forgot your password? ")]
            public string ForgotPassword { get; set; }

            [Display(Name = "Register as a Partner")]
            public string PartnerRegister { get; set; }

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Display(Name = "Password")]
            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            public string CaptchaCode { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public class LoginLabels
        {
            [Display(Name = "Login")]
            public string Title { get; set; }

            [Display(Name = "Forgot your password? ")]
            public string ForgotPassword { get; set; }

            [Display(Name = "Register as a Partner")]
            public string PartnerRegister { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "admin" });
            }
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ViewData["ReturnUrl"] = returnUrl;
            ReturnUrl = returnUrl;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");


            if (!Captcha.ValidateCaptchaCode(Input.CaptchaCode, HttpContext))
            {
                ModelState.AddModelError(string.Empty, "Confirm you are not a bot. Fill the Captcha correctly.");
                Input.CaptchaCode = "";
                return Page();
            }

            if (ModelState.IsValid)
            {
                Input.CaptchaCode = "";
                var user = await _userManager.FindByNameAsync(Input.Email);
                if (user != null)
                {

                    // When a user is locked out, this check is done to ensure that even if the credentials are valid
                    // the user can not login until the lockout duration has passed

                    if (!user.IsApproved)
                    {
                        return Redirect("~/identity/account/approval/");
                    }
                    if (!user.IsActive)
                    {
                        ModelState.AddModelError(string.Empty, "Your account has been deactivated. Contact system admin for assistance.");
                        return Page();
                    }

                    var partner = await _context.PartnerUsers.Where(x => x.UserId == user.Id).Select(x => x.Partner).FirstOrDefaultAsync();
                    if (partner is { IsActive: false })
                    {
                        ModelState.AddModelError(string.Empty, "Your account/partner account has been deactivated. Contact system admin for assistance.");
                        return Page();
                    }

                    if (await _userManager.IsLockedOutAsync(user).ConfigureAwait(false))
                    {
                        if (user.LockoutEnd <= DateTime.UtcNow)
                        {
                            user.PasswordChangedOn = null;
                            user.AccessFailedCount = 0;
                            user.LockoutEnd = null;
                            await _context.SaveChangesAsync();
                        }

                        ModelState.AddModelError(string.Empty, "Your account has been locked for due to multiple failed login attempts. " + "Try again in " + ((DateTimeOffset)user.LockoutEnd).Subtract(DateTime.Now).Minutes + " minutes. " + "You can also use password reset feature to unlock your account. "); return Page();
                    }

                    if (!await _userManager.IsEmailConfirmedAsync(user))
                    {
                        ModelState.AddModelError("",
                            "You need to confirm your email. Check on the welcome email and Confirm your email address.");
                        return Page();
                    }
                    // This doesn't count login failures towards account lockout
                    // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                    var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, true, lockoutOnFailure: true);
                    if (result.Succeeded)
                    {
                        var passwordResetDays = int.Parse((await _context.SystemSettings.SingleAsync(x => x.key == "PASSWORD.EXPIRY.DAYS")).Value);

                        if (user.PasswordChangedOn == null)
                        {
                            await _signInManager.SignOutAsync();
                            return Redirect("~/identity/account/changepassword?id=" + user.Id);
                        }
                        if (user.PasswordChangedOn != null && ((DateTime)user.PasswordChangedOn).AddDays(passwordResetDays) <= DateTime.Now)
                        {
                            await _signInManager.SignOutAsync();
                            return Redirect("~/identity/account/changepassword?id=" + user.Id);
                        }
                        // Check Last Activity Date
                        var accountIdleDays = int.Parse((await _context.SystemSettings.SingleAsync(x => x.key == "ACCOUNT.INACTIVE.DAYS")).Value);

                        if (user.ActivityDate != null && ((DateTime)user.ActivityDate).AddDays(accountIdleDays) < DateTime.Now)
                        {
                            await _signInManager.SignOutAsync();
                            user.LockoutEnd = DateTime.Now.AddYears(50);
                            return RedirectToAction("AccountLocked", new { id = user.Id });
                        }
                        if (user.ExpiryDate != null && DateTime.UtcNow > user.ExpiryDate)
                        {
                            await _signInManager.SignOutAsync();
                            TempData["Info"] = "This account has expired. Contact System Administrator for further assistance";
                            return RedirectToPage("./Lockout");
                        }

                        // Check if User Group is due for review
                        var reviewDays = int.Parse((await _context.SystemSettings.SingleAsync(x => x.key == "USER.RIGTS.REVIEW.DAYS")).Value);
                        var userGroup = await _context.Roles.FindAsync(user.RoleId);
                        if (userGroup != null
                            && ((DateTime)userGroup.ReviewedOn!).AddDays(reviewDays) < DateTime.Now)
                        {
                            TempData["Info"] = "Your User Group has expired. Contact System Administrator for further assistance";
                            return RedirectToPage("./Lockout");
                        }
                        user.LoginDate = DateTime.Now;
                        user.IsActive = true;
                        user.SecurityStamp = Guid.NewGuid().ToString();

                        _context.Users.Update(user);
                        await _context.SaveChangesAsync();

                        await _dbService.AuditTrailAsync(new AuditTrail
                        {
                            UserId = $"{user.Id}",
                            ChangeType = "Login",
                            Description = JsonConvert.SerializeObject("Login Success"),
                            TableName = "AspNetUsers",

                        }, true);

                        if (returnUrl.Equals(Url.Content("~/")))
                        {
                            // Check user role and redirect
                            returnUrl = Url.Content($"~/admin");
                        }

                        return LocalRedirect(returnUrl);
                    }
                    else if (result.RequiresTwoFactor)
                    {
                        return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                    }
                    else if (result.IsLockedOut)
                    {
                        _logger.LogWarning("User account locked out.");
                        TempData["Info"] = "This account has been locked out, please try again later or contact System Administrator for further assistance";
                        return RedirectToPage("./Lockout");
                    }
                    else
                    {
                        var message = "";
                        var accessFailedCount = await _userManager.GetAccessFailedCountAsync(user);
                        var allowedAttempts = int.Parse((await _context.SystemSettings.SingleAsync(x => x.key == "PASSWORD.ATTEMPT.TIMES")).Value);
                        var attemptsLeft = allowedAttempts - accessFailedCount;
                        if (attemptsLeft > 0)
                        {
                            message = $"Invalid credentials. You have {attemptsLeft} more attempt(s) before your account gets locked out.";

                            _dbService.AuditTrail(new AuditTrail
                            {
                                UserId = $"{user.Id}",
                                ChangeType = "Login",
                                Description = "Invalid credentials",
                                TableName = "AspNetUsers",


                            }, true);
                        }
                        else
                        {

                            var lockoutMinutes = int.Parse((await _context.SystemSettings.SingleAsync(x => x.key == "ACCOUNT.LOCKOUT.MINUTES")).Value);
                            await _userManager.SetLockoutEndDateAsync(user, DateTime.UtcNow.AddMinutes(lockoutMinutes));

                            _dbService.AuditTrail(new AuditTrail
                            {
                                UserId = $"{user.Id}",
                                ChangeType = "Login",
                                Description = "User Lock out",
                                TableName = "AspNetUsers",
                            }, true);
                            message = "Your account has been locked for " + lockoutMinutes + " minutes due to multiple failed login attempts. You can also use password reset feature to unlock your account.";
                        }

                        ModelState.AddModelError(string.Empty, message);
                        return Page();
                    }

                }
                ModelState.AddModelError(string.Empty, "Invalid login credentials");
                await _dbService.AuditTrailAsync(new AuditTrail
                {
                    ChangeType = "Login",
                    Description = "Invalid login credentials",
                    TableName = "AspNetUsers",
                    RecordId = $"{Input.Email}"
                }, true);
            }

            // If we got this far, something failed, redisplay form

            return Page();
        }
    }
}