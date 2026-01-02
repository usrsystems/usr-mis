using USR.ViewModels.Grievances;

namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class HouseholdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        public HouseholdsController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
            IMapper mapper, IRazorViewRenderer viewRender, IPdfService pdfService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _config = configuration;
        }

        [Route("registration/households")]
        [Permission("HOUSEHOLD APPROVALS:VIEW")]
        public async Task<IActionResult> Index(HouseholdsListViewModel vm, int? id)
        {
    
            if (id != null)
                vm.RegistrationPlanId = vm.Id;

            Expression<Func<Household, bool>> filter = x => true;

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

            vm.PageSize ??= 10;
            vm.Page ??= 1;
            var partnerId = User.GetPartnerId();
       
            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Open")
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name");

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States
                .Where(i => i.Id == userStateId || accessLevel.Equals("N"))
                .Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || !User.GetAccessLevelId().Equals("R"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || !User.GetAccessLevelId().Equals("D"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);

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
                filter = filter.And(i => i.SupervisorId == vm.SupervisorId);
            }

            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                       h.FirstName.ToLower().Contains(name)
                    || h.LastName.ToLower().Contains(name)
                    || h.OtherNames.ToLower().Contains(name));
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

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code))
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Enumerator).ThenInclude(r => r.Partner)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.DuplicateReason)
                .Include(r => r.District.Region.State)
                .Where(i => i.TypeId == 1 && i.Status.Code != "USRH" 
                && i.Status.Code != "Pending" 
                && i.Status.Code != "APR"
                && i.Status.Code != "RPR"
                && i.Status.Code != "SPR" 
                && i.Status.Code != "AER")
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);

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


        [Permission("FIELD DATA EXCHANGE:VIEW")]
        public async Task<IActionResult> Exchange(HouseholdsListViewModel vm, int? id)
        {

            var allowedStatuses = new[] { "SPR", "AER", "RPR" , "APR" };

            if (id != null)
            {
                vm.RegistrationPlanId = vm.Id;
            }

            Expression<Func<Household, bool>> filter = x => true;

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

            vm.PageSize ??= 10;
            vm.Page ??= 1;
            var partnerId = User.GetPartnerId();
            if (partnerId != null)
            {
                vm.PartnerId = partnerId;
            }

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);


            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Open")
                .ToListAsync(), "Id", "Name");
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States
                .Where(i => i.Id == userStateId || accessLevel.Equals("N"))
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.Role.Name == "Supervisor").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.Role.Name == "Enumerator").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            Expression<Func<Enumerator, bool>> enumeratorFilter = x => true;
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || !User.GetAccessLevelId().Equals("R"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                enumeratorFilter = enumeratorFilter.And(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || !User.GetAccessLevelId().Equals("D"))).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                enumeratorFilter = enumeratorFilter.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
            }
          

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(enumeratorFilter).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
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
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                        h.FirstName.ToLower().Contains(name)
                        || h.LastName.ToLower().Contains(name)
                        || h.OtherNames.ToLower().Contains(name)
                    );
                }
            }
            if (vm.StartDate != null)
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            if (vm.EndDate != null)
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && allowedStatuses.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            
            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Enumerator.Supervisor)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.District.Region.State)
                .Where(i => allowedStatuses.Contains(i.Status.Code))
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);
            return View(vm);
        }

        [Route("registration/households/exchangedetails/{id}")]
        [Permission("FIELD DATA EXCHANGE:VIEW")]
        public async Task<IActionResult> ExchangeDetails(HouseholdDetailViewModel vm)
        {
            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Status)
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

            var statusCodes = new List<string> { "A", "R", "V" };
            if (vm.Household.Status.Description.Equals("Duplicate"))
            {
                statusCodes = new List<string> { "R", "V" };
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View("Details", vm);
        }

        [Permission("FIELD DATA EXCHANGE:VIEW")]
        public async Task<IActionResult> ConsentAsync(int? Id)
        {
            var vm = new ConsentViewModel
            {
                Consent = await _context.SystemSettings.Where(i => i.key == "REGISTRATION.CONSENT").Select(i => i.Value).FirstOrDefaultAsync()
            };
            return View(vm);

        }

        [Permission("FIELD DATA EXCHANGE:VIEW")]
        public async Task<IActionResult> Create(bool? id, int? householdId)
        {
            if (id == null && householdId == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var enumerator = await _context.Enumerators.FirstOrDefaultAsync(i => i.UserId == User.GetUserId());
            ViewBag.HouseHoldId = householdId;
            if (enumerator == null)
            {
                TempData["Info"] = "Only enumerators are allowed to register households";
                return RedirectToAction("Index");
            }
            var registrationPeriodId = await _context.RegistrationPeriodCentres.Where(i => i.CentreId == enumerator.RegistrationCentreId).Select(i => i.PeriodId).FirstOrDefaultAsync();
            if (!await _context.RegistrationCentres.Where(i => i.Id == enumerator.RegistrationCentreId).Select(i => i.IsActive).FirstOrDefaultAsync())
            {
                TempData["Info"] = "Your Registration point is closed,you cannot register households in a closed registration point .";
                return RedirectToAction("Index");
            }
            if (!await _context.RegistrationPlans.Include(i => i.Status).AnyAsync(i => i.Id == registrationPeriodId && i.Status.Code.Equals("Open")))
            {
                TempData["Info"] = "The Registration plan is closed, you cannot register households for a closed registration plan.";
                return RedirectToAction("Index");
            }
            ViewData["Title"] = $"Applicant Data";
            var vm = new CreateHouseholdViewModel();

            if (householdId != null)
            {
                var household = await _context.Households.FindAsync(householdId);
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Household, CreateHouseholdViewModel>();
                }).CreateMapper().Map(household, vm);

                vm.CommunityId = household.CommunityId;
                var community = await _context.Communities.Include(i => i.District.Region).SingleAsync(i => i.Id == vm.CommunityId);
                vm.StateId = community.District.Region.StateId;
                vm.RegionId = community.District.RegionId;
                vm.DistrictId = community.DistrictId;

            }
            else
            {
                vm.StateId = User.GetStateId();
                vm.RegionId = User.GetUserRegionId();
                vm.DistrictId = User.GetDistrictId();
            }

            ViewData["StateId"] = new SelectList(await _context.States.ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == vm.DistrictId).ToListAsync(), "Id", "Name", vm.CommunityId);
            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Name }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["AlternatePhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.AlternatePhoneOwnershipId); ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHeadId);
            ViewData["IsApplicantHHMemberId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHHMemberId);
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description", vm.HasAlternatePhoneId);
            ViewData["ResideInCommunityId"] = new SelectList(boolean, "Id", "Description", vm.ResideInCommunityId);

            ViewData["CommunityResidenceDurationId"] = new SelectList(codes.Where(i => i.ParentCode == "CommunityResidenceDuration"), "Id", "Description", vm.CommunityResidenceDurationId);

            vm.Id = householdId;


            return View(vm);
        }
        [Permission("FIELD DATA EXCHANGE:VIEW")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateHouseholdViewModel vm, IFormFile file)
        {
            var hasError = false;
            if (await _context.Households.AnyAsync(i => i.PhoneNumber == vm.PhoneNumber))
            {
                TempData["Info"] = $"A household with the phone number {vm.PhoneNumber} already registered";
                hasError = true;
            }
            if (!string.IsNullOrEmpty(vm.IdentityNumber) && await _context.Households.AnyAsync(i => i.IdentityNumber == vm.IdentityNumber))
            {
                TempData["Info"] = $"A household with the Unique ID Number {vm.IdentityNumber} already registered";
                hasError = true;
            }
            if (ModelState.IsValid && !hasError)
            {
                var configuration = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<CreateHouseholdViewModel, Household>();
                    cfg.CreateMap<CreateHouseholdViewModel, HouseholdCharacteristic>();
                    cfg.CreateMap<CreateHouseholdViewModel, HouseholdService>();
                    cfg.CreateMap<CreateHouseholdViewModel, HouseholdMember>();
                });
                var mapper = configuration.CreateMapper();
                var household = mapper.Map<Household>(vm);

                var member = mapper.Map<HouseholdMember>(vm);


                var enumerator = await _context.Enumerators.FirstOrDefaultAsync(i => i.UserId == User.GetUserId());
                var registrationPeriodId = await _context.RegistrationPeriodCentres
                    .Where(i => i.CentreId == enumerator.RegistrationCentreId)
                    .Select(i => i.PeriodId)
                    .FirstOrDefaultAsync();
                household.Srn = _enumeratorService.GenerateSRN(household.DistrictId);
                household.TypeId = 1;
                household.CreatedById = User.GetUserId();
                household.EnumeratorId = enumerator.Id;
                household.CreatedOn = DateTime.UtcNow;
                household.SurveyDate = DateTime.UtcNow;
                household.StatusId = 173; // Pending
                try
                {
                    if (file is { Length: > 0 })
                    {
                        var fileName = $"{household.Srn}_{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                        var path = $"{_config.GetSection("DirectorySettings:ImagesUploadsFolder").Value}";
                        var stream = new FileStream(path + fileName, FileMode.Create);
                        await file.CopyToAsync(stream);
                        household.IdentificationPhoto = fileName;
                    }
                    if (vm.IsApplicantHHMemberId == 5)
                    { // No
                        household.IsApplicantHeadId = 5;
                    }
                    await _genericService.AddAsync(household);
                    if (vm.IsApplicantHHMemberId == 5)
                    {// Yes
                     //// Register Applicant
                        member.Id = 0;
                        member.HouseholdId = household.Id;
                        member.SerialNumber = household.Srn + "/1";
                        if (vm.IsApplicantHeadId == 5) // yes
                            member.RelationshipId = 9;
                        await _genericService.AddAsync(member);

                        household.ApplicantId = member.Id;
                    }
                    await _context.SaveChangesAsync();


                    TempData["Message"] = "household data saved successfully";

                    return RedirectToAction(nameof(Roster), new { household.Id });
                }
                catch (DbUpdateException ex)
                {
                    var parameterList = new
                    {
                        _id = household.Id
                    };
                    var rs = await _genericService.QueryAsync<int>("DeleteHousehold", parameterList);

                    TempData["Error"] = "Crud Error" + ex.InnerException.ToString();
                }
                catch (Exception ex)
                {
                    var parameterList = new
                    {
                        _id = household.Id
                    };
                    var rs = await _genericService.QueryAsync<int>("DeleteHousehold", parameterList);

                    TempData["Error"] = ex.ToString();
                }
            }
            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["AlternatePhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.AlternatePhoneOwnershipId);
            ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHeadId);
            ViewData["IsApplicantHHMemberId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHHMemberId);
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description", vm.HasAlternatePhoneId);
            ViewData["ResideInCommunityId"] = new SelectList(boolean, "Id", "Description", vm.ResideInCommunityId);
            ViewData["CommunityResidenceDurationId"] = new SelectList(codes.Where(i => i.ParentCode == "CommunityResidenceDuration"), "Id", "Description", vm.CommunityResidenceDurationId);

            vm.StateId = User.GetStateId();
            vm.RegionId = User.GetUserRegionId();
            vm.DistrictId = User.GetDistrictId();
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.Id == User.GetDistrictId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == User.GetDistrictId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);


            return View(vm);


        }

        private async Task<CreateHouseholdDataViewModel> CreateHouseHoldViewData()
        {
            var vm = new CreateHouseholdDataViewModel
            {
                LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync(),
                DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync()
            };
            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();


            ViewData["HouseTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseTypes"), "Id", "Description", vm.HouseTypeId);
            ViewData["HouseOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseOwnership"), "Id", "Description", vm.HouseOwnershipId);
            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsIdpHouseholdId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description", vm.IsNonIdpLivingAroundCampId);
            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Description", vm.IsHouseholdReturneeId);

            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);
            ViewData["WaterSourceId"] = new SelectList(codes.Where(i => i.ParentCode == "WaterSource"), "Id", "Description", vm.WaterSourceId);
            ViewData["ElectricitySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "Electricity source"), "Id", "Description", vm.ElectricitySourceId);
            ViewData["MonthsAway"] = new SelectList(codes.Where(i => i.ParentCode == "Months"), "Id", "Description", vm.MonthsAway);

            ViewData["EnergySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "CES"), "Id", "Description", vm.EnergySourceId);

            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description", vm.HasToiletFacilityId);
            ViewData["ToiletId"] = new SelectList(codes.Where(i => i.ParentCode == "Toilet Type"), "Id", "Description", vm.ToiletId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description", vm.HasLandAccessId);

            ViewData["IsToiletFacilitySharedOtherId"] = new SelectList(boolean, "Id", "Description", vm.IsToiletFacilitySharedOtherId);

            ViewData["FloorMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "FloorMaterial"), "Id", "Description", vm.FloorMaterialId);
            ViewData["RoofMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "RoofMaterial"), "Id", "Description", vm.RoofMaterialId);

            // SourcesOfIncomeIds
            ViewData["SourcesOfIncomeIds"] = new SelectList(codes.Where(i => i.ParentCode == "Sources of income").ToList(), "Id", "Description", vm.SourcesOfIncomeIds);
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description", vm.AnyMemberFishId);
            ViewData["HeadOnLivestockMonthsAway"] = new SelectList(Enumerable.Range(0, 13).ToList<int>(), vm.HeadOnLivestockMonthsAway);


            ViewData["LandOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "Land tenure status"), "Id", "Description", vm.LandOwnershipId);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["NonAgriculturalLandUnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.NonAgriculturalLandUnitOfMeasureId);
            ViewData["HasNonAgriculturalLandId"] = new SelectList(boolean, "Id", "Description", vm.HasNonAgriculturalLandId);
            ViewData["HouseHoldRaiseLivestockId"] = new SelectList(boolean, "Id", "Description", vm.HouseHoldRaiseLivestockId);

            ViewData["HasRealEstateId"] = new SelectList(boolean, "Id", "Description", vm.HasRealEstateId);
            ViewData["PrimarySchoolNearbyId"] = new SelectList(boolean, "Id", "Description", vm.PrimarySchoolNearbyId);
            ViewData["QuranicSchoolNearById"] = new SelectList(boolean, "Id", "Description", vm.QuranicSchoolNearById);
            ViewData["HealthFacilityTravelTimeId"] = new SelectList(codes.Where(i => i.ParentCode == "Health Facility Travel Time"), "Id", "Description", vm.HealthFacilityTravelTimeId);

            ViewData["ClinicFrequencyId"] = new SelectList(codes.Where(i => i.ParentCode == "Village Clinic Visit Frequency"), "Id", "Description", vm.ClinicFrequencyId);
            return vm;
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = new UpdateHouseholdViewModel { Id = id };
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Household, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdCharacteristic, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdService, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdMember, UpdateHouseholdViewModel>();
            });

            var household = await _context.Households.FindAsync(vm.Id);

            var district = await _context.Districts.Include(i => i.Region).SingleAsync(i => i.Id == household.DistrictId);
            vm.RegionId = district.RegionId;
            vm.StateId = district.Region.StateId;

            vm.DistrictId = district.Id;
            vm.CommunityId = household.CommunityId;

            vm.LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync();
            vm.DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync();

            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["AlternatePhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", household.AlternatePhoneOwnershipId);

            ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", household.IsApplicantHeadId);

            ViewData["IsApplicantHHMemberId"] = new SelectList(boolean, "Id", "Description", household.IsApplicantHHMemberId);
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description", household.HasAlternatePhoneId);

            ViewData["ResideInCommunityId"] = new SelectList(boolean, "Id", "Description", household.ResideInCommunityId);

            ViewData["CommunityResidenceDurationId"] = new SelectList(codes.Where(i => i.ParentCode == "CommunityResidenceDuration"), "Id", "Description", household.CommunityResidenceDurationId);



            vm.StateId = User.GetStateId();
            vm.RegionId = User.GetUserRegionId();
            vm.DistrictId = User.GetDistrictId();
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.Id == User.GetDistrictId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == User.GetDistrictId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);


            vm.Id = id;

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CreateHouseholdViewModel vm, IFormFile file)
        {
            var hasError = false;
            if (await _context.Households.AnyAsync(i => i.PhoneNumber == vm.PhoneNumber && i.Srn != vm.Srn))
            {
                TempData["Info"] = $"A household with the phone number {vm.PhoneNumber} already registered";
                hasError = true;
            }
            if (!string.IsNullOrEmpty(vm.IdentityNumber) && await _context.Households.AnyAsync(i => i.IdentityNumber == vm.IdentityNumber && i.Srn != vm.Srn))
            {
                TempData["Info"] = $"A household with the Unique ID {vm.IdentityNumber} already registered";
                hasError = true;
            }
            if (ModelState.IsValid && !hasError)
            {

                TempData["Message"] = "Household data updated successfully";


                var configuration = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<CreateHouseholdViewModel, Household>();
                    cfg.CreateMap<CreateHouseholdViewModel, HouseholdMember>();
                });
                var mapper = configuration.CreateMapper();
                var household = await _context.Households.FindAsync(vm.Id);

                configuration.CreateMapper().Map(vm, household);

                household.ModifiedById = User.GetUserId();
                household.ModifiedOn = DateTime.UtcNow;
                household.StatusId = 173; // Pending

                if (file is { Length: > 0 })
                {
                    var fileName = $"{household.Srn}_{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                    var path = $"{_config.GetSection("DirectorySettings:ImagesUploadsFolder").Value}";
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                    household.IdentificationPhoto = fileName;
                }

                await _genericService.UpdateAsync(household);


                // Update Applicant
                if (vm.ApplicantId != null)
                {
                    var applicant = await _context.HouseholdMembers.FindAsync(vm.ApplicantId);
                    household.ApplicantId = applicant.Id;
                    applicant.FirstName = vm.FirstName;
                    applicant.MiddleName = vm.MiddleName;
                    applicant.LastName = vm.LastName;
                    applicant.OtherNames = vm.OtherNames;
                    applicant.IdentityNumber = vm.IdentityNumber;
                    applicant.IdentityTypeId = vm.IdentityTypeId;
                    await _genericService.UpdateAsync(applicant);
                }
                else if (vm.IsApplicantHHMemberId == 5)
                {// Yes
                 //// Register Applicant
                    var member = mapper.Map<HouseholdMember>(vm);
                    member.Id = 0;
                    member.HouseholdId = household.Id;
                    member.SerialNumber = household.Srn + "/1";
                    if (vm.IsApplicantHeadId == 5) // yes
                        member.RelationshipId = 9;
                    await _genericService.AddAsync(member);

                    household.ApplicantId = member.Id;
                }


                TempData["Message"] = "household data updated successfully";
                await _genericService.UpdateAsync(household);

                return RedirectToAction(nameof(Roster), new { household.Id });
            }

            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["AlternatePhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.AlternatePhoneOwnershipId); ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHeadId);
            ViewData["IsApplicantHHMemberId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHHMemberId);
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description", vm.HasAlternatePhoneId);
            ViewData["ResideInCommunityId"] = new SelectList(boolean, "Id", "Description", vm.ResideInCommunityId);
            ViewData["CommunityResidenceDurationId"] = new SelectList(codes.Where(i => i.ParentCode == "CommunityResidenceDuration"), "Id", "Description", vm.CommunityResidenceDurationId);



            return View(nameof(Create), vm);


        }
        public async Task<IActionResult> Roster(int id)
        {

            ViewBag.HouseHoldId = id;
            var members = await _context.HouseholdMembers
                .Include(i => i.Sex)
                .Where(i => i.HouseholdId == id).OrderBy(i => i.SerialNumber).ToListAsync();
            ViewBag.StatusId = await _context.Households.Where(i => i.Id == id).Select(i => i.StatusId).FirstOrDefaultAsync();

            var vm = new MemberListViewModel
            {
                Members = members,
                MembersCount = await _context.Households.Where(i => i.Id == id).Select(i => i.MembersCount).FirstOrDefaultAsync(),
                CurrentMembers = members.Count(),

            };
            return View(vm);
        }
        public async Task<IActionResult> AddRoosterMember(int houseHoldId, int? id)
        {
            var vm = new CreateRoosterMemberViewModel { IsApplicant = false, HouseholdId = houseHoldId };
            if (id != null)
            {
                var member = await _context.HouseholdMembers.FindAsync(id);
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<HouseholdMember, CreateRoosterMemberViewModel>();
                }).CreateMapper().Map(member, vm);
                vm.IsApplicant = await _context.Households.AnyAsync(i => i.ApplicantId == id);
                vm.Id = id;
            }
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRoosterMember(CreateRoosterMemberViewModel vm)
        {
            bool hasError = false;


            if (ModelState.IsValid && !hasError)
            {
                var srn = await _context.Households.Where(i => i.Id == vm.HouseholdId).Select(i => i.Srn).FirstOrDefaultAsync();
                if (vm.Id == null)// New Member
                {
                    var member = new HouseholdMember();
                    new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<CreateRoosterMemberViewModel, HouseholdMember>();
                    }).CreateMapper().Map(vm, member);
                    member.SerialNumber = srn + "/" + (await _context.HouseholdMembers.CountAsync(i => i.HouseholdId == vm.HouseholdId) + 1);
                    await _genericService.AddAsync(member);
                }
                else //Updating
                {

                    var member = await _context.HouseholdMembers.FindAsync(vm.Id);
                    new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<CreateRoosterMemberViewModel, HouseholdMember>();
                    }).CreateMapper().Map(vm, member);
                    await _genericService.UpdateAsync(member);
                }

                TempData["Message"] = "Household member saved successfully";
                return RedirectToAction(nameof(Roster), new { id = vm.HouseholdId });
            }

            return View(vm);
        }


        public async Task<IActionResult> Members(int id)
        {

            ViewBag.HouseHoldId = id;
            var members = await _context.HouseholdMembers
                .Include(i => i.Sex)
                .Include(i => i.MaritalStatus)
                .Include(i => i.Relationship)
                .Include(i => i.KnowsDOB)
                .Include(i => i.KnowsMonthOfBirth)
                .Include(i => i.MonthOfBirth)
                .Where(i => i.HouseholdId == id).OrderBy(i => i.SerialNumber).ToListAsync();
            ViewBag.StatusId = await _context.Households.Where(i => i.Id == id).Select(i => i.StatusId).FirstOrDefaultAsync();

            var vm = new MemberListViewModel
            {
                Members = members
            };
            return View(vm);
        }



        [Permission("HOUSEHOLDS:ENTRY")]
        public async Task<IActionResult> HouseholdData(int id)
        {
            ViewBag.HouseHoldId = id;
            ViewBag.StatusId = await _context.Households.Where(i => i.Id == id).Select(i => i.StatusId).SingleOrDefaultAsync();
            var enumerator = await _context.Enumerators.FirstOrDefaultAsync(i => i.UserId == User.GetUserId());

            if (enumerator == null)
            {
                TempData["Info"] = "Only enumerators are allowed to register households";
                return RedirectToAction("Index");
            }
            var registrationPeriodId = await _context.RegistrationPeriodCentres
                .Where(i => i.CentreId == enumerator.RegistrationCentreId).Select(i => i.PeriodId).SingleOrDefaultAsync();
            if (!await _context.RegistrationCentres.Where(e => e.Id == enumerator.RegistrationCentreId).Select(e => e.IsActive).FirstOrDefaultAsync())
            {
                TempData["Info"] = "Your Registration point is closed,you cannot register households in a closed registration point .";
                return RedirectToAction("Index");
            }
            if (!await _context.RegistrationPlans.Include(i => i.Status).Where(i => i.Id == registrationPeriodId && i.Status.Code.Equals("Open")).AnyAsync())
            {
                TempData["Info"] = "The Registration plan is closed, you cannot register households for a closed registration plan.";
                return RedirectToAction("Index");
            }
            ViewData["Title"] = $"Household Data";
            var characteristics = await _context.HouseholdCharacteristics.FindAsync(id);
            var vm = new CreateHouseholdDataViewModel();

            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<HouseholdCharacteristic, CreateHouseholdDataViewModel>();
                cfg.CreateMap<HouseholdService, CreateHouseholdDataViewModel>();
            });

            var service = await _context.HouseholdServices.SingleOrDefaultAsync(i => i.HouseholdId == id);
            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<HouseholdService, CreateHouseholdDataViewModel>();
            }).CreateMapper().Map(service, vm);

            vm.SourcesOfIncomeIds = await _context.HouseholdIncomes.Where(i => i.HouseholdId == id)
                .Select(i => i.IncomeTypeId).ToListAsync();
            vm.MonthsAway = await _context.HouseholdMonthsAway.Where(i => i.HouseholdId == id)
                .Select(i => i.MonthId).ToListAsync();


            configuration.CreateMapper().Map(characteristics, vm);
            configuration.CreateMapper().Map(service, vm);

            vm.LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync();
            vm.DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync();

            vm.Assets = await _context.HouseholdAssets.Where(i => i.HouseholdId == id).ToListAsync();


            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();

            ViewData["MainIncomeSourceId"] = new SelectList(codes.Where(i => vm.SourcesOfIncomeIds.Contains(i.Id)), "Id", "Description", vm.MainIncomeSourceId);
            ViewData["HouseTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseTypes"), "Id", "Description", vm.HouseTypeId);
            ViewData["HouseOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseOwnership"), "Id", "Description", vm.HouseOwnershipId);
            ViewData["IsNomadHouseholdId"] = new SelectList(boolean, "Id", "Description");

            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsIdpHouseholdId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description", vm.IsNonIdpLivingAroundCampId);

            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Description", vm.IsHouseholdReturneeId);
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);

            ViewData["WaterSourceId"] = new SelectList(codes.Where(i => i.ParentCode == "WaterSource"), "Id", "Description", vm.WaterSourceId);
            ViewData["ElectricitySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "Electricity source"), "Id", "Description", vm.ElectricitySourceId);
            ViewData["MonthsAway"] = new SelectList(codes.Where(i => i.ParentCode == "Months"), "Id", "Description", vm.MonthsAway);
            ViewData["EnergySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "CES"), "Id", "Description", vm.EnergySourceId);

            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description", vm.HasToiletFacilityId);
            ViewData["ToiletId"] = new SelectList(codes.Where(i => i.ParentCode == "Toilet Type"), "Id", "Description", vm.ToiletId);

            ViewData["IsToiletFacilitySharedOtherId"] = new SelectList(boolean, "Id", "Description", vm.IsToiletFacilitySharedOtherId);

            ViewData["FloorMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "FloorMaterial"), "Id", "Description", vm.FloorMaterialId);
            ViewData["RoofMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "RoofMaterial"), "Id", "Description", vm.RoofMaterialId);

            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description", vm.HasLandAccessId);

            // SourcesOfIncomeIds
            var income = codes.Where(i => i.ParentCode == "Sources of income");
            ViewData["SourcesOfIncomeIds"] = new SelectList(income, "Id", "Description", vm.SourcesOfIncomeIds);

            ViewData["HeadOnLivestockMonthsAway"] = new SelectList(Enumerable.Range(0, 13).ToList<int>(), vm.HeadOnLivestockMonthsAway);
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description", vm.AnyMemberFishId);
            ViewData["HouseHoldRaiseLivestockId"] = new SelectList(boolean, "Id", "Description", vm.HouseHoldRaiseLivestockId);

            ViewData["SourcesOfIncomeId"] = new SelectList(income, "Id", "Description", vm.SourcesOfIncomeId);
            ViewData["LandOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "Land tenure status"), "Id", "Description", vm.LandOwnershipId);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["NonAgriculturalLandUnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.NonAgriculturalLandUnitOfMeasureId);
            ViewData["HasNonAgriculturalLandId"] = new SelectList(boolean, "Id", "Description", vm.HasNonAgriculturalLandId);
            ViewData["HasRealEstateId"] = new SelectList(boolean, "Id", "Description", vm.HasRealEstateId);
            ViewData["PrimarySchoolNearbyId"] = new SelectList(boolean, "Id", "Description", vm.PrimarySchoolNearbyId);
            ViewData["QuranicSchoolNearById"] = new SelectList(boolean, "Id", "Description", vm.QuranicSchoolNearById);
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);
            ViewData["IsRefugeeId"] = new SelectList(boolean, "Id", "Description", vm.IsRefugeeId);

            ViewData["HealthFacilityTravelTimeId"] = new SelectList(codes.Where(i => i.ParentCode == "Health Facility Travel Time"), "Id", "Description", vm.HealthFacilityTravelTimeId);
            ViewData["IdpCampId"] = new SelectList(codes.Where(i => i.ParentCode == "IdpCamps"), "Id", "Description", vm.IdpCampId);
            ViewData["ReturneeFromId"] = new SelectList(codes.Where(i => i.ParentCode == "ReturneeFrom"), "Id", "Description", vm.ReturneeFromId);
            ViewData["ReturneeCountryId"] = new SelectList(codes.Where(i => i.ParentCode == "ReturneeCountry"), "Id", "Description", vm.ReturneeCountryId);
            ViewData["WaterSourceTimeId"] = new SelectList(codes.Where(i => i.ParentCode == "WaterSourceTime"), "Id", "Description", vm.WaterSourceTimeId);


            ViewData["RefugeeCountryId"] = new SelectList(codes.Where(i => i.ParentCode == "RefugeeCountry"), "Id", "Description", vm.RefugeeCountryId);


            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["OriginStateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.OriginStateId);

            ViewData["ReturneeStateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.ReturneeStateId);


            ViewData["ClinicFrequencyId"] = new SelectList(codes.Where(i => i.ParentCode == "Village Clinic Visit Frequency"), "Id", "Description", vm.ClinicFrequencyId);


            return View(vm);
        }
        [Permission("HOUSEHOLDS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HouseholdData(CreateHouseholdDataViewModel vm, IFormFile file)
        {
            var hasError = false;

            if (ModelState.IsValid && !hasError)
            {
                var configuration = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<CreateHouseholdDataViewModel, Household>();
                    cfg.CreateMap<CreateHouseholdDataViewModel, HouseholdCharacteristic>();
                    cfg.CreateMap<CreateHouseholdDataViewModel, HouseholdMember>();
                });
                var mapper = configuration.CreateMapper();

                var householdCharacteristic = mapper.Map<HouseholdCharacteristic>(vm);

                var householdId = (int)vm.Id;

                try
                {

                    householdCharacteristic.HouseholdId = householdId;
                    householdCharacteristic.ChangeLivingArrangementId = vm.ChangeLivingArrangementId;
                    if (vm.IsNomadHouseholdId == 0)
                        householdCharacteristic.IsNomadHouseholdId = 6;

                    if (vm.IsNonIdpLivingAroundCampId == 0)
                        householdCharacteristic.IsNonIdpLivingAroundCampId = 6;

                    //householdCharacteristic.IsNomadHouseholdId = vm.IsNomadHouseholdId;
                    await _genericService.UpdateAsync(householdCharacteristic);

                    // Services
                    var householdService = await _context.HouseholdServices.FirstOrDefaultAsync(i => i.HouseholdId == householdId);
                    householdService ??= new HouseholdService();
                    var serviceId = householdService.Id;
                    new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<CreateHouseholdDataViewModel, HouseholdService>();
                    }).CreateMapper().Map(vm, householdService);
                    householdService.HouseholdId = householdId;
                    householdService.Id = serviceId;
                    await _genericService.AddAsync(householdService);

                    // Assets
                    await _context.HouseholdAssets.Where(i => i.HouseholdId == householdId).ExecuteDeleteAsync();
                    vm.Assets.ToList().ForEach(i => i.HouseholdId = householdId);
                    await _context.AddRangeAsync(vm.Assets);

                    // Income
                    await _context.HouseholdIncomes.Where(i => i.HouseholdId == householdId).ExecuteDeleteAsync();
                    var income = new List<HouseholdIncome>();
                    foreach (var item in vm.SourcesOfIncomeIds)
                    {
                        income.Add(new HouseholdIncome
                        {
                            HouseholdId = householdId,
                            IncomeTypeId = item
                        });
                    }
                    await _context.AddRangeAsync(income);

                    await _context.HouseholdMonthsAway.Where(i => i.HouseholdId == householdId).ExecuteDeleteAsync();

                    var monthsAway = new List<HouseholdMonthAway>();
                    if (vm.ChangeLivingArrangementId == 5)
                    {
                        foreach (var item in vm.MonthsAway)
                        {
                            monthsAway.Add(new HouseholdMonthAway
                            {
                                HouseholdId = householdId,
                                MonthId = item
                            });
                        }
                    }
                    await _context.AddRangeAsync(monthsAway);

                    TempData["Message"] = "household data saved successfully";
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "household data saved successfully";



                    return RedirectToAction(nameof(Complete), new { id = householdId });
                }
                catch (DbUpdateException ex)
                {
                    //var parameterList = new
                    //{
                    //    _id = householdId
                    //};
                    //var rs =await  _genericService.QueryAsync<int>("delete_household", parameterList);

                    TempData["Error"] = "Crud Error" + ex.InnerException.ToString();
                }
                catch (Exception ex)
                {
                    //var parameterList = new
                    //{
                    //    _id = householdId
                    //};
                    //var rs =await  _genericService.QueryAsync<int>("delete_household", parameterList);

                    TempData["Error"] = ex.ToString();
                }
            }

            vm.LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync();
            vm.DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync();

            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();

            ViewData["HouseTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseTypes"), "Id", "Description", vm.HouseTypeId);
            ViewData["HouseOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseOwnership"), "Id", "Description", vm.HouseOwnershipId);
            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsIdpHouseholdId);
            ViewData["IsNomadHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsNomadHouseholdId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description", vm.IsNonIdpLivingAroundCampId);
            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Description", vm.IsHouseholdReturneeId);

            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);
            ViewData["WaterSourceId"] = new SelectList(codes.Where(i => i.ParentCode == "WaterSource"), "Id", "Description", vm.WaterSourceId);
            ViewData["ElectricitySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "Electricity source"), "Id", "Description", vm.ElectricitySourceId);
            ViewData["MonthsAway"] = new SelectList(codes.Where(i => i.ParentCode == "Months"), "Id", "Description", vm.MonthsAway);

            ViewData["EnergySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "CES"), "Id", "Description", vm.EnergySourceId);

            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description", vm.HasToiletFacilityId);
            ViewData["ToiletId"] = new SelectList(codes.Where(i => i.ParentCode == "Toilet Type"), "Id", "Description", vm.ToiletId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description", vm.HasLandAccessId);

            ViewData["IsToiletFacilitySharedOtherId"] = new SelectList(boolean, "Id", "Description", vm.IsToiletFacilitySharedOtherId);

            ViewData["FloorMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "FloorMaterial"), "Id", "Description", vm.FloorMaterialId);
            ViewData["RoofMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "RoofMaterial"), "Id", "Description", vm.RoofMaterialId);

            // SourcesOfIncomeIds
            ViewData["SourcesOfIncomeIds"] = new SelectList(codes.Where(i => i.ParentCode == "Sources of income").ToList(), "Id", "Description", vm.SourcesOfIncomeIds);
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description", vm.AnyMemberFishId);
            ViewData["HeadOnLivestockMonthsAway"] = new SelectList(Enumerable.Range(0, 13).ToList<int>(), vm.HeadOnLivestockMonthsAway);


            ViewData["LandOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "Land tenure status"), "Id", "Description", vm.LandOwnershipId);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["NonAgriculturalLandUnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.NonAgriculturalLandUnitOfMeasureId);
            ViewData["HasNonAgriculturalLandId"] = new SelectList(boolean, "Id", "Description", vm.HasNonAgriculturalLandId);
            ViewData["HouseHoldRaiseLivestockId"] = new SelectList(boolean, "Id", "Description", vm.HouseHoldRaiseLivestockId);

            ViewData["HasRealEstateId"] = new SelectList(boolean, "Id", "Description", vm.HasRealEstateId);
            ViewData["PrimarySchoolNearbyId"] = new SelectList(boolean, "Id", "Description", vm.PrimarySchoolNearbyId);
            ViewData["QuranicSchoolNearById"] = new SelectList(boolean, "Id", "Description", vm.QuranicSchoolNearById);
            ViewData["HealthFacilityTravelTimeId"] = new SelectList(codes.Where(i => i.ParentCode == "Health Facility Travel Time"), "Id", "Description", vm.HealthFacilityTravelTimeId);

            ViewData["ClinicFrequencyId"] = new SelectList(codes.Where(i => i.ParentCode == "Village Clinic Visit Frequency"), "Id", "Description", vm.ClinicFrequencyId);
            return View(vm);


        }


        public async Task<IActionResult> HouseholdDataEdit(int id)
        {
            var vm = new UpdateHouseholdViewModel { Id = id };
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Household, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdCharacteristic, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdService, UpdateHouseholdViewModel>();
                cfg.CreateMap<HouseholdMember, UpdateHouseholdViewModel>();
            });
            var household = await _context.Households.FindAsync(vm.Id);
            var characteristics = await _context.HouseholdCharacteristics.SingleAsync(i => i.HouseholdId == vm.Id);
            var services = await _context.HouseholdServices.SingleAsync(i => i.HouseholdId == vm.Id);
            var district = await _context.Districts.Include(i => i.Region).SingleAsync(i => i.Id == household.DistrictId);
            vm.RegionId = district.RegionId;
            vm.StateId = district.Region.StateId;

            vm.DistrictId = district.Id;
            vm.CommunityId = household.CommunityId;
            vm.SourcesOfIncomeIds = await _context.HouseholdIncomes.Where(i => i.HouseholdId == vm.Id)
            .Select(i => i.IncomeTypeId).ToListAsync();

            vm.MonthsAway = await _context.HouseholdMonthsAway
                .Where(i => i.HouseholdId == vm.Id).Select(i => i.MonthId).ToListAsync();

            vm.ChangeLivingArrangementId = characteristics.ChangeLivingArrangementId ?? null;

            vm.Assets = await _context.HouseholdAssets.Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.AnyMemberFishId = characteristics.AnyMemberFishId;
            vm.HeadOnLivestockMonthsAway = characteristics.HeadOnLivestockMonthsAway;
            //vm.ToiletFacilityShared = characteristics.ToiletFacilitySharedBy;
            vm.HouseHoldRaiseLivestockId = characteristics.HouseHoldRaiseLivestockId;
            configuration.CreateMapper().Map(household, vm);
            configuration.CreateMapper().Map(characteristics, vm);
            configuration.CreateMapper().Map(services, vm);



            vm.LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync();
            vm.DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync();

            var boolean = _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA");
            var codes = await _context.SystemCodeDetailView.ToListAsync();
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHeadId);
            ViewData["StateId"] = new SelectList(await _context.States.ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.Id == User.GetDistrictId()).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == vm.DistrictId).ToListAsync(), "Id", "Name", vm.CommunityId);

            ViewData["HouseTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseTypes"), "Id", "Description", vm.HouseTypeId);
            ViewData["HouseOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "HouseOwnership"), "Id", "Description", vm.HouseOwnershipId);
            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsIdpHouseholdId);
            ViewData["IsNomadHouseholdId"] = new SelectList(boolean, "Id", "Description", vm.IsNomadHouseholdId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description", vm.IsNonIdpLivingAroundCampId);
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);

            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Description", vm.IsHouseholdReturneeId);
            ViewData["WaterSourceId"] = new SelectList(codes.Where(i => i.ParentCode == "WaterSource"), "Id", "Description", vm.WaterSourceId);
            ViewData["ElectricitySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "Electricity source"), "Id", "Description", vm.ElectricitySourceId);
            ViewData["MonthsAway"] = new SelectList(codes.Where(i => i.ParentCode == "Months"), "Id", "Description", vm.MonthsAway);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["NonAgriculturalLandUnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.NonAgriculturalLandUnitOfMeasureId);

            ViewData["EnergySourceId"] = new SelectList(codes.Where(i => i.ParentCode == "CES"), "Id", "Description", vm.EnergySourceId);

            ViewData["IsToiletFacilitySharedOtherId"] = new SelectList(boolean, "Id", "Description", vm.IsToiletFacilitySharedOtherId);

            ViewData["FloorMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "FloorMaterial"), "Id", "Description", vm.FloorMaterialId);
            ViewData["RoofMaterialId"] = new SelectList(codes.Where(i => i.ParentCode == "RoofMaterial"), "Id", "Description", vm.RoofMaterialId);

            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description", vm.HasToiletFacilityId);
            ViewData["ToiletId"] = new SelectList(codes.Where(i => i.ParentCode == "Toilet Type"), "Id", "Description", vm.ToiletId);
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description", vm.IsLivingInIdpCampId);
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description", vm.HasLandAccessId);

            // SourcesOfIncomeIds
            var income = codes.Where(i => i.ParentCode == "Sources of income").ToList();
            ViewData["SourcesOfIncomeIds"] = new SelectList(income, "Id", "Description", vm.SourcesOfIncomeIds);

            ViewData["HeadOnLivestockMonthsAway"] = new SelectList(Enumerable.Range(0, 13).ToList<int>(), vm.HeadOnLivestockMonthsAway);
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description", vm.AnyMemberFishId);
            ViewData["HouseHoldRaiseLivestockId"] = new SelectList(boolean, "Id", "Description", vm.HouseHoldRaiseLivestockId);

            ViewData["SourcesOfIncomeId"] = new SelectList(income, "Id", "Description", vm.SourcesOfIncomeId);
            ViewData["LandOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "Land tenure status"), "Id", "Description", vm.LandOwnershipId);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["NonAgriculturalLandUnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.NonAgriculturalLandUnitOfMeasureId);
            ViewData["HasNonAgriculturalLandId"] = new SelectList(boolean, "Id", "Description", vm.HasNonAgriculturalLandId);
            ViewData["HasRealEstateId"] = new SelectList(boolean, "Id", "Description", vm.HasRealEstateId);
            ViewData["PrimarySchoolNearbyId"] = new SelectList(boolean, "Id", "Description", vm.PrimarySchoolNearbyId);
            ViewData["QuranicSchoolNearById"] = new SelectList(boolean, "Id", "Description", vm.QuranicSchoolNearById);
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", vm.ChangeLivingArrangementId);
            ViewData["HealthFacilityTravelTimeId"] = new SelectList(codes.Where(i => i.ParentCode == "Health Facility Travel Time"), "Id", "Description", vm.HealthFacilityTravelTimeId);
            ViewData["UnitOfMeasureId"] = new SelectList(codes.Where(i => i.ParentCode == "UnitOfMeasure"), "Id", "Description", vm.UnitOfMeasureId);
            ViewData["ClinicFrequencyId"] = new SelectList(codes.Where(i => i.ParentCode == "Village Clinic Visit Frequency"), "Id", "Description", vm.ClinicFrequencyId);
            vm.Id = id;

            return View(vm);
        }

        public async Task<IActionResult> Complete(int id)
        {
            ViewBag.HouseHoldId = id;

            HouseholdDetailViewModel vm = new HouseholdDetailViewModel { Id = id };
            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Status)
                .Include(r => r.IsApplicantHHMember)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Include(r => r.Community)
                .Include(r => r.HasAlternatePhone)
                .Include(r => r.AlternatePhoneOwnership)
                .Include(r => r.ResideInCommunity)
                .Include(r => r.CommunityResidenceDuration)
                .SingleAsync(i => i.Id == vm.Id);
            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold)
                .Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsNomadHousehold)
                .Include(i => i.IdpCamp)
                .Include(i => i.IsNomadHousehold)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet).Include(i => i.IsToiletFacilitySharedOther)
                .Include(i => i.RoofMaterial).Include(i => i.FloorMaterial)
                .Include(i => i.HasNonAgriculturalLand).Include(i => i.HasRealEstate)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
                .Include(i => i.AnyMemberFish).Include(i => i.HouseHoldRaiseLivestock)
                .Include(i => i.IsIdpHousehold)
                .Include(i => i.OriginState)
                .Include(i => i.OriginDistrict)
                .Include(i => i.RefugeeCountry)
                .Include(i => i.WaterSourceTime)
                .Include(i => i.IsHouseholdReturnee)
                .Include(i => i.ReturneeFrom)
                .Include(i => i.ReturneeCountry).Include(i => i.ReturneeState).Include(i => i.ReturneeDistrict)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType)
                .Include(i => i.Relationship)
                .Include(i => i.Sex)
                .Include(i => i.KnowsDOB)
                .Include(i => i.KnowsMonthOfBirth)
                .Include(i => i.MonthOfBirth)
                .Include(i => i.AgricultureActivities).ThenInclude(i => i.AgricultureActivity)
                .Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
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
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.HealthFacilityTravelTime)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);
            vm.StatusId ??= vm.Household?.StatusId;
            vm.WelfareScore = vm.Household.WelfareScore;

            return View(vm);
        }


        [Route("registration/households/usr-database")]
        [Permission("USR DATABASE:VIEW")]
        public async Task<IActionResult> UsrDatabase(HouseholdsListViewModel vm)
        {
            Expression<Func<UsrHousehold, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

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

            if (vm.StartDate != null)
            {

                filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date <= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Household.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Household.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.Household.DistrictId == vm.DistrictId);
            }

            if (vm.CommunityId != null)
            {
                filter = filter.And(i => i.Household.CommunityId == vm.CommunityId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.CommunityId == vm.CommunityId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
                ViewData["CommunityId"] =
                  new SelectList(await _context.Communities.Where(i => i.Id == vm.CommunityId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
            }
            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Household.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.Household.EnumeratorId == vm.EnumeratorId);
            }

            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.Household.PhoneNumber.Contains(vm.PhoneNumber));
            }
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.Household.Enumerator.PartnerId == vm.PartnerId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.Household.EnumeratorId == vm.EnumeratorId);
            }
            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Household.SupervisorId == vm.SupervisorId);
            }
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                        h.Household.FirstName.ToLower().Contains(name)
                        || h.Household.LastName.ToLower().Contains(name)
                        || h.Household.OtherNames.ToLower().Contains(name)
                    );
                }
            }

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "HRS")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.UsrHouseholds = await _context.UsrHouseholds
                .Include(r => r.Household.CreatedBy)
                .Include(r => r.Household.ModifiedBy)
                .Include(r => r.Household.IdentityType)
                .Include(r => r.Household.Enumerator.Partner)
                .Include(r => r.Household.IsApplicantHead)
                .Include(r => r.Household.Status)
                .Include(r => r.Household.Community.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> Approved(HouseholdsListViewModel vm)
        {
            Expression<Func<Household, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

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


            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
          
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h => h.FirstName.ToLower().Contains(name)
                        || h.LastName.ToLower().Contains(name)
                        || h.OtherNames.ToLower().Contains(name));
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.District.Region.State)
                .Where(i => i.TypeId == 1 && i.Status.Code == "USRH")
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [Route("registration/households/incomplete-households")]
        public async Task<IActionResult> Incomplete(HouseholdsListViewModel vm)
        {
            Expression<Func<Household, bool>> filter = x => true;
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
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


            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
         
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                        h.FirstName.ToLower().Contains(name)
                        || h.LastName.ToLower().Contains(name)
                        || h.OtherNames.ToLower().Contains(name)
                    );
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Households = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.District.Region.State)
                .Where(i => i.TypeId == 1 && i.Status.Code == "Pending")
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);
            return View(vm);
        }


        [Route("registration/households/details/{id}")]
        [Permission("USR DATABASE:VIEW")]
        public async Task<IActionResult> Details(HouseholdDetailViewModel vm)
        {
            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Status)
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
                .ThenInclude(x=>x.DisabilityType)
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

            var statusCodes = new List<string> { "A", "R", "V" };
            if (vm.Household.Status.Description.Equals("Duplicate"))
            {
                statusCodes = new List<string> { "R", "V" };
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(vm);
        }

        public async Task<IActionResult> Download(HouseholdDetailViewModel vm)
        {

            vm.Household = await _context.Households
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.District)
               .Include(r => r.Status)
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
            if (_context.HWSScores.Any(i => i.HouseholdId == vm.Id))
            {
                var score = await _context.HWSScores.Where(i => i.HouseholdId == vm.Id).SumAsync(i => i.Score);
                vm.WelfareScore = Math.Exp((double)score);
            }


            var html = await _viewRender.RenderViewToStringAsync("/Areas/Registration/Views/Households/DetailsDownload.cshtml", vm).ConfigureAwait(false);

            byte[] pdf = _pdfService.Convert(html);
            return File(pdf, "application/pdf", $"Household Details-{vm.Household.ApplicantFullName}.pdf");
        }


        [Permission("HOUSEHOLD APPROVALS:APPROVAL")]
        public async Task<IActionResult> Approval(HouseholdDetailViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var approvedstatus = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "HRS" && x.Code == "A").FirstOrDefaultAsync();

                var regHousehold = await _context.Households.FirstOrDefaultAsync(i => i.Id == vm.Id);
                regHousehold.StatusId = vm.StatusId;
                regHousehold.ApprovedOn = DateTime.UtcNow;
                regHousehold.ApprovedById = User.GetUserId();
                if (vm.StatusId == approvedstatus.Id)
                {
                    var score = await RunWelfareScore(regHousehold);
                    regHousehold.WelfareScore = score;
                    if (score == 0)
                    {
                        string referer = Request.Headers["Referer"].ToString();
                        return Redirect(referer);
                    }
                    else
                    {
                        var usrhousheold = new UsrHousehold
                        {
                            HouseholdId = regHousehold.Id,
                            WelfareScore = Convert.ToDecimal(score)
                        };

                        _context.UsrHouseholds.Add(usrhousheold);
                        await _context.SaveChangesAsync();
                    }
                }
             

                await _genericService.UpdateAsync(regHousehold);
                return RedirectToAction(nameof(Index), new { id = regHousehold.RegistrationPlanId });

            }

            vm.Household = await _context.Households
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.Status)
               .Include(r => r.IdentityType)
               .Include(r => r.IsApplicantHead)
               .Include(r => r.Community)
               .Include(r => r.District.Region.State)
               .SingleOrDefaultAsync(i => i.Id == vm.Id);
            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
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
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(nameof(Details), vm);
        }

        [Route("registration/households/approvaldetails/{id}")]
        [Permission("HOUSEHOLD APPROVALS:APPROVAL")]
        public async Task<IActionResult> ApprovalDetails(HouseholdDetailViewModel vm)
        {
            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Status)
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

            var statusCodes = new List<string> { "A", "R", "V" };
            if (vm.Household.Status.Description.Equals("Duplicate"))
            {
                statusCodes = new List<string> { "R", "V" };
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View("Details", vm);
        }


        [Permission("HOUSEHOLD APPROVALS:APPROVAL")]
        private async Task<double> RunWelfareScore(Household regHousehold)
        {
            var parameters = new
            {
                HouseholdId = regHousehold.Id
            };

            var approvedStatus = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "HRS" && i.Code == "A")
                .FirstOrDefaultAsync();

            //only run welfare rank on successful approval
            if (approvedStatus.Id == regHousehold.StatusId)
            {
                var welfareRank = await _genericService.QuerySingleOrDefaultAsync<WelfareStatus>("WelfareScoreRun", parameters, commandTimeout: 0);
                if (welfareRank.Code != 200)
                {
                    TempData["Error"] = "Welfare Score Ranking Activation for this household has failed.\n" + welfareRank.Msg;
                    TempData["KEY"] = "Error";
                }
                else
                {
                    var totalScore = (double)welfareRank.Data.TotalScore;
                    TempData["MESSAGE"] = "Record updated successfully";
                    TempData["KEY"] = "success";
                    return totalScore;
                }
            }
            return 0d;
        }
        [Route("registration/households/duplicate/{id}/{duplicateId?}")]
        public async Task<IActionResult> Duplicate(HouseholdVisitDetailViewModel vm)
        {


            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Include(r => r.DuplicateReason)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Include(r => r.Community)
                .SingleOrDefaultAsync(i => i.Id == vm.Id);
            var duplicates = await _context.HouseholdDuplicates.Include(i => i.Duplicate).Where(i => i.HouseholdId == vm.Household.Id).ToListAsync();
            vm.HouseholdRegData = new HouseholdRegData();
            vm.DuplicateId ??= duplicates.Select(i => i.DuplicateId).First();


            vm.HouseholdRegData.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .SingleAsync(i => i.Id == vm.DuplicateId);


            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.HouseholdRegData.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.HouseholdRegData.Household.Id);

            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                 .Include(i => i.HasReceivedPreNatalCare)
                 .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                 .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.HouseholdRegData.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.HouseholdRegData.Household.Id).ToListAsync();



            vm.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.HouseholdRegData.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.HouseholdRegData.Household.Id).ToListAsync();


            vm.Assets = await _context.HouseholdAssets
                 .Include(i => i.AssetType)
                 .Include(i => i.Asset)
                 .Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.HouseholdRegData.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == vm.HouseholdRegData.Household.Id).ToListAsync();

            vm.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.HouseholdRegData.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.HouseholdRegData.Household.Id);

            vm.StatusId ??= vm.Household?.StatusId;

            var statusCodes = new List<string> { "A", "R" };

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["DuplicateId"] = new SelectList(duplicates.Select(i => new { i.DuplicateId, i.Duplicate.ApplicantFullName}).ToList(), "DuplicateId", "ApplicantFullName", vm.DuplicateId);
            return View(vm);
        }

        [Permission("HOUSEHOLDS:ENTRY")]
        public async Task<IActionResult> CompleteRegistrationAsync(int id)
        {
            bool hasError = false;
            var info = "";


            if (!await _context.HouseholdMembers.AnyAsync(i => i.HouseholdId == id && i.Relationship.Code == "Self"))
            {
                info += "Household head information missing";
                hasError = true;
            }
            if (await _context.HouseholdMembers.AnyAsync(i => i.DateOfBirth == null && i.AgeInYears == null && i.HouseholdId == id))
            {
                info += "Incomplete household member(s) found e.g. there some member(s) without Date of Birth";
                hasError = true;
            }
            if (await _context.HouseholdMembers.AnyAsync(i => i.HouseholdId == id && i.IsMotherResident.Code == "Yes" && i.MotherId == null))
            {
                info += "<br /> The following members have \"Mother is resident\" but mother not selected";
                var missing = await _context.HouseholdMembers.Where(i => i.HouseholdId == id && i.IsMotherResident.Code == "Yes" && i.MotherId == null).ToListAsync();
                foreach (var item in missing)
                {
                    info += "<br /> - " + item.MemberFullName;
                }
                hasError = true;

            }


            if (await _context.HouseholdMembers.AnyAsync(i => i.HouseholdId == id && i.IsFatherResident.Code == "Yes" && i.FatherId == null))
            {
                info += "<br />The following members have \"Father is resident\"  but father not selected";
                var missing = await _context.HouseholdMembers.Where(i => i.HouseholdId == id && i.IsMotherResident.Code == "Yes" && i.MotherId == null).ToListAsync();
                foreach (var item in missing)
                {
                    info += "<br /> - " + item.MemberFullName;
                }
                TempData["Info"] = info;
                hasError = true;
            }
            var regHousehold = await _context.Households
                .SingleAsync(i => i.Id == id);
            var membersCount = await _context.HouseholdMembers.CountAsync(i => i.HouseholdId == id);
            if (regHousehold.MembersCount != membersCount)
            {
                info += $"<br />No of registered ({membersCount}) does not match the number specified on Household Data Tab ({regHousehold.MembersCount})";
                hasError = true;
            }
            if (hasError)
            {
                TempData["Info"] = info;
                return RedirectToAction(nameof(Members), new { id });
            }


            regHousehold.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "AR").Select(i => i.Id).FirstOrDefaultAsync(); //Awaiting Review
            regHousehold.SurveyConsentedId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA" && i.Code == "Yes").Select(i => i.Id).FirstOrDefaultAsync(); // Yes
            await _genericService.UpdateAsync(regHousehold);

            TempData["MESSAGE"] = "Registration completed successfully";
            // Duplicate Check
            var parameterList = new
            {
                Id = regHousehold.Id,
                Phone = regHousehold.PhoneNumber,
                IdNumber = regHousehold.IdentityNumber,
                Name = regHousehold.ApplicantFullName
            };

            var rs = await _genericService.QueryAsync<int>("DuplicateCheck", parameterList);
            if (rs.Code != 200)
            {
                TempData["Message"] = $"Error checking Duplicate - {rs.Msg}";
            }

            return RedirectToAction(nameof(Index));

        }

        [HttpGet]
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
                    .Include(x => x.MemberCanRead)
                    .Include(x => x.MemberCanWrite)
                    .Include(x => x.HasAttendedSchool)
                    .Include(x => x.IsAttendingSchool)
                    .Include(x => x.CurrentSchoolLevel)
                    .Include(x => x.HighestSchoolLevel)
                    .Include(x => x.HasReceivedVaccine)
                    .Include(x => x.HasHealthInsurance)
                    .Include(x => x.HasWorkedInMonth)
                    .Include(x => x.MonthMainActivity)
                    .Include(x=>x.WorkedInOwnHouseholdFarming)
                    .Include(x => x.AgriculturalActivityType)
                    .Include(x => x.MemberDisabilities)
                     .ThenInclude(x => x.DisabilityType)
                    .Include(x=>x.MonthOfBirth)
                    .Include(x => x.Sector)
                    .Include(x => x.IsJobSearching)
                    .Where(x => x.Id == id).FirstOrDefaultAsync();
            }
            else
            {
                return RedirectToAction("Index");
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveBulkHouseholds(HouseholdsListViewModel vm )
        {
            if (vm.SelectedRecordIds == null || vm.SelectedRecordIds.Count == 0)
            {
                TempData["Error"] = "Please select at least one household Awaiting Review to be Approved";
                return RedirectToAction(nameof(Index));
            }

            var approvedstatusid = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "HRS" && x.Code == "A").Select(x => x.Id).FirstOrDefaultAsync();

            foreach(var item in vm.SelectedRecordIds)
            {
                var parameters = new
                {
                    HouseholdId = item
                };

                var welfareRank = await _genericService.QuerySingleOrDefaultAsync<WelfareStatus>("WelfareScoreRun", parameters, commandTimeout: 0);
                if (welfareRank.Code != 200)
                {
                    TempData["Error"] = "Welfare Score Ranking Activation for this household has failed.\n" + welfareRank.Msg;
                    TempData["KEY"] = "Error";
                }
                else
                {
                    await _context.Households.Where(x => x.Id == item)
                       .ExecuteUpdateAsync(x => x.SetProperty(y => y.StatusId, approvedstatusid)
                       .SetProperty(y => y.ApprovedOn, DateTime.UtcNow)
                       .SetProperty(y => y.ApprovedById, User.GetUserId()));
                }
            }
           

            TempData["Success"] = "Households(s) Approved successfully";
            return RedirectToAction(nameof(Index));
        }

    }
}
