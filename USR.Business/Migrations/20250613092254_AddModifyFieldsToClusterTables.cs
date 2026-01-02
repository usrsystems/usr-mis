using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddModifyFieldsToClusterTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "ClusterDistricts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClusterDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "ClusterDistrictCommunities",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClusterDistrictCommunities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_ModifiedById",
                table: "ClusterDistricts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_ModifiedById",
                table: "ClusterDistrictCommunities",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ClusterDistrictCommunities_AspNetUsers_ModifiedById",
                table: "ClusterDistrictCommunities",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClusterDistricts_AspNetUsers_ModifiedById",
                table: "ClusterDistricts",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClusterDistrictCommunities_AspNetUsers_ModifiedById",
                table: "ClusterDistrictCommunities");

            migrationBuilder.DropForeignKey(
                name: "FK_ClusterDistricts_AspNetUsers_ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropIndex(
                name: "IX_ClusterDistricts_ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropIndex(
                name: "IX_ClusterDistrictCommunities_ModifiedById",
                table: "ClusterDistrictCommunities");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "ClusterDistrictCommunities");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClusterDistrictCommunities");
        }
    }
}
