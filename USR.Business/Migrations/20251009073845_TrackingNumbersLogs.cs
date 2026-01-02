using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class TrackingNumbersLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrintedHouseholdNumbersBatchLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingGroupId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<int>(type: "int", nullable: false),
                    BatchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrintedCount = table.Column<int>(type: "int", nullable: false),
                    PrintedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalBatches = table.Column<int>(type: "int", nullable: false),
                    PdfFileName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintedHouseholdNumbersBatchLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrintedHouseholdNumbersBatchLogs_RegistrationTrackingHeaders_TrackingGroupId",
                        column: x => x.TrackingGroupId,
                        principalTable: "RegistrationTrackingHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrintedHouseholdNumbersBatchLogs_TrackingGroupId",
                table: "PrintedHouseholdNumbersBatchLogs",
                column: "TrackingGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrintedHouseholdNumbersBatchLogs");
        }
    }
}
