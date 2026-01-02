using USR.ViewModels.Dashboards;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class PartnerDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public PartnerDashboardController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public async Task<IActionResult> IndexAsync(PartnerDashboardsFilterViewModel vm)
        {
            var parameterList = new
            {
                UserId = User.GetUserId(),
            };

            var rs = await _genericService.QuerySingleOrDefaultAsync<DashboardPartnerSummaryData>("DashboardPartnerSummaryData", parameterList);
            if (rs.Code == 200)
            {
                vm.SummaryData = rs.Data;
            }
            else
            {

                TempData["Error"] = rs.Msg;
            }

            return View(vm);
        }
    }
}

