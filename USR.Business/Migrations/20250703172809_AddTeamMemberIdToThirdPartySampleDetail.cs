using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamMemberIdToThirdPartySampleDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails",
                column: "EnumerationTeamMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleDetails_EnumerationTeamMembers_EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails",
                column: "EnumerationTeamMemberId",
                principalTable: "EnumerationTeamMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleDetails_EnumerationTeamMembers_EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleDetails_EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "EnumerationTeamMemberId",
                table: "ThirdPartySampleDetails");
        }
    }
}
