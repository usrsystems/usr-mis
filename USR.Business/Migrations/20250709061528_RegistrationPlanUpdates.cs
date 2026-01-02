using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationPlanUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationCentres_RegistrationCentreId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPeriodId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_RegistrationCentreId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "RegistrationCentreId",
                table: "Households");

            migrationBuilder.RenameColumn(
                name: "RegistrationPeriodId",
                table: "Households",
                newName: "RegistrationPlanId");

            migrationBuilder.RenameIndex(
                name: "IX_Households_RegistrationPeriodId",
                table: "Households",
                newName: "IX_Households_RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPlanId",
                table: "Households",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPlanId",
                table: "Households");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanId",
                table: "Households",
                newName: "RegistrationPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_Households_RegistrationPlanId",
                table: "Households",
                newName: "IX_Households_RegistrationPeriodId");

            migrationBuilder.AddColumn<int>(
                name: "RegistrationCentreId",
                table: "Households",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Households_RegistrationCentreId",
                table: "Households",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate",
                table: "Households",
                column: "TypeId")
                .Annotation("SqlServer:Include", new[] { "RegistrationCentreId", "CommunityId", "SurveyDate", "StatusId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationCentres_RegistrationCentreId",
                table: "Households",
                column: "RegistrationCentreId",
                principalTable: "RegistrationCentres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPeriodId",
                table: "Households",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
