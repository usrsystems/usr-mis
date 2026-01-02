using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class OptionsTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_ResponseOptionId",
                table: "CRFQuestions");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_SystemCodes_ResponseOptionId",
                table: "CRFQuestions",
                column: "ResponseOptionId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CRFQuestions_SystemCodes_ResponseOptionId",
                table: "CRFQuestions");

            migrationBuilder.AddForeignKey(
                name: "FK_CRFQuestions_SystemCodeDetails_ResponseOptionId",
                table: "CRFQuestions",
                column: "ResponseOptionId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
