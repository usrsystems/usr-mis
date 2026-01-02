using DocumentFormat.OpenXml.Wordprocessing;
using System.Text.RegularExpressions;
using USR.Web.Areas.Registration.Controllers;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    public class EnumerationAreasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;

        public EnumerationAreasController(ApplicationDbContext context, GenericService genericService, ISelectHelperService selectHelperService)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
        }

        [Permission("REGISTRATION PLANS:VIEW")]
        public async Task<IActionResult> Index(int id, EnumerationAreasListVm vm)
        {

            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(x => x.RegistrationPlanState.RegistrationPlan)
                .Where(area => area.Id == id)
                .FirstOrDefaultAsync();

            if (planDistrict == null) return NotFound();
            vm.RegistrationPlanDistrict = planDistrict;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
                vm.StateId = User.GetStateId();

            if (accessLevel.Equals("R"))
            {
                vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
                vm.RegionId = User.GetUserRegionId();
            }
            if (accessLevel.Equals("D"))
            {
                vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
                vm.DistrictId = User.GetDistrictId();
            }
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.TotalCommunitiesInDistrict = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .CountAsync();

            vm.TotalCommunitiesCovered = await _context.EnumerationAreaCommunities
                .Where(i => i.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                .CountAsync();

            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);

            Expression<Func<EnumerationAreasView, bool>> filter = i => i.RegistrationPlanDistrictId == id;
            if (vm.StateId != null)
                filter = filter.And(i => i.StateId == vm.StateId);
          
            if (vm.RegionId != null)
                filter = filter.And(i => i.RegionId == vm.RegionId);
          
            if (vm.DistrictId != null)
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
           
            var userPartnerType = User.GetPartnerType();
           
            if (userPartnerType == "QUALITYASSURANCE")
                filter = filter.And(i => i.Status == "Closed" && i.QAPartnerId == User.GetPartnerId());

            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
               .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
               .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            vm.EnumerationAreas = await _context.EnumerationAreasView
                .Where(filter).ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeSecurityStatus(int id, int SecurityStatus)
        {
            var ea = await _context.EnumerationAreas.FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();

            var securityStatuses = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "EnumerationAreaSecurityStatus")
                .Select(i => i.Id).ToListAsync();

            if (!securityStatuses.Contains(SecurityStatus))
            {
                TempData["Error"] = "Invalid security status selected";
            } else
            {
                ea.SecurityStatusId = SecurityStatus;
                await _genericService.UpdateAsync(ea);
                TempData["Success"] = "Security Status updated successfully";
            }
            return RedirectToAction("Index", new { id });
        }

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

        [Permission("REGISTRATION PLANS:VIEW")]
        public async Task<IActionResult> Security(int? id)
        {
            EnumerationAreasSecurityListVm vm = new EnumerationAreasSecurityListVm();

            if (id == null) return NotFound();
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
                vm.StateId = User.GetStateId();
            if (accessLevel.Equals("R"))
            {
                vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
                vm.RegionId = User.GetUserRegionId();
            }
            if (accessLevel.Equals("D"))
            {
                vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
                vm.DistrictId = User.GetDistrictId();
            }
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;


            vm.RegistrationPlan = planDistrict.RegistrationPlanState.RegistrationPlan;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.TotalCommunitiesInDistrict = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .CountAsync();
            vm.TotalCommunitiesCovered = await _context.EnumerationAreaCommunities
                .Where(i => i.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                .CountAsync();

            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);

            Expression<Func<EnumerationAreasView, bool>> filter = i => i.RegistrationPlanDistrictId == id;
            if (vm.StateId != null)
                filter = filter.And(i => i.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(i => i.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(i => i.DistrictId == vm.DistrictId);

            vm.EnumerationAreas = await _context.EnumerationAreasView
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:VISITSTATUS")]
        public async Task<IActionResult> Security(int? id, EnumerationAreasSecurityListVm vm)
        {
            if (id == null) return NotFound();

            if (ModelState.IsValid)
            {
                var SelectedRecordIds = vm.SelectedRecordIds;
                var securityStatuses = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "EnumerationAreaSecurityStatus").ToListAsync();

                switch (vm.actionid)
                {
                    case "SubmitSelectedCleared":

                        await _context.EnumerationAreas
                            .Where(ea => SelectedRecordIds.Contains(ea.Id))
                            .ExecuteUpdateAsync(e => e.SetProperty(p => p.SecurityStatusId, p => securityStatuses.Where(i => i.Code == "Cleared").Select(i => i.Id).FirstOrDefault()));
                        break;
                    case "SubmitSelectedChecks":

                        await _context.EnumerationAreas
                            .Where(ea => SelectedRecordIds.Contains(ea.Id))
                            .ExecuteUpdateAsync(e => e.SetProperty(p => p.SecurityStatusId, p => securityStatuses.Where(i => i.Code == "CheckBeforeVisiting").Select(i => i.Id).FirstOrDefault()));
                        break;
                    case "SubmitSelectedDoNotVisit":
                        await _context.EnumerationAreas
                            .Where(ea => SelectedRecordIds.Contains(ea.Id))
                            .ExecuteUpdateAsync(e => e.SetProperty(p => p.SecurityStatusId, p => securityStatuses.Where(i => i.Code == "DoNotVisit").Select(i => i.Id).FirstOrDefault()));
                        break;
                }
            }
                var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
                vm.StateId = User.GetStateId();
            if (accessLevel.Equals("R"))
            {
                vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
                vm.RegionId = User.GetUserRegionId();
            }
            if (accessLevel.Equals("D"))
            {
                vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
                vm.DistrictId = User.GetDistrictId();
            }
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 10;
            vm.RegistrationPlan = planDistrict.RegistrationPlanState.RegistrationPlan;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.TotalCommunitiesInDistrict = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .CountAsync();
            vm.TotalCommunitiesCovered = await _context.EnumerationAreaCommunities
                .Where(i => i.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                .CountAsync();

            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);

            Expression<Func<EnumerationAreasView, bool>> filter = i => i.RegistrationPlanDistrictId == id;
            if (vm.StateId != null)
                filter = filter.And(i => i.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(i => i.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(i => i.DistrictId == vm.DistrictId);

            vm.EnumerationAreas = await _context.EnumerationAreasView
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);


        }

        //[Permission("REGISTRATION PLANS:VIEW")]
        //public async Task<IActionResult> MergeenumerationAreas(int? id)
        //{
        //    EnumerationAreasSecurityListVm vm = new EnumerationAreasSecurityListVm();

        //    if (id == null) return NotFound();
        //    var planDistrict = await _context.RegistrationPlanDistricts
        //        .Include(i => i.RegistrationPlanState.RegistrationPlan)
        //        .FirstOrDefaultAsync(i => i.Id == id);
        //    if (planDistrict == null) return NotFound();
        //    var accessLevel = User.GetAccessLevelId();
        //    if (accessLevel.Equals("S"))
        //        vm.StateId = User.GetStateId();
        //    if (accessLevel.Equals("R"))
        //    {
        //        vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
        //        vm.RegionId = User.GetUserRegionId();
        //    }
        //    if (accessLevel.Equals("D"))
        //    {
        //        vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
        //        vm.DistrictId = User.GetDistrictId();
        //    }
        //    var page = vm.Page ?? 1;
        //    var pageSize = vm.PageSize ?? 10;
        //    vm.RegistrationPlan = planDistrict.RegistrationPlanState.RegistrationPlan;
        //    ViewBag.PageSize = this.GetPager(vm.PageSize);
        //    vm.TotalCommunitiesInDistrict = await _context.ClusterCommunities
        //        .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
        //        .Where(i => _context.RegistrationPlanClusters
        //            .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
        //            .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
        //        .CountAsync();
        //    vm.TotalCommunitiesCovered = await _context.EnumerationAreaCommunities
        //        .Where(i => i.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
        //        .CountAsync();

        //    ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);
        //    ViewBag.EnumerationArea = id;
        //    Expression<Func<EnumerationArea, bool>> filter = i => i.RegistrationPlanDistrictId == id;
        //    if (vm.StateId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.District.Region.StateId == vm.StateId);
        //    if (vm.RegionId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.District.RegionId == vm.RegionId);
        //    if (vm.DistrictId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.DistrictId == vm.DistrictId);

        //    vm.EnumerationAreas = await _context.EnumerationAreas
        //        .Include(e => e.RegistrationPlanDistrict.District.Region.State)
        //        .Include(e => e.Status)
        //        .Include(e => e.SecurityStatus)
        //        .Include(e => e.Partner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.QAPartner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.CreatedBy)
        //        .Include(e => e.ModifiedBy)
        //        .Include(e => e.EnumerationTeamAreas).ThenInclude(eta => eta.Status)
        //        .Include(e => e.EnumerationTeamAreas).ThenInclude(eta => eta.EnumerationArea.Partner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.EnumerationAreaCommunities)
        //        .OrderByDescending(e => e.Id)
        //        .Where(filter)
        //        .Select(e => new EnumerationAreaDisplayVm
        //        {
        //            Id = e.Id,
        //            RegistrationPlanDistrict = e.RegistrationPlanDistrict,
        //            State = e.RegistrationPlanDistrict.District.Region.State.Name,
        //            Region = e.RegistrationPlanDistrict.District.Region.Name,
        //            District = e.RegistrationPlanDistrict.District.Name,
        //            Name = e.Name,
        //            Status = e.Status.Description,
        //            SecurityStatus = e.SecurityStatus.Description,
        //            StartDate = e.StartDate,
        //            EndDate = e.EndDate,
        //            Partner = e.Partner != null ? e.Partner.PartnerName : "",
        //            QAPartner = e.QAPartner != null ? e.QAPartner.PartnerName : "",
        //            EstimatedPopulation = e.EstimatedPopulation,
        //            ProposedNoOfDataCollectionTeams = e.ProposedNoOfDataCollectionTeams,
        //            NoOfDataCollectionTeams = e.EnumerationTeamAreas.Count(i => i.Status.Code == "Assigned" && i.EnumerationArea.Partner.PartnerType.Code == "DATACOLLECTION"),
        //            ProposedNoOfQATeams = e.ProposedNoOfQATeams,
        //            NoOfQualityAssuranceTeams = e.EnumerationTeamAreas.Count(i => i.Status.Code == "Assigned" && i.EnumerationArea.QAPartner.PartnerType.Code == "QUALITYASSURANCE"),
        //            NoOfCommunities = e.EnumerationAreaCommunities.Count(),
        //            CreatedBy = e.CreatedBy.DisplayName,
        //            CreatedOn = e.CreatedOn,
        //            ModifiedBy = e.ModifiedBy.DisplayName,
        //            ModifiedOn = e.ModifiedOn
        //        })
        //        .ToPagedListAsync(page, pageSize);
        //    return View(vm);
        //}


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Permission("REGISTRATION PLANS:VIEW")]
        //public async Task<IActionResult> MergeEnumerationAreas(int? id, EnumerationAreasSecurityListVm vm)
        //{
        //    if (id == null) return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        var SelectedRecordIds = vm.SelectedRecordIds;

        //        var selectedAreas = await _context.EnumerationAreas
        //            .Where(ea => SelectedRecordIds.Contains(ea.Id))
        //            .ToListAsync();

        //        if (selectedAreas.Count == 0)
        //        {
        //            return NotFound("No areas were selected/found to Merge.");
        //        }

        //        // Find the area with the lowest ID
        //        var lowestIdArea = selectedAreas.OrderBy(ea => ea.Id).First();

        //        var combinedNames = string.Join(", ", selectedAreas.Select(ea => ea.Name.Replace(" Enumeration Area", "").Trim()));

        //        // Merge logic
        //        lowestIdArea.Name = combinedNames + " Enumeration Area";
        //        lowestIdArea.EstimatedPopulation = selectedAreas.Sum(ea => ea.EstimatedPopulation);
        //        lowestIdArea.ProposedNoOfDataCollectionTeams = selectedAreas.Sum(ea => ea.ProposedNoOfDataCollectionTeams);
        //        lowestIdArea.ProposedNoOfQATeams = selectedAreas.Sum(ea => ea.ProposedNoOfQATeams);

        //        // Update EnumerationAreaCommunities to point to the lowest ID
        //        var communitiesToUpdate = await _context.EnumerationAreaCommunities
        //            .Where(eac => selectedAreas.Select(ea => ea.Id).Contains(eac.EnumerationAreaId))
        //            .ToListAsync();

        //        foreach (var community in communitiesToUpdate)
        //        {
        //            community.EnumerationAreaId = lowestIdArea.Id;
        //        }

        //        // Get the IDs of the areas to keep
        //        var areaIdsToKeep = selectedAreas
        //            .Where(ea => ea.Id != lowestIdArea.Id)
        //            .Select(ea => ea.Id)
        //            .ToList();

        //        // Fetch communities to remove based on the filtered area IDs
        //        var communitiesToRemove = await _context.EnumerationAreaCommunities
        //            .Where(eac => !areaIdsToKeep.Contains(eac.EnumerationAreaId))
        //            .ToListAsync();

        //        if (communitiesToRemove.Any())
        //        {
        //            _context.EnumerationAreaCommunities.RemoveRange(communitiesToRemove);
        //        }

        //        _context.EnumerationAreas.RemoveRange(selectedAreas.Where(ea => ea.Id != lowestIdArea.Id));

        //        await _context.SaveChangesAsync();
        //        // Optionally, delete the original areas


        //        //await _context.SaveChangesAsync();

        //        var NumCount = 0;
        //    }
        //    var planDistrict = await _context.RegistrationPlanDistricts
        //    .Include(i => i.RegistrationPlanState.RegistrationPlan)
        //    .FirstOrDefaultAsync(i => i.Id == id);
        //    if (planDistrict == null) return NotFound();
        //    var accessLevel = User.GetAccessLevelId();
        //    if (accessLevel.Equals("S"))
        //        vm.StateId = User.GetStateId();
        //    if (accessLevel.Equals("R"))
        //    {
        //        vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
        //        vm.RegionId = User.GetUserRegionId();
        //    }
        //    if (accessLevel.Equals("D"))
        //    {
        //        vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
        //        vm.DistrictId = User.GetDistrictId();
        //    }
        //    var page = vm.Page ?? 1;
        //    var pageSize = vm.PageSize ?? 10;
        //    vm.RegistrationPlan = planDistrict.RegistrationPlanState.RegistrationPlan;
        //    ViewBag.PageSize = this.GetPager(vm.PageSize);
        //    ViewBag.EnumerationArea = id;
        //    vm.TotalCommunitiesInDistrict = await _context.ClusterCommunities
        //        .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
        //        .Where(i => _context.RegistrationPlanClusters
        //            .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
        //            .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
        //        .CountAsync();
        //    vm.TotalCommunitiesCovered = await _context.EnumerationAreaCommunities
        //        .Where(i => i.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
        //        .CountAsync();

        //    ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);

        //    Expression<Func<EnumerationArea, bool>> filter = i => i.RegistrationPlanDistrictId == id;
        //    if (vm.StateId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.District.Region.StateId == vm.StateId);
        //    if (vm.RegionId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.District.RegionId == vm.RegionId);
        //    if (vm.DistrictId != null)
        //        filter = filter.And(i => i.RegistrationPlanDistrict.DistrictId == vm.DistrictId);

        //    vm.EnumerationAreas = await _context.EnumerationAreas
        //        .Include(e => e.RegistrationPlanDistrict.District.Region.State)
        //        .Include(e => e.Status)
        //        .Include(e => e.SecurityStatus)
        //        .Include(e => e.Partner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.QAPartner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.CreatedBy)
        //        .Include(e => e.ModifiedBy)
        //        .Include(e => e.EnumerationTeamAreas).ThenInclude(eta => eta.Status)
        //        .Include(e => e.EnumerationTeamAreas).ThenInclude(eta => eta.EnumerationArea.Partner).ThenInclude(p => p.PartnerType)
        //        .Include(e => e.EnumerationAreaCommunities)
        //        .OrderByDescending(e => e.Id)
        //        .Where(filter)
        //        .Select(e => new EnumerationAreaDisplayVm
        //        {
        //            Id = e.Id,
        //            RegistrationPlanDistrict = e.RegistrationPlanDistrict,
        //            State = e.RegistrationPlanDistrict.District.Region.State.Name,
        //            Region = e.RegistrationPlanDistrict.District.Region.Name,
        //            District = e.RegistrationPlanDistrict.District.Name,
        //            Name = e.Name,
        //            Status = e.Status.Description,
        //            SecurityStatus = e.SecurityStatus.Description,
        //            StartDate = e.StartDate,
        //            EndDate = e.EndDate,
        //            Partner = e.Partner != null ? e.Partner.PartnerName : "",
        //            QAPartner = e.QAPartner != null ? e.QAPartner.PartnerName : "",
        //            EstimatedPopulation = e.EstimatedPopulation,
        //            ProposedNoOfDataCollectionTeams = e.ProposedNoOfDataCollectionTeams,
        //            NoOfDataCollectionTeams = e.EnumerationTeamAreas.Count(i => i.Status.Code == "Assigned" && i.EnumerationArea.Partner.PartnerType.Code == "DATACOLLECTION"),
        //            ProposedNoOfQATeams = e.ProposedNoOfQATeams,
        //            NoOfQualityAssuranceTeams = e.EnumerationTeamAreas.Count(i => i.Status.Code == "Assigned" && i.EnumerationArea.QAPartner.PartnerType.Code == "QUALITYASSURANCE"),
        //            NoOfCommunities = e.EnumerationAreaCommunities.Count(),
        //            CreatedBy = e.CreatedBy.DisplayName,
        //            CreatedOn = e.CreatedOn,
        //            ModifiedBy = e.ModifiedBy.DisplayName,
        //            ModifiedOn = e.ModifiedOn
        //        })
        //        .ToPagedListAsync(page, pageSize);
        //    return View(vm);


        //}


        public async Task<IActionResult> Create(int? id)
        {
            if (id == null) return NotFound();
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District.Region.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S") && (planDistrict.District.Region.StateId != User.GetStateId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            else if (accessLevel.Equals("R") && (planDistrict.District.RegionId != User.GetUserRegionId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            else if (accessLevel.Equals("D") && (planDistrict.DistrictId != User.GetDistrictId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                //.Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                //    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name");
            ViewData["MultipleCommunityEACount"] = await _context.EnumerationAreas
                .Where(i => i.RegistrationPlanDistrictId == planDistrict.Id)
                .Where(i => i.EnumerationAreaCommunities.Count() > 1)
                .CountAsync();
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(new AddRegistrationPlanEnumerationAreas { RegistrationPlanDistrict = planDistrict });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int id, AddRegistrationPlanEnumerationAreas vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District.Region.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S") && (planDistrict.District.Region.StateId != User.GetStateId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            else if (accessLevel.Equals("R") && (planDistrict.District.RegionId != User.GetUserRegionId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            else if (accessLevel.Equals("D") && (planDistrict.DistrictId != User.GetDistrictId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(RegistrationPlansController.Districts), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            vm.ClusterCommunityIds = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                //.Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                //    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Where(i => vm.ClusterCommunityIds.Contains(i.Id))
                .Select(i => i.Id).ToListAsync();
            if (vm.ClusterCommunityIds.Count() < 1)
                ModelState.AddModelError("ClusterCommunityIds", "Please select at least 1 valid active community not already in other enumeration areas");

            if (ModelState.IsValid)
            {
                var openRegStatusId = await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "RCS" && i.Code == "Open").Select(i => i.Id).FirstOrDefaultAsync();
                var activeStatusId = await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "ClusterStatus" && i.Code == "Active").Select(i => i.Id).FirstOrDefaultAsync();
                var enumerationArea = new EnumerationArea
                {
                    RegistrationPlanDistrictId = planDistrict.Id,
                    StatusId = openRegStatusId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.Now,
                    PartnerId = planDistrict.RegistrationPlanState.PartnerId,
                    QAPartnerId = planDistrict.RegistrationPlanState.QAPartnerId
                };
                new MapperConfiguration(cfg => cfg.CreateMap<AddRegistrationPlanEnumerationAreas, EnumerationArea>()).CreateMapper().Map(vm, enumerationArea);
                await _genericService.AddAsync(enumerationArea);
                var communitiesToAdd = new List<EnumerationAreaCommunity>();
                foreach (var clusterCommunity in vm.ClusterCommunityIds)
                {
                    communitiesToAdd.Add(new EnumerationAreaCommunity
                    {
                        EnumerationAreaId = enumerationArea.Id,
                        ClusterCommunityId = clusterCommunity,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    });
                }
                await _genericService.AddRangeAsync(communitiesToAdd);
                TempData["Success"] = $"{communitiesToAdd.Count} Enumeration Area(s) added successfully";
                ModelState.Clear();
                vm = new AddRegistrationPlanEnumerationAreas { RegistrationPlanDistrict = planDistrict };
                // return RedirectToAction(nameof(EnumerationAreas), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name", vm.ClusterCommunityIds);
            ViewData["MultipleCommunityEACount"] = await _context.EnumerationAreas
                .Where(i => i.RegistrationPlanDistrictId == planDistrict.Id)
                .Where(i => i.EnumerationAreaCommunities.Count() > 1)
                .CountAsync();
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SecurityStatusId);
            return View(vm);
        }



        public async Task<IActionResult> AddEnumerationArea(int? id)
        {
            if (id == null) return NotFound();
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District.Region.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S") && (planDistrict.District.Region.StateId != User.GetStateId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            else if (accessLevel.Equals("R") && (planDistrict.District.RegionId != User.GetUserRegionId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            else if (accessLevel.Equals("D") && (planDistrict.DistrictId != User.GetDistrictId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                //.Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                //    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name");
            ViewData["MultipleCommunityEACount"] = await _context.EnumerationAreas
                .Where(i => i.RegistrationPlanDistrictId == planDistrict.Id)
                .Where(i => i.EnumerationAreaCommunities.Count() > 1)
                .CountAsync();
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(new AddRegistrationPlanEnumerationAreas { RegistrationPlanDistrict = planDistrict });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEnumerationArea(int id, AddRegistrationPlanEnumerationAreas vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District.Region.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S") && (planDistrict.District.Region.StateId != User.GetStateId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            else if (accessLevel.Equals("R") && (planDistrict.District.RegionId != User.GetUserRegionId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            else if (accessLevel.Equals("D") && (planDistrict.DistrictId != User.GetDistrictId()))
            {
                TempData["Error"] = "You don't have permission to add enumeration areas to this district";
                return RedirectToAction(nameof(Index), new { id = id });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            vm.ClusterCommunityIds = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                //.Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                //    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Where(i => vm.ClusterCommunityIds.Contains(i.Id))
                .Select(i => i.Id).ToListAsync();
            if (vm.ClusterCommunityIds.Count() < 1)
                ModelState.AddModelError("ClusterCommunityIds", "Please select at least 1 valid active community not already in other enumeration areas");

            if (ModelState.IsValid)
            {
                var openRegStatusId = await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "RCS" && i.Code == "Open").Select(i => i.Id).FirstOrDefaultAsync();
                var activeStatusId = await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "ClusterStatus" && i.Code == "Active").Select(i => i.Id).FirstOrDefaultAsync();
                var enumerationArea = new EnumerationArea
                {
                    RegistrationPlanDistrictId = planDistrict.Id,
                    StatusId = openRegStatusId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.Now,
                    PartnerId = planDistrict.RegistrationPlanState.PartnerId,
                    QAPartnerId = planDistrict.RegistrationPlanState.QAPartnerId
                };
                new MapperConfiguration(cfg => cfg.CreateMap<AddRegistrationPlanEnumerationAreas, EnumerationArea>()).CreateMapper().Map(vm, enumerationArea);
                await _genericService.AddAsync(enumerationArea);
                var communitiesToAdd = new List<EnumerationAreaCommunity>();
                foreach (var clusterCommunity in vm.ClusterCommunityIds)
                {
                    communitiesToAdd.Add(new EnumerationAreaCommunity
                    {
                        EnumerationAreaId = enumerationArea.Id,
                        ClusterCommunityId = clusterCommunity,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    });
                }
                await _genericService.AddRangeAsync(communitiesToAdd);
                TempData["Success"] = "Enumeration Area added successfully";
                ModelState.Clear();
                vm = new AddRegistrationPlanEnumerationAreas { RegistrationPlanDistrict = planDistrict };
                // return RedirectToAction(nameof(EnumerationAreas), new { id = planDistrict.RegistrationPlanState.RegistrationPlanId });
            }
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == planDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == planDistrict.Id)
                    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name", vm.ClusterCommunityIds);
            ViewData["MultipleCommunityEACount"] = await _context.EnumerationAreas
                .Where(i => i.RegistrationPlanDistrictId == planDistrict.Id)
                .Where(i => i.EnumerationAreaCommunities.Count() > 1)
                .CountAsync();
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SecurityStatusId);

            return RedirectToAction(nameof(Index), new { id = id});
        }

        // GET: Registration/EnumerationAreas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var enumerationArea = await _context.EnumerationAreasView
                .FirstOrDefaultAsync(i => i.EnumerationAreaId == id);
            if (enumerationArea == null) return NotFound();
            enumerationArea.Communities = await _context.EnumerationAreaCommunities
                .Include(i => i.ClusterCommunity.Community)
                .Include(i => i.Status)
                .Where(i => i.EnumerationAreaId == id).ToListAsync();
            ViewData["RegistrationPlanName"] = await _context.EnumerationAreas
                .Where(i => i.Id == id)
                .Select(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan.Name)
                .FirstOrDefaultAsync();
            return View(enumerationArea);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            var vm = new EditEnumerationArea { EnumerationArea = ea };
            new MapperConfiguration(cfg => cfg.CreateMap<EnumerationArea, EditEnumerationArea>()).CreateMapper().Map(ea, vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditEnumerationArea vm)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            vm.EnumerationArea = ea;

            if (vm.StartDate < vm.OutreachStartDate)
            {
                ModelState.AddModelError("OutreachStartDate", "Start date cannot be earlier than Outreach Start Date");
                TempData["Error"] = "Start date cannot be earlier than Outreach Start Date";
            }

            if (vm.OutreachEndDate < vm.OutreachStartDate)
            if (vm.OutreachEndDate < vm.OutreachStartDate)
            {
                ModelState.AddModelError("OutreachStartDate", "Outreach end date cannot be earler than Outreach Start Date");
                TempData["Error"] = "Outreach end date cannot be earlier than Outreach Start Date";
            }

            if (ModelState.IsValid)
            {
                //Validate outreach start date and end date
                var StartDateSelected = vm.StartDate;
                var EndDateSelected = vm.EndDate;

                var dateDiff = 30;
                if (StartDateSelected.HasValue)
                {
                    dateDiff = (EndDateSelected.Value - StartDateSelected.Value).Days;
                }

                var tenPercentDays = (int)(dateDiff * 0.10);

                // Create a new DateTime variable
                var newStartDateQA = EndDateSelected.HasValue ? EndDateSelected.Value.AddDays(4) : DateTime.Now.AddDays(4);
                var newEndDateQA = newStartDateQA.AddDays(tenPercentDays + 4);

                //vm.QAStartDate = newStartDateQA;
                //vm.QAEndDate = newEndDateQA;

                new MapperConfiguration(cfg => cfg.CreateMap<EditEnumerationArea, EnumerationArea>()).CreateMapper().Map(vm, ea);
                await _genericService.UpdateAsync(ea);
                TempData["Success"] = "Enumeration Area updated successfully";
                return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
            }

            return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
        }


        public async Task<IActionResult> QAEdit(int id)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            var vm = new EditQAEnumerationArea { EnumerationArea = ea };
            new MapperConfiguration(cfg => cfg.CreateMap<EnumerationArea, EditQAEnumerationArea>()).CreateMapper().Map(ea, vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QAEdit(int id, EditQAEnumerationArea vm)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            vm.EnumerationArea = ea;

            if (vm.QAEndDate < vm.QAStartDate)
            {
                ModelState.AddModelError("QAStartDate", "QA end date cannot be earlier than QA Start Date");
                TempData["Error"] = "Quality Assurance end date cannot be earlier than Quality Assurance Start Date";
                return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
            }
            else
            {
                try
                {
                    if (vm.QAEndDate != null) ea.QAEndDate = vm.QAEndDate;
                    ea.ProposedNoOfQATeams = vm.ProposedNoOfQATeams ?? 0;
                    // ea.QAOutreachStartDate = vm.QAOutreachStartDate;
                    if (vm.QAOutreachEndDate != null) ea.QAOutreachEndDate = vm.QAOutreachEndDate;
                    await _genericService.UpdateAsync(ea);

                    TempData["Success"] = "Enumeration Area Quality Assurance Plan updated successfully";
                    return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "An error occurred while updating the Enumeration Area Quality Assurance Plan";
                    return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
                }
            }
        }

        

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

        public async Task<IActionResult> AddEnumerationAreaCommunities(int id)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.District)
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (enumerationArea == null) return NotFound();
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == enumerationArea.RegistrationPlanDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == enumerationArea.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == enumerationArea.RegistrationPlanDistrict.Id)
                    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name");
            return View(new AddEnumerationAreaCommunity { EnumerationAreaId = id });
        }

        private IQueryable<RegistrationPlanCluster> getPlanClusterActiveClusters(int RegistrationPlanId)
        {
            return _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == RegistrationPlanId && rpc.Status.Code == "Active");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEnumerationAreaCommunities(int id, AddEnumerationAreaCommunity vm)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.District)
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (enumerationArea == null) return NotFound();
            vm.ClusterCommunityIds = await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == enumerationArea.RegistrationPlanDistrict.DistrictId) // Are in the district
                .Where(i => getPlanClusterActiveClusters(enumerationArea.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlanId)
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId)) // Within plan clusters
                .Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == enumerationArea.RegistrationPlanDistrictId)
                    .Select(eac => eac.ClusterCommunityId).Contains(i.Id)) // not already added in enumeration areas
                .Where(i => vm.ClusterCommunityIds.Contains(i.Id))
                .Select(i => i.Id).ToListAsync();
            if (vm.ClusterCommunityIds == null || vm.ClusterCommunityIds.Count() == 0)
            {
                TempData["Error"] = "Please select at least one valid community to add";
                ModelState.AddModelError("ClusterCommunityIds", "Please select at least one valid community to add");
            }
            if (ModelState.IsValid)
            {
                var activeStatusId = await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "ClusterStatus" && i.Code == "Active").Select(i => i.Id).FirstOrDefaultAsync();
                var communitiesToAdd = new List<EnumerationAreaCommunity>();
                foreach (var clusterCommunity in vm.ClusterCommunityIds)
                {
                    communitiesToAdd.Add(new EnumerationAreaCommunity
                    {
                        EnumerationAreaId = enumerationArea.Id,
                        ClusterCommunityId = clusterCommunity,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    });
                }
                await _genericService.AddRangeAsync(communitiesToAdd);
                // Rename EA
                var eaCommunities = await _context.EnumerationAreaCommunities
                    .Where(i => i.EnumerationAreaId == id)
                    .OrderBy(i => i.Id)
                    .Select(i => i.ClusterCommunity.Community.Name)
                    .ToListAsync();
                if (eaCommunities.Count() > 1)
                {
                    enumerationArea.Name = Regex.Replace(
                        enumerationArea.Name,
                        @"^(Enumeration Area \d+)\s*\([^)]+\)",
                        $"$1 ({string.Join(", ", eaCommunities)})"
                    );
                }
                else if (eaCommunities.Count == 1)
                {
                    enumerationArea.Name = eaCommunities.FirstOrDefault();
                }
                await _genericService.UpdateAsync(enumerationArea);
                TempData["Success"] = $"{communitiesToAdd.Count} Community(ies) added successfully";
                return RedirectToAction(nameof(Details), new { id });
            }
            ViewData["ClusterCommunityIds"] = new MultiSelectList(await _context.ClusterCommunities
                .Where(i => i.Community.DistrictId == enumerationArea.RegistrationPlanDistrict.DistrictId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == enumerationArea.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !_context.EnumerationAreaCommunities.Where(eac => eac.EnumerationArea.RegistrationPlanDistrictId == enumerationArea.RegistrationPlanDistrictId)
                    .Select(eac => eac.ClusterCommunityId).Contains(i.Id))
                .Select(i => new { i.Id, i.Community.Name }).ToListAsync(), "Id", "Name", vm.ClusterCommunityIds);
            return View(vm);
        }

        public async Task<IActionResult> EditEnumerationAreaCommunity(int id)
        {
            var eaCommunity = await _context.EnumerationAreaCommunities
                .Include(i => i.EnumerationArea)
                .Include(i => i.ClusterCommunity.Community)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (eaCommunity == null) return NotFound();
            var vm = new EditEnumerationAreaCommunity { EnumerationAreaCommunity = eaCommunity };
            new MapperConfiguration(cfg => cfg.CreateMap<EnumerationAreaCommunity, EditEnumerationAreaCommunity>()).CreateMapper().Map(eaCommunity, vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEnumerationAreaCommunity(int id, EditEnumerationAreaCommunity vm)
        {
            var eaCommunity = await _context.EnumerationAreaCommunities
                 .Include(i => i.EnumerationArea)
                 .Include(i => i.ClusterCommunity.Community)
                 .FirstOrDefaultAsync(i => i.Id == id);
            if (eaCommunity == null) return NotFound();
            vm.EnumerationAreaCommunity = eaCommunity;
            if (ModelState.IsValid)
            {
                new MapperConfiguration(cfg => cfg.CreateMap<EditEnumerationAreaCommunity, EnumerationAreaCommunity>()).CreateMapper().Map(vm, eaCommunity);
                await _genericService.UpdateAsync(eaCommunity);
                TempData["Success"] = "Enumeration Area Community updated successfully";
                return RedirectToAction(nameof(EnumerationArea), new { id = eaCommunity.EnumerationArea });
            }

            return View(vm);
        }

        public async Task<IActionResult> Close(int id)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.EnumerationTeamAreas.Where(eta => eta.Status.Code == "Assigned"))
                    .ThenInclude(i => i.EnumerationTeam)
                    .ThenInclude(i => i.Members.Where(m => m.Enumerator.UserType.Code == "Supervisors"))
                    .ThenInclude(i => i.Enumerator)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            var vm = new CloseEnumerationAreaVm { 
                EnumerationArea = ea,
                EstimatedPopulation = ea.EstimatedPopulation,
                TotalHouseholdMembersRegistered = await _context.HouseholdMembers
                    .Where(e => e.Household.EnumerationAreaId == id)
                    .CountAsync(),
                TotalHouseholdsRegistered = await _context.Households
                    .Where(e => e.EnumerationAreaId == id)
                    .CountAsync()
            };
            var supervisors = await _context.Enumerators
                .Where(e => e.UserType.Code == "Supervisors")
                .Where(e => e.TeamMembership.Any(m => m.Status.Code != "Removed" && m.Team.EnumerationTeamAreas.Any(eta => eta.EnumerationAreaId == id && eta.Status.Code == "Assigned")))
                .Select(e => new { e.Id, e.FullName })
                .ToListAsync();
            //var supervisors = ea.EnumerationTeamAreas
            //    .SelectMany(eta => eta.EnumerationTeam.Members) // Flatten the list of members from all teams
            //    .Where(member => member.Enumerator != null) // Ensure the enumerator object exists
            //    .Select(m => new { m.Enumerator.Id, m.Enumerator.FullName }) // Select the actual Enumerator object
            //    .ToList();
            ViewData["SupervisorId"] = new SelectList(supervisors, "Id", "FullName");
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id, CloseEnumerationAreaVm vm)
        {
            var ea = await _context.EnumerationAreas
                .Include(i => i.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.Status)
                .Include(i => i.EnumerationTeamAreas.Where(eta => eta.Status.Code == "Assigned"))
                    .ThenInclude(i => i.EnumerationTeam)
                    .ThenInclude(i => i.Members.Where(m => m.Enumerator.UserType.Code == "Supervisors"))
                    .ThenInclude(i => i.Enumerator)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (ea == null) return NotFound();
            vm.EnumerationArea = ea;
            try
            {
                if (ModelState.IsValid)
                {
                    vm.VillageCommitteeHeadPhoneNumber = $"+252{vm.VillageCommitteeHeadPhoneNumber}";
                    vm.UserId = User.GetUserId();
                    vm.EnumerationAreaId = id;
                    var parameters = new
                    {
                        EnumerationAreaJson = JsonConvert.SerializeObject(vm)
                    };
                    var res = await _genericService.QueryAsync<ApiStatus>("AddEditCloseRegistrationEnumerationArea", parameters);
                    if (res.Code == 200)
                    {
                        TempData["Success"] = "Enumeration Area closed successfully";
                        return RedirectToAction(nameof(Index), new { id = ea.RegistrationPlanDistrictId });
                    }
                    else
                    {
                        TempData["Error"] = res.Msg;
                    }                    
                }
                vm.TotalHouseholdMembersRegistered = await _context.HouseholdMembers
                    .Where(e => e.Household.EnumerationAreaId == id)
                    .CountAsync();
                var supervisors = await _context.Enumerators
                    .Where(e => e.UserType.Code == "Supervisors")
                    .Where(e => e.TeamMembership.Any(m => m.Status.Code != "Removed" && m.Team.EnumerationTeamAreas.Any(eta => eta.EnumerationAreaId == id && eta.Status.Code == "Assigned")))
                    .Select(e => new { e.Id, e.FullName })
                    .ToListAsync();
                ViewData["SupervisorId"] = new SelectList(supervisors, "Id", "FullName");
                vm.TotalHouseholdMembersRegistered = await _context.HouseholdMembers
                    .Where(e => e.Household.EnumerationAreaId == id)
                    .CountAsync();
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(vm);
            }

        }


        /// <param name="id">Enumeration Area Id</param>
        [HttpGet]
        public async Task<IActionResult> Teams(int id, string TeamType = "DataCollection")
        {
             var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.District.Region.State)
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .Include(e => e.Status)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            Expression<Func<EnumerationTeamsView, bool>> filter = i => i.AssignedEnumerationAreaId == id;
            var partnerId = User.GetPartnerId();
            var vm = new EnumerationAreaTeamsVm { TeamType = TeamType };

            var teamTypeFormatted = vm.TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            ViewData["TeamType"] = teamTypeFormatted;
            if (partnerId != null)
            {
                if ((vm.TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId)
                    || (vm.TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to view this enumeration area's {teamTypeFormatted} teams";
                    return RedirectToAction(nameof(Index));
                }
            }
            if (vm.TeamType == "DataCollection")
                filter = filter.And(x => x.PartnerTypeCode == "DATACOLLECTION");
            else
                filter = filter.And(x => x.PartnerTypeCode == "QUALITYASSURANCE");

            
            vm.EnumerationArea = enumerationArea;
            vm.AssignedEnumerationTeams = await _context.EnumerationTeamsView.Where(filter).ToListAsync();
            return View(vm);
        }

        /// <param name="id">Enumeration Area Id</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Teams(int id, EnumerationAreaTeamsVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas
               .Include(e => e.RegistrationPlanDistrict.District.Region.State)
               .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
               .Include(e => e.Status)
               .FirstOrDefaultAsync(e => e.Id == id);

            if (enumerationArea == null) return NotFound();
            if (ModelState.IsValid)
            {
                var parameters = new
                {
                    EnumerationAreaId = id,
                    UserId = User.GetUserId(),
                    SelectedTeamIdsJson = JsonConvert.SerializeObject(vm.SelectedRecordIds)
                };
                var result = await _genericService.QueryAsync<int>("UnassignTeamsFromEA", parameters);
                if (result.Code == 200)
                {
                    TempData["Success"] = $"{result.Data.First()} Team(s) unassigned from enumeration area successfully";
                }
                else
                {
                    TempData["Error"] = result.Msg;
                }
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer);
            }

            Expression<Func<EnumerationTeamsView, bool>> filter = i => i.AssignedEnumerationAreaId == id;
            var partnerId = User.GetPartnerId();
            var teamTypeFormatted = vm.TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            ViewData["TeamType"] = teamTypeFormatted;
            if (partnerId != null)
            {
                if ((vm.TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId)
                    || (vm.TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to view this enumeration area's {teamTypeFormatted} teams";
                    return RedirectToAction(nameof(Index));
                }
            }
            if (vm.TeamType == "DataCollection")
                filter = filter.And(x => x.PartnerTypeCode == "DATACOLLECTION");
            else
                filter = filter.And(x => x.PartnerTypeCode == "QUALITYASSURANCE");


            vm.EnumerationArea = enumerationArea;
            vm.AssignedEnumerationTeams = await _context.EnumerationTeamsView
                .Where(filter).ToListAsync();
            return View(vm);
        }
        
        [HttpGet]
        public async Task<IActionResult> AssignTeams(int id, string TeamType = "DataCollection")
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(e => e.Id == id);

            var usersOutreach = await (from user in _context.Users
            join role in _context.Roles on user.RoleId equals role.Id
            where role.NormalizedName == "OUTREACH OFFICER"
                    select new
                    {
                        id=user.Id,
                        outreachDisplayName = user.FirstName+' '+ user.MiddleName+' '+ user.LastName
                    }).ToListAsync();

            if (enumerationArea == null) return NotFound();
            var partnerId = User.GetPartnerId();
            var activeAssignedTeamIds = _context.EnumerationTeamAreas
                .Where(eta => eta.Status.Code == "Assigned")
                .Select(eta => eta.EnumerationTeamId);
            // Exclude assigned teams
            Expression<Func<EnumerationTeam, bool>> filter = i => !activeAssignedTeamIds.Contains(i.Id);
            var teamTypeFormatted = TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            if (partnerId != null)
            {
                if ((TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId)
                    || (TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to edit this enumeration area's ${teamTypeFormatted} teams";
                    var referer = Request.Headers["Referer"].ToString();
                    return Redirect(referer);
                }
            }
            // Only allow assigning teams belonging to the service provider tied to the enumeration area
            filter = filter.And(x => x.PartnerId == (TeamType == "DataCollection" ? enumerationArea.PartnerId : enumerationArea.QAPartnerId));
            var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
            try
            {
                ViewBag.MaxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => i.Value).FirstOrDefault();
                ViewBag.MaxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => i.Value).FirstOrDefault();
            }
            catch
            {
                TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
            }

            ViewBag.OutreachOfficers = usersOutreach;
            return View(new AssignTeamsToEnumerationAreaVm
            {
                TeamType = TeamType,
                AvailableEnumerationTeams = await _context.EnumerationTeams
                    .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator)
                    .Include(e => e.CreatedBy)
                    .Where(filter)
                    .OrderByDescending(e => e.Id)
                    .ToListAsync(),
                EnumerationArea = enumerationArea,
            });
        }

        public async Task<IActionResult> AssignTeamsModal(int id, string TeamType = "DataCollection")
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(e => e.Id == id);
            var usersOutreach = await _context.Users
                .Where(u => u.Role.NormalizedName == "OUTREACH OFFICER")
                .Select(u => new
                {
                    id = u.Id,
                    outreachDisplayName = u.FirstName + " " + u.MiddleName + " " + u.LastName
                })
                .ToListAsync();


            if (enumerationArea == null) return NotFound();
            var partnerId = User.GetPartnerId();
            var activeAssignedTeamIds = _context.EnumerationTeamAreas
                .Where(eta => eta.Status.Code == "Assigned")
                .Select(eta => eta.EnumerationTeamId);
            // Exclude assigned teams
            Expression<Func<EnumerationTeam, bool>> filter = i => !activeAssignedTeamIds.Contains(i.Id);
            var teamTypeFormatted = TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            if (partnerId != null)
            {
                if ((TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId)
                    || (TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to edit this enumeration area's ${teamTypeFormatted} teams";
                    var referer = Request.Headers["Referer"].ToString();
                    return Redirect(referer);
                }
            }
            // Only allow assigning teams belonging to the service provider tied to the enumeration area
            filter = filter.And(x => x.PartnerId == (TeamType == "DataCollection" ? enumerationArea.PartnerId : enumerationArea.QAPartnerId));
            var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
            try
            {
                ViewBag.MaxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => i.Value).FirstOrDefault();
                ViewBag.MaxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => i.Value).FirstOrDefault();
            }
            catch
            {
                TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
            }

            ViewBag.OutreachOfficers = usersOutreach;
            var vm = new AssignTeamsToEnumerationAreaVm
            {
                TeamType = TeamType,
                AvailableEnumerationTeams = await _context.EnumerationTeams
                    .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator).ThenInclude(i => i.UserType)
                    .Include(e => e.CreatedBy)
                    .Where(filter)
                    .OrderByDescending(e => e.Id)
                    .ToListAsync(),
                EnumerationArea = enumerationArea,
            };
            Expression<Func<EnumerationTeamArea, bool>> teamsFilter = e => e.EnumerationAreaId == id && e.Status.Code == "Assigned";
            if (vm.TeamType == "QualityAssurance")
                teamsFilter = teamsFilter.And(x => x.EnumerationTeam.Partner.PartnerType.Code == "QualityAssurance");
            else
                teamsFilter = teamsFilter.And(x => x.EnumerationTeam.Partner.PartnerType.Code == "DataCollection");
            vm.AssignedTeamsNo = await _context.EnumerationTeamAreas
                .Where(teamsFilter)
                .CountAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTeamsModal(int id, AssignTeamsToEnumerationAreaVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            var partnerId = User.GetPartnerId();
            var activeAssignedTeamIds = _context.EnumerationTeamAreas
                .Where(eta => eta.Status.Code == "Assigned")
                .Select(eta => eta.EnumerationTeamId);
            var referer = Request.Headers["Referer"].ToString();
            // Exclude assigned teams
            Expression<Func<EnumerationTeam, bool>> filter = i => !activeAssignedTeamIds.Contains(i.Id);
            var teamTypeFormatted = vm.TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            if (partnerId != null)
            {
                if ((vm.TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId)
                    || (vm.TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to edit this enumeration area's {teamTypeFormatted} teams";
                    return referer != null ? Redirect(referer) : RedirectToAction(nameof(Index));
                }
            }
            // Only allow assigning teams belonging to the service provider tied to the enumeration area
            filter = filter.And(x => x.PartnerId == (vm.TeamType == "DataCollection" ? enumerationArea.PartnerId : enumerationArea.QAPartnerId));
            var assignedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Assigned")
                    .Select(i => i.Id).FirstAsync();
            var availableEnumerationTeams = await _context.EnumerationTeams
                .Where(i => vm.SelectedRecordIds.Contains(i.Id))
                .Where(filter)
                .ToListAsync();
            if (!vm.SelectedRecordIds.Any())
                ModelState.AddModelError("", "Please select at least one team to assign.");
            if (ModelState.IsValid)
            {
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
                TempData["Success"] = $"{teamAssignments.Count()} {teamTypeFormatted} Team(s) successfully assigned to Enumeration Area.";
                return referer != null ? Redirect(referer) : RedirectToAction(nameof(Index));
            }
            var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
            try
            {
                ViewBag.MaxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => i.Value).FirstOrDefault();
                ViewBag.MaxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => i.Value).FirstOrDefault();
            }
            catch
            {
                TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
            }
            vm.AvailableEnumerationTeams = await _context.EnumerationTeams
                .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator).ThenInclude(i => i.UserType)
                .Include(e => e.CreatedBy)
                .Where(filter)
                .OrderByDescending(e => e.Id)
                .ToListAsync();
            Expression<Func<EnumerationTeamArea, bool>> teamsFilter = e => e.EnumerationAreaId == id && e.Status.Code == "Assigned";
            if (vm.TeamType == "QualityAssurance")
                teamsFilter = teamsFilter.And(x => x.EnumerationTeam.Partner.PartnerType.Code == "QualityAssurance");
            else
                teamsFilter = teamsFilter.And(x => x.EnumerationTeam.Partner.PartnerType.Code == "DataCollection");
            vm.AssignedTeamsNo = await _context.EnumerationTeamAreas
                .Where(teamsFilter)
                .CountAsync();
            vm.EnumerationArea = enumerationArea;
            return referer != null ? Redirect(referer) : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTeams(int id, AssignTeamsToEnumerationAreaVm vm)
        {
            var enumerationArea = await _context.EnumerationAreas
                .Include(e => e.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            var partnerId = User.GetPartnerId();
            var activeAssignedTeamIds = _context.EnumerationTeamAreas
                .Where(eta => eta.Status.Code == "Assigned")
                .Select(eta => eta.EnumerationTeamId);
            // Exclude assigned teams
            Expression<Func<EnumerationTeam, bool>> filter = i => !activeAssignedTeamIds.Contains(i.Id);
            var teamTypeFormatted = vm.TeamType == "QualityAssurance" ? "Quality Assurance" : "Data Collection";
            if (partnerId != null)
            {
                if ((vm.TeamType == "DataCollection" && enumerationArea.PartnerId != partnerId) || (vm.TeamType == "QualityAssurance" && enumerationArea.QAPartnerId != partnerId))
                {
                    TempData["Error"] = $"You don't have permission to edit this enumeration area's {teamTypeFormatted} teams";
                    return RedirectToAction(nameof(Index));
                }
            }
            // Only allow assigning teams belonging to the service provider tied to the enumeration area
            filter = filter.And(x => x.PartnerId == (vm.TeamType == "DataCollection" ? enumerationArea.PartnerId : enumerationArea.QAPartnerId));
            var assignedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Assigned")
                    .Select(i => i.Id).FirstAsync();
            var availableEnumerationTeams = await _context.EnumerationTeams
                .Where(i => vm.SelectedRecordIds.Contains(i.Id))
                .Where(filter)
                .ToListAsync();
            if (!vm.SelectedRecordIds.Any())
                ModelState.AddModelError("", "Please select at least one team to assign.");
            if (ModelState.IsValid)
            {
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
                TempData["Success"] = $"{teamAssignments.Count()} {teamTypeFormatted} Team(s) successfully assigned to Enumeration Area.";
                var referer = Request.Headers["Referer"].ToString();
                return Redirect(referer);
            }
            var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
            try
            {
                ViewBag.MaxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => i.Value).FirstOrDefault();
                ViewBag.MaxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => i.Value).FirstOrDefault();
            }
            catch
            {
                TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
            }
            vm.AvailableEnumerationTeams = await _context.EnumerationTeams
                .Include(e => e.Members.Where(i => i.Status.Code != "Removed")).ThenInclude(i => i.Enumerator)
                .Include(e => e.CreatedBy)
                .Where(filter)
                .OrderByDescending(e => e.Id)
                .ToListAsync();
            vm.AssignedTeamsNo = await _context.EnumerationTeamAreas
                .Where(e => e.EnumerationAreaId == id && e.Status.Code == "Assigned")
                .Where(e => partnerId == null || e.EnumerationTeam.PartnerId == partnerId)
                .CountAsync();
            vm.EnumerationArea = enumerationArea;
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

        public async Task<IActionResult> EditSecurityStatus(int id)
        {
            var enumerationArea = await _context.EnumerationAreas.FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            var partnerId = User.GetPartnerId();
            if (partnerId != null && enumerationArea.PartnerId != partnerId && enumerationArea.QAPartnerId != partnerId)
                return Forbid();
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumerationArea.SecurityStatusId);
            return View(new EditEnumerationAreaSecurityStatus
            {
                EnumerationArea = enumerationArea,
                SecurityStatusId = enumerationArea.SecurityStatusId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSecurityStatus(int id, EditEnumerationAreaSecurityStatus vm)
        {
            var enumerationArea = await _context.EnumerationAreas.FirstOrDefaultAsync(e => e.Id == id);
            if (enumerationArea == null) return NotFound();
            vm.EnumerationArea = enumerationArea;
            var partnerId = User.GetPartnerId();
            if (partnerId != null && enumerationArea.PartnerId != partnerId && enumerationArea.QAPartnerId != partnerId)
                return Forbid();
            if (ModelState.IsValid)
            {
                enumerationArea.SecurityStatusId = vm.SecurityStatusId;
                enumerationArea.ModifiedById = User.GetUserId();
                enumerationArea.ModifiedOn = DateTime.Now;
                await _genericService.UpdateAsync(enumerationArea);
                TempData["Success"] = "Enumeration Area security status updated successfully";
                return RedirectToAction(nameof(Index), new { id = enumerationArea.RegistrationPlanDistrictId });
            }
            ViewData["SecurityStatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "EnumerationAreaSecurityStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SecurityStatusId);
            return View(vm);
        }
        private bool EnumerationAreaExists(int id)
        {
            return _context.EnumerationAreas.Any(e => e.Id == id);
        }

        // GET: Registration/EnumerationTeams/AddMembers/1
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AddMembers(int? id)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var enumeratorsAlreadyAssignedToTeams = _context.EnumerationTeamMembers
                .Where(i => i.Status.Code != "Removed")
                .Select(i => i.EnumeratorId);
            var pageSize = 10;
            var page = 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, null);
            return View(new AddEnumerationTeamMembersViewModel
            {
                Team = team,
                Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(i => i.PartnerId == team.PartnerId && !enumeratorsAlreadyAssignedToTeams.Contains(i.Id))
                    .ToPagedListAsync(page, pageSize)
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> AddMembers(int? id, AddEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Enumerator)
                .ThenInclude(i => i.UserType)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(pageSize);
            vm.Team = team;
            ViewData = await _selectHelperService.setEnumeratorRoles(ViewData, vm.RoleId);
            var memberEnumeratorIds = team.Members.Select(i => i.EnumeratorId).ToList();
            Expression<Func<Enumerator, bool>> filter = i => i.PartnerId == team.PartnerId && !memberEnumeratorIds.Contains(i.Id);
            if (!String.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.RoleId == vm.RoleId);
            if (!String.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
            if (!String.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            if (!String.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);
            if (!String.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Email == vm.Email);
            vm.Enumerators = await _context.Enumerators
                    .Include(i => i.Role)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize);
            //if (ModelState.IsValid)
            try
            {

                vm.SelectedRecordIds = vm.SelectedRecordIds
                    .Where(i => !memberEnumeratorIds.Contains(i))
                    .Distinct()
                    .ToList();

                var enumeratorsToAdd = await _context.Enumerators
                    .Include(i => i.UserType)
                    .Include(i => i.TeamMembership.Where(m => m.Status.Code != "Removed"))
                    .Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToListAsync();

                if (enumeratorsToAdd.Any(i => i.PartnerId != team.PartnerId))
                {
                    TempData["Error"] = "Enumerators/supervisors cannot be added to teams of a different partner";
                    return View(vm);
                }
                var alreadyAssigned = enumeratorsToAdd.Count(i => i.TeamMembership.Any());
                if (alreadyAssigned > 0)
                {
                    TempData["Error"] = $"{alreadyAssigned} enumerators/supervisors are already assigned to other teams";
                    return View(vm);
                }
                var maxSettings = await _context.SystemSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS" || i.key == "TEAMS.MAXENUMERATORS").ToListAsync();
                int maxSupervisors, maxEnumerators;
                try
                {
                    maxSupervisors = maxSettings.Where(i => i.key == "TEAMS.MAXSUPERVISORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                    maxEnumerators = maxSettings.Where(i => i.key == "TEAMS.MAXENUMERATORS").Select(i => int.Parse(i.Value)).FirstOrDefault();
                }
                catch
                {
                    TempData["Error"] = "Maximum supervisors and enumerators settings must be integers. Please contact the administrator";
                    return View(vm);
                }


                int newSupervisors = enumeratorsToAdd.Count(i => i.UserType?.Code == "Supervisors");
                int existingSupervisors = team.Members.Count(i => i.Enumerator?.UserType?.Code == "Supervisors");

                if ((newSupervisors + existingSupervisors) > maxSupervisors)
                {
                    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                    return View(vm);
                }

                int newEnumerators = enumeratorsToAdd.Count(i => i.UserType?.Code == "Enumerators");
                int existingEnumerators = team.Members.Count(i => i.Enumerator?.UserType?.Code == "Enumerators");

                if ((newEnumerators + existingEnumerators) > maxEnumerators)
                {
                    TempData["Error"] = $"Number of enumerators in a team cannot exceed {maxEnumerators}";
                    return View(vm);
                }

                //if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Supervisors") + team.Members.Count(i => i.Enumerator.UserType.Code == "Supervisors")) > maxSupervisors)
                //{
                //    TempData["Error"] = $"Number of supervisors in a team cannot exceed {maxSupervisors}";
                //    return View(vm);
                //}

                //if ((enumeratorsToAdd.Count(i => i.UserType.Code == "Enumerators") + team.Members.Count(i => i.Enumerator.UserType.Code == "Enumerators")) > maxEnumerators)
                //{
                //    TempData["Error"] = $"Number of enumerators in a team cannot exceed {maxEnumerators}";
                //    return View(vm);
                //}

                var activeStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Active")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();

                var teamMembers = new List<EnumerationTeamMember>();
                foreach (var enumeratorId in vm.SelectedRecordIds)
                {
                    var member = new EnumerationTeamMember
                    {
                        EnumeratorId = enumeratorId,
                        TeamId = team.Id,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    };
                    teamMembers.Add(member);
                }
                await _genericService.AddRangeAsync(teamMembers);
                TempData["Message"] = "Team members added successfully.";
                return RedirectToAction(nameof(Members), new { id = team.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while adding team members. Please try again.";

                return RedirectToAction(nameof(Members), new { id = team.Id });
            }

        }

        // GET: Registration/EnumerationTeams/Members
        public async Task<IActionResult> Members(int? id)
        {
            if (id == null) return NotFound();

            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.Enumerator)
                    .ThenInclude(i => i.Role)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.Status)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                    .ThenInclude(i => i.ApplicationUser.Role)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            return View(new RemoveEnumerationTeamMembersViewModel
            {
                Team = team
            });
        }

        [HttpPost]
        [Permission("ENUMERATION TEAMS:MODIFIER")]
        public async Task<IActionResult> RemoveMembers(int? id, RemoveEnumerationTeamMembersViewModel vm)
        {
            if (id == null) return NotFound();
            var team = await _context.EnumerationTeams
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Enumerator)
                .ThenInclude(i => i.Role)
                .Include(i => i.Members.Where(m => m.Status.Description != "Removed"))
                .ThenInclude(i => i.Status)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (team == null) return NotFound();
            vm.Team = team;
            if (ModelState.IsValid)
            {
                var removedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "EnumerationTeamMemberStatus" && i.Code == "Removed")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                var teamMembersToRemove = team.Members.Where(i => vm.SelectedRecordIds.Contains(i.Id)).ToList();
                foreach (var member in teamMembersToRemove)
                {
                    member.StatusId = removedStatusId;
                    member.ModifiedById = User.GetUserId();
                    member.ModifiedOn = DateTime.Now;
                }
                _context.UpdateRange(teamMembersToRemove);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Team members removed successfully.";
                return RedirectToAction(nameof(Members), new { id = team.Id });
            }
            return View("Members", vm);
        }
    }

    public static class EnumerationAreaUtils
    {
        public static string EnumeratorSecurityStatusIcon(string securityStatusCode)
        {
            if (securityStatusCode == "Cleared")
                return "fa-solid fa-shield-halved";
            else if (securityStatusCode == "CheckBeforeVisiting")
                return "fa-solid fa-triangle-exclamation";
            else if (securityStatusCode == "DoNotVisit")
                return "fa-solid fa-ban";
            else
                return "";
        }

        public static string EnumeratorSecurityStatusBg(string securityStatusCode)
        {
            if (securityStatusCode == "Cleared")
                return "bg-success";
            else if (securityStatusCode == "CheckBeforeVisiting")
                return "bg-warning";
            else if (securityStatusCode == "DoNotVisit")
                return "bg-danger";
            else
                return "";
        }

        public static string StatusColorCode(string status)
        {
            if (status == "Open") return "text-bg-success";
            else if (status == "Closed") return "text-bg-danger";
            else return "text-bg-warning";
        }
    }
}
