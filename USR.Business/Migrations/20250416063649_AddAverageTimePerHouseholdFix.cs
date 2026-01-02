using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddAverageTimePerHouseholdFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_SystemCodes_AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPeriods",
                column: "AverageTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_SystemCodes_AverageTimeId",
                table: "RegistrationPeriods",
                column: "AverageTimeId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
