namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CustomSmsSenderController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly ISmsService _smsService;

        public CustomSmsSenderController(ApplicationDbContext context, IGenericService genericService, ISmsService smsService)
        {
            _context = context;
            _genericService = genericService;
            _smsService = smsService;
        }


        public IActionResult Index()
        {
            var model = new GrievanceSmsModel { ClaimantFullName = "Daud", GrievanceNumber = "023669", CreatedOn = "25/01/2025" };

            try
            {
                _smsService.SendSmsAsync("GRIEVANCE_CREATED", model, "+252614418336");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                Console.WriteLine(e);

            }

            return View();
        }

        public IActionResult Sender()
        {
            return View();
        }
    }
}
