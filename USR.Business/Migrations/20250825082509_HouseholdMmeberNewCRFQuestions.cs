using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdMmeberNewCRFQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentId",
                table: "ThirdPartyHouseholdMembers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
