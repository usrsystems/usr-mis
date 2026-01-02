namespace USR.Web.Areas.Grievances.Controllers
{
    [Area("Grievances")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class CategoryTasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public CategoryTasksController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(int id)
        {
            var data = _context.GrievanceCategoryTasks
                .Include(i=>i.CreatedBy)
                .Include(i => i.ModifiedBy)
                .OrderBy(i => i.CategoryId).ThenBy(i=>i.OrderNo)
                .ThenBy(i => i.OrderNo)
                .Include(s => s.Category)
                .Where(x=>x.CategoryId==id);
            return View(await data.ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            var categoryId = TempData["CategoryId"];
            ViewData["CategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            var model = new GrievanceCategoryTask();
            if (categoryId != null)
                model.CategoryId = (int)categoryId;
           
            return View(model);
        }

        // POST: Admin/GrievanceCategoryTasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GrievanceCategoryTask grievanceCategoryTask)
        {
            if (ModelState.IsValid)
            {
                grievanceCategoryTask.CreatedById = User.GetUserId();
                grievanceCategoryTask.CreatedOn = DateTime.UtcNow;
                await _context.AddAsync(grievanceCategoryTask);
                await _context.SaveChangesAsync();
                TempData["CategoryId"] = grievanceCategoryTask.CategoryId;
                TempData["Order"] = grievanceCategoryTask.OrderNo + 1;
                TempData["Success"] = "Item saved successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",grievanceCategoryTask.CategoryId);
            return View(grievanceCategoryTask);
        }

        // GET: Admin/GrievanceCategoryTasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grievanceCategoryTask = await _context.GrievanceCategoryTasks.SingleOrDefaultAsync(m => m.Id == id);
            if (grievanceCategoryTask == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", grievanceCategoryTask.CategoryId);
            return View(grievanceCategoryTask);
        }

        // POST: Admin/GrievanceCategoryTasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,GrievanceCategoryTask grievanceCategoryTask)
        {
            if (id != grievanceCategoryTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    grievanceCategoryTask.ModifiedById = User.GetUserId();
                    grievanceCategoryTask.ModifiedOn = DateTime.UtcNow;
                    _context.Update(grievanceCategoryTask);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemCodeDetailExists(grievanceCategoryTask.Id))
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
            ViewData["CategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", grievanceCategoryTask.CategoryId);
            return View(grievanceCategoryTask);
        }

        
        // POST: Admin/GrievanceCategoryTasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grievanceCategoryTask = await _context.GrievanceCategoryTasks.SingleOrDefaultAsync(m => m.Id == id);
            _context.GrievanceCategoryTasks.Remove(grievanceCategoryTask);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SystemCodeDetailExists(int id)
        {
            return await _context.GrievanceCategoryTasks.AnyAsync(e => e.Id == id);
        }
    }
}