namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    public class HomeController : Controller
    {

        private readonly IEmailService _emailService;
        private readonly GenericService _genericService;
        private readonly ILogService LogService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly EnumeratorService _enumeratorService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public HomeController(ApplicationDbContext context, EnumeratorService enumeratorService, IEmailService emailService, GenericService genericService, ILogService logService, IConfiguration configuration, IUserService userService, IDBService dbService, UserManager<ApplicationUser> userManager)
        {
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _genericService = genericService;
            LogService = logService;
            _context = context;
            _config = configuration;
            _userService = userService;
            _dbService = dbService;
            _userManager = userManager;

        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
