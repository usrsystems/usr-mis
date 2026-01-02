using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DrySeasonDetailsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdCharacteristics");
        }
    }
}
