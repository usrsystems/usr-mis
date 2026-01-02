using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class VariabilityResultsDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HeaderId",
                table: "VariabilityCheckDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "GenderId",
                table: "MasterNames",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "ThirdPartyHWSScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    HWSConstantId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<float>(type: "real", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHWSScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHWSScores_HWSConstants_HWSConstantId",
                        column: x => x.HWSConstantId,
                        principalTable: "HWSConstants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHWSScores_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VariabilityVariablesResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariabilityCheckDetailId = table.Column<int>(type: "int", nullable: false),
                    VariableId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    MismatchResult = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariabilityVariablesResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariabilityVariablesResults_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityVariablesResults_VariabilityCheckDetails_VariabilityCheckDetailId",
                        column: x => x.VariabilityCheckDetailId,
                        principalTable: "VariabilityCheckDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityVariablesResults_VariabilityVariables_VariableId",
                        column: x => x.VariableId,
                        principalTable: "VariabilityVariables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckDetails_HeaderId",
                table: "VariabilityCheckDetails",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHWSScores_HouseholdId",
                table: "ThirdPartyHWSScores",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHWSScores_HWSConstantId",
                table: "ThirdPartyHWSScores",
                column: "HWSConstantId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariablesResults_HouseholdId",
                table: "VariabilityVariablesResults",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariablesResults_VariabilityCheckDetailId",
                table: "VariabilityVariablesResults",
                column: "VariabilityCheckDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariablesResults_VariableId",
                table: "VariabilityVariablesResults",
                column: "VariableId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityCheckDetails_VariabilityCheckHeaders_HeaderId",
                table: "VariabilityCheckDetails",
                column: "HeaderId",
                principalTable: "VariabilityCheckHeaders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityCheckDetails_VariabilityCheckHeaders_HeaderId",
                table: "VariabilityCheckDetails");

            migrationBuilder.DropTable(
                name: "ThirdPartyHWSScores");

            migrationBuilder.DropTable(
                name: "VariabilityVariablesResults");

            migrationBuilder.DropIndex(
                name: "IX_VariabilityCheckDetails_HeaderId",
                table: "VariabilityCheckDetails");

            migrationBuilder.DropColumn(
                name: "HeaderId",
                table: "VariabilityCheckDetails");

            migrationBuilder.AlterColumn<int>(
                name: "GenderId",
                table: "MasterNames",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
