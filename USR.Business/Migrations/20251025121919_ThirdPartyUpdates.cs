using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_HouseholdMembers_MemberId",
                table: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.DropColumn(
                name: "FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.AddColumn<int>(
                name: "HasJobAbsentReturnToId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMembers_MemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "MemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMembers_MemberId",
                table: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.DropColumn(
                name: "HasJobAbsentReturnToId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.AddColumn<int>(
                name: "FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_HouseholdMembers_MemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "MemberId",
                principalTable: "HouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "FingerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
