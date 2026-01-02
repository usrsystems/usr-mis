using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationRandomResponses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HouseholdStructurePhoto",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "TrackingSlipPhoto",
                table: "Households");

            migrationBuilder.CreateTable(
                name: "RandomSurveyResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    ResponseValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandomSurveyResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandomSurveyResponses_CRFQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "CRFQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RandomSurveyResponses_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RandomSurveyResponses_HouseholdId",
                table: "RandomSurveyResponses",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_RandomSurveyResponses_QuestionId",
                table: "RandomSurveyResponses",
                column: "QuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RandomSurveyResponses");

            migrationBuilder.AddColumn<string>(
                name: "HouseholdStructurePhoto",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingSlipPhoto",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
