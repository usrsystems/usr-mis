using System.Data.SqlClient;
using System.Net;
using USR.ViewModels.DataSharing;
using USR.ViewModels.PartnerDataRequest;
using static System.Runtime.InteropServices.JavaScript.JSType;
using PermissionAttribute = USR.Services.PermissionAttribute;
namespace USR.Web.Areas.DataShare.Controllers
{
    [Area("DataShare")]
    [Authorize]
    public class DataRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        private readonly IDataRequestService _dataRequestService;
        private readonly UserManager<ApplicationUser> _userManager;
        private static PartnerUser _partnerUser;
        private readonly IDBService _dbService;
        private readonly IEmailService _emailService;
        public DataRequestsController(ApplicationDbContext context, GenericService genericService, IConfiguration config, IWebHostEnvironment environment, IDataRequestService dataRequestService, IDBService dbService, IEmailService emailService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _genericService = genericService;
            _config = config;
            _environment = environment;
            _dataRequestService = dataRequestService;
            _userManager = userManager;
            _dbService = dbService;
            _emailService = emailService;

        }

        public readonly CrfSectionVm[] _sections = new CrfSectionVm[]
        {
            new CrfSectionVm
            {
                SectionName = "1. Survey Information",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "State", Label = "State name" },
                    new CrfFieldDisplayVm { FieldName = "Region", Label = "Region name" },
                    new CrfFieldDisplayVm { FieldName = "District", Label = "District name" },
                    new CrfFieldDisplayVm { FieldName = "CommunityName", Label = "Community name" },
                    new CrfFieldDisplayVm { FieldName = "Address", Label = "Address" },
                    new CrfFieldDisplayVm { FieldName = "ResidesInCommunity", Label = "Does household permanently reside in community" },
                    new CrfFieldDisplayVm { FieldName = "IsNomadicHousehold", Label = "Is household nomadic/pastoralist" },
                    new CrfFieldDisplayVm { FieldName = "AllAdultsLocatedTogether", Label = "All adults located together" },
                }
            },
            new CrfSectionVm
            {
                SectionName = "2. Household Roster",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "NoOfMembers", Label = "No of members"},
                    new CrfFieldDisplayVm { FieldName = "MemberFirstName", Label = "Member first name"},
                    new CrfFieldDisplayVm { FieldName = "MemberMiddleName", Label = "Member middle name"},
                    new CrfFieldDisplayVm { FieldName = "MemberLastName", Label = "Member last name"},
                    new CrfFieldDisplayVm { FieldName = "MemberFourthName", Label = "Member fourth name"},
                    new CrfFieldDisplayVm { FieldName = "NominatedAsAlternateHHHead", Label = "Member nominated as alternate household head"},
                    new CrfFieldDisplayVm { FieldName = "IdentityType", Label = "Unique identity Type"},
                    new CrfFieldDisplayVm { FieldName = "IdentityNumber", Label = "Unique identity number"},
                    new CrfFieldDisplayVm { FieldName = "MotherResidesInHH", Label = "Mother resides in household"},
                    new CrfFieldDisplayVm { FieldName = "MotherSerialNumber", Label = "Mother SRN"},
                    new CrfFieldDisplayVm { FieldName = "FatherResidesInHH", Label = "Father resides in household"},
                    new CrfFieldDisplayVm { FieldName = "FatherSerialNumber", Label = "Father SRN"},
                    new CrfFieldDisplayVm { FieldName = "Sex", Label = "Member sex"},
                    new CrfFieldDisplayVm { FieldName = "DateOfBirth", Label = "Member date of birth"},
                    new CrfFieldDisplayVm { FieldName = "MemberAgeInYears", Label = "Member age in years"},
                    new CrfFieldDisplayVm { FieldName = "MemberAgeInMonths", Label = "Member age in months"},
                    new CrfFieldDisplayVm { FieldName = "Relationship", Label = "Member relationship to household head"},
                    new CrfFieldDisplayVm { FieldName = "RelationshipOther", Label = "Other member relationship"},
                    new CrfFieldDisplayVm { FieldName = "MaritalStatus", Label = "Member marital status"},
                    new CrfFieldDisplayVm { FieldName = "IsPregnant", Label = "Is member pregnant"},
                    new CrfFieldDisplayVm { FieldName = "BiometricConsent", Label = "Member biometric consent"},
                    new CrfFieldDisplayVm { FieldName = "BiometricConsentReasons", Label = "Member biometric consent decline reason"},
                }
            },
            new CrfSectionVm
            {
                SectionName = "3. Education",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "MemberCanRead", Label = "Member can read"},
                    new CrfFieldDisplayVm { FieldName = "MemberCanWrite", Label = "Member can write"},
                    new CrfFieldDisplayVm { FieldName = "IsAttendingSchool", Label = "Member currently attending school"},
                    new CrfFieldDisplayVm { FieldName = "CurrentSchoolLevel", Label = "Member current school level"},
                    new CrfFieldDisplayVm { FieldName = "HasEverAttendedSchool", Label = "Member has ever attended school"},
                    new CrfFieldDisplayVm { FieldName = "HighestSchoolLevel", Label = "Member highest education level"},
                }
            },
            new CrfSectionVm
            {
                SectionName = "4a. Health, Disability and Mortality",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "HasReceivedVaccine", Label = "Member has ever received vaccine"},
                    new CrfFieldDisplayVm { FieldName = "HasDisability", Label = "Member has disability"},
                    new CrfFieldDisplayVm { FieldName = "HasChronicIllness", Label = "Member has chronic illness"},
                    new CrfFieldDisplayVm { FieldName = "HasHealthInsurance", Label = "Member has health insurance"}
                }
            },
            new CrfSectionVm
            {
                SectionName = "5. Employment",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "HasWorkedInMonth", Label = "Member worked in the last 7 days"}, // Ask about EMP 2 and 3
                    new CrfFieldDisplayVm { FieldName = "MonthMainActivity", Label = "Member had a main job in the last 7 days"}, 
                    new CrfFieldDisplayVm { FieldName = "Sector", Label = "Sector member worked in the last 7 days"},
                    new CrfFieldDisplayVm { FieldName = "AgriculturalActivityType", Label = "Member agricultural activity type"},
                    new CrfFieldDisplayVm { FieldName = "IsJobSearching", Label = "Member has actively job searched in the last 7 days"},
                    new CrfFieldDisplayVm { FieldName = "AvailableToWorkImmediately", Label = "Member is available to work immediately"},
                }
            },
            new CrfSectionVm
            {
                SectionName = "6. Child Mortality",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "ExperiencedLossOfChild", Label = "Has experienced loss of a child over the last 2 years"}, // Ask about EMP 2 and 3
                    new CrfFieldDisplayVm { FieldName = "NumberOfChildrenDied", Label = "No of children died during childbirth"}, 
                    new CrfFieldDisplayVm { FieldName = "ExperiencedLossOfWomenDuringDelivery", Label = "Experienced loss of women during delivery"},
                    new CrfFieldDisplayVm { FieldName = "NumberOfWomenDied", Label = "No of women died during childbirth"}
                }
            },
            new CrfSectionVm
            {
                SectionName = "7. Displacement",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "IsIdphousehold", Label = "Is IDP household"},
                    new CrfFieldDisplayVm { FieldName = "YearsDisplaced", Label = "Years displaced"},
                    new CrfFieldDisplayVm { FieldName = "RefugeeStatePreRelocation", Label = "Refugee state pre-relocation"},
                    new CrfFieldDisplayVm { FieldName = "IsLivingInIdpCamp", Label = "Household lives in an IDP camp"},
                    new CrfFieldDisplayVm { FieldName = "IdpCampName", Label = "IDP camp name"},
                    new CrfFieldDisplayVm { FieldName = "IsNonIdpLivingAroundCamp", Label = "Household resides in a host community (among IDPs)"},
                    new CrfFieldDisplayVm { FieldName = "IsHouseholdReturnee", Label = "Returnee household"},
                    new CrfFieldDisplayVm { FieldName = "ReturneeFrom", Label = "Household returning from Somalia or outside"},
                    new CrfFieldDisplayVm { FieldName = "ReturneeState", Label = "Returnee state within Somalia"},
                    new CrfFieldDisplayVm { FieldName = "ReturneeDistrict", Label = "Returnee district within Somalia"},
                    new CrfFieldDisplayVm { FieldName = "ReturneeCountry", Label = "Returnee country (neighboring)"},
                    new CrfFieldDisplayVm { FieldName = "OtherReturneeCountry", Label = "Other returnee country"},
                    new CrfFieldDisplayVm { FieldName = "IsRefugeeHousehold", Label = "Is refugee household"},
                    new CrfFieldDisplayVm { FieldName = "RefugeeOriginCountry", Label = "Refugee country of origin (neighboring)"},
                    new CrfFieldDisplayVm { FieldName = "OtherRefugeeCountry", Label = "Other country of origin"}
                }
            },
            new CrfSectionVm
            {
                SectionName = "8. Housing",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "HouseType", Label = "House Type"},
                    new CrfFieldDisplayVm { FieldName = "HouseOwnership", Label = "House ownership"},
                    new CrfFieldDisplayVm { FieldName = "MainWaterSource", Label = "Main source of drinking water"},
                    new CrfFieldDisplayVm { FieldName = "RainySeasonWaterSourceWalkingTime", Label = "Rainy season water source walking time"},
                    new CrfFieldDisplayVm { FieldName = "DrySeasonWaterSource", Label = "Dry season main water source"},
                    new CrfFieldDisplayVm { FieldName = "WaterSourceOther", Label = "Dry season main water source"},
                    new CrfFieldDisplayVm { FieldName = "MainElectricitySource", Label = "Main source of electricity"},
                    new CrfFieldDisplayVm { FieldName = "ElectricitySourceOther", Label = "Other source of electricity"},
                    new CrfFieldDisplayVm { FieldName = "MainEnergySource", Label = "Main source of energy"},
                    new CrfFieldDisplayVm { FieldName = "EnergySourceOther", Label = "Other source of energy"},
                    new CrfFieldDisplayVm { FieldName = "MainToiletType", Label = "Main toilet type"},
                    new CrfFieldDisplayVm { FieldName = "ToiletOther", Label = "Other toilet type"},
                    new CrfFieldDisplayVm { FieldName = "IsToiletFacilitySharedOther", Label = "Is toilet shared by other households"},
                    new CrfFieldDisplayVm { FieldName = "ToiletFacilitySharedBy", Label = "Number of households other sharing toilet"},
                    new CrfFieldDisplayVm { FieldName = "NumberOfRooms", Label = "Number of rooms in dwelling"},
                    new CrfFieldDisplayVm { FieldName = "RoofType", Label = "Roof material type"},
                    new CrfFieldDisplayVm { FieldName = "RoofOther", Label = "Other roof material type"},
                    new CrfFieldDisplayVm { FieldName = "FloorType", Label = "Floor material type"},
                    new CrfFieldDisplayVm { FieldName = "FloorOther", Label = "Other floor material type"},
                    new CrfFieldDisplayVm { FieldName = "WallType", Label = "Wall material type"},
                    new CrfFieldDisplayVm { FieldName = "WallTypeOther", Label = "Other wall material type"}
                }
            },
            new CrfSectionVm
            {
                SectionName = "9. Household livelihood and sources of income",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "SourcesOfIncome", Label = "Sources of income"},
                    new CrfFieldDisplayVm { FieldName = "OtherIncomeSources", Label = "Other sources of income"},
                    new CrfFieldDisplayVm { FieldName = "ReceivesHumanitarianAid", Label = "Receives humanitarian aid"},
                    new CrfFieldDisplayVm { FieldName = "DigitalPaymentsPhoneNumber", Label = "Humanitarian aid phone number"},
                    new CrfFieldDisplayVm { FieldName = "PurchasesUsingMobilePhoneNumber", Label = "Any member purchases using mobile money"},
                    new CrfFieldDisplayVm { FieldName = "MainSourceOfIncome", Label = "Main source of income"},
                    // new CrfFieldDisplayVm { FieldName = "IsNomadicHousehold", Label = "Is Nomadic Household"}, // ask
                    new CrfFieldDisplayVm { FieldName = "EngagedInFishing", Label = "Engaged in fishing"}
                }
            },
            new CrfSectionVm
            {
                SectionName = "10. Household assets",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "HasLandAccess", Label = "Has agricultural land"},
                    new CrfFieldDisplayVm { FieldName = "NumberOfPlots", Label = "No of agricultural plots"},
                    new CrfFieldDisplayVm { FieldName = "TotalPlotsArea", Label = "Total agricultural plots area"},
                    new CrfFieldDisplayVm { FieldName = "UnitOfMeasure", Label = "Unit of measure"},
                    new CrfFieldDisplayVm { FieldName = "HasNonAgriculturalLand", Label = "Has non-pastoral and non-agricultural land"}, // ask about hh46
                    new CrfFieldDisplayVm { FieldName = "HasRealEstate", Label = "Has real estate"},
                    new CrfFieldDisplayVm { FieldName = "HouseHoldRaiseLivestock", Label = "Owns livestock or poultry"},
                    new CrfFieldDisplayVm { FieldName = "LivestockOrPoultry", Label = "Type of livestock or poultry"},
                    new CrfFieldDisplayVm { FieldName = "HouseHoldHasDurableGoods", Label = "HouseHold has durable goods"},
                    new CrfFieldDisplayVm { FieldName = "DurableGoods", Label = "Durable goods"},
                }
            },
            new CrfSectionVm
            {
                SectionName = "11. Access to Services",
                CrfFields = new CrfFieldDisplayVm[]
                {
                    new CrfFieldDisplayVm { FieldName = "WalkingTimeToNearbyPrimarySchool", Label = "Walking time to nearby non-Qur'anic primary school"},
                    new CrfFieldDisplayVm { FieldName = "PrimarySchoolNearby", Label = "Qur'anic primary school within a 30 minute walk?"},
                    new CrfFieldDisplayVm { FieldName = "WalkingTimeToNearbyHealthFacility", Label = "Walking time (one way) to nearby health facility"}, // ask. WalkingTimeToNearbyHealthFacility / HealthFacilityTravelTime
                    new CrfFieldDisplayVm { FieldName = "HealthFacilityDistance", Label = "Distance (km) to the nearest health facility"},
                    new CrfFieldDisplayVm { FieldName = "ClinicVisitsFrequency", Label = "Mobile health provider unit visits frequency?"},
                }
            }
        };

        [Permission("DATA REQUESTS:VIEW")]
        public async Task<IActionResult> Index(DataRequestListViewModel vm)
        {
            ViewData["DataFormatId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            Expression<Func<DataRequest, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.PartnerName))
            {
                filter = filter.And(i => i.Partner.PartnerName.ToLower().Contains(vm.PartnerName.ToLower()));
            }

            if (vm.DataFormatId.HasValue)
            {
                filter = filter.And(i => i.DataFormatId == vm.DataFormatId.Value);
            }

            if (vm.StatusId.HasValue)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId.Value);
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            //check if logged in user is a partner user
            var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            _partnerUser = await _context.PartnerUsers.Include(p => p.Partner).Where(p => p.UserId == currentUser.Id).FirstOrDefaultAsync();

            if (currentUser != null)
            {
                if (_partnerUser != null)
                {
                    ViewData["IsPartnerUser"] = true;
                    //get requests for the logged in partner
                    filter = filter.And(r => r.PartnerId == _partnerUser.PartnerId);
                }
                vm.DataRequests = await _context.DataRequests
                    .Include(s => s.Status)
                    .Include(x => x.CRFFormatType)
                    .Include(x => x.DataType)
                    .Include(x => x.ExludePreviousHouseholds)
                    .Include(x => x.DataUrgency)
                    .Include(p => p.Partner)
                    .Include(r => r.DataFormat)
                    .Where(filter)
                    .OrderByDescending(x => x.Id)
                    .ToPagedListAsync(page, pageSize);
                return View(vm);
            }

            return RedirectToAction(nameof(Index), "Home", new { area = "" });
        }

        [Permission("DATA REQUESTS:VIEW")]
        public async Task<IActionResult> SharedHouseholds(DataRequestHouseholdViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            Expression<Func<DataRequestHousehold, bool>> filter = x => true;

            vm.PartnerId = User.GetPartnerId();

            if (!string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                filter = filter.And(i => i.Household.PhoneNumber == vm.PhoneNumber);
            }

            if (!string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Household.Srn == vm.Srn);
            }

            if (vm.DistrictId != null && vm.DistrictId > 0)
            {
                filter = filter.And(i => i.Household.Community.DistrictId == vm.DistrictId);
            }
            if (vm.StateId != null && vm.StateId > 0)
            {
                filter = filter.And(i => i.Household.Community.District.Region.StateId == vm.StateId);
            }
            if (vm.CommunityId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.Household.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null && vm.RegionId > 0)
            {
                filter = filter.And(i => i.Household.District.RegionId == vm.RegionId);
            }

            if (vm.PartnerId != null && vm.PartnerId > 0)
            {
                filter = filter.And(i => i.DataRequest.PartnerId == vm.PartnerId);
            }

            if (vm.DataRequestId != null && vm.DataRequestId > 0)
            {
                filter = filter.And(i => i.DataRequest.Id == vm.DataRequestId);
            }


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            vm.SharedHouseholds = await _context.DataRequestHouseholds
                .Include(d => d.DataRequest.Partner)
                .Include(p => p.Household)
                .Include(p => p.Household.Community.District.Region.State)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }



        [Permission("DATA REQUESTS:VIEW")]
        public async Task<IActionResult> ApprovedHouseholds(DataRequestHouseholdViewModel vm)
        {

            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            Expression<Func<DataRequestHousehold, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                filter = filter.And(i => i.Household.PhoneNumber == vm.PhoneNumber);
            }

            if (!string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Household.Srn == vm.Srn);
            }

            if (vm.DistrictId != null && vm.DistrictId > 0)
            {
                filter = filter.And(i => i.Household.Community.DistrictId == vm.DistrictId);
            }
            if (vm.StateId != null && vm.StateId > 0)
            {
                filter = filter.And(i => i.Household.Community.District.Region.StateId == vm.StateId);
            }
            if (vm.StateId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.Household.CommunityId == vm.CommunityId);
            }


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            filter = filter.And(d => d.DataRequestId == vm.Id);

            vm.DataRequestHouseholds = await _context.DataRequestHouseholds
                .Include(d => d.DataRequest)
                .Include(p => p.Household)
                .Include(p => p.Household.Community.District.Region.State)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        [Permission("DATA REQUESTS:VIEW")]
        public async Task<IActionResult> Details(int id, DataRequestViewModel viewModel)
        {
            var dataRequest = await _context.DataRequests
                .Include(d => d.DataRequestDetails)
                .Include(d => d.CRFFormatType)
                .Include(d => d.DataType)
                .Include(d => d.DataFormat)
                .Include(d => d.ExludePreviousHouseholds)
                .Include(d => d.WelfareScoreExpression)
                .Include(p => p.Partner)
                .Where(d => d.Id == id)
                .FirstOrDefaultAsync();

            viewModel.Id = dataRequest.Id;
            viewModel.DataFormatId = dataRequest.DataFormatId;
            viewModel.DataTypeId = dataRequest.DataTypeId;
            viewModel.ExludePreviousHouseholdsId = dataRequest.ExludePreviousHouseholdsId;
            viewModel.WelfareScoreExpressionId = dataRequest.WelfareScoreExpressionId;
            viewModel.WelfareScore = dataRequest.WelfareScore;
            viewModel.WelfareScore2 = dataRequest.WelfareScore2;
            viewModel.Remarks = dataRequest.Remarks;
            viewModel.Partner = dataRequest.Partner;

            var dataRequestDetails = dataRequest.DataRequestDetails;
            foreach (var detail in dataRequestDetails)
            {
                var property = typeof(DataRequestViewModel).GetProperty(detail.DataField);
                if (property != null)
                {
                    try
                    {
                        object convertedValue = Convert.ChangeType(detail.DataValueOne, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType);
                        property.SetValue(viewModel, convertedValue);
                    }
                    catch (Exception ex)
                    {
                        // Optional: log or handle type mismatch errors
                        Console.WriteLine($"Failed to set {detail.DataField}: {ex.Message}");
                    }
                }
            }

            var requestedFields = await _context.DataRequestFields.Include(d => d.DataRequest).Where(d => d.DataRequestId == id).ToListAsync();
            if (requestedFields != null && requestedFields.Any())
            {
                viewModel.SelectedColumns = requestedFields.Select(d => d.FieldName).ToArray();
            }
            else
            {
                viewModel.SelectedColumns = new string[] { };
            }


            var codes = await _context.SystemCodeDetailView.ToListAsync();
            var boolean = codes.Where(i => i.ParentCode == "BA").ToList();
            ViewData["ExludePreviousHouseholdsId"] = new SelectList(boolean, "Id", "Description",viewModel.ExludePreviousHouseholdsId);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", viewModel.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", viewModel.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", viewModel.DistrictId);
            ViewData["IsMalnutritionedId"] = new SelectList(boolean, "Id", "Description", viewModel.IsMalnutritionedId);
            ViewData["HasHealthInsuranceId"] = new SelectList(boolean, "Id", "Description", viewModel.HasHealthInsuranceId);
            ViewData["HasReceivedVaccineId"] = new SelectList(boolean, "Id", "Description", viewModel.HasReceivedVaccineId);
            ViewData["HasChronicIllnessId"] = new SelectList(boolean, "Id", "Description", viewModel.HasChronicIllnessId);
            ViewData["HasDisabilityId"] = new SelectList(boolean, "Id", "Description", viewModel.HasDisabilityId);
            ViewData["IsPregnantLactatingId"] = new SelectList(boolean, "Id", "Description", viewModel.IsPregnantId);
            ViewData["IsAttendingSchoolId"] = new SelectList(boolean, "Id", "Description", viewModel.IsAttendingSchoolId);
            ViewData["MemberCanWriteId"] = new SelectList(boolean, "Id", "Description", viewModel.MemberCanWriteId);
            ViewData["MemberCanReadId"] = new SelectList(boolean, "Id", "Description", viewModel.MemberCanReadId);
            ViewData["OwnsDurable"] = new SelectList(boolean, "Id", "Description", viewModel.DurableGoodId);
            ViewData["OwnsLivestock"] = new SelectList(boolean, "Id", "Description", viewModel.HasLivestockId);
            ViewData["Livestock"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.LivestockId);
            ViewData["Durable"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.TypeOfDurableGood);
            ViewData["PrimarySchool"] = new SelectList(boolean, "Id", "Description", viewModel.PrimarySchoolNearbyId);
            ViewData["QuranicSchoolNearBy"] = new SelectList(boolean, "Id", "Description", viewModel.QuranicSchoolNearById);
            ViewData["HealthFacilityTravelTime"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Village Clinic Visit Frequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HealthFacilityTravelTimeId);
            ViewData["AllSourceOfIncome"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.SourceOfIncomeId);
            ViewData["MaritalStatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Mas").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.MaritalStatusId);
            ViewData["IsFatherResidentId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.IsFatherResidentId);
            ViewData["IsMotherResidentId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.IsMotherResidentId);
            ViewData["RelationshipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Relationship").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.RelationshipId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.SexId);
            ViewData["PhoneOwnershipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PhoneOwnership").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IdentityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "IDType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.IdentityTypeId);
            ViewData["BooleanAnswerId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["CurrentSchoolLevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SL").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.CurrentSchoolLevelId);
            ViewData["MonthsAway"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Months").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.MonthsAway);
            ViewData["HouseTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HouseTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HouseTypeId);
            ViewData["HouseOwnershipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HouseOwnership").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HouseOwnershipId);
            ViewData["WaterSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSource").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.WaterSourceId);
            ViewData["ElectricitySourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Electricity source").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.ElectricitySourceId);
            ViewData["EnergySourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CES").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.EnergySourceId);
            ViewData["ToiletId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Toilet Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.ToiletId);
            ViewData["SectorId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sector").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.SectorId);
            ViewData["MonthMainActivityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Employment Activities").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.MonthMainActivityId);
            ViewData["HasWorkedInMonthId"] = new SelectList(boolean, "Id", "Description", viewModel.HasWorkedInMonthId);
            ViewData["DataTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DRDT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.DataTypeId);
            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description", viewModel.IsIdpHouseholdId);
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description", viewModel.HasLandAccessId);
            ViewData["HasLivestockId"] = new SelectList(boolean, "Id", "Description", viewModel.HasLivestockId);
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description", viewModel.ChangeLivingArrangementId);
            ViewData["ToiletFacilitySharedBy"] = new SelectList(boolean, "Id", "Description", viewModel.ToiletFacilitySharedBy);
            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description", viewModel.HasToiletFacilityId);
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description", viewModel.IsNonIdpLivingAroundCampId);
            ViewData["IsJobSearchingId"] = new SelectList(boolean, "Id", "Description", viewModel.IsJobSearchingId);
            ViewData["DataFormatId"] = new SelectList(await _context.DataSharingFormatView.Where(i => i.PartnerTypeId == dataRequest.Partner.PartnerTypeId).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.DataFormatId);
            ViewData["DataTypeId"] = new SelectList(await _context.PartnerDataTypeView.Where(i => i.PartnerTypeId == dataRequest.Partner.PartnerTypeId).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.DataTypeId);
            ViewData["CRFFormatTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFFormatType" && x.Code == "PartialCRFFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.CRFFormatTypeId);
            ViewData["DataUrgencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "DATAREQUESTURGENCY").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description",viewModel.DataUrgencyId);
            ViewData["WelfareScoreExpressionId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "WELFARESCOREEXPRESSIONS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.WelfareScoreExpressionId);
            ViewData["HasEverAttendedSchoolId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SCHOOLATTENDACE").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HasEverAttendedSchoolId);
            ViewData["HighestSchoollevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SL").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description",viewModel.HasEverAttendedSchoolId);
            ViewData["DisabilityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DisabilityTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.DisabilityTypeId);
            ViewData["IsLactatingId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HasDisabilityId);
            ViewData["ClinicFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Village Clinic Visit Frequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.ClinicFrequencyId);
            ViewData["WorkedInOwnHouseholdFarmingId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MAINACTIVITYINTENTION").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.WorkedInOwnHouseholdFarmingId);
            ViewData["RefugeeCountryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RefugeeCountry").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.RefugeeCountryId);
            ViewData["DrySeasonSameAsRainySeasonWaterSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSource").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.WaterSourceId);
            ViewData["LightingSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "LightingSource").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.LightingSourceId);
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description", viewModel.AnyMemberFishId);
            ViewData["PrimarySchoolWalkingTimeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Health Facility Travel Time").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.HealthFacilityTravelTimeId);
            ViewData["HouseholdReturneeFromId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ReturneeFrom").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", viewModel.ReturneeFromId);

            return View(viewModel);
        }

        [Permission("DATA REQUESTS:VIEW")]
        public async Task<IActionResult> Download(int id)
        {
            var dataRequest = await _context.DataRequests.Include(d => d.Partner).Where(d => d.Id == id).FirstOrDefaultAsync();

            if (dataRequest == null)
            {
                return NotFound(); // Return 404 if the request is not found
            }

            var filePath = $"{_config.GetSection("DirectorySettings:SharedFilesFolder").Value}";
            filePath = filePath + dataRequest.FileName;

            if (System.IO.File.Exists(filePath))
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                return File(fileBytes, "application/x-rar-compressed", dataRequest.FileName);
            }
            else
            {

                TempData["Error"] = "The generated data request file is missing. Please contact system administrator";
                return RedirectToAction(nameof(Index));
            }
        }


        [Permission("DATA REQUESTS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            //check if logged in user is a partner user
            _partnerUser = await _context.PartnerUsers.Include(p => p.Partner).Where(p => p.UserId == User.GetUserId()).FirstOrDefaultAsync();

            if (_partnerUser == null)
            {
                TempData["Info"] = "Only partners can request data";
                return RedirectToAction(nameof(Index));
            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            ViewData["CRFFormatTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFFormatType" && x.Code == "PartialCRFFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            ViewData["DataUrgencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "DATAREQUESTURGENCY").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            ViewData["WelfareScoreExpressionId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "WELFARESCOREEXPRESSIONS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            var boolean = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").ToListAsync();
            ViewData["ExludePreviousHouseholdsId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsIdpHouseholdId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasLandAccessId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasLivestockId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ChangeLivingArrangementId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ToiletFacilitySharedBy"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasToiletFacilityId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsNonIdpLivingAroundCampId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsLivingInIdpCampId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsJobSearchingId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasHealthInsuranceId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasReceivedVaccineId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasChronicIllnessId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasDisabilityId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsPregnantLactatingId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsAttendingSchoolId"] = new SelectList(boolean, "Id", "Description");
            ViewData["MemberCanWriteId"] = new SelectList(boolean, "Id", "Description");
            ViewData["MemberCanReadId"] = new SelectList(boolean, "Id", "Description");
            ViewData["OwnsDurable"] = new SelectList(boolean, "Id", "Description");
            ViewData["OwnsLivestock"] = new SelectList(boolean, "Id", "Description");
            ViewData["LivestockId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Livestock").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["Durable"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Durable").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["PrimarySchool"] = new SelectList(boolean, "Id", "Description");
            ViewData["QuranicSchoolNearBy"] = new SelectList(boolean, "Id", "Description");
            ViewData["HealthFacilityTravelTime"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Village Clinic Visit Frequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AllSourceOfIncome"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["MaritalStatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Mas").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsFatherResidentId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsMotherResidentId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RelationshipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Relationship").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["PhoneOwnershipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PhoneOwnership").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IdentityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "IDType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsPregnantId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsLactatingId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["BooleanAnswerId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["CurrentSchoolLevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SL").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["MonthsAway"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Months").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HouseTypes").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseOwnershipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HouseOwnership").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["WaterSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSource").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ElectricitySourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Electricity source").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["EnergySourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CES").Select(i => new { i.Id, i.Description }).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ToiletId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Toilet Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SectorId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sector").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["MonthMainActivityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Employment Activities").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HasWorkedInMonthId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ApplicantRelationshipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "APPLICANTRELATIONSHIP").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasAlternatePhoneId"] = new SelectList(boolean, "Id", "Description");
            ViewData["WhoOwnsAlternatePhoneId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PhoneOwnership").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ApplicantHouseholdHeadId"] = new SelectList(boolean, "Id", "Description");
            ViewData["WhoOwnsAlternatePhoneId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PhoneOwnership").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ResidesCommunityId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ResidesCommunityId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ResidesCommunityDurationId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CommunityResidenceDuration").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["MemberConsentBiometricId"] = new SelectList(boolean, "Id", "Description");
            ViewData["MemberConsentBiometricId"] = new SelectList(boolean, "Id", "Description");
            ViewData["BiometricConsentReasonsId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ConsentReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsApplicantHouseholdMemberId"] = new SelectList(boolean, "Id", "Description");
            ViewData["MemberNominatedasAlternateHHHeadId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsApplicantHouseholdMemberId"] = new SelectList(boolean, "Id", "Description");
            ViewData["LostChildrenUnder5YearsId"] = new SelectList(boolean, "Id", "Description");
            ViewData["WomanDiedDuringBirthId"] = new SelectList(boolean, "Id", "Description");
            ViewData["IsAttendingSchoolId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SCHOOLATTENDACE").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HasEverAttendedSchoolId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SCHOOLATTENDACE").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HighestSchoollevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "SL").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AgriculturalActivityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AgricultureActivities").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["YearsDisplacedId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "IDPYears").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["OriginStateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["IdpCampId"] = new SelectList(await _context.IDPCamps.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["OriginDistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Name");
            ViewData["IsHouseholdReturneeId"] = new SelectList(boolean, "Id", "Name");
            ViewData["HouseholdReturneeStateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["HouseholdReturneeDistrictId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["HouseholdReturneeDistrictId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["HouseholdReturneeCountryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ReturneeCountry").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsRefugeeId"] = new SelectList(boolean, "Id", "Description");
            ViewData["WaterSourceTimeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSourceTime").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DrySeasonSameAsRainySeasonWaterSourceId"] = new SelectList(boolean, "Id", "Description");
            ViewData["DrySeasonWaterSourceTimeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSourceTime").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["FloorMaterialId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "FloorMaterial").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoofMaterialId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RoofMaterial").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoofMaterialId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RoofMaterial").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["WallTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WallMaterials").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SourceOfIncomeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["MainIncomeSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AgriculturalLandUnitOfMeasureId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "UnitOfMeasure").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HasPatoralLandAccessId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HasNonPatoralLandAccessId"] = new SelectList(boolean, "Id", "Description");
            ViewData["HouseHoldRaiseLivestockId"] = new SelectList(boolean, "Id", "Description");
            ViewData["ClinicFrequencyId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Village Clinic Visit Frequency").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["WorkedInOwnHouseholdFarmingId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MAINACTIVITYINTENTION").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RefugeeCountryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RefugeeCountry").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DrySeasonSameAsRainySeasonWaterSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "WaterSource").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["LightingSourceId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "LightingSource").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AnyMemberFishId"] = new SelectList(boolean, "Id", "Description");
            ViewData["PrimarySchoolWalkingTimeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Health Facility Travel Time").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseholdReturneeFromId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ReturneeFrom").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DisabilityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DisabilityTypes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");




            ViewData["DataFormatId"] = new SelectList(await _context.DataSharingFormatView
                .Where(i => i.PartnerTypeId == _partnerUser.Partner.PartnerTypeId)
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DataTypeId"] = new SelectList(await _context.PartnerDataTypeView
                .Where(i => i.PartnerTypeId == _partnerUser.Partner.PartnerTypeId)
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            

            var viewModel = new DataRequestViewModel { 
                Partner = _partnerUser.Partner,
                CrfSections = _sections
            };
            return View(viewModel);
        }

        [Permission("DATA REQUESTS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DataRequestViewModel vm)
        {
            try
            {
                var crfformattype = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFFormatType" && x.Code == "PartialCRFFormat").FirstOrDefaultAsync();
                var aggregatedata = await _context.SystemCodeDetails.Where(c => c.Code == "NID").FirstOrDefaultAsync();
                vm.CrfSections = _sections;

                if (vm.DataTypeId < 0)
                {
                    TempData["Error"] = "Please select the required data type.";
                    return View(vm);
                }

                if (vm.DataFormatId < 1)
                {
                    TempData["Error"] = "Please select the required data format";
                    return View(vm);
                }

                if (vm.CRFFormatTypeId < 1)
                {
                    TempData["Error"] = "Please select the required CRF Form Format Type";
                    return View(vm);
                }

                if (crfformattype.Code == "PartialCRFFormat" && vm.SelectedColumns == null)
                {
                    TempData["Error"] = "Please select the required CRF Form Fields/Columns to be provided";
                    return View(vm);
                }

                var statusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "DataRequestStatus" && i.Code == "Pending")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();


                var queryJson = JsonConvert.SerializeObject(vm);

                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    HouseholdQueryJson = queryJson
                };

                var apiresponse = await _genericService.QuerySingleOrDefaultAsync<int>("PreviewHouseholdDataRequest", parameterList, 0).ConfigureAwait(false);
                if (apiresponse.Code == 200)
                {
                    if (apiresponse.Data > 0)
                    {

                        List<DataRequestDetail> allDataRequestFilters = new();

                        // Get all properties of the object
                        var filteredItems = FilterObjectByValues(vm);
                        foreach (var property in filteredItems)
                        {
                            string propertyName = property.Key;
                            object propertyValue = property.Value;
                            if (propertyName != "SelectedFields" && propertyName != "SelectedFilters" && propertyName != "SelectedColumns"
                                && propertyName != "Remarks" && propertyName != "DataFormatId" && propertyName != "DataTypeId" && propertyName != "ExludePreviousHouseholdsId")
                            {
                                var datavalue = propertyValue.ToString();

                                if (propertyValue is string[] stringArray)
                                {
                                    datavalue = "[" + string.Join(",", stringArray.Select(s => $"{s}")) + "]";
                                }
                                var dataRequestDetail = new DataRequestDetail
                                {
                                    DataField = propertyName,
                                    DataOperator = "=",
                                    DataValueOne = datavalue
                                };
                                allDataRequestFilters.Add(dataRequestDetail);
                            }
                        }

                        if(allDataRequestFilters.Count < 3)
                        {
                            TempData["Error"] = "Please select required filters. Data request Filters are missing";
                            return View(vm);
                        }


                        var dataRequest = new DataRequestJsonViewModel
                        {
                            PartnerId = _partnerUser.PartnerId,
                            DataFormatId = vm.DataFormatId,
                            DataTypeId = vm.DataTypeId,
                            Remarks = vm.Remarks,
                            StatusId = statusId,
                            TargetHouseholds = vm.TargetHouseholds,
                            HouseholdsQueryResults = apiresponse.Data,
                            CreatedById = User.GetUserId(),
                            DataUrgencyId = vm.DataUrgencyId,
                            ExludePreviousHouseholdsId = vm.ExludePreviousHouseholdsId,
                            WelfareScoreExpressionId = vm.WelfareScoreExpressionId,
                            WelfareScore2 = vm.WelfareScore2,
                            WelfareScore = vm.WelfareScore,
                            CreatedOn = DateTime.UtcNow,
                            CRFFormatTypeId = crfformattype.Id,
                            SelectedColumns = vm.SelectedColumns,
                            DataRequestDetails = allDataRequestFilters
                        };


                        var datarequestqueryJson = JsonConvert.SerializeObject(dataRequest);
                        var datarequestparameterList = new
                        {
                            UserId = User.GetUserId(),
                            DataRequestJson = datarequestqueryJson
                        };

                        var response = await _genericService.QuerySingleOrDefaultAsync<int>("AddEditHouseholdDataRequest", datarequestparameterList, 0);
                        if (response.Code == 200)
                        {
                            //notify partner
                            await SendRequestReceivedNotification(_partnerUser.Email);
                            TempData["MESSAGE"] = "Your Data request has been received and is being processed. You will receive an email once the process is complete.";
                            TempData["KEY"] = "Success";
                        }
                        else
                        {
                            TempData["Error"] = "There was and error requesting data. Please try again later \n" + apiresponse.Msg;
                            TempData["KEY"] = "Error";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "There is no data found for the selected filters. The data with the provided filters could not be found. Please try again later \n" + apiresponse.Msg;
                        TempData["KEY"] = "Warning";
                    }
                }
                else
                {
                    TempData["Error"] = "There was an issue previewing your records \n" + apiresponse.Msg;
                    TempData["KEY"] = "Error";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was an issue submitting data requests \n" + ex.Message;
                TempData["KEY"] = "Error";
                ElmahExtensions.RaiseError(ex);
                return RedirectToAction(nameof(Index));
            }
        }
        public static bool CheckContainsSubstring(string commaSeparatedString, string searchString)
        {
            // Split the comma-separated string into an array
            string[] items = commaSeparatedString.Split(',');

            // Check if the array contains the searchString
            return Array.Exists(items, item => item.Trim() == searchString);
        }
        public static IEnumerable<KeyValuePair<string, object>> FilterObjectByValues(object obj)
        {
            var filteredItems = new List<KeyValuePair<string, object>>();

            if (obj != null)
            {
                var type = obj.GetType();
                var properties = type.GetProperties();

                foreach (var property in properties)
                {
                    var value = property.GetValue(obj);

                    if (value != null && !value.Equals(0))
                    {
                        filteredItems.Add(new KeyValuePair<string, object>(property.Name, value));
                    }
                }
            }

            return filteredItems;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DATA REQUESTS:VIEW")]
        public async Task<JsonResult> Preview(DataRequestViewModel viewModel)
        {
            var queryJson = JsonConvert.SerializeObject(viewModel);
            var parameterList = new
            {
                UserId = User.GetUserId(),
                HouseholdQueryJson = queryJson
            };

            var response = await _genericService.QuerySingleOrDefaultAsync<int>("PreviewHouseholdDataRequest", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                return new JsonResult(new { recordsTotal = response.Data });
            }
            else
            {
                return new JsonResult(new { recordsTotal = response.Data });
            }
        }

        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> Reject(int id)
        {
            var dataRequest = await _context.DataRequests.Include(d => d.DataRequestDetails).Include(s => s.DataFormat).Include(s => s.Status).Include(p => p.Partner).Where(d => d.Id == id).FirstOrDefaultAsync();

            var viewModel = new DataRequestViewModel
            {
                Id = dataRequest.Id,
                Partner = dataRequest.Partner,
                DataRequest = dataRequest
            };

            ViewData["DataFormatId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Where(c => c.Code == "Rejected").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(viewModel);
        }



        [HttpGet]
        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> GenerateFile(int id)
        {
            var dataRequest = await _context.DataRequests
                .Include(d => d.DataRequestDetails)
                .Include(s => s.DataFormat)
                .Include(s => s.Status)
                .Include(p => p.Partner)
                .Where(d => d.Id == id)
                .FirstOrDefaultAsync();

            var viewModel = new DataRequestViewModel
            {
                Id = dataRequest.Id,
                Partner = dataRequest.Partner,
                DataRequest = dataRequest
            };

            return View(viewModel);
        }


        [HttpPost]
        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> GenerateFile(DataRequestViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var datarequest = await _context.DataRequests
                        .Include(r => r.Partner)
                        .Include(x=>x.CreatedBy)
                        .Include(r => r.DataFormat)
                        .FirstOrDefaultAsync(i => i.Id == viewModel.Id);

                    if (datarequest == null)
                    {
                        return NotFound();
                    }

                    var parterUser = await _context.PartnerUsers
                        .Include(x => x.User)
                        .Where(p => p.UserId == datarequest.CreatedById)
                        .FirstOrDefaultAsync();

                    var conString = _dbService.DBConnection();
                    var connection = new SqlConnectionStringBuilder(conString);
                    var userId = User.GetUserId();
                    var inputParameters = new
                    {
                        Id = datarequest.Id,
                        UserId = userId,
                        FilePath = _config.GetSection("DirectorySettings:SharedFilesFolder").Value,
                        DBServer = connection.DataSource,
                        DBName = connection.InitialCatalog,
                        DBUser = connection.UserID,
                        DBPassword = connection.Password
                    };

                    var apiresponse = await _genericService.QuerySingleOrDefaultAsync<ApiStatus>("GenerateDataRequestFile", inputParameters, 0).ConfigureAwait(false);
                    if (apiresponse.Code == 200)
                    {
                        //access the file details
                        var requestreponse = await _context.DataRequests.Where(i => i.Id == viewModel.Id).FirstOrDefaultAsync();

                        TempData["MESSAGE"] = "Data Request file has been generated successfully";
                        TempData["KEY"] = "success";

                        var emailModel = new EmailViewModel<DataRequestApprovalEmail>
                        {
                            To = parterUser.Email,
                            Subject = "Data Request Approval",
                            Email = new DataRequestApprovalEmail
                            {
                                UserName = parterUser.User.FullName,
                                Title = $"Data Request Password",
                                PortalLink = _config.GetSection("HostingSettings:SystemName").Value,
                                Password = requestreponse.FilePassword,
                                FileName = requestreponse.FileName,
                                PortalName = _config.GetSection("HostingSettings:SystemName").Value
                            }
                        };
                        await _emailService.SendEmailAsync(emailModel);


                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Error"] = "Data Request  file could not be generated successfully \n" + apiresponse.Msg;
                        TempData["KEY"] = "Error";
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = "Data Request could not be generated successfully\n" + ex.Message.ToString();
                TempData["KEY"] = "Error";
            }

            return RedirectToAction(nameof(Index));
        }

        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> PreviewHouseholds(int id, DataRequestPreviewViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);


            var dataRequest = await _context.DataRequests.Include(d => d.DataRequestDetails).Include(s => s.DataFormat).Include(s => s.Status).Include(p => p.Partner).Where(d => d.Id == id).FirstOrDefaultAsync();

            if (dataRequest == null)
            {
                return NotFound();
            }

            var inputParameters = new
            {
                Id = dataRequest.Id,
                UserId = User.GetUserId()
            };
            var apiresponse = await _genericService.QueryAsync<DataRequestPreviewViewModel>("GetPreviewDataRequestHouseholds", inputParameters, 0);
            if (apiresponse.Code == 200)
            {

                vm.DataRequestPreview = apiresponse.Data.ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "Households could not be found \n" + apiresponse.Msg;
                TempData["KEY"] = "Error";
            }
            return View(vm);
        }


        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> Approve(int id)
        {
            var dataRequest = await _context.DataRequests
                .Include(d => d.DataRequestDetails)
                .Include(x => x.DataUrgency)
                .Include(x => x.CRFFormatType)
                .Include(x => x.WelfareScoreExpression)
                .Include(s => s.DataFormat)
                .Include(x => x.DataType)
                .Include(x => x.ExludePreviousHouseholds)
                .Include(s => s.Status)
                .Include(p => p.Partner)
                .Where(d => d.Id == id).FirstOrDefaultAsync();

            var datarequestfields = await _context.DataRequestFields.Where(d => d.DataRequestId == id).ToListAsync();

            var viewModel = new DataRequestViewModel
            {
                Id = dataRequest.Id,
                Partner = dataRequest.Partner,
                DataRequest = dataRequest,
                DataRequestFields = datarequestfields
            };


            var parameterList = new
            {
                Id = dataRequest.Id,
                UserId = User.GetUserId()
            };
            var response = await _genericService.QueryAsync<GeoViewCommunity>("GetDataRequestGeolocations", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                viewModel.DataRequestGeolocations = response.Data.ToList();
            }
            ViewData["DataFormatId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Where(c => c.Code == "Approved").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["WelfareScoreExpressionId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "WELFARESCOREEXPRESSIONS").ToListAsync(), "Id", "Description");
            ViewData["CRFFormatTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "CRFFormatType").ToListAsync(), "Id", "Description");

            return View(viewModel);
        }


        [Permission("DATA REQUESTS:APPROVAL")]
        public async Task<IActionResult> Approval(DataRequestViewModel viewModel)
        {
            try
            {
                // columns must be atleast 1
                if(viewModel.SelectedColumns.Length < 1)
                {
                    TempData["Error"] = "Please select the required CRF Form Fields/Columns to be provided";
                    return RedirectToAction(nameof(Approve),new {id = viewModel.Id});
                }

                if (ModelState.IsValid)
                {
                    var existingDataRequest = await _context.DataRequests
                        .Include(d => d.DataRequestDetails)
                        .Include(x => x.DataUrgency)
                        .Include(x => x.WelfareScoreExpression)
                        .Include(s => s.DataFormat)
                        .Include(x => x.DataType)
                        .Include(x => x.ExludePreviousHouseholds)
                        .Include(s => s.Status)
                        .Include(p => p.Partner)
                        .FirstOrDefaultAsync(i => i.Id == viewModel.Id);
                    if (existingDataRequest == null)
                    {
                        return NotFound();
                    }

                    var parameterList = new
                    {
                        Id = existingDataRequest.Id,
                        StatusId = viewModel.StatusId,
                        ApprovalNotes = viewModel.StatusChangeRemarks,
                        WelfareScoreExpressionId = viewModel.WelfareScoreExpressionId,
                        WelfareScore = viewModel.WelfareScore,
                        WelfareScore2 = viewModel.WelfareScore2,
                        TargetHouseholds = viewModel.TargetHouseholds,
                        StatusChangedById = User.GetUserId(),
                        CRFFormatTypeId = viewModel.CRFFormatTypeId,
                        SelectedColumns = viewModel.SelectedColumns != null ? string.Join(",", viewModel.SelectedColumns) : null
                    };

                    var apiresponse = await _genericService.QuerySingleOrDefaultAsync<ApiStatus>("ApproveDataRequest", parameterList, 0).ConfigureAwait(false);
                    if (apiresponse.Code == 200)
                    {
                        TempData["MESSAGE"] = "Data Request Approved Successfully, Data Request Notification has been sent to the Partner";
                        TempData["KEY"] = "success";
                        
                            //notify partner
                           await SendApprovalNotification(existingDataRequest);

                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["Error"] = "Data Request  could not be approved successfully\n" + apiresponse.Msg;
                        TempData["KEY"] = "Error";
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = "Data Request could not be approved successfully\n" + ex.Message.ToString();
                TempData["KEY"] = "Error";
            }

            return RedirectToAction(nameof(Index));
        }



        [Permission("DATA REQUESTS:APPROVAL")]
        [HttpGet]
        public async Task<IActionResult> UploadDataset(int id)
        {
            var dataRequest = await _context.DataRequests.Include(d => d.DataRequestDetails).Include(s => s.DataFormat).Include(s => s.Status).Include(p => p.Partner).Where(d => d.Id == id).FirstOrDefaultAsync();

            var viewModel = new DataRequestViewModel
            {
                Id = dataRequest.Id,
                Partner = dataRequest.Partner,
                DataRequest = dataRequest
            };

            ViewData["DataFormatId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Where(c => c.Code == "Approved").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(viewModel);
        }


        [Permission("DATA REQUESTS:APPROVAL")]
        [HttpPost]
        public async Task<IActionResult> UploadDataset(DataRequestViewModel viewModel, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                var downloadedstatus = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Where(c => c.Code == "Downloaded").FirstOrDefaultAsync();

                if (file == null || file.ContentType != "application/vnd.ms-excel" || file.ContentType != "text/csv")
                {
                    var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(file.FileName))} format is incorrect.";

                    ModelState.AddModelError("", error);
                    return View();
                }

                var maxSize = 409600;

                if (file.Length > maxSize)
                {
                    var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(file.FileName))} is larger than {maxSize / 1024} KB.";

                    ModelState.AddModelError("", error);
                    return View();
                }
                var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-";
                fileName = fileName + "DataRequests" + "_" + file.FileName;

                if (file != null && file.Length > 0)
                {
                    var path = Path.Combine(_environment.WebRootPath, "DataRequests", fileName);

                    var stream = new FileStream(path, FileMode.Create); await file.CopyToAsync(stream);
                }

                var existingDataRequest = await _context.DataRequests.Include(r => r.Partner).Include(r => r.DataFormat).FirstOrDefaultAsync(i => i.Id == viewModel.Id);
                if (existingDataRequest == null)
                {
                    return NotFound();
                }

                existingDataRequest.FileName = fileName;
                existingDataRequest.DateProcessed = DateTime.UtcNow;
                existingDataRequest.StatusId = downloadedstatus.Id;
                existingDataRequest.StatusChangedById = User.GetUserId();
                await _genericService.UpdateAsync(existingDataRequest);

                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }


        private static List<DataRequestDetail> CreateDataRequestDetails(DataRequestViewModel vm)
        {
            var dataRequestDetails = new List<DataRequestDetail>();

            var dataFields = typeof(DataRequestViewModel).GetProperties()
                .Where (prop => prop.Name != nameof(DataRequestViewModel.DataFormatId)
                    && prop.Name != nameof(DataRequestViewModel.Remarks)
                    && prop.Name != nameof(DataRequestViewModel.StateName)
                    && prop.Name != nameof(DataRequestViewModel.RegionName)
                    && prop.Name != nameof(DataRequestViewModel.Status)
                    && prop.Name != nameof(DataRequestViewModel.StatusId)
                    && prop.Name != nameof(DataRequestViewModel.StatusChangeRemarks)
                    && prop.Name != nameof(DataRequestViewModel.Id)
                ).Select(p => p.Name).ToList();

            return dataRequestDetails;
        }



        private async Task SendRequestReceivedNotification(string email)
        {
            await _emailService.SendEmailAsync(email, "Data Request Received", $"Your Data request has been received and is being processed. You will receive an email once the process is complete.");
        }

        private async Task SendApprovalNotification(DataRequest dataRequest)
        {
            //send to partner user who requested the data
            var parterUser = await _context.PartnerUsers.Where(p => p.UserId == dataRequest.CreatedById).FirstOrDefaultAsync();
            if (parterUser != null)
            {
                await _emailService.SendEmailAsync(parterUser.Email, "Data Request Approved", $"Your Data request Code {dataRequest.DataRequestCode} has been approved. Use the Data request code to access the data.");
            }
        }
    }
}