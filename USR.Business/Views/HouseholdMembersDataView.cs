namespace USR.Business.Views
{
    public class HouseholdMembersDataView
    {
            public string SerialNumber { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string OtherNames { get; set; }
            public string Sex { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string PregnantLactating { get; set; }
            public string Relationship { get; set; }
            public string MotherResidesInHh { get; set; }
            public string MotherSerialNumber { get; set; }
            public string FatherResidesInHh { get; set; }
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
            public string HasReceivedPreNatalCare { get; set; }
            public string WorkedLast7Days { get; set; }
            public string MainActivityLast7Days { get; set; }
            public string SectorLast7Days { get; set; }
            public string WillingToWork { get; set; }
            public int HouseholdId { get; set; }
            public string State { get; set; }
            public string Region { get; set; }
            public string District { get; set; }
            public string Village { get; set; }
            public string KnowsDateOfBirth { get; set; }
            public int? AgeInYears { get; set; }
            public int? AgeInMonths { get; set; }
            public string MonthOfBirth { get; set; }
            public string RelationshipOther { get; set; }
            public string IsPregnant { get; set; }
            public string IsLactating { get; set; }
            public int Id { get; set; }
            public  string SectorLast7daysOther { get; set; }
            public string AgriculturalActivity { get; set; }
        }
}