namespace USR.Web.Areas.Admin.Controllers
{
    using System.Linq.Expressions;

    [Area("Admin")]
    [Authorize]
    [Permission("GEO LOCATIONS:VIEW")]
    public class DistrictsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public readonly GenericService _genericService;

        public DistrictsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(int? id, GeoMasterListViewModel model)
        {

            Expression<Func<District, bool>> filter = x => true;
            if (id != null)
            {
                filter = filter.And(i => i.RegionId == id);
            }

            var pageSize = model.PageSize ?? 20;
            var page = model.Page ?? 1;
            
            if (!String.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(x => x.Name.Contains(model.Name));
            }

            model.Districts = await _context.Districts
                .OrderBy(i => i.Name)
                .Include(d => d.Region.State)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(model.PageSize);

            return View(model);
        }


        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create(District district)
        {
            if (ModelState.IsValid)
            {
                await _genericService.AddAsync(district);
                TempData["Message"] = "District created successfully";
                return RedirectToAction(nameof(Index));
            }

            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", district.RegionId);

            return View(district);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var district = await _context.Districts.FindAsync(id);
            if (district == null)
            {
                return NotFound();
            }

            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", district.RegionId);

            return View(district);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, District district)
        {
            if (id != district.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _genericService.UpdateAsync(district);
                }
                catch (DbUpdateConcurrencyException)
                {
                    var districtExists = await DistrictExists(district.Id);
                    if (!districtExists)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Message"] = "District created successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", district.RegionId);
            return View(district);
        }



        private async Task<bool> DistrictExists(int id)
        {
            return await _context.Districts.AnyAsync(e => e.Id == id);
        }
    }
}
