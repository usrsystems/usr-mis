using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using USR.Business;
using USR.Business.Migrations;
using USR.Business.Models;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CRFQuestionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CRFQuestionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(RandomCRFQuestionViewModel vm)
        {
            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.CRFQuestions = await _context.CRFQuestions
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.QuestionType)
                .Include(c => c.ResponseOption)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cRFQuestion = await _context.CRFQuestions
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.QuestionType)
                .Include(c => c.ResponseOption)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cRFQuestion == null)
            {
                return NotFound();
            }

            return View(cRFQuestion);
        }

        public IActionResult Create()
        {

            ViewData["QuestionTargetId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "RandomQuestionsTarget"), "Id", "Description");
            ViewData["SkipQuestionId"] = new SelectList(_context.CRFQuestions, "Id", "QuestionName");
            ViewData["QuestionTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(x=>x.ParentCode== "CRFQuestionTypes"), "Id", "Description");
            ViewData["ResponseOptionId"] = new SelectList(_context.SystemCodes, "Id", "Description");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CRFQuestion cRFQuestion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cRFQuestion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["QuestionTargetId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "RandomQuestionsTarget"), "Id", "Description", cRFQuestion.QuestionTargetId);
            ViewData["SkipQuestionId"] = new SelectList(_context.CRFQuestions, "Id", "QuestionName", cRFQuestion.ParentQuestionId);
            ViewData["QuestionTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFQuestionTypes"), cRFQuestion.QuestionTypeId);
            ViewData["ResponseOptionId"] = new SelectList(_context.SystemCodes, "Id", "Description", cRFQuestion.ResponseOptionId);
            return View(cRFQuestion);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cRFQuestion = await _context.CRFQuestions.FindAsync(id);
            if (cRFQuestion == null)
            {
                return NotFound();
            }

            ViewData["QuestionTargetId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "RandomQuestionsTarget"), "Id", "Description", cRFQuestion.QuestionTargetId);
            ViewData["SkipQuestionId"] = new SelectList(_context.CRFQuestions, "Id", "QuestionName", cRFQuestion.ParentQuestionId);
            ViewData["QuestionTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFQuestionTypes"), cRFQuestion.QuestionTypeId);
            ViewData["ResponseOptionId"] = new SelectList(_context.SystemCodes, "Id", "Description", cRFQuestion.ResponseOptionId);
            return View(cRFQuestion);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CRFQuestion cRFQuestion)
        {
            if (id != cRFQuestion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cRFQuestion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CRFQuestionExists(cRFQuestion.Id))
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

            ViewData["QuestionTargetId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "RandomQuestionsTarget"), "Id", "Description", cRFQuestion.QuestionTargetId);
            ViewData["SkipQuestionId"] = new SelectList(_context.CRFQuestions, "Id", "QuestionName", cRFQuestion.ParentQuestionId);
            ViewData["QuestionTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFQuestionTypes"), cRFQuestion.QuestionTypeId);
            ViewData["ResponseOptionId"] = new SelectList(_context.SystemCodes, "Id", "Description", cRFQuestion.ResponseOptionId);

            return View(cRFQuestion);
        }

        // GET: Admin/CRFQuestions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cRFQuestion = await _context.CRFQuestions
                .Include(c => c.CreatedBy)
                .Include(c => c.ModifiedBy)
                .Include(c => c.QuestionType)
                .Include(c => c.ResponseOption)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cRFQuestion == null)
            {
                return NotFound();
            }

            return View(cRFQuestion);
        }

        // POST: Admin/CRFQuestions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cRFQuestion = await _context.CRFQuestions.FindAsync(id);
            if (cRFQuestion != null)
            {
                _context.CRFQuestions.Remove(cRFQuestion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CRFQuestionExists(int id)
        {
            return _context.CRFQuestions.Any(e => e.Id == id);
        }
    }
}
