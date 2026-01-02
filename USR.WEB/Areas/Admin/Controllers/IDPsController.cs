

using System.Linq.Expressions;
using USR.Business.Models;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("GEO LOCATIONS:VIEW")]
    public class IDPsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public IDPsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }


        // GET: Admin/Regions
        public async Task<IActionResult> Index(int? id, SystemTasksListViewModel model)
        {

            Expression<Func<IDPCamp, bool>> filter = x => true;
            if (id != null)
            {
                filter = filter.And(i => i.DistrictId == id);
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                filter = filter.And(i => i.Name.Contains(model.Name));
            }

            ViewBag.PageSize = this.GetPager(model.PageSize);

            model.IDPCamps = await _context.IDPCamps
                .Where(filter)
                .Include(x => x.District)
                .OrderBy(i => i.District)
                .OrderBy(i => i.Name)
                .ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);


            return View(model);
        }

        // GET: Admin/IDPs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var idp = await _context.IDPCamps
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (idp == null)
            {
                return NotFound();
            }

            return View(idp);
        }

        // GET: Admin/IDPs/Create
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:ENTRY")]
        public async Task<IActionResult> CreateAsync(IDPCamp idp)
        {
            if (ModelState.IsValid)
            {

                idp.CreatedById = User.GetUserId();
                idp.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(idp);
                TempData["Message"] = "IDP created successfully";
                return RedirectToAction(nameof(Index), new { id = idp.DistrictId });
            }

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", idp.DistrictId);

            return View(idp);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var idp = await _context.IDPCamps.Include(i => i.District).Where(i => i.Id == id).FirstAsync();
            if (idp == null)
            {
                return NotFound();
            }
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", idp.DistrictId);

            return View(idp);
        }

        [Permission("GEO LOCATIONS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAsync(int id, IDPCamp idp)
        {
            if (id != idp.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    idp.CreatedById = User.GetUserId();
                    idp.CreatedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(idp);

                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!await IDPExists(idp.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        ElmahExtensions.RaiseError(ex);
                        throw;
                    }
                }

                TempData["Message"] = "IDP updated successfully";
                return RedirectToAction(nameof(Index), new { id = idp.DistrictId });
            }

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", idp.DistrictId);

            return View(idp);
        }

        // GET: Admin/IDPs/Delete/5
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var community = await _context.IDPCamps
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (community == null)
            {
                return NotFound();
            }

            return View(community);
        }

        // POST: Admin/IDPs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("GEO LOCATIONS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var idp = await _context.IDPCamps.FindAsync(id);
            _context.IDPCamps.Remove(idp);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> IDPExists(int id)
        {
            return await _context.IDPCamps.AnyAsync(e => e.Id == id);
        }
    }
}

