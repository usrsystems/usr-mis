using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrimarySchoolWalkingTimeId",
                table: "HouseholdServices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_PrimarySchoolWalkingTimeId",
                table: "HouseholdServices",
                column: "PrimarySchoolWalkingTimeId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                table: "HouseholdServices",
                column: "PrimarySchoolWalkingTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                table: "HouseholdServices");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdServices_PrimarySchoolWalkingTimeId",
                table: "HouseholdServices");

            migrationBuilder.DropColumn(
                name: "PrimarySchoolWalkingTimeId",
                table: "HouseholdServices");
        }
    }
}
