using Microsoft.AspNetCore.Mvc.RazorPages;

namespace USR.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        public ConfirmEmailModel(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{userId}'.");
            }

           
            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                StatusMessage = "Thank you for confirming your email.";
            }
            else
            {
                var errors = " ";
                foreach (var error in result.Errors)
                {
                    errors += error.Description;
                }

                StatusMessage = "Error confirming your email." + errors; 
            }

            user.EmailConfirmed = true;
            await _context.SaveChangesAsync();
            StatusMessage = "Thank you for confirming your email.";
            return Page();
        }
    }
}
