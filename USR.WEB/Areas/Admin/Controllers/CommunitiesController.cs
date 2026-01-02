using System.Linq.Expressions;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("GEO LOCATIONS:VIEW")]
    public class CommunitiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public readonly GenericService _genericService;
        public CommunitiesController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(int? id, SystemTasksListViewModel model)
        {
            Expression<Func<Community, bool>> filter = x => true;
            if (id != null)
            {
                filter = filter.And(i => i.DistrictId == id);
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(i => i.Name.Contains(model.Name));
            }

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            ViewBag.PageSize = this.GetPager(model.PageSize);

            model.Communities = await _context.Communities
                .OrderBy(i => i.Name)
                .Include(i => i.Designation)
                .Include(i => i.District.Region.State)
                .OrderBy(i => i.Name)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(model.PageSize);
            return View(model);
        }

        // GET: Admin/Communities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var community = await _context.Communities
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(i => i.Designation)
                .Include(r => r.District)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (community == null)
            {
                return NotFound();
            }

            return View(community);
        }

        // GET: Admin/Communities/Create
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DesignationId"] = new SelectList(await _context.SystemCodeDetails
            .Where(i => i.SystemCode.Code == "PMTRegionModel" && i.Code=="Urban"|| i.Code=="Rural")
            .Select(i => new { i.Id, i.Description })
            .ToListAsync(), "Id", "Description");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> CreateAsync(Community community)
        {
            if (ModelState.IsValid)
            {

                community.CreatedById = User.GetUserId();
                community.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(community);
                TempData["Message"] = "Community created successfully";
                return RedirectToAction(nameof(Index));
            }
            var selectedRegion = await _context.Regions
                .Include(i => i.State)
                .Where(i => i.Id == community.District.RegionId).FirstOrDefaultAsync();


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.Id);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", community.DistrictId);
            ViewData["DesignationId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PMTRegionModel" && i.OrderNo < 3)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", community.DesignationId);

            return View(community);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var community = await _context.Communities.Include(i => i.District).Where(i => i.Id == id).FirstAsync();
            if (community == null)
            {
                return NotFound();
            }
            var selectedRegion = await _context.Regions
                                .Include(i => i.State)
                                .Where(i => i.Id == community.District.RegionId).FirstOrDefaultAsync();


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.StateId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", community.DistrictId);
            ViewData["DesignationId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PMTRegionModel" && i.OrderNo < 3)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", community.DesignationId);
            //ViewData["DesignationId"] = new SelectList(await _context.SystemCodeDetails.Where(i => i.SystemCode.Code ==  "PMTRegionModel" && i.OrderNo<3).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Description",community.DesignationId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.Id);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", community.DistrictId);

            return View(community);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAsync(int id, Community community)
        {
            if (id != community.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    community.CreatedById = User.GetUserId();
                    community.CreatedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(community);

                }
                catch (DbUpdateConcurrencyException)
                {
                    var communityExists = await CommunityExists(community.Id);
                    if (!communityExists)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["Message"] = "Community updated successfully";
                return RedirectToAction(nameof(Index));
            }

            var selectedRegion = await _context.Regions
                                    .Include(i => i.State)
                                   .Where(i => i.Id == community.District.RegionId).FirstOrDefaultAsync();


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.StateId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", community.DistrictId);
            ViewData["DesignationId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PMTRegionModel" && i.OrderNo < 3)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", community.DesignationId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", selectedRegion.Id);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", community.DistrictId);

            return View(community);
        }

        // GET: Admin/Communities/Delete/5
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var community = await _context.Communities
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (community == null)
            {
                return NotFound();
            }

            return View(community);
        }

        // POST: Admin/Communities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var community = await _context.Communities.FindAsync(id);
            _context.Communities.Remove(community);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CommunityExists(int id)
        {
            return await _context.Communities.AnyAsync(e => e.Id == id);
        }
    }
}

