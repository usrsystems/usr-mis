using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SyncThirdPartyHouseholdMemberTableWithHouseholdMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers",
                column: "AgriculturalActivityTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers",
                column: "AgriculturalActivityTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AgriculturalActivityTypeId",
                table: "ThirdPartyHouseholdMembers");
        }
    }
}
