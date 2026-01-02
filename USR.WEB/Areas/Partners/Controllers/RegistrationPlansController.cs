using USR.Business.Models;

namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM REGISTRATION PLAN")]
    public class RegistrationPlansController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;
        public RegistrationPlansController(ApplicationDbContext context, GenericService genericService, ISelectHelperService selectHelperService)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
        }


        [Permission("FIRM REGISTRATION PLAN:VIEW")]
        public async Task<IActionResult> Index(RegistrationPlanListVm vm)
        {
            var partnerId = User.GetPartnerId();
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.RegistrationPlans = await _context.RegistrationPlans
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Where(plan => plan.RegistrationPlanStates.Any(
                    s => s.RegistrationPlanDistricts.Any(d => d.EnumerationAreas.Any(ea => ea.PartnerId == partnerId)
                ))).OrderByDescending(r => r.Id)
                .ToPagedListAsync(vm.Page ?? 1, vm.PageSize ?? 10);
            return View(vm);
        }


        [Permission("FIRM REGISTRATION PLAN:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var partnerId = User.GetPartnerId();
            var result = await _context.RegistrationPlans
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Where(m => m.Id == id)
                .Select(i => new
                {
                    Plan = i,
                    BelongsToPartner = i.RegistrationPlanStates.Any(s => s.RegistrationPlanDistricts.Any(
                        district => district.EnumerationAreas.Any(ea => ea.PartnerId == partnerId)))
                }).FirstOrDefaultAsync();
            if (result == null) return NotFound();
            if (!result.BelongsToPartner) return Forbid();
            return View(result.Plan);
        }

        //public async Task<IActionResult> EnumerationAreas (int id, EnumerationAreasListVm vm)
        //{
        //    var result = await _context.RegistrationPlans
        //        .Where(m => m.Id == id)
        //        .Select(i => new
        //        {
        //            Plan = i,
        //            BelongsToPartner = i.RegistrationPlanStates.Any(s => s.RegistrationPlanDistricts.Any(
        //                district => district.EnumerationAreas.Any(ea => ea.PartnerId == User.GetPartnerId())))
        //        }).FirstOrDefaultAsync();
        //    if (result == null) return NotFound();
        //    if (!result.BelongsToPartner) return Forbid();
        //    Expression<Func<EnumerationArea, bool>> filter = e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlanId == id && e.PartnerId == User.GetPartnerId();
        //    //if (!string.IsNullOrEmpty(vm.CommunityName))
        //    //    filter = filter.And(x => x.ClusterCommunity.Community.Name.ToLower().Contains(vm.CommunityName.ToLower()));
        //    ViewBag.PageSize = this.GetPager(vm.PageSize);
        //    vm.RegistrationPlan = result.Plan;
        //    vm.EnumerationAreas = await _context.EnumerationAreas
        //        .Include(e => e.RegistrationPlanDistrict.District.Region.State)
        //        .Include(e => e.EnumerationTeamAreas.Where(i => i.Status.Code == "Assigned"))
        //        .Include(e => e.Status)
        //        .Where(filter)
        //        .OrderByDescending(e => e.Id)
        //        .ToPagedListAsync(vm.Page ?? 1, vm.PageSize ?? 10);
        //    return View(vm);
        //}

        //public async Task<IActionResult> EnumerationArea(int id, EnumerationAreaTeamsVm vm)
        //{
        //    var enumerationArea = await _context.EnumerationAreas
        //        .Include(e => e.RegistrationPlanDistrict.District.Region.State)
        //        .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
        //        .Include(e => e.Status)
        //        .FirstOrDefaultAsync(e => e.Id == id);
        //    if (enumerationArea == null) return NotFound();
        //    else if (enumerationArea.PartnerId != User.GetPartnerId()) return Forbid();
        //    vm.EnumerationArea = enumerationArea;
        //    vm.AssignedEnumerationTeams = await _context.EnumerationTeams
        //        .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(e => e.Enumerator)
        //        .Include(e => e.CreatedBy)
        //        .Where(e => e.PartnerId == User.GetPartnerId() && e.EnumerationTeamAreas.Any(eta => eta.EnumerationAreaId == id && eta.Status.Code == "Assigned"))
        //        .ToListAsync();
        //    return View(vm);
        //}


        public int GetStateIdByDistrictId(int? districtId)
        {

            return (int)_context.Districts
                .Where(d => d.Id == districtId)
                .Select(d => d.Region.StateId)
                .FirstOrDefault();

        }

        public int GetStateIdByRegionId(int? regionId)
        {

            return (int)_context.Regions
                .Where(d => d.Id == regionId)
                .Select(d => d.StateId)
                .FirstOrDefault();

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnassignTeamsFromEnumerationArea(int id, EnumerationAreaTeamsVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas.FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            else if (enumerationArea.PartnerId != User.GetPartnerId()) return Forbid();
            if (ModelState.IsValid)
            {
                var unassignedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Unassigned")
                    .Select(i => i.Id).FirstOrDefaultAsync();
                var unassignedTeams = await _context.EnumerationTeamAreas
                    .Where(i => i.EnumerationAreaId == enumerationArea.Id && i.EnumerationTeam.PartnerId == User.GetPartnerId())
                    .Where(i => i.Status.Code == "Assigned" && vm.SelectedRecordIds.Contains(i.EnumerationTeamId))
                    .ExecuteUpdateAsync(e => e.SetProperty(p => p.StatusId, p => unassignedStatusId)
                        .SetProperty(p => p.ModifiedById, p => User.GetUserId())
                        .SetProperty(p => p.ModifiedOn, p => DateTime.Now));
                TempData["Success"] = $"{unassignedTeams} teams unassigned from enumeration area successfully";
            }
            return RedirectToAction(nameof(EnumerationArea), new { id });
        }

        public async Task<IActionResult> AssignTeamsToEnumerationArea(int id)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            if (enumerationArea.PartnerId != User.GetPartnerId()) return Forbid();
            var assignedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Assigned")
                    .Select(i => i.Id).FirstAsync();
            
            return View(new AssignTeamsToEnumerationAreaVm
            {
                AvailableEnumerationTeams = await _context.EnumerationTeams
                    .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator)
                    .Include(e => e.CreatedBy)
                    .Where(e => e.PartnerId == User.GetPartnerId() && !e.EnumerationTeamAreas.Any(eta => eta.StatusId == assignedStatusId))
                    .ToListAsync(),
                EnumerationArea = await _context.EnumerationAreas
                    .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                    .Include(e => e.EnumerationTeamAreas.Where(i => i.Status.Code == "Assigned"))
                    .FirstOrDefaultAsync(e => e.Id == id)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTeamsToEnumerationArea(int id, AssignTeamsToEnumerationAreaVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas.FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            if (enumerationArea.PartnerId != User.GetPartnerId()) return Forbid();
            var assignedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Assigned")
                    .Select(i => i.Id).FirstAsync();
            var availableEnumerationTeams = await _context.EnumerationTeams
                .Where(e => e.PartnerId == User.GetPartnerId() && !e.EnumerationTeamAreas.Any(eta => eta.StatusId == assignedStatusId))
                .ToListAsync();
            if (!vm.SelectedRecordIds.Any())
                ModelState.AddModelError("", "Please select at least one team to assign.");
            if (!ModelState.IsValid)
                return View(vm);
            var teamsToAdd = availableEnumerationTeams.Where(e => vm.SelectedRecordIds.Contains(e.Id)).ToList();
            var teamAssignments = new List<EnumerationTeamArea>();
            foreach (var team in teamsToAdd)
            {
                teamAssignments.Add(new EnumerationTeamArea
                {
                    EnumerationAreaId = id,
                    EnumerationTeamId = team.Id,
                    StatusId = assignedStatusId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow
                });
            }
            await _genericService.AddRangeAsync(teamAssignments);
            TempData["Success"] = $"{teamAssignments.Count()} Teams successfully assigned to Enumeration Area.";
            // Refresh available teams after assigning teams
            vm.AvailableEnumerationTeams = await _context.EnumerationTeams
                .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator)
                .Include(e => e.CreatedBy)
                .Where(e => e.PartnerId == User.GetPartnerId() && !e.EnumerationTeamAreas.Any(eta => eta.StatusId == assignedStatusId))
                .ToListAsync();
            vm.EnumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .Include(e => e.EnumerationTeamAreas.Where(i => i.Status.Code == "Assigned"))
                .FirstOrDefaultAsync(e => e.Id == id);
            return View(vm);
        }

        public async Task<IActionResult> PastEnumerationTeamAssignments(int id, PastEnumerationTeamsVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.Status)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            else if (enumerationArea.PartnerId != User.GetPartnerId()) return Forbid();
            Expression<Func<EnumerationTeam, bool>> filter = x => true;
            if (!String.IsNullOrEmpty(vm.TeamName))
                filter = filter.And(x => x.TeamName.ToLower().Contains(vm.TeamName.ToLower()));
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.EnumerationArea = enumerationArea;
            vm.PastAssignments = await _context.EnumerationTeamAreas
                .Include(e => e.EnumerationTeam).ThenInclude(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(e => e.Enumerator)
                .Include(e => e.CreatedBy)
                .Where(e => e.EnumerationAreaId == id && e.Status.Code == "Unassigned")
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [Permission("FIRM REGISTRATION PLAN:MODIFIER")]
        public async Task<ActionResult> RegistrationPlansPerformance(int id, RegistrationPlansPerformanceViewModel vm)
        {

            var partnerId = User.GetPartnerId();

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.PlanPerformances = await _context.RegistrationPlanPerformances
                 .Include(r => r.CreatedBy)
                 .Include(r => r.ModifiedBy)
                 .Include(r => r.RegistrationPeriod)
                 .Where(r => r.RegistrationPeriodId == id && r.RegistrationPeriod.PartnerId== partnerId)
                 .OrderByDescending(r => r.Id)
                 .ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        [Permission("FIRM REGISTRATION PLAN:MODIFIER")]
        public async Task<IActionResult> RegistrationPoints(RegistrationCentreAddViewModel vm)
        {
            Expression<Func<RegistrationPeriodCentre, bool>> filter = x => true;

            ViewData["Title"] = await _context.RegistrationPlans.Where(i => i.Id == vm.Id).Select(i => i.Name).FirstOrDefaultAsync() + " Registration Points";

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Centre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Centre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }

            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Centre.Name.ToLower().Contains(vm.Name.ToLower()));
            if (!string.IsNullOrEmpty(vm.Code))
                filter = filter.And(i => i.Centre.Code.Contains(vm.Code));
            vm.PeriodCentres = await _context.RegistrationPeriodCentres
                .Include(i => i.Centre.Supervisor)
                .Include(r => r.Centre.Community.District.Region.State)
                .Include(i => i.Status)
                .Where(i => i.PeriodId == vm.Id)
                .Where(filter)
                .ToListAsync();
            return View(vm);

        }
    }
}
