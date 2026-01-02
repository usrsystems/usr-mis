using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeviceBlacklistingAndApiLevels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "APILevel",
                table: "Devices");

            migrationBuilder.AddColumn<int>(
                name: "APILevelId",
                table: "Devices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReasonForBlackListingId",
                table: "Devices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_APILevelId",
                table: "Devices",
                column: "APILevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_ReasonForBlackListingId",
                table: "Devices",
                column: "ReasonForBlackListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_SystemCodeDetails_APILevelId",
                table: "Devices",
                column: "APILevelId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_SystemCodeDetails_ReasonForBlackListingId",
                table: "Devices",
                column: "ReasonForBlackListingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devices_SystemCodeDetails_APILevelId",
                table: "Devices");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_SystemCodeDetails_ReasonForBlackListingId",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_APILevelId",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_ReasonForBlackListingId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "APILevelId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "ReasonForBlackListingId",
                table: "Devices");

            migrationBuilder.AddColumn<string>(
                name: "APILevel",
                table: "Devices",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
