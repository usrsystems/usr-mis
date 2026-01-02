using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
//using DocumentFormat.OpenXml.Wordprocessing;
using USR.Business.Models;
using USR.Business.Views;

namespace  USR.ViewModels.Registration
{

    public class WelfareStatus
    {
      public string Msg { get; set; }
       public string Code { get; set; }

        public decimal? TotalScore { get; set; }
        public string Data { get; set; }

    }

    [LocalizedModel]
    public class CreateHouseholdViewModel 
    {
        public int? Id { get; set; }

        public int? HouseholdId { get; set; }
        

        [DisplayName("Is Applicant a Member of the Household")]
        public int? IsApplicantHHMemberId { get; set; }
        public SystemCodeDetail IsApplicantHHMember { get; set; }

        [DisplayName("What is relationship of the Applicant to the Household?")]
        public string ApplicantRelationship { get; set; }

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

        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Registration Plan")] public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Village")] public int? CommunityId { get; set; }
        public District District { get; set; }
        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }

        public int? ApplicantId { get; set; }
        [DisplayName("Unique ID Number"), MaxLength(14)] public string IdentityNumber { get; set; }


        [DisplayName("Applicant's First Name")] public string FirstName { get; set; }
        [DisplayName("Applicant's Second Name")] public string MiddleName { get; set; }
        [DisplayName("Applicant's Third Name")] public string LastName { get; set; }
        [DisplayName("Applicant's Fourth Name")] public string OtherNames { get; set; }

        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }



        [DisplayName("Other Unique ID Type"), MaxLength(14)]
        public string OtherUniqueIDType { get; set; }

        [DisplayName("Mother Full Name")]
        public string HouseholdMotherFullName => $"{MotherFirstName} {MotherMiddleName} {MotherLastName} {MotherOtherNames}";

        [DisplayName("Full Name")] public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        [DisplayName("Is the applicant HH head")] public int IsApplicantHeadId { get; set; }
        public SystemCodeDetail IsApplicantHead { get; set; }
        [DisplayName("Main household phone number"), MaxLength(12)]
        [StringLength(12, ErrorMessage = "Phone Number must be at 12 characters long", MinimumLength = 12)]
        [RegularExpression(@"[^\s]+", ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        [DisplayName("Main household phone number Ownership")]
        public int? PhoneOwnershipId { get; set; }
        public SystemCodeDetail PhoneOwnership { get; set; }

        [DisplayName("If yes, what is the alternative Phone number?"), MaxLength(12)]
        [StringLength(12, ErrorMessage = "Phone Number must be at 12 characters long", MinimumLength = 12)]
        [RegularExpression(@"[^\s]+", ErrorMessage = "Invalid phone number")]
        public string OtherPhoneNumber { get; set; }
        [DisplayName("How many Members are there in the Household?")]
        public int? MembersCount { get; set; }
        [DisplayName("Household Address (Landmarks, streets, Mosques, Building etc.)")]
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }

        [DisplayName("Identification Document Photo")]
        public string IdentificationPhoto { get; set; } //Identity Confirmation Card Photo

        public int? EnumeratorId { get; set; }

        public Enumerator Enumerator { get; set; }


    }
    // [LocalizedModel]
    public class CreateHouseholdDataViewModel : ApprovalFields
    {

        public int? Id { get; set; }

       
        public int? SurveyConsentedId { get; set; }
        public SystemCodeDetail SurveyConsented { get
                ; set; }
        public string SurveyLocation { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Survey Date")]
        public string SurveyDate { get; set; }

        [DisplayName("Is Active?")] public bool IsActive { get; set; }
        [DisplayName("Status")] public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Reason")] public int? RejectionReasonId { get; set; }
        public SystemCodeDetail RejectionReason { get; set; }
        public string OtherRejectionReason { get; set; }
        public string ApprovalNotes { get; set; }
       

        // 1: Registration
        // 2. Verification
        // 3. Updates
        public int? TypeId { get; set; }

        public int FailedCount { get; set; }
        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }

        [DisplayName("Housing")]
        public string Housing { get; set; }
        [DisplayName("Household sources of income")]
        public string SourcesofIncome { get; set; }
        [DisplayName("Households assets (agricultural land, non-agricultural land, real estate, livestock ownership) ")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }
        [DisplayName("Section 6: Housing")]
        public string Section6 { get; set; }
        [DisplayName("Section 7: Household livelihood and sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }


        [DisplayName("In what type of house does household live?")]
        public int HouseTypeId { get; set; }

        public SystemCodeDetail HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]
        public int HouseOwnershipId { get; set; }

        public SystemCodeDetail HouseOwnership { get; set; }
        [DisplayName("Is your household an Nomad household?")]
        public int IsNomadHouseholdId { get; set; }

        public SystemCodeDetail IsNomadHousehold { get; set; }


        [DisplayName("Is your household an IDP household?")]
        public int IsIdpHouseholdId { get; set; }

        public SystemCodeDetail IsIdpHousehold { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]
        public int IsLivingInIdpCampId { get; set; }

        public SystemCodeDetail IsLivingInIdpCamp { get; set; }

        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int IsNonIdpLivingAroundCampId { get; set; }

        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }

        [DisplayName("Is household a returnee?")]
        public int IsHouseholdReturneeId { get; set; }

        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        [DisplayName(
            "Are there any times during the year, when ALL members of your household move to another living arrangement at the same time?")]
        [Required(ErrorMessage ="This field is required")]
        public int ChangeLivingArrangementId { get; set; }

        public SystemCodeDetail ChangeLivingArrangement { get; set; }    

        [DisplayName("If yes, please indicate the specific months when ALL members of your household move to another living arrangement at the same time?")]
        public List<int> MonthsAway { get; set; }

        [DisplayName("What is the main source of drinking water for the household?")]
        public int WaterSourceId { get; set; }

        public SystemCodeDetail WaterSource { get; set; }

        [DisplayName("How long does it take to walk (one way) to the main source of water from this dwelling?")]
        public int? WaterSourceTimeId { get; set; }
        public SystemCodeDetail WaterSourceTime { get; set; }

        [DisplayName("What is the main source of lighting used by the household?")]
        public int ElectricitySourceId { get; set; }

        public SystemCodeDetail ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]
        public int EnergySourceId { get; set; }

        public SystemCodeDetail EnergySource { get; set; }

        [DisplayName("Does your household have a toilet facility?")]
        public int HasToiletFacilityId { get; set; }

        public SystemCodeDetail HasToiletFacility { get; set; }

        [DisplayName("What type of toilet do you have?")]
        public int? ToiletId { get; set; }

        public SystemCodeDetail Toilet { get; set; }

        [DisplayName("Is your toilet facility (regardless of type) shared by other households?")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        public SystemCodeDetail IsToiletFacilitySharedOther { get; set; }

        [DisplayName("How many other households share your toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }

        // public string ToiletOther { get; set; }
        [DisplayName("How many rooms are there in your household?")]
        [Range(1,99,ErrorMessage ="Options between 1 and 99 rooms are allowed on this field")]
        public int? NumberOfRooms { get; set; }

        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }    
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS have access to any plot of land used for agriculture? ")]
        public int HasLandAccessId { get; set; }

        public SystemCodeDetail HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? TotalPlotsArea { get; set; }

        [DisplayName("In what units is the area reported? ")]
        public int? UnitOfMeasureId { get; set; }
        public SystemCodeDetail UnitOfMeasure { get; set; }

        [DisplayName("What is the tenure status of this land (or largest plot)?")]
        public int? LandOwnershipId { get; set; }
        public string LandOwnershipOther { get; set; }

        public SystemCodeDetail LandOwnership { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }
        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }


        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }

        public SystemCodeDetail HasRealEstate { get; set; }


        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public List<int> SourcesOfIncomeIds { get; set; }

        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public int? SourcesOfIncomeId { get; set; }

        [DisplayName("What is the main source of income of this household?")]
        public int? MainIncomeSourceId { get; set; }

        public string OtherIncomeSources { get; set; }


        [DefaultValue(0)]
        [DisplayName(
            "How many months was the head of the household away from the household in the last 12 months for livestock-related reasons" +
            " (for example, in search of grazing pasture, water sources or taking livestock to the market)? ")]
        public int? HeadOnLivestockMonthsAway { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing? ")]
        public int? AnyMemberFishId { get; set; }

        public SystemCodeDetail AnyMemberFish { get; set; }


        [Display(Name = "Does your household raise any livestock?")]
        [DefaultValue(0)]
        public int? HouseHoldRaiseLivestockId { get; set; }

        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }


        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public ICollection<SystemCodeDetailView> LiveStock { get; set; }
        public ICollection<HouseholdAsset> Assets { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public ICollection<SystemCodeDetailView> DurableGoods { get; set; }

        [DisplayName("Is there a primary school (non-Qur'anic) located within a 30 minute walk?")]
        public int PrimarySchoolNearbyId { get; set; }

        public SystemCodeDetail PrimarySchoolNearby { get; set; }

        [DisplayName("Is there a primary Qur'anic school located within 30 minute walk?")]
        public int? QuranicSchoolNearById { get; set; }

        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        [DisplayName("How long does it take you to get to the nearest health facility?")]
        public int? HealthFacilityTravelTimeId { get; set; }

        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        [DisplayName("What is the distance (KM) to the nearest health facility from your house?")]
        [Range(0,1000,ErrorMessage ="You can enter a distance between 0 to 1000 KM")]
        public int? HealthFacilityDistance { get; set; }

        [DisplayName(
            "If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]
        public int? ClinicFrequencyId { get; set; }

        public SystemCodeDetail ClinicFrequency { get; set; }
        public string HouseTypeOther { get; set; }
        public string HouseOwnershipOther { get; set; }
        public string WaterSourceOther { get; set; }
        public string ElectricitySourceOther { get; set; }
        public string EnergySourceOther { get; set; }
        public string HasToiletFacilityOther { get; set; }
        public string ToiletOther { get; set; }

        public string RoofOther { get; set; }
        public string FloorOther { get; set; }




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
        public State ReturneeFrom { get; set; }


        [DisplayName("Which state did you return from? ")]
        public int? ReturneeStateId { get; set; }
        public State ReturneeState { get; set; }

        [DisplayName("Which district did you return from? ")]
        public int? ReturneeDistrictId { get; set; }
        public District ReturneeDistrict { get; set; }

        [DisplayName("Which country did you return from? ")]
        public int? ReturneeCountryId { get; set; }
        public District ReturneeCountry { get; set; }

        [DisplayName("Specify other country household is returning from")]
        public string OtherReturneeCountry { get; set; }

        [DisplayName("Is the Household a refugee")]
        public int? IsRefugeeId { get; set; }
        public State IsRefugee { get; set; }


        [DisplayName("What is your country of origin? ")]
        public int? RefugeeCountryId { get; set; }
        public District RefugeeCountry { get; set; }

        [DisplayName("Specify Other country of origin")]
        public string OtherRefugeeCountry { get; set; }


    }
    [LocalizedModel]
    public class UpdateHouseholdViewModel 
    {
        public int? Id { get; set; }

        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Registration Plan")] public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        public District District { get; set; }
        [DisplayName("Village")] public int? CommunityId { get; set; }

        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        public int? ApplicantId { get; set; }
        [DisplayName("Unique ID Number"), MaxLength(14)] public string IdentityNumber { get; set; }
        [DisplayName("First Name")] public string FirstName { get; set; }
        [DisplayName("Second Name")] public string MiddleName { get; set; }
        [DisplayName("Third Name")] public string LastName { get; set; }
        [DisplayName("Other Names")] public string OtherNames { get; set; }

        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }

        [DisplayName("Identification Document Photo")]
        public string IdentificationPhoto { get; set; } //Identity Confirmation Card Photo

        [DisplayName("Full Name")] public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        [DisplayName("Is the applicant HH head")] public int IsApplicantHeadId { get; set; }
        public SystemCodeDetail IsApplicantHead { get; set; }
        [DisplayName("Main household phone number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Main household phone number Ownership")]
        public int? PhoneOwnershipId { get; set; }
        public SystemCodeDetail PhoneOwnership { get; set; }

        [DisplayName("Any other phone number that household has."), StringLength(12), MaxLength(12), MinLength(12)]
        public string OtherPhoneNumber { get; set; }
        [DisplayName("Number of HOUSEHOLD MEMBERS")]
        public int? MembersCount { get; set; }
        [DisplayName("Applicant's or Household's Address")]
        public string Address { get; set; }
       
        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }

        [DisplayName("Housing")]
        public string Housing { get; set; }
        [DisplayName("Household sources of income")]
        public string SourcesofIncome { get; set; }
        [DisplayName("Households assets (agricultural land, non-agricultural land, real estate, livestock ownership) ")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }
        [DisplayName("Section 6: Housing")]
        public string Section6 { get; set; }
        [DisplayName("Section 7: Household sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }


        [DisplayName("In what type of house does household live?  ")]
        public int HouseTypeId { get; set; }

        public SystemCodeDetail HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]
        public int HouseOwnershipId { get; set; }

        public SystemCodeDetail HouseOwnership { get; set; }
        [DisplayName("Is your household a Nomad household?")]
        public int IsNomadHouseholdId { get; set; }

        public SystemCodeDetail IsNomadHousehold { get; set; }

        [DisplayName("Is your household an IDP household?")]
        public int IsIdpHouseholdId { get; set; }

        public SystemCodeDetail IsIdpHousehold { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]
        public int IsLivingInIdpCampId { get; set; }

        public SystemCodeDetail IsLivingInIdpCamp { get; set; }

        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int? IsNonIdpLivingAroundCampId { get; set; }

        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }

        [DisplayName("Is household a returnee?")]
        public int IsHouseholdReturneeId { get; set; }

        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        [DisplayName(
     "Are there any times during the year, when ALL members of your household move to another living arrangement at the same time?")]
        public int? ChangeLivingArrangementId { get; set; }

        public SystemCodeDetail ChangeLivingArrangement { get; set; }

        [DisplayName(
            "If yes, please indicate the specific months when ALL members of your household move to another living arrangement at the same time?")]
        public List<int> MonthsAway { get; set; }

        [DisplayName("What is the main source of drinking water for the household?")]
        public int WaterSourceId { get; set; }

        public SystemCodeDetail WaterSource { get; set; }

        [DisplayName("What is the main source of lighting used by the household?")]
        public int ElectricitySourceId { get; set; }

        public SystemCodeDetail ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]
        public int EnergySourceId { get; set; }

        public SystemCodeDetail EnergySource { get; set; }

        [DisplayName("Does your household have a toilet facility?")]
        public int HasToiletFacilityId { get; set; }

        public SystemCodeDetail HasToiletFacility { get; set; }

        [DisplayName("What type of toilet do you have?")]
        public int? ToiletId { get; set; }

        public SystemCodeDetail Toilet { get; set; }

        [DisplayName("Is your toilet facility (regardless of type) shared by other households?")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        public SystemCodeDetail IsToiletFacilitySharedOther { get; set; }

        [DisplayName("How many other households share your toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }

        // public string ToiletOther { get; set; }
        [DisplayName("How many rooms are there in your household?")]
        [Range(1, 99, ErrorMessage = "Options between 1 and 99 rooms are allowed on this field")]
        public int? NumberOfRooms { get; set; }
        
        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS have access to any plot of land used for agriculture? ")]
        public int HasLandAccessId { get; set; }

        public SystemCodeDetail HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? TotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public int? UnitOfMeasureId { get; set; }
        public SystemCodeDetail UnitOfMeasure { get; set; }
        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }
        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("What is the tenure status of this land (or largest plot)?")]
        public int? LandOwnershipId { get; set; }
        public string LandOwnershipOther { get; set; }
        public SystemCodeDetail LandOwnership { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }

        public SystemCodeDetail HasNonAgriculturalLand { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }

        public SystemCodeDetail HasRealEstate { get; set; }

        [Display(Name = "Does your household raise any livestock?")]
        [DefaultValue(0)]
        public int? HouseHoldRaiseLivestockId { get; set; }

        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }




        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public List<int> SourcesOfIncomeIds { get; set; }

        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public int? SourcesOfIncomeId { get; set; }

        [DefaultValue(0)]
        [DisplayName(
     "How many months was the head of the household away from the household in the last 12 months for livestock-related reasons" +
     " (for example, in search of grazing pasture, water sources or taking livestock to the market)? ")]
        public int? HeadOnLivestockMonthsAway { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing? ")]
        public int? AnyMemberFishId { get; set; }

        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public ICollection<SystemCodeDetailView> LiveStock { get; set; }
        public ICollection<HouseholdAsset> Assets { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public ICollection<SystemCodeDetailView> DurableGoods { get; set; }

        [DisplayName("Is there a primary school (non-Qur'anic) located within a 30 minute walk?")]
        public int PrimarySchoolNearbyId { get; set; }

        public SystemCodeDetail PrimarySchoolNearby { get; set; }

        [DisplayName("Is there a health facility located within 5 km from your house?")]
        public int HealthFacilityNearById { get; set; }

        public SystemCodeDetail HealthFacilityNearBy { get; set; }

        [DisplayName("Is there a primary Qur'anic school located within 30 minute walk?")]
        public int? QuranicSchoolNearById { get; set; }

        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        [DisplayName("How long does it take you to get to the nearest health facility?")]
        public int? HealthFacilityTravelTimeId { get; set; }

        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        [DisplayName("What is the distance (KM) to the nearest health facility from your house? ")]
        [Range(0, 1000, ErrorMessage = "You can enter a distance between 0 to 1000 KM")]
        public int? HealthFacilityDistance { get; set; }

        [DisplayName(
            "If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]
        public int? ClinicFrequencyId { get; set; }

        public SystemCodeDetail ClinicFrequency { get; set; }

        public string HouseTypeOther { get; set; }
        public string HouseOwnershipOther { get; set; }
        public string WaterSourceOther { get; set; }
        public string ElectricitySourceOther { get; set; }
        public string EnergySourceOther { get; set; }
        public string HasToiletFacilityOther { get; set; }
        public string ToiletOther { get; set; }
        public string RoofOther { get; set; }
        public string FloorOther { get; set; }
    }

    [LocalizedModel]
    public class EditUpdateViewModel
    {
        public int? UpdateId { get; set; }
        // Original Record
        public int? HouseholdId { get; set; }

        // Update Record
        public int? UpdatedHouseholdId { get; set; }

        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Registration Plan")] public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        [DisplayName("Village")] public int? CommunityId { get; set; }
        [DisplayName("Village")] public int? VillageId { get; set; }
        public District District { get; set; }
        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        public int? ApplicantId { get; set; }
        [DisplayName("Unique ID Number"), MaxLength(14)] public string IdentityNumber { get; set; }
        [DisplayName("First Name")] public string FirstName { get; set; }
        [DisplayName("Second Name")] public string MiddleName { get; set; }
        [DisplayName("Third Name")] public string LastName { get; set; }
        [DisplayName("Other Names")] public string OtherNames { get; set; }
        [DisplayName("Identification Document Photo")]
        public string IdentificationPhoto { get; set; } //Identity Confirmation Card Photo

        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }


        [DisplayName("Full Name")] public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName}";
        [DisplayName("Is the applicant HH head")] public int IsApplicantHeadId { get; set; }
        public SystemCodeDetail IsApplicantHead { get; set; }
        [DisplayName("Main household phone number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Main household phone number Ownership")]
        public int? PhoneOwnershipId { get; set; }
        public SystemCodeDetail PhoneOwnership { get; set; }

        [DisplayName("Any other phone number that household has."), StringLength(12), MaxLength(12), MinLength(12)] public string OtherPhoneNumber { get; set; }
        [DisplayName("Number of HOUSEHOLD MEMBERS")]
        public int? MembersCount { get; set; }
        [DisplayName("Applicant's or Household's Address")]
        public string Address { get; set; }

        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }

        [DisplayName("Housing")]
        public string Housing { get; set; }
        [DisplayName("Household sources of income")]
        public string SourcesofIncome { get; set; }
        [DisplayName("Households assets (agricultural land, non-agricultural land, real estate, livestock ownership) ")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }
        [DisplayName("Section 6: Housing")]
        public string Section6 { get; set; }
        [DisplayName("Section 7: Household sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }


        [DisplayName("In what type of house does household live?  ")]
        public int HouseTypeId { get; set; }

        public SystemCodeDetail HouseType { get; set; }

        [DisplayName("Do you own, rent, or have another living arrangement?")]
        public int HouseOwnershipId { get; set; }

        public SystemCodeDetail HouseOwnership { get; set; }
        [DisplayName("Is your household an Nomad household?")]
        public int IsNomadHouseholdId { get; set; }

        public SystemCodeDetail IsNomadHousehold { get; set; }

        [DisplayName("Is your household an IDP household?")]
        public int IsIdpHouseholdId { get; set; }

        public SystemCodeDetail IsIdpHousehold { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]
        public int IsLivingInIdpCampId { get; set; }

        public SystemCodeDetail IsLivingInIdpCamp { get; set; }
        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int IsNonIdpLivingAroundCampId { get; set; }

        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }


        [DisplayName("Is household a returnee?")]
        public int IsHouseholdReturneeId { get; set; }

        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        [DisplayName(
    "Are there any times during the year, when ALL members of your household move to another living arrangement at the same time?")]
        [Required(ErrorMessage = "This field is required")]
        public int? ChangeLivingArrangementId { get; set; }

        public SystemCodeDetail ChangeLivingArrangement { get; set; }

        [DisplayName(
            "If yes, please indicate the specific months when ALL members of your household move to another living arrangement at the same time?")]
        public List<int> MonthsAway { get; set; }

        [DisplayName("What is the main source of drinking water for the household?")]
        public int WaterSourceId { get; set; }

        public SystemCodeDetail WaterSource { get; set; }

        [DisplayName("What is the main source of electricity used by the household?")]
        public int ElectricitySourceId { get; set; }

        public SystemCodeDetail ElectricitySource { get; set; }

        [DisplayName("What is the main source of energy for cooking used in this household?")]
        public int EnergySourceId { get; set; }

        public SystemCodeDetail EnergySource { get; set; }

        [DisplayName("Does your household have a toilet facility?")]
        public int HasToiletFacilityId { get; set; }

        public SystemCodeDetail HasToiletFacility { get; set; }

        [DisplayName("What type of toilet do you have?")]
        public int? ToiletId { get; set; }

        public SystemCodeDetail Toilet { get; set; }

        [DisplayName("Is your toilet facility (regardless of type) shared by other households?")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        public SystemCodeDetail IsToiletFacilitySharedOther { get; set; }

        [DisplayName("How many other households share your toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }
        //public string ToiletOther { get; set; }
        
        [DisplayName("How many rooms are there in your household?")]
        [Range(1, 99, ErrorMessage = "Options between 1 and 99 rooms are allowed on this field")]
        public int? NumberOfRooms { get; set; }

        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS have access to any plot of land used for agriculture? ")]
        public int HasLandAccessId { get; set; }

        public SystemCodeDetail HasLandAccess { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? TotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public int? UnitOfMeasureId { get; set; }
        public SystemCodeDetail UnitOfMeasure { get; set; }
        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }

        [DisplayName("What is the tenure status of this land (or largest plot)?")]
        public int? LandOwnershipId { get; set; }
        public string LandOwnershipOther { get; set; }
        public SystemCodeDetail LandOwnership { get; set; }

        [DisplayName("Do you or your HOUSEHOLD MEMBERS own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }

        public SystemCodeDetail HasNonAgriculturalLand { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }

        public SystemCodeDetail HasRealEstate { get; set; }


        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public List<int> SourcesOfIncomeIds { get; set; }

        [DisplayName("What are the sources of income of this household? (Select all that apply)")]
        public int? SourcesOfIncomeId { get; set; }

        [DefaultValue(0)]
        [DisplayName(
            "How many months was the head of the household away from the household in the last 12 months for livestock-related reasons" +
            " (for example, in search of grazing pasture, water sources or taking livestock to the market)? ")]
        public int? HeadOnLivestockMonthsAway { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing? ")]
        public int? AnyMemberFishId { get; set; }

        public SystemCodeDetail AnyMemberFish { get; set; }


        [Display(Name = "Does your household raise any livestock?")]
        [DefaultValue(0)]
        public int? HouseHoldRaiseLivestockId { get; set; }

        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }

        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public ICollection<SystemCodeDetailView> LiveStock { get; set; }
        public ICollection<HouseholdAsset> Assets { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public ICollection<SystemCodeDetailView> DurableGoods { get; set; }

        [DisplayName("Is there a primary school (non-Qur'anic) located within a 30 minute walk?")]
        public int PrimarySchoolNearbyId { get; set; }

        public SystemCodeDetail PrimarySchoolNearby { get; set; }


        [DisplayName("Is there a primary Qur�anic school located within 30 minute walk?")]
        public int? QuranicSchoolNearById { get; set; }

        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        [DisplayName("How long does it take you to get to the nearest health facility?")]
        public int? HealthFacilityTravelTimeId { get; set; }

        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        [DisplayName("What is the distance (KM) to the nearest health facility from your house?")]
        [Range(0, 1000, ErrorMessage = "You can enter a distance between 0 to 1000 KM")]
        public int? HealthFacilityDistance { get; set; }

        [DisplayName(
            "If there is no health facility within 5 km, approximately how often is your village visited by a mobile clinic/health provider unit?")]
        public int? ClinicFrequencyId { get; set; }

        public SystemCodeDetail ClinicFrequency { get; set; }

        public string HouseTypeOther { get; set; }
        public string HouseOwnershipOther { get; set; }
        public string WaterSourceOther { get; set; }
        public string ElectricitySourceOther { get; set; }
        public string EnergySourceOther { get; set; }
        public string HasToiletFacilityOther { get; set; }
        public string ToiletOther { get; set; }

        public string RoofOther { get; set; }
        public string FloorOther { get; set; }

    }

    [LocalizedModel]
    public class CreateRoosterMemberViewModel
    {
        public int? Id { get; set; }
        public int? HouseholdId { get; set; }
        [DisplayName("First Name")] public string FirstName { get; set; }
        [DisplayName("Second Name")] public string MiddleName { get; set; }
        [DisplayName("Third Name")] public string LastName { get; set; }
        [DisplayName("Age in Years")] public int? Age { get; set; }
        [DisplayName("Fourth Name")] public string OtherNames { get; set; }

        [DisplayName("Member Name")] public string MemberFullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }

        public bool IsPostBack { get; set; }
        public bool IsApplicant { get; set; }
    }

    public class HouseholdMemberViewModel
    {
        public HouseholdMember HouseholdMember { get; set; }
        [DisplayName("Member Mother’s First name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Member Mother’s second name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Member Mother’s third name")]
        public string MotherLastName { get; set; }
        [DisplayName("Member Mother’s fourth name")]
        public string MotherOtherNames { get; set; }
        public bool IsApplicant { get; set; }
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public int? HouseholdId { get; set; }

        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }

        [DisplayName("National IDs")]
        public string IdentityNumber { get; set; }

        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Unique ID Type")]
        public string OtherIdentityNumber { get; set; }

        [DisplayName("First Name")] 
        public string FirstName { get; set; }

        [DisplayName("Second Name")] 
        public string MiddleName { get; set; }

        [DisplayName("Third Name")] 
        public string LastName { get; set; }

        [DisplayName("Age in Years")] 
        public int? Age { get; set; }

        [DisplayName("Fourth Name")] 
        public string OtherNames { get; set; }

        [DisplayName("Member Name")] public string MemberFullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }


        [DisplayName("Do you know your exact date of birth")]
        public int? KnowsDOBId { get; set; }
        public SystemCodeDetail KnowsDOB { get; set; }

        [DisplayName("Age in Years")]
        public int? AgeInYears { get; set; }

        [DisplayName("Age in Months")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Do you know your exact month of birth")]
        public int? KnowsMonthOfBirthId { get; set; }
        public SystemCodeDetail KnowsMonthOfBirth { get; set; }

        [DisplayName("Month of Birth")]
        public int? MonthOfBirthId { get; set; }
        public SystemCodeDetail MonthOfBirth { get; set; }

        [DisplayName("Relationship to head of HOH")]
        public int? RelationshipId { get; set; }

        public SystemCodeDetail Relationship { get; set; } 

        [DisplayName("Does the mother of this member reside in the household?  ")] 
        public int? IsMotherResidentId { get; set; }
        public SystemCodeDetail IsMotherResident { get; set; }
        [DisplayName("Mother Serial Number")]
        public string MotherSerialNumber { get; set; }

        [DisplayName("Mother")]
        public int? MotherId { get; set; }


        [DisplayName("Does father reside in the household?")]
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }
        [DisplayName("If father resides in the household, what is his serial number?  ")]
        public string FatherSerialNumber { get; set; }

        [DisplayName("Father")]
        public int? FatherId { get; set; }

        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }
        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Is the member pregnant?")]
        public int? IsPregnantId { get; set; }
        public SystemCodeDetail IsPregnant { get; set; }

        [DisplayName("Is the member lactating?")]
        public int? IsLactatingId { get; set; }
        public SystemCodeDetail IsLactating { get; set; }

        [DisplayName("Please indicate the type of Agriculture Activity")]
        public string AgricultureTypes { get; set; }

        [DisplayName("Can read any language")] 
        public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Can you write in any language")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Is currently attending school")]
        public int? IsAttendingSchoolId { get; set; }

        public SystemCodeDetail IsAttendingSchool { get; set; }

        [DisplayName("If attending  school , what level is the member attending? ")]
        public int? CurrentSchoolLevelId { get; set; }

        public SystemCodeDetail CurrentSchoolLevel { get; set; }

        [DisplayName("If not currently attending school, has ever attended school?")]
        public int? HasAttendedSchoolId { get; set; }

        public SystemCodeDetail HasAttendedSchool { get; set; }

        [DisplayName("If ever attended (Non-Quranic), what was the highest level completed?")]
        public int? HighestSchoolLevelId { get; set; }

        public SystemCodeDetail HighestSchoolLevel { get; set; }

        [DisplayName("Is [Member] suffering from malnutrition?")]
        public int? IsMalnutritionedId { get; set; }

        public SystemCodeDetail IsMalnutritioned { get; set; }

        [DisplayName("Has received treatment in the last year?")]
        public int? HasReceivedTreatmentId { get; set; }

        public SystemCodeDetail HasReceivedTreatment { get; set; }

        [DisplayName("Has member ever received vaccination?")]
        public int? HasReceivedVaccineId { get; set; }

        public SystemCodeDetail HasReceivedVaccine { get; set; }

        [DisplayName(
            "Have you received any pre-natal care, supplements, or treatment during your current pregnancy (latest pregnancy for lactating women)?")]
        public int? HasReceivedPreNatalCareId { get; set; }

        public SystemCodeDetail HasReceivedPreNatalCare { get; set; }
        [DisplayName("Does member have a mental or physical disability?")] 
        public int? HasDisabilityId { get; set; }
        public SystemCodeDetail HasDisability { get; set; }
        [DisplayName("Does member have a Chronic Illness?")] 
        public int? HasChronicIllnessId { get; set; }
        public SystemCodeDetail HasChronicIllness { get; set; }

        [DisplayName("Is member covered by health insurance?")]
        public int? HasHealthInsuranceId { get; set; }

        public SystemCodeDetail HasHealthInsurance { get; set; }

        [DisplayName("Has member worked in last 7 day or had a job to which one could return to?")]
        public int? HasWorkedInMonthId { get; set; }

        public SystemCodeDetail HasWorkedInMonth { get; set; }

        [DisplayName("n this main job, which of the following types of employment did [MEMBER] have? ")]
        public int? MonthMainActivityId { get; set; }

        public SystemCodeDetail MonthMainActivity { get; set; }

        [DisplayName("In what sector did member work during last 7 days in the main activity? ")]
        public int? SectorId { get; set; }

        [DisplayName("Please specify the Other service activities")]
        public string SectorOther { get; set; }

        public SystemCodeDetail Sector { get; set; }

        [DisplayName("If hasn't worked in last 7 days, has member been able, willing, and looking for a job or business opportunity in last 30 days? ")]
        public int? IsJobSearchingId { get; set; }

        public SystemCodeDetail IsJobSearching { get; set; }


        [DisplayName("Please indicate the type of Agriculture Activity (select all that apply)")]
        public int[] AgricultureActivityIds  { get; set; }


        [DisplayName("What was main activity in last 6 months?")]
        public int? YearMainActivityId { get; set; }

        [DisplayName("Section 3: Education")]
        public string Section3 { get; set; }


        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }

        [DisplayName("Section 4: Health, Nutrition and Disability")]
        public string Section4 { get; set; }

        [DisplayName("FOR CHILDREN UNDER 5")]
        public string ForChildrenUnder5 { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5")]
        public string Section4Intro2 { get; set; }

        [DisplayName("(For all Members)")]
        public string Section3Intro { get; set; }

        [DisplayName("FOR CHILDREN UNDER 5 AND PREGNANT WOMEN")]
        public string ForChildrenUnder5AndPregnantWomen { get; set; }

        [DisplayName("FOR PREGNANT/LACTATING WOMEN")]
        public string ForPregnantLactatingWomen { get; set; }

        [DisplayName("FOR ALL MEMBERS")]
        public string ForAllMembers { get; set; }

        public string MemberUniqueId { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }
        public string RelationshipOther { get; set; }
        public string IdentificationPhoto { get; set; }

        public string RefId { get; set; }

        public string CRFVersion { get; set; }

        public string Phase { get; set; }

        public int? MemberConsentId { get; set; }

        public SystemCodeDetail MemberConsent { get; set; }

        public int? MemberConsentReasonId { get; set; }

        public SystemCodeDetail MemberConsentReason { get; set; }

        public string ApplicantConsentOther { get; set; }

        public int? NominatedAsAlternateHHHeadId { get; set; }

        public SystemCodeDetail NominatedAsAlternateHHHead { get; set; }

        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }

        public int? DisabilityTypeId { get; set; }

        public SystemCodeDetail DisabilityType { get; set; }
    }


    public class ThirdPartyHouseholdMemberViewModel
    {
        public ThirdPartyHouseholdMember HouseholdMember { get; set; }
        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }
        [DisplayName("Mother Second Name")]
        public string MotherMiddleName { get; set; }
        [DisplayName("Mother Third Name")]
        public string MotherLastName { get; set; }
        [DisplayName("Mother Fourth Name")]
        public string MotherOtherNames { get; set; }
        public bool IsApplicant { get; set; }
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public int? HouseholdId { get; set; }

        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }

        [DisplayName("National IDs")]
        public string IdentityNumber { get; set; }

        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Unique ID Type")]
        public string OtherIdentityNumber { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Second Name")]
        public string MiddleName { get; set; }

        [DisplayName("Third Name")]
        public string LastName { get; set; }

        [DisplayName("Age in Years")]
        public int? Age { get; set; }

        [DisplayName("Fourth Name")]
        public string OtherNames { get; set; }

        [DisplayName("Member Name")] public string MemberFullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }


        [DisplayName("Do you know your exact date of birth")]
        public int? KnowsDOBId { get; set; }
        public SystemCodeDetail KnowsDOB { get; set; }

        [DisplayName("Age in Years")]
        public int? AgeInYears { get; set; }
        [DisplayName("Age in Months")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Do you know your exact month of birth")]
        public int? KnowsMonthOfBirthId { get; set; }
        public SystemCodeDetail KnowsMonthOfBirth { get; set; }

        [DisplayName("Month of Birth")]
        public int? MonthOfBirthId { get; set; }
        public SystemCodeDetail MonthOfBirth { get; set; }

        [DisplayName("Relationship to head of HH")]
        public int? RelationshipId { get; set; }

        public SystemCodeDetail Relationship { get; set; }

        [DisplayName("Mother resides in HH?")] public int? IsMotherResidentId { get; set; }
        public SystemCodeDetail IsMotherResident { get; set; }
        [DisplayName("Mother Serial Number")]
        public string MotherSerialNumber { get; set; }

        [DisplayName("Mother")]
        public int? MotherId { get; set; }


        [DisplayName("Father resides in HH?")]
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }
        [DisplayName("Father Serial Number")]
        public string FatherSerialNumber { get; set; }

        [DisplayName("Father")]
        public int? FatherId { get; set; }

        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }
        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Is the member pregnant?")]
        public int? IsPregnantId { get; set; }
        public SystemCodeDetail IsPregnant { get; set; }

        [DisplayName("Is the member lactating?")]
        public int? IsLactatingId { get; set; }
        public SystemCodeDetail IsLactating { get; set; }

        [DisplayName("Please indicate the type of Agriculture Activity")]
        public string AgricultureTypes { get; set; }

        [DisplayName("Can read any language")] public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Can you write in any language")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Is currently attending school")]
        public int? IsAttendingSchoolId { get; set; }

        public SystemCodeDetail IsAttendingSchool { get; set; }

        [DisplayName("If attending, what level is attending")]
        public int? CurrentSchoolLevelId { get; set; }

        public SystemCodeDetail CurrentSchoolLevel { get; set; }

        [DisplayName("If not currently attending school, has ever attended school?")]
        public int? HasAttendedSchoolId { get; set; }

        public SystemCodeDetail HasAttendedSchool { get; set; }

        [DisplayName("If ever attended, what was the highest level completed?")]
        public int? HighestSchoolLevelId { get; set; }

        public SystemCodeDetail HighestSchoolLevel { get; set; }

        [DisplayName("Is [Member] suffering from malnutrition?")]
        public int? IsMalnutritionedId { get; set; }

        public SystemCodeDetail IsMalnutritioned { get; set; }

        [DisplayName("Has received treatment in the last year?")]
        public int? HasReceivedTreatmentId { get; set; }

        public SystemCodeDetail HasReceivedTreatment { get; set; }

        [DisplayName("Has ever received vaccination?")]
        public int? HasReceivedVaccineId { get; set; }

        public SystemCodeDetail HasReceivedVaccine { get; set; }

        [DisplayName(
            "Have you received any pre-natal care, supplements, or treatment during your current pregnancy (latest pregnancy for lactating women)?")]
        public int? HasReceivedPreNatalCareId { get; set; }

        public SystemCodeDetail HasReceivedPreNatalCare { get; set; }
        [DisplayName("Has a disability?")] public int? HasDisabilityId { get; set; }
        public SystemCodeDetail HasDisability { get; set; }
        [DisplayName("Has Chronic Illness?")] public int? HasChronicIllnessId { get; set; }
        public SystemCodeDetail HasChronicIllness { get; set; }

        [DisplayName("Is covered by health insurance?")]
        public int? HasHealthInsuranceId { get; set; }

        public SystemCodeDetail HasHealthInsurance { get; set; }

        [DisplayName("Has member worked for in last 7 days?")]
        public int? HasWorkedInMonthId { get; set; }

        public SystemCodeDetail HasWorkedInMonth { get; set; }

        [DisplayName("What was main activity in last 7 days ? ")]
        public int? MonthMainActivityId { get; set; }

        public SystemCodeDetail MonthMainActivity { get; set; }

        [DisplayName("In what sector did member work during last 7 days? ")]
        public int? SectorId { get; set; }

        [DisplayName("Other Sector")]
        public string SectorOther { get; set; }

        public SystemCodeDetail Sector { get; set; }

        [DisplayName("If hasn't worked in last 7 days, has member been able, willing, and looking for a job or business opportunity in last 30 days? ")]
        public int? IsJobSearchingId { get; set; }

        public SystemCodeDetail IsJobSearching { get; set; }


        [DisplayName("Please indicate the type of Agriculture Activity (select all that apply)")]
        public int[] AgricultureActivityIds { get; set; }


        [DisplayName("What was main activity in last 6 months?")]
        public int? YearMainActivityId { get; set; }

        [DisplayName("Section 3: Education")]
        public string Section3 { get; set; }


        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }

        [DisplayName("Section 4: Health, Nutrition and Disability")]
        public string Section4 { get; set; }

        [DisplayName("FOR CHILDREN UNDER 5")]
        public string ForChildrenUnder5 { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5")]
        public string Section4Intro2 { get; set; }

        [DisplayName("(For all Members)")]
        public string Section3Intro { get; set; }

        [DisplayName("FOR CHILDREN UNDER 5 AND PREGNANT WOMEN")]
        public string ForChildrenUnder5AndPregnantWomen { get; set; }

        [DisplayName("FOR PREGNANT/LACTATING WOMEN")]
        public string ForPregnantLactatingWomen { get; set; }

        [DisplayName("FOR ALL MEMBERS")]
        public string ForAllMembers { get; set; }

        public string MemberUniqueId { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }
        public string RelationshipOther { get; set; }
        public string IdentificationPhoto { get; set; }

        public string RefId { get; set; }

        public string CRFVersion { get; set; }

        public string Phase { get; set; }

        public int? MemberConsentId { get; set; }

        public SystemCodeDetail MemberConsent { get; set; }

        public int? MemberConsentReasonId { get; set; }

        public SystemCodeDetail MemberConsentReason { get; set; }

        public string ApplicantConsentOther { get; set; }

        public int? NominatedAsAlternateHHHeadId { get; set; }

        public SystemCodeDetail NominatedAsAlternateHHHead { get; set; }

        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }

        public int? DisabilityTypeId { get; set; }

        public SystemCodeDetail DisabilityType { get; set; }
    }

    public class MemberListViewModel
    {
        [DisplayName("The head of household gives consent for their data to be shared with the sate and other non-state social protection initiatives?")]
        public bool SurveyConsentedId { get; set; }
        public HouseholdMember Member { get; set; }
        public int HouseHoldId { get; set; }

        public int? MembersCount { get; set; }
        public int CurrentMembers { get; set; }

        [DisplayName("Hand Type")]
        public int? HandType { get; set; }


        [DisplayName("Finger Type")]
        public int FingerTye { get; set; }


        public IEnumerable<HouseholdMember> Members { get; set; }
        public ICollection<HouseholdMemberFingerPrint> HouseholdMemberFingerPrints { get; set; }
    }

    public class ThirdPartyMemberListViewModel
    {
        [DisplayName("The head of household gives consent for their data to be shared with the sate and other non-state social protection initiatives?")]
        public bool SurveyConsentedId { get; set; }
        public ThirdPartyHouseholdMember Member { get; set; }
        public int HouseHoldId { get; set; }

        public int? MembersCount { get; set; }
        public int CurrentMembers { get; set; }

        [DisplayName("Hand Type")]
        public int? HandType { get; set; }

        [DisplayName("Finger Type")]
        public int FingerTye { get; set; }

        public IEnumerable<ThirdPartyHouseholdMember> Members { get; set; }
        public ICollection<ThirdPartyMemberFingerPrint> MemberFingerPrints { get; set; }
    }
}