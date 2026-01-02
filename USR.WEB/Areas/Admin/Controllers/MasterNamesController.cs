
using System.Linq.Expressions;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("NAMES DICTIONARY:APPROVED NAMES")]
    public class MasterNamesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MasterNamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/MasterNames
        public async Task<IActionResult> Index(MasterNamesListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            Expression<Func<MasterName, bool>> filter = x => x.Id != 0;

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(x => x.Name.Contains(vm.Name) || vm.Name.Contains(x.Name));
            }

            vm.MasterNames = await _context.MasterNames
                .Where(filter)
                .Include(m => m.CreatedBy)
                .Include(m => m.Parent)
                .Include(m => m.Gender)
                .Include(m => m.Language)
                .OrderBy(x => x.Name)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        // GET: Admin/MasterNames/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masterName = await _context.MasterNames.Include(m => m.CreatedBy).Include(m => m.Parent).FirstOrDefaultAsync(m => m.Id == id);
            if (masterName == null)
            {
                return NotFound();
            }

            return View(masterName);
        }


        // GET: Admin/MasterNames/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masterName = await _context.MasterNames.FindAsync(id);
            if (masterName == null)
            {
                return NotFound();
            }

            ViewData["LanguageId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MasterNameLanguage").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", masterName.LanguageId);

            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MasterNamesSex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", masterName.GenderId);
            return View(masterName);
        }

        // POST: Admin/MasterNames/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,IsActive")] MasterName masterName)
        {
            if (id != masterName.Id)
            {
                return NotFound();
            }

            //masterName.ModifiedById = User.GetUserId();
            //masterName.CreatedOn = DateTime.Now;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(masterName);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await MasterNameExists(masterName.Id))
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


            ViewData["LanguageId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MasterNameLanguage").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", masterName.LanguageId);

            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MasterNamesSex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", masterName.GenderId);

            return View(masterName);
        }

        // GET: Admin/MasterNames/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masterName = await _context.MasterNames
                .Include(m => m.CreatedBy)
                .Include(m => m.Gender)
                .Include(m => m.Parent)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (masterName == null)
            {
                return NotFound();
            }

            return View(masterName);
        }

        // POST: Admin/MasterNames/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var masterName = await _context.MasterNames.FindAsync(id);
            if (masterName != null)
            {
                _context.MasterNames.Remove(masterName);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MasterNameExists(int id)
        {
            return await _context.MasterNames.AnyAsync(e => e.Id == id);
        }
    }
}
