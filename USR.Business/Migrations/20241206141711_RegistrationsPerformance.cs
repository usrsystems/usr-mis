using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationsPerformance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ColorCode",
                table: "RegistrationPlanPerformances");

            migrationBuilder.AddColumn<int>(
                name: "ColorCodeId",
                table: "RegistrationPlanPerformances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanPerformances_ColorCodeId",
                table: "RegistrationPlanPerformances",
                column: "ColorCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanPerformances_SystemCodeDetails_ColorCodeId",
                table: "RegistrationPlanPerformances",
                column: "ColorCodeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanPerformances_SystemCodeDetails_ColorCodeId",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanPerformances_ColorCodeId",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropColumn(
                name: "ColorCodeId",
                table: "RegistrationPlanPerformances");

            migrationBuilder.AddColumn<string>(
                name: "ColorCode",
                table: "RegistrationPlanPerformances",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
