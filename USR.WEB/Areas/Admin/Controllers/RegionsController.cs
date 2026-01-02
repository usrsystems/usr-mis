

using System.Linq.Expressions;

namespace BaxMIS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("GEO LOCATIONS:VIEW")]
    public class RegionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public readonly GenericService _genericService;
        public RegionsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        // GET: Admin/Regions
        public async Task<IActionResult> Index(int? id, GeoMasterListViewModel model)
        {
            Expression<Func<Region, bool>> filter = x => true;
            if (id != null)
            {
                filter = filter.And(i => i.StateId == id);
            }

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(x => x.Name.Contains(model.Name));
            }

            model.Regions = await _context.Regions
                .Include(r => r.State)
                .Where(filter)
                .OrderBy(i => i.Name)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(model.PageSize);

            return View(model);
        }

        // GET: Admin/Regions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var region = await _context.Regions
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.State)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (region == null)
            {
                return NotFound();
            }

            return View(region);
        }

        // GET: Admin/Regions/Create
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create(Region region)
        {
            if (ModelState.IsValid)
            {
                region.CreatedById = User.GetUserId();
                region.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(region);
                TempData["Message"] = "Region created successfully";

                return RedirectToAction(nameof(Index));
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", region.StateId);
            return View(region);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var region = await _context.Regions.FindAsync(id);
            if (region == null)
            {
                return NotFound();
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", region.StateId);
            return View(region);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Region region)
        {
            if (id != region.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    region.CreatedById = User.GetUserId();
                    region.CreatedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(region);

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await RegionExists(region.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["Message"] = "Region updated successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", region.StateId);
            return View(region);
        }

        // GET: Admin/Regions/Delete/5
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var region = await _context.Regions
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.State)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (region == null)
            {
                return NotFound();
            }

            return View(region);
        }

        // POST: Admin/Regions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            _context.Regions.Remove(region);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> RegionExists(int id)
        {
            return await _context.Regions.AnyAsync(e => e.Id == id);
        }
    }
}
