using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.TrackingNumbers;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class DeclinedRegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        private readonly IQRCodeGenerationService _qrService;
        private readonly IExportService _exportService;
        public DeclinedRegistrationsController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
                IMapper mapper, IRazorViewRenderer viewRender, IExportService exportService, IPdfService pdfService, IQRCodeGenerationService qrService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _qrService = qrService;
            _config = configuration;
            _exportService = exportService;
        }

        public async Task<IActionResult> Index(DeclinedRegistrationsViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.DeclinedRegistrations = await _context.DeclinedRegistrationsView
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }
    }
}
