namespace USR.Business
{
    public class WfpHousehold
    {
        public string ProgrammeType { get; set; }
        public int Id { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public string RegistrationDate { get; set; }
        public string MainMobileNo { get; set; }
        public string MobileNoAlternative { get; set; }
        public string HouseholdName { get; set; }
        public string SerialNoInIndividualsSheet { get; set; }
        public string ApplicantDataFullName { get; set; }
        public int HouseholdId { get; set; }
        public string ApplicantIsHead { get; set; }
        public double GpsLocationLatitude { get; set; }
        public string GpsLocationLongitude { get; set; }
        public double GpsLocationAltitude { get; set; }
        public string ConsentGiven { get; set; }
        public int NoOfMembersInHH { get; set; }
        public string HousingHousetype { get; set; }
        public string HousingLivingArrangement { get; set; }
        public string HousingHHAnIdpHousehold { get; set; }
        public string HousingHHInIdpCamp { get; set; }
        public string HousingHHInHostCommunity { get; set; }
        public string HousingHHReturnee { get; set; }
        public string HousingMembersMove { get; set; }
        public string HousingMovementMonths { get; set; }
        public string HousingDrinkingWaterSource { get; set; }
        public string HousingLightingSource { get; set; }
        public string HousingEnergyCooking { get; set; }
        public string HousingToiletPresent { get; set; }
        public string HousingToiletType { get; set; }
        public string HousingToiletSharedWithOtherHHs { get; set; }
        public int? HousingNoHHSharingToilet { get; set; }
        public int HousingRooms { get; set; }
        public string HousingRoofMaterial { get; set; }
        public string HousingFloorMaterial { get; set; }
        public string LivelihoodIncomeSources { get; set; }
        public int LivelihoodNoMonthsHHHeadAway { get; set; }
        public string LivelihoodEngageFishing { get; set; }
        public string SourcesOfIncomeAccessToAgricLand { get; set; }
        public int? SourcesOfIncomeAreaAgricLand { get; set; }
        public string SourcesOfIncomeUnitOfLandMeasure { get; set; }
        public string SourcesOfIncomeLandTenure { get; set; }
        public string SourcesOfIncomeHHMembersOwnNonAgricLand { get; set; }
        public string SourcesOfIncomeHHOwnRealEstate { get; set; }
        public string SourcesOfIncomeRaiseLivestock { get; set; }
        public int? CountCattle { get; set; }
        public int? CountGoatsSheep { get; set; }
        public int CountChicken { get; set; }
        public int? CountHorses { get; set; }
        public int? CountCamels { get; set; }
        public int? CountDonkeys { get; set; }
        public int CountAirConditioner { get; set; }
        public int CountRefrigerator { get; set; }
        public int CountWashingMachine { get; set; }
        public int CountCharcoalStove { get; set; }
        public int CountElectricStove { get; set; }
        public int CountGasStove { get; set; }
        public int CountTelevision { get; set; }
        public int CountComputerEquipment { get; set; }
        public int CountSatelliteDish { get; set; }
        public int CountGenerator { get; set; }
        public int CountSolarPanel { get; set; }
        public int CountCar { get; set; }
        public int CountMotorcycle { get; set; }
        public int CountTruck { get; set; }
        public int CountMiniBus { get; set; }
        public int CountTractor { get; set; }
        public int CountBoatMotorized { get; set; }
        public int CountBoatNonMonitorized { get; set; }
        public string AccessToServicesPrimarySchoolNonQuranic { get; set; }
        public string AccessToServicesPrimarySchoolQuranic { get; set; }
        public string AccessToServicesTimeToReachHealthFacility { get; set; }
        public double AccessToServicesDistanceHealthFacilityKm { get; set; }
        public string AccessToServicesFreqMobileClinicVisits { get; set; }
        public string Key { get; set; }

    }
    public class WfpHouseholdMember
    {
        public int Id { get; set; }
        public int MemberSerialNo { get; set; }
        public string NationalIdNo { get; set; }
        public string FirstMemberName { get; set; }
        public string SecondMemberName { get; set; }
        public string ThirdMemberName { get; set; }
        public string Sex { get; set; }
        public double Age { get; set; }
        public string Lactating { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Relationship { get; set; }
        public string MotherAlive { get; set; }
        public string MotherResidesInHH { get; set; }
        public int? SerialNumberMother { get; set; }
        public string FatherAlive { get; set; }
        public string FatherResidesInHH { get; set; }
        public int? SerialNumberFather { get; set; }
        public string MaritalStatus { get; set; }
        public string CanRead { get; set; }
        public string CanWrite { get; set; }
        public string Schooling { get; set; }
        public string LevelOfSchooling { get; set; }
        public string SchooledBefore { get; set; }
        public string HighestEducation { get; set; }
        public string Disability { get; set; }
        public string ChronicIllness { get; set; }
        public string HealthInsurance { get; set; }
        public string Malnutrition { get; set; }
        public string Treatment { get; set; }
        public string Vaccination { get; set; }
        public string PreNatalCare { get; set; }
        public string WorkedLast7Days { get; set; }
        public string MainActivityLast7Days { get; set; }
        public string SectorLast7Days { get; set; }
        public string WillingToWorkLast7Days { get; set; }
        public string Key { get; set; }

    }

}
