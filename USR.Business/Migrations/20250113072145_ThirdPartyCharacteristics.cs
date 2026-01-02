using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyCharacteristics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_Districts_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_Districts_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_States_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_States_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ToiletId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThirdPartyHouseholdCharacteristic",
                table: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.RenameTable(
                name: "ThirdPartyHouseholdCharacteristic",
                newName: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_YearsDisplacedId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_WaterSourceTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_WaterSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_WallTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_UnitOfMeasureId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ToiletId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ToiletId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_RoofMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ReturneeStateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ReturneeFromId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ReturneeDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ReturneeCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_RefugeeCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_OriginStateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_OriginDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_MainIncomeSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_LightingSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_LandOwnershipId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsToiletFacilitySharedOtherId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsRefugeeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsNonIdpLivingAroundCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsNomadHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsLivingInIdpCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsIdpHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IsHouseholdReturneeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_IdpCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HouseTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HouseOwnershipId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HouseHoldRaiseLivestockId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HasRealEstateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HasNonAgriculturalLandId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_HasLandAccessId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_FloorMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_EnergySourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ElectricitySourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_ChangeLivingArrangementId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "IX_ThirdPartyHouseholdCharacteristics_AnyMemberFishId");

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationEndTime",
                table: "Households",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationStartTime",
                table: "Households",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThirdPartyHouseholdCharacteristics",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HouseholdId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_Districts_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "OriginDistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_Districts_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReturneeDistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_States_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "OriginStateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_States_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReturneeStateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "AnyMemberFishId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ChangeLivingArrangementId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "DrySeasonWaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "DrySeasonWaterSourceTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ElectricitySourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "EnergySourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "FloorMaterialId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HasLandAccessId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HasNonAgriculturalLandId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HasRealEstateId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HouseHoldRaiseLivestockId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HouseOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HouseTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IdpCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsHouseholdReturneeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsIdpHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsLivingInIdpCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsNomadHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsNonIdpLivingAroundCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsRefugeeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "IsToiletFacilitySharedOtherId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "LandOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "LightingSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "MainIncomeSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "NonAgriculturalLandUnitOfMeasureId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "RefugeeCountryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReturneeCountryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReturneeFromId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "RoofMaterialId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ToiletId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ToiletId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "UnitOfMeasureId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "WallTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "WaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "WaterSourceTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "YearsDisplacedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "HouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_Districts_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_Districts_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_States_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_States_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ToiletId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThirdPartyHouseholdCharacteristics",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "RegistrationEndTime",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "RegistrationStartTime",
                table: "Households");

            migrationBuilder.RenameTable(
                name: "ThirdPartyHouseholdCharacteristics",
                newName: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_YearsDisplacedId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_WallTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_UnitOfMeasureId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ToiletId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ToiletId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_RoofMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ReturneeStateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ReturneeFromId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ReturneeDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ReturneeCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_RefugeeCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_OriginStateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_OriginDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_MainIncomeSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_LightingSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_LandOwnershipId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsToiletFacilitySharedOtherId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsRefugeeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsNonIdpLivingAroundCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsNomadHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsLivingInIdpCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsIdpHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IsHouseholdReturneeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_IdpCampId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HouseTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HouseOwnershipId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HouseHoldRaiseLivestockId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HasRealEstateId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HasNonAgriculturalLandId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_HasLandAccessId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_FloorMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_EnergySourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ElectricitySourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceTimeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_ChangeLivingArrangementId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristic",
                newName: "IX_ThirdPartyHouseholdCharacteristic_AnyMemberFishId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThirdPartyHouseholdCharacteristic",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseholdId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_Districts_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "OriginDistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_Districts_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeDistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_States_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "OriginStateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_States_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeStateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "AnyMemberFishId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ChangeLivingArrangementId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "DrySeasonWaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "DrySeasonWaterSourceTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ElectricitySourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "EnergySourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "FloorMaterialId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasLandAccessId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasNonAgriculturalLandId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasRealEstateId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseHoldRaiseLivestockId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IdpCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsHouseholdReturneeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsIdpHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsLivingInIdpCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsNomadHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsNonIdpLivingAroundCampId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsRefugeeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsToiletFacilitySharedOtherId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "LandOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "LightingSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "MainIncomeSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "NonAgriculturalLandUnitOfMeasureId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "RefugeeCountryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeCountryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeFromId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "RoofMaterialId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ToiletId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ToiletId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "UnitOfMeasureId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WallTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WaterSourceTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "YearsDisplacedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristic_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
