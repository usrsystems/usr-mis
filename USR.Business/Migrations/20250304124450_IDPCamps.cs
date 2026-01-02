using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class IDPCamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDevices_Devices_DeviceId",
                table: "EnumeratorDevices");

            migrationBuilder.DropTable(
                name: "IDPs");

            migrationBuilder.RenameColumn(
                name: "DeviceId",
                table: "EnumeratorDevices",
                newName: "DataCollectionFirmDeviceId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorDevices_DeviceId",
                table: "EnumeratorDevices",
                newName: "IX_EnumeratorDevices_DataCollectionFirmDeviceId");

            migrationBuilder.CreateTable(
                name: "IDPCamps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDPCamps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IDPCamps_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IDPCamps_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IDPCamps_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IDPCamps_CreatedById",
                table: "IDPCamps",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_IDPCamps_DistrictId",
                table: "IDPCamps",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_IDPCamps_ModifiedById",
                table: "IDPCamps",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_DataCollectionFirmDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                column: "DataCollectionFirmDeviceId",
                principalTable: "DataCollectionFirmDevices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDevices_DataCollectionFirmDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices");

            migrationBuilder.DropTable(
                name: "IDPCamps");

            migrationBuilder.RenameColumn(
                name: "DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                newName: "DeviceId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorDevices_DataCollectionFirmDeviceId",
                table: "EnumeratorDevices",
                newName: "IX_EnumeratorDevices_DeviceId");

            migrationBuilder.CreateTable(
                name: "IDPs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDPs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IDPs_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IDPs_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IDPs_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IDPs_CreatedById",
                table: "IDPs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_IDPs_DistrictId",
                table: "IDPs",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_IDPs_ModifiedById",
                table: "IDPs",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_Devices_DeviceId",
                table: "EnumeratorDevices",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
