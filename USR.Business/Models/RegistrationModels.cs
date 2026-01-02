using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class Household : ApprovalFields
    {
        public int Id { get; set; }

        [DisplayName("SRN")]
        public string Srn { get; set; }

        public string UniqueId { get; set; }

        [DisplayName("Registration Plan")]
        public int RegistrationPlanId { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }


        [DisplayName("EnumerationArea Point")]
        public int? EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Village")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }

        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }
        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }
        public int? ApplicantId { get; set; }

        [DisplayName("Unique ID")]
        public string IdentityNumber { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName("Third Name")]
        public string LastName { get; set; }
        [DisplayName("Other Names")]
        public string OtherNames { get; set; }

        [DisplayName("Applicant Full Name")]
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        [DisplayName("Is Applicant Head?")]
        public int? IsApplicantHeadId { get; set; }
        public SystemCodeDetail IsApplicantHead { get; set; }

        [DisplayName("Main Phone Number"), StringLength(15), MaxLength(15)]
        public string PhoneNumber { get; set; }


        [DisplayName("Who owns the main phone number?")]
        public int? PhoneOwnershipId { get; set; }
        public SystemCodeDetail PhoneOwnership { get; set; }

        [DisplayName("Other Phone  Number"), StringLength(15), MaxLength(15)]
        public string OtherPhoneNumber { get; set; }

        [DisplayName("Household Address ")]
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public int? SurveyConsentedId { get; set; }
        public SystemCodeDetail SurveyConsented { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]

        [DisplayName("Survey Date")]
        public DateTime? SurveyDate { get; set; }

        [DisplayName("Record Age(Days)")]
        public int RecordAge => (int)DateTime.UtcNow.Subtract((DateTime)SurveyDate).TotalDays;

        [DisplayName("Is Active?")]
        public bool IsActive { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; } 

        [DisplayName("Enumerator")]
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public int? TypeId { get; set; }

        [DisplayName("Number of Household Members")]
        public int? MembersCount { get; set; }

        [DisplayName("Registration Start Time")]
        public DateTime RegistrationStartTime { get; set; }

        [DisplayName("Registration End Time")]
        public DateTime RegistrationEndTime { get; set; }

        public List<HouseholdMember> HouseholdMembers { get; set; }
        public HouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }
        public HouseholdService HouseholdServices { get; set; }

        public string Consent { get; set; }

        public bool ConsentWithdrawn { get; set; }

        public DateTime? ConsentWithdrawnOn { get; set; }

        public string IdentificationPhoto { get; set; }

        [DisplayName("Welfare Score")]
        public double? WelfareScore { get; set; }
        public string RefId { get; set; }
        public string ScopeHouseholdId { get; set; }

        public int? DuplicateReasonId { get; set; }
        public SystemCodeDetail DuplicateReason { get; set; }

        [DisplayName("Is Applicant a Member of the Household")]
        public int? IsApplicantHHMemberId { get; set; }
        public SystemCodeDetail IsApplicantHHMember { get; set; }

        [DisplayName("What is relationship of the Applicant to the Household?")]
        public int? ApplicantRelationshipId { get; set; }
        public SystemCodeDetail ApplicantRelationship { get; set; }

        [DisplayName("Do you have an alternative Phone Number?")]
        public int? HasAlternatePhoneId { get; set; }
        public SystemCodeDetail HasAlternatePhone { get; set; }

        [DisplayName("Who owns the alternative phone number?")]
        public int? AlternatePhoneOwnershipId { get; set; }
        public SystemCodeDetail AlternatePhoneOwnership { get; set; }

        [DisplayName("Does your household usually reside in [community]?")]
        public int? ResideInCommunityId { get; set; }
        public SystemCodeDetail ResideInCommunity { get; set; }

        [DisplayName("If Yes, how long has the household been a resident in [community]?")]
        public int? CommunityResidenceDurationId { get; set; }
        public SystemCodeDetail CommunityResidenceDuration { get; set; }
        public int? RespondentFingerPrintConsentId { get; set; }
        public SystemCodeDetail RespondentFingerPrintConsent { get; set; }

        public int? RespondentFacialConsentId { get; set; }
        public SystemCodeDetail RespondentFacialConsent { get; set; }

        public int? RespondentConsentReasonId { get; set; }

        public SystemCodeDetail RespondentConsentReason { get; set; }

        public string RespondentConsentReasonsOther { get; set; }

        /*Data Migration Fields*/
        public string ProgrammeRecipientType { get; set; }
        public string ScopeId { get; set; }
        public string CRFVersion { get; set; }
        public string Phase { get; set; }

        [DisplayName("Supervisor")]
        public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }

        [DisplayName("Supervised On")]
        public DateTime? SupervisedOn { get; set; }

        [DisplayName("Superviser Synced On")]
        public DateTime? SuperviserSyncedOn { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public int? DeviceId { get; set; }
        public Device Device { get; set; }
        public string OtherCountryCode { get; set; }
        public int? LostChildrenUnder5YearsId { get; set; }

        public SystemCodeDetail LostChildrenUnder5Years { get; set; }

        public int? NumberOfChildrenDied { get; set; }

        public int? WomanDiedDuringBirthId { get; set; }

        public SystemCodeDetail WomanDiedDuringBirth { get; set; }

        [DisplayName("No of Women Died")]
        public int? NumberOfWomenDied { get; set; }
        public int? ThirdPartyVerificationStatusId { get; set; }
        public SystemCodeDetail ThirdPartyVerificationStatus { get; set; }
        public DateTime? ThirdPartyVerificationDate { get; set; }
        public int? TrackingDetailId { get; set; }
        public RegistrationTrackingDetail TrackingDetail { get; set; }
        public string HouseholdStructurePhoto { get; set; }
        public string TrackingSlipPhoto { get; set; }
        public int? PossibleDuplicateId { get; set; }
        public SystemCodeDetail PossibleDuplicate { get; set; }
        public int? IsNomadicHouseholdId { get; set; }
        public SystemCodeDetail IsNomadicHousehold { get; set; }
        public int? AllAdultsLocatedTogetherId { get; set; }
        public SystemCodeDetail AllAdultsLocatedTogether { get; set; }
        public int? PartnerId { get; set; }
        public Partner Partner { get; set; }
        public int? DataSourceId { get; set; }
        public SystemCodeDetail DataSource { get; set; }


    }

    public class ThirdPartyHousehold : ApprovalFields
    {
        public int Id { get; set; }

        public int ThirdPartySampleDetailId { get; set; }
        public ThirdPartySampleDetail ThirdPartySampleDetail { get; set; }

        public string Srn { get; set; }
        public string UniqueId { get; set; }

        [DisplayName("Registration Plan")]
        public int RegistrationPlanId { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }


        [DisplayName("EnumerationArea Point")]
        public int? EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Village")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }

        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }
        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }
        public int? ApplicantId { get; set; }

        [DisplayName("Unique ID")]
        public string IdentityNumber { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName("Third Name")]
        public string LastName { get; set; }
        [DisplayName("Other Names")]
        public string OtherNames { get; set; }

        [DisplayName("Applicant Full Name")]
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        [DisplayName("Is Applicant Head?")]
        public int? IsApplicantHeadId { get; set; }
        public SystemCodeDetail IsApplicantHead { get; set; }

        [DisplayName("Main Phone Number"), StringLength(15), MaxLength(15)]
        public string PhoneNumber { get; set; }


        [DisplayName("Who owns the main phone number?")]
        public int? PhoneOwnershipId { get; set; }
        public SystemCodeDetail PhoneOwnership { get; set; }

        [DisplayName("Other Phone  Number"), StringLength(15), MaxLength(15)]
        public string OtherPhoneNumber { get; set; }

        [DisplayName("Household Address ")]
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public int? SurveyConsentedId { get; set; }
        public SystemCodeDetail SurveyConsented { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]

        [DisplayName("Survey Date")]
        public DateTime? SurveyDate { get; set; }

        [DisplayName("Record Age(Days)")]
        public int RecordAge => (int)DateTime.UtcNow.Subtract((DateTime)SurveyDate).TotalDays;

        [DisplayName("Is Active?")]
        public bool IsActive { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Enumerator")]
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public int? TypeId { get; set; }

        [DisplayName("Number of Household Members")]
        public int? MembersCount { get; set; }

        [DisplayName("Registration Start Time")]
        public DateTime RegistrationStartTime { get; set; }

        [DisplayName("Registration End Time")]
        public DateTime RegistrationEndTime { get; set; }

        public List<ThirdPartyHouseholdMember> HouseholdMembers { get; set; }
        public ThirdPartyHouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public List<ThirdPartyHouseholdAsset> HouseholdAssets { get; set; }
        public List<ThirdPartyHouseholdIncome> HouseholdIncomes { get; set; }
        public ThirdPartyHouseholdService HouseholdServices { get; set; }

        public string Consent { get; set; }

        public bool ConsentWithdrawn { get; set; }

        public DateTime? ConsentWithdrawnOn { get; set; }

        public string IdentificationPhoto { get; set; }

        [DisplayName("Welfare Score")]
        public double? WelfareScore { get; set; }
        public string RefId { get; set; }
        public string ScopeHouseholdId { get; set; }

        public int? DuplicateReasonId { get; set; }
        public SystemCodeDetail DuplicateReason { get; set; }

        [DisplayName("Is Applicant a Member of the Household")]
        public int? IsApplicantHHMemberId { get; set; }
        public SystemCodeDetail IsApplicantHHMember { get; set; }

        [DisplayName("What is relationship of the Applicant to the Household?")]
        public int? ApplicantRelationshipId { get; set; }
        public SystemCodeDetail ApplicantRelationship { get; set; }

        [DisplayName("Do you have an alternative Phone Number?")]
        public int? HasAlternatePhoneId { get; set; }
        public SystemCodeDetail HasAlternatePhone { get; set; }

        [DisplayName("Who owns the alternative phone number?")]
        public int? AlternatePhoneOwnershipId { get; set; }
        public SystemCodeDetail AlternatePhoneOwnership { get; set; }

        [DisplayName("Does your household usually reside in [community]?")]
        public int? ResideInCommunityId { get; set; }
        public SystemCodeDetail ResideInCommunity { get; set; }

        [DisplayName("If Yes, how long has the household been a resident in [community]?")]
        public int? CommunityResidenceDurationId { get; set; }
        public SystemCodeDetail CommunityResidenceDuration { get; set; }
        public int? RespondentFingerPrintConsentId { get; set; }
        public SystemCodeDetail RespondentFingerPrintConsent { get; set; }

        public int? RespondentFacialConsentId { get; set; }
        public SystemCodeDetail RespondentFacialConsent { get; set; }

        public int? RespondentConsentReasonId { get; set; }

        public SystemCodeDetail RespondentConsentReason { get; set; }

        public string RespondentConsentReasonsOther { get; set; }

        /*Data Migration Fields*/
        public string ProgrammeRecipientType { get; set; }
        public string ScopeId { get; set; }
        public string CRFVersion { get; set; }
        public string Phase { get; set; }

        [DisplayName("Supervisor")]
        public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }

        [DisplayName("Supervised On")]
        public DateTime? SupervisedOn { get; set; }

        [DisplayName("Superviser Synced On")]
        public DateTime? SuperviserSyncedOn { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public int? DeviceId { get; set; }
        public Device Device { get; set; }
        public string OtherCountryCode { get; set; }
        public int? LostChildrenUnder5YearsId { get; set; }

        public SystemCodeDetail LostChildrenUnder5Years { get; set; }

        public int? NumberOfChildrenDied { get; set; }

        public int? WomanDiedDuringBirthId { get; set; }

        public SystemCodeDetail WomanDiedDuringBirth { get; set; }

        [DisplayName("No of Women Died")]
        public int? NumberOfWomenDied { get; set; }
        public int? ThirdPartyVerificationStatusId { get; set; }
        public SystemCodeDetail ThirdPartyVerificationStatus { get; set; }
        public DateTime? ThirdPartyVerificationDate { get; set; }
        public string HouseholdStructurePhoto { get; set; }
        public string TrackingSlipPhoto { get; set; }
        public int? PossibleDuplicateId { get; set; }
        public SystemCodeDetail PossibleDuplicate { get; set; }
        public int? IsNomadicHouseholdId { get; set; }
        public SystemCodeDetail IsNomadicHousehold { get; set; }
        public int? AllAdultsLocatedTogetherId { get; set; }
        public SystemCodeDetail AllAdultsLocatedTogether { get; set; }
        public int? PartnerId { get; set; }
        public Partner Partner { get; set; }
        public int? DataSourceId { get; set; }
        public SystemCodeDetail DataSource { get; set; }
    }

    public class HouseholdMember
    {

        public int Id { get; set; }

        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }

        [DisplayName("Member Unique Id")]
        public string MemberUniqueId { get; set; }


        [DisplayName("National IDs")]
        public string IdentityNumber { get; set; }

        [DisplayName("Other ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }

        [DisplayName("Other ID Number")]
        public string OtherIdentityNumber { get; set; }

        [DisplayName("First Name")] 
        public string FirstName { get; set; }
        [DisplayName("Second Name")] 
        public string MiddleName { get; set; }
        [DisplayName("Third Name")] 
        public string LastName { get; set; }

        [DisplayName("Other Names")] 
        public string OtherNames { get; set; }
        [DisplayName("Member Name")]
        public string MemberFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }

        [DisplayName("Mother Fourth Name")]
        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";

        [DisplayName("Sex")] 
        public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Current Age in Years")]
        public int? Age
        {
            get
            {
                if (DateOfBirth == null)
                    return null;
                DateTime now = DateTime.Today;
                int age = now.Year - ((DateTime)DateOfBirth).Year;
                if (DateOfBirth > now.AddYears(-age)) age--;
                return age;
            }
        }

        [DisplayName("Knows exact date of birth")]
        public int? KnowsDOBId { get; set; }
        public SystemCodeDetail KnowsDOB { get; set; }

        [DisplayName("Age in Years - Based on Survey Date")]
        public int? AgeInYears { get; set; }

        [DisplayName("Age in Months - Based on Survey Date")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Knows exact month of birth")]
        public int? KnowsMonthOfBirthId { get; set; }
        public SystemCodeDetail KnowsMonthOfBirth { get; set; }


        [DisplayName("Month of Birth")]
        public int? MonthOfBirthId { get; set; }
        public SystemCodeDetail MonthOfBirth { get; set; }

        [DisplayName("Relationship to head of HH")]
        public int? RelationshipId { get; set; }

        [DisplayName("Relationship Other")]
        public string RelationshipOther { get; set; }

        public SystemCodeDetail Relationship { get; set; }
        public int? RelationshipToHeadId { get; set; }

        public SystemCodeDetail RelationshipToHead { get; set; }

        public string ParentNodeUniqueId { get; set; }
        

        [DisplayName("Mother resides in HH?")] 
        public int? IsMotherResidentId { get; set; }

        public SystemCodeDetail IsMotherResident { get; set; }

        [DisplayName("Mother Serial Number")] 
        public string MotherSerialNumber { get; set; }

        [DisplayName("Mother")]
        public int? MotherId { get; set; }

        [Ignore]
        public HouseholdMember Mother { get; set; }

        [DisplayName("Father resides in HH?")] 
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }

        [DisplayName("Father Serial Number")]
        public string FatherSerialNumber { get; set; }

        [DisplayName("Father")]
        public int? FatherId { get; set; }

        [Ignore]
        public HouseholdMember Father { get; set; }


        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }
        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Is the Member Pregnant?")]
        public int? IsPregnantId { get; set; }
        public SystemCodeDetail IsPregnant { get; set; }


        [DisplayName("Can read any language?")]
        public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Can you write in any language?")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Is currently attending school")]
        public int? IsAttendingSchoolId { get; set; }

        public SystemCodeDetail IsAttendingSchool { get; set; }

        [DisplayName("If attending  school , what level is the member attending?")]
        public int? CurrentSchoolLevelId { get; set; }

        public SystemCodeDetail CurrentSchoolLevel { get; set; }

        [DisplayName("If not currently attending school, has ever attended school?")]
        public int? HasAttendedSchoolId { get; set; }

        public SystemCodeDetail HasAttendedSchool { get; set; }

        [DisplayName("If ever attended, what was the highest level completed?")]
        public int? HighestSchoolLevelId { get; set; }

        public SystemCodeDetail HighestSchoolLevel { get; set; }

        [DisplayName("Is Member suffering from malnutrition?")]
        public int? IsMalnutritionedId { get; set; }

        public SystemCodeDetail IsMalnutritioned { get; set; }

        [DisplayName("Has received treatment in the last year?")]
        public int? HasReceivedTreatmentId { get; set; }

        public SystemCodeDetail HasReceivedTreatment { get; set; }

        [DisplayName("Has ever received vaccination?")]
        public int? HasReceivedVaccineId { get; set; }

        public SystemCodeDetail HasReceivedVaccine { get; set; }

        [DisplayName("Have you received any pre-natal care, supplements, or treatment during your current pregnancy (latest pregnancy for lactating women)?")]
        public int? HasReceivedPreNatalCareId { get; set; }

        public SystemCodeDetail HasReceivedPreNatalCare { get; set; }

        [DisplayName("Has Chronic Illness?")] 
        public int? HasChronicIllnessId { get; set; }
        public SystemCodeDetail HasChronicIllness { get; set; }

        [DisplayName("Is covered by health insurance?")]
        public int? HasHealthInsuranceId { get; set; }

        public SystemCodeDetail HasHealthInsurance { get; set; }

        [DisplayName("Has member worked in last 7 day or had a job to which one could return to?")]
        public int? HasWorkedInMonthId { get; set; }

        public SystemCodeDetail HasWorkedInMonth { get; set; }

        [DisplayName("In this main job, which of the following types of employment did [MEMBER] have? (Select only one)")]
        public int? MonthMainActivityId { get; set; }

        public SystemCodeDetail MonthMainActivity { get; set; }

        [DisplayName("In what sector did member work during last 7 days in the main activity? ")]
        public int? SectorId { get; set; }

        [DisplayName("Sector Other")]
        public string SectorOther { get; set; }

        public SystemCodeDetail Sector { get; set; }

        [DisplayName("If member hasn't worked in last 7 days, has member been able, willing, and looking for a job or business opportunity in last 7 days?")]
        public int? IsJobSearchingId { get; set; }

        public SystemCodeDetail IsJobSearching { get; set; }


        [DisplayName("Please indicate the type of agricultural activity in [member’s] main job")]
        public int? AgriculturalActivityTypeId { get; set; }

        public SystemCodeDetail AgriculturalActivityType { get; set; }

        [DisplayName("Identification Photo")]
        public string IdentificationPhoto { get; set; }

        public string RefId { get; set; }


        [DisplayName("Household Member Consented to Biometrics")]
        public int? MemberConsentId { get; set; }

        public SystemCodeDetail MemberConsent { get; set; }



        [DisplayName("Household Member Consent Reasons")]
        public int? MemberConsentReasonId { get; set; }

        public SystemCodeDetail MemberConsentReason { get; set; }

        public string ApplicantConsentOther { get; set; }


        [DisplayName("Nominated As Alternate House Head")]
        public int? NominatedAsAlternateHHHeadId { get; set; }

        public SystemCodeDetail NominatedAsAlternateHHHead { get; set; }


        [DisplayName("if member worked in own or household farming, forestry, fishing, livestock.")]
        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }



        [DisplayName("Passport Photo")]
        public string PassportPhoto { get; set; }

        public string PhoneNumber { get; set; }

        public int? AvaillableToWorkImmidiatelyId { get; set; }

        public SystemCodeDetail AvaillableToWorkImmidiately { get; set; }

        public int? MemberFacialConsentId { get; set; }

        public SystemCodeDetail MemberFacialConsent { get; set; }

        public int? MemberFingerprintConsentId { get; set; }

        public SystemCodeDetail MemberFingerprintConsent { get; set; }

        public string MemberConsentOther { get; set; }

        public int? HasJobAbsentReturnToId { get; set; }

        public SystemCodeDetail HasJobAbsentReturnTo { get; set; }

        [DisplayName("Agriculture Activities")]
        public ICollection<MemberAgricultureActivity> AgricultureActivities { get; set; }


        [DisplayName("Disability Types ")]
        public ICollection<HouseholdMemberDisability> MemberDisabilities { get; set; }

        public List<HouseholdMemberFingerPrint> HouseholdMemberFingerPrints { get; set; }

        public List<HouseholdMemberMissingFingerPrint> HouseholdMemberMissingFingerPrints { get; set; }



    }

    public class ThirdPartyHouseholdMember
    {
        public int Id { get; set; }

        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }

        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }

        [DisplayName("Member Unique Id")]
        public string MemberUniqueId { get; set; }


        [DisplayName("National IDs")]
        public string IdentityNumber { get; set; }

        [DisplayName("Other ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }

        [DisplayName("Other ID Number")]
        public string OtherIdentityNumber { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName("Third Name")]
        public string LastName { get; set; }

        [DisplayName("Other Names")]
        public string OtherNames { get; set; }
        [DisplayName("Member Name")]
        public string MemberFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }

        [DisplayName("Mother Fourth Name")]
        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";

        [DisplayName("Sex")]
        public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Current Age in Years")]
        public int? Age
        {
            get
            {
                if (DateOfBirth == null)
                    return null;
                DateTime now = DateTime.Today;
                int age = now.Year - ((DateTime)DateOfBirth).Year;
                if (DateOfBirth > now.AddYears(-age)) age--;
                return age;
            }
        }

        [DisplayName("Knows exact date of birth")]
        public int? KnowsDOBId { get; set; }
        public SystemCodeDetail KnowsDOB { get; set; }

        [DisplayName("Age in Years - Based on Survey Date")]
        public int? AgeInYears { get; set; }

        [DisplayName("Age in Months - Based on Survey Date")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Knows exact month of birth")]
        public int? KnowsMonthOfBirthId { get; set; }
        public SystemCodeDetail KnowsMonthOfBirth { get; set; }


        [DisplayName("Month of Birth")]
        public int? MonthOfBirthId { get; set; }
        public SystemCodeDetail MonthOfBirth { get; set; }

        [DisplayName("Relationship to head of HH")]
        public int? RelationshipId { get; set; }

        [DisplayName("Relationship Other")]
        public string RelationshipOther { get; set; }

        public SystemCodeDetail Relationship { get; set; }
        public int? RelationshipToHeadId { get; set; }

        public SystemCodeDetail RelationshipToHead { get; set; }

        public string ParentNodeUniqueId { get; set; }


        [DisplayName("Mother resides in HH?")]
        public int? IsMotherResidentId { get; set; }

        public SystemCodeDetail IsMotherResident { get; set; }

        [DisplayName("Mother Serial Number")]
        public string MotherSerialNumber { get; set; }

        [DisplayName("Mother")]
        public int? MotherId { get; set; }

        [Ignore]
        public HouseholdMember Mother { get; set; }

        [DisplayName("Father resides in HH?")]
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }

        [DisplayName("Father Serial Number")]
        public string FatherSerialNumber { get; set; }

        [DisplayName("Father")]
        public int? FatherId { get; set; }

        [Ignore]
        public HouseholdMember Father { get; set; }


        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }
        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Is the Member Pregnant?")]
        public int? IsPregnantId { get; set; }
        public SystemCodeDetail IsPregnant { get; set; }


        [DisplayName("Can read any language?")]
        public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Can you write in any language?")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Is currently attending school")]
        public int? IsAttendingSchoolId { get; set; }

        public SystemCodeDetail IsAttendingSchool { get; set; }

        [DisplayName("If attending  school , what level is the member attending?")]
        public int? CurrentSchoolLevelId { get; set; }

        public SystemCodeDetail CurrentSchoolLevel { get; set; }

        [DisplayName("If not currently attending school, has ever attended school?")]
        public int? HasAttendedSchoolId { get; set; }

        public SystemCodeDetail HasAttendedSchool { get; set; }

        [DisplayName("If ever attended, what was the highest level completed?")]
        public int? HighestSchoolLevelId { get; set; }

        public SystemCodeDetail HighestSchoolLevel { get; set; }

        [DisplayName("Is Member suffering from malnutrition?")]
        public int? IsMalnutritionedId { get; set; }

        public SystemCodeDetail IsMalnutritioned { get; set; }

        [DisplayName("Has received treatment in the last year?")]
        public int? HasReceivedTreatmentId { get; set; }

        public SystemCodeDetail HasReceivedTreatment { get; set; }

        [DisplayName("Has ever received vaccination?")]
        public int? HasReceivedVaccineId { get; set; }

        public SystemCodeDetail HasReceivedVaccine { get; set; }

        [DisplayName("Have you received any pre-natal care, supplements, or treatment during your current pregnancy (latest pregnancy for lactating women)?")]
        public int? HasReceivedPreNatalCareId { get; set; }

        public SystemCodeDetail HasReceivedPreNatalCare { get; set; }

        [DisplayName("Has Chronic Illness?")]
        public int? HasChronicIllnessId { get; set; }
        public SystemCodeDetail HasChronicIllness { get; set; }

        [DisplayName("Is covered by health insurance?")]
        public int? HasHealthInsuranceId { get; set; }

        public SystemCodeDetail HasHealthInsurance { get; set; }

        [DisplayName("Has member worked in last 7 day or had a job to which one could return to?")]
        public int? HasWorkedInMonthId { get; set; }

        public SystemCodeDetail HasWorkedInMonth { get; set; }

        [DisplayName("In this main job, which of the following types of employment did [MEMBER] have? (Select only one)")]
        public int? MonthMainActivityId { get; set; }

        public SystemCodeDetail MonthMainActivity { get; set; }

        [DisplayName("In what sector did member work during last 7 days in the main activity? ")]
        public int? SectorId { get; set; }

        [DisplayName("Sector Other")]
        public string SectorOther { get; set; }

        public SystemCodeDetail Sector { get; set; }

        [DisplayName("If member hasn't worked in last 7 days, has member been able, willing, and looking for a job or business opportunity in last 7 days?")]
        public int? IsJobSearchingId { get; set; }

        public SystemCodeDetail IsJobSearching { get; set; }


        [DisplayName("Please indicate the type of agricultural activity in [member’s] main job")]
        public int? AgriculturalActivityTypeId { get; set; }

        public SystemCodeDetail AgriculturalActivityType { get; set; }

        [DisplayName("Identification Photo")]
        public string IdentificationPhoto { get; set; }

        public string RefId { get; set; }


        [DisplayName("Household Member Consented to Biometrics")]
        public int? MemberConsentId { get; set; }

        public SystemCodeDetail MemberConsent { get; set; }



        [DisplayName("Household Member Consent Reasons")]
        public int? MemberConsentReasonId { get; set; }

        public SystemCodeDetail MemberConsentReason { get; set; }

        public string ApplicantConsentOther { get; set; }


        [DisplayName("Nominated As Alternate House Head")]
        public int? NominatedAsAlternateHHHeadId { get; set; }

        public SystemCodeDetail NominatedAsAlternateHHHead { get; set; }


        [DisplayName("if member worked in own or household farming, forestry, fishing, livestock.")]
        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }



        [DisplayName("Passport Photo")]
        public string PassportPhoto { get; set; }

        public string PhoneNumber { get; set; }

        public int? AvaillableToWorkImmidiatelyId { get; set; }

        public SystemCodeDetail AvaillableToWorkImmidiately { get; set; }

        public int? MemberFacialConsentId { get; set; }

        public SystemCodeDetail MemberFacialConsent { get; set; }

        public int? MemberFingerprintConsentId { get; set; }

        public SystemCodeDetail MemberFingerprintConsent { get; set; }

        public string MemberConsentOther { get; set; }

        public int? HasJobAbsentReturnToId { get; set; }


        [DisplayName("Agriculture Activities")]
        public ICollection<ThirdPartyMemberAgricultureActivity> AgricultureActivities { get; set; }


        [DisplayName("Disability Types ")]
        public ICollection<ThirdPartyHouseholdMemberDisability> MemberDisabilities { get; set; }

        public List<ThirdPartyMemberFingerPrint> HouseholdMemberFingerPrints { get; set; }

        public List<ThirdPartyHouseholdMemberMissingFingerPrint> HouseholdMemberMissingFingerPrints { get; set; }
    }

    public class HouseholdMemberMissingFingerPrint
    {
        public int Id { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public Household RespondentHousehold { get; set; }
        public int? HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }
        public int ReasonId { get; set; }
        public SystemCodeDetail Reason { get; set; }
    }

    public class ThirdPartyHouseholdMemberMissingFingerPrint
    {
        public int Id { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public ThirdPartyHousehold RespondentHousehold { get; set; }
        public int? HouseholdMemberId { get; set; }
        public ThirdPartyHouseholdMember HouseholdMember { get; set; }
        public int ReasonId { get; set; }
        public SystemCodeDetail Reason { get; set; }
    }

    public class HouseholdMemberFingerPrint
    {
        public int Id { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public Household RespondentHousehold { get; set; }
        public int?  HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }
        public string Iso { get; set; }
        public string Bmp { get;set; }
        public string Wsq { get; set; }
        public int FingerTypeId { get; set; }
        public SystemCodeDetail FingerType { get; set; }
    }

    public class ThirdPartyMemberFingerPrint
    {
        public int Id { get; set; }
        public int? RespondentHouseholdId { get; set; }
        public ThirdPartyHousehold RespondentHousehold { get; set; }
        public int? HouseholdMemberId { get; set; }
        public ThirdPartyHouseholdMember HouseholdMember { get; set; }
        public string Iso { get; set; }
        public string Bmp { get; set; }
        public string Wsq { get; set; }
        public int FingerTypeId { get; set; }
        public SystemCodeDetail FingerType { get; set; }
    }


    public class MemberAgricultureActivity
    {
        public int HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }
        public int AgricultureActivityId { get; set; }
        public SystemCodeDetail AgricultureActivity { get; set; }
    }

    public class ThirdPartyMemberAgricultureActivity
    {
        public int HouseholdMemberId { get; set; }
        public ThirdPartyHouseholdMember HouseholdMember { get; set; }
        public int AgricultureActivityId { get; set; }
        public SystemCodeDetail AgricultureActivity { get; set; }
    }

    public class HouseholdCharacteristic
    {
        [Key] public int HouseholdId { get; set; }

        [ForeignKey("HouseholdId")] 
        public Household Household { get; set; }

        [DisplayName("In what type of house does household live?  ")]
        public int HouseTypeId { get; set; }
        public string HouseTypeOther { get; set; }

        public SystemCodeDetail HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]
        public int? HouseOwnershipId { get; set; }

        public string HouseOwnershipOther { get; set; }

        public SystemCodeDetail HouseOwnership { get; set; }

        [DisplayName("Are you a Nomad household?")]
        public int? IsNomadHouseholdId { get; set; }

        public SystemCodeDetail IsNomadHousehold { get; set; }

        [DisplayName("Is your household an IDP household?")]
        public int? IsIdpHouseholdId { get; set; }

        public SystemCodeDetail IsIdpHousehold { get; set; }

        [DisplayName("How many years ago was your household displaced? Select One?")]
        public int? YearsDisplaced { get; set; }


        [DisplayName("Does your household live in an IDP camp?")]
        public int? IsLivingInIdpCampId { get; set; }

        public SystemCodeDetail IsLivingInIdpCamp { get; set; }


        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int? IsNonIdpLivingAroundCampId { get; set; }

        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }


        [DisplayName("Is household a returnee?")]
        public int? IsHouseholdReturneeId { get; set; }

        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        [DisplayName("Which state did you live in prior to your relocation??")]
        public int? OriginStateId { get; set; }
        public State OriginState { get; set; }
        [DisplayName("Which district did you live in prior to your relocation??")]
        public int? OriginDistrictId { get; set; }
        public District OriginDistrict { get; set; }

        [DisplayName("Select the IDP Camp")]
        public int? IdpCampId { get; set; }
        public SystemCodeDetail IdpCamp { get; set; }

        [DisplayName("The household is a returnee from ? ")]
        public int? ReturneeFromId { get; set; }
        public SystemCodeDetail ReturneeFrom { get; set; }


        [DisplayName("Which state did you return from? ")]
        public int? ReturneeStateId { get; set; }
        public State ReturneeState { get; set; }

        [DisplayName("Which district did you return from? ")]
        public int? ReturneeDistrictId { get; set; }
        public District ReturneeDistrict { get; set; }

        [DisplayName("Which country did you return from? ")]
        public int? ReturneeCountryId { get; set; }
        public SystemCodeDetail ReturneeCountry { get; set; }

        [DisplayName("Specify other country household is returning from")]
        public string OtherReturneeCountry { get; set; }

        [DisplayName("Is the Household a refugee")]
        public int? IsRefugeeId { get; set; }
        public SystemCodeDetail IsRefugee { get; set; }


        [DisplayName("What is your country of origin? ")]
        public int? RefugeeCountryId { get; set; }
        public SystemCodeDetail RefugeeCountry { get; set; }

        [DisplayName("Specify Other country of origin")]
        public string OtherRefugeeCountry { get; set; }


        [DisplayName("What is the main source of drinking water for the household?")]
        public int WaterSourceId { get; set; }
        public string WaterSourceOther { get; set; }
        public SystemCodeDetail WaterSource { get; set; }

        [DisplayName("How long does it take to walk (one way) to the main source of water from this dwelling?")]
        public int? WaterSourceTimeId { get; set; }
        public SystemCodeDetail WaterSourceTime { get; set; }

        [DisplayName("What source of electricity (if any) do you use most of the time?")]
        public int ElectricitySourceId { get; set; }

        public string ElectricitySourceOther { get; set; }

        public SystemCodeDetail ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]
        public int EnergySourceId { get; set; }
        public string EnergySourceOther { get; set; }

        public SystemCodeDetail EnergySource { get; set; }

        public string HasToiletFacilityOther { get; set; }


        [DisplayName("What type of toilet do you have?")]
        public int? ToiletId { get; set; }
        public string ToiletOther { get; set; }

        public SystemCodeDetail Toilet { get; set; }

        [DisplayName("Is your toilet facility (regardless of type) shared by other households?")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        public SystemCodeDetail IsToiletFacilitySharedOther { get; set; }

        [DisplayName("How many other households share your toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }


        [DisplayName("How many rooms are there in your dwelling that are used exclusively for sleeping by your household members?")]
        public int NumberOfRooms { get; set; }

        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }

        public string RoofOther { get; set; }
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public string FloorOther { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your household members have access to any plot of land used for agriculture? ")]
        public int HasLandAccessId { get; set; }

        public SystemCodeDetail HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public decimal? TotalPlotsArea { get; set; }


        [DisplayName("Unit of Measure")]
        public int? UnitOfMeasureId { get; set; }
        public SystemCodeDetail UnitOfMeasure { get; set; }


        [DisplayName("What is the tenure status of this land (or largest plot)?")]
        public int? LandOwnershipId { get; set; }

        public SystemCodeDetail LandOwnership { get; set; }
        public string LandOwnershipOther { get; set; }

        [DisplayName("Do you or your household members own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }

        public SystemCodeDetail HasNonAgriculturalLand { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }

        public SystemCodeDetail HasRealEstate { get; set; }

        [Display(Name = "Does your household raise any livestock?")]
        [DefaultValue(0)]
        public int? HouseHoldRaiseLivestockId { get; set; }

        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }


        [DisplayName("What is the main source of income of this household?")]
        public int? MainIncomeSourceId { get; set; }
        public SystemCodeDetail MainIncomeSource { get; set; }

        public string OtherIncomeSources { get; set; }

        [DefaultValue(0)]
        [DisplayName("How many months was the head of the household away from the household in the last 12 months for livestock-related reasons" +
            "(for example, in search of grazing pasture, water sources or taking livestock to the market)? ")]
        public int? HeadOnLivestockMonthsAway { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing?")]
        public int? AnyMemberFishId { get; set; }
        public SystemCodeDetail AnyMemberFish { get; set; }


        [DisplayName("What is the main source of lighting used by the household?")]
        public int? LightingSourceId { get; set; }

        public SystemCodeDetail LightingSource { get; set; }


        [DisplayName("Main Source of Lighiting")]
        public string LightingSourceOther { get; set; }

        [DisplayName("In the dry season, is your household's main source of drinking water the same as your main source in the rainy season?")]
        public int? DrySeasonSameAsRainySeasonWaterSourceId { get; set; }

        public SystemCodeDetail DrySeasonSameAsRainySeasonWaterSource { get; set; }


        [DisplayName("Household's main source of drinking water in dry season")]
        public int? DrySeasonWaterSourceId { get; set; }

        public SystemCodeDetail DrySeasonWaterSource { get; set; }


        [DisplayName("How long does it take to walk (one way) to the main source of drinking water from this dwelling during dry season?")]
        public int? DrySeasonWaterSourceTimeId { get; set; }

        public SystemCodeDetail DrySeasonWaterSourceTime { get; set; }

        public string DrySeasonWaterSourceOther { get; set; }


        [DisplayName("What type of material are the WALLS of your house made of?")]
        public int? WallTypeId { get; set; }

        public SystemCodeDetail WallType { get; set; }

        public string WallTypeOther { get; set; }


        public int? ReceivesHumanitarianAidId { get; set; }

        
        public SystemCodeDetail ReceivesHumanitarianAid { get; set; }


        public int? PurchasesUsingMobilePhoneNumberId { get; set; }

       
        public SystemCodeDetail PurchasesUsingMobilePhoneNumber { get; set; }

        public string PurchasesPhoneNumber { get; set; }


        public string DigitalPaymentsPhoneNumber { get; set; }


        public decimal? NumberOfPlots { get; set; }

        public int? ChangeLivingArrangementId { get; set; }

        public SystemCodeDetail ChangeLivingArrangement { get; set; }

    }


    public class ThirdPartyHouseholdCharacteristic
    {
        [Key] 
        public int HouseholdId { get; set; }

        [ForeignKey("HouseholdId")]
        public ThirdPartyHousehold Household { get; set; }

        [DisplayName("In what type of house does household live?  ")]
        public int HouseTypeId { get; set; }
        public string HouseTypeOther { get; set; }

        public SystemCodeDetail HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]
        public int? HouseOwnershipId { get; set; }

        public string HouseOwnershipOther { get; set; }

        public SystemCodeDetail HouseOwnership { get; set; }

        [DisplayName("Are you a Nomad household?")]
        public int? IsNomadHouseholdId { get; set; }

        public SystemCodeDetail IsNomadHousehold { get; set; }

        [DisplayName("Is your household an IDP household?")]
        public int? IsIdpHouseholdId { get; set; }

        public SystemCodeDetail IsIdpHousehold { get; set; }

        [DisplayName("How many years ago was your household displaced? Select One?")]
        public int? YearsDisplaced { get; set; }


        [DisplayName("Does your household live in an IDP camp?")]
        public int? IsLivingInIdpCampId { get; set; }

        public SystemCodeDetail IsLivingInIdpCamp { get; set; }


        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int? IsNonIdpLivingAroundCampId { get; set; }

        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }


        [DisplayName("Is household a returnee?")]
        public int? IsHouseholdReturneeId { get; set; }

        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        [DisplayName("Which state did you live in prior to your relocation??")]
        public int? OriginStateId { get; set; }
        public State OriginState { get; set; }
        [DisplayName("Which district did you live in prior to your relocation??")]
        public int? OriginDistrictId { get; set; }
        public District OriginDistrict { get; set; }

        [DisplayName("Select the IDP Camp")]
        public int? IdpCampId { get; set; }
        public SystemCodeDetail IdpCamp { get; set; }

        [DisplayName("The household is a returnee from ? ")]
        public int? ReturneeFromId { get; set; }
        public SystemCodeDetail ReturneeFrom { get; set; }


        [DisplayName("Which state did you return from? ")]
        public int? ReturneeStateId { get; set; }
        public State ReturneeState { get; set; }

        [DisplayName("Which district did you return from? ")]
        public int? ReturneeDistrictId { get; set; }
        public District ReturneeDistrict { get; set; }

        [DisplayName("Which country did you return from? ")]
        public int? ReturneeCountryId { get; set; }
        public SystemCodeDetail ReturneeCountry { get; set; }

        [DisplayName("Specify other country household is returning from")]
        public string OtherReturneeCountry { get; set; }

        [DisplayName("Is the Household a refugee")]
        public int? IsRefugeeId { get; set; }
        public SystemCodeDetail IsRefugee { get; set; }


        [DisplayName("What is your country of origin? ")]
        public int? RefugeeCountryId { get; set; }
        public SystemCodeDetail RefugeeCountry { get; set; }

        [DisplayName("Specify Other country of origin")]
        public string OtherRefugeeCountry { get; set; }


        [DisplayName("What is the main source of drinking water for the household?")]
        public int WaterSourceId { get; set; }
        public string WaterSourceOther { get; set; }
        public SystemCodeDetail WaterSource { get; set; }

        [DisplayName("How long does it take to walk (one way) to the main source of water from this dwelling?")]
        public int? WaterSourceTimeId { get; set; }
        public SystemCodeDetail WaterSourceTime { get; set; }

        [DisplayName("What source of electricity (if any) do you use most of the time?")]
        public int ElectricitySourceId { get; set; }

        public string ElectricitySourceOther { get; set; }

        public SystemCodeDetail ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]
        public int EnergySourceId { get; set; }
        public string EnergySourceOther { get; set; }

        public SystemCodeDetail EnergySource { get; set; }

        public string HasToiletFacilityOther { get; set; }


        [DisplayName("What type of toilet do you have?")]
        public int? ToiletId { get; set; }
        public string ToiletOther { get; set; }

        public SystemCodeDetail Toilet { get; set; }

        [DisplayName("Is your toilet facility (regardless of type) shared by other households?")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        public SystemCodeDetail IsToiletFacilitySharedOther { get; set; }

        [DisplayName("How many other households share your toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }


        [DisplayName("How many rooms are there in your dwelling that are used exclusively for sleeping by your household members?")]
        public int NumberOfRooms { get; set; }

        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }

        public string RoofOther { get; set; }
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public string FloorOther { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your household members have access to any plot of land used for agriculture? ")]
        public int HasLandAccessId { get; set; }

        public SystemCodeDetail HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public decimal? TotalPlotsArea { get; set; }


        [DisplayName("Unit of Measure")]
        public int? UnitOfMeasureId { get; set; }
        public SystemCodeDetail UnitOfMeasure { get; set; }


        [DisplayName("What is the tenure status of this land (or largest plot)?")]
        public int? LandOwnershipId { get; set; }

        public SystemCodeDetail LandOwnership { get; set; }
        public string LandOwnershipOther { get; set; }

        [DisplayName("Do you or your household members own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }

        public SystemCodeDetail HasNonAgriculturalLand { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }

        public SystemCodeDetail HasRealEstate { get; set; }

        [Display(Name = "Does your household raise any livestock?")]
        [DefaultValue(0)]
        public int? HouseHoldRaiseLivestockId { get; set; }

        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }


        [DisplayName("What is the main source of income of this household?")]
        public int? MainIncomeSourceId { get; set; }
        public SystemCodeDetail MainIncomeSource { get; set; }

        public string OtherIncomeSources { get; set; }

        [DefaultValue(0)]
        [DisplayName("How many months was the head of the household away from the household in the last 12 months for livestock-related reasons" +
            "(for example, in search of grazing pasture, water sources or taking livestock to the market)? ")]
        public int? HeadOnLivestockMonthsAway { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing?")]
        public int? AnyMemberFishId { get; set; }
        public SystemCodeDetail AnyMemberFish { get; set; }


        [DisplayName("What is the main source of lighting used by the household?")]
        public int? LightingSourceId { get; set; }

        public SystemCodeDetail LightingSource { get; set; }


        [DisplayName("Main Source of Lighiting")]
        public string LightingSourceOther { get; set; }

        [DisplayName("In the dry season, is your household's main source of drinking water the same as your main source in the rainy season?")]
        public int? DrySeasonSameAsRainySeasonWaterSourceId { get; set; }

        public SystemCodeDetail DrySeasonSameAsRainySeasonWaterSource { get; set; }


        [DisplayName("Household's main source of drinking water in dry season")]
        public int? DrySeasonWaterSourceId { get; set; }

        public SystemCodeDetail DrySeasonWaterSource { get; set; }


        [DisplayName("How long does it take to walk (one way) to the main source of drinking water from this dwelling during dry season?")]
        public int? DrySeasonWaterSourceTimeId { get; set; }

        public SystemCodeDetail DrySeasonWaterSourceTime { get; set; }

        public string DrySeasonWaterSourceOther { get; set; }


        [DisplayName("What type of material are the WALLS of your house made of?")]
        public int? WallTypeId { get; set; }

        public SystemCodeDetail WallType { get; set; }

        public string WallTypeOther { get; set; }


        public int? ReceivesHumanitarianAidId { get; set; }


        public SystemCodeDetail ReceivesHumanitarianAid { get; set; }


        public int? PurchasesUsingMobilePhoneNumberId { get; set; }


        public SystemCodeDetail PurchasesUsingMobilePhoneNumber { get; set; }

        public string PurchasesPhoneNumber { get; set; }


        public string DigitalPaymentsPhoneNumber { get; set; }


        public decimal? NumberOfPlots { get; set; }

        public int? ChangeLivingArrangementId { get; set; }

        public SystemCodeDetail ChangeLivingArrangement { get; set; }

    }
  
    public class HouseholdIncome
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public int IncomeTypeId { get; set; }
        public SystemCodeDetail IncomeType { get; set; }

    }
    public class ThirdPartyHouseholdIncome
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        public int IncomeTypeId { get; set; }
        public SystemCodeDetail IncomeType { get; set; }

    }

    public class HouseholdMonthAway
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public int MonthId { get; set; }
        public SystemCodeDetail Month { get; set; }
    }

   

    public class HouseholdAsset
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        [DisplayName("Asset Id")] 
        public int AssetId { get; set; }
        public SystemCodeDetail Asset { get; set; }
        [DisplayName("Asset Type")] 
        public int AssetTypeId { get; set; }
        public SystemCode AssetType { get; set; }

        [DisplayName("Number")]
        public int AssetNumber { get; set; }

        [DisplayName("Gps Altitude")]
        public string GpsAltitude { get; set; }

        [DisplayName("Gps Latitude")]
        public string GpsLatitude { get; set; }

        [DisplayName("Gps Longitude")]
        public string GpsLongitude { get; set; }

        [DisplayName("Asset Photo")]
        public string AssetPhoto { get; set; }
    }
    public class ThirdPartyHouseholdAsset
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        [DisplayName("Asset Id")]
        public int AssetId { get; set; }
        public SystemCodeDetail Asset { get; set; }
        [DisplayName("Asset Type")]
        public int AssetTypeId { get; set; }
        public SystemCode AssetType { get; set; }

        [DisplayName("Number")]
        public int AssetNumber { get; set; }

        [DisplayName("Gps Altitude")]
        public string GpsAltitude { get; set; }

        [DisplayName("Gps Latitude")]
        public string GpsLatitude { get; set; }

        [DisplayName("Gps Longitude")]
        public string GpsLongitude { get; set; }

        [DisplayName("Asset Photo")]
        public string AssetPhoto { get; set; }
    }



    public class HouseholdService
    {
        [Ignore]
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }

        [DisplayName("Is there a primary Quranic school located within 30 minute walk?")]

        public int PrimarySchoolNearbyId { get; set; }

        public SystemCodeDetail PrimarySchoolNearby { get; set; }

        [DisplayName("Is there a primary Quranic school located within 30 minute walk?")]
        public int? QuranicSchoolNearById { get; set; }
        
        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        [DisplayName("How long does it usually take to walk (one way) to the nearest health facility from this dwelling?")]
        public int? HealthFacilityTravelTimeId { get; set; }

        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        [DisplayName("What is the distance to the nearest health facility from your house in kms? ")]
        [Range(0, 1000, ErrorMessage = "You can enter a distance between 0 to 1000 KM")]
        public decimal? HealthFacilityDistance { get; set; }

        [DisplayName("If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]
        public int? ClinicFrequencyId { get; set; }

        public SystemCodeDetail ClinicFrequency { get; set; }


        [DisplayName("How long does it take to walk to the nearest primary school (non-Qur’anic) from your place of residence?")]

        public int? PrimarySchoolWalkingTimeId { get; set; }

        public SystemCodeDetail PrimarySchoolWalkingTime { get; set; }

    }

    public class ThirdPartyHouseholdService
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }

        [DisplayName("Is there a primary Quranic school located within 30 minute walk?")]

        public int PrimarySchoolNearbyId { get; set; }

        public SystemCodeDetail PrimarySchoolNearby { get; set; }

        [DisplayName("Is there a primary Quranic school located within 30 minute walk?")]
        public int? QuranicSchoolNearById { get; set; }

        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        [DisplayName("How long does it usually take to walk (one way) to the nearest health facility from this dwelling?")]
        public int? HealthFacilityTravelTimeId { get; set; }

        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        [DisplayName("What is the distance to the nearest health facility from your house in kms? ")]
        [Range(0, 1000, ErrorMessage = "You can enter a distance between 0 to 1000 KM")]
        public decimal? HealthFacilityDistance { get; set; }

        [DisplayName("If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]
        public int? ClinicFrequencyId { get; set; }

        public SystemCodeDetail ClinicFrequency { get; set; }


        [DisplayName("How long does it take to walk to the nearest primary school (non-Qur’anic) from your place of residence?")]

        public int? PrimarySchoolWalkingTimeId { get; set; }

        public SystemCodeDetail PrimarySchoolWalkingTime { get; set; }


    }

    public class HouseholdUpdate : ApprovalFields
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }

        public int UpdateId { get; set; }
        public Household Update { get; set; }

        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Reason")] public int? RejectionReasonId { get; set; }
        public SystemCodeDetail RejectionReason { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }

        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double? WelfareScore { get; set; }

    }

    public class HouseholdDuplicate
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public int DuplicateId { get; set; }
        public Household Duplicate { get; set; }
        public int ReasonId { get; set; }
    }
    public class UsrHousehold
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }

        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public decimal? WelfareScore { get; set; }

    }

    public class ScopeDataImport : ApprovalFields
    {
        public int Id { get; set; }
        [DisplayName("File Type")]
        public int? FileTypeId { get; set; }
        public SystemCodeDetail FileType { get; set; }

        [DisplayName("No. of Records")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Records { get; set; }

        [DisplayName("With Exceptions")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? WithExceptions { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        [DisplayName("Clean Records")]
        public int? Clean => Records - WithExceptions;

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }


        [DisplayName("Effective Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EffectiveDate { get; set; }
        [DisplayName("CRF Version")]
        public string CRFVersion { get; set; }
        public string Phase { get; set; }
    }

    public class ScopeHousehold : ApprovalFields
    {
        public int ImportId { get; set; }
        [Key]
        public string HouseholdNumber { get; set; }
        public string ResidenceStatus { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public int HouseholdSize { get; set; }
    }
    public class ScopeHouseholdMember
    {
        public int Id { get; set; }
        public string HouseholdNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string MaritalStatus { get; set; }
        public string HouseholdRole { get; set; }
        public string RecipientStatus { get; set; }
        public string PhysicalDisability { get; set; }
        public string MentalDisability { get; set; }
        public string MalnutritionStatus { get; set; }
        public string PhoneNumber { get; set; }

    }
    public class RawImport
    {
        public int ImportId { get; set; }
        public string HouseholdNumber { get; set; }
        public string ResidenceStatus { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public int HouseholdSize { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string MaritalStatus { get; set; }
        public string HouseholdRole { get; set; }
        public string RecipientStatus { get; set; }
        public string PhysicalDisability { get; set; }
        public string MentalDisability { get; set; }
        public string MalnutritionStatus { get; set; }
        public string PhoneNumber { get; set; }

    }

    public class HouseholdMemberDisability
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public HouseholdMember Member { get; set; }

        public int DisabilityTypeId { get; set; }

        public SystemCodeDetail DisabilityType { get; set; }
    }

    public class ThirdPartyHouseholdMemberDisability
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public ThirdPartyHouseholdMember Member { get; set; }

        public int DisabilityTypeId { get; set; }

        public SystemCodeDetail DisabilityType { get; set; }
    }
}