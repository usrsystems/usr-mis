using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddCreateFieldsToRegistrationPlanDistrictTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "RegistrationPlanDistricts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_CreatedById",
                table: "RegistrationPlanDistricts",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_AspNetUsers_CreatedById",
                table: "RegistrationPlanDistricts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_AspNetUsers_CreatedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanDistricts_CreatedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "RegistrationPlanDistricts");
        }
    }
}
