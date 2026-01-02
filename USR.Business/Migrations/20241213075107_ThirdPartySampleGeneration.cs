using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartySampleGeneration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_Households_HouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "HouseholdId",
                table: "ThirdPartyHouseholds",
                newName: "ThirdPartySampleDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_ThirdPartySampleDetailId");

            migrationBuilder.CreateTable(
                name: "ThirdPartySampleHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartySampleHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleHeaders_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleHeaders_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleHeaders_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleHeaders_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartySampleDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeaderId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartySampleDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleDetails_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleDetails_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleDetails_ThirdPartySampleHeaders_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "ThirdPartySampleHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartySampleLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeaderId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartySampleLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleLocations_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleLocations_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartySampleLocations_ThirdPartySampleHeaders_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "ThirdPartySampleHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_HeaderId",
                table: "ThirdPartySampleDetails",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_HouseholdId",
                table: "ThirdPartySampleDetails",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_StatusId",
                table: "ThirdPartySampleDetails",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_CreatedById",
                table: "ThirdPartySampleHeaders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_ModifiedById",
                table: "ThirdPartySampleHeaders",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_PartnerId",
                table: "ThirdPartySampleHeaders",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_StatusId",
                table: "ThirdPartySampleHeaders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleLocations_CommunityId",
                table: "ThirdPartySampleLocations",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleLocations_DistrictId",
                table: "ThirdPartySampleLocations",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleLocations_HeaderId",
                table: "ThirdPartySampleLocations",
                column: "HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_ThirdPartySampleDetails_ThirdPartySampleDetailId",
                table: "ThirdPartyHouseholds",
                column: "ThirdPartySampleDetailId",
                principalTable: "ThirdPartySampleDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_ThirdPartySampleDetails_ThirdPartySampleDetailId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropTable(
                name: "ThirdPartySampleDetails");

            migrationBuilder.DropTable(
                name: "ThirdPartySampleLocations");

            migrationBuilder.DropTable(
                name: "ThirdPartySampleHeaders");

            migrationBuilder.RenameColumn(
                name: "ThirdPartySampleDetailId",
                table: "ThirdPartyHouseholds",
                newName: "HouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholds_ThirdPartySampleDetailId",
                table: "ThirdPartyHouseholds",
                newName: "IX_ThirdPartyHouseholds_HouseholdId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_Households_HouseholdId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
