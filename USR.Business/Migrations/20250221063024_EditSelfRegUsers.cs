using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EditSelfRegUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_StatusId",
                table: "SelfRegisteredEnumerators",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredEnumerators_SystemCodeDetails_StatusId",
                table: "SelfRegisteredEnumerators",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredEnumerators_SystemCodeDetails_StatusId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropIndex(
                name: "IX_SelfRegisteredEnumerators_StatusId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "SelfRegisteredEnumerators");
        }
    }
}
