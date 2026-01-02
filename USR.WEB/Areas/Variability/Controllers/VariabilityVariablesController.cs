using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.ViewModels.VariabilityCheck;

namespace USR.WEB.Areas.Variability.Controllers
{
    [Area("Variability")]
    public class VariabilityVariablesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VariabilityVariablesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Permission("VARIABILITY VARIABLES:VIEW")]
        public async Task<IActionResult> Index(VariabilityCheckViewModel vm)
        {

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.VariabilityVariables = await _context.VariabilityVariables
                .Include(v => v.ComparisonType)
                .Include(v => v.CreatedBy)
                .Include(v => v.Status)
                .Include(v => v.TargetType)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        // GET: Variability/VariabilityVariables/Details/5
        [Permission("VARIABILITY VARIABLES:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variabilityVariable = await _context.VariabilityVariables
                .Include(v => v.ComparisonType)
                .Include(v => v.CreatedBy)
                .Include(v => v.Status)
                .Include(v => v.TargetType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (variabilityVariable == null)
            {
                return NotFound();
            }

            return View(variabilityVariable);
        }
        [Permission("VARIABILITY VARIABLES:CREATE")]
        // GET: Variability/VariabilityVariables/Create
        public async Task<IActionResult> Create()
        {
            ViewData["ComparisonTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityComparisonType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["TargetTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityTargetType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }

        // POST: Variability/VariabilityVariables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("VARIABILITY VARIABLES:CREATE")]
        public async Task<IActionResult> Create(VariabilityVariable variabilityVariable)
        {

            var status = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariablesVariabilityStatus" && x.Code == "Active").FirstOrDefaultAsync();
            variabilityVariable.CreatedById = User.GetUserId();
            variabilityVariable.CreatedOn = DateTime.Now;
            variabilityVariable.StatusId = status.Id;

            if (ModelState.IsValid)
            {
                _context.Add(variabilityVariable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ComparisonTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityComparisonType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.ComparisonTypeId);
            ViewData["TargetTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityTargetType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.TargetTypeId);
            return View(variabilityVariable);
        }

        // GET: Variability/VariabilityVariables/Edit/5
        [Permission("VARIABILITY VARIABLES:EDIT")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variabilityVariable = await _context.VariabilityVariables.FindAsync(id);
            if (variabilityVariable == null)
            {
                return NotFound();
            }
            ViewData["ComparisonTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityComparisonType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.ComparisonTypeId);
            ViewData["TargetTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityTargetType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.TargetTypeId);
            return View(variabilityVariable);
        }

        // POST: Variability/VariabilityVariables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("VARIABILITY VARIABLES:EDIT")]
        public async Task<IActionResult> Edit(int id, VariabilityVariable variabilityVariable)
        {
            if (id != variabilityVariable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(variabilityVariable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await VariabilityVariableExists(variabilityVariable.Id))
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
            ViewData["ComparisonTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x=>x.ParentCode== "VariabilityComparisonType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.ComparisonTypeId);
            ViewData["TargetTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x=>x.ParentCode== "VariabilityTargetType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", variabilityVariable.TargetTypeId);
            return View(variabilityVariable);
        }

        // GET: Variability/VariabilityVariables/Delete/5
        [Permission("VARIABILITY VARIABLES:DELETE")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variabilityVariable = await _context.VariabilityVariables
                .Include(v => v.ComparisonType)
                .Include(v => v.CreatedBy)
                .Include(v => v.Status)
                .Include(v => v.TargetType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (variabilityVariable == null)
            {
                return NotFound();
            }

            return View(variabilityVariable);
        }

        // POST: Variability/VariabilityVariables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("VARIABILITY VARIABLES:DELETE")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var variabilityVariable = await _context.VariabilityVariables.FindAsync(id);
            if (variabilityVariable != null)
            {
                _context.VariabilityVariables.Remove(variabilityVariable);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> VariabilityVariableExists(int id)
        {
            return await _context.VariabilityVariables.AnyAsync(e => e.Id == id);
        }
    }
}
