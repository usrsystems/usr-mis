using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ConsentReasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentReasonId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentReasonsOther",
                table: "Households");

            migrationBuilder.RenameColumn(
                name: "ApplicantRelationshipOther",
                table: "Households",
                newName: "RespondentConsentReasonsOther");

            migrationBuilder.RenameColumn(
                name: "ApplicantConsentReasonId",
                table: "Households",
                newName: "RespondentFingerPrintConsentId");

            migrationBuilder.RenameColumn(
                name: "ApplicantConsentId",
                table: "Households",
                newName: "RespondentFacialConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_Households_ApplicantConsentReasonId",
                table: "Households",
                newName: "IX_Households_RespondentFingerPrintConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_Households_ApplicantConsentId",
                table: "Households",
                newName: "IX_Households_RespondentFacialConsentId");

            migrationBuilder.AddColumn<int>(
                name: "RespondentConsentReasonId",
                table: "Households",
                type: "int",
                nullable: true);
            migrationBuilder.CreateIndex(
                name: "IX_Households_RespondentConsentReasonId",
                table: "Households",
                column: "RespondentConsentReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentConsentReasonId",
                table: "Households",
                column: "RespondentConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentFacialConsentId",
                table: "Households",
                column: "RespondentFacialConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentFingerPrintConsentId",
                table: "Households",
                column: "RespondentFingerPrintConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentConsentReasonId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentFacialConsentId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_RespondentFingerPrintConsentId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_RespondentConsentReasonId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "RespondentConsentReasonId",
                table: "Households");

            migrationBuilder.RenameColumn(
                name: "RespondentFingerPrintConsentId",
                table: "Households",
                newName: "ApplicantConsentReasonId");

            migrationBuilder.RenameColumn(
                name: "RespondentFacialConsentId",
                table: "Households",
                newName: "ApplicantConsentId");

            migrationBuilder.RenameColumn(
                name: "RespondentConsentReasonsOther",
                table: "Households",
                newName: "ApplicantRelationshipOther");

            migrationBuilder.RenameIndex(
                name: "IX_Households_RespondentFingerPrintConsentId",
                table: "Households",
                newName: "IX_Households_ApplicantConsentReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_Households_RespondentFacialConsentId",
                table: "Households",
                newName: "IX_Households_ApplicantConsentId");

            migrationBuilder.AddColumn<string>(
                name: "ApplicantConsentReasonsOther",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentId",
                table: "Households",
                column: "ApplicantConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentReasonId",
                table: "Households",
                column: "ApplicantConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
