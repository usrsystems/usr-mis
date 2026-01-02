using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeviceUpdatesStatistics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "DeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Devices_DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Devices_DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "SupervisorDeviceHouseholdsStatistics");
        }
    }
}
