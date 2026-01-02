using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class MoveDistrictPlanChangesToSeparateTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DistrictPlanChanges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanDistrictId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HouseholdPopulation = table.Column<int>(type: "int", nullable: false),
                    ApprovalStatusId = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictPlanChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DistrictPlanChanges_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                        column: x => x.RegistrationPlanDistrictId,
                        principalTable: "RegistrationPlanDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictPlanChanges_SystemCodeDetails_ApprovalStatusId",
                        column: x => x.ApprovalStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DistrictPlanQAChanges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanDistrictId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovalStatusId = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictPlanQAChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DistrictPlanQAChanges_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                        column: x => x.RegistrationPlanDistrictId,
                        principalTable: "RegistrationPlanDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictPlanQAChanges_SystemCodeDetails_ApprovalStatusId",
                        column: x => x.ApprovalStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanChanges_ApprovalStatusId",
                table: "DistrictPlanChanges",
                column: "ApprovalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanChanges_RegistrationPlanDistrictId",
                table: "DistrictPlanChanges",
                column: "RegistrationPlanDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanQAChanges_ApprovalStatusId",
                table: "DistrictPlanQAChanges",
                column: "ApprovalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanQAChanges_RegistrationPlanDistrictId",
                table: "DistrictPlanQAChanges",
                column: "RegistrationPlanDistrictId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DistrictPlanChanges");

            migrationBuilder.DropTable(
                name: "DistrictPlanQAChanges");
        }
    }
}
