using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_IsLactatingId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "IsLactatingId",
                table: "HouseholdMembers");

            migrationBuilder.AddColumn<int>(
                name: "RegisteredById",
                table: "ThirdPartySampleDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegisteredOn",
                table: "ThirdPartySampleDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_RegisteredById",
                table: "ThirdPartySampleDetails",
                column: "RegisteredById");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleDetails_Enumerators_RegisteredById",
                table: "ThirdPartySampleDetails",
                column: "RegisteredById",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleDetails_Enumerators_RegisteredById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleDetails_RegisteredById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "RegisteredById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "RegisteredOn",
                table: "ThirdPartySampleDetails");

            migrationBuilder.AddColumn<int>(
                name: "IsLactatingId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsLactatingId",
                table: "HouseholdMembers",
                column: "IsLactatingId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "HouseholdMembers",
                column: "IsLactatingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
