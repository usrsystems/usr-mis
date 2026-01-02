using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FingerPrintMissingReasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropColumn(
                name: "FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "FingerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
