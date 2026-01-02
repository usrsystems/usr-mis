using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SyncThirdPartyHouseholdsWithHouseholdsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsLongitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "MotherFirstName",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "MotherLastName",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "MotherMiddleName",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "MotherOtherNames",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLongitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorApprovalGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorApprovalGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorApprovalGpsLongitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorComments",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorSubmissionGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorSubmissionGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorSubmissionGpsLongitude",
                table: "ThirdPartyHouseholds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsAltitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsLatitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsLongitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherFirstName",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherLastName",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherMiddleName",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherOtherNames",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsAltitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLatitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLongitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorApprovalGpsAltitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorApprovalGpsLatitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorApprovalGpsLongitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorComments",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorSubmissionGpsAltitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorSubmissionGpsLatitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorSubmissionGpsLongitude",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
