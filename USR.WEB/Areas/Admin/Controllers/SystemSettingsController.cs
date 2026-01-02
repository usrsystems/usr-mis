namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class SystemSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SystemSettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/SystemSettings
        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            var page = model.Page ?? 1;
            var pageSize = model.PageSize ?? 10;

            ViewBag.PageSize = this.GetPager(model.PageSize);
            Expression<Func<SystemSetting, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(x => x.key.Contains(model.Name));
            }

            model.SystemSettings = await _context.SystemSettings
                .OrderBy(x => x.key)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            return View(model);
        }

        public IActionResult Resources()
        {
            return View();
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemSetting = await _context.SystemSettings
                .SingleOrDefaultAsync(m => m.Id == id);
            if (systemSetting == null)
            {
                return NotFound();
            }

            return View(systemSetting);
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        public IActionResult Create()
        {
            return View();
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SystemSetting systemSetting)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemSetting);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(systemSetting);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemSetting = await _context.SystemSettings.SingleOrDefaultAsync(m => m.Id == id);
            if (systemSetting == null)
            {
                return NotFound();
            }
            return View(systemSetting);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SystemSetting systemSetting)
        {
            if (id != systemSetting.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemSetting);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemSettingExists(systemSetting.Id))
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
            return View(systemSetting);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemSetting = await _context.SystemSettings.SingleOrDefaultAsync(m => m.Id == id);
            if (systemSetting == null)
            {
                return NotFound();
            }

            return View(systemSetting);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var systemSetting = await _context.SystemSettings.SingleOrDefaultAsync(m => m.Id == id);
            _context.SystemSettings.Remove(systemSetting);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SystemSettingExists(int id)
        {
            return await _context.SystemSettings.AnyAsync(e => e.Id == id);
        }
    }
}