using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ThirdParty;
using Microsoft.AspNetCore.Mvc.Localization;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Authorize]
    [Area("ThirdParty")]
    public class ThirdPartyPerformanceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;

        public ThirdPartyPerformanceController(
            ApplicationDbContext context,
            GenericService genericService,
            IMapper mapper,
            IRazorViewRenderer viewRender,
            IPdfService pdfService,
            IConfiguration configuration)
            {
                _context = context;
                _genericService = genericService;
                _mapper = mapper;
                _viewRender = viewRender;
                _pdfService = pdfService;
                _config = configuration;
            }

        [Permission("THIRD PARTY PERFORMANCE:VIEW")]
        public async Task<IActionResult> Index(ThirdPartyRegPerformanceViewModel vm)
        {
            // Example: filter logic, adjust as needed for your ThirdParty data model
            // Use RegistrationPeriodId instead of RegistrationPlanId
            // No Clusters property in the viewmodel, so skip that assignment

            ViewData["RegistrationPlanId"] = new MultiSelectList(
                await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(),
                "Id", "Name"
            );

            // Add any additional ViewBag/ViewData as needed for the view
            return View(vm);
        }
    }
}
