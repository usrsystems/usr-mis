using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.ViewModels;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("SETUP PARAMETERS:VIEW")]
    public class HWSConstantsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HWSConstantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/HWSConstants
        public async Task<IActionResult> Index(HWConstantsViewModel vm)
        {
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;

            Expression<Func<HWSConstant, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(x => x.Name.Contains(vm.Name));
            }
            if (!string.IsNullOrEmpty(vm.Description))
            {
                filter = filter.And(x => x.PMTParameter.Description.Contains(vm.Description));
            }

            vm.HWSConstants = await _context.HWSConstants
                .Include(h => h.CreatedBy)
                .Include(h => h.ModifiedBy)
                .Include(h => h.PMTParameter)
                .Include(h => h.PMTParameter)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        // GET: Admin/HWSConstants/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hWSConstant = await _context.HWSConstants
                .Include(h => h.CreatedBy)
                .Include(h => h.ModifiedBy)
                .Include(h => h.PMTParameter)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hWSConstant == null)
            {
                return NotFound();
            }


            return View(hWSConstant);
        }

        // GET: Admin/HWSConstants/Create
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["PMTParameterId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(x => x.ParentCode == "PMT")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            return View();
        }

        // POST: Admin/HWSConstants/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:ENTRY")]
        public async Task<IActionResult> Create(HWSConstant hWSConstant)
        {
            hWSConstant.CreatedById = User.GetUserId();
            hWSConstant.CreatedOn = DateTime.Now;
            if (ModelState.IsValid)
            {
                _context.Add(hWSConstant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PMTParameterId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(x => x.ParentCode == "PMT")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", hWSConstant.PMTParameterId);
            return View(hWSConstant);
        }

        // GET: Admin/HWSConstants/Edit/5
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hWSConstant = await _context.HWSConstants.FindAsync(id);
            if (hWSConstant == null)
            {
                return NotFound();
            }
            ViewData["PMTParameterId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PMT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", hWSConstant.PMTParameterId);
            return View(hWSConstant);
        }

        // POST: Admin/HWSConstants/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, HWSConstant hWSConstant)
        {
            if (id != hWSConstant.Id)
            {
                return NotFound();
            }


            hWSConstant.ModifiedById = User.GetUserId();
            hWSConstant.ModifiedOn = DateTime.Now;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hWSConstant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await HWSConstantExists(hWSConstant.Id))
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
           
            ViewData["PMTParameterId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(x => x.ParentCode == "PMT")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", hWSConstant.PMTParameterId);
            return View(hWSConstant);
        }

        // GET: Admin/HWSConstants/Delete/5
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hWSConstant = await _context.HWSConstants
                .Include(h => h.CreatedBy)
                .Include(h => h.ModifiedBy)
                .Include(h => h.PMTParameter)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hWSConstant == null)
            {
                return NotFound();
            }

            return View(hWSConstant);
        }

        // POST: Admin/HWSConstants/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("SETUP PARAMETERS:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hWSConstant = await _context.HWSConstants.FindAsync(id);
            if (hWSConstant != null)
            {
                _context.HWSConstants.Remove(hWSConstant);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> HWSConstantExists(int id)
        {
            return await _context.HWSConstants.AnyAsync(e => e.Id == id);
        }
    }
}
