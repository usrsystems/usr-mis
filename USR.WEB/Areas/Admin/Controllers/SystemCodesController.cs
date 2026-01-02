using System.Linq.Expressions;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class SystemCodesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public SystemCodesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(SystemTasksListViewModel vm)
        {
            Expression<Func<SystemCode, bool>> filter = x => x.Id > 0;

            if (vm.Name != null)
            {
                filter = filter.And(c => c.Description.Contains(vm.Name));
            }
            if (vm.Code != null)
            {
                filter = filter.And(c => c.Code.Contains(vm.Code));
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.SystemCodes = await _context.SystemCodes
                .Where(filter)
                .OrderBy(x => x.Code)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        [Permission("SETUP PARAMETERS:ENTRY")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create(SystemCode systemCode)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemCode);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(systemCode);
        }

        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var systemCode = await _context.SystemCodes.SingleOrDefaultAsync(m => m.Id == id);
            if (systemCode == null)
            {
                return NotFound();
            }
            return View(systemCode);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, SystemCode systemCode)
        {
            if (id != systemCode.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemCode);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SystemCodeExists(systemCode.Id))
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
            return View(systemCode);
        }

        private async Task<bool> SystemCodeExists(int id)
        {
            return await _context.SystemCodes.AnyAsync(e => e.Id == id);
        }
    }
}