using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ShadowingMigrationUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffortToGetPhoneNumber",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<int>(
                name: "EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists",
                column: "EffortToGetPhoneNumberId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists",
                column: "EffortToGetPhoneNumberId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "EffortToGetPhoneNumberId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<string>(
                name: "EffortToGetPhoneNumber",
                table: "EnumeratorShadowingCheckLists",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
