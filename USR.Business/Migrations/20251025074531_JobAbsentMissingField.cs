using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class JobAbsentMissingField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HasJobAbsentReturnToId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasJobAbsentReturnToId",
                table: "HouseholdMembers",
                column: "HasJobAbsentReturnToId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasJobAbsentReturnToId",
                table: "HouseholdMembers",
                column: "HasJobAbsentReturnToId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasJobAbsentReturnToId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_HasJobAbsentReturnToId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "HasJobAbsentReturnToId",
                table: "HouseholdMembers");
        }
    }
}
