using BoldReports.RDL.DOM;
using System.Linq;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    [Permission("CLUSTERS:VIEW")]
    public class ClustersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;

        public ClustersController(ApplicationDbContext context, IGenericService genericService, ISelectHelperService selectHelperService)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
        }

        // GET: Registration/Clusters
        public async Task<IActionResult> Index(ClusterListVm vm)
        {
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            Expression<Func<ClusterView, bool>> filter = x => x.Status == "Active";
            if (!String.IsNullOrEmpty(vm.ClusterName))
                filter = filter.And(x => x.ClusterName.Contains(vm.ClusterName));
            vm.Clusters = await _context.ClustersView
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        // GET: Registration/Clusters/Inactive
        public async Task<IActionResult> InactiveClusters(ClusterListVm vm)
        {
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            Expression<Func<ClusterView, bool>> filter = x => x.Status == "Inactive";
            if (!String.IsNullOrEmpty(vm.ClusterName))
                filter = filter.And(x => x.ClusterName.Contains(vm.ClusterName));
            vm.Clusters = await _context.ClustersView
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        // GET: Registration/Clusters/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var cluster = await _context.ClustersView
                .FirstOrDefaultAsync(m => m.Id == id);
            var clusterStates = await _context.ClusterStatesView
                .Where(i => i.ClusterId == id)
                .ToListAsync();
            var clusterHHPpn = await _context.ClusterCommunities
                .Where(i => i.ClusterId == id)
                .Select(i => i.Community.Population ?? 0)
                .SumAsync() / 6;

            if (cluster == null)
                return NotFound();
            return View(new ClusterViewVm { Cluster = cluster, States = clusterStates, ClusterHHPpn = clusterHHPpn });
        }

        public async Task<IActionResult> ClusterDistricts(int? id, ClusterDistrictsListVm vm)
        {
            if (id == null) return NotFound();
            var cluster = await _context.Clusters.FindAsync(id);
            if (cluster == null) return NotFound();
            vm.Cluster = cluster;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ClusterStatus")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            Expression<Func<ClusterDistrictsView, bool>> filter = x => x.ClusterId == id;
            if (!String.IsNullOrEmpty(vm.DistrictName))
                filter = filter.And(i => i.DistrictName.Contains(vm.DistrictName));
            if (vm.StateId != null)
                filter = filter.And(i => i.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(i => i.RegionId == vm.RegionId);
            vm.ClusterDistricts = await _context.ClusterDistrictsView
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, null, null);
            return View(vm);
        }

        // GET: Registration/Clusters/Create
        [Permission("CLUSTERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["StateId"] = new MultiSelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View(new CreateClusterVm());
        }

        // POST: Registration/Clusters/Create
        [Permission("CLUSTERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClusterVm vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var parameters = new
                    {
                        ClusterName = vm.ClusterName,
                        CreatedById = User.GetUserId(),
                        StateIdsJson = System.Text.Json.JsonSerializer.Serialize(vm.StateIds)
                    };
                    var res = await _genericService.QueryAsync<int>("CreateCluster", parameters);
                    if (res.Code != 200)
                    {
                        TempData["Error"] = res.Msg;
                        return View(vm);
                    }
                    else
                    {
                        TempData["Success"] = "Cluster created successfully";
                        return RedirectToAction(nameof(Index));
                    }
                }
                
                ViewData["StateId"] = new MultiSelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateIds);
                if (vm.StateIds != null && vm.StateIds.Count > 0)
                    ViewData["DistrictId"] = new MultiSelectList(await _context.Districts
                        .Where(i => vm.RegionIds.Contains(i.RegionId.Value))
                        .Select(i => new { i.Id, i.Name })
                        .ToListAsync(), "Id", "Name");

                ViewData["RegionId"] = new MultiSelectList(await _context.Regions
                    .Where(i => vm.StateIds.Contains(i.StateId.Value))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name");

                if (vm.DistrictIds != null && vm.DistrictIds.Count > 0)
                    ViewData["CommunityId"] = new MultiSelectList(await _context.Communities
                        .Where(i => vm.DistrictIds.Contains(i.DistrictId))
                        .Select(i => new { i.Id, i.Name })
                        .ToListAsync(), "Id", "Name");

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while creating the cluster: {ex.Message}";
                return View(vm);
            }
        }

        // GET: Registration/Clusters/Edit/5
        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {
            var cluster = await _context.Clusters.FindAsync(id);
            if (cluster == null) return NotFound();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "ClusterStatus")
                    .Select(i => new { i.Id, i.Description })
                    .ToListAsync(), "Id", "Description");
            return View(new EditClusterVm
            {
                ClusterId = cluster.Id,
                StatusId = cluster.StatusId,
                ClusterName = cluster.ClusterName,
                ClusterHouseholdPolution = (await _context.ClusterCommunities
                    .Where(i => i.ClusterId == id)
                    .Select(i => i.Community.Population ?? 0)
                    .SumAsync() / 6)
            });
        }

        // POST: Registration/Clusters/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, EditClusterVm vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var parameters = new
                    {
                        Id = id,
                        Name = vm.ClusterName,
                        StatusId = vm.StatusId,
                        UserId = User.GetUserId()
                    };
                    var res = await _genericService.QueryAsync<string>("EditCluster", parameters);
                    if (res.Code == 200)
                    {
                        TempData["Success"] = res.Msg;
                        return RedirectToAction(nameof(Index), new { id });
                    }
                    TempData["Error"] = res.Msg;
                }
                ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                        .Where(i => i.ParentCode == "ClusterStatus")
                        .Select(i => new { i.Id, i.Description })
                        .ToListAsync(), "Id", "Description");
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while editing the cluster: {ex.Message}";
                return View(vm);
            }
        }

        [HttpGet]
        [Route("Registration/Clusters/GetClusterDistricts/{clusterIds}")]
        public async Task<JsonResult> GetClusterDistricts(string clusterIds)
        {
            if (String.IsNullOrEmpty(clusterIds) || clusterIds == "[]") return Json(new { });
            var parts = clusterIds.Trim('[', ']').Split(',');
            var intArray = parts.Select(int.Parse).ToList();

            var data = await _context.ClusterDistrictsView.OrderBy(i => i.DistrictName)
                .Where(i => intArray.Contains((int)i.ClusterId))
                .Select(x => new { id = x.DistrictId, name = x.DistrictName }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("Registration/Clusters/GetClusterCommunities/{clusterIds}/{districtIds}")]
        public async Task<JsonResult> GetClusterCommunities(string clusterIds, string districtIds)
        {
            if (String.IsNullOrEmpty(clusterIds) || clusterIds == "[]" || String.IsNullOrEmpty(districtIds) || districtIds == "[]") return Json(new { });
            var parts = clusterIds.Trim('[', ']').Split(',');
            var districtIdParts = districtIds.Trim('[', ']').Split(',');
            //check empty array
            if (parts.Length != 0 || districtIdParts.Length != 0)
            {
                var clusterIdList = parts.Select(int.Parse).ToList();
                var districtIdList = districtIdParts.Select(int.Parse).ToList();

                var data = await _context.ClusterCommunities
                    .Include(i => i.Community.District)
                    .OrderBy(i => i.Community.Name)
                    .Where(i => clusterIdList.Contains((int)i.ClusterId) && districtIdList.Contains((int)i.Community.DistrictId))
                    .Select(x => new { id = x.Id, name = x.Community.Name, group = x.Community.District.Name })
                    .ToListAsync();
                return Json(data);
            }
            else
            {
                return Json("");
            }
        }

        [HttpGet]
        [Route("Registration/Clusters/GetUnaddedClusterCommunities/{clusterId}/{districtIds}")]
        public async Task<JsonResult> GetUnaddedClusterCommunities(int clusterId, string districtIds)
        {
            if (String.IsNullOrEmpty(districtIds) || districtIds == "[]" || clusterId < 1) return Json(new { });
            try
            {
                var parts = districtIds.Trim('[', ']').Split(',');
                if (parts.Length != 0)
                {
                    var districtIdList = parts.Select(int.Parse).ToList();

                    var data = await _context.CommunityClusterAssignmentView
                        .Where(i => districtIdList.Contains((int)i.DistrictId) && i.ClusterId != clusterId)
                        .Select(x => new { id = x.CommunityId, name = x.CommunityName })
                        .Distinct()
                        .ToListAsync();
                    return Json(data);
                }
                else
                {
                    return Json("");
                }
                
            }
            catch
            {
                return Json("");
            }
        }

        // GET: Registration/Clusters/AddClusterCommunities/5
        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> AddClusterCommunities(int? id)
        {
            if (id == null) return NotFound();
            var cluster = await _context.Clusters.FindAsync(id);
            if (cluster == null) return NotFound();
            ViewData["StateId"] = new MultiSelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View(new AddClusterCommunitiesVm { ClusterId = cluster.Id });
        }

        // POST: Registration/Clusters/AddClusterCommunities/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> AddClusterCommunities(int id, AddClusterCommunitiesVm vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var parameters = new
                    {
                        ClusterId = id,
                        CommunityIdsJson = System.Text.Json.JsonSerializer.Serialize(vm.CommunityIds),
                        UserId = User.GetUserId()
                    };
                    var res = await _genericService.QueryAsync<int>("AddClusterCommunities", parameters);
                    if (res.Code == 200)
                    {
                        TempData["Success"] = $"{res.Data} Communities added to cluster successfully";
                        return RedirectToAction(nameof(Details), new { id });
                    }
                    else
                    {
                        TempData["Error"] = res.Msg;
                    }
                }
                
                ViewData["StateId"] = new MultiSelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                return View(new { ClusterId = id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(vm);
            }
            
        }

        // GET: Registration/Clusters/ClusterDistrictCommunities/5
        public async Task<IActionResult> ClusterCommunities(int? id, ClusterCommunitiesListVm vm)
        {
            if (id == null) return NotFound();
            var cluster = await _context.Clusters.FirstOrDefaultAsync(cd => cd.Id == id);
            if (cluster == null) return NotFound();
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(vm. PageSize);
            Expression<Func<ClusterCommunity, bool>> filter = x => x.ClusterId == id;
            if (!String.IsNullOrEmpty(vm.CommunityName))
                filter = filter.And(x => x.Community.Name.Contains(vm.CommunityName));
            if (vm.StateId != null)
                filter = filter.And(x => x.Community.District.Region.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(x => x.Community.District.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(x => x.Community.DistrictId == vm.DistrictId);
            vm.Cluster = cluster;
            vm.ClusterCommunities = await _context.ClusterCommunities
                .Include(i => i.Community).ThenInclude(i => i.District).ThenInclude(i => i.Region).ThenInclude(i => i.State)
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.Status)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);
            return View(vm);
        }

        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> EditClusterCommunity(int? id)
        {
            if (id == null) return NotFound();
            var clusterCommunity = await _context.ClusterCommunities.FirstOrDefaultAsync(cd => cd.Id == id);
            if (clusterCommunity == null) return NotFound();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ClusterStatus")
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name");
            return View(new EditClusterCommunityVm
            {
                ClusterId = clusterCommunity.ClusterId,
                StatusId = clusterCommunity.StatusId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("CLUSTERS:MODIFIER")]
        public async Task<IActionResult> EditClusterCommunity(int? id, EditClusterCommunityVm vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var parameters = new
                    {
                        Id = id,
                        StatusId = vm.StatusId,
                        UserId = User.GetUserId()
                    };
                    
                    var res = await _genericService.QueryAsync<EditClusterCommunityRes>("EditClusterCommunity", parameters);
                    if (res.Code == 200)
                    {
                        TempData["Success"] = res.Data.Single().Message;
                        return RedirectToAction(nameof(Details), new { id });
                    }
                    else
                    {
                        TempData["Error"] = res.Msg;
                        return RedirectToAction(nameof(Details), new { id = res.Data.Single().ClusterId });
                    }
                }
                ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "ClusterStatus")
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name");
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(vm);
            }
        }

        private bool ClusterExists(int id)
        {
            return _context.Clusters.Any(e => e.Id == id);
        }
    }

    class EditClusterCommunityRes
    {
        public string Message { get; set; }
        public int ClusterId { get; set; }
    }
}
