using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdUSRDatabaseUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId",
                table: "UsrHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_UsrHouseholds_CommunityValidationListId",
                table: "UsrHouseholds");

            migrationBuilder.DropColumn(
                name: "CommunityValidationListId",
                table: "UsrHouseholds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommunityValidationListId",
                table: "UsrHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsrHouseholds_CommunityValidationListId",
                table: "UsrHouseholds",
                column: "CommunityValidationListId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId",
                table: "UsrHouseholds",
                column: "CommunityValidationListId",
                principalTable: "CommunityValidationLists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
