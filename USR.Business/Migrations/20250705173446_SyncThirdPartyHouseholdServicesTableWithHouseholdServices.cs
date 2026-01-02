using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SyncThirdPartyHouseholdServicesTableWithHouseholdServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices",
                column: "PrimarySchoolWalkingTimeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices",
                column: "PrimarySchoolWalkingTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdServices_PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices");

            migrationBuilder.DropColumn(
                name: "PrimarySchoolWalkingTimeId",
                table: "ThirdPartyHouseholdServices");
        }
    }
}
