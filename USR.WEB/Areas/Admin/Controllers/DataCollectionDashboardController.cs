using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DataCollectionDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public DataCollectionDashboardController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public async Task<IActionResult> IndexAsync(DataCollectionDashboardsFilterViewModel vm)
        {
            var partnerId = User.GetPartnerId();
            if (partnerId == null)
            {
                return Redirect("~/admin/dashboard");
            }
            var partnerType = User.GetPartnerType();
            if (partnerType != "QUALITYASSURANCE" && partnerType != "DATACOLLECTION")
            {
                return Redirect("~/admin/partnerdashboard");
            }

            var series = new List<HouseholdSeries>();

            var parameterList = new
            {
                PartnerId = partnerId
           };

            var rs = await _genericService.QuerySingleOrDefaultAsync<DataCollectionDashboardSummaryData>("DataCollectionDashboardSummaryData", parameterList,commandTimeout:0);
            if (rs.Code == 200)
            {
                vm.SummaryData = rs.Data;
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            var response = await _genericService.QueryAsync<DataCollectionDashboardSummaryDataByGeolocations>("DataCollectionDashboardSummaryDataByGeolocations", parameterList, commandTimeout: 0);
            if (response.Code == 200)
            {
                series.Add(new HouseholdSeries
                {
                    name = "Total Househods",
                    data = response.Data.Select(i => i.TotalHousehods).ToArray()
                });

                series.Add(new HouseholdSeries
                {
                    name = "Supervisor Review",
                    data = response.Data.Select(i => i.AwaitingSupervisorReview).ToArray()
                });

                series.Add(new HouseholdSeries
                {
                    name = "Approved",
                    data = response.Data.Select(i => i.Approved).ToArray()
                });

                series.Add(new HouseholdSeries
                {
                    name = "Partner Review",
                    data = response.Data.Select(i => i.AwaitingPartnerReview).ToArray()
                });

                series.Add(new HouseholdSeries
                {
                    name = "Awaiting Review",
                    data = response.Data.Select(i => i.AwaitingReview).ToArray()
                });

                series.Add(new HouseholdSeries
                {
                    name = "Rejected",
                    data = response.Data.Select(i => i.Rejected).ToArray()
                });

                var data = new
                {
                    Data = series,
                    States = await _context.States.OrderBy(i => i.Name).Select(i => i.Name).ToArrayAsync()
                };

                ViewBag.Data = JsonConvert.SerializeObject(data);
            }
            else
            {
                TempData["Error"] = response.Msg;
            }

            return View(vm);
        }
    }
}
