using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SupervisorFeeddback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HouseholdServices_HouseholdId",
                table: "HouseholdServices");

            migrationBuilder.AddColumn<string>(
                name: "AppBuild",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppVersion",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeviceId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SupervisedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerPrintJPEGImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintWSQImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HandTypeId = table.Column<int>(type: "int", nullable: false),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_SystemCodeDetails_HandTypeId",
                        column: x => x.HandTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_HouseholdId",
                table: "HouseholdServices",
                column: "HouseholdId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_DeviceId",
                table: "Households",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_SupervisorId",
                table: "Households",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_FingerTypeId",
                table: "MemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_HandTypeId",
                table: "MemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_HouseholdMemberId",
                table: "MemberFingerPrints",
                column: "HouseholdMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_Devices_DeviceId",
                table: "Households",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_Enumerators_SupervisorId",
                table: "Households",
                column: "SupervisorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_Devices_DeviceId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_Enumerators_SupervisorId",
                table: "Households");

            migrationBuilder.DropTable(
                name: "MemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdServices_HouseholdId",
                table: "HouseholdServices");

            migrationBuilder.DropIndex(
                name: "IX_Households_DeviceId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_SupervisorId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "AppBuild",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "AppVersion",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisedOn",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "Households");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_HouseholdId",
                table: "HouseholdServices",
                column: "HouseholdId");
        }
    }
}
