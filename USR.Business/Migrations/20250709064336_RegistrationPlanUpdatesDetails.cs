using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationPlanUpdatesDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationCentres_RegistrationCentreId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPeriodId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationCentreId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "RegistrationCentreId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                newName: "RegistrationPlanId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPlanId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPlanId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanId",
                table: "ThirdPartyHouseholds",
                newName: "RegistrationPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationPlanId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_RegistrationPeriodId");

            migrationBuilder.AddColumn<int>(
                name: "RegistrationCentreId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationCentreId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationCentreId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationCentres_RegistrationCentreId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationCentreId",
                principalTable: "RegistrationCentres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
