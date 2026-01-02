using AutoMapper;
using CsvHelper;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.AspNetCore.Hosting;
using System.Dynamic;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using USR.ViewModels.PartnerDataRequest;


namespace USR.Services
{
    public interface IDataRequestService
    {
        public Task<IQueryable<Household>> GetHouseholdQuery(DataRequestViewModel viewModel);
        public Task<IQueryable<Household>> GetHouseholdQueryService(DataRequestViewModel viewModel);
        public dynamic GetHouseholds(IQueryable<HouseholdDatarequestView> query);
    }

    public class DataRequestService : IDataRequestService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        private readonly GenericService _genericService;
        private readonly IMapper _mapper;
        public DataRequestService(ApplicationDbContext context,
                                  IEmailService emailService,
                                  IConfiguration config,
                                  IMapper mapper,
                                  GenericService genericService,
                                  IWebHostEnvironment environment)
        {
            _context = context;
            _emailService = emailService;
            _config = config;
            _mapper = mapper;
            _environment = environment;
            _genericService = genericService;
        }

        public async Task<IQueryable<Household>> GetHouseholdQueryService(DataRequestViewModel viewModel)
        {
            IQueryable<Household> householdQuery = _context.Set<Household>()
                   .Include(r => r.Status)
                   .Include(c => c.HouseholdMembers)
                   .Include(r => r.HouseholdCharacteristics)
                   .Include(c => c.HouseholdServices)
                   .Include(c => c.HouseholdIncomes)
                   .Include(c => c.HouseholdAssets)
                   .Include(c => c.Community)
                   .Include(r => r.District.Region.State)
                   .Include(i => i.IdentityType)
                   .Where(i => i.Status.Code == "USRH")
                   .OrderBy(x => x.WelfareScore);

            householdQuery = householdQuery
            .Include("HouseholdMembers.Sex")
            .Include("HouseholdMembers.Relationship")
            .Include("HouseholdMembers.MaritalStatus")
            .Include("HouseholdMembers.IsMotherResident")
            .Include("HouseholdMembers.MemberCanRead")
            .Include("HouseholdMembers.HighestSchoolLevel")
            .Include("HouseholdMembers.HasDisability")
            .Include("HouseholdMembers.IdentityType")
            .Include("HouseholdMembers.HasWorkedInMonth")
            .Include("HouseholdMembers.MemberCanWrite")
            .Include("HouseholdMembers.IsAttendingSchool")
            .Include("HouseholdMembers.IsPregnant")
            .Include("HouseholdMembers.HasChronicIllness")
            .Include("HouseholdMembers.HasReceivedVaccine")
            .Include("HouseholdMembers.IsMalnutritioned")
            .Include("HouseholdMembers.CurrentSchoolLevel")
            .Include("HouseholdMembers.HasHealthInsurance")
            .Include("HouseholdMembers.IsAttendingSchool")
            .Include("HouseholdMembers.HasAttendedSchool")
            .Include("HouseholdMembers.IsFatherResident")
            .Include("HouseholdCharacteristics.IsIdpHousehold")
            .Include("HouseholdCharacteristics.IsToiletFacilitySharedOther")
            .Include("HouseholdMembers.IsJobSearching")
            .Include("HouseholdCharacteristics.ElectricitySource")
            .Include("HouseholdCharacteristics.WaterSource")
            .Include("HouseholdCharacteristics.HasToiletFacility")
            .Include("HouseholdCharacteristics.Toilet")
            .Include("HouseholdCharacteristics.HasLandAccess")
            .Include("HouseholdCharacteristics.HouseHoldRaiseLivestock")
            .Include("HouseholdCharacteristics.EnergySource")
            .Include("HouseholdCharacteristics.HouseOwnership")
            .Include("HouseholdCharacteristics.IsNonIdpLivingAroundCamp")
            .Include("HouseholdCharacteristics.AnyMemberFish")
            .Include("HouseholdCharacteristics.HouseType")
            .Include("HouseholdServices.PrimarySchoolNearby")
            .Include("HouseholdServices.QuranicSchoolNearBy")
            .Include("HouseholdServices.HealthFacilityTravelTime")
            .Include("HouseholdIncomes.IncomeType")
            .Include("HouseholdAssets.AssetType")
            .Include("HouseholdAssets.Asset");


            if (viewModel.StateId > 0)
            {
                householdQuery = householdQuery.Where(h => h.District.Region.StateId == viewModel.StateId);
            }
            if (viewModel.DistrictId > 0)
            {
                householdQuery = householdQuery.Where(h => h.DistrictId == viewModel.DistrictId);
            }
            if (viewModel.RegionId > 0)
            {
                householdQuery = householdQuery.Where(h => h.District.RegionId == viewModel.RegionId);
            }
            if (viewModel.IdentityTypeId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IdentityTypeId));
            }
            if (viewModel.SexId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.SexId));
            }
            if (viewModel.RelationshipId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.RelationshipId));
            }
            if (viewModel.IsMotherResidentId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsMotherResidentId));
            }
            if (viewModel.IsFatherResidentId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsFatherResidentId));
            }
            if (viewModel.IsAttendingSchoolId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsAttendingSchoolId));
            }
            if (viewModel.IsPregnantId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsPregnantId));
            }
            if (viewModel.HasDisabilityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasDisabilityId));
            }
            if (viewModel.MaritalStatusId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MaritalStatusId));
            }
            if (viewModel.MemberCanReadId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MemberCanReadId));
            }
            if (viewModel.MemberCanWriteId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IdentityTypeId));
            }
            if (viewModel.HasWorkedInMonthId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasWorkedInMonthId));
            }
            if (viewModel.MonthMainActivityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MonthMainActivityId));
            }
            if (viewModel.SectorId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.SectorId));
            }
            if (viewModel.HasChronicIllnessId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasChronicIllnessId));
            }
            if (viewModel.HasReceivedVaccineId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasReceivedVaccineId));
            }
            if (viewModel.HasHealthInsuranceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasHealthInsuranceId));
            }
            if (viewModel.IsMalnutritionedId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsMalnutritionedId));
            }
            if (viewModel.CurrentSchoolLevelId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.CurrentSchoolLevelId));
            }
            if (viewModel.IsJobSearchingId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsJobSearchingId));
            }
            if (viewModel.HasLivestockId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasLivestockId));
            }
            if (viewModel.NumberOfRooms > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.NumberOfRooms));
            }
            if (viewModel.HouseTypeId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HouseTypeId));
            }
            if (viewModel.HouseOwnershipId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HouseOwnershipId));
            }
            if (viewModel.IsIdpHouseholdId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsIdpHouseholdId));
            }
            if (viewModel.IsNonIdpLivingAroundCampId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsNonIdpLivingAroundCampId));
            }
            if (viewModel.ChangeLivingArrangementId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ChangeLivingArrangementId));
            }
            if (viewModel.IsToiletFacilitySharedOtherId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsToiletFacilitySharedOtherId));
            }
            if (viewModel.WaterSourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.WaterSourceId));
            }
            if (viewModel.ElectricitySourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ElectricitySourceId));
            }
            if (viewModel.EnergySourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.EnergySourceId));
            }
            if (viewModel.HasToiletFacilityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasToiletFacilityId));
            }
            if (viewModel.ToiletId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ToiletId));
            }
            if (viewModel.HasLandAccessId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasLandAccessId));
            }
            if (viewModel.LivestockId > 0)
            {
                householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetId == viewModel.LivestockId && a.AssetNumber > 0));
            }
            if (viewModel.TypeOfDurableGood > 0)
            {
                householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetId == viewModel.TypeOfDurableGood && a.AssetNumber > 0));
            }

            if (viewModel.HasLivestockId > 0)
            {
                // Has Livestock
                var yesAnswer = _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Where(c => c.Code == "Yes").FirstOrDefault();
                if (yesAnswer != null)
                {
                    if (viewModel.HasLivestockId == yesAnswer.Id)
                    {
                        var livestockAssetType = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Asset Type").Where(c => c.Code == "Livestock").FirstOrDefault();
                        if (livestockAssetType != null)
                        {
                            householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetTypeId == livestockAssetType.Id && a.AssetNumber > 0));
                        }
                    }
                }
            }

            // Has Durable Goods
            if (viewModel.DurableGoodId > 0)
            {
                var hasdurbaleyesAnswer = _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Where(c => c.Code == "Yes").FirstOrDefault();
                if (hasdurbaleyesAnswer != null)
                {
                    if (viewModel.DurableGoodId == hasdurbaleyesAnswer.Id)
                    {
                        var livestockAssetType = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Asset Type").Where(c => c.Code == "Durable").FirstOrDefault();
                        if (livestockAssetType != null)
                        {
                            householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetTypeId == livestockAssetType.Id && a.AssetNumber > 0));
                        }
                    }
                }
            }

            // Has Source of Income
            if (viewModel.SourceOfIncomeId > 0)
            {
                var sourceofincome = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Where(c => c.Id == viewModel.SourceOfIncomeId).FirstOrDefault();
                if (sourceofincome != null)
                {
                    householdQuery = householdQuery.Where(v => v.HouseholdIncomes.Any(a => a.IncomeTypeId == sourceofincome.Id));
                }
            }

            List<Household> TotalQueriedHouseholds = new List<Household>();

            // Retrive Data First to get the age
            if (viewModel.Age > 0)
            {
                TotalQueriedHouseholds = TotalQueriedHouseholds.Where(x => x.HouseholdMembers.ToList().Any(m => m.Age <= viewModel.Age)).ToList();
            }

            if (viewModel.TargetHouseholds > 0)
            {
                TotalQueriedHouseholds = await householdQuery.Take((int)viewModel.TargetHouseholds).ToListAsync();
            }
            else
            {
                TotalQueriedHouseholds = await householdQuery.ToListAsync();
            }



            return TotalQueriedHouseholds.AsQueryable();
        }



        static IEnumerable<dynamic> ExecuteDynamicQuery(IQueryable<object> query)
        {
            var result = new List<dynamic>();
            var entityType = query.ElementType;

            var properties = entityType.GetProperties();
            foreach (var item in query)
            {
                var expandoObject = new ExpandoObject() as IDictionary<string, object>;
                foreach (var property in properties)
                {
                    expandoObject[property.Name] = property.GetValue(item);
                }
                result.Add(expandoObject);
            }

            return result;
        }

        public async Task<IQueryable<Household>> GetHouseholdQuery(DataRequestViewModel viewModel)
        {
            IQueryable<Household> householdQuery = _context.Set<Household>()
                   .Include(r => r.Status)
                   .Include(r => r.HouseholdCharacteristics)
                   .Include(r => r.District.Region.State)
                    .Include(i => i.Community)
                   .Include(i => i.IdentityType)
                   .Where(i => i.Status.Code == "USRH")
                   .OrderByDescending(p => p.WelfareScore);

            householdQuery = householdQuery
           .Include("HouseholdMembers.Sex")
           .Include("HouseholdMembers.Relationship")
           .Include("HouseholdMembers.MaritalStatus")
           .Include("HouseholdMembers.IdentityType");


            if (viewModel.StateId > 0)
            {
                householdQuery = householdQuery.Where(h => h.District.Region.StateId == viewModel.StateId);
            }
            if (viewModel.DistrictId > 0)
            {
                householdQuery = householdQuery.Where(h => h.DistrictId == viewModel.DistrictId);
            }
            if (viewModel.RegionId > 0)
            {
                householdQuery = householdQuery.Where(h => h.District.RegionId == viewModel.RegionId);
            }
            if (viewModel.IdentityTypeId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IdentityTypeId));
            }
            if (viewModel.SexId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.SexId));
            }
            if (viewModel.RelationshipId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.RelationshipId));
            }
            if (viewModel.IsMotherResidentId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsMotherResidentId));
            }
            if (viewModel.IsFatherResidentId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsFatherResidentId));
            }
            if (viewModel.IsAttendingSchoolId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsAttendingSchoolId));
            }
            if (viewModel.IsPregnantId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsPregnantId));
            }
            if (viewModel.HasDisabilityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasDisabilityId));
            }
            if (viewModel.MaritalStatusId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MaritalStatusId));
            }
            if (viewModel.MemberCanReadId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MemberCanReadId));
            }
            if (viewModel.MemberCanWriteId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IdentityTypeId));
            }
            if (viewModel.HasWorkedInMonthId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasWorkedInMonthId));
            }
            if (viewModel.MonthMainActivityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.MonthMainActivityId));
            }
            if (viewModel.SectorId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.SectorId));
            }
            if (viewModel.HasChronicIllnessId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasChronicIllnessId));
            }
            if (viewModel.HasReceivedVaccineId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasReceivedVaccineId));
            }
            if (viewModel.HasHealthInsuranceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasHealthInsuranceId));
            }
            if (viewModel.IsMalnutritionedId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsMalnutritionedId));
            }
            if (viewModel.CurrentSchoolLevelId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.CurrentSchoolLevelId));
            }
            if (viewModel.IsJobSearchingId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsJobSearchingId));
            }
            if (viewModel.HasLivestockId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasLivestockId));
            }
            if (viewModel.NumberOfRooms > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.NumberOfRooms));
            }
            if (viewModel.HouseTypeId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HouseTypeId));
            }
            if (viewModel.HouseOwnershipId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HouseOwnershipId));
            }
            if (viewModel.IsIdpHouseholdId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsIdpHouseholdId));
            }
            if (viewModel.IsNonIdpLivingAroundCampId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.IsNonIdpLivingAroundCampId));
            }
            if (viewModel.ChangeLivingArrangementId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ChangeLivingArrangementId));
            }
            if (viewModel.ToiletFacilitySharedBy > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ToiletFacilitySharedBy));
            }
            if (viewModel.WaterSourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.WaterSourceId));
            }
            if (viewModel.ElectricitySourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ElectricitySourceId));
            }
            if (viewModel.EnergySourceId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.EnergySourceId));
            }
            if (viewModel.HasToiletFacilityId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasToiletFacilityId));
            }
            if (viewModel.ToiletId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.ToiletId));
            }
            if (viewModel.HasLandAccessId > 0)
            {
                householdQuery = householdQuery.Where(x => x.HouseholdMembers.Any(m => m.IdentityTypeId.Value == viewModel.HasLandAccessId));
            }

            if (viewModel.LivestockId > 0)
            {
                householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetId == viewModel.LivestockId && a.AssetNumber > 0));
            }
            if (viewModel.TypeOfDurableGood > 0)
            {
                householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetId == viewModel.TypeOfDurableGood && a.AssetNumber > 0));
            }

            if (viewModel.HasLivestockId > 0)
            {
                // Has Livestock
                var yesAnswer = _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Where(c => c.Code == "Yes").FirstOrDefault();
                if (yesAnswer != null)
                {
                    if (viewModel.HasLivestockId == yesAnswer.Id)
                    {
                        var livestockAssetType = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Asset Type").Where(c => c.Code == "Livestock").FirstOrDefault();
                        if (livestockAssetType != null)
                        {
                            householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetTypeId == livestockAssetType.Id && a.AssetNumber > 0));
                        }
                    }
                }
            }

            // Has Durable Goods
            if (viewModel.DurableGoodId > 0)
            {
                var hasdurbaleyesAnswer = _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Where(c => c.Code == "Yes").FirstOrDefault();
                if (hasdurbaleyesAnswer != null)
                {
                    if (viewModel.DurableGoodId == hasdurbaleyesAnswer.Id)
                    {
                        var livestockAssetType = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Asset Type").Where(c => c.Code == "Durable").FirstOrDefault();
                        if (livestockAssetType != null)
                        {
                            householdQuery = householdQuery.Where(v => v.HouseholdAssets.Any(a => a.AssetTypeId == livestockAssetType.Id && a.AssetNumber > 0));
                        }
                    }
                }
            }

            // Has Source of Income
            if (viewModel.SourceOfIncomeId > 0)
            {
                var sourceofincome = _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sources of income").Where(c => c.Id == viewModel.SourceOfIncomeId).FirstOrDefault();
                if (sourceofincome != null)
                {
                    householdQuery = householdQuery.Where(v => v.HouseholdIncomes.Any(a => a.IncomeTypeId == sourceofincome.Id));
                }
            }


            var TotalQueriedHouseholds = householdQuery.ToList();

            // Retrive Data First to get the age
            if (viewModel.Age > 0)
            {
                TotalQueriedHouseholds = TotalQueriedHouseholds.Where(x => x.HouseholdMembers.Any(m => m.Age <= viewModel.Age)).ToList();
            }

            return TotalQueriedHouseholds.AsQueryable();
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            int age = 0;
            age = DateTime.Now.Year - dateOfBirth.Year;
            if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
                age = age - 1;

            return age;
        }

        public dynamic GetHouseholds(IQueryable<HouseholdDatarequestView> query)
        {
            return GetHouseholdsJson(query.ToList());
        }

        public async Task<string> CreateDataRequestFile(DataRequest dataRequest, List<Household> households, string Password, string DisplayFields)
        {
            var individualdata = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DRDT").Where(c => c.Code == "NID").FirstOrDefaultAsync();

            var maskeddata = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DRDT").Where(c => c.Code == "MID").FirstOrDefaultAsync();


            var fileName = $"DataRequest_{dataRequest.PartnerId}{DateTime.Now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture)}";


            var downloadPath = System.IO.Path.Combine(_environment.WebRootPath, "DataRequests");
            if (!Directory.Exists(downloadPath))
            {
                Directory.CreateDirectory(downloadPath);
            }

            var dataFormatCode = dataRequest.DataFormat.Code;
            switch (dataFormatCode)
            {
                case "CSV":
                    var csvfileName = $"{fileName}.csv";
                    var csvFilePath = $"{downloadPath}/{csvfileName}";

                    bool cvmaskeddata = false;
                    if (dataRequest.DataTypeId == maskeddata.Id)
                    {
                        cvmaskeddata = true;
                    }
                    using (TextWriter textWriter = File.CreateText(csvFilePath))
                    {
                        var csv = new CsvWriter(textWriter, CultureInfo.CurrentCulture);
                        try
                        {

                            var housholddata = GetHouseholdsCsv(households, dataRequest, cvmaskeddata, DisplayFields);
                            csv.WriteRecords(housholddata);
                        }
                        catch (Exception ex)
                        {

                        }
                    }

                    File.ReadAllBytes(csvFilePath);

                    //Zip and Password Protect
                    /* fileName = $"{fileName}.zip";
                     var zipcssvFilePath = $"{downloadPath}/{fileName}";
                     using (FileStream stream = File.Open(csvFilePath, FileMode.Open, FileAccess.Read))
                     {
                         using (ZipFile zip = new ZipFile())
                         {
                             zip.Password = Password;
                             zip.AddEntry(csvfileName, stream);
                             zip.Save(zipcssvFilePath);
                         }
                     }*/

                    fileName = $"{fileName}.zip";
                    var zipcsvFilePath = Path.Combine(downloadPath, fileName);

                    using (FileStream fsOut = File.Create(zipcsvFilePath))
                    using (ZipOutputStream zipStream = new ZipOutputStream(fsOut))
                    {
                        zipStream.SetLevel(3); // Compression level (0-9)
                        zipStream.Password = Password; // Set the password

                        string entryName = Path.GetFileName(csvfileName);
                        ZipEntry newEntry = new ZipEntry(entryName)
                        {
                            DateTime = File.GetLastWriteTime(csvFilePath),
                            Size = new FileInfo(csvFilePath).Length
                        };

                        zipStream.PutNextEntry(newEntry);

                        byte[] buffer = new byte[4096];
                        using (FileStream fsInput = File.OpenRead(csvFilePath))
                        {
                            int sourceBytes;
                            do
                            {
                                sourceBytes = fsInput.Read(buffer, 0, buffer.Length);
                                zipStream.Write(buffer, 0, sourceBytes);
                            } while (sourceBytes > 0);
                        }

                        zipStream.CloseEntry();
                    }

                    break;

                case "EXCEL":
                    bool excelmaskeddata = false;
                    if (dataRequest.DataTypeId == maskeddata.Id)
                    {
                        excelmaskeddata = true;

                    }

                    var excelfileName = $"{fileName}.xlsx";

                    var excelFilePath = $"{downloadPath}/{excelfileName}";

                    var dynamicRecords = GetHouseholdsCsv(households, dataRequest, excelmaskeddata, DisplayFields);


                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("Data");

                    /*
					var  properties = GetPropertiesFromDynamicObject(dynamicRecords.FirstOrDefault());
					//dynamicRecords.FirstOrDefault().GetType().GetProperties();
					List<string> headerNames = properties.ToList();
					for (int i = 0; i < headerNames.Count; i++)
					{
						ws.Cell(1, i + 1).Value = headerNames[i];
					}


					ws.Cell(2, 1).InsertData(dynamicRecords);
					wb.SaveAs(excelFilePath);

					File.ReadAllBytes(excelFilePath);
					*/


                    // Write the headers
                    var headerRow = 1;
                    var properties = GetProperties(dynamicRecords[0]);
                    for (int i = 0; i < properties.Count; i++)
                    {
                        var property = properties[i];
                        var columnName = property;
                        ws.Cell(headerRow, i + 1).Value = columnName;
                    }

                    // Write the records
                    var dataRow = headerRow + 1;
                    foreach (var dynamicObject in dynamicRecords)
                    {
                        for (int i = 0; i < properties.Count; i++)
                        {
                            var property = properties[i];
                            var value = GetPropertyValue(dynamicObject, property);
                            if (value != null)
                            {
                                ws.Cell(dataRow, i + 1).Value = value;
                            }
                        }
                        dataRow++;
                    }

                    wb.SaveAs(excelFilePath);

                    File.ReadAllBytes(excelFilePath);

                    //Zip and Password Protect
                    fileName = $"{fileName}.zip";
                    // var zipexcelFilePath = $"{downloadPath}/{fileName}";
                    /*  using (FileStream stream = File.Open(excelFilePath, FileMode.Open, FileAccess.Read))
                      {
                          using (ZipFile zip = new ZipFile())
                          {
                              zip.Password = Password;
                              zip.AddEntry(excelfileName, stream);
                              zip.Save(zipexcelFilePath);
                          }
                      }*/
                    var zipexcelFilePath = Path.Combine(downloadPath, fileName);

                    using (FileStream fsOut = File.Create(zipexcelFilePath))
                    using (ZipOutputStream zipStream = new ZipOutputStream(fsOut))
                    {
                        zipStream.SetLevel(3); // Compression level (0-9)
                        zipStream.Password = Password; // Set the password

                        string entryName = Path.GetFileName(excelfileName);
                        ZipEntry newEntry = new ZipEntry(entryName)
                        {
                            DateTime = File.GetLastWriteTime(excelFilePath),
                            Size = new FileInfo(excelFilePath).Length
                        };

                        zipStream.PutNextEntry(newEntry);

                        byte[] buffer = new byte[4096];
                        using (FileStream fsInput = File.OpenRead(excelFilePath))
                        {
                            int sourceBytes;
                            do
                            {
                                sourceBytes = fsInput.Read(buffer, 0, buffer.Length);
                                zipStream.Write(buffer, 0, sourceBytes);
                            } while (sourceBytes > 0);
                        }

                        zipStream.CloseEntry();
                    }

                    break;

                case "JSON":
                    fileName = $"{fileName}.json";
                    var jsonFilePath = $"{downloadPath}/{fileName}";

                    using (StreamWriter file = File.CreateText(jsonFilePath))
                    {
                        JsonSerializer serializer = new();
                    }

                    break;
            }

            return fileName;
        }



        public static List<string> GetProperties(dynamic obj)
        {
            var properties = new List<string>();
            var dictionary = (IDictionary<string, object>)obj;
            foreach (var key in dictionary.Keys)
            {
                properties.Add(key);
            }
            return properties;
        }

        // Helper method to get the value of a property from a dynamic object
        public static object GetPropertyValue(dynamic obj, string propertyName)
        {
            var dictionary = (IDictionary<string, object>)obj;
            if (dictionary.ContainsKey(propertyName))
            {
                return dictionary[propertyName];
            }
            return null;
        }
        static dynamic GetHouseholdsJson(List<HouseholdDatarequestView> households)
        {
            List<dynamic> exporthouseholds = new();
            foreach (var household in households)
            {
                var householdData = new
                {
                    SerialNumber = household.SerialNumber,
                    FirstName = household.ApplicantFirstName,
                    MiddleName = household.ApplicantMiddleName,
                    LastName = household.ApplicantLastName,
                    OtherNames = household.ApplicantOtherNames,
                    IdentityNumber = household.ApplicantIdentityNumber,
                    MotherFirstName = household.ApplicantMotherFirstName,
                    MotherMiddleName = household.ApplicantMotherMiddleName,
                    MotherLastName = household.ApplicantMotherLastName,
                    MotherOtherNames = household.ApplicantMotherOtherNames,
                    DateOfBirth = household.ApplicantDateOfBirth,
                    State = household.State,
                    Region = household.Region,
                    District = household.District,
                    Village = household.Village,
                    IdentityType = household.IdentityType,
                    Sex = household.Sex,
                    MaritalStatus = household.MaritalStatus,
                    Relationship = household.Relationship,
                    IsMotherResident = household.IsMotherResident,
                    MemberCanRead = household.MemberCanRead,
                    IsFatherResident = household.IsFatherResident,
                    MemberCanWrite = household.MemberCanWrite,
                    IsAttendingSchool = household.IsAttendingSchool,
                    IsPregnantLactating = household.IsPregnantLactating,
                    HasChronicIllness = household.HasChronicIllness,
                    HasReceivedVaccine = household.HasReceivedVaccine,
                    HasHealthInsurance = household.HasHealthInsurance,
                    IsMalnutritioned = household.IsMalnutritioned,
                    IsJobSearching = household.IsJobSearching,
                    CurrentSchoolLevel = household.CurrentSchoolLevel,
                    HasWorkedInMonth = household.HasWorkedInMonth,
                    IsIdpHousehold = household.IsIdpHousehold,
                    IsLivingInIdpCamp = household.IsLivingInIdpCamp,
                    ToiletFacilityShared = household.ToiletFacilityShared,
                    WaterSource = household.WaterSource,
                    ElectricitySource = household.ElectricitySource,
                    HasToiletFacility = household.HasToiletFacility,
                    Toilet = household.Toilet,
                    HasLandAccess = household.HasLandAccess,
                    HouseHoldRaiseLivestock = household.HouseHoldRaiseLivestock,
                    EnergySource = household.EnergySource,
                    IsToiletFacilitySharedOther = household.IsToiletFacilitySharedOther,
                    IsNonIdpLivingAroundCamp = household.IsNonIdpLivingAroundCamp,
                    HasAttendedSchool = household.HasAttendedSchool,
                    HighestSchoolLevel = household.HighestSchoolLevel,
                    AnyMemberFish = household.AnyMemberFish,
                    HasDisability = household.HasDisability,
                    ChangeLivingArrangement = household.ChangeLivingArrangement
                };
                exporthouseholds.Add(householdData);
            }
            return exporthouseholds;
        }

        public static List<dynamic> GetHouseholdsCsv(List<Household> households, DataRequest dataRequest, bool maskeddata, string ColumnsQuery)
        {

            List<Household> householdsdataset = new();

            string propertyString = ColumnsQuery;

            HouseholdDatarequestView householddata = new HouseholdDatarequestView();

            List<dynamic> finalhouseholdrequiredfields = new();

            List<dynamic> exporthouseholds = new();

            List<dynamic> membergroupeddata = new();

            foreach (var household in households)
            {
                try
                {
                    if (maskeddata == true)
                    {
                        householddata.SerialNumber = MaskString(household.Srn, 4);
                        householddata.ApplicantFirstName = MaskString(household.FirstName, 4);
                        householddata.ApplicantMiddleName = MaskString(household.MiddleName, 4);
                        householddata.ApplicantLastName = MaskString(household.LastName, 4);
                        householddata.ApplicantOtherNames = MaskString(household.OtherNames, 4);
                        householddata.ApplicantIdentityNumber = MaskString(household.IdentityNumber, 4);
                        householddata.PhoneNumber = MaskString(household.PhoneNumber, 4);
                    }
                    else
                    {
                        // Household/ Applicant Data
                        householddata.SerialNumber = household.Srn;
                        householddata.ApplicantFirstName = household.FirstName;
                        householddata.ApplicantMiddleName = household.MiddleName;
                        householddata.ApplicantLastName = household.LastName;
                        householddata.ApplicantOtherNames = household.OtherNames;
                        householddata.ApplicantIdentityNumber = household.IdentityNumber;
                        householddata.PhoneNumber = household.PhoneNumber;
                    }

                    //Applicant details
                    householddata.WelfareScore = household.WelfareScore;
                    householddata.State = household.District.Region.State.Name;
                    householddata.Region = household.District.Region.Name;
                    householddata.District = household.District.Name;
                    householddata.Address = household.Address;
                    householddata.Village = household.Community.Name;
                    if (householddata.IdentityType != null)
                    {
                        householddata.IdentityType = household.IdentityType.Description;
                    }
                    /*
					// Housheold Characteristicts
					if (household.HouseholdCharacteristics != null && household.HouseholdCharacteristics.Any())
					{
						householddata.NumberOfRooms = household.HouseholdCharacteristics.FirstOrDefault().NumberOfRooms;

						if (household.HouseholdCharacteristics.FirstOrDefault().IsIdpHousehold != null)
						{
							householddata.IsIdpHousehold = household.HouseholdCharacteristics.FirstOrDefault().IsIdpHousehold.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().IsLivingInIdpCamp != null)
						{
							householddata.IsLivingInIdpCamp = household.HouseholdCharacteristics.FirstOrDefault().IsLivingInIdpCamp.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().IsToiletFacilitySharedOther != null)
						{
							householddata.IsToiletFacilitySharedOther = household.HouseholdCharacteristics.FirstOrDefault().IsToiletFacilitySharedOther.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().WaterSource != null)
						{
							householddata.WaterSource = household.HouseholdCharacteristics.FirstOrDefault().WaterSource.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().ElectricitySource != null)
						{
							householddata.ElectricitySource = household.HouseholdCharacteristics.FirstOrDefault().ElectricitySource.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().HasToiletFacility != null)
						{
							householddata.HasToiletFacility = household.HouseholdCharacteristics.FirstOrDefault().HasToiletFacility.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().Toilet != null)
						{
							householddata.Toilet = household.HouseholdCharacteristics.FirstOrDefault().Toilet.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().HasLandAccess != null)
						{
							householddata.HasLandAccess = household.HouseholdCharacteristics.FirstOrDefault().HasLandAccess.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().HouseHoldRaiseLivestock != null)
						{
							householddata.HouseHoldRaiseLivestock = household.HouseholdCharacteristics.FirstOrDefault().HouseHoldRaiseLivestock.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().EnergySource != null)
						{
							householddata.EnergySource = household.HouseholdCharacteristics.FirstOrDefault().EnergySource.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().IsNonIdpLivingAroundCamp != null)
						{
							householddata.IsNonIdpLivingAroundCamp = household.HouseholdCharacteristics.FirstOrDefault().IsNonIdpLivingAroundCamp.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().AnyMemberFish != null)
						{
							householddata.AnyMemberFish = household.HouseholdCharacteristics.FirstOrDefault().AnyMemberFish.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().ChangeLivingArrangement != null)
						{
							householddata.ChangeLivingArrangement = household.HouseholdCharacteristics.FirstOrDefault().ChangeLivingArrangement.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().HouseType != null)
						{
							householddata.HouseType = household.HouseholdCharacteristics.FirstOrDefault().HouseType.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().HouseOwnership != null)
						{
							householddata.HouseOwnership = household.HouseholdCharacteristics.FirstOrDefault().HouseOwnership.Description;
						}
						if (household.HouseholdCharacteristics.FirstOrDefault().IsToiletFacilitySharedOther != null)
						{
							householddata.IsToiletFacilitySharedOther = household.HouseholdCharacteristics.FirstOrDefault().IsToiletFacilitySharedOther.Description;
						}
					}
					*/
                    // Housheold Incomes
                    if (household.HouseholdIncomes != null && household.HouseholdIncomes.Any())
                    {
                        // Concatenate the descriptions
                        householddata.SourceOfIncome = string.Join(", ", household.HouseholdIncomes.Select(r => r.IncomeType.Description));

                    }

                    //Household Assets
                    if (household.HouseholdAssets != null && household.HouseholdAssets.Any())
                    {
                        // Concatenate the descriptions
                        householddata.LivestockOrPoultry = string.Join(", ", household.HouseholdAssets.Where(x => x.AssetType.Code == "Livestock").Select(r => r.Asset.Description));

                        // Concatenate the descriptions
                        householddata.DurableGoods = string.Join(", ", household.HouseholdAssets.Where(x => x.AssetType.Code == "Durable").Select(r => r.Asset.Description));
                    }

                    /*
					//Household Services
					if (household.HouseholdServices != null && household.HouseholdServices.Any())
					{
						householddata.HealthFacilityDistance = household.HouseholdServices.FirstOrDefault().HealthFacilityDistance;

						if (household.HouseholdServices.FirstOrDefault().PrimarySchoolNearby != null)
						{
							householddata.PrimarySchoolNearby = household.HouseholdServices.FirstOrDefault().PrimarySchoolNearby.Description;
						}
						if (household.HouseholdServices.FirstOrDefault().QuranicSchoolNearBy != null)
						{
							householddata.QuranicSchoolNearBy = household.HouseholdServices.FirstOrDefault().QuranicSchoolNearBy.Description;
						}
						if (household.HouseholdServices.FirstOrDefault().HealthFacilityTravelTime != null)
						{
							householddata.HealthFacilityTravelTime = household.HouseholdServices.FirstOrDefault().HealthFacilityTravelTime.Description;
						}
					}

					*/
                    // Select specific properties and create dynamic model
                    dynamic selecteddata = CreateDynamicModel(householddata, propertyString);
                    // Assign properties from dynamic view to the dynamic object
                    dynamic assignedObject = GetDynamicViewValues(selecteddata);
                    //Dynamic Object
                    dynamic dynamicGroupedData = new ExpandoObject();

                    // Household Members
                    if (household.HouseholdMembers != null && household.HouseholdMembers.Any())
                    {

                        var gendermembers = household.HouseholdMembers.Where(x => x.Sex != null).ToList();
                        //Group By Gender
                        if (gendermembers.Any())
                        {
                            Func<HouseholdMember, string> genderKeySelector = gender => gender.Sex.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> groupedData = GetGroupedData(gendermembers, genderKeySelector);
                            // Creating a dynamic object to hold the grouped data
                            // Assigning properties and values to the dynamic object
                            foreach (var group in groupedData)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());
                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var maritalmembers = household.HouseholdMembers.Where(x => x.MaritalStatus != null).ToList();
                        //Grouped Marital Status

                        if (maritalmembers.Any())
                        {
                            Func<HouseholdMember, string> maritalstatusKeySelector = marital => marital.MaritalStatus.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> maritaldata = GetGroupedData(maritalmembers, maritalstatusKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in maritaldata)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());
                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var relationshipmembers = household.HouseholdMembers.Where(x => x.Relationship != null).ToList();
                        if (relationshipmembers.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = relationship => relationship.Relationship.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> relationshipdata = GetGroupedData(relationshipmembers, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in relationshipdata)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());
                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var canreadmembers = household.HouseholdMembers.Where(x => x.MemberCanRead != null).ToList();
                        if (canreadmembers.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = canread => canread.MemberCanRead.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> readmembers = GetGroupedData(canreadmembers, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in readmembers)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MemberCanRead", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MemberCannotRead", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);
                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var canwritemembers = household.HouseholdMembers.Where(x => x.MemberCanWrite != null).ToList();
                        if (canreadmembers.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = canwrite => canwrite.MemberCanWrite.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> writemembers = GetGroupedData(canwritemembers, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in writemembers)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersCanWrite", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersCannotWrite", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);
                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var membersattendingschool = household.HouseholdMembers.Where(x => x.IsAttendingSchool != null).ToList();
                        if (membersattendingschool.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = attendingschool => attendingschool.IsAttendingSchool.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> attendingschoolmembers = GetGroupedData(membersattendingschool, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in attendingschoolmembers)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersAttendingSchool", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersNotAttendingSchool", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var membersattendendschool = household.HouseholdMembers.Where(x => x.HasAttendedSchool != null).ToList();
                        if (membersattendendschool.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = attendendschool => attendendschool.HasAttendedSchool.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> attendendschooldata = GetGroupedData(membersattendendschool, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in attendendschooldata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersAttendedSchool", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersNotAttendedSchool", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var membersschoollevel = household.HouseholdMembers.Where(x => x.HighestSchoolLevel != null).ToList();
                        if (membersschoollevel.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = highestschool => highestschool.HighestSchoolLevel.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> highestschooldata = GetGroupedData(membersschoollevel, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in highestschooldata)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var memberidentitytype = household.HouseholdMembers.Where(x => x.IdentityType != null).ToList();
                        if (memberidentitytype.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = identitytype => identitytype.IdentityType.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> allmemberIdentities = GetGroupedData(memberidentitytype, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in allmemberIdentities)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var motherresidesinhouseholds = household.HouseholdMembers.Where(x => x.IsMotherResident != null).ToList();
                        if (motherresidesinhouseholds.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = motherresident => motherresident.IsMotherResident.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> motherresidentdata = GetGroupedData(motherresidesinhouseholds, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in motherresidentdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MotherResidesInHousehold", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MotherNotResidingInHousehold", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var fatherresidesinhouseholds = household.HouseholdMembers.Where(x => x.IsFatherResident != null).ToList();
                        if (fatherresidesinhouseholds.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = fatherresident => fatherresident.IsFatherResident.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> fatherresidentdata = GetGroupedData(fatherresidesinhouseholds, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in fatherresidentdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("FatherResidesInHousehold", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("FatherNotResidingInHousehold", group.Value.Count());
                                }

                            }
                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var pregnantlactatingmembers = household.HouseholdMembers.Where(x => x.IsPregnant != null).ToList();
                        if (pregnantlactatingmembers.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = lactatingmembers => lactatingmembers.IsPregnant.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> lactatingmembersdata = GetGroupedData(pregnantlactatingmembers, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in lactatingmembersdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersPregnant/Lactating", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MemberNotPregnant/Lactating", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var memberswithchronicillness = household.HouseholdMembers.Where(x => x.HasChronicIllness != null).ToList();
                        if (memberswithchronicillness.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = chronicillness => chronicillness.HasChronicIllness.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> chronicillnessdata = GetGroupedData(memberswithchronicillness, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object

                            foreach (var group in chronicillnessdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithChronicIllness", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithoutChronicIllness", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var membersunder5years = household.HouseholdMembers.Where(x => x.HasReceivedVaccine != null).ToList();
                        if (membersunder5years.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = underage => underage.HasReceivedVaccine.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> underagedata = GetGroupedData(membersunder5years, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in underagedata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersReceivingVaccination", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersNotReceivingVaccination", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var memberswithinsurance = household.HouseholdMembers.Where(x => x.HasHealthInsurance != null).ToList();
                        if (memberswithinsurance.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = memberinsurance => memberinsurance.HasHealthInsurance.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> underagedata = GetGroupedData(memberswithinsurance, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in underagedata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithHealthInsurance", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithoutHealthInsurance", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }


                        var membersmalnutrition = household.HouseholdMembers.Where(x => x.IsMalnutritioned != null).ToList();
                        if (membersmalnutrition.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = mulnutrition => mulnutrition.IsMalnutritioned.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> mulnutritiondata = GetGroupedData(membersmalnutrition, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in mulnutritiondata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithMalnutrition", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWithoutMalnutrition", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var memberscurrentschoollevel = household.HouseholdMembers.Where(x => x.CurrentSchoolLevel != null).ToList();
                        if (memberscurrentschoollevel.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = schoollevel => schoollevel.CurrentSchoolLevel.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> memberscurrentschoolleveldata = GetGroupedData(memberscurrentschoollevel, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in memberscurrentschoolleveldata)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var memberswillingtowork = household.HouseholdMembers.Where(x => x.IsJobSearching != null).ToList();
                        if (memberswillingtowork.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = work => work.IsJobSearching.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> membersworkdata = GetGroupedData(memberswillingtowork, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in membersworkdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWillingToWork", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersNotWillingToWork", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var membersworkedinmonths = household.HouseholdMembers.Where(x => x.HasWorkedInMonth != null).ToList();
                        if (membersworkedinmonths.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = workedinmonths => workedinmonths.HasWorkedInMonth.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> workedinmonthsdata = GetGroupedData(membersworkedinmonths, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in workedinmonthsdata)
                            {
                                if (group.Key == "Yes")
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersWorkedInMonth", group.Value.Count());
                                }
                                else
                                {
                                    ((IDictionary<string, object>)dynamicGroupedData).Add("MembersNotWorkedInMonth", group.Value.Count());
                                }
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                        var membersmainactivity = household.HouseholdMembers.Where(x => x.MonthMainActivity != null).ToList();
                        if (membersmainactivity.Any())
                        {
                            //Grouped Marital Status
                            Func<HouseholdMember, string> relationshipKeySelector = mainactivity => mainactivity.HasWorkedInMonth.Description;
                            // Call the grouping function and print the result
                            Dictionary<string, List<HouseholdMember>> mainactivitydata = GetGroupedData(membersworkedinmonths, relationshipKeySelector);
                            // Assigning properties and values to the dynamic object
                            foreach (var group in mainactivitydata)
                            {
                                ((IDictionary<string, object>)dynamicGroupedData).Add(group.Key, group.Value.Count());
                            }

                            membergroupeddata.Add(dynamicGroupedData);

                            CopyMemberDynamicColumns(dynamicGroupedData, selecteddata);
                        }

                    }


                    dynamic allhouseholdrequiredfields = SelectPropertiesAsDynamic(selecteddata, propertyString);

                    exporthouseholds.Add(allhouseholdrequiredfields);
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                }
            }

            finalhouseholdrequiredfields = MergeDynamicObjects(exporthouseholds);

            return finalhouseholdrequiredfields;
        }

        // Function to merge the dynamic objects in a single list and return a new list of dynamic objects
        public static List<dynamic> MergeDynamicObjects(List<dynamic> dynamicObjectsList)
        {
            var mergedList = new List<dynamic>();
            var propertyNames = new HashSet<string>();

            // Find all unique property names from the dynamic objects in the list
            foreach (var dynamicObject in dynamicObjectsList)
            {
                var dynamicDictionary = (IDictionary<string, object>)dynamicObject;
                foreach (var property in dynamicDictionary)
                {
                    propertyNames.Add(property.Key);
                }
            }

            // Create a new merged dynamic object for each dynamic object in the list
            foreach (var dynamicObject in dynamicObjectsList)
            {
                var mergedObject = new ExpandoObject();
                var mergedDictionary = (IDictionary<string, object>)mergedObject;

                // Iterate through each property name and each dynamic object in the list
                foreach (var propertyName in propertyNames)
                {
                    var dynamicDictionary = (IDictionary<string, object>)dynamicObject;

                    // If the dynamic object contains the property, add the property and its value to the merged dynamic object
                    if (dynamicDictionary.ContainsKey(propertyName))
                    {
                        mergedDictionary[propertyName] = dynamicDictionary[propertyName];
                    }
                    // If the dynamic object does not contain the property, add the property name with a null value to the merged dynamic object
                    else
                    {
                        mergedDictionary[propertyName] = null;
                    }
                }

                // Add the merged dynamic object to the list of merged dynamic objects
                mergedList.Add(mergedObject);
            }

            return mergedList;
        }

        public static void CopyMemberDynamicColumns(dynamic source, dynamic destination)
        {
            var sourceDictionary = (IDictionary<string, object>)source;
            var destinationDictionary = (IDictionary<string, object>)destination;

            foreach (var kvp in sourceDictionary)
            {
                if (!destinationDictionary.ContainsKey(kvp.Key))
                {
                    destinationDictionary.Add(kvp);
                }
                else
                {
                    destinationDictionary[kvp.Key] = kvp.Value;
                }
            }
        }
        public static dynamic CopyMemberDynamicColumns(List<dynamic> dynamicObjectsList)
        {
            var copiedDynamicObject = new ExpandoObject();
            var copiedDictionary = (IDictionary<string, object>)copiedDynamicObject;

            foreach (var dynamicObject in dynamicObjectsList)
            {
                var dynamicDictionary = (IDictionary<string, object>)dynamicObject;

                foreach (var kvp in dynamicDictionary)
                {
                    if (!copiedDictionary.ContainsKey(kvp.Key))
                    {
                        copiedDictionary.Add(kvp);
                    }
                }
            }

            return copiedDynamicObject;
        }

        // Function to return grouped data based on a list of orders and a grouping key
        public static Dictionary<string, List<HouseholdMember>> GetGroupedData(List<HouseholdMember> members, Func<HouseholdMember, string> groupingKeySelector)
        {
            var groupedData = members.GroupBy(groupingKeySelector)
                                        .ToDictionary(group => group.Key, group => group.ToList());

            return groupedData;
        }
        static IDictionary<string, object> GetDynamicViewValues(dynamic dynamicObject)
        {
            return dynamicObject as IDictionary<string, object>;
        }


        static dynamic AssignDynamicProperties(dynamic dynamicObject)
        {
            IDictionary<string, object> properties = dynamicObject as IDictionary<string, object>;

            dynamic assignedObject = new ExpandoObject();
            IDictionary<string, object> assignedProperties = assignedObject as IDictionary<string, object>;

            foreach (var property in properties)
            {
                assignedProperties[property.Key] = property.Value;
            }

            return assignedObject;
        }

        public static dynamic SelectPropertiesAsDynamic(dynamic dynamicModel, string propertiesToSelect)
        {
            var selectedObject = new ExpandoObject();
            var dynamicDictionary = (IDictionary<string, object>)dynamicModel;
            var selectedDictionary = (IDictionary<string, object>)selectedObject;

            var propertyNames = propertiesToSelect.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var propertyName in propertyNames)
            {
                var trimmedPropertyName = propertyName.Trim();
                if (dynamicDictionary.ContainsKey(trimmedPropertyName))
                {
                    selectedDictionary.Add(trimmedPropertyName, dynamicDictionary[trimmedPropertyName]);
                }
            }

            return selectedObject;
        }

        static dynamic CreateDynamicModel<T>(T model, string propertyString)
        {
            string[] propertiesToSelect = propertyString.Split(',');

            IDictionary<string, object> selectedModel = new ExpandoObject();

            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (string propertyToSelect in propertiesToSelect)
            {
                PropertyInfo property = properties.FirstOrDefault(p => p.Name.Equals(propertyToSelect.Trim()));

                if (property != null)
                {
                    object value = property.GetValue(model);
                    selectedModel[propertyToSelect] = value;
                }
            }

            dynamic dynamicModel = selectedModel;
            return dynamicModel;
        }



        static Func<HouseholdDatarequestView, HouseholdDatarequestView> CreateNewStatement(string fields)
        {
            // input parameter "o"
            var xParameter = Expression.Parameter(typeof(HouseholdDatarequestView), "o");

            // new statement "new Data()"
            var xNew = Expression.New(typeof(HouseholdDatarequestView));

            // create initializers
            var bindings = fields.Split(',').Select(o => o.Trim())
                .Select(o =>
                {

                    // property "Field1"
                    var mi = typeof(HouseholdDatarequestView).GetProperty(o);

                    // original value "o.Field1"
                    var xOriginal = Expression.Property(xParameter, mi);

                    // set value "Field1 = o.Field1"
                    return Expression.Bind(mi, xOriginal);
                }
            );

            // initialization "new Data { Field1 = o.Field1, Field2 = o.Field2 }"
            var xInit = Expression.MemberInit(xNew, bindings);

            // expression "o => new Data { Field1 = o.Field1, Field2 = o.Field2 }"
            var lambda = Expression.Lambda<Func<HouseholdDatarequestView, HouseholdDatarequestView>>(xInit, xParameter);

            // compile to Func<Data, Data>
            return lambda.Compile();
        }




        public static dynamic RemoveAllNullProperties<T>(T data)
        {
            var t = data.GetType();
            var returnClass = new ExpandoObject() as IDictionary<string, object>;
            foreach (var pr in t.GetProperties())
            {
                var val = pr.GetValue(data);
                if (val is string && string.IsNullOrWhiteSpace(val.ToString()))
                {
                }
                else if (val == null)
                {
                }
                else
                {
                    returnClass.Add(pr.Name, val);
                }
            }
            return returnClass;
        }


        public static string MaskString(string input, int visibleCharacters)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            if (visibleCharacters >= input.Length)
                return new string('*', input.Length);

            int startIndex = input.Length - visibleCharacters;
            return new string('*', startIndex) + input.Substring(startIndex);
        }



        public static string ObfuscateStrings(string value)
        {
            if (string.IsNullOrEmpty(value) || value == null || value == string.Empty)
            {
                return string.Empty;
            }
            var displayCase = value;

            var partToBeObfuscated = Regex.Match(displayCase, @"[^@]*").Value;

            if (partToBeObfuscated.Length - 3 > 0)
            {
                var obfuscation = "";
                for (var i = 0; i < partToBeObfuscated.Length - 3; i++) obfuscation += "*";
                displayCase = String.Format("{0}{1}{2}{3}", displayCase[0], displayCase[1], obfuscation, displayCase.Substring(partToBeObfuscated.Length - 1));
            }
            else if (partToBeObfuscated.Length - 3 == 0)
            {
                displayCase = String.Format("{0}*{1}", displayCase[0], displayCase.Substring(2));
            }

            return displayCase;
        }

        async Task SendProcessedNotification(DataRequest dataRequest, string password)
        {
            //send to partner user who requested the data
            var parterUser = await _context.PartnerUsers.Where(p => p.UserId == dataRequest.CreatedById).FirstOrDefaultAsync();
            if (parterUser != null && dataRequest.Processed == true)
            {
                await _emailService.SendEmailAsync(parterUser.Email, "Data Request Processed", $"Your data request with reference No" + dataRequest.Id + " has been processed . Login  USR MIS to download the data. \n Use the following Credentials to access the file. \n File Password : " + password + "");
            }
        }

        public static string GenerateRandomPassword()
        {
            // Create a string of characters, numbers, special characters that allowed in the password
            string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?_-";
            Random random = new Random();

            // Select one random character at a time from the string
            // and create an array of chars
            char[] chars = new char[10];
            for (int i = 0; i < 10; i++)
            {
                chars[i] = validChars[random.Next(0, validChars.Length)];
            }
            return new string(chars);
        }
    }
}


