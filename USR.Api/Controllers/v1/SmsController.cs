using ElmahCore;

namespace USR.Api.Controllers.v1
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class SmsController : ControllerBase
    {
        protected readonly IGenericService _genericService;
        protected readonly ApplicationDbContext _context;
        protected readonly IConfiguration _config;

        public SmsController(IGenericService genericService, ApplicationDbContext context, IConfiguration config)
        {
            _genericService = genericService;
            _context = context;
            _config = config;
        }

        [HttpGet]
        public async Task<IActionResult> Callback()
        {
            string json = "called";
            Stream req = Request.Body;
            try
            {
                json = await new StreamReader(Request.Body).ReadToEndAsync();

                var feedback = new SmsResponseJsonLog
                {
                    CreatedOn = DateTime.Now,
                    Json = json
                };
                await _context.AddAsync(feedback);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                json = ex.Message + json;
            }

            return Ok(json);
        }
    }
}
