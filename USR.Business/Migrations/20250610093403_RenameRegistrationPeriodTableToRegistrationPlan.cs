using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RenameRegistrationPeriodTableToRegistrationPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationPeriods_RegistrationPeriodId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_AspNetUsers_CreatedById",
                table: "RegistrationPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_AspNetUsers_ModifiedById",
                table: "RegistrationPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_Partners_PartnerId",
                table: "RegistrationPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_StatusId",
                table: "RegistrationPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPeriods_RegistrationPlanId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanPerformances_RegistrationPeriods_RegistrationPeriodId",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPeriods_RegistrationPeriodId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId",
                table: "VerificationVisits");

            migrationBuilder.DropTable(
                name: "HouseholdSynchronizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RegistrationPeriods",
                table: "RegistrationPeriods");

            migrationBuilder.RenameTable(
                name: "RegistrationPeriods",
                newName: "RegistrationPlans");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPeriods_StatusId",
                table: "RegistrationPlans",
                newName: "IX_RegistrationPlans_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPeriods_PartnerId",
                table: "RegistrationPlans",
                newName: "IX_RegistrationPlans_PartnerId");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPeriods_ModifiedById",
                table: "RegistrationPlans",
                newName: "IX_RegistrationPlans_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPeriods_CreatedById",
                table: "RegistrationPlans",
                newName: "IX_RegistrationPlans_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPeriods_AverageTimeId",
                table: "RegistrationPlans",
                newName: "IX_RegistrationPlans_AverageTimeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RegistrationPlans",
                table: "RegistrationPlans",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPeriodId",
                table: "Households",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriodCentres_RegistrationPlans_PeriodId",
                table: "RegistrationPeriodCentres",
                column: "PeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanPerformances_RegistrationPlans_RegistrationPeriodId",
                table: "RegistrationPlanPerformances",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlans_AspNetUsers_CreatedById",
                table: "RegistrationPlans",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlans_AspNetUsers_ModifiedById",
                table: "RegistrationPlans",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlans_Partners_PartnerId",
                table: "RegistrationPlans",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlans_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPlans",
                column: "AverageTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlans_SystemCodeDetails_StatusId",
                table: "RegistrationPlans",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VerificationVisits_RegistrationPlans_RegistrationPeriodId",
                table: "VerificationVisits",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationPlans_RegistrationPeriodId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriodCentres_RegistrationPlans_PeriodId",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanPerformances_RegistrationPlans_RegistrationPeriodId",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlans_AspNetUsers_CreatedById",
                table: "RegistrationPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlans_AspNetUsers_ModifiedById",
                table: "RegistrationPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlans_Partners_PartnerId",
                table: "RegistrationPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlans_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlans_SystemCodeDetails_StatusId",
                table: "RegistrationPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPlans_RegistrationPeriodId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_VerificationVisits_RegistrationPlans_RegistrationPeriodId",
                table: "VerificationVisits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RegistrationPlans",
                table: "RegistrationPlans");

            migrationBuilder.RenameTable(
                name: "RegistrationPlans",
                newName: "RegistrationPeriods");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPlans_StatusId",
                table: "RegistrationPeriods",
                newName: "IX_RegistrationPeriods_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPlans_PartnerId",
                table: "RegistrationPeriods",
                newName: "IX_RegistrationPeriods_PartnerId");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPlans_ModifiedById",
                table: "RegistrationPeriods",
                newName: "IX_RegistrationPeriods_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPlans_CreatedById",
                table: "RegistrationPeriods",
                newName: "IX_RegistrationPeriods_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_RegistrationPlans_AverageTimeId",
                table: "RegistrationPeriods",
                newName: "IX_RegistrationPeriods_AverageTimeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RegistrationPeriods",
                table: "RegistrationPeriods",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "HouseholdSynchronizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RegistrationPeriodId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Households = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdSynchronizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdSynchronizations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdSynchronizations_CreatedById",
                table: "HouseholdSynchronizations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdSynchronizations_RegistrationPeriodId",
                table: "HouseholdSynchronizations",
                column: "RegistrationPeriodId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationPeriods_RegistrationPeriodId",
                table: "Households",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId",
                table: "RegistrationPeriodCentres",
                column: "PeriodId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_AspNetUsers_CreatedById",
                table: "RegistrationPeriods",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_AspNetUsers_ModifiedById",
                table: "RegistrationPeriods",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_Partners_PartnerId",
                table: "RegistrationPeriods",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_AverageTimeId",
                table: "RegistrationPeriods",
                column: "AverageTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriods_SystemCodeDetails_StatusId",
                table: "RegistrationPeriods",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPeriods_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanPerformances_RegistrationPeriods_RegistrationPeriodId",
                table: "RegistrationPlanPerformances",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_RegistrationPeriods_RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId",
                table: "VerificationVisits",
                column: "RegistrationPeriodId",
                principalTable: "RegistrationPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
