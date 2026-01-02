using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistraionCentresUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegistrationCentres");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegistrationCentres");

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

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "RegistrationPeriodCentres",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "RegistrationPeriodCentres",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CommunityId",
                table: "RegistrationCentres",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperviserDownloadedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperviserSyncedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_CommunityId",
                table: "RegistrationCentres",
                column: "CommunityId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationCentres_Communities_CommunityId",
                table: "RegistrationCentres",
                column: "CommunityId",
                principalTable: "Communities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_Communities_CommunityId",
                table: "RegistrationCentres");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationCentres_CommunityId",
                table: "RegistrationCentres");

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
                name: "SupervisorSubmissionGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorSubmissionGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SupervisorSubmissionGpsLongitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropColumn(
                name: "CommunityId",
                table: "RegistrationCentres");

            migrationBuilder.DropColumn(
                name: "SuperviserDownloadedOn",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SuperviserSyncedOn",
                table: "Households");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "RegistrationCentres",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "RegistrationCentres",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
