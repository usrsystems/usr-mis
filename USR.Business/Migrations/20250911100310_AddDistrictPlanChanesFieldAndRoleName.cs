using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddDistrictPlanChanesFieldAndRoleName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ProposedEndDate",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProposedHouseholdPopulation",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProposedStartDate",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "AspNetRoles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProposedEndDate",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "ProposedHouseholdPopulation",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "ProposedStartDate",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "AspNetRoles");
        }
    }
}
