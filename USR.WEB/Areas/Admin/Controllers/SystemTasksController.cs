
namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class SystemTasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SystemTasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Permission("SETUP PARAMETERS:VIEW")]
        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            var page = model.Page ?? 1;
            var pageSize = model.PageSize ?? 10;

            Expression<Func<SystemTask, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(x => x.Name.Contains(model.Name));
            }
            model.SystemTasks = await _context.SystemTasks
                .Include("Children.Children.Children.Children")
                .Include(i => i.Parent)
                .Where(filter)
                .OrderBy(i => i.Order)
                .OrderBy(x => x.Parent.Name).ThenBy(x => x.Name)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(model.PageSize);
            return View(model);
        }

        [Permission("SETUP PARAMETERS:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemTask = await _context.SystemTasks
                .Include(s => s.Parent)
                .SingleOrDefaultAsync(m => m.Id == id);
            if (systemTask == null)
            {
                return NotFound();
            }

            return View(systemTask);
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["ParentId"] = new SelectList(await _context.SystemTasks.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", TempData["ParentId"]);
            return View();
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SystemTask systemTask)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemTask);
                await _context.SaveChangesAsync();
                TempData["ParentId"] = systemTask.ParentId;
                TempData["Order"] = systemTask.Order + 1;
                return RedirectToAction(nameof(Create));

                // return RedirectToAction(nameof(Index));
            }
            ViewData["ParentId"] = new SelectList(await _context.SystemTasks.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", systemTask.ParentId);
            return View(systemTask);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemTask = await _context.SystemTasks.SingleOrDefaultAsync(m => m.Id == id);
            if (systemTask == null)
            {
                return NotFound();
            }
            ViewData["ParentId"] = new SelectList(await _context.SystemTasks.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", systemTask.ParentId);
            return View(systemTask);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SystemTask systemTask)
        {
            if (id != systemTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemTask);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemTaskExists(systemTask.Id))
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
            ViewData["ParentId"] = new SelectList(await _context.SystemTasks.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", systemTask.ParentId);
            return View(systemTask);
        }

        // GET: Admin/SystemTasks/Delete/5
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemTask = await _context.SystemTasks
                .Include(s => s.Parent)
                .SingleOrDefaultAsync(m => m.Id == id);
            if (systemTask == null)
            {
                return NotFound();
            }

            return View(systemTask);
        }

        // POST: Admin/SystemTasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var systemTask = await _context.SystemTasks.SingleOrDefaultAsync(m => m.Id == id);
            _context.SystemTasks.Remove(systemTask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SystemTaskExists(int id)
        {
            return await _context.SystemTasks.AnyAsync(e => e.Id == id);
        }
    }
}