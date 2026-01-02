using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SupervisorHouseholdsMonitorings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupervisorHouseholdsMonitorings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    TotalApprovedHouseholds = table.Column<int>(type: "int", nullable: false),
                    TotalHouseholdsPendingReviews = table.Column<int>(type: "int", nullable: false),
                    TotalRejectedHouseholds = table.Column<int>(type: "int", nullable: false),
                    TotalDeclinedHouseholds = table.Column<int>(type: "int", nullable: false),
                    SyncedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorHouseholdsMonitorings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupervisorHouseholdsMonitorings_EnumerationAreas_EnumerationAreaId",
                        column: x => x.EnumerationAreaId,
                        principalTable: "EnumerationAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupervisorHouseholdsMonitorings_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorHouseholdsMonitorings_EnumerationAreaId",
                table: "SupervisorHouseholdsMonitorings",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorHouseholdsMonitorings_EnumeratorId",
                table: "SupervisorHouseholdsMonitorings",
                column: "EnumeratorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupervisorHouseholdsMonitorings");
        }
    }
}
