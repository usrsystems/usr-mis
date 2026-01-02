
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.Services.Extensions;

namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    public class PartnerProgrammeController : Controller
        {
            private readonly ApplicationDbContext _context;

            public PartnerProgrammeController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: Admin/Programmes
            [Permission("PARTNER PROGRAMMES:VIEW")]
            public async Task<IActionResult> Index()
            {
                var programmes = _context.PartnerProgrammes
                  .Include(p => p.BeneficiaryType)
                  .Include(p => p.BenefitType)
                  .Include(p => p.CreatedBy)
                  .Include(p => p.ModifiedBy)
                  .AsQueryable();

                    //check if logged in user is a partner user
                    var loggedinUser = User.GetUserId();
                    var partneruser = await _context.PartnerUsers.Where(x => x.UserId == loggedinUser).FirstOrDefaultAsync();

                    if(partneruser != null)
                    {
                       programmes = programmes.Where(x => x.PartnerId == partneruser.PartnerId);
                    }

                      var allprogrammes = await programmes.OrderByDescending(x=>x.CreatedOn).ToListAsync();

                    return View(allprogrammes);
            }

            [Permission("PARTNER PROGRAMMES:VIEW")]
            public async Task<IActionResult> Details(int? id)
            {
                  var loggedinUser = User.GetUserId();

                    if (id == null)
                    {
                        return NotFound();
                    }

                    var programme = await _context.PartnerProgrammes
                        .Include(p => p.CreatedBy)
                        .Include(p => p.ModifiedBy)
                        .FirstOrDefaultAsync(m => m.Id == id);
                    if (programme == null)
                    {
                        return NotFound();
                    }

                  return View(programme);
            }

            // GET: Admin/Programmes/Create
            [Permission("PARTNER PROGRAMMES:ENTRY")]
         public async Task<IActionResult> Create()
        {

            //check if logged in user is a partner user
                    var loggedinUser = User.GetUserId();
                    var partneruser = await _context.PartnerUsers.Where(x => x.UserId == loggedinUser).FirstOrDefaultAsync();
                    if(partneruser != null)
                    {
                        ViewData["PartnerId"] = new SelectList(await _context.Partners
                            .Include(x=>x.PartnerType)
                            .Where(i => i.Id == partneruser.PartnerId && i.PartnerType.Code != "QUALITYASSURANCE")
                            .Select(i => new { i.Id, i.PartnerName })
                            .ToListAsync(), "Id", "PartnerName", partneruser.PartnerId);
                    }
                    else
                    {
                        ViewData["PartnerId"] = new SelectList(await _context.Partners
                            .Include(x => x.PartnerType)
                            .Where(x=>x.PartnerType.Code!= "QUALITYASSURANCE")
                            .Select(i => new { i.Id, i.PartnerName })
                            .ToListAsync(), "Id", "PartnerName");
                    }

                ViewData["PaymentFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PaymentFrequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                ViewData["PaymentFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PaymentFrequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                return View();
             }

            // POST: Admin/Programmes/Create
            // To protect from overposting attacks, enable the specific properties you want to bind to.
            // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Permission("PARTNER PROGRAMMES:ENTRY")]
            public async Task<IActionResult> Create(PartnerProgramme programme)
            {
                var loggedinUser = User.GetUserId();
                if (ModelState.IsValid)
                {
                    programme.PaymentFrequencyId = programme.PaymentFrequencyId;
                    programme.PartnerId = programme.PartnerId;
                    programme.CreatedById = loggedinUser;
                    programme.CreatedOn = DateTime.UtcNow; ;
                    _context.Add(programme);
                    await _context.SaveChangesAsync();

                TempData["Success"] = "Partner Programme has been created successfully";
                return RedirectToAction(nameof(Index));
                }

                //check if logged in user is a partner user
                var partneruser = await _context.PartnerUsers.Where(x => x.UserId == loggedinUser).FirstOrDefaultAsync();
                if (partneruser != null)
                {
                    ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(i => i.Id == partneruser.PartnerId && i.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", partneruser.PartnerId);
                }
                else
                {
                    ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x=>x.PartnerType).Where(x=>x.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", programme.PartnerId);
                }
                ViewData["PaymentFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PaymentFrequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.PaymentFrequencyId);
                ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BenefitTypeId);
                ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BeneficiaryTypeId);
                ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.ExitReasonId);


               return View(programme);
            }

            // GET: Admin/Programmes/Edit/5
            [Permission("PARTNER PROGRAMMES:MODIFIER")]
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var programme = await _context.PartnerProgrammes.FindAsync(id);
                if (programme == null)
                {
                    return NotFound();
                }

            var loggedinUser = User.GetUserId();
            //check if logged in user is a partner user
            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == loggedinUser).FirstOrDefaultAsync();
            if (partneruser != null)
            {
                ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(i => i.Id == partneruser.PartnerId && i.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", partneruser.PartnerId);
            }
            else
            {
                ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(x => x.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", programme.PartnerId);
            }
            ViewData["PaymentFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PaymentFrequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.PaymentFrequencyId);
            ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BenefitTypeId);
            ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BeneficiaryTypeId);
            ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.ExitReasonId);


            return View(programme);
            }


            // POST: Admin/Programmes/Edit/5
            // To protect from overposting attacks, enable the specific properties you want to bind to.
            // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Permission("PARTNER PROGRAMMES:MODIFIER")]
            public async Task<IActionResult> Edit(int id, PartnerProgramme programme)
            {
                if (id != programme.Id)
                {
                    return NotFound();
                }

             var loggedinUser = User.GetUserId();
            if (ModelState.IsValid)
                {
                    try
                    {

                        programme.ModifiedById = loggedinUser;
                        programme.ModifiedOn = DateTime.UtcNow; ;
                        _context.Update(programme);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!await ProgrammeExists(programme.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }

                //check if logged in user is a partner user
                var partneruser = await _context.PartnerUsers.Where(x => x.UserId == loggedinUser).FirstOrDefaultAsync();
                if (partneruser != null)
                {
                    ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(i => i.Id == partneruser.PartnerId && i.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", partneruser.PartnerId);
                }
                else
                {
                    ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(x => x.PartnerType.Code != "QUALITYASSURANCE").Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", programme.PartnerId);
                }
                ViewData["PaymentFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PaymentFrequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.PaymentFrequencyId);
                ViewData["BenefitTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BenefitTypeId);
                ViewData["BeneficiaryTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BeneficiaryType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.BeneficiaryTypeId);
                ViewData["ExitReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ExitReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", programme.ExitReasonId);

                return RedirectToAction(nameof(Index));
                }

                return View(programme);
            }

            // GET: Admin/Programmes/Delete/5
            [Permission("PARTNER PROGRAMMES:DELETE")]
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var programme = await _context.PartnerProgrammes
                    .Include(p => p.CreatedBy)
                    .Include(p => p.ModifiedBy)
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (programme == null)
                {
                    return NotFound();
                }

                return View(programme);
            }

            // POST: Admin/Programmes/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            [Permission("PARTNER PROGRAMMES:DELETE")]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var programme = await _context.PartnerProgrammes.FindAsync(id);
                _context.PartnerProgrammes.Remove(programme);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            private async Task<bool> ProgrammeExists(int id)
            {
                return await _context.PartnerProgrammes.AnyAsync(e => e.Id == id);
            }
        }
    }
