using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewFamilityTreeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ParentNodeUniqueId",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RelationshipToHeadId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_RelationshipToHeadId",
                table: "HouseholdMembers",
                column: "RelationshipToHeadId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_RelationshipToHeadId",
                table: "HouseholdMembers",
                column: "RelationshipToHeadId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_RelationshipToHeadId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_RelationshipToHeadId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "ParentNodeUniqueId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "RelationshipToHeadId",
                table: "HouseholdMembers");
        }
    }
}
