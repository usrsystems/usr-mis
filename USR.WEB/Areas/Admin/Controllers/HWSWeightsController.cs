namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class HWSWeightsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;

        public HWSWeightsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            Expression<Func<HWSWeight, bool>> filter = x => true;
            if (model.Name != null) {
                filter = filter.And(x => x.HWSConstant.Name.Contains(model.Name));
            }
            
            model.HWSWeights = await _context.HWSWeights
                .Include(i => i.HWSConstant)
                .Include(i => i.Category)
                .Where(filter)
                .ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);

            ViewBag.PageSize = this.GetPager(model.PageSize);

            return View(model);
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create(HWSWeight hWSWeight)
        {
          
            if (ModelState.IsValid)
            {
                // No duplicates
                if (await _context.HWSWeights.AnyAsync(x => x.HWSConstantId == hWSWeight.HWSConstantId && x.CategoryId == hWSWeight.CategoryId))
                {
                    TempData["Error"] = "This HWS Constant already exists for this category";
                    ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                    return View(hWSWeight);
                }
                _context.Add(hWSWeight);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View(hWSWeight);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var welfareConstant = await _context.HWSWeights.Include(i => i.HWSConstant)
                                                           .Include(i => i.Category)
                                                           .Where(i => i.Id == id).FirstOrDefaultAsync();
            var pmtModel = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PMTRegionModel").ToListAsync();
            if (welfareConstant == null)
            {
                return NotFound();
            }


            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", welfareConstant.CategoryId);
            ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", welfareConstant.HWSConstantId);


            return View(welfareConstant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, HWSWeight hWSWeight)
        {
            if (id != hWSWeight.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (await _context.HWSWeights.AnyAsync(x => x.HWSConstantId == hWSWeight.HWSConstantId && x.CategoryId == hWSWeight.CategoryId))
                    {
                        TempData["Error"] = "A HWS Constant already exists for the selected category";
                        ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                        ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                        return View(hWSWeight);
                    }

                    _context.Update(hWSWeight);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ConstantExists(hWSWeight.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));

            }
            // var pmtModel = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PMTRegionModel").ToListAsync();

            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMTRegionModel").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", hWSWeight.CategoryId);
            ViewData["HWSConstantId"] = new SelectList(await _context.HWSConstants.Include(x => x.PMTParameter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", hWSWeight.HWSConstantId);

            return View();
        }


        private async Task<bool> ConstantExists(int id)
        {
            return await _context.HWSWeights.AnyAsync(e => e.Id == id);
        }
    }
}
