using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationCharacteristics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationCharacteristics",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseOwnershipId = table.Column<int>(type: "int", nullable: true),
                    HouseOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsNomadHouseholdId = table.Column<int>(type: "int", nullable: true),
                    IsIdpHouseholdId = table.Column<int>(type: "int", nullable: true),
                    YearsDisplacedId = table.Column<int>(type: "int", nullable: true),
                    IsLivingInIdpCampId = table.Column<int>(type: "int", nullable: true),
                    IsNonIdpLivingAroundCampId = table.Column<int>(type: "int", nullable: true),
                    IsHouseholdReturneeId = table.Column<int>(type: "int", nullable: true),
                    OriginStateId = table.Column<int>(type: "int", nullable: true),
                    OriginDistrictId = table.Column<int>(type: "int", nullable: true),
                    IdpCampId = table.Column<int>(type: "int", nullable: true),
                    ReturneeFromId = table.Column<int>(type: "int", nullable: true),
                    ReturneeStateId = table.Column<int>(type: "int", nullable: true),
                    ReturneeDistrictId = table.Column<int>(type: "int", nullable: true),
                    ReturneeCountryId = table.Column<int>(type: "int", nullable: true),
                    OtherReturneeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRefugeeId = table.Column<int>(type: "int", nullable: true),
                    RefugeeCountryId = table.Column<int>(type: "int", nullable: true),
                    OtherRefugeeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeLivingArrangementId = table.Column<int>(type: "int", nullable: true),
                    WaterSourceId = table.Column<int>(type: "int", nullable: false),
                    WaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    ElectricitySourceId = table.Column<int>(type: "int", nullable: false),
                    ElectricitySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnergySourceId = table.Column<int>(type: "int", nullable: false),
                    EnergySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasToiletFacilityOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToiletId = table.Column<int>(type: "int", nullable: true),
                    ToiletOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsToiletFacilitySharedOtherId = table.Column<int>(type: "int", nullable: true),
                    ToiletFacilitySharedBy = table.Column<int>(type: "int", nullable: true),
                    NumberOfRooms = table.Column<int>(type: "int", nullable: false),
                    RoofMaterialId = table.Column<int>(type: "int", nullable: true),
                    RoofOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorMaterialId = table.Column<int>(type: "int", nullable: true),
                    FloorOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasLandAccessId = table.Column<int>(type: "int", nullable: false),
                    TotalPlotsArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    LandOwnershipId = table.Column<int>(type: "int", nullable: true),
                    LandOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasNonAgriculturalLandId = table.Column<int>(type: "int", nullable: true),
                    NonAgriculturalLandTotalPlotsArea = table.Column<int>(type: "int", nullable: true),
                    NonAgriculturalLandUnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    HasRealEstateId = table.Column<int>(type: "int", nullable: true),
                    HouseHoldRaiseLivestockId = table.Column<int>(type: "int", nullable: true),
                    MainIncomeSourceId = table.Column<int>(type: "int", nullable: true),
                    OtherIncomeSources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeadOnLivestockMonthsAway = table.Column<int>(type: "int", nullable: true),
                    AnyMemberFishId = table.Column<int>(type: "int", nullable: true),
                    LightingSourceId = table.Column<int>(type: "int", nullable: true),
                    LightingSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrySeasonSameAsRainySeasonWaterSourceId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WallTypeId = table.Column<int>(type: "int", nullable: true),
                    WallTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationCharacteristics", x => x.HouseholdId);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_Districts_OriginDistrictId",
                        column: x => x.OriginDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_Districts_ReturneeDistrictId",
                        column: x => x.ReturneeDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_States_OriginStateId",
                        column: x => x.OriginStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_States_ReturneeStateId",
                        column: x => x.ReturneeStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_AnyMemberFishId",
                        column: x => x.AnyMemberFishId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ChangeLivingArrangementId",
                        column: x => x.ChangeLivingArrangementId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                        column: x => x.DrySeasonSameAsRainySeasonWaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                        column: x => x.DrySeasonWaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                        column: x => x.DrySeasonWaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ElectricitySourceId",
                        column: x => x.ElectricitySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_EnergySourceId",
                        column: x => x.EnergySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_FloorMaterialId",
                        column: x => x.FloorMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasLandAccessId",
                        column: x => x.HasLandAccessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId",
                        column: x => x.HasNonAgriculturalLandId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasRealEstateId",
                        column: x => x.HasRealEstateId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId",
                        column: x => x.HouseHoldRaiseLivestockId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseOwnershipId",
                        column: x => x.HouseOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseTypeId",
                        column: x => x.HouseTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IdpCampId",
                        column: x => x.IdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsHouseholdReturneeId",
                        column: x => x.IsHouseholdReturneeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsIdpHouseholdId",
                        column: x => x.IsIdpHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsLivingInIdpCampId",
                        column: x => x.IsLivingInIdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsNomadHouseholdId",
                        column: x => x.IsNomadHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                        column: x => x.IsNonIdpLivingAroundCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsRefugeeId",
                        column: x => x.IsRefugeeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                        column: x => x.IsToiletFacilitySharedOtherId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_LandOwnershipId",
                        column: x => x.LandOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_LightingSourceId",
                        column: x => x.LightingSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_MainIncomeSourceId",
                        column: x => x.MainIncomeSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                        column: x => x.NonAgriculturalLandUnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_RefugeeCountryId",
                        column: x => x.RefugeeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ReturneeCountryId",
                        column: x => x.ReturneeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ReturneeFromId",
                        column: x => x.ReturneeFromId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_RoofMaterialId",
                        column: x => x.RoofMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ToiletId",
                        column: x => x.ToiletId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WallTypeId",
                        column: x => x.WallTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WaterSourceId",
                        column: x => x.WaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WaterSourceTimeId",
                        column: x => x.WaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_YearsDisplacedId",
                        column: x => x.YearsDisplacedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_AnyMemberFishId",
                table: "HouseholdRegistrationCharacteristics",
                column: "AnyMemberFishId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ChangeLivingArrangementId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ChangeLivingArrangementId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonWaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonWaterSourceTimeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonWaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ElectricitySourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ElectricitySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_EnergySourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "EnergySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_FloorMaterialId",
                table: "HouseholdRegistrationCharacteristics",
                column: "FloorMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasLandAccessId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasLandAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasNonAgriculturalLandId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasNonAgriculturalLandId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasRealEstateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasRealEstateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseHoldRaiseLivestockId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseHoldRaiseLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseOwnershipId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseTypeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IdpCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsHouseholdReturneeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsHouseholdReturneeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsIdpHouseholdId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsIdpHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsLivingInIdpCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsLivingInIdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsNomadHouseholdId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsNomadHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsNonIdpLivingAroundCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsNonIdpLivingAroundCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsRefugeeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsRefugeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsToiletFacilitySharedOtherId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsToiletFacilitySharedOtherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_LandOwnershipId",
                table: "HouseholdRegistrationCharacteristics",
                column: "LandOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_LightingSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "LightingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_MainIncomeSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "MainIncomeSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_NonAgriculturalLandUnitOfMeasureId",
                table: "HouseholdRegistrationCharacteristics",
                column: "NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_OriginDistrictId",
                table: "HouseholdRegistrationCharacteristics",
                column: "OriginDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_OriginStateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "OriginStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_RefugeeCountryId",
                table: "HouseholdRegistrationCharacteristics",
                column: "RefugeeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeCountryId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeDistrictId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeFromId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeFromId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeStateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_RoofMaterialId",
                table: "HouseholdRegistrationCharacteristics",
                column: "RoofMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ToiletId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ToiletId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_UnitOfMeasureId",
                table: "HouseholdRegistrationCharacteristics",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WallTypeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WallTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WaterSourceTimeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_YearsDisplacedId",
                table: "HouseholdRegistrationCharacteristics",
                column: "YearsDisplacedId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationCharacteristics");
        }
    }
}
