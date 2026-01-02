using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FeedbackAdditionalWork : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BiometricID",
                table: "FeedbackUpdateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateofBirth",
                table: "FeedbackUpdateDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DistrictId",
                table: "FeedbackUpdateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DistrictId1",
                table: "FeedbackUpdateDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnrolmentStatusId",
                table: "FeedbackUpdateDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsHouseholdHead",
                table: "FeedbackUpdateDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPersonwDisability",
                table: "FeedbackUpdateDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdateDetails_DistrictId1",
                table: "FeedbackUpdateDetails",
                column: "DistrictId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdateDetails_EnrolmentStatusId",
                table: "FeedbackUpdateDetails",
                column: "EnrolmentStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_Districts_DistrictId1",
                table: "FeedbackUpdateDetails",
                column: "DistrictId1",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId",
                table: "FeedbackUpdateDetails",
                column: "EnrolmentStatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackUpdateDetails_Districts_DistrictId1",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackUpdateDetails_DistrictId1",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackUpdateDetails_EnrolmentStatusId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "BiometricID",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "DateofBirth",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "DistrictId1",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "EnrolmentStatusId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "IsHouseholdHead",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "IsPersonwDisability",
                table: "FeedbackUpdateDetails");
        }
    }
}
