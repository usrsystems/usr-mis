using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCommunityFromSelfRegisteredEnumerators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredEnumerators_Communities_CommunityId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropIndex(
                name: "IX_SelfRegisteredEnumerators_CommunityId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropColumn(
                name: "CommunityId",
                table: "SelfRegisteredEnumerators");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommunityId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_CommunityId",
                table: "SelfRegisteredEnumerators",
                column: "CommunityId");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredEnumerators_Communities_CommunityId",
                table: "SelfRegisteredEnumerators",
                column: "CommunityId",
                principalTable: "Communities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
