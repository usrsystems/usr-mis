//using Bogus;
//using BoldReports.Processing.ObjectModels;
//using DocumentFormat.OpenXml.Spreadsheet;
//using System.Threading.Tasks;
//using USR.Business.Models;

//namespace USR.Services
//{
//    public interface ISeederService
//    {
//        Task SeedHouseholds(int count = 10);
//    }

//    public class SeederService : ISeederService
//    {
//        private readonly ApplicationDbContext _context;

//        public SeederService(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public async Task SeedHouseholds(int count = 10)
//        {
//            var enumerationAreas = await _context.EnumerationAreas
//                .Include(ea => ea.EnumerationAreaCommunities)
//                    .ThenInclude(cc => cc.ClusterCommunity)
//                    .ThenInclude(cc => cc.Community)
//                .Include(ea => ea.RegistrationPlanDistrict)
//                    .ThenInclude(rpd => rpd.District)
//                .AsNoTracking()
//                .ToListAsync();

//            if (!enumerationAreas.Any())
//            {
//                Console.WriteLine("⚠️ No EnumerationAreas found.");
//                return;
//            }

//            // ✅ Fetch distinct SystemCodeDetails for all FK fields across household tables
//            var idSets = new Dictionary<string, List<int?>>();

//            // HOUSEHOLD
//            idSets["IdentityType"] = await _context.Households.Select(h => h.IdentityTypeId).Distinct().ToListAsync();
//            idSets["IsApplicantHead"] = await _context.Households.Select(h => h.IsApplicantHeadId).Distinct().ToListAsync();
//            idSets["PhoneOwnership"] = await _context.Households.Select(h => h.PhoneOwnershipId).Distinct().ToListAsync();
//            idSets["SurveyConsented"] = await _context.Households.Select(h => h.SurveyConsentedId).Distinct().ToListAsync();
//            idSets["Status"] = await _context.Households.Select(h => h.StatusId).Distinct().ToListAsync();
//            idSets["DuplicateReason"] = await _context.Households.Select(h => h.DuplicateReasonId).Distinct().ToListAsync();
//            idSets["IsApplicantHHMember"] = await _context.Households.Select(h => h.IsApplicantHHMemberId).Distinct().ToListAsync();
//            idSets["ApplicantRelationship"] = await _context.Households.Select(h => h.ApplicantRelationshipId).Distinct().ToListAsync();
//            idSets["HasAlternatePhone"] = await _context.Households.Select(h => h.HasAlternatePhoneId).Distinct().ToListAsync();
//            idSets["AlternatePhoneOwnership"] = await _context.Households.Select(h => h.AlternatePhoneOwnershipId).Distinct().ToListAsync();
//            idSets["ResideInCommunity"] = await _context.Households.Select(h => h.ResideInCommunityId).Distinct().ToListAsync();
//            idSets["CommunityResidenceDuration"] = await _context.Households.Select(h => h.CommunityResidenceDurationId).Distinct().ToListAsync();
//            idSets["RespondentFingerPrintConsent"] = await _context.Households.Select(h => h.RespondentFingerPrintConsentId).Distinct().ToListAsync();
//            idSets["RespondentFacialConsent"] = await _context.Households.Select(h => h.RespondentFacialConsentId).Distinct().ToListAsync();
//            idSets["RespondentConsentReason"] = await _context.Households.Select(h => h.RespondentConsentReasonId).Distinct().ToListAsync();
//            idSets["LostChildrenUnder5Years"] = await _context.Households.Select(h => h.LostChildrenUnder5YearsId).Distinct().ToListAsync();
//            idSets["WomanDiedDuringBirth"] = await _context.Households.Select(h => h.WomanDiedDuringBirthId).Distinct().ToListAsync();
//            idSets["ThirdPartyVerificationStatus"] = await _context.Households.Select(h => h.ThirdPartyVerificationStatusId).Distinct().ToListAsync();
//            idSets["PossibleDuplicate"] = await _context.Households.Select(h => h.PossibleDuplicateId).Distinct().ToListAsync();
//            idSets["IsNomadicHousehold"] = await _context.Households.Select(h => h.IsNomadicHouseholdId).Distinct().ToListAsync();
//            idSets["AllAdultsLocatedTogether"] = await _context.Households.Select(h => h.AllAdultsLocatedTogetherId).Distinct().ToListAsync();
//            idSets["DataSource"] = await _context.Households.Select(h => h.DataSourceId).Distinct().ToListAsync();

//            // HouseholdMembers
//            idSets["HouseholdMembers.IdentityType"] = await _context.HouseholdMembers.Select(m => m.IdentityTypeId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.Sex"] = await _context.HouseholdMembers.Select(m => m.SexId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.KnowsDOB"] = await _context.HouseholdMembers.Select(m => m.KnowsDOBId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.KnowsMonthOfBirth"] = await _context.HouseholdMembers.Select(m => m.KnowsMonthOfBirthId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MonthOfBirth"] = await _context.HouseholdMembers.Select(m => m.MonthOfBirthId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.Relationship"] = await _context.HouseholdMembers.Select(m => m.RelationshipId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.RelationshipToHead"] = await _context.HouseholdMembers.Select(m => m.RelationshipToHeadId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsMotherResident"] = await _context.HouseholdMembers.Select(m => m.IsMotherResidentId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsFatherResident"] = await _context.HouseholdMembers.Select(m => m.IsFatherResidentId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MaritalStatus"] = await _context.HouseholdMembers.Select(m => m.MaritalStatusId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.Status"] = await _context.HouseholdMembers.Select(m => m.StatusId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsPregnant"] = await _context.HouseholdMembers.Select(m => m.IsPregnantId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberCanRead"] = await _context.HouseholdMembers.Select(m => m.MemberCanReadId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberCanWrite"] = await _context.HouseholdMembers.Select(m => m.MemberCanWriteId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsAttendingSchool"] = await _context.HouseholdMembers.Select(m => m.IsAttendingSchoolId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.CurrentSchoolLevel"] = await _context.HouseholdMembers.Select(m => m.CurrentSchoolLevelId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasAttendedSchool"] = await _context.HouseholdMembers.Select(m => m.HasAttendedSchoolId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HighestSchoolLevel"] = await _context.HouseholdMembers.Select(m => m.HighestSchoolLevelId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsMalnutritioned"] = await _context.HouseholdMembers.Select(m => m.IsMalnutritionedId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasReceivedTreatment"] = await _context.HouseholdMembers.Select(m => m.HasReceivedTreatmentId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasReceivedVaccine"] = await _context.HouseholdMembers.Select(m => m.HasReceivedVaccineId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasReceivedPreNatalCare"] = await _context.HouseholdMembers.Select(m => m.HasReceivedPreNatalCareId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasChronicIllness"] = await _context.HouseholdMembers.Select(m => m.HasChronicIllnessId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasHealthInsurance"] = await _context.HouseholdMembers.Select(m => m.HasHealthInsuranceId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.HasWorkedInMonth"] = await _context.HouseholdMembers.Select(m => m.HasWorkedInMonthId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MonthMainActivity"] = await _context.HouseholdMembers.Select(m => m.MonthMainActivityId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.Sector"] = await _context.HouseholdMembers.Select(m => m.SectorId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.IsJobSearching"] = await _context.HouseholdMembers.Select(m => m.IsJobSearchingId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.AgriculturalActivityType"] = await _context.HouseholdMembers.Select(m => m.AgriculturalActivityTypeId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberConsent"] = await _context.HouseholdMembers.Select(m => m.MemberConsentId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberConsentReason"] = await _context.HouseholdMembers.Select(m => m.MemberConsentReasonId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.NominatedAsAlternateHHHead"] = await _context.HouseholdMembers.Select(m => m.NominatedAsAlternateHHHeadId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.WorkedInOwnHouseholdFarming"] = await _context.HouseholdMembers.Select(m => m.WorkedInOwnHouseholdFarmingId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.AvaillableToWorkImmidiately"] = await _context.HouseholdMembers.Select(m => m.AvaillableToWorkImmidiatelyId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberFacialConsent"] = await _context.HouseholdMembers.Select(m => m.MemberFacialConsentId).Distinct().ToListAsync();
//            idSets["HouseholdMembers.MemberFingerprintConsent"] = await _context.HouseholdMembers.Select(m => m.MemberFingerprintConsentId).Distinct().ToListAsync();

//            // HouseholdIncome
//            idSets["HouseholdIncomes.IncomeType"] = await _context.HouseholdIncomes
//                .Select(h => (int?)h.IncomeTypeId)
//                .Distinct()
//                .ToListAsync();

//            // HouseholdAsset
//            idSets["HouseholdAssets.AssetId"] = await _context.HouseholdAssets
//                .Select(h => (int?)h.AssetId)
//                .Distinct()
//                .ToListAsync();

//            idSets["HouseholdAssets.AssetTypeId"] = await _context.HouseholdAssets
//                .Select(h => (int?)h.AssetTypeId)
//                .Distinct()
//                .ToListAsync();


//            // HouseholdService
//            idSets["HouseholdServices.PrimarySchoolNearby"] = await _context.HouseholdServices.Select(h => (int?)h.PrimarySchoolNearbyId).Distinct().ToListAsync();
//            idSets["HouseholdServices.QuranicSchoolNearBy"] = await _context.HouseholdServices.Select(h => (int?)h.QuranicSchoolNearById).Distinct().ToListAsync();
//            idSets["HouseholdServices.HealthFacilityTravelTime"] = await _context.HouseholdServices.Select(h => (int?)h.HealthFacilityTravelTimeId).Distinct().ToListAsync();
//            idSets["HouseholdServices.ClinicFrequency"] = await _context.HouseholdServices.Select(h => (int?)h.ClinicFrequencyId).Distinct().ToListAsync();
//            idSets["HouseholdServices.PrimarySchoolWalkingTime"] = await _context.HouseholdServices.Select(h => (int?)h.PrimarySchoolWalkingTimeId).Distinct().ToListAsync();

//            // HouseholdCharacteristic
//            idSets["HouseholdCharacteristics.HouseType"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.HouseTypeId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.HouseOwnership"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.HouseOwnershipId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsNomadHousehold"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsNomadHouseholdId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsIdpHousehold"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsIdpHouseholdId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsLivingInIdpCamp"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsLivingInIdpCampId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsNonIdpLivingAroundCamp"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsNonIdpLivingAroundCampId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsHouseholdReturnee"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsHouseholdReturneeId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IdpCamp"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IdpCampId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.ReturneeFrom"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.ReturneeFromId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.ReturneeCountry"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.ReturneeCountryId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsRefugee"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsRefugeeId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.RefugeeCountry"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.RefugeeCountryId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.WaterSource"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.WaterSourceId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.WaterSourceTime"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.WaterSourceTimeId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.ElectricitySource"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.ElectricitySourceId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.EnergySource"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.EnergySourceId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.Toilet"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.ToiletId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.IsToiletFacilitySharedOther"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.IsToiletFacilitySharedOtherId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.RoofMaterial"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.RoofMaterialId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.FloorMaterial"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.FloorMaterialId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.HasLandAccess"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.HasLandAccessId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.UnitOfMeasure"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.UnitOfMeasureId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.LandOwnership"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.LandOwnershipId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.HasNonAgriculturalLand"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.HasNonAgriculturalLandId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.NonAgriculturalLandUnitOfMeasure"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.NonAgriculturalLandUnitOfMeasureId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.HasRealEstate"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.HasRealEstateId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.AnyMemberFish"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.AnyMemberFishId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.LightingSource"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.LightingSourceId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.DrySeasonWaterSource"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.DrySeasonWaterSourceId).Distinct().ToListAsync();
//            idSets["HouseholdCharacteristics.WallType"] = await _context.HouseholdCharacteristics.Select(h => (int?)h.WallTypeId).Distinct().ToListAsync();

//            // -----------------------------------------------------------
//            // INLINE FUNCTION MODIFICATION IS HERE:
//            // Returns the list of IDs, or { null } if the list is empty/key is missing.
//            // -----------------------------------------------------------
//            List<int?> getSystemCodes(string codeName)
//            {
//                if (idSets.TryGetValue(codeName, out var ids) && ids.Any())
//                {
//                    // If key exists and the list has any elements (including null), return it
//                    return ids;
//                }

//                // If key not found or the list is empty, return { null } 
//                // to allow Faker.PickRandom to choose a valid null FK.
//                return new List<int?> { null };
//            }
//            // -----------------------------------------------------------


//            var latestPlanId = await _context.RegistrationPlans
//                .OrderByDescending(rp => rp.CreatedOn)
//                .Select(i => i.Id)
//                .FirstOrDefaultAsync();
//            int eaRoundRobinIndex = 0;
//            var partner = await _context.Partners
//                .Where(i => i.PartnerName == "Horn African Consultants Firm")
//                .OrderBy(p => p.Id)
//                .FirstOrDefaultAsync();
//            var enumerators = await _context.Enumerators
//                .Where(e => e.PartnerId == partner.Id)
//                .ToListAsync();

//            // Define Household Faker
//            var faker = new Faker<Household>("en")
//                .RuleFor(h => h.RegistrationPlanId, _ => latestPlanId)
//                .RuleFor(h => h.EnumerationAreaId, f =>
//                {
//                    // Choose either random or round robin
//                    var area = enumerationAreas[eaRoundRobinIndex % enumerationAreas.Count];
//                    eaRoundRobinIndex++;
//                    return area.Id;
//                })
//                .RuleFor(h => h.CommunityId, (f, h) =>
//                {
//                    var area = enumerationAreas.FirstOrDefault(ea => ea.Id == h.EnumerationAreaId);
//                    var communities = area?.EnumerationAreaCommunities.Select(i => i.ClusterCommunity).ToList().Select(cc => cc.Community)?.ToList();
//                    if (communities != null && communities.Count > 0)
//                        return f.PickRandom(communities).Id;
//                    return null;
//                })
//                .RuleFor(h => h.DistrictId, (f, h) =>
//                {
//                    var area = enumerationAreas.FirstOrDefault(ea => ea.Id == h.EnumerationAreaId);
//                    return area?.RegistrationPlanDistrict?.District?.Id ?? 0;
//                })
//                .RuleFor(h => h.PartnerId, _ => partner.Id)
//                .RuleFor(h => h.EnumeratorId, f => f.PickRandom(enumerators).Id)
//                .RuleFor(h => h.Srn, f => f.Random.Replace("S############"))
//                .RuleFor(h => h.UniqueId, f => Guid.NewGuid().ToString())
//                .RuleFor(h => h.FirstName, f => f.Name.FirstName())
//                .RuleFor(h => h.MiddleName, f => f.Name.FirstName())
//                .RuleFor(h => h.LastName, f => f.Name.LastName())
//                .RuleFor(h => h.OtherNames, f => f.Name.Suffix())
//                .RuleFor(h => h.PhoneNumber, f => f.Phone.PhoneNumber("252##########"))
//                .RuleFor(h => h.OtherPhoneNumber, f => f.Phone.PhoneNumber("252##########"))
//                .RuleFor(h => h.Address, f => f.Address.FullAddress())
//                .RuleFor(h => h.GpsLatitude, f => f.Address.Latitude().ToString())
//                .RuleFor(h => h.GpsLongitude, f => f.Address.Longitude().ToString())
//                .RuleFor(h => h.GpsAltitude, f => f.Random.Double(100, 2000).ToString())
//                .RuleFor(h => h.SurveyDate, f => f.Date.Recent(90))
//                .RuleFor(h => h.RegistrationStartTime, f => f.Date.Recent(10))
//                .RuleFor(h => h.RegistrationEndTime, (f, h) => h.RegistrationStartTime.AddMinutes(f.Random.Int(5, 30)))
//                .RuleFor(h => h.IsActive, _ => true)
//                // Uses the new safe selector:
//                .RuleFor(h => h.IdentityTypeId, f => f.PickRandom(getSystemCodes("IdentityType")))
//                .RuleFor(h => h.IsApplicantHeadId, f => f.PickRandom(getSystemCodes("IsApplicantHead"))) // Corrected key to match fetch
//                .RuleFor(h => h.PhoneOwnershipId, f => f.PickRandom(getSystemCodes("PhoneOwnership"))) // Corrected key to match fetch
//                .RuleFor(h => h.SurveyConsentedId, f => f.PickRandom(getSystemCodes("SurveyConsented"))) // Corrected key to match fetch
//                .RuleFor(h => h.StatusId, f => f.PickRandom(getSystemCodes("Status"))) // Corrected key to match fetch
//                .RuleFor(h => h.DuplicateReasonId, f => f.PickRandom(getSystemCodes("DuplicateReason"))) // Corrected key to match fetch
//                .RuleFor(h => h.IsApplicantHHMemberId, f => f.PickRandom(getSystemCodes("IsApplicantHHMember"))) // Corrected key to match fetch
//                .RuleFor(h => h.ApplicantRelationshipId, f => f.PickRandom(getSystemCodes("ApplicantRelationship"))) // Corrected key to match fetch
//                .RuleFor(h => h.HasAlternatePhoneId, f => f.PickRandom(getSystemCodes("HasAlternatePhone"))) // Corrected key to match fetch
//                .RuleFor(h => h.AlternatePhoneOwnershipId, f => f.PickRandom(getSystemCodes("AlternatePhoneOwnership"))) // Corrected key to match fetch
//                .RuleFor(h => h.ResideInCommunityId, f => f.PickRandom(getSystemCodes("ResideInCommunity"))) // Corrected key to match fetch
//                .RuleFor(h => h.CommunityResidenceDurationId, f => f.PickRandom(getSystemCodes("CommunityResidenceDuration"))) // Corrected key to match fetch
//                .RuleFor(h => h.RespondentFingerPrintConsentId, f => f.PickRandom(getSystemCodes("RespondentFingerPrintConsent"))) // Corrected key to match fetch
//                .RuleFor(h => h.RespondentFacialConsentId, f => f.PickRandom(getSystemCodes("RespondentFacialConsent"))) // Corrected key to match fetch
//                .RuleFor(h => h.RespondentConsentReasonId, f => f.PickRandom(getSystemCodes("RespondentConsentReason"))) // Corrected key to match fetch
//                .RuleFor(h => h.LostChildrenUnder5YearsId, f => f.PickRandom(getSystemCodes("LostChildrenUnder5Years"))) // Corrected key to match fetch
//                .RuleFor(h => h.WomanDiedDuringBirthId, f => f.PickRandom(getSystemCodes("WomanDiedDuringBirth"))) // Corrected key to match fetch
//                .RuleFor(h => h.ThirdPartyVerificationStatusId, f => f.PickRandom(getSystemCodes("ThirdPartyVerificationStatus"))) // Corrected key to match fetch
//                .RuleFor(h => h.IsNomadicHouseholdId, f => f.PickRandom(getSystemCodes("IsNomadicHousehold"))) // Corrected key to match fetch
//                .RuleFor(h => h.AllAdultsLocatedTogetherId, f => f.PickRandom(getSystemCodes("AllAdultsLocatedTogether"))) // Corrected key to match fetch
//                .RuleFor(h => h.DataSourceId, f => f.PickRandom(getSystemCodes("DataSource"))) // Corrected key to match fetch

//                .RuleFor(h => h.MembersCount, f => f.Random.Int(1, 10))
//                .RuleFor(h => h.WelfareScore, f => Math.Round(f.Random.Double(0, 1), 2))
//                .RuleFor(h => h.AppVersion, f => f.System.Version().ToString())
//                .RuleFor(h => h.AppBuild, f => f.Random.Number(100, 999).ToString())
//                .RuleFor(h => h.Consent, f => "Yes")
//                .RuleFor(h => h.ConsentWithdrawn, _ => false)
//                .RuleFor(h => h.RefId, f => Guid.NewGuid().ToString())
//                .RuleFor(h => h.ScopeHouseholdId, f => $"HH-{f.Random.AlphaNumeric(6).ToUpper()}")
//                .RuleFor(h => h.HouseholdMembers, (f, h) =>
//                {
//                    var memberFaker = new Faker<HouseholdMember>()
//                        .RuleFor(m => m.HouseholdId, _ => h.Id)
//                        // Uses the new safe selector:
//                        .RuleFor(m => m.IdentityTypeId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IdentityType")))
//                        .RuleFor(m => m.SexId, f => f.PickRandom(getSystemCodes("HouseholdMembers.Sex")))
//                        .RuleFor(m => m.KnowsDOBId, f => f.PickRandom(getSystemCodes("HouseholdMembers.KnowsDOB")))
//                        .RuleFor(m => m.KnowsMonthOfBirthId, f => f.PickRandom(getSystemCodes("HouseholdMembers.KnowsMonthOfBirth")))
//                        .RuleFor(m => m.MonthOfBirthId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MonthOfBirth")))
//                        .RuleFor(m => m.RelationshipId, f => f.PickRandom(getSystemCodes("HouseholdMembers.Relationship")))
//                        .RuleFor(m => m.RelationshipToHeadId, f => f.PickRandom(getSystemCodes("HouseholdMembers.RelationshipToHead")))
//                        .RuleFor(m => m.IsMotherResidentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IsMotherResident")))
//                        .RuleFor(m => m.IsFatherResidentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IsFatherResident")))
//                        .RuleFor(m => m.MaritalStatusId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MaritalStatus")))
//                        .RuleFor(m => m.StatusId, f => f.PickRandom(getSystemCodes("HouseholdMembers.Status")))
//                        .RuleFor(m => m.IsPregnantId, f => f.Random.Bool(0.8f) ? f.PickRandom(getSystemCodes("HouseholdMembers.IsPregnant")) : null)
//                        .RuleFor(m => m.MemberCanReadId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberCanRead")))
//                        .RuleFor(m => m.MemberCanWriteId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberCanWrite")))
//                        .RuleFor(m => m.IsAttendingSchoolId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IsAttendingSchool")))
//                        .RuleFor(m => m.CurrentSchoolLevelId, f => f.PickRandom(getSystemCodes("HouseholdMembers.CurrentSchoolLevel")))
//                        .RuleFor(m => m.HasAttendedSchoolId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasAttendedSchool")))
//                        .RuleFor(m => m.HighestSchoolLevelId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HighestSchoolLevel")))
//                        .RuleFor(m => m.IsMalnutritionedId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IsMalnutritioned")))
//                        .RuleFor(m => m.HasReceivedTreatmentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasReceivedTreatment")))
//                        .RuleFor(m => m.HasReceivedVaccineId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasReceivedVaccine")))
//                        .RuleFor(m => m.HasReceivedPreNatalCareId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasReceivedPreNatalCare")))
//                        .RuleFor(m => m.HasChronicIllnessId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasChronicIllness")))
//                        .RuleFor(m => m.HasHealthInsuranceId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasHealthInsurance")))
//                        .RuleFor(m => m.HasWorkedInMonthId, f => f.PickRandom(getSystemCodes("HouseholdMembers.HasWorkedInMonth")))
//                        .RuleFor(m => m.MonthMainActivityId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MonthMainActivity")))
//                        .RuleFor(m => m.SectorId, f => f.PickRandom(getSystemCodes("HouseholdMembers.Sector")))
//                        .RuleFor(m => m.IsJobSearchingId, f => f.PickRandom(getSystemCodes("HouseholdMembers.IsJobSearching")))
//                        .RuleFor(m => m.AgriculturalActivityTypeId, f => f.PickRandom(getSystemCodes("HouseholdMembers.AgriculturalActivityType")))
//                        .RuleFor(m => m.MemberConsentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberConsent")))
//                        .RuleFor(m => m.MemberConsentReasonId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberConsentReason")))
//                        .RuleFor(m => m.NominatedAsAlternateHHHeadId, f => f.PickRandom(getSystemCodes("HouseholdMembers.NominatedAsAlternateHHHead")))
//                        .RuleFor(m => m.WorkedInOwnHouseholdFarmingId, f => f.PickRandom(getSystemCodes("HouseholdMembers.WorkedInOwnHouseholdFarming")))
//                        .RuleFor(m => m.AvaillableToWorkImmidiatelyId, f => f.PickRandom(getSystemCodes("HouseholdMembers.AvaillableToWorkImmidiately")))
//                        .RuleFor(m => m.MemberFacialConsentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberFacialConsent")))
//                        .RuleFor(m => m.MemberFingerprintConsentId, f => f.PickRandom(getSystemCodes("HouseholdMembers.MemberFingerprintConsent")))

//                        // --- Demographic and metadata fields ---
//                        .RuleFor(m => m.FirstName, f => f.Name.FirstName())
//                        .RuleFor(m => m.MiddleName, f => f.Random.Bool(0.5f) ? f.Name.FirstName() : null)
//                        .RuleFor(m => m.LastName, f => f.Name.LastName())
//                        .RuleFor(m => m.IdentityNumber, f => f.Random.ReplaceNumbers("3########"))
//                        .RuleFor(m => m.DateOfBirth, f => f.Date.Past(70, DateTime.Now.AddYears(-5)))
//                        .RuleFor(m => m.PhoneNumber, f => f.Phone.PhoneNumber("07########"));

//                    return memberFaker.Generate(f.Random.Int(2, 7)); // 2–7 members per HH
//                })
//                .RuleFor(h => h.HouseholdServices, (f, h) =>
//                {
//                    var householdService = new Faker<HouseholdService>()
//                        .RuleFor(m => m.HouseholdId, _ => h.Id)
//                        .RuleFor(x => x.PrimarySchoolNearbyId, f => f.PickRandom(getSystemCodes("HouseholdServices.PrimarySchoolNearby")))
//                        .RuleFor(x => x.QuranicSchoolNearById, f => f.PickRandom(getSystemCodes("HouseholdServices.QuranicSchoolNearBy")))
//                        .RuleFor(x => x.HealthFacilityTravelTimeId, f => f.PickRandom(getSystemCodes("HouseholdServices.HealthFacilityTravelTime")))
//                        .RuleFor(x => x.HealthFacilityDistance, f => Math.Round(f.Random.Decimal(0, 10), 1))
//                        .RuleFor(x => x.ClinicFrequencyId, f => f.PickRandom(getSystemCodes("HouseholdServices.ClinicFrequency")))
//                        .RuleFor(x => x.PrimarySchoolWalkingTimeId, f => f.PickRandom(getSystemCodes("HouseholdServices.PrimarySchoolWalkingTime")));

//                    return householdService.Generate(1)[0];
//                })
//                .RuleFor(h => h.HouseholdCharacteristics, (f, h) =>
//                {
//                    var characteristicFaker = new Faker<HouseholdCharacteristic>()
//                        .RuleFor(m => m.HouseholdId, _ => h.Id)
//                        .RuleFor(x => x.HouseTypeId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.HouseType")))
//                        .RuleFor(x => x.HouseOwnershipId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.HouseOwnership")))
//                        .RuleFor(x => x.IsNomadHouseholdId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsNomadHousehold")))
//                        .RuleFor(x => x.IsIdpHouseholdId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsIdpHousehold")))
//                        .RuleFor(x => x.IsLivingInIdpCampId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsLivingInIdpCamp")))
//                        .RuleFor(x => x.IsNonIdpLivingAroundCampId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsNonIdpLivingAroundCamp")))
//                        .RuleFor(x => x.IsHouseholdReturneeId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsHouseholdReturnee")))
//                        .RuleFor(x => x.IdpCampId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IdpCamp")))
//                        .RuleFor(x => x.ReturneeFromId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.ReturneeFrom")))
//                        .RuleFor(x => x.ReturneeCountryId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.ReturneeCountry")))
//                        .RuleFor(x => x.IsRefugeeId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsRefugee")))
//                        .RuleFor(x => x.RefugeeCountryId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.RefugeeCountry")))
//                        .RuleFor(x => x.WaterSourceId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.WaterSource")))
//                        .RuleFor(x => x.WaterSourceTimeId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.WaterSourceTime")))
//                        .RuleFor(x => x.ElectricitySourceId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.ElectricitySource")))
//                        .RuleFor(x => x.EnergySourceId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.EnergySource")))
//                        .RuleFor(x => x.ToiletId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.Toilet")))
//                        .RuleFor(x => x.IsToiletFacilitySharedOtherId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.IsToiletFacilitySharedOther")))
//                        .RuleFor(x => x.RoofMaterialId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.RoofMaterial")))
//                        .RuleFor(x => x.FloorMaterialId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.FloorMaterial")))
//                        .RuleFor(x => x.HasLandAccessId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.HasLandAccess")))
//                        .RuleFor(x => x.UnitOfMeasureId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.UnitOfMeasure")))
//                        .RuleFor(x => x.LandOwnershipId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.LandOwnership")))
//                        .RuleFor(x => x.HasNonAgriculturalLandId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.HasNonAgriculturalLand")))
//                        .RuleFor(x => x.NonAgriculturalLandUnitOfMeasureId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.NonAgriculturalLandUnitOfMeasure")))
//                        .RuleFor(x => x.HasRealEstateId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.HasRealEstate")))
//                        .RuleFor(x => x.AnyMemberFishId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.AnyMemberFish")))
//                        .RuleFor(x => x.LightingSourceId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.LightingSource")))
//                        .RuleFor(x => x.DrySeasonWaterSourceId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.DrySeasonWaterSource")))
//                        .RuleFor(x => x.WallTypeId, f => f.PickRandom(getSystemCodes("HouseholdCharacteristics.WallType")));

//                    return characteristicFaker.Generate(1)[0];
//                })
//                .RuleFor(h => h.HouseholdIncomes, (f, h) =>
//                {
//                    var incomeFaker = new Faker<HouseholdIncome>()
//                        .RuleFor(m => m.HouseholdId, _ => h.Id)
//                        .RuleFor(x => x.IncomeTypeId, f => f.PickRandom(getSystemCodes("HouseholdIncomes.IncomeType")));

//                    return incomeFaker.Generate(f.Random.Int(1, 5));
//                })
//                .RuleFor(h => h.HouseholdAssets, (f, h) =>
//                {
//                    var householdAssets = new Faker<HouseholdAsset>()
//                        .RuleFor(a => a.HouseholdId, _ => h.Id)
//                        .RuleFor(a => a.AssetId, f => f.PickRandom(getSystemCodes("HouseholdAssets.AssetId")))
//                        .RuleFor(a => a.AssetTypeId, f => f.PickRandom(getSystemCodes("HouseholdAssets.AssetTypeId")))
//                        .RuleFor(a => a.AssetNumber, f => f.Random.Int(1, 10))
//                        .RuleFor(a => a.GpsAltitude, f => f.Address.Latitude().ToString("F6"))
//                        .RuleFor(a => a.GpsLatitude, f => f.Address.Latitude().ToString("F6"))
//                        .RuleFor(a => a.GpsLongitude, f => f.Address.Longitude().ToString("F6"))
//                        .RuleFor(a => a.AssetPhoto, f => f.Image.PicsumUrl());

//                    return householdAssets.Generate(f.Random.Int(1, 5));
//                });
//            var households = faker.Generate(count);
//            await _context.Households.AddRangeAsync(households);
//            await _context.SaveChangesAsync();
//        }
//    }
//}
