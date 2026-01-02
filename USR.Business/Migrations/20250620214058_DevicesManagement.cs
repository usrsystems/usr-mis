using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DevicesManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDevices_DataCollectionFirmDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices");

            migrationBuilder.RenameColumn(
                name: "DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                newName: "DeviceId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                newName: "IX_EnumeratorDevices_DeviceId");

            migrationBuilder.AddColumn<string>(
                name: "AssetPhoto",
                table: "HouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsAltitude",
                table: "HouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLatitude",
                table: "HouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLongitude",
                table: "HouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_Devices_DeviceId",
                table: "EnumeratorDevices",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDevices_Devices_DeviceId",
                table: "EnumeratorDevices");

            migrationBuilder.DropColumn(
                name: "AssetPhoto",
                table: "HouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsAltitude",
                table: "HouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsLatitude",
                table: "HouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsLongitude",
                table: "HouseholdAssets");

            migrationBuilder.RenameColumn(
                name: "DeviceId",
                table: "EnumeratorDevices",
                newName: "DataCollectionFirmDeviceId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorDevices_DeviceId",
                table: "EnumeratorDevices",
                newName: "IX_EnumeratorDevices_DataCollectionFirmDeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_DataCollectionFirmDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                column: "DataCollectionFirmDeviceId",
                principalTable: "DataCollectionFirmDevices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
