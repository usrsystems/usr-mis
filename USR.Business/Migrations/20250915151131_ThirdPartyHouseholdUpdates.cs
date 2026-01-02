using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyHouseholdUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentReasonId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RejectionReasonId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentReasonsOther",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApplicantRelationshipOther",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApprovalNotes",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "EnumeratorComments",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "RegistrationTimeSpan",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "SurveyLocation",
                table: "ThirdPartyHouseholds",
                newName: "TrackingSlipPhoto");

            migrationBuilder.RenameColumn(
                name: "RejectionReasonId",
                table: "ThirdPartyHouseholds",
                newName: "ThirdPartyVerificationStatusId");

            migrationBuilder.RenameColumn(
                name: "PmtCategoryId",
                table: "ThirdPartyHouseholds",
                newName: "RespondentFingerPrintConsentId");

            migrationBuilder.RenameColumn(
                name: "OtherRejectionReason",
                table: "ThirdPartyHouseholds",
                newName: "RespondentConsentReasonsOther");

            migrationBuilder.RenameColumn(
                name: "ApplicantConsentReasonId",
                table: "ThirdPartyHouseholds",
                newName: "RespondentFacialConsentId");

            migrationBuilder.RenameColumn(
                name: "ApplicantConsentId",
                table: "ThirdPartyHouseholds",
                newName: "RespondentConsentReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_RejectionReasonId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_ThirdPartyVerificationStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantConsentReasonId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_RespondentFacialConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantConsentId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_RespondentConsentReasonId");

            migrationBuilder.AddColumn<int>(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnumerationAreaId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PossibleDuplicateId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThirdPartyVerificationDate",
                table: "ThirdPartyHouseholds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_EnumerationAreaId",
                table: "ThirdPartyHouseholds",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_PossibleDuplicateId",
                table: "ThirdPartyHouseholds",
                column: "PossibleDuplicateId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_RespondentFingerPrintConsentId",
                table: "ThirdPartyHouseholds",
                column: "RespondentFingerPrintConsentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_EnumerationAreas_EnumerationAreaId",
                table: "ThirdPartyHouseholds",
                column: "EnumerationAreaId",
                principalTable: "EnumerationAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_PossibleDuplicateId",
                table: "ThirdPartyHouseholds",
                column: "PossibleDuplicateId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentConsentReasonId",
                table: "ThirdPartyHouseholds",
                column: "RespondentConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentFacialConsentId",
                table: "ThirdPartyHouseholds",
                column: "RespondentFacialConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentFingerPrintConsentId",
                table: "ThirdPartyHouseholds",
                column: "RespondentFingerPrintConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ThirdPartyVerificationStatusId",
                table: "ThirdPartyHouseholds",
                column: "ThirdPartyVerificationStatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_EnumerationAreas_EnumerationAreaId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_PossibleDuplicateId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentConsentReasonId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentFacialConsentId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RespondentFingerPrintConsentId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ThirdPartyVerificationStatusId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_EnumerationAreaId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_PossibleDuplicateId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_RespondentFingerPrintConsentId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "EnumerationAreaId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "PossibleDuplicateId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ThirdPartyVerificationDate",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "TrackingSlipPhoto",
                table: "ThirdPartyHouseholds",
                newName: "SurveyLocation");

            migrationBuilder.RenameColumn(
                name: "ThirdPartyVerificationStatusId",
                table: "ThirdPartyHouseholds",
                newName: "RejectionReasonId");

            migrationBuilder.RenameColumn(
                name: "RespondentFingerPrintConsentId",
                table: "ThirdPartyHouseholds",
                newName: "PmtCategoryId");

            migrationBuilder.RenameColumn(
                name: "RespondentFacialConsentId",
                table: "ThirdPartyHouseholds",
                newName: "ApplicantConsentReasonId");

            migrationBuilder.RenameColumn(
                name: "RespondentConsentReasonsOther",
                table: "ThirdPartyHouseholds",
                newName: "OtherRejectionReason");

            migrationBuilder.RenameColumn(
                name: "RespondentConsentReasonId",
                table: "ThirdPartyHouseholds",
                newName: "ApplicantConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_ThirdPartyVerificationStatusId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_RejectionReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_RespondentFacialConsentId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_ApplicantConsentReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_RespondentConsentReasonId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_ApplicantConsentId");

            migrationBuilder.AddColumn<string>(
                name: "ApplicantConsentReasonsOther",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicantRelationshipOther",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalNotes",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnumeratorComments",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "RegistrationTimeSpan",
                table: "ThirdPartyHouseholds",
                type: "time",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentReasonId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RejectionReasonId",
                table: "ThirdPartyHouseholds",
                column: "RejectionReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
