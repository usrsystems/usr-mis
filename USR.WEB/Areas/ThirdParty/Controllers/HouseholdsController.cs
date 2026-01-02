using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Authorize]
    [Area("ThirdParty")]
    [Permission("THIRD PARTY:HOUSEHOLDS APPROVAL")]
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

        public async Task<IActionResult> Index(ThirdPartyHouseholdsListViewModel vm, int? id)
        {
            var user = User.GetUserId();

            var partner = await _context.PartnerUsers.FirstOrDefaultAsync(i => i.UserId == user);

            Expression<Func<ThirdPartyHousehold, bool>> filter = x => true;

            if (partner != null)
            {
                filter = filter.And(x => x.ThirdPartySampleDetail.Header.PartnerId == partner.PartnerId && x.Status.Code == "AR" || x.Status.Code == "R" || x.Status.Code == "A");
            }
            else
            {
                filter = filter.And(x => x.Status.Code == "AR" || x.Status.Code == "R" || x.Status.Code == "A");
            }

            if (id != null)
                vm.RegistrationPlanId = vm.Id;

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;


            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPeriods
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Open")
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            if (vm.RegistrationCentreId == null)
            {
                if (vm.StateId != null)
                {
                    filter = filter.And(i => i.District.Region.StateId == vm.StateId);

                    ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

                }

                if (vm.RegionId != null)
                {
                    filter = filter.And(i => i.District.RegionId == vm.RegionId);

                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);

                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                }
                if (vm.DistrictId != null)
                {
                    filter = filter.And(i => i.DistrictId == vm.DistrictId);

                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

                }
            }
            else
            {
                filter = filter.And(i => i.RegistrationCentreId == vm.RegistrationCentreId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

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


            var statusCodes = new List<string> { "A", "AR", "R", "V", "D", "CV", "CVR" };

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Households = await _context.ThirdPartyHouseholds
                .Include(x => x.ThirdPartySampleDetail)
                .ThenInclude(x => x.Header)
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.RegistrationCentre.Supervisor)
                .Include(r => r.Enumerator)
                .Include(r => r.RegistrationPeriod)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.DuplicateReason)
                .Include(r => r.RejectionReason)
                .Include(r => r.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> MemberFingerPrints(int id)
        {

            var membersfingerprints = await _context.ThirdPartyMemberFingerPrints
                .Include(i => i.HandType)
                .Include(i => i.FingerType)
                .Where(i => i.HouseholdMemberId == id).ToListAsync();

            var vm = new ThirdPartyMemberListViewModel
            {
                MemberFingerPrints = membersfingerprints
            };

            return View(vm);
        }
        public async Task<IActionResult> MemberDetails(int? id, ThirdPartyHouseholdMemberViewModel vm)
        {
            if (id != null)
            {
                vm.HouseholdMember = await _context.ThirdPartyHouseholdMembers
                    .Include(x=>x.IdentityType)
                    .Include(x => x.Sex)
                    .Include(x => x.Relationship)
                    .Include(x => x.MaritalStatus)
                    .Include(x => x.IsPregnant)
                    .Include(x => x.IsMotherResident)
                    .Include(x => x.IsFatherResident)
                    .Include(x => x.MemberCanRead)
                    .Include(x => x.MemberCanWrite)
                    .Include(x => x.IsAttendingSchool)
                    .Include(x => x.CurrentSchoolLevel)
                    .Include(x => x.HighestSchoolLevel)
                    .Include(x => x.HasReceivedVaccine)
                    .Include(x => x.HasDisability)
                    .Include(x => x.DisabilityType)
                    .Include(x => x.HasHealthInsurance)
                    .Include(x => x.HasWorkedInMonth)
                    .Include(x => x.MonthMainActivity)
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

        public async Task<IActionResult> Exchange(ThirdPartyHouseholdsListViewModel vm, int? id)
        {
            if (id != null)
            {
                vm.RegistrationPlanId = vm.Id;
            }

            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;


            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPeriods
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Open")
                .ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

            ViewBag.PageSize = this.GetPager(vm.PageSize);


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators
                .OrderBy(i => i.FirstName)
                .Where(i => i.Role.Name == "Third Party Supervisor")
                .Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators
                .OrderBy(i => i.FirstName)
                .Where(i => i.Role.Name == "Third Party Enumerator")
                .Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            Expression<Func<Enumerator, bool>> enumeratorsFilter = x => true;
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                enumeratorsFilter = enumeratorsFilter.And(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                enumeratorsFilter = enumeratorsFilter.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
            }
            if (vm.RegistrationCentreId != null)
            {
                filter = filter.And(i => i.RegistrationCentreId == vm.RegistrationCentreId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId())).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                enumeratorsFilter = enumeratorsFilter.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["SupervisorId"] = new SelectList(await _context.Enumerators
                    .OrderBy(i => i.FirstName)
                    .Where(i => i.Role.Name == "Supervisor" && i.RegistrationCentreId == vm.RegistrationCentreId)
                    .Where(enumeratorsFilter)
                    .Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);

            }

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators
                    .OrderBy(i => i.FirstName)
                    .Where(enumeratorsFilter)
                    .Where(i => i.SupervisorId == vm.SupervisorId)
                    .Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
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

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Id > 318).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Households = await _context.ThirdPartyHouseholds
                .Include(r => r.ThirdPartySampleDetail)
                .ThenInclude(r => r.Header)
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.RegistrationPeriod)
                .Include(r => r.Enumerator.Supervisor)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.RejectionReason)
                .Include(r => r.District.Region.State)
                .Where(i => i.StatusId > 318)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }
        [Route("thirdparty/households/details/{id}")]
        public async Task<IActionResult> Details(ThirdPartyHouseholdDetailViewModel vm)
        {
            vm.Household = await _context.ThirdPartyHouseholds
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Status)
                .Include(r => r.RegistrationCentre)
                .Include(r => r.RegistrationPeriod)
                .Include(r => r.IsApplicantHHMember)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.RejectionReason)
                .Include(r => r.District.Region.State)
                .Include(r => r.Community)
                .Include(r => r.HasAlternatePhone)
                .Include(r => r.AlternatePhoneOwnership)
                .Include(r => r.ResideInCommunity)
                .Include(r => r.CommunityResidenceDuration)
                .FirstOrDefaultAsync(i => i.Id == vm.Id);


            vm.HouseholdCharacteristic = await _context.ThirdPartyHouseholdCharacteristics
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
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.ThirdPartyHouseholdMembers
                 .Include(i => i.IdentityType)
                 .Include(i => i.Relationship)
                 .Include(i => i.Sex)
                 .Include(i => i.KnowsDOB)
                 .Include(i => i.KnowsMonthOfBirth)
                 .Include(i => i.MonthOfBirth)
                 .Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                 .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.IsLactating).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                 .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                 .Include(i => i.HasReceivedPreNatalCare).Include(i => i.HasDisability).Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                 .Include(i => i.Sector).Include(i => i.IsJobSearching)
                 .Where(i => i.HouseholdId == vm.Id).OrderBy(i => i.SerialNumber).ToListAsync();

            vm.Incomes = await _context.ThirdPartyHouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Assets = await _context.ThirdPartyHouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Service = await _context.ThirdPartyHouseholdServices
                .Include(i => i.PrimarySchoolNearby)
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
            ViewData["RejectionReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.Household?.RejectionReasonId);
            return View(vm);
        }


        [Permission("HOUSEHOLDS:APPROVAL")]
        public async Task<IActionResult> Approval(ThirdPartyHouseholdDetailViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var regHousehold = await _context.ThirdPartyHouseholds.FirstOrDefaultAsync(i => i.Id == vm.Id);
                regHousehold.StatusId = vm.StatusId;
                regHousehold.RejectionReasonId = vm.RejectionReasonId;
                regHousehold.OtherRejectionReason = vm.OtherRejectionReason;
                regHousehold.ApprovalNotes = vm.Notes;
                regHousehold.ApprovedOn = DateTime.UtcNow;
                regHousehold.ApprovedById = User.GetUserId();

                if (vm.RejectionReasonId == null)
                {
                    var score = await RunWelfareScore(regHousehold);

                    regHousehold.WelfareScore = score;

                    if (score == 0)
                    {
                        string referer = Request.Headers["Referer"].ToString();
                        return Redirect(referer);
                    }
                }


                await _genericService.UpdateAsync(regHousehold);


                return RedirectToAction(nameof(Index), new { id = regHousehold.RegistrationPeriodId });

            }

               vm.Household = await _context.ThirdPartyHouseholds
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.Status)
               .Include(r => r.RegistrationCentre)
               .Include(r => r.RegistrationPeriod)
               .Include(r => r.IdentityType)
               .Include(r => r.IsApplicantHead)
               .Include(r => r.Community)
               .Include(r => r.District.Region.State)
               .SingleOrDefaultAsync(i => i.Id == vm.Id);

            vm.HouseholdCharacteristic = await _context.ThirdPartyHouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
                .SingleOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.ThirdPartyHouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.IsLactating).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare).Include(i => i.HasDisability).Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Incomes = await _context.ThirdPartyHouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Assets = await _context.ThirdPartyHouseholdAssets
                .Include(i => i.AssetType)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.Service = await _context.ThirdPartyHouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["RejectionReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.Household?.RejectionReasonId);
            return View(nameof(Details), vm);
        }

        private async Task<double> RunWelfareScore(ThirdPartyHousehold regHousehold)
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
                var welfareRank = await _genericService.QuerySingleOrDefaultAsync<WelfareStatus>("WelfareScoreRunThirdParty", parameters, commandTimeout: 0);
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
                    return Math.Exp(totalScore);
                }

            }
            return 0d;
        }
   }
}
