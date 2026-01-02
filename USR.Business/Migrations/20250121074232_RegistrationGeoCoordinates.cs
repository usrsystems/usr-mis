using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationGeoCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "StartRegistrationGpsAltitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLatitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLongitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThirdPartyVerificationDate",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyVerificationStatusId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_ThirdPartyVerificationStatusId",
                table: "Households",
                column: "ThirdPartyVerificationStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_ThirdPartyVerificationStatusId",
                table: "Households",
                column: "ThirdPartyVerificationStatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_ThirdPartyVerificationStatusId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_ThirdPartyVerificationStatusId",
                table: "Households");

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
                name: "StartRegistrationGpsAltitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLatitude",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLongitude",
                table: "ThirdPartyHouseholds");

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
                name: "StartRegistrationGpsAltitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLatitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLongitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ThirdPartyVerificationDate",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ThirdPartyVerificationStatusId",
                table: "Households");
        }
    }
}
