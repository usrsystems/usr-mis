using Microsoft.AspNetCore.Mvc;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Authorize]
    [Area("ThirdParty")]
    public class RegistrationPerformanceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        public RegistrationPerformanceController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
            IMapper mapper, IRazorViewRenderer viewRender, IPdfService pdfService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _config = configuration;
        }

        public async Task<IActionResult> Index(RegistrationClustersDashboardViewModel vm)
        {

            Expression<Func<ThirdPartyClustersDashboardView, bool>> filter = i => true;
            if (vm.RegistrationPlanId > 0)
            {
                filter = filter.And(i => i.RegistrationPlanId == vm.RegistrationPlanId);
            }

            vm.ThirdPartyClusters = await _context.ThirdPartyClustersDashboardView.Where(filter).ToListAsync();
            
            ViewData["RegistrationPlanId"] = new MultiSelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View(vm);
        }


    }
}
