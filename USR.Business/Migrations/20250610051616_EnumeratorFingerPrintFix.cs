using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorFingerPrintFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FingerCode",
                table: "EnumeratorFingerPrints");

            migrationBuilder.AddColumn<int>(
                name: "FingerCodeId",
                table: "EnumeratorFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorFingerPrints_FingerCodeId",
                table: "EnumeratorFingerPrints",
                column: "FingerCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerCodeId",
                table: "EnumeratorFingerPrints",
                column: "FingerCodeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerCodeId",
                table: "EnumeratorFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorFingerPrints_FingerCodeId",
                table: "EnumeratorFingerPrints");

            migrationBuilder.DropColumn(
                name: "FingerCodeId",
                table: "EnumeratorFingerPrints");

            migrationBuilder.AddColumn<string>(
                name: "FingerCode",
                table: "EnumeratorFingerPrints",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
