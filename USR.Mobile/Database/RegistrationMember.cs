using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class RegistrationMember
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public int HouseholdId { get; set; }

        public string MemberUniqueId { get; set; }

        [Ignore]
        public Registration Household { get; set; }

        public string SerialNumber { get; set; }

        public string IdentityNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string ParentNodeUniqueId { get; set; }

        public int? PhoneOwnershipId { get; set; }

        [Ignore]
        public SystemCodeDetail PhoneOwnership { get; set; }

        public int? HasAlternatePhoneId { get; set; }
        [Ignore]
        public SystemCodeDetail HasAlternatePhone { get; set; }

        public string AlternativePhoneNumber { get; set; }


        public int? AlternatePhoneOwnershipId { get; set; }

        [Ignore]
        public SystemCodeDetail AlternatePhoneOwnership { get; set; }


        public int? AvaillableToWorkImmidiatelyId { get; set; }

        [Ignore]
        public SystemCodeDetail AvaillableToWorkImmidiately { get; set; }


        public string CountryCode { get; set; }

        public string PassportNo { get; set; }

        public string BirthCertificateNo { get; set; }

        public string DriverLicenceNo { get; set; }

        public int? IdentityTypeId { get; set; }
        

        [Ignore]
        public SystemCodeDetail IdentityType { get; set; }

        public string OtherIdentityType { get; set; }

        public string MemberFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }

        public string MotherFirstName { get; set; }

        public string MotherMiddleName { get; set; }

        public string MotherLastName { get; set; }

        public string MotherOtherNames { get; set; }

        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";

        public int? SexId { get; set; }

        [Ignore]
        public SystemCodeDetail Sex { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string DOB { get; set; }

        public int? RelationshipId { get; set; }

        public string RelationshipOther { get; set; }

        [Ignore]
        public SystemCodeDetail Relationship { get; set; }

        public int? RelationshipToHeadId { get; set; }
        [Ignore]
        public SystemCodeDetail RelationshipToHead { get; set; }

        public int? IsMotherResidentId { get; set; }

        public int? MotherId { get; set; }

        public int? IsRespondentId { get; set; }
        
        public bool IsHouseholdHead { get; set; }

        [Ignore]
        public RegistrationMember Mother { get; set; }

        [Ignore]
        public SystemCodeDetail IsMotherResident { get; set; }

        public string MotherSerialNumber { get; set; }

        public int? IsFatherResidentId { get; set; }

        [Ignore]
        public SystemCodeDetail IsFatherResident { get; set; }

        public string FatherSerialNumber { get; set; }

        public int? FatherId { get; set; }

        [Ignore]
        public RegistrationMember Father { get; set; }

        public int? MaritalStatusId { get; set; }

        [Ignore]
        public SystemCodeDetail MaritalStatus { get; set; }

        public int? IsPregnantId { get; set; }

        [Ignore]
        public SystemCodeDetail IsPregnant { get; set; }


        public int? MemberCanReadId { get; set; }

        [Ignore]
        public SystemCodeDetail MemberCanRead { get; set; }

        public int? MemberCanWriteId { get; set; }

        [Ignore]
        public SystemCodeDetail MemberCanWrite { get; set; }

        public int? IsAttendingSchoolId { get; set; }

        [Ignore]
        public SystemCodeDetail IsAttendingSchool { get; set; }

        public int? CurrentSchoolLevelId { get; set; }

        [Ignore]
        public SystemCodeDetail CurrentSchoolLevel { get; set; }

        public int? HasAttendedSchoolId { get; set; }

        [Ignore]
        public SystemCodeDetail HasAttendedSchool { get; set; }

        public int? HighestSchoolLevelId { get; set; }

        [Ignore]
        public SystemCodeDetail HighestSchoolLevel { get; set; }

 
        public int? HasReceivedTreatmentId { get; set; }

        [Ignore]
        public SystemCodeDetail HasReceivedTreatment { get; set; }

        public int? HasReceivedVaccineId { get; set; }

        [Ignore]
        public SystemCodeDetail HasReceivedVaccine { get; set; }

        public int? HasReceivedPreNatalCareId { get; set; }

        [Ignore]
        public SystemCodeDetail HasReceivedPreNatalCare { get; set; }


        public int? HasChronicIllnessId { get; set; }

        [Ignore]
        public SystemCodeDetail HasChronicIllness { get; set; }

        public int? HasHealthInsuranceId { get; set; }

        [Ignore]
        public SystemCodeDetail HasHealthInsurance { get; set; }

        public int? HasWorkedInMonthId { get; set; }

        [Ignore]
        public SystemCodeDetail HasWorkedInMonth { get; set; }

        public int? HasJobAbsentReturnToId { get; set; }

        [Ignore]
        public SystemCodeDetail HasJobAbsentReturnTo { get; set; }

        public int? MonthMainActivityId { get; set; }

        [Ignore]
        public SystemCodeDetail MonthMainActivity { get; set; }

        public int? SectorId { get; set; }

        public string SectorOther { get; set; }

        [Ignore]
        public SystemCodeDetail Sector { get; set; }

        public int? IsJobSearchingId { get; set; }

        [Ignore]
        public SystemCodeDetail IsJobSearching { get; set; }

        public int? HasWorkedInYearId { get; set; }

        [Ignore]
        public SystemCodeDetail HasWorkedInYear { get; set; }

        public int? YearMainActivityId { get; set; }

        [Ignore]
        public SystemCodeDetail YearMainActivity { get; set; }

        public int? MonthsWorked { get; set; }

        public bool HouseholdApplicant { get; set; }

        public string IdentificationPhoto { get; set; }

        public string PassportPhoto { get; set; }

        public byte[]? IdentificationImage{ get; set; }

        public byte[]? PassportImage { get; set; }

        public int? StatusId { get; set; }

        [Ignore]
        public SystemCodeDetail Status { get; set; }

        public int? KnowsDOBId { get; set; }

        [Ignore]
        public SystemCodeDetail KnowsDOB { get; set; }

        public int? AgeInYears { get; set; }

        [Ignore]
        public int? ActualAgeInYears { get; set; }

        public int? AgeInMonths { get; set; }

        public int? KnowsMonthOfBirthId { get; set; }

        [Ignore]
        public SystemCodeDetail KnowsMonthOfBirth { get; set; }

        public int? MonthOfBirthId { get; set; }

        [Ignore]
        public SystemCodeDetail MonthOfBirth { get; set; }

        public int? MemberFacialConsentId { get; set; }

        [Ignore]
        public SystemCodeDetail MemberFacialConsent { get; set; }

        public int? MemberFingerprintConsentId { get; set; }

        [Ignore]
        public SystemCodeDetail MemberFingerprintConsent { get; set; }


        public int? MemberConsentReasonId { get; set; }

        [Ignore]
        public SystemCodeDetail MemberConsentReason{ get; set; }

        public string MemberConsentOther { get; set; }


        public int? NominatedAsAlternateHHHeadId { get; set; }

        [Ignore]
        public SystemCodeDetail NominatedAsAlternateHHHead { get; set; }

        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        [Ignore]
        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }

        public int? AgriculturalActivityTypeId { get; set; }


        [Ignore]
        public SystemCodeDetail AgriculturalActivityType { get; set; }



        [Ignore]
        public ICollection<MemberAgricultureActivity> AgricultureActivities { get; set; }


        [Ignore]
        public ICollection<RegistrationMemberDisability> MemberDisabilities { get; set; }


        [Ignore]
        public List<HouseholdMemberFingerPrint> HouseholdMemberFingerPrints { get; set; }


        [Ignore]
        public List<HouseholdMemberMissingFingerPrint> HouseholdMemberMissingFingerPrints { get; set; }
        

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
                builder.Append(MemberFullName);
                builder.Append(delimiter);
                builder.Append(SerialNumber);
                builder.Append(delimiter);
                builder.Append(IdentityNumber);
                builder.Append(delimiter);
                builder.Append(Sex);
                builder.Append(delimiter);
                builder.Append(DateOfBirth);
                builder.Append(delimiter);
                haystack = builder.ToString();
                return haystack;
            }
        }
    }
}