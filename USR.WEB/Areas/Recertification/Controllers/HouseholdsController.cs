namespace USR.Web.Areas.Updates.Controllers
{
    [Authorize]
    [Area("Recertification")]
    public class HouseholdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        public HouseholdsController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
        }

        [Route("recertification/households")]
        public async Task<IActionResult> Index(HouseholdsListViewModel vm)
        {
            Expression<Func<HouseholdUpdate, bool>> filter = x => true;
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
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.DistrictId == vm.DistrictId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => (i.Update.FirstName + " " + i.Update.LastName + " " + i.Update.OtherNames).ToLower()
                    .Contains(vm.Name.ToLower()));
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "US").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            vm.HouseholdUpdates = await _context.HouseholdUpdates
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.RegistrationCentre)
                .Include(r => r.Update.IdentityType)
                .Include(r => r.Update.IsApplicantHead)
                .Include(r => r.Status)
                .Include(r => r.RejectionReason)
                .Include(r => r.Update.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }
        [Route("recertification/households/search")]
        public async Task<IActionResult> Search(HouseholdsListViewModel vm)
        {
            if (!string.IsNullOrEmpty(vm.Srn) || !string.IsNullOrEmpty(vm.PhoneNumber))
            {
                Expression<Func<Household, bool>> filter = x => true;
                if (!string.IsNullOrEmpty(vm.Srn))
                {
                    filter = filter.And(i => i.Srn.Contains(vm.Srn));
                }
                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber) || i.OtherPhoneNumber.Contains(vm.PhoneNumber));
                }
                var pageSize = vm.PageSize ?? 10;
                var page = vm.Page ?? 1;
                var data = _context.Households
                    .Include(r => r.Status)
                    .Where(i => i.TypeId == 1)
                    .OrderByDescending(i => i.Id)
                    .AsQueryable();
                if ((await data.CountAsync()) == 1)
                {
                    var id = await data.Select(i => i.Id).FirstAsync();

                    if ((await data.Select(i => i.Status.Code).FirstAsync()) != "USRH")
                    {
                        TempData["Info"] = $"Household cannot be updated as it is not yet part of USR database. <br />Current Status: {data.First().Status.Description}";
                        return RedirectToAction("Index");
                    }
                    return RedirectToAction("Create", new { householdid = id });
                }
                vm.Households = await data.ToPagedListAsync(page, pageSize);
            }
            else
            {
                if (vm.ValidateSearch != null)
                    TempData["Info"] = "Enter either SRN or Phone Number";
            }
            vm.ValidateSearch = new Guid().ToString();
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        [Route("recertification/households/details/{id}")]

        public async Task<IActionResult> Details(HouseholdDetailViewModel vm)
        {
            vm.HouseholdUpdate = await _context.HouseholdUpdates.Include(i => i.Status).SingleAsync(i => i.Id == vm.Id);
            var hhId = vm.HouseholdUpdate.UpdateId;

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
                .SingleAsync(i => i.Id == hhId);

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
                .SingleOrDefaultAsync(i => i.HouseholdId == hhId);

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
                .Where(i => i.HouseholdId == hhId).OrderBy(i => i.SerialNumber)
                .ToListAsync();
            vm.Incomes = await _context.HouseholdIncomes
                .Include(i => i.IncomeType)
                .Where(i => i.HouseholdId == hhId).ToListAsync();

            vm.MonthsAway = await _context.HouseholdMonthsAway
                .Include(i => i.Month)
                .Where(i => i.HouseholdId == hhId).ToListAsync();
            vm.Assets = await _context.HouseholdAssets
                .Include(i => i.AssetType)
                .Include(i => i.Asset)
                .Where(i => i.HouseholdId == hhId).ToListAsync();
            vm.Service = await _context.HouseholdServices
                .Include(i => i.PrimarySchoolNearby)
                .Include(i => i.QuranicSchoolNearBy)
                .Include(i => i.HealthFacilityTravelTime)
                .Include(i => i.ClinicFrequency)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.HouseholdId == hhId);
            vm.StatusId ??= vm.Household?.StatusId;
            vm.WelfareScore = vm.Household.WelfareScore;

            vm.StatusId ??= vm.Household?.StatusId;
            var statusCodes = new List<string> { "A", "R" };
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "US" && statusCodes.Contains(i.Code)).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(vm);
        }

        [Permission("UPDATES:APPROVAL")]
        public async Task<IActionResult> Approval(HouseholdDetailViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var update = await _context.HouseholdUpdates.FindAsync(vm.Id);


                update.StatusId = vm.StatusId;
                update.RejectionReasonId = vm.RejectionReasonId;
                update.OtherRejectionReason = vm.OtherRejectionReason;
                update.ApprovalNotes = vm.Notes;
                update.ApprovedOn = DateTime.UtcNow;
                update.ApprovedById = User.GetUserId();
                var approvalStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "US" && i.Code == "A")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                var USRHouseholdId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "HRS" && i.Code == "USRH")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                if (vm.StatusId == approvalStatusId) // Approved
                {
                    var original = await _context.Households.SingleAsync(i =>
                        i.Id == update.HouseholdId);
                    var updatedHousehold = _context.Households
                        .Single(i => i.Id == update.UpdateId);
                    updatedHousehold.TypeId = 1;
                    updatedHousehold.StatusId = USRHouseholdId;// USR Household


                    original.TypeId = 4;// Updated Record
                    var usrHouseholds = await _context.UsrHouseholds.SingleAsync(i => i.HouseholdId == update.HouseholdId);
                    usrHouseholds.HouseholdId = update.UpdateId;
                    usrHouseholds.WelfareScore = (decimal)update.WelfareScore;

                    await _genericService.UpdateAsync(original);
                    await _genericService.UpdateAsync(updatedHousehold);
                    await _genericService.UpdateAsync(usrHouseholds);

                }
                await _genericService.UpdateAsync(update);

                TempData["MESSAGE"] = "Record updated successfully";
                TempData["KEY"] = "success";

                return RedirectToAction(nameof(Index));

            }

            vm.Household = await _context.Households
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.Status)
               .Include(r => r.IdentityType)
               .Include(r => r.IsApplicantHead)
               .Include(r => r.District.Region.State)
               .FirstOrDefaultAsync(i => i.Id == vm.Id);
            vm.HouseholdCharacteristic = await _context.HouseholdCharacteristics
                .Include(i => i.HouseType).Include(i => i.HouseOwnership).Include(i => i.IsIdpHousehold).Include(i => i.IsLivingInIdpCamp)
                .Include(i => i.IsHouseholdReturnee).Include(i => i.WaterSource).Include(i => i.ElectricitySource).Include(i => i.EnergySource)
                .Include(i => i.Toilet)
                .FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            vm.Members = await _context.HouseholdMembers
                .Include(i => i.IdentityType).Include(i => i.Relationship).Include(i => i.IsFatherResident).Include(i => i.IsMotherResident)
                .Include(i => i.MaritalStatus).Include(i => i.IsPregnant).Include(i => i.MemberCanRead).Include(i => i.HasAttendedSchool).Include(i => i.CurrentSchoolLevel)
                .Include(i => i.HighestSchoolLevel).Include(i => i.IsMalnutritioned).Include(i => i.HasReceivedTreatment).Include(i => i.HasReceivedVaccine)
                .Include(i => i.HasReceivedPreNatalCare)
                .Include(i => i.HasChronicIllness).Include(i => i.HasHealthInsurance).Include(i => i.HasWorkedInMonth).Include(i => i.MonthMainActivity)
                .Include(i => i.Sector).Include(i => i.IsJobSearching)
                .Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.Incomes = await _context.HouseholdIncomes.Include(i => i.IncomeType).Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.Assets = await _context.HouseholdAssets.Include(i => i.AssetType).Where(i => i.HouseholdId == vm.Id).ToListAsync();
            vm.Service = await _context.HouseholdServices.Include(i => i.PrimarySchoolNearby).Include(i => i.QuranicSchoolNearBy).Include(i => i.ClinicFrequency).FirstOrDefaultAsync(i => i.HouseholdId == vm.Id);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return RedirectToAction(nameof(Details), new { vm.Id });
        }
        public async Task<IActionResult> Create(int? householdid, int? id)
        {
            if (householdid == null && id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = $"Applicant Data";
            var vm = new CreateHouseholdViewModel();

            if (householdid != null)
            {
                var household = await _context.Households.FindAsync(householdid);
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Household, CreateHouseholdViewModel>();
                }).CreateMapper().Map(household, vm);

                vm.CommunityId = household.CommunityId;
                var community = await _context.Communities.Include(i => i.District.Region).SingleAsync(i => i.Id == vm.CommunityId);
                vm.StateId = community.District.Region.StateId;
                vm.RegionId = community.District.RegionId;
                vm.DistrictId = community.DistrictId;
                vm.HouseholdId = householdid;
                vm.Id = null;
            }
            else if (id != null)
            {
                var household = await _context.Households.FindAsync(id);
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<Household, CreateHouseholdViewModel>();
                }).CreateMapper().Map(household, vm);

                vm.CommunityId = household.CommunityId;
                var community = await _context.Communities.Include(i => i.District.Region).SingleAsync(i => i.Id == vm.CommunityId);
                vm.StateId = community.District.Region.StateId;
                vm.RegionId = community.District.RegionId;
                vm.DistrictId = community.DistrictId;
                vm.Id = id;
                ViewBag.HouseHoldId = id;
            }


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();
            ViewData["IdentityTypeId"] = new SelectList(codes.Where(i => i.ParentCode == "IDType"), "Id", "Description", vm.IdentityTypeId);
            ViewData["PhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.PhoneOwnershipId);
            ViewData["AlternatePhoneOwnershipId"] = new SelectList(codes.Where(i => i.ParentCode == "PhoneOwnership"), "Id", "Description", vm.AlternatePhoneOwnershipId); ViewData["IsApplicantHeadId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHeadId);
            ViewData["IsApplicantHHMemberId"] = new SelectList(boolean, "Id", "Description", vm.IsApplicantHHMemberId);
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description", vm.HasAlternatePhoneId);
            ViewData["ResideInCommunityId"] = new SelectList(boolean, "Id", "Description", vm.ResideInCommunityId);
            ViewData["CommunityResidenceDurationId"] = new SelectList(codes.Where(i => i.ParentCode == "CommunityResidenceDuration"), "Id", "Description", vm.CommunityResidenceDurationId);
            return View(vm);
        }
        [Permission("HOUSEHOLDS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateHouseholdViewModel vm, IFormFile file)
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
                TempData["Message"] = "Update saved successfully";
                var id = await CreateUpdate(vm, file);
                return RedirectToAction(nameof(Roster), new { id });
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

        async Task<int> CreateUpdate(CreateHouseholdViewModel vm, IFormFile file)
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<CreateHouseholdViewModel, Household>();
            });
            var household = await _context.Households.FindAsync(vm.HouseholdId);

            await using var dbContextTransaction = await _context.Database.BeginTransactionAsync();
            var mapper = configuration.CreateMapper();
            configuration.CreateMapper().Map(vm, household);

            household.Id = 0;
            household.TypeId = 3; // Update
            household.CreatedById = User.GetUserId();
            household.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "Pending").Select(i => i.Id).FirstOrDefaultAsync();
            household.WelfareScore = null;
            household.CreatedOn = DateTime.UtcNow;
            if (file != null && file.Length > 0)
            {
                var fileName = $"{household.Srn}_{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                var path = $"{_config.GetSection("DirectorySettings:ImagesUploadsFolder").Value}";
                var stream = new FileStream(path + fileName, FileMode.Create);
                await file.CopyToAsync(stream);
                household.IdentificationPhoto = fileName;
            }

            await _genericService.AddAsync(household);


            var parentId = vm.HouseholdId;
            var update = new HouseholdUpdate
            {
                HouseholdId = (int)parentId,
                UpdateId = household.Id,
                CreatedById = User.GetUserId(),
                CreatedOn = DateTime.UtcNow,
                StatusId = 319 // Pending
            };
            await _genericService.AddAsync(update);

            // Replicate Members
            var members = await _context.HouseholdMembers.Where(i => i.HouseholdId == parentId).ToListAsync();
            var applicantSerial = members.SingleOrDefault(i => i.Id == household.ApplicantId)?.SerialNumber;
            members.ForEach(i => { i.HouseholdId = household.Id; i.Id = 0; });
            await _genericService.AddRangeAsync(members);
            // Replicate Xtics
            var xticts = await _context.HouseholdCharacteristics.FindAsync(vm.HouseholdId);
            xticts.HouseholdId = household.Id;
            await _genericService.AddAsync(xticts);

            // Replicate HouseholdService
            var services = await _context.HouseholdServices.Where(i => i.HouseholdId == vm.HouseholdId).ToListAsync();
            services.ForEach(i => { i.HouseholdId = household.Id; i.Id = 0; });
            await _genericService.AddRangeAsync(services);

            // Replicate Assets
            var assets = await _context.HouseholdAssets.Where(i => i.HouseholdId == vm.HouseholdId).ToListAsync();
            assets.ForEach(i => { i.HouseholdId = household.Id; i.Id = 0; });
            await _genericService.AddRangeAsync(assets);

            // Months Away
            var monthsAway = await _context.HouseholdMonthsAway.Where(i => i.HouseholdId == vm.HouseholdId).ToListAsync();
            monthsAway.ForEach(i => { i.HouseholdId = household.Id; i.Id = 0; });
            await _genericService.AddRangeAsync(monthsAway);

            if (!string.IsNullOrEmpty(applicantSerial))
            {
                var applicant = members.Single(i => i.SerialNumber == applicantSerial);
                household.ApplicantId = applicant.Id;
                applicant.FirstName = vm.FirstName;
                applicant.MiddleName = vm.MiddleName;
                applicant.LastName = vm.LastName;
                applicant.OtherNames = vm.OtherNames;
                applicant.IdentityNumber = vm.IdentityNumber;
                applicant.IdentityTypeId = vm.IdentityTypeId;
                await _context.SaveChangesAsync();
            }

            await dbContextTransaction.CommitAsync();
            return update.UpdateId;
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
            if (!string.IsNullOrEmpty(vm.IdentityNumber) && (await _context.Households.AnyAsync(i => i.IdentityNumber == vm.IdentityNumber && i.Srn != vm.Srn)))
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

                if (file != null && file.Length > 0)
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

            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            var codes = await _context.SystemCodeDetailView.ToListAsync();

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).ToListAsync(), "Id", "Name", vm.RegionId);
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
                MembersCount = await _context.Households.Where(h => h.Id == id).Select(h => h.MembersCount).FirstOrDefaultAsync(),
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
                var srn = await _context.Households.Where(h => h.Id == vm.HouseholdId).Select(h => h.Srn).FirstOrDefaultAsync();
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

            ViewBag.StatusId = await _context.Households.Where(i => i.Id == id).Select(i => i.StatusId).SingleAsync();
            var enumerator = await _context.Enumerators.FirstOrDefaultAsync(i => i.UserId == User.GetUserId());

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

            vm.SourcesOfIncomeIds = await _context.HouseholdIncomes.Where(i => i.HouseholdId == id).Select(i => i.IncomeTypeId).ToListAsync();


            vm.MonthsAway = await _context.HouseholdMonthsAway.Where(i => i.HouseholdId == id)
                  .Select(i => i.MonthId).ToListAsync();
            vm.Assets = await _context.HouseholdAssets.Where(i => i.HouseholdId == id).ToListAsync();

            configuration.CreateMapper().Map(characteristics, vm);
            configuration.CreateMapper().Map(service, vm);

            vm.LiveStock = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").ToListAsync();
            vm.DurableGoods = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").ToListAsync();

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
                    await _genericService.UpdateAsync(householdService);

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
                    TempData["Error"] = "Crud Error" + ex.ToString();
                }
                catch (Exception ex)
                {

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


        private async Task<double> RunWelfareScoreAsync(Household household)
        {

            try
            {

                var characteristics = await _context.HouseholdCharacteristics
                    .Include(i => i.IsIdpHousehold)
                    .Include(i => i.IsNomadHousehold)
                    .Where(i => i.HouseholdId == household.Id).FirstAsync();


                int? category = 0;

                var isIdp = string.Equals(characteristics.IsIdpHousehold.Code, "Yes", StringComparison.InvariantCultureIgnoreCase);
                var isNomad = string.Equals(characteristics.IsNomadHousehold.Code, "Yes", StringComparison.InvariantCultureIgnoreCase);
                //over-write regional model if idp or nomad


                if (isIdp || isNomad)
                {
                    var comparison = isIdp ? "Idp" : "Nomad";
                    category = await _context.SystemCodeDetailView
                                .Where(i => i.ParentCode == "PMTRegionModel" && i.Code.Contains(comparison)).Select(i => i.Id).FirstOrDefaultAsync();
                }
                else
                {
                    category = await _context.Communities.Where(i => i.Id == household.CommunityId).Select(i => i.DesignationId).FirstOrDefaultAsync();

                }

                var parameters = new
                {
                    household = household.Id,
                    category

                };
                var rs = await _genericService.QuerySingleOrDefaultAsync<WelfareStatus>("welfare_score_run", parameters);
                if (rs.Code != 200)
                {
                    TempData["Error"] = $"Welfare Score Ranking Activation for this household has failed.<br />{rs.Msg}";
                }
                else
                {
                    var totalScore = (double)rs.Data.TotalScore;
                    return Math.Exp(totalScore);
                }

            }
            catch (Exception e)
            {
                TempData["Error"] = $"Welfare Score Ranking Activation for this household has failed.<br />{e.ToString()}";
            }


            return -1;
        }



        [Permission("HOUSEHOLDS:ENTRY")]
        public async Task<IActionResult> CompleteUpdate(int id)
        {
            bool hasError = false;
            var info = "";


            if (!await _context.HouseholdMembers.AnyAsync(i => i.HouseholdId == id && i.Relationship.Code == "Self"))
            {
                info += "Household head information missing";
                hasError = true;
            }
            if (await _context.HouseholdMembers.AnyAsync(i => (i.DateOfBirth == null && i.AgeInYears == null) && i.HouseholdId == id))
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
            var household = await _context.Households
                .SingleAsync(i => i.Id == id);
            var membersCount = await _context.HouseholdMembers.CountAsync(i => i.HouseholdId == id);
            if (household.MembersCount != membersCount)
            {
                info += $"<br />No of registered ({membersCount}) does not match the number specified on Household Data Tab ({household.MembersCount})";
                hasError = true;
            }
            if (hasError)
            {
                TempData["Info"] = info;
                return RedirectToAction(nameof(Members), new { id });
            }
            var awaitingReviewId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "HRS" && i.Code == "AR")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
            var surveyConsentedId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "BA" && i.Code == "Yes")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();

            household.StatusId = awaitingReviewId; //Awaiting Review
            household.SurveyConsentedId = surveyConsentedId; // Yes

            var update = await _context.HouseholdUpdates.FirstOrDefaultAsync(i => i.UpdateId == household.Id);
            update.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "US" && i.Code == "AR").Select(i => i.Id).FirstOrDefaultAsync();
            var welfareScrore = await RunWelfareScoreAsync(household);
            if (welfareScrore == -1) // An error occure
                return RedirectToAction(nameof(Complete), new { id = household.Id });
            household.WelfareScore = update.WelfareScore = welfareScrore;

            await _genericService.UpdateAsync(household);
            await _genericService.UpdateAsync(update);
            TempData["MESSAGE"] = "Update completed successfully";


            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> MemberDetails(int? id, HouseholdMemberViewModel vm)
        {
            if (id != null)
            {
                vm.HouseholdMember = await _context.HouseholdMembers.Where(x => x.Id == id).FirstOrDefaultAsync();
            }
            else
            {
                return RedirectToAction("Index");
            }
            return View(vm);
        }

    }
}
