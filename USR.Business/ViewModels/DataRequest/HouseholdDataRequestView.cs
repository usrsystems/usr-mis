using System;
using System.Collections.Generic;
using USR.Business.Models;
using static USR.ViewModels.DataRequest.HouseholdIncomeDataRequestView;

namespace USR.ViewModels.DataRequest
{
    public class HouseholdDataRequestView
    {
        public int HouseholdId { get; set; }
        public string SRN { get; set; }
        public string RegistrationCentre { get; set; }
        public string RegistrationPeriod { get; set; }
        public string IdentityType { get; set; }
        public string OtherIdentityType { get; set; }
        public string IdentityNumber { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string CommunityName { get; set; }
        public int CommunityId { get; set; }
        public DateTime? SurveyDate { get; set; }
        public DateTime? RegisteredOn { get; set; }
        public string ApplicantFirstName { get; set; }
        public string ApplicantMiddleName { get; set; }
        public string ApplicantLastName { get; set; }
        public string ApplicantOtherName { get; set; }
        public string ApplicantFullName => $"{ApplicantFirstName} {ApplicantMiddleName} {ApplicantLastName} {ApplicantOtherName}";
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public string PhoneOwnership { get; set; }
        public string IsApplicantHead { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string Address { get; set; }
        public int? NoOfMembers { get; set; }
        public double? WelfareScore { get; set; }
        public string CRFVersion { get; set; }
        public string SurveyConsented { get; set; }
        public string SurveyLocation { get; set; }
        public string HouseholdStatus { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string HasAlternatePhone { get; set; }
        public string AlternatePhoneOwnership { get; set; }
        public string ResideInCommunity { get; set; }
        public string CommunityResidenceDuration { get; set; }
        public string ScopeId { get; set; }
        public int DataRequestId { get; set; }
        public string DataRequestCode { get; set; }
        public int PartnerId { get; set; }
        public List<HouseholdMembersDataRequestView> HouseholdMembers { get; set; }
        public List<HouseholdCharacteristictsDataRequestView> HouseholdCharacteristics { get; set; }
        public List<AssetDataRequestView> HouseholdAssets { get; set; }
        public List<HouseholdIncomeDataRequestView> HouseholdIncomes { get; set; }
        public List<ServicesDataRequestView>HouseholdServices { get; set; }
        public List<HouseholdMonthsAwayView> HouseholdMonthAways { get; set; }
    }
    public class AssetDataRequestView
    {
        public int Id { get; set; }
        public string AssetCode { get; set; }
        public int HouseholdId { get; set; }
        public int AssetNumber { get; set; }
        public string AssetTypeCode { get; set; }
    }

    public class HouseholdIncomeDataRequestView
    {
        public string IncomeType { get; set; }
        public int HouseholdId { get; set; }
    }

    public class ServicesDataRequestView
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public string PrimarySchoolNonQuranic { get; set; }
        public string PrimarySchoolQuranic { get; set; }
        public string TimeToReachHealthFacility { get; set; }
        public int? HealthFacilityDistance { get; set; }
        public string FreqMobileClinicVisits { get; set; }
    }
    public class HouseholdMonthsAwayView
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public string MonthAway { get; set; }
    }

   public class HouseholdMembersDataRequestView
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public string SerialNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string IdentityNumber { get; set; }
        public string IdentityType { get; set; }
        public string OtherIdentityType { get; set; }
        public string OtherIdentityNumber { get; set; }
        public string Sex { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PregnantLactating { get; set; }
        public string Relationship { get; set; }
        public string RelationshipOther { get; set; }
        public string MotherResidesInHH { get; set; }
        public string MotherSerialNumber { get; set; }
        public string FatherResidesInHH { get; set; }
        public string FatherSerialNumber { get; set; }
        public string MaritalStatus { get; set; }
        public string CanRead { get; set; }
        public string CanWrite { get; set; }
        public string AttendingSchool { get; set; }
        public string CurrentSchoolLevel { get; set; }
        public string HasAttendedSchool { get; set; }
        public string HighestSchoolLevel { get; set; }
        public string HasDisability { get; set; }
        public string HasChronicIllness { get; set; }
        public string HasHealthInsurance { get; set; }
        public string IsMalnutritioned { get; set; }
        public string HasReceivedTreatment { get; set; }
        public string HasReceivedVaccine { get; set; }
        public string HasReceivedPrenatalCare { get; set; }
        public string WorkedLast7days { get; set; }
        public string MainActivityLast7days { get; set; }
        public string SectorLast7days { get; set; }
        public string SectorOther { get; set; }
        public string WillingToWork { get; set; }
        public string IsJobSearching { get; set; }
        public string IsLactating { get; set; }
        public string IsPregnant { get; set; }
        public string KnowsMonthOfBirth { get; set; }
        public string KnowsDateOfBirth { get; set; }
        public string MemberStatus { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Community { get; set; }
    }

    public class HouseholdCharacteristictsDataRequestView
    {
        public int HouseholdId { get; set; }
        public string HouseType { get; set; }
        public string HouseTypeOther { get; set; }
        public string HouseOwnership { get; set; }
        public string HouseOwnershipOther { get; set; }
        public string IsIdpHousehold { get; set; }
        public string IsLivingInIdpCamp { get; set; }
        public string IsNonIdpLivingAroundCamp { get; set; }
        public string IsHouseholdReturnee { get; set; }
        public string OriginState { get; set; }
        public string OriginDistrict { get; set; }
        public string IdpCamp { get; set; }
        public string ReturneeFrom { get; set; }
        public string IsRefugee { get; set; }
        public string ReturneeState { get; set; }
        public string ReturneeDistrict { get; set; }
        public string ReturneeCountry { get; set; }
        public string RefugeeCountry { get; set; }
        public string OtherRefugeeCountry { get; set; }
        public string OtherReturneeCountry { get; set; }
        public string ChangeLivingArrangement { get; set; }
        public string WaterSource { get; set; }
        public string WaterSourceOther { get; set; }
        public string WaterSourceTime { get; set; }
        public string ElectricitySource { get; set; }
        public string ElectricitySourceOther { get; set; }
        public string EnergySource { get; set; }
        public string EnergySourceOther { get; set; }
        public string HasToiletFacility { get; set; }
        public string HasToiletFacilityOther { get; set; }
        public string Toilet { get; set; }
        public string ToiletOther { get; set; }
        public string IsToiletFacilitySharedOther { get; set; }
        public int? ToiletFacilitySharedBy { get; set; }
        public string RoofMaterial { get; set; }
        public string RoofOther { get; set; }
        public string FloorMaterial { get; set; }
        public string FloorOther { get; set; }
        public string HasLandAccess { get; set; }
        public int? TotalPlotsArea { get; set; } // Assuming this is a numerical value
        public string UnitOfMeasure { get; set; }
        public string LandOwnership { get; set; }
        public string LandOwnershipOther { get; set; }
        public string HasNonAgriculturalLand { get; set; }
        public string NonAgriculturalLandUnitOfMeasure { get; set; }
        public string HasRealEstate { get; set; }
        public string HouseHoldRaiseLivestock { get; set; }
        public string MainIncomeSource { get; set; }
        public string OtherIncomeSources { get; set; }
        public string HasMemberFishing { get; set; }
        public string IsNomadHousehold { get; set; }
        public int NumberOfRooms { get; set; } 
    }


}

