using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeviceStatisticsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppBuild",
                table: "SupervisorDeviceHouseholdsStatistics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppVersion",
                table: "SupervisorDeviceHouseholdsStatistics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppBuild",
                table: "EnumeratorDeviceHouseholdsStatistics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppVersion",
                table: "EnumeratorDeviceHouseholdsStatistics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_EnumerationAreaId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_EnumeratorId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_SupervisorId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_EnumerationAreaId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_EnumeratorId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_Devices_DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_EnumerationAreas_EnumerationAreaId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "EnumerationAreaId",
                principalTable: "EnumerationAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_Enumerators_EnumeratorId",
                table: "EnumeratorDeviceHouseholdsStatistics",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_EnumerationAreas_EnumerationAreaId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "EnumerationAreaId",
                principalTable: "EnumerationAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Enumerators_EnumeratorId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Enumerators_SupervisorId",
                table: "SupervisorDeviceHouseholdsStatistics",
                column: "SupervisorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_Devices_DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_EnumerationAreas_EnumerationAreaId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDeviceHouseholdsStatistics_Enumerators_EnumeratorId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_EnumerationAreas_EnumerationAreaId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Enumerators_EnumeratorId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropForeignKey(
                name: "FK_SupervisorDeviceHouseholdsStatistics_Enumerators_SupervisorId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_EnumerationAreaId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_EnumeratorId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_SupervisorDeviceHouseholdsStatistics_SupervisorId",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_EnumerationAreaId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorDeviceHouseholdsStatistics_EnumeratorId",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "AppBuild",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "AppVersion",
                table: "SupervisorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "AppBuild",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "AppVersion",
                table: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "EnumeratorDeviceHouseholdsStatistics");
        }
    }
}
