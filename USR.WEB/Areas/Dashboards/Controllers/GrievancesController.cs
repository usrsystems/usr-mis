using USR.ViewModels.Dashboards;

namespace USR.Web.Areas.Dashboards.Controllers
{
    [Area("Dashboards")]
    [Authorize]
    public class GrievancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;

        public GrievancesController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
        }
        [Permission("DASHBOARDS:GRIEVANCES")]
        public async Task<IActionResult> Index(DashboardsFilterViewModel vm)
        {
            ViewData["GrievanceCategoryId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "Grievance Categories"), "Id", "Description");
            Expression<Func<Grievance, bool>> filter = x => true;

            if (vm.CategoryId != null)
            {
                filter = filter.And(c => c.GrievanceCategoryId == vm.CategoryId);
            }

            vm.Open = await _context.Grievances.Where(filter).CountAsync(c => c.ClosedById == null);
            vm.Closed = await _context.Grievances.Where(filter).CountAsync(c => c.ClosedById != null);
            vm.Total = await _context.Grievances.Where(filter).CountAsync();

            /*for allocations*/
            Expression<Func<Grievance, bool>> allocationsFilter = x => true;

            if (vm.CategoryId != null)
            {
                allocationsFilter = allocationsFilter.And(c => c.GrievanceCategoryId == vm.CategoryId);
            }

            var allocations = await _context.Grievances
                .Include(g => g.AllocatedTo)
                .Where(allocationsFilter)
                .Select(g => new
                {
                    Id = g.AllocatedToId,
                    Name = g.AllocatedTo.DisplayName
                })
                .Distinct()
                .ToListAsync();

            List<string> assigness = new List<string>();
            List<int> openAssignments = new List<int>();
            List<int> closedAssignments = new List<int>();

            foreach (var item in allocations)
            {
                assigness.Add(item.Name);
                if (vm.CategoryId != null)
                {
                    openAssignments.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId == vm.CategoryId && c.AllocatedToId == item.Id && c.ClosedById == null));
                    closedAssignments.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId == vm.CategoryId && c.AllocatedToId == item.Id && c.ClosedById != null));
                }
                else
                {
                    openAssignments.Add(await _context.Grievances.CountAsync(c => c.AllocatedToId == item.Id && c.ClosedById == null));
                    closedAssignments.Add(await _context.Grievances.CountAsync(c => c.AllocatedToId == item.Id && c.ClosedById != null));
                }

            }

            ViewData["assigness"] = JsonConvert.SerializeObject(assigness);
            ViewData["openAssignments"] = JsonConvert.SerializeObject(openAssignments);
            ViewData["closedAssignments"] = JsonConvert.SerializeObject(closedAssignments);
            /*end for allocations*/

            /*start for SLA*/
            /*get SLA days*/
            int slaCodeId = await _context.SystemCodes
                .Where(c => c.Code == "GF")
                .Select(c => c.Id)
                .FirstOrDefaultAsync();
            int slaDays = int.Parse(await _context.SystemCodeDetails
                .Where(c => c.SystemCodeId == slaCodeId && c.Code == "SLA_DAYS")
                .Select(c => c.Description)
                .FirstOrDefaultAsync()
            );

            List<int> openWithin = new List<int>();
            List<int> openOutside = new List<int>();
            List<int> closedWithin = new List<int>();
            List<int> closedOutside = new List<int>();

            var parameterList = new
            {
                CategoryId = vm.CategoryId,
                UserId = User.GetUserId()
            };

            var series = new List<HouseholdSeries>();
            var rs = await _genericService.QuerySingleOrDefaultAsync<GrievanceVm>("GrievanceSLASummary", parameterList,commandTimeout:0);

            openWithin.Add(rs.Data.OpenWith);
            openOutside.Add(rs.Data.OpenOutside);
            closedWithin.Add(rs.Data.ClosedWithin);
            closedOutside.Add(rs.Data.ClosedOutside);

            ViewData["openWithin"] = JsonConvert.SerializeObject(openWithin);
            ViewData["openOutside"] = JsonConvert.SerializeObject(openOutside);
            ViewData["closedWithin"] = JsonConvert.SerializeObject(closedWithin);
            ViewData["closedOutside"] = JsonConvert.SerializeObject(closedOutside);

            /*end for SLA*/
            return View(vm);
        }
    }

}
