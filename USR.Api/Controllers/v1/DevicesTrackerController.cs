
using Asp.Versioning;
using ElmahCore;
using USR.ViewModels.ApiModels;

namespace USR.Api.Controllers.v1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    [ApiController]
    public class DevicesTrackerController : ControllerBase
    {
        private readonly IGenericService _genericService;
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly Random _random;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EnumeratorService _enumeratorService;
        private readonly ILogService _logService;

        public DevicesTrackerController(ILogService logService, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager, IGenericService genericService, IMapper mapper, ApplicationDbContext context, EnumeratorService enumeratorService, IConfiguration configuration)
        {
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _config = configuration;
            _mapper = mapper;
            _logService = logService;
            _roleManager = roleManager;
            _context = context;
            _signInManager = signInManager;
            _userManager = userManager;
        }


        [HttpPost]
        [Route("/api/v{version:apiVersion}/DevicesTracker/TrackDevice/")]
        public async Task<ActionResult<DeviceLocationApiStatus>> TrackDevice([FromBody] TrackDeviceViewModel vm)
        {
            DeviceLocationApiStatus model = new DeviceLocationApiStatus();
            try
            {
                var user = await _context.Enumerators.Include(x=>x.UserType).Where(x=>x.Username ==vm.SecurityDetails.UserName).FirstOrDefaultAsync();
                var logPosition = await _genericService.QuerySingleOrDefaultAsync<IdName>("StoreDevicePosition", new { InputJson = JsonConvert.SerializeObject(vm) }, commandTimeout: 0);
                if (logPosition.Code == 200)
                {
                    model.Code = $"{200}";
                    model.Description = "Device Position has been successfully stored";
                    model.Error = "";
                }
                else
                {
                    model.Code = $"{logPosition.Code}"; ;
                    model.Description = $"{logPosition.Msg}";
                    model.Error = "Error";
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                model.Code = $"{500}";
                model.Error = "Error";
                model.ErrorDescription = e.Message;
            }


            return Ok(model);
        }


    }
}
