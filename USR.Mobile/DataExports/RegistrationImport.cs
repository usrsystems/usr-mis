using Newtonsoft.Json;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using USR.Mobile.Database;

namespace USR.Mobile.DataExports
{
    public class RegistrationImport
    {
        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int Id { get; set; }
        public string UniqueId { get; set; }
        public string ApplicantUniqueId { get; set; }
        public string Srn { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int RegistrationPeriodId { get; set; }
        [Ignore]
        public RegistrationPeriod RegistrationPeriod { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int RegistrationCentreId { get; set; }

        [Ignore, JsonIgnore]
        public RegistrationCentres RegistrationCentre { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int VillageId { get; set; }
        public int? IdentityTypeId { get; set; }
        [Ignore]
        public SystemCodeDetail IdentityType { get; set; }
        public string IdentityNumber { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";


        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int IsApplicantHeadId { get; set; }
        [Ignore]
        public SystemCodeDetail IsApplicantHead { get; set; }
        public string PhoneNumber { get; set; }
        public int? PhoneOwnershipId { get; set; }
        [Ignore]
        public SystemCodeDetail PhoneOwnership { get; set; }
        public string OtherPhoneNumber { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }

        [Ignore]
        public SystemCodeDetail SurveyConsented { get; set; }

        public int? SurveyConsentedId { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int DistrictId { get; set; }

        [Ignore]
        public District District { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int StateId { get; set; }
        [Ignore]
        public State State { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int RegionId { get; set; }

        [Ignore]
        public Regions Region { get; set; }
        public string SurveyLocation { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? SurveyDate { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int NumberOfHouseholdMembers { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime SurveyDisplayDate { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(BooleanJsonConverter))]
        public bool IsActive { get; set; }

        
        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }

        public int? RejectionReasonId { get; set; }

        [Ignore]
        public SystemCodeDetail RejectionReason { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }

        public string EnumeratorComments { get; set; }

        public int? EnumeratorId { get; set; }

        [Ignore]
        public List<RegistrationMember> HouseholdMembers { get; set; }

        [Ignore]
        public Enumerator Enumerator { get; set; }

        [Ignore]
        public List<Registration> Household { get; set; }

        [Ignore]
        public List<HouseholdCharacteristics> HouseholdCharacteristics { get; set; }

        [Ignore]
        public List<HouseholdAsset> HouseholdAssets { get; set; }

        [Ignore]
        public HouseholdIncome HouseholdIncome { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime StartTime { get; set; }
        public int? TypeId { get; set; }

        [Newtonsoft.Json.JsonConverter(typeof(IntFormatConverter))]
        public int FailedCount { get; set; }

        public int? MembersCount { get; set; }

        public int? ApplicantId { get; set; }
    }

}