using Microsoft.AspNetCore.Mvc.RazorPages;

namespace USR.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [IgnoreAntiforgeryToken] // Workaround to avoid hitting 400 when logging out after session has expired
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly IDBService _dbService;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger, IDBService dbService)
        {
            _signInManager = signInManager;
            _logger = logger;
            _dbService = dbService;
        }

        public async Task<IActionResult> OnGet(string returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) {
                await _dbService.AuditTrailAsync(new AuditTrail
                {
                    UserId = $"{User.GetUserId()}",
                    ChangeType = "Logout",
                    Description = JsonConvert.SerializeObject("Logout Success"),
                    TableName = "AspNetUsers",

                }, true);
                await _signInManager.SignOutAsync();
            }
            
            _logger.LogInformation("User logged out.");
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage("Login");
            }
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                _dbService.AuditTrail(new AuditTrail
                {
                    UserId = $"{User.GetUserId()}",
                    ChangeType = "Logout",
                    Description = JsonConvert.SerializeObject("Logout Success"),
                    TableName = "AspNetUsers",

                }, true);
                await _signInManager.SignOutAsync();
                _logger.LogInformation("User logged out.");
            }
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage();
            }
        }
    }
}