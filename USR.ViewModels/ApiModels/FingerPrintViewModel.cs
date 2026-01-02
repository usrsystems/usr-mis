namespace USR.ViewModels.ApiModels
{
    public class FingerprintImageOptions
    {
        public int Dpi { get; set; }
    }

    public class FingerPrintQueryResponseViewModel
    {
        public double Score { get; set; }
        public bool IsMatch => this.Score > 70;

    }

    public class FingerPrintQueryViewModel
    {
        public string Wsq { get; set; }
        public string Bmp { get; set; }
        public string Iso { get; set; }
    }

    public class EnumeratorFingerPrintResponseViewModel
    {
        public EnumeratorFingerPrint EnumeratorFingerPrint { get; set; }
        public Enumerator Enumerator { get; set; }

        public FingerPrintQueryResponseViewModel Result { get; set; }

        public string Status { get; set; }
        public string Description { get; set; }

    }

    public class FingerPrintResponseViewModel
    {
        public string Status { get; set; }
        public string Description { get; set; }
        public MemberFingerPrintsView HouseholdMember { get; set; }
    }

    public class MemberViewModel
    {

        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string IdentityNumber { get; set; }
        public int? IdentityTypeId { get; set; }
        public string OtherIdentityType { get; set; }
        public string OtherIdentityNumber { get; set; }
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

        public int? KnowsDOBId { get; set; }
        public int? AgeInYears { get; set; }
        public int? AgeInMonths { get; set; }
        public int? KnowsMonthOfBirthId { get; set; }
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
        public int? IsLactatingId { get; set; }
        public int? MemberCanReadId { get; set; }
        public int? MemberCanWriteId { get; set; }
        public int? IsAttendingSchoolId { get; set; }
        public int? CurrentSchoolLevelId { get; set; }
        public int? HasAttendedSchoolId { get; set; }
        public int? HighestSchoolLevelId { get; set; }
        public int? IsMalnutritionedId { get; set; }
        public int? HasReceivedTreatmentId { get; set; }
        public int? HasReceivedVaccineId { get; set; }
        public int? HasDisabilityId { get; set; }
        public int? HasChronicIllnessId { get; set; }
        public int? HasHealthInsuranceId { get; set; }
        public int? HasWorkedInMonthId { get; set; }
        public int? MonthMainActivityId { get; set; }
        public int? SectorId { get; set; }
        public string SectorOther { get; set; }
        public int? IsJobSearchingId { get; set; }
    }
}

