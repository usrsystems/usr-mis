using System.ComponentModel;

namespace USR.ViewModels.Dashboards
{
    public class HouseholdsDashboardsViewModel
    {

        public string Id { get; set; }
        [DisplayName("Category")] public int? CategoryId { get; set; }
        [DisplayName("Category")] public string Category { get; set; }
        [DisplayName("Geo Location")] public string GeoLocationId { get; set; }
        [DisplayName("Status")] public string Status { get; set; }
        [DisplayName("Period")] public int? PeriodId { get; set; }
        [DisplayName("Total")] public int? Total { get; set; }
        [DisplayName("Registered")] public int? Registered { get; set; }
        [DisplayName("Enrolled")] public int? Enrolled { get; set; }
        public string[] States { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Status")] public int? StatusId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Map Layer")] public int? LayerId { get; set; }
        public List<HouseholdSeries> Data { get; set; }

    }

    public class HouseholdSeries
    {
        public string name { get; set; }
        public int[] data { get; set; }
    }
    public class DashboardData
    {
        public string code { get; set; }
        public int value { get; set; }
    }

    public class StateData
    {
        public string State { get; set; }
        public string StateCode { get; set; }
        public int Households { get; set; }
        public int Members => Male + Female;
        public int Male { get; set; }
        public int Female { get; set; }

    }
    public class FilterData
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int Households { get; set; }

        public int Male { get; set; }
        public int Female { get; set; }


    }
    public class HealthData
    {

        public int Households { get; set; }
        public int VaccinationYes { get; set; }
        public int VaccinationNo { get; set; }
        public int DisabilityYes { get; set; }
        public int DisabilityNo { get; set; }
        public int ChronicIllnessYes { get; set; }
        public int ChronicIllnessNo { get; set; }
        public int InsuranceYes { get; set; }
        public int InsuranceNo { get; set; }

    }

    public class EducationData
    {
        public int ReadYes { get; set; }
        public int ReadNo { get; set; }
        public int WriteYes { get; set; }
        public int WriteNo { get; set; }
        public int AttendedSchoolMale { get; set; }
        public int AttendedSchoolFemale { get; set; }
        public int NeverAttendedSchoolMale { get; set; }
        public int NeverAttendedSchoolFemale { get; set; }
        public int AttendingSchoolMale { get; set; }
        public int AttendingSchoolFemale { get; set; }

        public int AttendingSchoolMalePast => AttendedSchoolMale - AttendingSchoolMale;
        public int AttendingSchoolFemalePast => AttendedSchoolFemale - AttendingSchoolFemale;

        public int PreSchool { get; set; }
        public int LowerPrimary { get; set; }
        public int UpperPrimary { get; set; }
        public int Secondary { get; set; }
        public int PostSecondary;
    }

    public class EmploymentData
    {
        public int WorkedInMonthYes { get; set; }
        public int WorkedInMonthNo { get; set; }
        public int WorkedInYearYes { get; set; }
        public int WorkedInYearNo { get; set; }
        public int JobSearchingYes { get; set; }
        public int JobSearchingNo { get; set; }
        public int Tourism { get; set; }
        public int Mining { get; set; }
        public int Fishing { get; set; }
        public int Agriculture { get; set; }
        public int Telecom { get; set; }
        public int Other { get; set; }

        public int Unpaid { get; set; }
        public int FamilyFarm { get; set; }
        public int HuntingFishing { get; set; }
        public int Herding { get; set; }
        public int Farming { get; set; }
        public int NonFarmBusiness { get; set; }
        public int NonFarmOwn { get; set; }
        public int InKind { get; set; }
        public int WageLabor { get; set; }
    }

    public class AssetsData
    {
        public int LandAccessYes { get; set; }
        public int LandAccessNo { get; set; }
        public int Owned { get; set; }
        public int Rented { get; set; }
        public int Free { get; set; }
        public int Community { get; set; }
        public int NGOs { get; set; }
        public int Other { get; set; }

        public int Car { get; set; }
        public int Motorcycle { get; set; }
        public int Truck { get; set; }
        public int Tractor { get; set; }
        public int MotorBoat { get; set; }
        public int NonMotorBoat { get; set; }
        public int Cattle { get; set; }
        public int Goats { get; set; }
        public int Chickens { get; set; }
        public int Horses { get; set; }
        public int Camels { get; set; }
        public int Donkeys { get; set; }
        public int Poultry { get; set; }
    }

    public class ServicesData
    {
        public int PrimarySchoolYes { get; set; }
        public int PrimarySchoolNo { get; set; }
        public int HealthFacilityYes { get; set; }
        public int HealthFacilityNo { get; set; }
        public int Monthly { get; set; }
        public int Once24 { get; set; }
        public int Twice { get; set; }
        public int Yearly { get; set; }
        public int YearLess { get; set; }
        public int Never { get; set; }
    }

    public class HousingData
    {
        public int Apartment { get; set; }
        public int SeparatedHouse { get; set; }
        public int Buus { get; set; }
        public int Cariish { get; set; }
        public int Jingaad { get; set; }
        public int Tent { get; set; }
        public int HouseOther { get; set; }
        public int Own { get; set; }
        public int Rent { get; set; }
        public int Work { get; set; }
        public int RelativeFriend { get; set; }
        public int Temporary { get; set; }
        public int IsIdpHouseholdYes { get; set; }
        public int IsIdpHouseholdNo { get; set; }
        public int HasToiletYes { get; set; }
        public int HasToiletNo { get; set; }
        public int Flush { get; set; }
        public int NonFlush { get; set; }
        public int PitLatrine { get; set; }
        public int ToiletOther { get; set; }

        public int HomePiped { get; set; }
        public int CompoundPiped { get; set; }
        public int PublicTap { get; set; }
        public int TubeWell { get; set; }
        public int Well { get; set; }
        public int Spring { get; set; }
        public int WaterCatchment { get; set; }
        public int Rainwater { get; set; }
        public int DonkeyCarts { get; set; }
        public int Tanker { get; set; }
        public int SurfaceWater { get; set; }
        public int WaterOther { get; set; }
        public int
            Wood
        { get; set; }
        public int Gas { get; set; }
        public int Electricity { get; set; }
        public int Biogas { get; set; }
        public int Solar { get; set; }
        public int Dung { get; set; }
        public int EnergyOther { get; set; }
    }
}
