namespace USR.WEB.Areas.DataShare.Controllers
{
    [Area("DataShare")]
    [Authorize]
    public class DataBreachesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public DataBreachesController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("DATA BREACH:VIEW")]
        public async Task<IActionResult> Index(SystemTasksListViewModel model)
        {
            Expression<Func<DataBreach, bool>> filter = x => true;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            ViewBag.PageSize = this.GetPager(model.PageSize);

            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(i => i.Description.Contains(model.Name) || i.Scope.Contains(model.Name));
            }

            model.DataBreaches = await _context.DataBreaches
                .Include(s => s.CreatedBy)
                .Include(s => s.ModifiedBy)
                .Include(s => s.Status)
                .Include(s => s.NotificationMethod)
                .Include(s => s.ClosedBy)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            return View(model);
        }

        // GET: Admin/DataBreaches/Details/5
        [Permission("DATA BREACH:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataBreach = await _context.DataBreaches
                .Include(s => s.CreatedBy)
                .Include(s => s.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dataBreach == null)
            {
                return NotFound();
            }

            return View(dataBreach);
        }

        [Permission("DATA BREACH:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["CauseId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["NotificationMethodId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBNM").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View();
        }

        [Permission("DATA BREACH:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DataBreach dataBreach)
        {
            if (ModelState.IsValid)
            {
                dataBreach.CreatedById = User.GetUserId();
                dataBreach.CreatedOn = DateTime.UtcNow;
                dataBreach.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBS" && i.Code == "New").Select(i => i.Id).SingleAsync();
                _context.Add(dataBreach);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Data Breach recorded successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CauseId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.CauseId);
            ViewData["NotificationMethodId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBNM").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.NotificationMethodId);
            return View(dataBreach);
        }

        [Permission("DATA BREACH:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var dataBreach = await _context.DataBreaches.FindAsync(id);
            if (dataBreach == null)
            {
                return NotFound();
            }
            ViewData["CauseId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.CauseId);
            ViewData["NotificationMethodId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBNM").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.NotificationMethodId);
            return View(dataBreach);
        }

        [Permission("DATA BREACH:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DataBreach dataBreach)
        {
            if (id != dataBreach.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    dataBreach.ModifiedById = User.GetUserId();
                    dataBreach.ModifiedOn = DateTime.UtcNow;
                    _context.Update(dataBreach);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    var dataBreachExists = await DataBreachExists(dataBreach.Id);
                    if (!dataBreachExists)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Message"] = "Data Breach updated successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CauseId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.CauseId);
            ViewData["NotificationMethodId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBNM").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", dataBreach.NotificationMethodId);
            return View(dataBreach);
        }

        [Permission("DATA BREACH:CLOSE")]
        public async Task<IActionResult> Close(int id)
        {
            var data = await _context.DataBreaches
                .FirstOrDefaultAsync(d => d.Id == id);
            return View(data);
        }

        [HttpPost]
        [Permission("DATA BREACH:CLOSE")]
        public async Task<IActionResult> Close(ApprovalViewModel VM)
        {
            if (ModelState.IsValid)
            {
                var prog = await _context.DataBreaches.SingleAsync(i => i.Id == VM.Id);
                prog.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DBS" && i.Code == "Closed").Select(x => x.Id).SingleAsync();
                prog.ClosedOn = DateTime.UtcNow;
                prog.ClosedById = User.GetUserId();
                await _genericService.UpdateAsync(prog);
                TempData["Message"] = $"Data breach closed successfully";
            }
            return RedirectToAction("Index");
        }
        private async Task<bool> DataBreachExists(int id)
        {
            return await _context.DataBreaches.AnyAsync(e => e.Id == id);
        }
    }
}
