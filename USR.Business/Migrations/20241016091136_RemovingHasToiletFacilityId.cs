using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovingHasToiletFacilityId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_HasToiletFacilityId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "HasToiletFacilityId",
                table: "HouseholdCharacteristics");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HasToiletFacilityId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HasToiletFacilityId",
                table: "HouseholdCharacteristics",
                column: "HasToiletFacilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId",
                table: "HouseholdCharacteristics",
                column: "HasToiletFacilityId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
