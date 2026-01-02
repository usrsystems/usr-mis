using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddDistrictIdToPartnerUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DistrictId",
                table: "PartnerUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerUsers_DistrictId",
                table: "PartnerUsers",
                column: "DistrictId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartnerUsers_Districts_DistrictId",
                table: "PartnerUsers",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartnerUsers_Districts_DistrictId",
                table: "PartnerUsers");

            migrationBuilder.DropIndex(
                name: "IX_PartnerUsers_DistrictId",
                table: "PartnerUsers");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "PartnerUsers");
        }
    }
}
