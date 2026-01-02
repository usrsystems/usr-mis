using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PartnerDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "PartnerProgrammes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerProgrammes_PartnerId",
                table: "PartnerProgrammes",
                column: "PartnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartnerProgrammes_Partners_PartnerId",
                table: "PartnerProgrammes",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartnerProgrammes_Partners_PartnerId",
                table: "PartnerProgrammes");

            migrationBuilder.DropIndex(
                name: "IX_PartnerProgrammes_PartnerId",
                table: "PartnerProgrammes");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "PartnerProgrammes");
        }
    }
}
