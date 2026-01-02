using System.ComponentModel;
using  USR.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace USR.Web.Areas.Identity.Pages.Account
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private IGenericService GenericService;
        private readonly IEmailService _emailSender;
        private ILogService LogService;
        private IEmailService _emailService;
        private readonly ApplicationDbContext _context;
        public ChangePasswordModel(UserManager<ApplicationUser> userManager,
            IEmailService emailSender, ILogService logService, IGenericService uow, IEmailService emailService, ApplicationDbContext context)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            LogService = logService;
            GenericService = uow;
            _emailService = emailService;
            _context = context;
        }
        public class ChangePasswordViewModel
        {
            [DataType(DataType.Password)]
            [Display(Name = "Confirm new password")]
            [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            public string Id { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "New password")]
            public string NewPassword { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Current password")]
            public string OldPassword { get; set; }

            public string Password { get; set; }

            [DisplayName("I have read and understood USR data sharing and privacy protocols and I shall adhere to the data sharing protocol")]
            public string AgreesToTerms { get; set; }

        }


        public void OnGet(string id)
        {
            ViewData["Id"] = id;
        }

        [BindProperty]
        public ChangePasswordViewModel Input { get; set; }
        public async Task<IActionResult> OnPostAsync()
        {
            ChangePasswordViewModel model = Input;

            if (model.NewPassword == model.OldPassword)
            {
                ViewData["Error"] = "The New Password must not be the current password!";
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }


            var user = await GenericService.GetOneAsync<ApplicationUser>(x => x.Id == model.Id);
            var databefore = JsonConvert.SerializeObject(user);

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (result.Succeeded)
            {
                try
                {
                    var hashedPassword = _userManager.PasswordHasher.HashPassword(user, model.NewPassword);
                    user.PasswordChangedOn = DateTime.Now;
                    user.PasswordHash = hashedPassword;
                    user.IsActive = true;
                    await GenericService.UpdateAsync(user);

                    var auditTrailVm = new AuditTrailVm
                    {
                        UserId = $"{user.Id}",
                        TableName = "User",
                        ModuleRightCode = "SYSTEM:CHANGE PASSWORD",
                        Record = $"[{databefore},{JsonConvert.SerializeObject(user)}]",
                        WasSuccessful = true,
                        Description = "Change Password Success"
                    };
                    await LogService.AuditTrailAsync(auditTrailVm);

                    TempData["KEY"] = "success";
                    TempData["MESSAGE"] = "Password was successfully changed";

                    return Redirect("~/identity/account/login/");

                }
                catch
                {
                    var auditTrailVm = new AuditTrailVm
                    {
                        UserId = $"{user.Id}",
                        TableName = "User",
                        ModuleRightCode = "USER PROFILE:CHANGE PASSWORD",
                        Record = $"[{databefore},{JsonConvert.SerializeObject(user)}]",
                        WasSuccessful = false,
                        Description = "Change Password Failed"
                    };
                    await LogService.AuditTrailAsync(auditTrailVm);

                    TempData["KEY"] = "danger";
                    TempData["MESSAGE"] = "An error occured and the password was not changed ";

                }
                await _emailService.SendEmailAsync(new EmailViewModel<PasswordChangeSuccessEmail>
                {
                    Email = new PasswordChangeSuccessEmail
                    {
                        FirstName = user.Email,

                        Title = "Password Changed Successfully"
                    },
                    To = user.Email,
                    Subject = "Password Changed Successfully",
                });
                return Page();
            }
            ModelState.AddModelError(string.Empty, "Current password does not match");
            ViewData["Id"] = Input.Id;
            return Page();
        }

    }
}
