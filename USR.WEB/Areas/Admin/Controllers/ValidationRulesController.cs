namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class ValidationRulesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public ValidationRulesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            ViewBag.PageSize = this.GetPager(model.PageSize);

            model.DataValidationRules = await _context.DataValidationRules.OrderBy(i => i.Id).ToPagedListAsync(page, pageSize);
            return View(model);
        }

        [Permission("Settings:Manage")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Settings:Manage")]
        public async Task<IActionResult> Create(DataValidationRule validationRule)
        {
            if (ModelState.IsValid)
            {
                _context.Add(validationRule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Create));
            }
            return View(validationRule);
        }

        [Permission("Settings:Manage")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var validationRule = await _context.DataValidationRules.SingleOrDefaultAsync(m => m.Id == id);
            if (validationRule == null)
            {
                return NotFound();
            }
            return View(validationRule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Settings:Manage")]
        public async Task<IActionResult> Edit(int id, DataValidationRule validationRule)
        {
            if (id != validationRule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(validationRule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemCodeExists(validationRule.Id))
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
            return View(validationRule);
        }

        private async Task<bool> SystemCodeExists(int id)
        {
            return await _context.SystemCodes.AnyAsync(e => e.Id == id);
        }
    }
}