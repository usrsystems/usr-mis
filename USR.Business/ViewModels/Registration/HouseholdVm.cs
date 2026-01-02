using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Api.ViewModels;
using USR.Business.Models;
using USR.ViewModels.DataRequest;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    public class HouseholdVm:PaginationFilter
    {
        public int Id { get; set; }
        public Guid UniqueId { get; set; }
        public string Srn { get; set; }
        public int RegistrationPeriodId { get; set; }
        public int RegistrationCentreId { get; set; }
        public int? IdentityTypeId { get; set; }
        public string IdentityNumber { get; set; }
        public string ApplicantFullName { get; set; }
        public int IsApplicantHeadId { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public int? PhoneOwnershipId { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public int SurveyConsentedId { get; set;}
        public int DistrictId { get; set; }
        public int? CommunityId { get; set; }
        public string SurveyLocation { get; set; }
        public DateTime? SurveyDate { get; set; }
        public bool IsActive { get; set; }
        public int? StatusId { get; set; }
        public int? RejectionReasonId { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
        public int? EnumeratorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string OtherNames { get; set; }
        public TimeSpan? RegistrationTimeSpan { get; set; }
        public int? MembersCount { get; set; }
        public int? ApplicantId { get; set; }
        public int? TypeId { get; set; }
        public int FailedCount { get; set; }
        public int? VillageId { get; set; }
        public string EnumeratorComments { get; set; }
        public string SupervisorComments { get; set; }
        public string IdentificationPhoto { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public int? IsApplicantHHMemberId { get; set; }
        public string ApplicantRelationship { get; set; }
        public int? HasAlternatePhoneId { get; set; }
        public int? AlternatePhoneOwnershipId { get; set; }
        public int? ResideInCommunityId { get; set; }
        public int? CommunityResidenceDurationId { get; set; }
        public HouseholdCharacteristicVM HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public HouseholdServiceVM HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }

    }

    public class DataExchangeHouseholdVm
    {
        public Guid UniqueId { get; set; }
        public string Srn { get; set; }
        public int RegistrationPeriodId { get; set; }
        public int RegistrationCentreId { get; set; }
        public int? IdentityTypeId { get; set; }
        public string IdentityNumber { get; set; }
        public string ApplicantFullName { get; set; }
        public int IsApplicantHeadId { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public int? PhoneOwnershipId { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public int SurveyConsentedId { get; set; }
        public int DistrictId { get; set; }
        public int? CommunityId { get; set; }
        public string SurveyLocation { get; set; }
        public DateTime? SurveyDate { get; set; }
        public bool IsActive { get; set; }
        public int? StatusId { get; set; }
        public int? RejectionReasonId { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
        public int? EnumeratorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string OtherNames { get; set; }
        public int? MembersCount { get; set; }
        public int? ApplicantId { get; set; }
        public int? TypeId { get; set; }
        public int FailedCount { get; set; }
        public int? VillageId { get; set; }
        public string EnumeratorComments { get; set; }
        public string SupervisorComments { get; set; }
        public string IdentificationPhoto { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public double? WelfareScore { get; set; }
        public List<HouseholdAssetExchangeVM> HouseholdAssets { get; set; }
        public List<HouseholdCharacteristicExchangeVM> HouseholdCharacteristics { get; set; }
        public List<HouseholdMemberExchangeVM> HouseholdMembers { get; set; }
        public List<HouseholdServiceExchangeVM> HouseholdServices { get; set; }
        public List<HouseholdIncomeExchangeVM> HouseholdIncomes { get; set; }
        public List<HouseholdMonthAwayExchangeVM> HouseholdMonthsAways { get; set; }
    }
    public class HouseholdMemberExchangeVM
    {
        public int HouseholdId { get; set; }
        public string SerialNumber { get; set; }
        public string IdentityNumber { get; set; }
        public int? IdentityTypeId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string MemberFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";
        public int? SexId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? KnowsDOBId { get; set; }
        public int? AgeInYears { get; set; }
        public int? AgeInMonths { get; set; }
        public int? MonthOfBirthId { get; set; }
        public int? RelationshipId { get; set; }
        public string RelationshipOther { get; set; }
        public int? IsMotherResidentId { get; set; }
        public string MotherSerialNumber { get; set; }
        public int? MotherId { get; set; }
        public int? IsFatherResidentId { get; set; }
        public string FatherSerialNumber { get; set; }
        public int? FatherId { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? StatusId { get; set; }
        public int? IsPregnantId { get; set; }
        public int? MemberCanReadId { get; set; }
        public int? MemberCanWriteId { get; set; }
        public int? IsAttendingSchoolId { get; set; }
        public int? CurrentSchoolLevelId { get; set; }
        public int? HasAttendedSchoolId { get; set; }
        public int? HighestSchoolLevelId { get; set; }
        public int? IsMalnutritionedId { get; set; }
        public int? HasReceivedTreatmentId { get; set; }
        public int? HasReceivedVaccineId { get; set; }
        public int? HasReceivedPreNatalCareId { get; set; }
        public int? HasDisabilityId { get; set; }
        public int? HasChronicIllnessId { get; set; }
        public int? HasHealthInsuranceId { get; set; }
        public int? HasWorkedInMonthId { get; set; }
        public int? MonthMainActivityId { get; set; }
        public int? SectorId { get; set; }
        public string SectorOther { get; set; }
        public int? IsJobSearchingId { get; set; }
        public string IdentificationPhoto { get; set; }
        public bool IsApplicant { get; set; }
    }
    public class HouseholdCharacteristicExchangeVM
    {
        public int HouseholdId { get; set; }
        public int HouseTypeId { get; set; }
        public string HouseTypeOther { get; set; }
        public int HouseOwnershipId { get; set; }
        public string HouseOwnershipOther { get; set; }
        public int? IsNomadHouseholdId { get; set; }
        public int IsIdpHouseholdId { get; set; }
        public int IsLivingInIdpCampId { get; set; }
        public int? IsNonIdpLivingAroundCampId { get; set; }
        public int IsHouseholdReturneeId { get; set; }
        public int? ChangeLivingArrangementId { get; set; }
        public int WaterSourceId { get; set; }
        public string WaterSourceOther { get; set; }
        public int ElectricitySourceId { get; set; }
        public string ElectricitySourceOther { get; set; }
        public int EnergySourceId { get; set; }
        public string EnergySourceOther { get; set; }
        public int HasToiletFacilityId { get; set; }
        public string HasToiletFacilityOther { get; set; }
        public int? ToiletId { get; set; }
        public string ToiletOther { get; set; }
        public int? IsToiletFacilitySharedOtherId { get; set; }
        public int? ToiletFacilitySharedBy { get; set; }
        public int NumberOfRooms { get; set; }
        public int? RoofMaterialId { get; set; }
        public string RoofOther { get; set; }
        public int? FloorMaterialId { get; set; }
        public string FloorOther { get; set; }
        public int HasLandAccessId { get; set; }
        public int? TotalPlotsArea { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public int? LandOwnershipId { get; set; }
        public string LandOwnershipOther { get; set; }
        public int? HasNonAgriculturalLandId { get; set; }
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public int? HasRealEstateId { get; set; }
        public int? HouseHoldRaiseLivestockId { get; set; }
        public int? HeadOnLivestockMonthsAway { get; set; }
        public int? AnyMemberFishId { get; set; }

    }

    public class HouseholdIncomeExchangeVM
    {
        public int HouseholdId { get; set; }
        public int IncomeTypeId { get; set; }

    }
    public class HouseholdMonthAwayExchangeVM
    {
        public int HouseholdId { get; set; }
        public int MonthId { get; set; }
    }
    public class HouseholdAssetExchangeVM
    {
        public int HouseholdId { get; set; }
        public int AssetId { get; set; }
        public int AssetTypeId { get; set; }
        public int AssetNumber { get; set; }
    }


    public class HouseholdServiceExchangeVM
    {
        public int HouseholdId { get; set; }
        public int PrimarySchoolNearbyId { get; set; }
        public int? QuranicSchoolNearById { get; set; }
        public int? HealthFacilityTravelTimeId { get; set; }
        public int? HealthFacilityDistance { get; set; }
        public int? ClinicFrequencyId { get; set; }

    }


    public class DataSharingHouseholdsVm:ErrorApi
    {
        public IPagedList<HouseholdDataRequestView> Households { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
    }

}
