using BoldReports.Web;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Vml;
using Syncfusion.XlsIO.Implementation.PivotAnalysis;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public DashboardController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public async Task<IActionResult> IndexAsync(DashboardsFilterViewModel vm)
        {
            if (!this.User.Identity.IsAuthenticated)
            {
                return this.Redirect("~/identity/account/login");
            }
            var loggedinUser = User.GetUserId();

            var user = await _context.PartnerUsers
                .Include(p => p.Partner)
                .ThenInclude(p => p.PartnerType)
                .Where(p => p.UserId == loggedinUser)
                .FirstOrDefaultAsync();

            var partnerTypeCode = user?.Partner?.PartnerType?.Code;

            var series = new List<HouseholdSeries>();

            var userProfile = User.FindFirst("UserProfile").Value;
            vm.Enrolled = await _context.HouseholdEnromentsView.CountAsync();
            vm.Open = await _context.Grievances.CountAsync(c => c.ClosedById == null);
            vm.Closed = await _context.Grievances.CountAsync(c => c.ClosedById != null);
            vm.Total = await _context.Grievances.CountAsync();

                   
            var parameterList = new
            {
                UserId = User.GetUserId(),
            };

            try
            {
                var stats = await _genericService.QueryMultipleAsync("DashboardStatisticsMultiple",
                    async multi =>
                    {
                        var memberStatsTask = multi.ReadAsync<MemberStatisticsViewModel>();
                        var householdStatsTask = multi.ReadAsync<HouseholdStatisticsViewModel>();
                        var educationTask = multi.ReadAsync<EducationDistributionViewModel>();
                        var sectorTask = multi.ReadAsync<EconomicSectorDistributionViewModel>();
                        var incomeTask = multi.ReadAsync<HouseholdIncomeDistributionViewModel>();

                        var memberStats = (await memberStatsTask).FirstOrDefault();
                        var householdStats = (await householdStatsTask).FirstOrDefault();
                        var educationStats = (await educationTask).ToList();
                        var sectorStats = (await sectorTask).ToList();
                        var incomeStats = (await incomeTask).ToList();

                        return new DashboardStatisticsViewModel
                        {
                            MemberStatistics = memberStats,
                            HouseholdStatistics = householdStats,
                            EducationDistribution = educationStats,
                            EconomicSectorDistribution = sectorStats,
                            HouseholdIncomeDistribution = incomeStats
                        };
                    }, commandTimeout: 0);



                var kpiData = new List<object>
                {
                    new { name = "% Children (0–18)", y = Math.Round((double)stats.MemberStatistics.TotalChildren / stats.MemberStatistics.Total * 100, 2), count = stats.MemberStatistics.TotalChildren },
                    new { name = "% Youth (15–35)", y = Math.Round((double)stats.MemberStatistics.TotalYouth / stats.MemberStatistics.Total * 100, 2), count = stats.MemberStatistics.TotalYouth },
                    new { name = "% Elderly (65+)", y = Math.Round((double)stats.MemberStatistics.TotalElderly / stats.MemberStatistics.Total * 100, 2), count = stats.MemberStatistics.TotalElderly },
                    new { name = "% Widowed members", y = Math.Round((double)stats.MemberStatistics.TotalWidowed / stats.MemberStatistics.Total * 100, 2), count = stats.MemberStatistics.TotalWidowed },
                    new { name = "% Disabled Individuals", y = Math.Round((double)stats.MemberStatistics.TotalDisabled / stats.MemberStatistics.Total * 100, 2), count = stats.MemberStatistics.TotalDisabled }
                };

                ViewBag.KpiChartData = JsonConvert.SerializeObject(new
                {
                    Data = kpiData
                });
                vm.DashboardStats = stats;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading the dashboard data.";
            }

            return View(vm);
        }
    }
}