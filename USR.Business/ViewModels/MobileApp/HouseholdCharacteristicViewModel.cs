using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using USR.Business.Models;

namespace USR.ViewModels.MobileApp
{
    public class HouseholdCharacteristicViewModel
    {
        public int HouseholdId { get; set; }

        public Household Household { get; set; }

        public int HouseTypeId { get; set; }

        public string HouseTypeOther { get; set; }


        public int HouseOwnershipId { get; set; }


        public string HouseOwnershipOther { get; set; }

        public int? IsIdpHouseholdId { get; set; }


        public int? IsLivingInIdpCampId { get; set; }


        public int? IsHouseholdReturneeId { get; set; }


        public int WaterSourceId { get; set; }

        public string WaterSourceOther { get; set; }


        public int ElectricitySourceId { get; set; }

        public string ElectricitySourceOther { get; set; }


        public int EnergySourceId { get; set; }

        public string EnergySourceOther { get; set; }


        public int HasToiletFacilityId { get; set; }

        public string HasToiletFacilityOther { get; set; }


        public int? ToiletId { get; set; }

        public string ToiletOther { get; set; }


        public int NumberOfRooms { get; set; }


        public int HasLandAccessId { get; set; }

        public int? TotalPlotsArea { get; set; }

        public int? LandOwnershipId { get; set; }

        public string LandOwnershipOther { get; set; }


        public int? HasNonAgriculturalLandId { get; set; }


        public int? NonAgriculturalLandTotalPlotsArea { get; set; }

        public int? NonAgriculturalLandUnitOfMeasureId { get; set; }


        public int? HasRealEstateId { get; set; }

        public int? UnitOfMeasureId { get; set; }


        public int? IsNonIdpLivingAroundCampId { get; set; }


        public int? ChangeLivingArrangementId { get; set; }


        public int? IsToiletFacilitySharedOtherId { get; set; }


        public int? ToiletFacilitySharedBy { get; set; }

        public int? RoofMaterialId { get; set; }

        public string RoofOther { get; set; }


        public int? FloorMaterialId { get; set; }

        public string FloorOther { get; set; }


        public int? HeadOnLivestockMonthsAway { get; set; }

        public int? AnyMemberFishId { get; set; }


        public int? HouseHoldRaiseLivestockId { get; set; }


        public int? IsNomadHouseholdId { get; set; }

        public int? OriginStateId { get; set; }

        public int? OriginDistrictId { get; set; }

        public int? IdpCampId { get; set; }


        public int? ReturneeFromId { get; set; }


        public int? ReturneeStateId { get; set; }

        public int? ReturneeDistrictId { get; set; }


        public int? ReturneeCountryId { get; set; }


        public string OtherReturneeCountry { get; set; }

        public int? IsRefugeeId { get; set; }


        public int? RefugeeCountryId { get; set; }


        public string OtherRefugeeCountry { get; set; }

        public int? WaterSourceTimeId { get; set; }


        public int? MainIncomeSourceId { get; set; }


        public string OtherIncomeSources { get; set; }

    }
}