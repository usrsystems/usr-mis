using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdCharacteristictsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_YearsDisplacedId",
                table: "HouseholdCharacteristics");

            migrationBuilder.RenameColumn(
                name: "YearsDisplacedId",
                table: "HouseholdCharacteristics",
                newName: "YearsDisplaced");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YearsDisplaced",
                table: "HouseholdCharacteristics",
                newName: "YearsDisplacedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_YearsDisplacedId",
                table: "HouseholdCharacteristics",
                column: "YearsDisplacedId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "HouseholdCharacteristics",
                column: "YearsDisplacedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
