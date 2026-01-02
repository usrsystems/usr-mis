namespace USR.Web.Areas.Grievances.Controllers
{
    [Area("Grievances")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class GrievanceCategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public GrievanceCategoriesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.GrievanceCategories.Include(x=>x.Urgency).Include(x => x.CreatedBy).ToListAsync();
            return View(categories);
        }

        [Permission("Settings:Manage")]
        public async Task<IActionResult> Create()
        {

            ViewData["UrgencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(x=>x.ParentCode=="GrievancePriority").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Settings:Manage")]
        public async Task<IActionResult> Create(GrievanceCategory grievanceCategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(grievanceCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["UrgencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "GrievancePriority").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievanceCategory.UrgencyId);

            return View(grievanceCategory);
        }

        [Permission("Settings:Manage")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var grievanceCategory = await _context.GrievanceCategories.SingleOrDefaultAsync(m => m.Id == id);
            if (grievanceCategory == null)
            {
                return NotFound();
            }

            ViewData["UrgencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "GrievancePriority").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievanceCategory.UrgencyId);

            return View(grievanceCategory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Settings:Manage")]
        public async Task<IActionResult> Edit(int id, GrievanceCategory grievanceCategory)
        {
            if (id != grievanceCategory.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grievanceCategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemCodeExists(grievanceCategory.Id))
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
            return View(grievanceCategory);
        }

        private async Task<bool> SystemCodeExists(int id)
        {
            return await _context.GrievanceCategories.AnyAsync(e => e.Id == id);
        }
    }
}