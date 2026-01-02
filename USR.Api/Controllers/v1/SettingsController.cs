// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using ElmahCore;

namespace USR.Api.Controllers.v1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly GenericService _genericService;
        public SettingsController(SignInManager<ApplicationUser> signInManager,
                               UserManager<ApplicationUser> userManager,
                               RoleManager<ApplicationRole> roleManager,
                               ApplicationDbContext context,
                               GenericService genericService,
                               IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _context = context;
            _configuration = configuration;
            _genericService = genericService;
        }



        [HttpGet]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Settings/GetPartnerSystemCodeOptions")]
        public async Task<IActionResult> GetPartnerSystemCodeOptions()
        {
            var apiFeedbacklist = new List<ApiStatus>();  // List to collect all feedback errors

            try
            {
                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.IsApproved)
                {
                    apiFeedbacklist.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiFeedbacklist);
                }


                var apiDbFeedback = await _genericService.QueryAsync<SystemCodeResponse>("GetPartnerSystemCodeOptions", commandTimeout: 0).ConfigureAwait(false);
                if (apiDbFeedback.Code == 200)
                {
                    return Ok(apiDbFeedback.Data);
                }

                apiFeedbacklist.Add(new ApiStatus { Code = "System Code  Options", Description = "The System Code Details Details could not be found" + apiDbFeedback.Msg, StatusId = 400 });
                return Ok(apiFeedbacklist);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiFeedbacklist.Add(new ApiStatus { Code = "System Code  Options Error", Description = "The System Code Details could not be found:" + ex.Message, StatusId = 400 });
                return Ok(apiFeedbacklist);
            }
        }
        [HttpGet]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Settings/GetPartnerGeomaster")]
        public async Task<IActionResult> GetPartnerGeomaster()
        {
            var apiFeedbacklist = new List<ApiStatus>();  // List to collect all feedback errors
            try
            {
                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.IsApproved)
                {
                    apiFeedbacklist.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiFeedbacklist);
                }

                var apiDbFeedback = await _genericService.QueryAsync<PartnerGeoMasterResponse>("GetPartnerGeomaster", commandTimeout: 0).ConfigureAwait(false);
                if (apiDbFeedback.Code == 200)
                {
                    return Ok(apiDbFeedback.Data);
                }

                apiFeedbacklist.Add(new ApiStatus { Code = "Geomaster  Codes", Description = "The Geomaster Codes Details could not be found" + apiDbFeedback.Msg, StatusId = 400 });
                return Ok(apiFeedbacklist);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiFeedbacklist.Add(new ApiStatus { Code = "Geomaster  Codes Error", Description = "The Geomaster Codes Details could not be found:" + ex.Message, StatusId = 400 });
                return Ok(apiFeedbacklist);
            }
        }
    }
}

