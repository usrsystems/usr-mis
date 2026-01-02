
using USR.Business.Views;
namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class DataCollectionDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public DataCollectionDashboardController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("DATA COLLECTION DASHBOARD:VIEW")]
        public async Task<IActionResult> Index(RegDashboardViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);


            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegDashboard").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description", vm.TypeId);

            if (!string.IsNullOrEmpty(vm.TypeId))
            {
                if (vm.TypeId.Equals("Enumerator"))
                {
                    Expression<Func<EnumeratorStatsView, bool>> filter = x => true;
                    filter = filter.And(i => i.RoleName == "Enumerator");

                    if (vm.StateId != null)
                    {
                        ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                        filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                    }
                    if (vm.RegionId != null)
                    {
                        ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                        filter = filter.And(i => i.District.RegionId == vm.RegionId);
                    }
                    if (vm.DistrictId != null)
                    {
                        filter = filter.And(i => i.DistrictId == vm.DistrictId);
                    }
                    if (vm.StartDate != null)
                    {
                        filter = filter.And(i => ((DateTime)i.CreatedOn).Date >= vm.StartDate);
                    }

                    if (vm.EndDate != null)
                    {
                        filter = filter.And(i => ((DateTime)i.CreatedOn).Date <= vm.EndDate);
                    }

                    var stats = await _context.EnumeratorStatsView
                        .Where(filter)
                        .GroupBy(i => new { i.Username, i.FullName,i.EnumerationAreaName })
                        .Select(x => new EnumeratorStatsViewModel
                        {
                            UserName = x.Key.Username,
                            EnumerationAreaName = x.Key.EnumerationAreaName,
                            FullName = x.Key.FullName,
                            Count = x.Sum(t => t.Count),
                            Failed = x.Sum(t => t.Failed),
                            Days = x.Count()
                        })
                        .ToListAsync();

                    vm.Total = stats.Sum(i => i.Count);

                    vm.EnumeratorStats = stats.ToPagedList(page, pageSize);
                }
                else if (vm.TypeId.Equals("Supervisor"))
                {
                    Expression<Func<EnumeratorStatsView, bool>> filter = x => true;
                    filter = filter.And(i => i.RoleName=="Supervisor");

                    if (vm.StateId != null)
                    {
                        ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                        filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                    }
                    if (vm.RegionId != null)
                    {
                        ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                        filter = filter.And(i => i.District.RegionId == vm.RegionId);
                    }
                    if (vm.DistrictId != null)
                    {
                        filter = filter.And(i => i.DistrictId == vm.DistrictId);
                    }
                    if (vm.StartDate != null)
                    {
                        filter = filter.And(i => ((DateTime)i.CreatedOn).Date >= vm.StartDate);
                    }

                    if (vm.EndDate != null)
                    {
                        filter = filter.And(i => ((DateTime)i.CreatedOn).Date <= vm.EndDate);
                    }

                    var stats = await _context.EnumeratorStatsView
                        .Where(filter)
                        .GroupBy(i => new { i.Username, i.FullName,i.EnumerationAreaName })
                        .Select(x => new EnumeratorStatsViewModel
                        {
                            UserName = x.Key.Username,
                            EnumerationAreaName = x.Key.EnumerationAreaName,
                            FullName = x.Key.FullName,
                            Count = x.Sum(t => t.Count),
                            Failed = x.Sum(t => t.Failed),
                            Days = x.Count()
                        })
                        .ToListAsync();

                    vm.Total = stats.Sum(i => i.Count);

                    vm.EnumeratorStats = stats.ToPagedList(page, pageSize);
                }
                else if (vm.TypeId.Equals("State"))
                {
                    try
                    {
                        Expression<Func<StateStatsView, bool>> filter = x => true;


                        vm.StateStats = await _context.StateStatsView
                            .Where(filter)
                            .ToPagedListAsync(page, pageSize);

                        vm.Total = vm.StateStats.Sum(i => i.Registered);

                        return View("State", vm);
                    }
                    catch (Exception ex)
                    {
                        ElmahExtensions.RaiseError(ex);
                        TempData["Error"] = ex.Message;
                    }

                }
                else if (vm.TypeId.Equals("National"))
                {
                    try
                    {
                        Expression<Func<NationalStatsView, bool>> filter = x => true;

                        var stats = await _context.NationalStatsView
                            .Where(filter)
                            .ToPagedListAsync(page, pageSize);


                        vm.Total = stats.Sum(i => i.Registered);

                        vm.NationalStats = stats.ToPagedList(page, pageSize);

                        return View("National", vm);
                    }
                    catch (Exception ex)
                    {
                        ElmahExtensions.RaiseError(ex);
                        TempData["Error"] = ex.Message;
                    }
                }
            }

            ModelState.Clear();

            return View(vm);
        }
    }
}
