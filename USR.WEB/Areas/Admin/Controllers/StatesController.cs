using System.Linq.Dynamic.Core;
using USR.Business.Views;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("GEO LOCATIONS:VIEW")]
    public class StatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        static object GetColumnValue(SystemCodeDetailView data, string columnName)
        {

            var property = typeof(SystemCodeDetailView).GetProperty(columnName);
            return property.GetValue(data);
        }
        // GET: Admin/States
        public async Task<IActionResult> Index(GeoMasterListViewModel model)
        {
            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            ViewBag.PageSize = this.GetPager(model.PageSize);

            var query = _context.States
                .Include(s => s.CreatedBy)
                .Include(s => s.ModifiedBy)
                .AsQueryable();
            
            if (!string.IsNullOrEmpty(model.Name))
            {
                query = query.Where(x => x.Name.Contains(model.Name));
            }

            model.States = await query.ToPagedListAsync(page, pageSize);
            return View(model);
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var state = await _context.States
                .Include(s => s.CreatedBy)
                .Include(s => s.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (state == null)
            {
                return NotFound();
            }

            return View(state);
        }

        [Permission("GEO LOCATIONS:ENTRY")]
        public IActionResult Create()
        {
            return View();
        }

        [Permission("GEO LOCATIONS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(State state)
        {
            if (ModelState.IsValid)
            {
                state.CreatedById = User.GetUserId();
                state.CreatedOn = DateTime.UtcNow;
                _context.Add(state);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(state);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var state = await _context.States.FindAsync(id);
            if (state == null)
            {
                return NotFound();
            }

            return View(state);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, State state)
        {
            if (id != state.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    state.ModifiedById = User.GetUserId();
                    state.ModifiedOn = DateTime.UtcNow;
                    _context.Update(state);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await StateExists(state.Id))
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

            return View(state);
        }

        // GET: Admin/States/Delete/5
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var state = await _context.States
                .Include(s => s.CreatedBy)
                .Include(s => s.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (state == null)
            {
                return NotFound();
            }

            return View(state);
        }

        // POST: Admin/States/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var state = await _context.States.FindAsync(id);
            _context.States.Remove(state);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private async Task<bool> StateExists(int id)
        {
            return await _context.States.AnyAsync(e => e.Id == id);
        }
    }
}
