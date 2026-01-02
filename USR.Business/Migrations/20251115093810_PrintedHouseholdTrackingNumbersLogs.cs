using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PrintedHouseholdTrackingNumbersLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "PrintedHouseholdTrackingNumbersLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchNumberId = table.Column<int>(type: "int", nullable: false),
                    TrackingNumberId = table.Column<int>(type: "int", nullable: false),
                    PrintedTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintedHouseholdTrackingNumbersLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrintedHouseholdTrackingNumbersLogs_PrintedHouseholdNumbersBatchLogs_BatchNumberId",
                        column: x => x.BatchNumberId,
                        principalTable: "PrintedHouseholdNumbersBatchLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrintedHouseholdTrackingNumbersLogs_RegistrationTrackingDetails_TrackingNumberId",
                        column: x => x.TrackingNumberId,
                        principalTable: "RegistrationTrackingDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrintedHouseholdTrackingNumbersLogs_BatchNumberId",
                table: "PrintedHouseholdTrackingNumbersLogs",
                column: "BatchNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_PrintedHouseholdTrackingNumbersLogs_TrackingNumberId",
                table: "PrintedHouseholdTrackingNumbersLogs",
                column: "TrackingNumberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrintedHouseholdTrackingNumbersLogs");
        }
    }
}
