using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdCharacteristics
    {
        [PrimaryKey, Unique]
        public int HouseholdId { get; set; }

        [Ignore]
        public HouseholdEnrolment Household { get; set; }

        public int HouseTypeId { get; set; }

        public string HouseTypeOther { get; set; }

        [Ignore]
        public SystemCodeDetail HouseType { get; set; }

        public int? HouseOwnershipId { get; set; }

        [Ignore]
        public SystemCodeDetail HouseOwnership { get; set; }


        public int? ReceivesHumanitarianAidId { get; set; }

        [Ignore]
        public SystemCodeDetail ReceivesHumanitarianAid { get; set; }


        public int? PurchasesUsingMobilePhoneNumberId { get; set; }

        [Ignore]
        public SystemCodeDetail PurchasesUsingMobilePhoneNumber { get; set; }

        public string PurchasesPhoneNumber { get; set; }


        public string DigitalPaymentsPhoneNumber { get; set; }

        public string HouseOwnershipOther { get; set; }

        public int? IsIdpHouseholdId { get; set; }

        [Ignore]
        public SystemCodeDetail IsIdpHousehold { get; set; }

        public int? IsLivingInIdpCampId { get; set; }

        [Ignore]
        public SystemCodeDetail IsLivingInIdpCamp { get; set; }

        public int? IsHouseholdReturneeId { get; set; }

        [Ignore]
        public SystemCodeDetail IsHouseholdReturnee { get; set; }

        public int WaterSourceId { get; set; }

        public string WaterSourceOther { get; set; }

        [Ignore]
        public SystemCodeDetail WaterSource { get; set; }

        public int ElectricitySourceId { get; set; }

        public string ElectricitySourceOther { get; set; }

        [Ignore]
        public SystemCodeDetail ElectricitySource { get; set; }

        public int EnergySourceId { get; set; }

        public string EnergySourceOther { get; set; }

        [Ignore]
        public SystemCodeDetail EnergySource { get; set; }


        [Ignore]
        public SystemCodeDetail LightingSource { get; set; }

        public int? LightingSourceId { get; set; }

        public string LightingSourceOther { get; set; }

        public string HasToiletFacilityOther { get; set; }

        [Ignore]
        public SystemCodeDetail HasToiletFacility { get; set; }

        public int? ToiletId { get; set; }

        public string ToiletOther { get; set; }

        [Ignore]
        public SystemCodeDetail Toilet { get; set; }

        public int NumberOfRooms { get; set; }

        [Ignore]
        public SystemCodeDetail HasLandAccess { get; set; }

        public int HasLandAccessId { get; set; }

        public decimal? NumberOfPlots { get; set; }

        public decimal? TotalPlotsArea { get; set; }

        public int? LandOwnershipId { get; set; }

        public int? HasAccessPastoralLandId { get; set; }

        [Ignore]
        public SystemCodeDetail HasAccessPastoralLand { get; set; }

        public string LandOwnershipOther { get; set; }

        [Ignore]
        public SystemCodeDetail LandOwnership { get; set; }

        public int? HasNonAgriculturalLandId { get; set; }

        [Ignore]
        public SystemCodeDetail HasNonAgriculturalLand { get; set; }


        public decimal? NonAgriculturalLandTotalPlotsArea { get; set; }


        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }

        [Ignore]
        public SystemCodeDetail NonAgriculturalLandUnitOfMeasure { get; set; }

        public int? HasRealEstateId { get; set; }


        [Ignore]
        public SystemCodeDetail HasRealEstate { get; set; }


        public int? UnitOfMeasureId { get; set; }

        [Ignore]
        public SystemCodeDetail UnitOfMeasure { get; set; }

        public int? IsNonIdpLivingAroundCampId { get; set; }

        [Ignore]
        public SystemCodeDetail IsNonIdpLivingAroundCamp { get; set; }

        public int? ChangeLivingArrangementId { get; set; }

        [Ignore]
        public SystemCodeDetail ChangeLivingArrangement { get; set; }

        public int? IsToiletFacilitySharedOtherId  { get; set; }

        [Ignore]
        public SystemCodeDetail IsToiletFacilityShared { get; set; }

        public int? ToiletFacilitySharedBy { get; set; }

        public int? RoofMaterialId { get; set; }

        public string RoofOther { get; set; }

        [Ignore]
        public SystemCodeDetail RoofMaterial { get; set; }

        public int? FloorMaterialId { get; set; }

        public string FloorOther { get; set; }

        [Ignore]
        public SystemCodeDetail FloorMaterial { get; set; }

        public int? HeadOnLivestockMonthsAway { get; set; }

        public int? AnyMemberFishId { get; set; }

        public int? WallTypeId { get; set; }

        public string WallTypeOther { get; set; }

        [Ignore]
        public SystemCodeDetail WallType { get; set; }

        [Ignore]
        public SystemCodeDetail AnyMemberFish { get; set; }


        public int? HouseHoldRaiseLivestockId { get; set; }

        [Ignore]
        public SystemCodeDetail RaiseLivestock { get; set; }


        public int? IsNomadHouseholdId { get; set; }


        [Ignore]
        public SystemCodeDetail IsNomadHousehold { get; set; }

        public int? OriginStateId { get; set; }

        [Ignore]
        public State OriginState { get; set; }

        public int? OriginDistrictId { get; set; }

        [Ignore]
        public District OriginDistrict { get; set; }

        public int? OriginRegionId { get; set; }


        [Ignore]
        public Region OriginRegion { get; set; }

        public int? IdpCampId { get; set; }

        [Ignore]
        public SystemCodeDetail IdpCamp { get; set; }

        public int? ReturneeFromId { get; set; }


        [Ignore]
        public State ReturneeFrom { get; set; }

        public int? ReturneeStateId { get; set; }

        [Ignore]
        public State ReturneeState { get; set; }


        public int? ReturneeRegionId { get; set; }

        [Ignore]
        public Regions ReturneeRegion { get; set; }

        public int? ReturneeDistrictId { get; set; }

        [Ignore]
        public District ReturneeDistrict { get; set; }

        public int? ReturneeCountryId { get; set; }

        [Ignore]
        public District ReturneeCountry { get; set; }

        public string OtherReturneeCountry { get; set; }

        public int? IsRefugeeId { get; set; }

        [Ignore]
        public State IsRefugee { get; set; }

        public int? RefugeeCountryId { get; set; }

        [Ignore]
        public District RefugeeCountry { get; set; }

        public string OtherRefugeeCountry { get; set; }

        public int? WaterSourceTimeId { get; set; }

        [Ignore]
        public SystemCodeDetail WaterSourceTime { get; set; }

        public int? MainIncomeSourceId { get; set; }

        [Ignore]
        public SystemCodeDetail MainIncomeSource { get; set; }

        public string OtherIncomeSources { get; set; }

        public string DrySeasonWaterSourceOther { get; set; }

        public int? DrySeasonSameAsRainySeasonWaterSourceId { get; set; }

        [Ignore]
        public SystemCodeDetail DrySeasonSameAsRainySeasonWaterSource { get; set; }

        public int? DrySeasonWaterSourceId { get; set; }

        public int? DrySeasonWaterSourceTimeId { get; set; }


        [Ignore]
        public SystemCodeDetail DrySeasonWaterSourceTime { get; set; }


        [Ignore]
        public SystemCodeDetail DrySeasonWaterSource { get; set; }

        public int? YearsDisplaced { get; set; }
        public bool DisplacementProvided { get; set; }
        public bool HouseholdAssetsProvided { get; set; }
        public bool HouseholdHousingProvided { get; set; }
        public bool HouseholdIncomeProvided { get; set; }
        public string? IDPOther { get; set; }
    }
}
