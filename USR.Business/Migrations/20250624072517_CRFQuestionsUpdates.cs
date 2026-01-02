using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRFQuestionsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuestionTargetId",
                table: "CRFQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_QuestionTargetId",
                table: "CRFQuestions",
                column: "QuestionTargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_QuestionTargetId",
                table: "CRFQuestions",
                column: "QuestionTargetId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_QuestionTargetId",
                table: "CRFQuestions");

            migrationBuilder.DropIndex(
                name: "IX_CRFQuestions_QuestionTargetId",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "QuestionTargetId",
                table: "CRFQuestions");
        }
    }
}
