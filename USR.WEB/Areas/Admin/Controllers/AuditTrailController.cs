using System.Linq.Expressions;
// ReSharper disable All

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin")]
    [Authorize]
    [Permission("AUDIT TRAIL:VIEW")]
    public class AuditTrailController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuditTrailController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("audit-trail", Name = "AuditTrail")]
        public async Task<IActionResult> Index(AuditTrailListViewModel vm)
        {
            Expression<Func<AuditTrail, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.ChangeType))
                filter = filter.And(i => i.ChangeType == vm.ChangeType);

            if (!string.IsNullOrEmpty(vm.TableName))
                filter = filter.And(i => i.TableName == vm.TableName);

            if (!string.IsNullOrEmpty(vm.UserId))
                filter = filter.And(i => i.UserId == vm.UserId);

            if (!string.IsNullOrEmpty(vm.Description))
                filter = filter.And(i => i.Description.Contains(vm.Description));

            if (vm.StartDate != null)
                filter = filter.And(i => i.Date.Date >= vm.StartDate);

            if (vm.EndDate != null)
                filter = filter.And(i => i.Date.Date <= vm.EndDate);

            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;

            vm.AuditTrails = await _context.AuditTrail
                                 .OrderByDescending(i => i.Date).Include(a => a.User)
                                 .Where(filter)
                                 .ToPagedListAsync(page, pageSize);

            ViewData["UserId"] = new SelectList(await _context.Users.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", vm.UserId);

            var changeTypes = await _context.AuditTrail.Select(i => i.ChangeType).Distinct()
                .Select(i => new ChangeTypeViewModel { ChangeType = i }).ToListAsync();

            ViewData["ChangeType"] = new SelectList(changeTypes, "ChangeType", "ChangeType", vm.ChangeType);

            var tables = await _context.AuditTrail.Select(i => i.TableName).Distinct()
                .Select(i => new TableViewModel { TableName = i }).ToListAsync();

            ViewData["TableName"] = new SelectList(tables, "TableName", "TableName", vm.TableName);

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        [Route("audit-trail/details/{id}", Name = "AuditTrailDetails")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var auditTrail = await _context.AuditTrail
                .Include(a => a.User)
                .SingleOrDefaultAsync(m => m.Id == id);
            if (auditTrail == null)
            {
                return NotFound();
            }

            return View(auditTrail);
        }
    }
}