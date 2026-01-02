using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdRegistrationServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    PrimarySchoolNearbyId = table.Column<int>(type: "int", nullable: false),
                    QuranicSchoolNearById = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityTravelTimeId = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ClinicFrequencyId = table.Column<int>(type: "int", nullable: true),
                    PrimarySchoolWalkingTimeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_ClinicFrequencyId",
                        column: x => x.ClinicFrequencyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_HealthFacilityTravelTimeId",
                        column: x => x.HealthFacilityTravelTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_PrimarySchoolNearbyId",
                        column: x => x.PrimarySchoolNearbyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                        column: x => x.PrimarySchoolWalkingTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_QuranicSchoolNearById",
                        column: x => x.QuranicSchoolNearById,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_ClinicFrequencyId",
                table: "HouseholdRegistrationServices",
                column: "ClinicFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_HealthFacilityTravelTimeId",
                table: "HouseholdRegistrationServices",
                column: "HealthFacilityTravelTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_HouseholdId",
                table: "HouseholdRegistrationServices",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_PrimarySchoolNearbyId",
                table: "HouseholdRegistrationServices",
                column: "PrimarySchoolNearbyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_PrimarySchoolWalkingTimeId",
                table: "HouseholdRegistrationServices",
                column: "PrimarySchoolWalkingTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_QuranicSchoolNearById",
                table: "HouseholdRegistrationServices",
                column: "QuranicSchoolNearById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationServices");
        }
    }
}
