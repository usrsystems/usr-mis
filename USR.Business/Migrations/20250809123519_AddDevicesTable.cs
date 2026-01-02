using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddDevicesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VariabilityCheckHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.CreateTable(
                name: "MasterDevicesImport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Records = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDevicesImport", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDevicesImport_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MasterDevicesImport_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MasterDevicesImport_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MasterDevicesImport_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampleHeaderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDevicesImport_ApprovedById",
                table: "MasterDevicesImport",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDevicesImport_CreatedById",
                table: "MasterDevicesImport",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDevicesImport_ModifiedById",
                table: "MasterDevicesImport",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDevicesImport_StatusId",
                table: "MasterDevicesImport",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterDevicesImport");

            migrationBuilder.DropIndex(
                name: "IX_VariabilityCheckHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampleHeaderId");
        }
    }
}
