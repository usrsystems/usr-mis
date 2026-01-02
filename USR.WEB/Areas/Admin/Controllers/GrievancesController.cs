using USR.ViewModels.Dashboards;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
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

        public async Task<IActionResult> Index(DashboardsFilterViewModel vm)
        {

            ViewData["GrievanceCategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Grievance Categories").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
          
            Expression<Func<Grievance, bool>> filter = x => true;

            if (vm.CategoryId != null)
            {
                filter = filter.And(x => x.GrievanceCategoryId == vm.CategoryId);               
            }
            
            vm.Open = await _context.Grievances.Where(filter).CountAsync(c => c.ClosedById == null);
            vm.Closed = await _context.Grievances.Where(filter).CountAsync(c => c.ClosedById != null);
            vm.Total = await _context.Grievances.CountAsync();

            /*for allocations*/
            var allocations = await _context.Grievances
                .Include(x => x.Status)
                .Include(x => x.AllocatedTo)
                .Distinct()
                .Where(filter)
                .Select(x => new { Id = x.AllocatedToId, Name = x.AllocatedTo.DisplayName })
                .ToListAsync();
                        
            List<string> assigness = new List<string>();
            List<int> openAssignments = new List<int>();
            List<int> closedAssignments = new List<int>();

            foreach(var item in allocations)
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
            int slaCodeId = await _context.SystemCodes.Where(c => c.Code == "GF").Select(c => c.Id).FirstOrDefaultAsync();
            int slaDays = int.Parse(await _context.SystemCodeDetails.Where(c => c.SystemCodeId == slaCodeId && c.Code == "SLA_DAYS").Select(c => c.Description).FirstOrDefaultAsync());

            List<int> openWithin = new List<int>();
            List<int> openOutside = new List<int>();
            List<int> closedWithin = new List<int>();
            List<int> closedOutside = new List<int>();
           
            if(vm.Category != null)
            {
                openWithin.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId == vm.CategoryId && c.ClosedById == null && ((EF.Functions.DateDiffDay(c.CreatedOn, DateTime.Now)) <= slaDays)));
                openOutside.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId == vm.CategoryId && c.ClosedById == null && ((EF.Functions.DateDiffDay(c.CreatedOn, DateTime.Now)) > slaDays)));
                closedWithin.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId != vm.CategoryId && c.ClosedById != null && ((EF.Functions.DateDiffDay(c.CreatedOn, c.DateClosed)) <= slaDays)));
                closedOutside.Add(await _context.Grievances.CountAsync(c => c.GrievanceCategoryId != vm.CategoryId && c.ClosedById != null && ((EF.Functions.DateDiffDay(c.CreatedOn, c.DateClosed)) > slaDays)));                
            }
            else
            {
                openWithin.Add(await _context.Grievances.CountAsync(c => c.ClosedById == null && ((EF.Functions.DateDiffDay(c.CreatedOn, DateTime.Now)) <= slaDays)));
                openOutside.Add(await _context.Grievances.CountAsync(c => c.ClosedById == null && ((EF.Functions.DateDiffDay(c.CreatedOn, DateTime.Now)) > slaDays)));
                closedWithin.Add(await _context.Grievances.CountAsync(c => c.ClosedById != null && ((EF.Functions.DateDiffDay(c.CreatedOn, c.DateClosed)) <= slaDays)));
                closedOutside.Add(await _context.Grievances.CountAsync(c => c.ClosedById != null && ((EF.Functions.DateDiffDay(c.CreatedOn, c.DateClosed)) > slaDays)));
            }

            ViewData["openWithin"] = JsonConvert.SerializeObject(openWithin);
            ViewData["openOutside"] = JsonConvert.SerializeObject(openOutside);
            ViewData["closedWithin"] = JsonConvert.SerializeObject(closedWithin);
            ViewData["closedOutside"] = JsonConvert.SerializeObject(closedOutside);

            /*end for SLA*/
            /*start average closing days*/
            var categories = await _context.Grievances
                .Include(x => x.Status)
                .Include(x => x.GrievanceCategory)
                .Where(c => c.ClosedById != null)
                .Select(c => new
                {
                    Id = c.GrievanceCategoryId,
                    Name = c.GrievanceCategory.Name,
                    daysToClose = EF.Functions.DateDiffDay(c.CreatedOn, c.DateClosed)
                }).ToListAsync();

            List<string> _categories = new List<string>();
            List<int?> closedAverage = new List<int?>();
            foreach (var item in categories)
            {
                _categories.Add(item.Name);
             
                closedAverage.Add(item.daysToClose);
            }

            var category = await _context.Grievances
                .Include(x => x.Status)
                .Include(x => x.GrievanceCategory)
                .Where(c => c.ClosedById != null)
                .Select(c => new
                {
                    Id = c.GrievanceCategoryId,
                    Name = c.GrievanceCategory.Name
                }).Distinct().ToListAsync();

            List<string> _category = new List<string>();
            List<int?> _closedAverage = new List<int?>();
            int? avDays;
            int? smDays;
            int? ctDays;
            foreach (var item in category)
            {
                _category.Add(item.Name);
                smDays = categories.Where(c => c.Id == item.Id).Sum(c => c.daysToClose);
                ctDays = categories.Count(c => c.Id == item.Id);
                avDays = smDays / ctDays;
                _closedAverage.Add(avDays);
            }

            ViewData["categories"] = JsonConvert.SerializeObject(_category);
            ViewData["closedAverage"] = JsonConvert.SerializeObject(_closedAverage);
            /*end average closing days*/
            return View(vm);
        }
    }

}
