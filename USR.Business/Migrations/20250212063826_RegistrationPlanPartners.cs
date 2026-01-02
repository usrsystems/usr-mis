using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationPlanPartners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "RegistrationPeriods",
                type: "int",
                nullable: true);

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

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MasterNames",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriods_PartnerId",
                table: "RegistrationPeriods",
                column: "PartnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_Partners_PartnerId",
                table: "RegistrationPeriods",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_Partners_PartnerId",
                table: "RegistrationPeriods");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPeriods_PartnerId",
                table: "RegistrationPeriods");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "RegistrationPeriods");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegistrationCentres");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegistrationCentres");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MasterNames",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
