//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using USR.Business;
//using USR.Business.Models;

namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    public class EnumerationAreasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnumerationAreasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Partners/EnumerationAreas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.CreatedBy)
                .Include(e => e.RegistrationPlanDistrict.District.Region.State)
                .Include(e => e.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumerationArea == null)
            {
                return NotFound();
            }

            return View(enumerationArea);
        }

        // GET: Partners/EnumerationAreas/Create
        public IActionResult Create()
        {
            ViewData["ClusterCommunityId"] = new SelectList(_context.ClusterCommunities, "Id", "Id");
            ViewData["CreatedById"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["ModifiedById"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["PartnerId"] = new SelectList(_context.Partners, "Id", "Address");
            ViewData["QAClosedById"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["QAPartnerId"] = new SelectList(_context.Partners, "Id", "Address");
            ViewData["RegistrationClosedById"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["RegistrationPlanDistrictId"] = new SelectList(_context.RegistrationPlanDistricts, "Id", "Id");
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetails, "Id", "Id");
            return View();
        }

        // POST: Partners/EnumerationAreas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ClusterCommunityId,RegistrationPlanDistrictId,PartnerId,QAPartnerId,EstimatedPopulation,ProposedNoOfTeams,StatusId,RegistrationClosedOn,RegistrationClosedById,QAClosedOn,QAClosedById,ModifiedOn,ModifiedById,CreatedOn,CreatedById")] EnumerationArea enumerationArea)
        {
            if (ModelState.IsValid)
            {
                _context.Add(enumerationArea);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClusterCommunityId"] = new SelectList(_context.ClusterCommunities, "Id", "Id");
            ViewData["CreatedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.CreatedById);
            ViewData["ModifiedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.ModifiedById);
            ViewData["PartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.PartnerId);
            ViewData["QAClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.QAClosedById);
            ViewData["QAPartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.QAPartnerId);
            ViewData["RegistrationClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.RegistrationClosedById);
            ViewData["RegistrationPlanDistrictId"] = new SelectList(_context.RegistrationPlanDistricts, "Id", "Id", enumerationArea.RegistrationPlanDistrictId);
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetails, "Id", "Id", enumerationArea.StatusId);
            return View(enumerationArea);
        }

        // GET: Partners/EnumerationAreas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumerationArea = await _context.EnumerationAreas.FindAsync(id);
            if (enumerationArea == null)
            {
                return NotFound();
            }
            ViewData["ClusterCommunityId"] = new SelectList(_context.ClusterCommunities, "Id", "Id");
            ViewData["CreatedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.CreatedById);
            ViewData["ModifiedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.ModifiedById);
            ViewData["PartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.PartnerId);
            ViewData["QAClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.QAClosedById);
            ViewData["QAPartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.QAPartnerId);
            ViewData["RegistrationClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.RegistrationClosedById);
            ViewData["RegistrationPlanDistrictId"] = new SelectList(_context.RegistrationPlanDistricts, "Id", "Id", enumerationArea.RegistrationPlanDistrictId);
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetails, "Id", "Id", enumerationArea.StatusId);
            return View(enumerationArea);
        }

        // POST: Partners/EnumerationAreas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClusterCommunityId,RegistrationPlanDistrictId,PartnerId,QAPartnerId,EstimatedPopulation,ProposedNoOfTeams,StatusId,RegistrationClosedOn,RegistrationClosedById,QAClosedOn,QAClosedById,ModifiedOn,ModifiedById,CreatedOn,CreatedById")] EnumerationArea enumerationArea)
        {
            if (id != enumerationArea.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(enumerationArea);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnumerationAreaExists(enumerationArea.Id))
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
            ViewData["ClusterCommunityId"] = new SelectList(_context.ClusterCommunities, "Id", "Id");
            ViewData["CreatedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.CreatedById);
            ViewData["ModifiedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.ModifiedById);
            ViewData["PartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.PartnerId);
            ViewData["QAClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.QAClosedById);
            ViewData["QAPartnerId"] = new SelectList(_context.Partners, "Id", "Address", enumerationArea.QAPartnerId);
            ViewData["RegistrationClosedById"] = new SelectList(_context.Users, "Id", "Id", enumerationArea.RegistrationClosedById);
            ViewData["RegistrationPlanDistrictId"] = new SelectList(_context.RegistrationPlanDistricts, "Id", "Id", enumerationArea.RegistrationPlanDistrictId);
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetails, "Id", "Id", enumerationArea.StatusId);
            return View(enumerationArea);
        }

        private bool EnumerationAreaExists(int id)
        {
            return _context.EnumerationAreas.Any(e => e.Id == id);
        }
    }
}
