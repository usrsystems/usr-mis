using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PartnerDetailsEnumerators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "Enumerators",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_PartnerId",
                table: "Enumerators",
                column: "PartnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enumerators_Partners_PartnerId",
                table: "Enumerators",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_Partners_PartnerId",
                table: "Enumerators");

            migrationBuilder.DropIndex(
                name: "IX_Enumerators_PartnerId",
                table: "Enumerators");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "Enumerators");
        }
    }
}
