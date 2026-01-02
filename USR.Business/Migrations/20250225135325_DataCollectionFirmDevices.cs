using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DataCollectionFirmDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThirdPartyFirmDevices");

            migrationBuilder.CreateTable(
                name: "DataCollectionFirmDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    IssuedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToBeReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataCollectionFirmDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataCollectionFirmDevices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataCollectionFirmDevices_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataCollectionFirmDevices_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataCollectionFirmDevices_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataCollectionFirmDevices_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_CreatedById",
                table: "DataCollectionFirmDevices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_DeviceId",
                table: "DataCollectionFirmDevices",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_ModifiedById",
                table: "DataCollectionFirmDevices",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_PartnerId",
                table: "DataCollectionFirmDevices",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_StatusId",
                table: "DataCollectionFirmDevices",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataCollectionFirmDevices");

            migrationBuilder.CreateTable(
                name: "ThirdPartyFirmDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssuedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToBeReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyFirmDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyFirmDevices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyFirmDevices_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyFirmDevices_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyFirmDevices_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyFirmDevices_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyFirmDevices_CreatedById",
                table: "ThirdPartyFirmDevices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyFirmDevices_DeviceId",
                table: "ThirdPartyFirmDevices",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyFirmDevices_ModifiedById",
                table: "ThirdPartyFirmDevices",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyFirmDevices_PartnerId",
                table: "ThirdPartyFirmDevices",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyFirmDevices_StatusId",
                table: "ThirdPartyFirmDevices",
                column: "StatusId");
        }
    }
}
