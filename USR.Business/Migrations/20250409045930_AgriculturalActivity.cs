using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AgriculturalActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgriculturalActivityTypeId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_AgriculturalActivityTypeId",
                table: "HouseholdMembers",
                column: "AgriculturalActivityTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AgriculturalActivityTypeId",
                table: "HouseholdMembers",
                column: "AgriculturalActivityTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AgriculturalActivityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_AgriculturalActivityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AgriculturalActivityTypeId",
                table: "HouseholdMembers");
        }
    }
}
