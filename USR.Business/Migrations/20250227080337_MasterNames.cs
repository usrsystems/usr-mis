using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class MasterNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LanguageId",
                table: "MasterNames",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterNames_LanguageId",
                table: "MasterNames",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterNames_SystemCodeDetails_LanguageId",
                table: "MasterNames",
                column: "LanguageId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterNames_SystemCodeDetails_LanguageId",
                table: "MasterNames");

            migrationBuilder.DropIndex(
                name: "IX_MasterNames_LanguageId",
                table: "MasterNames");

            migrationBuilder.DropColumn(
                name: "LanguageId",
                table: "MasterNames");
        }
    }
}
