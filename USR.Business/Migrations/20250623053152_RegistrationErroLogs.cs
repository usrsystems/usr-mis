using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationErroLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdApprovalEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    RejectionResponseId = table.Column<int>(type: "int", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdApprovalEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdApprovalEntries_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdApprovalEntries_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdApprovalEntries_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdApprovalEntries_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdApprovalEntries_SystemCodeDetails_RejectionResponseId",
                        column: x => x.RejectionResponseId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationErrorLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    ErrorLogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondentName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationErrorLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationErrorLogs_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdApprovalEntries_EnumeratorId",
                table: "HouseholdApprovalEntries",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdApprovalEntries_HouseholdId",
                table: "HouseholdApprovalEntries",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdApprovalEntries_RejectionReasonId",
                table: "HouseholdApprovalEntries",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdApprovalEntries_RejectionResponseId",
                table: "HouseholdApprovalEntries",
                column: "RejectionResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdApprovalEntries_SupervisorId",
                table: "HouseholdApprovalEntries",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationErrorLogs_EnumeratorId",
                table: "RegistrationErrorLogs",
                column: "EnumeratorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdApprovalEntries");

            migrationBuilder.DropTable(
                name: "RegistrationErrorLogs");
        }
    }
}
