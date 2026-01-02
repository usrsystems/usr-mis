using System.Linq.Expressions;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class SmsTemplatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public SmsTemplatesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(SmsListViewModel model)
        {
            Expression<Func<SmsTemplate, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(model.Search))
                filter = filter.And(i => i.Template.Contains(model.Search) || i.PlaceholderKeys.Contains(model.Search));

            if (model.CategoryId != null)
                filter = filter.And(i => i.CategoryId == model.CategoryId);

            model.SmsTemplates = await _context.SmsTemplates
                .Include(x => x.Category)
                .Where(filter)
                .OrderByDescending(x => x.Id)
                .ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);

            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "SMSCategories").Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", model.CategoryId);

            ViewBag.PageSize = this.GetPager(model.PageSize);

            return View(model);
        }
        // GET: SmsTemplate/Create
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "SMSCategories")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            return View();
        }

        // POST: SmsTemplate/Create
        [HttpPost]
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create(SmsTemplate model)
        {
            if (ModelState.IsValid)
            {
                _context.SmsTemplates.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "SMSCategories")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", model.CategoryId);
            return View(model);
        }

        // GET: SmsTemplate/Edit/{id}
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {
            var template = await _context.SmsTemplates.FindAsync(id);
            if (template == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "SMSCategories")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", template.CategoryId);

            return View(template);
        }

        // POST: SmsTemplate/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, SmsTemplate vm)
        {
            if (id != vm.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _context.Update(vm);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "SMSCategories")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", vm.CategoryId);

            return View(vm);
        }

        // GET: SmsTemplate/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var template = await _context.SmsTemplates.FindAsync(id);
            if (template == null)
            {
                return NotFound();
            }
            return View(template);
        }

        // POST: SmsTemplate/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Delete(int id)
        {
            var template = await _context.SmsTemplates.FindAsync(id);
            if (template == null)
            {
                return NotFound();
            }

            _context.SmsTemplates.Remove(template);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
