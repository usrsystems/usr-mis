using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovedComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_AspNetUsers_PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsAltitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsLatitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "EndRegistrationGpsLongitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApprovedOn",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApproverComments",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SuperviserDownloadedOn",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisionGpsAltitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisionGpsLatitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisionGpsLongitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisorComments",
                table: "Households");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsAltitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsLatitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EndRegistrationGpsLongitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartnerApprovedById",
                table: "Households",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PartnerApprovedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartnerApproverComments",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperviserDownloadedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisionGpsAltitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisionGpsLatitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisionGpsLongitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorComments",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_PartnerApprovedById",
                table: "Households",
                column: "PartnerApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_AspNetUsers_PartnerApprovedById",
                table: "Households",
                column: "PartnerApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
