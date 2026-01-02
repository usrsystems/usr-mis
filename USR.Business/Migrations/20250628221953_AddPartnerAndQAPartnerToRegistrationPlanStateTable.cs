using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddPartnerAndQAPartnerToRegistrationPlanStateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "RegistrationPlanId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "RegistrationPlanStates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QAPartnerId",
                table: "RegistrationPlanStates",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_PartnerId",
                table: "RegistrationPlanStates",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_QAPartnerId",
                table: "RegistrationPlanStates",
                column: "QAPartnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanStates_Partners_PartnerId",
                table: "RegistrationPlanStates",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanStates_Partners_QAPartnerId",
                table: "RegistrationPlanStates",
                column: "QAPartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanStates_Partners_PartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanStates_Partners_QAPartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanStates_PartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanStates_QAPartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.DropColumn(
                name: "QAPartnerId",
                table: "RegistrationPlanStates");

            migrationBuilder.AddColumn<int>(
                name: "RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
