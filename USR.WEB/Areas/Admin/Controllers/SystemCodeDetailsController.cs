
using System.Linq.Expressions;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class SystemCodeDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public SystemCodeDetailsController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(SystemTasksListViewModel vm)
        {
            Expression<Func<SystemCodeDetail, bool>> filter = x => x.Id > 0;

            if (vm.Name != null)
            {
                filter = filter.And(c => c.Description.Contains(vm.Name));
            }
            if (vm.Code != null)
            {
                filter = filter.And(c => c.Code.Contains(vm.Code));
            }
            if (vm.ParentCode != null)
            {
                filter = filter.And(c => c.SystemCode.Code.Contains(vm.ParentCode));
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);


            vm.SystemCodeDetails = await _context.SystemCodeDetails
                .Where(filter)
                .OrderBy(i => i.SystemCodeId).ThenBy(i => i.OrderNo)
                .ThenBy(i => i.OrderNo)
                .Include(s => s.SystemCode).Where(i => i.SystemCode.Code != "Deleted")
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        // GET: Admin/SystemCodeDetails/Create
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            var systemCodeId = TempData["SystemCodeId"];
            ViewData["SystemCodeId"] = new SelectList(await _context.SystemCodes
                .OrderBy(x => x.Description)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", systemCodeId);
            var model = new SystemCodeDetail();

            if (systemCodeId != null)
            {

                model.SystemCodeId = (int)systemCodeId;
            }


            return View(model);
        }

        // POST: Admin/SystemCodeDetails/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create(SystemCodeDetail systemCodeDetail)
        {
            if (ModelState.IsValid)
            {
                await _context.AddAsync(systemCodeDetail);
                await _context.SaveChangesAsync();
                TempData["SystemCodeId"] = systemCodeDetail.SystemCodeId;
                TempData["Order"] = systemCodeDetail.OrderNo + 1;
                return RedirectToAction(nameof(Create));
            }
            ViewData["SystemCodeId"] = new SelectList(await _context.SystemCodes
                .OrderBy(x => x.Description)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", systemCodeDetail.SystemCodeId);
            return View(systemCodeDetail);
        }

        // GET: Admin/SystemCodeDetails/Edit/5
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemCodeDetail = await _context.SystemCodeDetails.SingleOrDefaultAsync(m => m.Id == id);
            if (systemCodeDetail == null)
            {
                return NotFound();
            }
            ViewData["SystemCodeId"] = new SelectList(await _context.SystemCodes
                .OrderBy(x => x.Description)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", systemCodeDetail.SystemCodeId);
            return View(systemCodeDetail);
        }

        // POST: Admin/SystemCodeDetails/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, SystemCodeDetail systemCodeDetail)
        {
            if (id != systemCodeDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemCodeDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemCodeDetailExists(systemCodeDetail.Id))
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
            ViewData["SystemCodeId"] = new SelectList(await _context.SystemCodes
                .OrderBy(x => x.Description)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", systemCodeDetail.SystemCodeId);
            return View(systemCodeDetail);
        }


        // POST: Admin/SystemCodeDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var systemCodeDetail = await _context.SystemCodeDetails.SingleOrDefaultAsync(m => m.Id == id);
            _context.SystemCodeDetails.Remove(systemCodeDetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SystemCodeDetailExists(int id)
        {
            return await _context.SystemCodeDetails.AnyAsync(e => e.Id == id);
        }
    }
}