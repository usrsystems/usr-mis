using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SyncThirdPartyHouseholdCharacteristicsTableWithHouseholdCharacteristics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "DrySeasonSameAsRainySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristics");
        }
    }
}
