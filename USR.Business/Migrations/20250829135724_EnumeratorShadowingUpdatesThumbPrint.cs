using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorShadowingUpdatesThumbPrint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
