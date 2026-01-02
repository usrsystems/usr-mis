namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class VisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public VisitsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("HOUSEHOLD VERIFICATION:VIEW")]
        public async Task<IActionResult> Index(VerificationVisitViewModel vm)
        {
            Expression<Func<VerificationVisit, bool>> filter = x => true;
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
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RCS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Visits = await _context.VerificationVisits
                .Include(r => r.CreatedBy)
                .Include(r => r.RegistrationPeriod)
                .Include(r => r.VerificationType)
                .Include(r => r.Status)
                .Include(r => r.District)
                .Include(r => r.Region)
                .Include(r => r.State)
                .Where(filter)
                .OrderByDescending(i=>i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [Permission("HOUSEHOLD VERIFICATION:VIEW")]
        public async Task<IActionResult> Details(SampleDetailsViewModel vm)
        {
            if (vm.Id == null)
            {
                return NotFound();
            }

            Expression<Func<VerificationVisitHousehold, bool>> filter = x => true;
           
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Household.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Household.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Household.ApplicantFullName.ToLower().Contains(vm.Name.ToLower()));
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.Samples = await _context.VerificationVisitHouseholds
                .Include(r => r.Household.IdentityType)
                .Include(r => r.Household.Enumerator)
                .Include(r => r.Household.Status)
                .Include(r => r.Status)
                .Include(r => r.Household.District.Region.State)
                .Where(m => m.VerificationVisitId == vm.Id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [Permission("HOUSEHOLD VERIFICATION:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Where(i=>i.Status.Code=="Open").Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
           
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i=>i.ParentCode== "RCS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["VerificationTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i=>i.ParentCode== "VT").OrderByDescending(i => i.Id).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }

        [HttpPost]
        [Permission("HOUSEHOLD VERIFICATION:ENTRY")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VerificationVisit verificationVisit)
        {
            if (ModelState.IsValid)
            {
                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    RegistrationPeriodId = verificationVisit.RegistrationPeriodId,
                    SampleSize = verificationVisit.Households,
                    StateId = verificationVisit.StateId,
                    RegionId = verificationVisit.RegionId,
                    DistrictId = verificationVisit.DistrictId,
                    Notes = verificationVisit.Notes,
                    VerificationTypeId = verificationVisit.VerificationTypeId
                };
                var rs = await  _genericService.QueryAsync<int>("GenerateHouseholdverificationsSamples", parameterList,0);
                if (rs.Code == 200)
                {
                    int id = rs.Data.FirstOrDefault();

                    TempData["Message"] = "Sample created successfully";

                    return RedirectToAction(nameof(Details),new{id});
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }

            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", verificationVisit.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == verificationVisit.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", verificationVisit.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == verificationVisit.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", verificationVisit.DistrictId);
            ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Where(i => i.Status.Code == "Open").Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", verificationVisit.RegistrationPeriodId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i=>i.ParentCode== "RCS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", verificationVisit.StatusId);
            ViewData["VerificationTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "VT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", verificationVisit.VerificationTypeId);

            return View(verificationVisit);
        }

        [Permission("HOUSEHOLD VERIFICATION:VIEW")]
        public async Task<IActionResult> Household(HouseholdVisitDetailViewModel vm)
        {
            var visitHousehold = await _context.VerificationVisitHouseholds.FindAsync(vm.Id);
            vm.HouseholdRegData = new HouseholdRegData();

            vm.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .SingleOrDefaultAsync(i => i.Id == visitHousehold.VerifiedHouseholdId);
            vm.HouseholdRegData.Household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .SingleOrDefaultAsync(i => i.Id == visitHousehold.HouseholdId);

            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .Include(i => i.UnitOfMeasure).Include(i => i.LandOwnership)
                .SingleOrDefaultAsync(i => i.HouseholdId == visitHousehold.VerifiedHouseholdId);
            vm.MonthsAway = await _context.HouseholdMonthsAway
                .Include(i => i.Month)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();

            vm.HouseholdRegData.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .SingleOrDefaultAsync(i => i.HouseholdId == visitHousehold.HouseholdId);
            vm.HouseholdRegData.MonthsAway = await _context.HouseholdMonthsAway
                .Include(i => i.Month)
                .Where(i => i.HouseholdId == visitHousehold.HouseholdId).ToListAsync();


            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == visitHousehold.VerifiedHouseholdId).ToListAsync();

            vm.HouseholdRegData.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == visitHousehold.HouseholdId).ToListAsync();

          

            vm.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == visitHousehold.VerifiedHouseholdId).ToListAsync();
            vm.HouseholdRegData.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == visitHousehold.HouseholdId).ToListAsync();


            vm.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == visitHousehold.VerifiedHouseholdId).ToListAsync();
            vm.HouseholdRegData.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == visitHousehold.HouseholdId).ToListAsync();

            vm.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .SingleOrDefaultAsync(i => i.HouseholdId == visitHousehold.VerifiedHouseholdId);

            vm.HouseholdRegData.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.ClinicFrequency)
                .SingleOrDefaultAsync(i => i.HouseholdId == visitHousehold.HouseholdId);

            vm.StatusId ??= vm.Household?.StatusId;
            var statusCodes = new List<string> { "A", "R" };
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(vm);
        }

        [Permission("HOUSEHOLD VERIFICATION:MODIFIER")]
        public async Task<IActionResult> Approval(HouseholdDetailViewModel vm)
        {

            var visitHousehold = await _context.VerificationVisitHouseholds.FindAsync(vm.Id);
            var regHousehold = await _context.Households.SingleAsync(i => i.Id == visitHousehold.HouseholdId);
            var verHousehold = await _context.Households.SingleAsync(i => i.Id == visitHousehold.VerifiedHouseholdId);
          

            visitHousehold.StatusId = (int)vm.StatusId;

            if (await _context.VerificationVisits.Include(i => i.VerificationType).AnyAsync(i => i.Id == visitHousehold.VerificationVisitId && i.VerificationType.Code.Equals("Recommended")))
            {
                regHousehold.StatusId = await _context.SystemCodeDetailView.Where(i=>i.ParentCode=="HRS" && i.Code=="A").Select(i => i.Id).SingleOrDefaultAsync();
            }
            else
            {
                regHousehold.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "USRH").Select(i => i.Id).SingleOrDefaultAsync();
            }

                verHousehold.StatusId = vm.StatusId;
                verHousehold.ApprovedOn = DateTime.UtcNow;
                verHousehold.ApprovedById = User.GetUserId();
                await _genericService.UpdateAsync(verHousehold);
                await _genericService.UpdateAsync(regHousehold);

            // Check if all households have been approved
            var statusCodes = new List<string> { "A", "R" };
            var households = await _context.VerificationVisitHouseholds.CountAsync(i =>
                    i.VerificationVisitId == visitHousehold.VerificationVisitId);
                var approvedHouseholds = await _context.VerificationVisitHouseholds.CountAsync(i =>
                    i.VerificationVisitId == visitHousehold.VerificationVisitId && statusCodes.Contains(i.Status.Code));
                if (households == approvedHouseholds)
                {
                    var obj = await _context.VerificationVisits.FindAsync(visitHousehold.VerificationVisitId);
                    obj.StatusId = 4;//Closed
                    await _genericService.UpdateAsync(obj);
                }


                TempData["MESSAGE"] = "Record updated successfully";
                TempData["KEY"] = "success";

                return RedirectToAction(nameof(Details),new{id= visitHousehold.VerificationVisitId});

        }


        private async Task<bool> VerificationVisitExists(int id)
        {
            return await _context.VerificationVisits.AnyAsync(e => e.Id == id);
        }
    }
}
