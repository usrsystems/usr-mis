using Microsoft.AspNetCore.Mvc;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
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

        [Permission("PERFORMANCE TRACKING:REGISTRATION PERFORMANCE")]
        public async Task<IActionResult> Index(RegistrationClustersDashboardViewModel vm)
        {

            var clusters = await _genericService.QueryAsync<DashboardRegistrationsByCluster>("GetClusterRegistrationDashaboard", 0);

            if (clusters.Code == 200)
            {
                var grouped = clusters.Data
                    .GroupBy(c => new { c.ClusterId, c.ClusterName })
                    .Select(g => new
                    {
                        ClusterId = g.Key.ClusterId,
                        ClusterName = g.Key.ClusterName,
                        States = g.Select(s => new
                        {
                            StateName = s.StateName,
                            TotalHouseholds = s.TotalHouseholds,
                            TotalPopulation = s.TotalPopulation,
                            AverageHouseholdSize = s.AverageHouseholdSize,
                            AvgHouseholdsCoverage = s.AvgHouseholdsCoverage,
                            TotalTodayForms = s.TotalTodayForms,
                            PendingRegistration = s.PendingRegistration,
                            AverageHouseholdsPerDay = s.AverageHouseholdsPerDay
                        }).ToList()
                    });

                ViewBag.PieData = JsonConvert.SerializeObject(grouped);
            }

            return View(vm);
        }

        [Permission("PERFORMANCE TRACKING:REGISTRATION PERFORMANCE")]
        public async Task<IActionResult> SupervisorMonitoring(SupervisorHouseholdsMonitoringViewModel vm)
        {
            Expression<Func<SupervisorHouseholdsMonitoringView, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.EnumeratorName))
            {
                filter = filter.And(i => i.EnumeratorName.ToLower().Contains(vm.EnumeratorName.ToLower()));
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
            }
            if (vm.EnumerationAreaId != null)
            {
                filter = filter.And(i => i.EnumerationAreaId == vm.EnumerationAreaId);
            }
            var partnerId = User.GetPartnerId();
           
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            }

            if (partnerId != null)
            {
                vm.PartnerId = partnerId;
                filter = filter.And(i => i.PartnerId == partnerId);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.SupervisorHouseholds = await _context.SupervisorHouseholdsMonitoringView
                .Where(filter)
                .OrderByDescending(i => i.SyncedOn)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Include(x => x.UserType).Where(i => i.UserType.Code == "Supervisors").ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x=>x.PartnerType).Where(i => i.PartnerType.Code == "QUALITYASSURANCE"|| i.PartnerType.Code == "DATACOLLECTION").ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.ToListAsync(), "Id", "Name", vm.EnumerationAreaId);

            return View(vm);
        }

      [Permission("PERFORMANCE TRACKING:REGISTRATION PERFORMANCE")]
        public async Task<IActionResult> EnumeratorMonitoring(EnumeratorHouseholdsMonitoringViewModel vm)
        {
            Expression<Func<EnumeratorHouseholdsMonitoringView, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.EnumeratorName))
            {
                filter = filter.And(i => i.FullName.ToLower().Contains(vm.EnumeratorName.ToLower()));
            }

            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
            }

            if (vm.EnumerationAreaId != null)
            {
                filter = filter.And(i => i.EnumerationAreaId == vm.EnumerationAreaId);
            }

            var partnerId = User.GetPartnerId();

            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            }

            if (partnerId != null)
            {
                filter = filter.And(i => i.PartnerId == partnerId);
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;



            vm.EnumeratorHouseholds = await _context.EnumeratorHouseholdsMonitoringView
                .Where(filter)
                .OrderByDescending(i => i.EnumeratorId)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Include(x => x.UserType).Where(i => i.UserType.Code == "Supervisors").ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => i.PartnerType.Code == "QUALITYASSURANCE" || i.PartnerType.Code == "DATACOLLECTION").ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            
            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.ToListAsync(), "Id", "Name", vm.EnumerationAreaId);

            return View(vm);
        }
    }
}
