using System;
using System.Collections.Generic;
using System.Text;
using QA.Mobile.Database;

namespace QA.Mobile.ViewModels
{
    public class RegistrationVM
    {
        public int Id { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
        public string UniqueId { get; set; }
        public string Srn { get; set; }
        public int EnumerationAreaId { get; set; }
        public int RegistrationPlanId { get; set; }
        public int? IdentityTypeId { get; set; }
        public string IdentityNumber { get; set; }
        public string ApplicantFullName { get; set; }
        public int? ApplicantRelationshipId { get; set; }
        public int? IsApplicantHeadId { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public int? PhoneOwnershipId { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public DateTime RegistrationStartTime { get; set; }
        public DateTime RegistrationEndTime { get; set; }
        public int SurveyConsentedId { get; set; }
        public int DistrictId { get; set; }
        public int? CommunityId { get; set; }
        public DateTime SurveyDate { get; set; }
        public int? StatusId { get; set; }
        public int? RejectionReasonId { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
        public int EnumeratorId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public TimeSpan? RegistrationTimeSpan { get; set; }
        public int? ApplicantId { get; set; }
        public int? MembersCount { get; set; }
        public string EnumeratorComments { get; set; }
        public string SupervisorComments { get; set; }
        public string IdentificationPhoto { get; set; }
        public string PassportPhoto { get; set; }
        public int? IsApplicantHHMemberId { get; set; }
        public int? AlternatePhoneOwnershipId { get; set; }
        public int? HasAlternatePhoneId { get; set; }
        public int? ResideInCommunityId { get; set; }
        public int? CommunityResidenceDurationId { get; set; }
        public int? SupervisorId { get; set; }
        public DateTime? SupervisedOn { get; set; }
        public int? LostChildrenUnder5YearsId { get; set; }
        public int? NumberOfChildrenDied { get; set; }
        public int? WomanDiedDuringBirthId { get; set; }
        public int? NumberOfWomenDied { get; set; }
        public int? ApplicantConsentId { get; set; }
        public string TrackingNo { get; set; }
        public string HouseholdStructurePhoto { get; set; }
        public string TrackingSlipPhoto { get; set; }
        public int PossibleDuplicateId { get; set; }
        public int? IsNomadicHouseholdId { get; set; }
        public int? AllAdultsLocatedTogetherId { get; set; }
        public string AlternativePhoneNumber { get; set; }
        public string? CountryCode { get; set; }
        public string? OtherCountryCode { get; set; }
        public int? RespondentFingerPrintConsentId { get; set; }
        public int? RespondentFacialConsentId { get; set; }
        public int? RespondentConsentReasonId { get; set; }
        public string? RespondentConsentReasonsOther { get; set; }
        public HouseholdCharacteristics HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<RegistrationMember> HouseholdMembers { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }
        public HouseholdService HouseholdServices { get; set; }
        public List<HouseholdMemberFingerPrint> RespondentFingerprints { get; set; }
        public List<HouseholdMemberMissingFingerPrint> RespondentMissingFingerprints { get; set; }
        public List<RandomSurveyResponse> RandomSurveyResponses { get; set; }
        public List<HouseholdFamilyTree> HouseholdFamilyTrees { get; set; }
        public List<HouseholdApprovalEntry> HouseholdApprovalEntries { get; set; }
    }
    public class DataSharingRegistrationVM
    {
        public int Id { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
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
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public TimeSpan? RegistrationTimeSpan { get; set; }
        public int? ApplicantId { get; set; }
        public int? MembersCount { get; set; }
        public int? TypeId { get; set; }
        public int FailedCount { get; set; }
        public int? VillageId { get; set; }
        public string EnumeratorComments { get; set; }
        public string SupervisorComments { get; set; }
        public string IdentificationPhoto { get; set; }
        public int? IsApplicantHHMemberId { get; set; }
        public int? AlternatePhoneOwnershipId { get; set; }
        public int? HasAlternatePhoneId { get; set; }
        public int? ResideInCommunityId { get; set; }
        public int? CommunityResidenceDurationId { get; set; }
        public string ApplicantRelationship { get; set; }
        public int? SupervisorId { get; set; }
        public DateTime? SupervisedOn { get; set; }
        public HouseholdCharacteristics HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<RegistrationMember> HouseholdMembers { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public HouseholdService HouseholdService { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
    }
    public class DeclinedHouseholdQuery
    {
        public string Name { get; set; }
        public int EnumerationAreaId { get; set; }
    }
    public class HouseholdUpdatesQuery
    {
        public string Srn { get; set; }
        public int EnumerationAreaId { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class SupervisorRegistrationVM
    {
        public int Id { get; set; }
        public string UniqueId { get; set; }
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
        public string GpsAltitude { get; set; }
        public int SurveyConsentedId { get; set; }
        public int DistrictId { get; set; }
        public int? CommunityId { get; set; }
        public string SurveyLocation { get; set; }
        public DateTime SurveyDate { get; set; }
        public bool IsActive { get; set; }
        public int? StatusId { get; set; }
        public int? RejectionReasonId { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
        public int? EnumeratorId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public TimeSpan? RegistrationTimeSpan { get; set; }
        public int? ApplicantId { get; set; }
        public int? MembersCount { get; set; }
        public int? TypeId { get; set; }
        public int FailedCount { get; set; }
        public int? VillageId { get; set; }
        public string EnumeratorComments { get; set; }
        public string SupervisorComments { get; set; }
        public string IdentificationPhoto { get; set; }
        public int? IsApplicantHHMemberId { get; set; }
        public int? AlternatePhoneOwnershipId { get; set; }
        public int? HasAlternatePhoneId { get; set; }
        public int? ResideInCommunityId { get; set; }
        public int? CommunityResidenceDurationId { get; set; }
        public int ApplicantRelationshipId { get; set; }
        public int? SupervisorId { get; set; }
        public DateTime? SupervisedOn { get; set; }
        public int? LostChildenUnder5YearsId { get; set; }
        public int? NumberOfChildrenDied { get; set; }
        public int? WomanDiedDuringBirthId { get; set; }
        public int? NumberOfWomenDied { get; set; }
        public int? ApplicantConsentId { get; set; }
        public int? ApplicantConsentReasonId { get; set; }
        public string ApplicantReasonsOther { get; set; }
        public string SupervisionGpsLongitude { get; set; }
        public string SupervisionGpsLatitude { get; set; }
        public string SupervisionGpsAltitude { get; set; }
        public DateTime? SuperviserDownloadedOn { get; set; }
        public DateTime? SuperviserSyncedOn { get; set; }
    }
}
