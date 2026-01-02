namespace USR.Business.Views
{
    

    public class HouseholdDataView
    {
    public string Srn { get; set; }
    public string State { get; set; }
    public string Region { get; set; }
    public string District { get; set; }
    public string Village { get; set; }
    public DateTime SurveyDate { get; set; }
    public string PhoneNumber { get; set; }
    public string OtherPhoneNumber { get; set; }
    public string ApplicantFirstName { get; set; }
    public string ApplicantSecondName { get; set; }
    
    public string ApplicantThirdName { get; set; }
    
    public string ApplicantLastName { get; set; }
    public string IsApplicantHead { get; set; }
    public string GpsLongitude { get; set; }
    public string GpsLatitude { get; set; }
    public int? NoOfMembersInHh { get; set; }
    public string HouseType { get; set; }
    public string HouseOwnership { get; set; }
    public string IsIdpHousehold { get; set; }
    public string IsLivingInIdpCamp { get; set; }
    public string HhInHostCommunity { get; set; }
    public string IsHouseholdReturnee { get; set; }
    public string MembersMove { get; set; }
    public string WaterSource { get; set; }
    public string ElectricitySource { get; set; }
    public string EnergySourceId { get; set; }
    public string HousingToiletType { get; set; }
    public string HousingToiletSharedWithOtherHhs { get; set; }
    public string ProgrammeRecipientType { get; set; }
    
    public int? NoHhSharingToilet { get; set; }
    public string RoofMaterial { get; set; }
    public string FloorMaterial { get; set; }
    public string IncomeSources { get; set; }
    public string HasLandAccess { get; set; }
    public int? TotalPlotsArea { get; set; }
    public string UnitOfMeasure { get; set; }
    public string LandTenure { get; set; }
    public string HasNonAgriculturalLand { get; set; }
    public string HasRealEstate { get; set; }
    public int? HeadOnLivestockMonthsAway { get; set; }
    public string AnyMemberFish { get; set; }
    public string HouseHoldRaiseLivestock { get; set; }
    public int? Cattle { get; set; }
    public int? GoatsSheep { get; set; }
    public int? Chicken { get; set; }
    public int? Horses { get; set; }
    public int? Camels { get; set; }
    public int? Donkeys { get; set; }
    public int? AirConditioner { get; set; }
    public int? Refrigerator { get; set; }
    public int? WashingMachine { get; set; }
    public int? CharcoalStove { get; set; }
    public int? ElectricStove { get; set; }
    public int? GasStove { get; set; }
    public int? Television { get; set; }
    public int? ComputerEquipment { get; set; }
    public int? SatelliteDish { get; set; }
    public int? Generator { get; set; }
    public int? SolarPanel { get; set; }
    public int? Car { get; set; }
    public int? Motorcycle { get; set; }
    public int? Truck { get; set; }
    public int? MiniBus { get; set; }
    public int? Tractor { get; set; }
    public int? BoatMotorized { get; set; }
    public int? BoatNonMotorized { get; set; }
    public string PrimarySchoolNonQuranic { get; set; }
    public string PrimarySchoolQuranic { get; set; }
    public string TimeToReachHealthFacility { get; set; }
    public int? HealthFacilityDistance { get; set; }
    public string FreqMobileClinicVisits { get; set; }
    public double? WelfareScore { get; set; }
    
    public string UniqueIDType { get; set; }
    
    public string OtherIDType { get; set; }
    
    public string IsApplicantHHMember { get; set; }
    
    public string ApplicantRelationship { get; set; }
    
    public string PhoneOwnership { get; set; }
    
    public string HasAlternatePhone { get; set; }
    
    public string AlternatePhoneNumber { get; set; }
    public string ResideInCommunity { get; set; }
    public string CommunityResidenceDuration { get; set; }
    public string OriginState { get; set; }
    public string OriginDistrict { get; set; }
    public string IdpCamp { get; set; }
    public string ReturneeFrom { get; set; }
    public string ReturneeState { get; set; }
    public string ReturneeDistrict { get; set; }
    public string ReturneeCountry { get; set; }
    public string IsRefugee { get; set; }
    public string RefugeeCountry { get; set; }
    public string OtherRefugeeCountry { get; set; }
    public string HouseTypeOther { get; set; }
    public string WaterSourceOther { get; set; }
    public string WaterSourceTimeTaken { get; set; }
    public string ElectricitySourceOther { get; set; }
    public string EnergySourceOther { get; set; }
    public string ToiletOther { get; set; }
    public int? NumberOfRooms { get; set; }
    public string RoofMaterialOther { get; set; }
    public string FloorMaterialOther { get; set; }
    public string ScopeId { get; set; }
    public DateTime CreatedOn { get; set; }
    public string Address { get; set; }
    public string HouseholdRaiseLivestock { get; set; }
    public int? Household { get; set; }
    public string ParentKey { get; set; }
    public string CrfVersion { get; set; }
    public string AlternatePhoneOwnership { get; set; }
    public string MovementMonths { get; set; }
    public string OtherIncomeSources { get; set; }
    public string MainIncomeSource { get; set; } 
    }

   public class HouseholdView
    {
        public string RegistrationCentre { get; set; }
        public string RegistrationPeriod { get; set; }
        public string IdentityType { get; set; }
        public string OtherIdentityType { get; set; }
        public string IdentityNumber { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public DateTime? SurveyDate { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ApplicantFullName { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public string PhoneOwnership { get; set; }
        public string IsApplicantHead { get; set; }
        public double? GpsLongitude { get; set; }
        public double? GpsLatitude { get; set; }
        public string Address { get; set; }
        public int? NoOfMembers { get; set; }
        public int? WelfareScore { get; set; }
        public string ParentKey { get; set; }
        public string CRFVersion { get; set; }
        public string SurveyConsented { get; set; }
        public string SurveyLocation { get; set; }
        public string Status { get; set; }
        public string RejectionReason { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
        public string EnumeratorComments { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string SupervisorComments { get; set; }
        public string EnumeratorFirstName { get; set; }
        public string EnumeratorSecondName { get; set; }
        public string EnumeratorThirdname { get; set; }
        public string RegistrationTimeSpan { get; set; }
        public string HasAlternatePhone { get; set; }
        public string AlternatePhoneOwnership { get; set; }
        public string ResideInCommunity { get; set; }
        public string CommunityResidenceDuration { get; set; }
        public string AppBuild { get; set; }
        public string AppVersion { get; set; }
        public DateTime? SupervisedOn { get; set; }
        
        
    }
}