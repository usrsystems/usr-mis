using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRFRandomQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.DropIndex(
                name: "IX_CRFQuestions_DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.DropColumn(
                name: "DatabaseColumnId",
                table: "CRFQuestions");

            migrationBuilder.AddColumn<string>(
                name: "DatabaseColumn",
                table: "CRFQuestions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatabaseColumn",
                table: "CRFQuestions");

            migrationBuilder.AddColumn<int>(
                name: "DatabaseColumnId",
                table: "CRFQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CRFQuestions_DatabaseColumnId",
                table: "CRFQuestions",
                column: "DatabaseColumnId");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_DatabaseColumnId",
                table: "CRFQuestions",
                column: "DatabaseColumnId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
