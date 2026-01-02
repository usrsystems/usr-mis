using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class TrackingHeaderDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TrackingDetailId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrackingDetailId",
                table: "HouseholdRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RegistrationTrackingHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PrintedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PrintedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationTrackingHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingHeaders_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingHeaders_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingHeaders_AspNetUsers_PrintedById",
                        column: x => x.PrintedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingHeaders_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingHeaders_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationTrackingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingHeaderId = table.Column<int>(type: "int", nullable: false),
                    TrackingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    GeneratedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationTrackingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingDetails_RegistrationTrackingHeaders_TrackingHeaderId",
                        column: x => x.TrackingHeaderId,
                        principalTable: "RegistrationTrackingHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationTrackingDetails_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Households_TrackingDetailId",
                table: "Households",
                column: "TrackingDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_TrackingDetailId",
                table: "HouseholdRegistrations",
                column: "TrackingDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingDetails_StatusId",
                table: "RegistrationTrackingDetails",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingDetails_TrackingHeaderId",
                table: "RegistrationTrackingDetails",
                column: "TrackingHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_CreatedById",
                table: "RegistrationTrackingHeaders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_DistrictId",
                table: "RegistrationTrackingHeaders",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_ModifiedById",
                table: "RegistrationTrackingHeaders",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_PrintedById",
                table: "RegistrationTrackingHeaders",
                column: "PrintedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_StatusId",
                table: "RegistrationTrackingHeaders",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdRegistrations_RegistrationTrackingDetails_TrackingDetailId",
                table: "HouseholdRegistrations",
                column: "TrackingDetailId",
                principalTable: "RegistrationTrackingDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_RegistrationTrackingDetails_TrackingDetailId",
                table: "Households",
                column: "TrackingDetailId",
                principalTable: "RegistrationTrackingDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdRegistrations_RegistrationTrackingDetails_TrackingDetailId",
                table: "HouseholdRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_RegistrationTrackingDetails_TrackingDetailId",
                table: "Households");

            migrationBuilder.DropTable(
                name: "RegistrationTrackingDetails");

            migrationBuilder.DropTable(
                name: "RegistrationTrackingHeaders");

            migrationBuilder.DropIndex(
                name: "IX_Households_TrackingDetailId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdRegistrations_TrackingDetailId",
                table: "HouseholdRegistrations");

            migrationBuilder.DropColumn(
                name: "TrackingDetailId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "TrackingDetailId",
                table: "HouseholdRegistrations");
        }
    }
}
