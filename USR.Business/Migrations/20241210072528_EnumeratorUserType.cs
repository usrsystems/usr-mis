using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorUserType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserTypeId",
                table: "Enumerators",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_UserTypeId",
                table: "Enumerators",
                column: "UserTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enumerators_SystemCodeDetails_UserTypeId",
                table: "Enumerators",
                column: "UserTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_SystemCodeDetails_UserTypeId",
                table: "Enumerators");

            migrationBuilder.DropIndex(
                name: "IX_Enumerators_UserTypeId",
                table: "Enumerators");

            migrationBuilder.DropColumn(
                name: "UserTypeId",
                table: "Enumerators");
        }
    }
}
