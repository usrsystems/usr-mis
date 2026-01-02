using System.Linq.Expressions;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PartnerProgrammeController : Controller
    {

        private readonly ApplicationDbContext _context;

        public PartnerProgrammeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Programmes

        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            Expression<Func<PartnerProgramme, bool>> filter = x => true;
            model.PartnerProgrammes = await _context.PartnerProgrammes.Include(p => p.CreatedBy).Include(p => p.ModifiedBy)
                                          .Where(filter).OrderBy(x => x.Name).ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);
            return View(model);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programme = await _context.PartnerProgrammes
                .Include(p => p.BeneficiaryType)
                .Include(p => p.BenefitType)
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
        public async Task<IActionResult> Create()
        {

            ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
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

                var loggedinUser = User.GetUserId();
                programme.CreatedById = loggedinUser;
                programme.CreatedOn = DateTime.UtcNow; ;
                _context.Add(programme);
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

                    var loggedinUser = User.GetUserId();
                    programme.ModifiedById = loggedinUser;
                    programme.ModifiedOn = DateTime.UtcNow; ;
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

                ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BenefitTypeId);
                ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BeneficiaryTypeId);
                ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.ExitReasonId);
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
