using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationPointsStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "RegistrationPeriodCentres",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriodCentres_StatusId",
                table: "RegistrationPeriodCentres",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriodCentres_SystemCodeDetails_StatusId",
                table: "RegistrationPeriodCentres",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriodCentres_SystemCodeDetails_StatusId",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPeriodCentres_StatusId",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "RegistrationPeriodCentres");
        }
    }
}
