using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddClusterDistrictCommunityStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "ClusterDistrictCommunities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_StatusId",
                table: "ClusterDistrictCommunities",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClusterDistrictCommunities_SystemCodeDetails_StatusId",
                table: "ClusterDistrictCommunities",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClusterDistrictCommunities_SystemCodeDetails_StatusId",
                table: "ClusterDistrictCommunities");

            migrationBuilder.DropIndex(
                name: "IX_ClusterDistrictCommunities_StatusId",
                table: "ClusterDistrictCommunities");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "ClusterDistrictCommunities");
        }
    }
}
