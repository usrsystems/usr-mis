using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorFingerPrintFix2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerCodeId",
                table: "EnumeratorFingerPrints");

            migrationBuilder.RenameColumn(
                name: "FingerCodeId",
                table: "EnumeratorFingerPrints",
                newName: "FingerTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorFingerPrints_FingerCodeId",
                table: "EnumeratorFingerPrints",
                newName: "IX_EnumeratorFingerPrints_FingerTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "EnumeratorFingerPrints",
                column: "FingerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "EnumeratorFingerPrints");

            migrationBuilder.RenameColumn(
                name: "FingerTypeId",
                table: "EnumeratorFingerPrints",
                newName: "FingerCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorFingerPrints_FingerTypeId",
                table: "EnumeratorFingerPrints",
                newName: "IX_EnumeratorFingerPrints_FingerCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorFingerPrints_SystemCodeDetails_FingerCodeId",
                table: "EnumeratorFingerPrints",
                column: "FingerCodeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
