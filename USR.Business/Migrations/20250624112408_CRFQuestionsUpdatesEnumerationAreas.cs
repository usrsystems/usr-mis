using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRFQuestionsUpdatesEnumerationAreas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "DatabaseColumn",
                table: "CRFQuestions");

            migrationBuilder.RenameColumn(
                name: "SkipQuestionId",
                table: "CRFQuestions",
                newName: "ParentQuestionId");

            migrationBuilder.RenameIndex(
                name: "IX_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions",
                newName: "IX_CRFQuestions_ParentQuestionId");

            migrationBuilder.AddColumn<int>(
                name: "EnumerationAreaId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DatabaseColumnId",
                table: "CRFQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Households_EnumerationAreaId",
                table: "Households",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_DatabaseColumnId",
                table: "CRFQuestions",
                column: "DatabaseColumnId");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_ParentQuestionId",
                table: "CRFQuestions",
                column: "ParentQuestionId",
                principalTable: "CRFQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_DatabaseColumnId",
                table: "CRFQuestions",
                column: "DatabaseColumnId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_EnumerationAreas_EnumerationAreaId",
                table: "Households",
                column: "EnumerationAreaId",
                principalTable: "EnumerationAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_ParentQuestionId",
                table: "CRFQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_EnumerationAreas_EnumerationAreaId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_EnumerationAreaId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_CRFQuestions_DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "EnumerationAreaId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.RenameColumn(
                name: "ParentQuestionId",
                table: "CRFQuestions",
                newName: "SkipQuestionId");

            migrationBuilder.RenameIndex(
                name: "IX_CRFQuestions_ParentQuestionId",
                table: "CRFQuestions",
                newName: "IX_CRFQuestions_SkipQuestionId");

            migrationBuilder.AddColumn<string>(
                name: "DatabaseColumn",
                table: "CRFQuestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_CRFQuestions_SkipQuestionId",
                table: "CRFQuestions",
                column: "SkipQuestionId",
                principalTable: "CRFQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
