using System.Linq;

namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM HOUSEHOLDS APPROVALS")]
    public class HouseholdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        private readonly IFileService _fileService;
        public HouseholdsController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
            IMapper mapper, IRazorViewRenderer viewRender, IPdfService pdfService, IConfiguration configuration, IFileService fileService)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _config = configuration;
            _fileService = fileService;
        }


        [Permission("FIRM HOUSEHOLDS APPROVALS:DATA EXCHANGE")]
        public async Task<IActionResult> Exchange(HouseholdsListViewModel vm, int? id)
        {
            var allowedStatuses = new[] { "SPR", "AER", "RPR"};

            Expression<Func<Household, bool>> filter = i => i.TypeId == 1 && allowedStatuses.Contains(i.Status.Code);

            vm.PageSize ??= 10;
            vm.Page ??= 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            var partnerId = User.GetPartnerId();
            vm.PartnerId = partnerId;

            var regPlans = await _context.RegistrationPlans
               .OrderByDescending(i => i.Id)
               .Where(i => i.Status.Code == "Open" && i.PartnerId == partnerId)
               .Select(i => new { i.Id, i.Name })
               .ToListAsync();

            if (id != null)
                vm.RegistrationPlanId = vm.Id;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }


            ViewData["RegistrationPlanId"] = new SelectList(regPlans, "Id", "Name", vm.RegistrationPlanId);

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            var enumerators = _context.Enumerators.OrderBy(i => i.FirstName).AsQueryable();

            ViewData["SupervisorId"] = new SelectList(enumerators.Where(i => i.Role.Name == "Supervisor"), "Id", "FullName", vm.SupervisorId);

            ViewData["EnumeratorId"] = new SelectList(enumerators.Where(i => i.Role.Name == "Enumerator"), "Id", "FullName", vm.EnumeratorId);

            Expression<Func<Enumerator, bool>> enumeratorsFilter = x => true;

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || !User.GetAccessLevelId().Equals("R"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                enumerators = enumerators.Where(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || !User.GetAccessLevelId().Equals("D"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                enumerators = enumerators.Where(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
            }

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(enumerators.Where(i => i.SupervisorId == vm.SupervisorId), "Id", "FullName", vm.EnumeratorId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
            }
            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }

            if (vm.UniqueIDNumber != null)
            {
                filter = filter.And(i => i.IdentityNumber.Contains(vm.UniqueIDNumber));
            }
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.Enumerator.PartnerId == vm.PartnerId);
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h => h.FirstName.ToLower().Contains(name) || h.LastName.ToLower().Contains(name) || h.OtherNames.ToLower().Contains(name));
                }
            }
            if (vm.StartDate != null)
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            if (vm.EndDate != null)
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);

            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && allowedStatuses.Contains(i.Code)), "Id", "Description", vm.StatusId);

            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.RegistrationPlan)
                .Include(r => r.Enumerator.Supervisor)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);


            return View(vm);
        }


        [Permission("FIRM HOUSEHOLDS APPROVALS:VIEW")]
        public async Task<IActionResult> Index(HouseholdsListViewModel vm, int? id)
        {

            Expression<Func<Household, bool>> filter = i => i.TypeId == 1
            && i.Status.Code != "USRH"
            && i.Status.Code != "Pending"
            && i.Status.Code != "RPR"
            && i.Status.Code != "SPR"
            && i.Status.Code != "AER";

            vm.PageSize ??= 10;
            vm.Page ??= 1;
            var partnerId = User.GetPartnerId();
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();


            var regPlans = await _context.RegistrationPlans
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Open" && i.PartnerId == partnerId)
                .Select(i => new { i.Id, i.Name }).ToListAsync();

            if (id != null)
                vm.RegistrationPlanId = vm.Id;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewData["RegistrationPlanId"] = new SelectList(regPlans, "Id", "Name");

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);


            filter = filter.And(i => i.RegistrationPlanId == vm.RegistrationPlanId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || !User.GetAccessLevelId().Equals("R"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || !User.GetAccessLevelId().Equals("D"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);

            if (!string.IsNullOrEmpty(vm.PhoneNumber))
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }
            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.SupervisorId == vm.SupervisorId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
            }
            
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            if (!string.IsNullOrEmpty(vm.Srn))
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h => h.FirstName.ToLower().Contains(name.Trim())
                    || h.LastName.ToLower().Contains(name.Trim())
                    || h.OtherNames.ToLower().Contains(name.Trim()));
                }
            }

            if (vm.StartDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            }

            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);
            }
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.Enumerator.PartnerId == vm.PartnerId);
            }

            var statusCodes = new List<string> { "A", "AR", "R", "V", "D", "CV", "CVR" };

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Enumerator)
                .ThenInclude(r => r.Partner)
                .Include(r => r.RegistrationPlan)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.DuplicateReason)
                .Include(r => r.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);

            return View(vm);
        }

        [HttpGet]
        [Permission("FIRM HOUSEHOLDS APPROVALS:VIEW")]
        public async Task<IActionResult> MemberDetails(int? id, HouseholdMemberViewModel vm)
        {
            if (id != null)
            {
                vm.HouseholdMember = await _context.HouseholdMembers
                  .Include(x => x.IdentityType)
                  .Include(x => x.Sex)
                  .Include(x => x.Relationship)
                  .Include(x => x.MaritalStatus)
                  .Include(x => x.IsPregnant)
                  .Include(x => x.IsMotherResident)
                  .Include(x => x.IsFatherResident)
                  .Include(x=>x.MemberDisabilities)
                  .ThenInclude(x=>x.DisabilityType)
                  .Include(x => x.MemberCanRead)
                  .Include(x => x.MemberCanWrite)
                  .Include(x => x.HasAttendedSchool)
                  .Include(x => x.IsAttendingSchool)
                  .Include(x => x.CurrentSchoolLevel)
                  .Include(x => x.HighestSchoolLevel)
                  .Include(x => x.HasReceivedVaccine)
                  .Include(x => x.HasHealthInsurance)
                  .Include(x => x.HasWorkedInMonth)
                  .Include(x => x.WorkedInOwnHouseholdFarming)
                  .Include(x => x.AgriculturalActivityType)
                  .Include(x => x.MonthMainActivity)
                  .Include(x => x.Sector)
                  .Include(x=>x.MonthOfBirth)
                  .Include(x => x.IsJobSearching)
                  .Where(x => x.Id == id).FirstOrDefaultAsync();
            }
            else
            {
                return RedirectToAction("Index");
            }
            return View(vm);
        }


        [Permission("FIRM HOUSEHOLDS APPROVALS:VIEW")]
        public async Task<IActionResult> Details(int id, HouseholdDetailViewModel vm)
        {
            vm.Household = await _context.Households
              .Include(r => r.CreatedBy)
              .Include(r => r.ModifiedBy)
              .Include(r => r.District)
              .Include(r => r.Status)
              .Include(r => r.RegistrationPlan)
              .Include(r => r.IsApplicantHHMember)
              .Include(r => r.IdentityType)
              .Include(r => r.IsApplicantHead)
              .Include(r => r.District.Region.State)
              .Include(r => r.Community)
              .Include(r => r.Enumerator)
              .Include(r => r.ApplicantRelationship)
              .Include(r => r.Supervisor)
              .Include(r => r.HasAlternatePhone)
              .Include(r => r.AlternatePhoneOwnership)
              .Include(r => r.PhoneOwnership)
              .Include(r => r.ResideInCommunity)
              .Include(r => r.CommunityResidenceDuration)
              .FirstOrDefaultAsync(i => i.Id == vm.Id);

            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType)
                .Include(i => i.HouseOwnership)
                .Include(i => i.IsIdpHousehold)
                .Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsNomadHousehold)
                .Include(i => i.IdpCamp)
                .Include(i => i.IsNomadHousehold)
                .Include(i => i.IsHouseholdReturnee)
                .Include(i => i.WaterSource)
                .Include(i => i.ElectricitySource)
                .Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.IsToiletFacilitySharedOther)
                .Include(i => i.RoofMaterial)
                .Include(i => i.WallType)
                .Include(i => i.FloorMaterial)
                .Include(i => i.HasNonAgriculturalLand)
                .Include(i => i.HasRealEstate)
                .Include(i => i.UnitOfMeasure)
                .Include(i => i.LandOwnership)
                .Include(i => i.AnyMemberFish)
                .Include(i => i.HouseHoldRaiseLivestock)
                .Include(i => i.IsIdpHousehold)
                .Include(i => i.OriginState)
                .Include(i => i.OriginDistrict)
                .Include(i => i.RefugeeCountry)
                .Include(i => i.WaterSourceTime)
                .Include(i => i.LightingSource)
                .Include(i => i.ReturneeFrom)
                .Include(i => i.DrySeasonSameAsRainySeasonWaterSource)
                .Include(i => i.DrySeasonWaterSource)
                .Include(i => i.DrySeasonWaterSourceTime)
                .Include(i => i.YearsDisplaced)
                .Include(i => i.ReturneeCountry)
                .Include(i => i.ReturneeState)
                .Include(i => i.ReturneeDistrict)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType)
                .Include(i => i.Relationship)
                .Include(i => i.Sex)
                .Include(i => i.KnowsDOB)
                .Include(i => i.KnowsMonthOfBirth)
                .Include(i => i.MonthOfBirth)
                .Include(i => i.AgricultureActivities)
                .ThenInclude(i => i.AgricultureActivity)
                .Include(i => i.IsFatherResident)
                .Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus)
                .Include(i => i.IsPregnant)
                .Include(i => i.MemberCanRead)
                .Include(i => i.HasAttendedSchool)
                .Include(i => i.IsAttendingSchool)
                .Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel)
                .Include(i => i.IsMalnutritioned)
                .Include(i => i.HasReceivedTreatment)
                .Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness)
                .Include(i => i.HasHealthInsurance)
                .Include(i => i.HasWorkedInMonth)
                .Include(i => i.NominatedAsAlternateHHHead)
                .Include(i => i.MonthMainActivity)
                .Include(i => i.Father)
                .Include(i => i.Mother)
                .Include(i => i.MonthOfBirth)
                .Include(i => i.Sector)
                .Include(i => i.AgriculturalActivityType)
                .Include(i => i.WorkedInOwnHouseholdFarming)
                .Include(i => i.MemberDisabilities)
                .ThenInclude(x => x.DisabilityType)
                .Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.Id).OrderBy(i => i.SerialNumber).ToListAsync();

            vm.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.MonthsAway = await _context.HouseholdMonthsAway
                .Include(i => i.Month)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

           

              vm.Service = await _context.HouseholdServices
             .Include(i => i.PrimarySchoolNearby)
             .Include(i => i.PrimarySchoolWalkingTime)
             .Include(i => i.QuranicSchoolNearBy)
             .Include(i => i.HealthFacilityTravelTime)
             .Include(i => i.ClinicFrequency)
             .OrderByDescending(i => i.Id)
             .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.StatusId ??= vm.Household?.StatusId;
            vm.WelfareScore = vm.Household.WelfareScore;

            var statusCodes = new List<string> { "A", "R" };
            if (vm.Household.Status.Description.Equals("Duplicate"))
            {
                statusCodes = new List<string> { "R", "V" };
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(vm);
        }


        public async Task<IActionResult> MemberFingerPrints(int id)
        {

            var membersFingerprints = await _context.HouseholdMemberFingerPrints
                .Include(i => i.FingerType)
                .Where(i => i.HouseholdMemberId == id).ToListAsync();

            var vm = new MemberListViewModel
            {
                HouseholdMemberFingerPrints = membersFingerprints
            };

            return View(vm);
        }


        [Permission("FIRM HOUSEHOLDS APPROVALS:DOWNLOAD")]
        public async Task<IActionResult> Download(HouseholdDetailViewModel vm)
        {

            vm.Household = await _context.Households
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.District)
               .Include(r => r.Status)
               .Include(r => r.RegistrationPlan)
               .Include(r => r.IdentityType)
               .Include(r => r.IsApplicantHead)
               .Include(x => x.Enumerator)
               .Include(x => x.Supervisor)
               .Include(x => x.SurveyConsented)
               .Include(r => r.District.Region.State)
               .Include(r => r.Community)
               .SingleAsync(i => i.Id == vm.Id);

            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
                .Include(i => i.IsToiletFacilitySharedOther)
                .Include(i => i.RoofMaterial).Include(i => i.FloorMaterial)
                .Include(i => i.AnyMemberFish).Include(i => i.HouseHoldRaiseLivestock)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.HealthFacilityTravelTime)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.MonthsAway = await _context.HouseholdMonthsAway
                .Include(i => i.Month)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();


            vm.MonthsAway = await _context.HouseholdMonthsAway.Where(i => i.HouseholdId == vm.Id)
                .Include(i => i.Month).ToListAsync();
            if (await _context.HWSScores.AnyAsync(i => i.HouseholdId == vm.Id))
            {
                var score = await _context.HWSScores.Where(i => i.HouseholdId == vm.Id).SumAsync(i => i.Score);
                vm.WelfareScore = Math.Exp((double)score);
            }


            var html = await _viewRender.RenderViewToStringAsync("/Areas/Registration/Views/Households/DetailsDownload.cshtml", vm).ConfigureAwait(false);

            byte[] pdf = _pdfService.Convert(html);
            return File(pdf, "application/pdf", $"Household Details-{_fileService.SanitizeFileName(vm.Household.ApplicantFullName)}.pdf");


        }




        [Permission("FIRM HOUSEHOLDS APPROVALS:APPROVAL")]
        public async Task<IActionResult> Approval(HouseholdDetailViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var awaitingreviewstatus = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "HRS" && x.Code == "AR").FirstOrDefaultAsync();
                var approvedstatus = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "HRS" && x.Code == "A").FirstOrDefaultAsync();
                var regHousehold = await _context.Households.FirstOrDefaultAsync(i => i.Id == vm.Id);
                if (regHousehold == null)
                {
                    return NotFound();
                }

                if (vm.StatusId == approvedstatus.Id)
                {
                    //Await MOLSA Approvals
                    regHousehold.StatusId = awaitingreviewstatus.Id;
                    _genericService.Update(regHousehold);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    regHousehold.StatusId = vm.StatusId;
                    _genericService.Update(regHousehold);
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(nameof(Details), vm);
        }
    }
}
