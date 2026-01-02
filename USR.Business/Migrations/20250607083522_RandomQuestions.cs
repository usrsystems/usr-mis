using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RandomQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CRFQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuestionTypeId = table.Column<int>(type: "int", nullable: false),
                    ResponseOptionId = table.Column<int>(type: "int", nullable: true),
                    DatabaseColumn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsRandomizable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRFQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CRFQuestions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CRFQuestions_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CRFQuestions_SystemCodeDetails_QuestionTypeId",
                        column: x => x.QuestionTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CRFQuestions_SystemCodeDetails_ResponseOptionId",
                        column: x => x.ResponseOptionId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurveyVerificationForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyVerificationForms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationForms_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationForms_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationForms_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurveyVerificationResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdFormId = table.Column<int>(type: "int", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    ResponseValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyVerificationResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationResponses_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationResponses_CRFQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "CRFQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurveyVerificationResponses_SurveyVerificationForms_HouseholdFormId",
                        column: x => x.HouseholdFormId,
                        principalTable: "SurveyVerificationForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_CreatedById",
                table: "CRFQuestions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_ModifiedById",
                table: "CRFQuestions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_QuestionTypeId",
                table: "CRFQuestions",
                column: "QuestionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_ResponseOptionId",
                table: "CRFQuestions",
                column: "ResponseOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationForms_CreatedById",
                table: "SurveyVerificationForms",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationForms_EnumeratorId",
                table: "SurveyVerificationForms",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationForms_HouseholdId",
                table: "SurveyVerificationForms",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationResponses_CreatedById",
                table: "SurveyVerificationResponses",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationResponses_HouseholdFormId",
                table: "SurveyVerificationResponses",
                column: "HouseholdFormId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyVerificationResponses_QuestionId",
                table: "SurveyVerificationResponses",
                column: "QuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SurveyVerificationResponses");

            migrationBuilder.DropTable(
                name: "CRFQuestions");

            migrationBuilder.DropTable(
                name: "SurveyVerificationForms");
        }
    }
}
