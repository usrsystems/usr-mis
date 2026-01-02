using System.Linq.Expressions;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProgrammesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            Expression<Func<PartnerProgramme, bool>> filter = x => true;

            model.PartnerProgrammes = await _context.PartnerProgrammes
                .Include(p => p.CreatedBy)
                .Include(p => p.ModifiedBy)
                .Where(filter)
                .OrderBy(x => x.Name)
                .ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);


            return View(model);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programme = await _context.PartnerProgrammes
                .Include(p => p.CreatedBy)
                .Include(p => p.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programme == null)
            {
                return NotFound();
            }

            return View(programme);
        }

        // GET: Admin/Programmes/Create
        public IActionResult Create()
        {

            return View();
        }

        // POST: Admin/Programmes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Code,Name,ModifiedOn,ModifiedById,CreatedOn,CreatedById")] PartnerProgramme programme)
        {
            if (ModelState.IsValid)
            {
                await _context.AddAsync(programme);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(programme);
        }

        // GET: Admin/Programmes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programme = await _context.PartnerProgrammes.FindAsync(id);
            if (programme == null)
            {
                return NotFound();
            }

            return View(programme);
        }

        // POST: Admin/Programmes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,ModifiedOn,ModifiedById,CreatedOn,CreatedById")] PartnerProgramme programme)
        {
            if (id != programme.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(programme);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProgrammeExists(programme.Id))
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

            return View(programme);
        }

        // GET: Admin/Programmes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programme = await _context.PartnerProgrammes
                .Include(p => p.CreatedBy)
                .Include(p => p.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programme == null)
            {
                return NotFound();
            }

            return View(programme);
        }

        // POST: Admin/Programmes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var programme = await _context.PartnerProgrammes.FindAsync(id);
            _context.PartnerProgrammes.Remove(programme);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ProgrammeExists(int id)
        {
            return await _context.PartnerProgrammes.AnyAsync(e => e.Id == id);
        }
    }
}
