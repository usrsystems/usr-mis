using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddAverageTimePerHousehold : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AverageTime",
                table: "RegistrationPeriods");

            migrationBuilder.AddColumn<int>(
                name: "AverageTimeId",
                table: "RegistrationPeriods",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriods_AverageTimeId",
                table: "RegistrationPeriods",
                column: "AverageTimeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_SystemCodes_AverageTimeId",
                table: "RegistrationPeriods",
                column: "AverageTimeId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_SystemCodes_AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPeriods_AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.DropColumn(
                name: "AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.AddColumn<int>(
                name: "AverageTime",
                table: "RegistrationPeriods",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
