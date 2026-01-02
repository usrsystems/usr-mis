using System.Linq.Expressions;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("NAMES DICTIONARY:PROPOSED NAMES")]
    public class ProposedMasterNamesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public ProposedMasterNamesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        // GET: Admin/ProposedMasterNames
        public async Task<IActionResult> Index(MasterNamesListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            Expression<Func<ProposedMasterName, bool>> filter = x => x.Id != 0;

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(x => x.Name.Contains(vm.Name) || vm.Name.Contains(x.Name));
            }

            vm.ProposedMasterNames = await _context.ProposedMasterNames
                .Where(filter)
                .Include(m => m.CreatedBy)
                .Include(m => m.Status)
                .OrderByDescending(x => x.Name)
                .ToPagedListAsync(page, pageSize);
            ViewData["PageSize"] = this.GetPager(vm.PageSize);

            return View(vm);
        }

        // GET: Admin/ProposedMasterNames/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proposedMasterName = await _context.ProposedMasterNames
                .Include(p => p.ApprovedBy)
                .Include(p => p.CreatedBy)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proposedMasterName == null)
            {
                return NotFound();
            }

            return View(proposedMasterName);
        }

        // GET: Admin/ProposedMasterNames/Create
        public async Task<IActionResult> Create()
        {
            ViewData["ApprovedById"] = new SelectList(await _context.Users.Select(i => new { i.Id }).ToListAsync(), "Id", "Id");
            ViewData["CreatedById"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id }).ToListAsync(), "Id", "Id");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Select(i => new { i.Id }).ToListAsync(), "Id", "Id");
            return View();
        }

        // POST: Admin/ProposedMasterNames/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,StatusId,CreatedOn,CreatedById,ApprovedOn,ApprovedById")] ProposedMasterName proposedMasterName)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proposedMasterName);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ApprovedById"] = new SelectList(await _context.Users.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.ApprovedById);
            ViewData["CreatedById"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.CreatedById);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.StatusId);
            return View(proposedMasterName);
        }

        // GET: Admin/ProposedMasterNames/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proposedMasterName = await _context.ProposedMasterNames.FindAsync(id);
            if (proposedMasterName == null)
            {
                return NotFound();
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.StatusId);
            return View(proposedMasterName);
        }

        // POST: Admin/ProposedMasterNames/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,StatusId,CreatedOn,CreatedById,ApprovedOn,ApprovedById")] ProposedMasterName proposedMasterName)
        {
            if (id != proposedMasterName.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proposedMasterName);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProposedMasterNameExists(proposedMasterName.Id))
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
            ViewData["ApprovedById"] = new SelectList(await _context.Users.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.ApprovedById);
            ViewData["CreatedById"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.CreatedById);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Select(i => new { i.Id }).ToListAsync(), "Id", "Id", proposedMasterName.StatusId);
            return View(proposedMasterName);
        }

        // GET: Admin/ProposedMasterNames/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proposedMasterName = await _context.ProposedMasterNames
                .Include(p => p.ApprovedBy)
                .Include(p => p.CreatedBy)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proposedMasterName == null)
            {
                return NotFound();
            }

            return View(proposedMasterName);
        }

        // POST: Admin/ProposedMasterNames/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proposedMasterName = await _context.ProposedMasterNames.FindAsync(id);
            if (proposedMasterName != null)
            {
                _context.ProposedMasterNames.Remove(proposedMasterName);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ProposedMasterNameExists(int id)
        {
            return await _context.ProposedMasterNames.AnyAsync(e => e.Id == id);
        }



        public async Task<IActionResult> Approve(int? id)
        {
            var proposedStatuses = new[] { "Approved", "Rejected" };
            if (id == null)
            {
                return NotFound();
            }

            var proposedMasterName = await _context.ProposedMasterNames.Include(x => x.Status).Include(x => x.CreatedBy).SingleOrDefaultAsync(x => x.Id == id);
            if (proposedMasterName == null)
            {
                return NotFound();
            }
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "DataRequestStatus" && proposedStatuses.Contains(x.Code)), "Id", "Description", proposedMasterName.StatusId);
            return View(proposedMasterName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, [Bind("Id,Name,StatusId")] ProposedMasterName proposedMasterName)
        {
            if (id != proposedMasterName.Id)
            {
                return NotFound();
            }

            var proposedStatuses = new[] { "Approved", "Rejected" };
            try
            {
                var approve = await _genericService.QuerySingleOrDefaultAsync<IdName>("ProposedNameApprove", new
                {
                    Id = proposedMasterName.Id,
                    proposedMasterName.StatusId,
                    UserId = User.GetUserId()
                });

                if (approve.Code == 200)
                {
                    TempData["Success"] = "Success approval operation";
                }
                else
                {
                    TempData["Error"] = "An error occurred";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException e)
            {
                TempData["Error"] = "An error occurred";
                ElmahExtensions.RaiseError(e);
            }

            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "DataRequestStatus" && proposedStatuses.Contains(x.Code)), "Id", "Description", proposedMasterName.StatusId);

            return View(proposedMasterName);
        }


    }
}
