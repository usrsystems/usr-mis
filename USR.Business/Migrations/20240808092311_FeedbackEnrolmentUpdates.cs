using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FeedbackEnrolmentUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BiometricID",
                table: "HouseholdEnrolments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateofBirth",
                table: "HouseholdEnrolments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DistrictId",
                table: "HouseholdEnrolments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DistrictId1",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnrolmentStatusId",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsHouseholdHead",
                table: "HouseholdEnrolments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPersonwDisability",
                table: "HouseholdEnrolments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_DistrictId1",
                table: "HouseholdEnrolments",
                column: "DistrictId1");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_EnrolmentStatusId",
                table: "HouseholdEnrolments",
                column: "EnrolmentStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId1",
                table: "HouseholdEnrolments",
                column: "DistrictId1",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId",
                table: "HouseholdEnrolments",
                column: "EnrolmentStatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_EnrolmentStatusId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "BiometricID",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "DateofBirth",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "EnrolmentStatusId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "IsHouseholdHead",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "IsPersonwDisability",
                table: "HouseholdEnrolments");
        }
    }
}
