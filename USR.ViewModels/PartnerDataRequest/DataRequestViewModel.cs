using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Migrations;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.PartnerDataRequest
{
    public class DataRequestViewModel
    {
        public int? Id { get; set; }

        [DisplayName("State Name")]
        public int? StateId { get; set; }

        [DisplayName("Region Name")]
        public int? RegionId { get; set; }

        [DisplayName("District Name")]
        public int? DistrictId { get; set; }

        [DisplayName("Village Name")]
        public int? CommunityId { get; set; }


        [DisplayName("Household usually reside in community?")]
        public int? ResidesInCommunityId { get; set; }

        [DisplayName("How long has the household been a resident in ?")]
        public int? ResidesCommunityDurationId { get; set; }

        [DisplayName("Household Head Gender")]
        public int? HeadGender { get; set; }

        [DisplayName("Is the member pregnant?")]
        public int? IsPregnantId { get; set; }

        [DisplayName("Is the member Lactating")]
        public int? IsLactatingId { get; set; }

        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }

        public int? ToiletFacilitySharedBy { get; set; }

        public string[] SelectedColumns { get; set; }


        [DisplayName("Alternate Phone Number")]
        public string AlternatePhoneNumber { get; set; }

        [DisplayName("Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Member Relationship to head of HH")]
        public int? RelationshipId { get; set; }

        [DisplayName("Relationship of the Applicant to the Household")]
        public int? ApplicantRelationshipId { get; set; }

        [DisplayName("Is Applicant a Member of the Household?")]
        public int? IsApplicantHouseholdMemberId { get; set; }

        [DisplayName("Is the applicant the household head?")]
        public int? ApplicantHouseholdHeadId { get; set; }

        [DisplayName("Mother resides in HH?")]

        public int? IsMotherResidentId { get; set; }

        public SystemCodeDetail IsMotherResident { get; set; }

        [DisplayName("Father resides in HH?")]
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }

        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }

        [DisplayName("Welfare Score")]
        public double? WelfareScore { get; set; }

        [DisplayName("Welfare Score 2")]
        public double? WelfareScore2 { get; set; }

        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Can you write in any language")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Can read any language")]
        public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Has member worked for in last 7 days?")]
        public int? HasWorkedInMonthId { get; set; }

        [DisplayName("What was main activity in last 7 days ? ")]
        public int? MonthMainActivityId { get; set; }

        [DisplayName("In what sector did member work during last 7 days? ")]
        public int? SectorId { get; set; }

        [DisplayName("Please indicate the type of agricultural activity in [member’s] main job")]
        public int? AgriculturalActivityTypeId { get; set; }

        [DisplayName("if member worked in own or household farming, forestry, fishing, livestock")]
        public int? WorkedInOwnHouseholdFarmingId { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]
        public int? IsLivingInIdpCampId { get; set; }

        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int? IsNonIdpLivingAroundCampId { get; set; }

        [DisplayName("Is household a returnee?")]
        public int? IsHouseholdReturneeId { get; set; }


        [DisplayName("Household is a returnee from?")]
        public int? HouseholdReturneeFromId { get; set; }


        [DisplayName("Household is a returnee from state?")]
        public int? HouseholdReturneeStateId { get; set; }


        [DisplayName("Household is a returnee from district?")]
        public int? HouseholdReturneeDistrictId { get; set; }

        [DisplayName("Household is a returnee from country?")]
        public int? HouseholdReturneeCountryId { get; set; }


        [DisplayName("Are there any times during the year, when ALL members of your household move to another living arrangement at the same time?")]
        public int? ChangeLivingArrangementId { get; set; }

        [DisplayName("Does the household or any member of household engage in fishing?")]
        public int? AnyMemberFishId { get; set; }
        

        [DisplayName("Households shareing same toilet facility? ")]
        public int? IsToiletFacilitySharedOtherId { get; set; }

        [DisplayName("Number of Rooms in the Household?")]
        public int? NumberOfRooms { get; set; }

        [DisplayName("Upload Partner Dataset Document")]
        public string? Document { get; set; }

        [DisplayName("Approval Remarks")]
        public string ApprovalRemarks { get; set; }

        public int? DurableGoodId { get; set; }

        public int? TypeOfDurableGood { get; set; }

        public int? HasDisabilityId { get; set; }

        public int? HasChronicIllnessId { get; set; }

        public int? HasReceivedVaccineId { get; set; }

        public int? HasHealthInsuranceId { get; set; }

        public int? IsMalnutritionedId { get; set; }

        public int? IsAttendingSchoolId { get; set; }

        public int? CurrentSchoolLevelId { get; set; }

        public int? MonthsAway { get; set; }

        public int? IsJobSearchingId { get; set; }

        public int? HouseTypeId { get; set; }

        public int? HouseOwnershipId { get; set; }

        public int? IsIdpHouseholdId { get; set; }

        public int? WaterSourceId { get; set; }

        public int? WaterSourceTimeId { get; set; }

        public int? ElectricitySourceId { get; set; }

        public int? EnergySourceId { get; set; }

        public int? LightingSourceId { get; set; }


        public int? HasToiletFacilityId { get; set; }

        public int? ToiletId { get; set; }

        public int? HasLandAccessId { get; set; }

        public int? HasPatoralLandAccessId { get; set; }

        public int? HasNonPatoralLandAccessId { get; set; }

        public int? HouseHoldHasDurableGoods { get; set; }

        public int? DurableGoods { get; set; }

        public int? TotalDurableGoods { get; set; }

        public int? LivestockOrPoultry { get; set; }

        public int? TotalLiveStock { get; set; }

        [DisplayName("Maximum Household Member Age")]
        public int? Age { get; set; }

        [DisplayName("Source oF Income")]
        public int? SourceOfIncomeId { get; set; }

        public int? HasLivestockId { get; set; }

        public int? LivestockId { get; set; }

        [DisplayName("Data Format")]
        public int DataFormatId { get; set; }

        [DisplayName("Type of Data")]
        public int DataTypeId { get; set; }

        public SystemCodeDetail DataType { get; set; }

        [DisplayName("Remarks")]
        public string Remarks { get; set; }

        [DisplayName("State")]
        public string StateName { get; set; }

        [DisplayName("Region")]
        public string RegionName { get; set; }

        [DisplayName("District ")]
        public string DistrictName { get; set; }


        [DisplayName("NationalId No")]
        public string NationalIdNo { get; set; }


        [DisplayName("Member First Name")]
        public string FirstName { get; set; }


        [DisplayName("Member Middle Name")]
        public string MiddleName { get; set; }


        [DisplayName("Member Last Name")]
        public string LastName { get; set; }


        [DisplayName("Member Fourth Name")]
        public string FourthName { get; set; }


        [DisplayName("Member Sex")]
        public string Gender { get; set; }


        [DisplayName("Relationship to HHHead")]
        public string RelationshiptoHHHead { get; set; }

        public string MotherResidesinHousehold { get; set; }

        public string FatherResidesinHousehold { get; set; }

        public int? PrimarySchoolNearbyId { get; set; }

        public int? ClinicFrequencyId { get; set; }

        public int? QuranicSchoolNearById { get; set; }

        public int? HealthFacilityTravelTimeId { get; set; }

        public int? HealthFacilityDistance { get; set; }

        [DisplayName("Target Households ")]
        public int? TargetHouseholds { get; set; }

        [DisplayName("SRN ")]
        public string SerialNumber { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }
        public SystemCodeDetail Status { get; set; }
        public Partner Partner { get; set; }
        [DisplayName("State Name ")]
        public string[] StateIds { get; set; }

        [DisplayName("Region Name ")]
        public string[] RegionIds { get; set; }

        [DisplayName("District Name")]
        public string[] DistrictIds { get; set; }

        [DisplayName("Community Name ")]
        public string[] CommunityIds { get; set; }

        [DisplayName("Data Urgency")]
        public int? DataUrgencyId { get; set; }

        [DisplayName("Welfare Score Expression (Optional)")]
        public int? WelfareScoreExpressionId { get; set; }

        [DisplayName("Programme Recipient Type")]
        public string ProgrammeRecipientType { get; set; }

        [DisplayName("Exclude Previously Shared Households")]
        public int? ExludePreviousHouseholdsId { get; set; }
        public SystemCodeDetail ExludePreviousHouseholds { get; set; }

        [DisplayName("ScopeId")]
        public int? ScopeId { get; set; }


        [DisplayName("CRF Form Format Type")]
        public int? CRFFormatTypeId { get; set; }

        public int? NoOfHouseholdMembers { get; set; }
        public string MemberSerialNumber { get; set; }

        public int? MemberConsentBiometricId { get; set; }

        public int? BiometricConsentReasonsId { get; set; }

        public int? MemberNominatedasAlternateHHHeadId { get; set; }


        [DisplayName("Mother First Name")]
        public string MotherFirstName { get; set; }


        [DisplayName("Mother Middle Name")]
        public string MotherMiddleName { get; set; }


        [DisplayName("Mother Third Name")]
        public string MotherThirdName { get; set; }


        [DisplayName("Mother Fourth Name")]
        public string MotherFourthName { get; set; }

        [DisplayName("Mother Serial Number")]
        public string MotherSerialNumber { get; set; }


        [DisplayName("Father Serial Number")]
        public string FatherSerialNumber { get; set; }

        public int? KnowsDateOfBirthId { get; set; }

        public int? AgeInYears { get; set; }

        public int? AgeInMonths { get; set; }

        public int? MonthOfBirthId { get; set; }

        public int? HasAlternatePhoneId { get; set; }

        public int? WhoOwnsAlternatePhoneId { get; set; }
        public SystemCodeDetail CRFFormatType { get; set; }

        public SystemCodeDetail WelfareScoreExpression { get; set; }

        public DataRequest DataRequest { get; set; }


        [DisplayName("Has ever attended school ?")]
        public int? HasEverAttendedSchoolId { get; set; }

        public SystemCodeDetail HasEverAttendedSchool { get; set; }


        [DisplayName("Highest Education level completed?")]
        public int? HighestSchoollevelId { get; set; }

        public SystemCodeDetail HighestSchoollevel { get; set; }

        public int? LostChildrenUnder5YearsId { get; set; }

        public SystemCodeDetail LostChildrenUnder5Years { get; set; }

        public int? NumberOfChildrenDied { get; set; }

        public int? WomanDiedDuringBirthId { get; set; }

        public SystemCodeDetail WomanDiedDuringBirth { get; set; }
        [DisplayName("No of Women Died")]

        public int? NumberOfWomenDied { get; set; }


        public SystemCodeDetail AgriculturalActivityType { get; set; }

        public int? DisabilityTypeId { get; set; }

        public SystemCodeDetail WorkedInOwnHouseholdFarming { get; set; }

        [DisplayName("How many years ago was your household displaced? Select One?")]
        public int? YearsDisplacedId { get; set; }

        public SystemCodeDetail YearsDisplaced { get; set; }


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
        public SystemCodeDetail ReturneeFrom { get; set; }

        [DisplayName("Which state did you return from? ")]
        public int? ReturneeStateId { get; set; }
        public State ReturneeState { get; set; }

        [DisplayName("Which district did you return from? ")]
        public int? ReturneeDistrictId { get; set; }
        public District ReturneeDistrict { get; set; }

        [DisplayName("Which country did you return from? ")]
        public int? ReturneeCountryId { get; set; }


        [DisplayName("Is the Household a refugee")]
        public int? IsRefugeeId { get; set; }
        public SystemCodeDetail IsRefugee { get; set; }


        [DisplayName("What is your country of origin? ")]
        public int? RefugeeCountryId { get; set; }
        public SystemCodeDetail RefugeeCountry { get; set; }


        [DisplayName("What type of material is the ROOF of your house made of?")]
        public int? RoofMaterialId { get; set; }
        public string RoofOther { get; set; }
        public SystemCodeDetail RoofMaterial { get; set; }

        [DisplayName("What type of material is the FLOOR of your house made of")]
        public int? FloorMaterialId { get; set; }
        public string FloorOther { get; set; }
        public SystemCodeDetail FloorMaterial { get; set; }

        [DisplayName("Do you or your household members own any non-agricultural land?")]
        public int? HasNonAgriculturalLandId { get; set; }
        public SystemCodeDetail HasNonAgriculturalLand { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public decimal? AgriculturalLandTotalPlotsArea { get; set; }
        [DisplayName("Unit of Measure")]
        public int? AgriculturalLandUnitOfMeasureId { get; set; }

        [DisplayName("What is the area of the plot? If more than one plot, then indicate the total area of all plots")]
        public int? NonAgriculturalLandTotalPlotsArea { get; set; }

        [DisplayName("Unit of Measure")]
        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        [DisplayName("Does your household own any other real estate")]
        public int? HasRealEstateId { get; set; }
        public SystemCodeDetail HasRealEstate { get; set; }

        [Display(Name = "Does your household raise any livestock?")]
        public int? HouseHoldRaiseLivestockId { get; set; }
        public SystemCodeDetail HouseHoldRaiseLivestock { get; set; }


        [DisplayName("What is the main source of income of this household?")]
        public int? MainIncomeSourceId { get; set; }
        public SystemCodeDetail MainIncomeSource { get; set; }


        [DisplayName("In the dry season, is your household's main source of drinking water the same as your main source in the rainy season?")]
        public int? DrySeasonSameAsRainySeasonWaterSourceId { get; set; }
        public SystemCodeDetail DrySeasonSameAsRainySeasonWaterSource { get; set; }
        [DisplayName("Household's main source of drinking water in dry season")]
        public int? DrySeasonWaterSourceId { get; set; }

        public SystemCodeDetail DrySeasonWaterSource { get; set; }


        [DisplayName("How long does it take to walk (one way) to the main source of drinking water from this dwelling during dry season?")]
        public int? DrySeasonWaterSourceTimeId { get; set; }

        public SystemCodeDetail DrySeasonWaterSourceTime { get; set; }

        [DisplayName("What type of material are the WALLS of your house made of?")]
        public int? WallTypeId { get; set; }
        public SystemCodeDetail WallType { get; set; }


        [DisplayName("How long does it take to walk to the nearest primary school (non-Qur’anic) from your place of residence?")]

        public int? PrimarySchoolWalkingTimeId { get; set; }

        public SystemCodeDetail PrimarySchoolWalkingTime { get; set; }

        public List<DataRequestField> DataRequestFields { get; set; }
        public ICollection<GeoViewCommunity> DataRequestGeolocations { get; set; }

        public CrfSectionVm[] CrfSections { get; set; }
    }

    public class DataRequestQueryViewModel
    {
        public string PinFL { get; set; }
        public string PassportNo { get; set; }
        public string PassportSeriesId { get; set; }
        public string FirstName { get; set; }
        public string SurName { get; set; }
        public string Patronymic { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime? DateOfBirth { get; set; }
        public string RegionId { get; set; }
        public string DistrictId { get; set; }
        public string LocalityId { get; set; }
        public string pHouse { get; set; }
        public string pFlat { get; set; }
        public string pStreet { get; set; }
        public string ProgrammeId { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime ApplicationDate { get; set; }
        public string StatusId { get; set; }
        public string ApplicationId { get; set; }

    }


    public class DataRequestJsonViewModel
    {
        public int PartnerId { get; set; }
        public int DataFormatId { get; set; }
        public int DataTypeId { get; set; }
        public string Remarks { get; set; }
        public int StatusId { get; set; }
        public int? TargetHouseholds { get; set; }
        public int HouseholdsQueryResults { get; set; }
        public string CreatedById { get; set; }
        public DateTime CreatedOn { get; set; }
        public string[] SelectedColumns { get; set; }
        public int? DataUrgencyId { get; set; }
        public int? WelfareScoreExpressionId { get; set; }
        public double? WelfareScore2 { get; set; }
        public double? WelfareScore { get; set; }
        public int? ExludePreviousHouseholdsId { get; set; }
        public int? CRFFormatTypeId { get; set; }
        public List<DataRequestDetail> DataRequestDetails { get; set; }
    }
    public class DataRequestQueryParamsVm
    {
        public string SelectedColumns { get; set; }
        public string FilterParameters { get; set; }
        public IPagedList<DataRequestQueryViewModel> DataRequestQueryViewModel { get; set; }
    }
    public class DataSharingMatrixVm : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Partner Type")]
        public int PartnerTypeId { get; set; }

        public SystemCodeDetail PartnerType { get; set; }


        [DisplayName("Data Request Type")]
        public int DataRequestTypeId { get; set; }

        public SystemCodeDetail DataRequestType { get; set; }

        [DisplayName("Data Request Format")]
        public int DataRequestFormatId { get; set; }

        public SystemCodeDetail DataRequestFormat { get; set; }


        [DisplayName("Data Request Format")]
        public List<int> DataFormatIds { get; set; }
    }

    public class CrfFieldDisplayVm
    {
        public string Label { get; set; }
        public string FieldName { get; set; }
    }

    public class CrfSectionVm
    {
        public string SectionName { get; set; }
        public CrfFieldDisplayVm[] CrfFields { get; set; }
    }

}