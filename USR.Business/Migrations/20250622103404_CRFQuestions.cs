using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRFQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuestionCode",
                table: "CRFQuestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SkipQuestionId",
                table: "CRFQuestions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions",
                column: "SkipQuestionId");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions",
                column: "SkipQuestionId",
                principalTable: "CRFQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions");

            migrationBuilder.DropIndex(
                name: "IX_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionCode",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "SkipQuestionId",
                table: "CRFQuestions");
        }
    }
}
