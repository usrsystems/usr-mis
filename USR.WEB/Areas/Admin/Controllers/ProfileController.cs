using  USR.ViewModels.Account;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailSender;
        private readonly ApplicationDbContext _context;
        private readonly IDBService _dbService;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailSender,
            ApplicationDbContext context,
            IDBService dbService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _context = context;
            _dbService = dbService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel vm)
        {
            if (vm.OldPassword == vm.Password)
            {
                TempData["Error"] = "New password cannot be the same as the Current Password";
                return View(nameof(Index), vm);
            }
            var userId = User.GetUserId();
            var user = await _context.Users.FindAsync(userId);
            var result =
                await _signInManager.PasswordSignInAsync(user.Email, vm.OldPassword, false, lockoutOnFailure: false);

            // Save old credentials just in case change password does not happen.
            var oldHarsh = user.PasswordHash;
            var oldSecurityStamp = user.SecurityStamp;

            if (result.Succeeded)
            {
                await _userManager.RemovePasswordAsync(user);
                var result2 = await _userManager.AddPasswordAsync(user, vm.Password);
                if (result2.Succeeded)
                {
                    TempData["Message"] = "Password changed successfully.";
                }
                // ReSharper disable once RedundantIfElseBlock
                else
                {
                    // Return user old credentials
                    user.PasswordHash = oldHarsh;
                    user.SecurityStamp = oldSecurityStamp;
                    await _context.SaveChangesAsync();
                    AddErrors(result2);
                    //  TempData["Info"] = ;
                }
            }
            else
            {
                TempData["Error"] = "Current password is wrong. Input the correct current password and try again.";
            }
            // TempData["Info"] = result.ToString();
            return View(nameof(Index), vm);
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