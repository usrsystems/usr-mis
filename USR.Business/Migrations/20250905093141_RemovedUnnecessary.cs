using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovedUnnecessary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_RejectionReasonId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_Households_RejectionReasonId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "EnumeratorComments",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "FailedCount",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "OtherRejectionReason",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PmtCategoryId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "RegistrationTimeSpan",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "RejectionReasonId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SurveyLocation",
                table: "Households");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnumeratorComments",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FailedCount",
                table: "Households",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OtherRejectionReason",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PmtCategoryId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "RegistrationTimeSpan",
                table: "Households",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RejectionReasonId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SurveyLocation",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_RejectionReasonId",
                table: "Households",
                column: "RejectionReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_RejectionReasonId",
                table: "Households",
                column: "RejectionReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
