using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToPartnerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerUsers_UserId",
                table: "PartnerUsers");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerUsers_UserId_PartnerId",
                table: "PartnerUsers",
                columns: new[] { "UserId", "PartnerId" },
                unique: true,
                filter: "[UserId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerUsers_UserId_PartnerId",
                table: "PartnerUsers");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerUsers_UserId",
                table: "PartnerUsers",
                column: "UserId");
        }
    }
}
