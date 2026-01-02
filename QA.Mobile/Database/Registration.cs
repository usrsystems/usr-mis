using Newtonsoft.Json;
using SQLite;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QA.Mobile.Database
{
    public class Registration
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
        public string UniqueId { get; set; }
        public int HouseholdId { get; set; }
        public string Srn { get; set; }

        public string SurveyFormQRCode { get; set; }

        public int EnumerationAreaId { get; set; }

        public int RegistrationPlanId {get;set;}

        public int? IdentityTypeId { get; set; }

        [Ignore]
        public SystemCodeDetail IdentityType { get; set; }

        public int? CommunityId { get; set; }

        [Ignore]
        public Community Community { get; set; }

        public string IdentityNumber { get; set; }

        public string PassportNo { get; set; }

        public string BirthCertificateNo { get; set; }

        public string DriverLicenceNo { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }


        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        public string MotherFirstName { get; set; }

        public string MotherMiddleName { get; set; }

        public string MotherLastName { get; set; }

        public string MotherOtherNames { get; set; }

        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";

        public int? IsApplicantHeadId { get; set; }

        [Ignore]
        public RegistrationMember HouseholdHead { get; set; }

        [Ignore]
        public SystemCodeDetail IsApplicantHead { get; set; }

        public int? IsApplicantHHMemberId { get; set; }
        [Ignore]
        public SystemCodeDetail IsApplicantHHMember { get; set; }

        public int? IsNomadicHouseholdId { get; set; }
        [Ignore]
        public SystemCodeDetail IsNomadicHousehold { get; set; }


        public int? AllAdultsLocatedTogetherId { get; set; }

        [Ignore]
        public SystemCodeDetail AllAdultsLocatedTogether { get; set; }


        public string PhoneNumber { get; set; }

        public int? PhoneOwnershipId { get; set; }

        [Ignore]
        public SystemCodeDetail PhoneOwnership { get; set; }

        public int? AlternatePhoneOwnershipId { get; set; }
        [Ignore]
        public SystemCodeDetail AlternatePhoneOwnership { get; set; }

        public string OtherPhoneNumber { get; set; }

        public string AlternativePhoneNumber { get; set; }

        public int? HasAlternatePhoneId { get; set; }
        [Ignore]
        public SystemCodeDetail HasAlternatePhone { get; set; }

        public int? ResideInCommunityId { get; set; }
        [Ignore]
        public SystemCodeDetail ResideInCommunity { get; set; }

        public int? CommunityResidenceDurationId { get; set; }
        [Ignore]
        public SystemCodeDetail CommunityResidenceDuration { get; set; }

        public int? ApplicantRelationshipId { get; set; }


        [Ignore]
        public SystemCodeDetail ApplicantRelationship { get; set; }

        public string? ApplicantRelationshipOther { get; set; }

        public string Address { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public int? SurveyConsentedId { get; set; }

        [Ignore]
        public SystemCodeDetail SurveyConsented { get; set; }

        public int DistrictId { get; set; }

        [Ignore]
        public District District { get; set; }

        public int? StateId { get; set; }


        [Ignore]
        public State State { get; set; }

        public int? RegionId { get; set; }

        [Ignore]
        public Regions Region { get; set; }

        public string? SurveyLocation { get; set; }

        public string SurveyDate { get; set; }

        public int? NumberOfHouseholdMembers { get; set; }

        public DateTime SurveyDisplayDate { get; set; }

        public bool IsActive { get; set; }

        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }

        public int? RejectionReasonId { get; set; }

        [Ignore]
        public SystemCodeDetail RejectionReason { get; set; }

        public string? OtherRejectionReason { get; set; }

        public string ApprovalNotes { get; set; }

        public string SupervisorComments { get; set; }

        public int EnumeratorId { get; set; }

        [Ignore]
        public Enumerator Enumerator { get; set; }

        public DateTime StartTime { get; set; }

        public int? TypeId { get; set; }

        public int? FailedCount { get; set; }

        public TimeSpan? RegistrationTimeSpan { get; set; }

        public int? MembersCount { get; set; }

        public int? ApplicantId { get; set; }

        [Ignore]
        public RegistrationMember Applicant { get; set; }

        public string? IdentificationPhoto { get; set; }
        public byte[]? IdentificationImage { get; set; }
        public string? CountryCode { get; set; }

        public string? OtherCountryCode { get; set; }

        public string? TrackingSlipPhoto { get; set; }
        public byte[]? TrackingSlipPhotoBytes { get; set; }
        public int? SupervisorId { get; set; }

        public int? LostChildrenUnder5YearsId { get; set; }

        public int? NumberOfChildrenDied { get; set; }

        public int? WomanDiedDuringBirthId { get; set; }

        [Ignore]
        public SystemCodeDetail WomanDiedDuringBirth { get; set; }

        public int? NumberOfWomenDied { get; set; }


        [Ignore]
        public Enumerator Supervisor { get; set; }

        public string? SupervisedOn { get; set; }


        public int? RespondentFingerPrintConsentId { get; set; }

        [Ignore]
        public SystemCodeDetail RespondentFingerPrintConsent { get; set; }


        public int? RespondentFacialConsentId { get; set; }

        [Ignore]
        public SystemCodeDetail RespondentFacialConsent { get; set; }


        public int? RespondentConsentReasonId { get; set; }

        [Ignore]
        public SystemCodeDetail RespondentConsentReason { get; set; }

        public string? RespondentConsentReasonsOther { get; set; }

        public string HouseholdStructurePhoto { get; set; }

        public byte[]? HouseholdStructureImage { get; set; }
      
        public string? SupervisionGpsLongitude { get; set; }
        public string? SupervisionGpsLatitude { get; set; }
        public string? SupervisionGpsAltitude { get; set; }
        public DateTime? RegistrationStartTime { get; set; }
        public DateTime? RegistrationEndTime { get; set; }
        public DateTime? SuperviserDownloadedOn { get; set; }
        public DateTime? SuperviserSyncedOn { get; set; }
        public string TrackingNo { get; set; }
        public bool HouseholdApplicantProvided { get; set; }
        public int PossibleDuplicateId { get; set; }
        public bool ActivateHouseholdMembers { get; set; }
        public bool ActivateDisplacement{ get; set; }
        public bool ActivateSourceOfIncome { get; set; }
        public bool ActivateHousing{ get; set; }
        public bool ActivateHouseholdAssets{ get; set; }
        public bool ActivateHouseholdHousing{ get; set; }
        public bool ActivateHouseholdService { get; set; }
        public bool ActivateHouseholdFingerprints { get; set; }
        public bool ActivateHouseholdRespondent { get; set; }

        private const string delimiter = " ";

        private string haystack;

        [Newtonsoft.Json.JsonIgnore]
        public string Haystack
        {
            get
            {
                if (haystack != null)
                    return haystack;
                var builder = new StringBuilder();
                builder.Append(delimiter);
                builder.Append(Srn);
                builder.Append(delimiter);
                builder.Append(ApplicantFullName);
                builder.Append(delimiter);
                builder.Append(IdentityNumber);
                builder.Append(delimiter);
                builder.Append(Address);
                builder.Append(delimiter);
                builder.Append(PhoneNumber);
                builder.Append(delimiter);
                builder.Append(Enumerator.FullName);
                builder.Append(delimiter);
                haystack = builder.ToString();
                return haystack;
            }
        }

        [Ignore]
        public List<RegistrationMember> HouseholdMembers { get; set; }

        [Ignore]
        public HouseholdCharacteristics HouseholdCharacteristics { get; set; }


        [Ignore]
        public List<HouseholdAsset> HouseholdAssets { get; set; }


        [Ignore]
        public List<HouseholdIncome> HouseholdIncomes { get; set; }


        [Ignore]
        public HouseholdService HouseholdServices { get; set; }

        [Ignore]
        public List<HouseholdApprovalEntry> HouseholdApprovalComments { get; set; }

        [Ignore]
        public List<HouseholdMemberFingerPrint> RespondentFingerprints { get; set; }

        [Ignore]
        public List<HouseholdMemberMissingFingerPrint> RespondentMissingFingerprints { get; set; }

        [Ignore]
        public List<RandomSurveyResponse> RandomSurveyResponses { get; set; }

        [Ignore]
        public List<HouseholdFamilyTree> HouseholdFamilyTrees { get; set; }

    }
}
