using USR.Business.Models;

namespace USR.Business
{
    [LocalizedModel]
    public class USRHouseholdsTemplate
    {
        public int Id { get; set; }
        [DisplayName("State")] 
        public string State { get; set; }
        [DisplayName("Region")]
        public string Region { get; set; }
        [DisplayName("District")] 
        public string District { get; set; }
        [DisplayName("Type of ID")]
        public string IdentityType { get; set; }

        [DisplayName ("Unique ID Number"), MaxLength(14)]
        public string IdentityNumber { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName ("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName ("Third Name")]
        public string LastName { get; set; }

        [DisplayName("Other Names")]
        public string OtherNames { get; set; }

        [DisplayName("Full Name")] 
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName}";
        [DisplayName("Is the applicant HH head")]
        public string IsApplicantHead { get; set; }
        [DisplayName("Main household phone number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }

        [DisplayName("Main household phone number Ownership")]
        public string PhoneOwnership { get; set; }

        [DisplayName("Any other phone number that household has."), StringLength(12), MaxLength(12), MinLength(12)] 
        public string OtherPhoneNumber { get; set; }

        [DisplayName("Number of Household Members")]
        public string MembersCount { get; set; }
        [DisplayName("Applicant's or Household's Address")]
        public string Address { get; set; }

        [DisplayName("In what type of house does household live?  ")]
        public string HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]

        public string HouseOwnership { get; set; }

        [DisplayName("Is your household an IDP household?")]

        public string IsIdpHousehold { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]

        public string IsLivingInIdpCamp { get; set; }

        [DisplayName("Is household a returnee?")]

        public string IsHouseholdReturnee { get; set; }

        [DisplayName(
            "In the year, what are the months when ALL members of your household move to another living arrangement at the same time?")]
        public string MonthsAway { get; set; }

        [DisplayName("What is the main source of drinking water for the household?")]

        public string WaterSource { get; set; }

        [DisplayName("What is the main source of electricity used by the household?")]

        public string ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]

        public string EnergySource { get; set; }

        [DisplayName("Does your household have toilet facility?")]

        public string HasToiletFacility { get; set; }

        [DisplayName("What type of toilet do you have?")]

        public string Toilet { get; set; }

        [DisplayName("How many rooms are there in your household?")]
        public string NumberOfRooms { get; set; }
        [DisplayName("Do you or your Household Members have access to any plot of land used for agriculture? ")]

        public string HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public string TotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public string UnitOfMeasure { get; set; }

        [DisplayName("What is the tenure status of this land (or largest plot)?")]

        public string LandOwnership { get; set; }

        [DisplayName("Do you or your Household Members own any non-agricultural land?")]

        public string HasNonAgriculturalLand { get; set; }

        [DisplayName("Does your household own any other real estate")]

        public string HasRealEstate { get; set; }

        [DisplayName("Is there a primary school (non-Qur'anic) located within a 30 minute walk?")]

        public string PrimarySchoolNearby { get; set; }

        [DisplayName("Is there a health facility located within 5 km from your house?")]

        public string HealthFacilityNearBy { get; set; }

        [DisplayName( "If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]

        public string ClinicFrequency { get; set; }

        [DisplayName("Cattle")] 
        public string Cattle { get; set; }

        [DisplayName("GoatsSheep")] 
        public string GoatsSheep { get; set; }

        [DisplayName("chickens")] 
        public string chickens { get; set; }

        [DisplayName("Horses")] 
        public string Horses { get; set; }

        [DisplayName("Camels")] 
        public string Camels { get; set; }

        [DisplayName("Donkeys")]
        public string Donkeys { get; set; }

        [DisplayName("Poultry")] 
        public string Poultry { get; set; }

        [DisplayName("Car")] 
        public string Car { get; set; }

        [DisplayName("Motorcycle")] 
        public string Motorcycle { get; set; }

        [DisplayName("Truck")]
        public string Truck { get; set; }

        [DisplayName("Tractor")] 
        public string Tractor { get; set; }

        [DisplayName("MotorizedBoat")] 
        public string MotorizedBoat { get; set; }

        [DisplayName("NonMotorizedBoat")]
        public string NonMotorizedBoat { get; set; }

        [DisplayName("What are the sources of Income for this Household?")]
        public string Income { get; set; }
        public bool Generated { get; set; }

        

    }
   
    [LocalizedModel]
    public class USRHouseholdMembersTemplate
    {
        public int Id { get; set; }
        
        [DisplayName("Unique ID Number")]
        public string IdentityNumber { get; set; }
        [DisplayName("Member's Type of Identification")]
        public string IdentityType { get; set; }
        [DisplayName("First Name of Household Member")] public string FirstName { get; set; }
        [DisplayName("Second Name OF Household Member")] public string MiddleName { get; set; }
        [DisplayName("Third Name of Household Member")] public string LastName { get; set; }
        [DisplayName("Other Names")] public string OtherNames { get; set; }

        [DisplayName("Member Name")] public string MemberFullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("Member Sex")] 
        public string Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public string DateOfBirth { get; set; }

        [DisplayName("Member Relationship to head of Household")]

        public string Relationship { get; set; } 
        [DisplayName("Is Mother resident of the Household ?")]
        public string IsMotherResident { get; set; }
        [DisplayName("Mother Serial Number")] public string MotherSerialNumber { get; set; }
        
        [DisplayName("Is Father resident of the Household?")]

        public string IsFatherResident { get; set; }
        [DisplayName("Father Serial Number")]
        public string FatherSerialNumber { get; set; }
       

        [DisplayName("Marital status")]
        public string MaritalStatus { get; set; }

        [DisplayName("Is woman (pregnant/ lactating)")]

        public string IsPregnantLactating { get; set; }
        [DisplayName("Can member read in any language")] 
        public string MemberCanRead { get; set; }

        [DisplayName("Can member write in any language")]

        public string MemberCanWrite { get; set; }

        [DisplayName("Is  member currently attending school")]
        public string IsAttendingSchool { get; set; }

        [DisplayName("If attending, what level is attending")]
        public string CurrentSchoolLevel { get; set; }

        [DisplayName("If not currently attending school, has ever attended school?")]
        public string HasAttendedSchool { get; set; }

        [DisplayName("If ever attended, what was the highest level completed?")]

        public string HighestSchoolLevel { get; set; }

        [DisplayName("Is [Member] suffering from malnutrition?")]

        public string IsMalnutritioned { get; set; }

        [DisplayName("Has received treatment in the last year?")]

        public string HasReceivedTreatment { get; set; }

        [DisplayName("Has ever received vaccination?")]

        public string HasReceivedVaccine { get; set; }

        [DisplayName("Have you received any pre-natal care, supplements, or treatment during your current pregnancy (latest pregnancy for lactating women)?")]

        public string HasReceivedPreNatalCare { get; set; }
        [DisplayName("Has a disability?")] 
        public string HasDisability { get; set; }
        [DisplayName("Has Chronic Illness?")] 
        public string HasChronicIllness { get; set; }

        [DisplayName("Is covered by health insurance?")]

        public string HasHealthInsurance { get; set; }

        [DisplayName("Has member worked for in last 30 day?")]

        public string HasWorkedInMonth { get; set; }

        [DisplayName("What was main activity in last 30 days ? ")]

        public string MonthMainActivity { get; set; }

        [DisplayName("In what sector did member work during last 30 days? ")]

        public string Sector { get; set; }

        [DisplayName("If hasn't worked in last 30 days, has member been able, willing, and looking for a job or business opportunity in last 30 days?")]

        public string IsJobSearching { get; set; }

        [DisplayName("Has member worked for in last 12 months? ")]

        public string HasWorkedInYear { get; set; }

        [DisplayName("What was main activity in last 12 months?")]

        public string YearMainActivity { get; set; }

        [DisplayName("FOR PERSONS WHO WORKED IN THE LAST 12 MONTHS: How many months did you work?")]
        public string MonthsWorked { get; set; }
        public bool Generated { get; set; }
        public int? HouseholdId { get; set; }
    }

    public class TestDataViewModel
    {
        public List<USRHouseholdsTemplate> Households { get; set; }
        public List<USRHouseholdMembersTemplate> Members { get; set; }
    }
    public class TestDataGenerate
    {
        public int EnumeratorId { get; set; }
        public string Day { get; set; }
    }

    public class EnumeratorTestData
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string Day { get; set; }
        [DisplayName("No. to Generate")]
        public int Number { get; set; }
    }
    public class EnumeratorTestDataDetail
    {
        public int Id { get; set; }
        public int EnumeratorTestDataId { get; set; }
        public int HouseholdId { get; set; }
        public int MemberId { get; set; }
    }
}
