using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DevicePositionAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "StatusChangedById",
                table: "SelfRegisteredPartners",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "DevicePositions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    Longitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Altitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Accuracy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    DeviceTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevicePositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DevicePositions_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DevicePositions_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_DistrictId",
                table: "SelfRegisteredPartners",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_StatusChangedById",
                table: "SelfRegisteredPartners",
                column: "StatusChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_DevicePositions_DeviceId",
                table: "DevicePositions",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DevicePositions_EnumeratorId",
                table: "DevicePositions",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_StatusChangedById",
                table: "SelfRegisteredPartners",
                column: "StatusChangedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_Districts_DistrictId",
                table: "SelfRegisteredPartners",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_StatusChangedById",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_Districts_DistrictId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropTable(
                name: "DevicePositions");

            migrationBuilder.DropIndex(
                name: "IX_SelfRegisteredPartners_DistrictId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropIndex(
                name: "IX_SelfRegisteredPartners_StatusChangedById",
                table: "SelfRegisteredPartners");

            migrationBuilder.AlterColumn<string>(
                name: "StatusChangedById",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
