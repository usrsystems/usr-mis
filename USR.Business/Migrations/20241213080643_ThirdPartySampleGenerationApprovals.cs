using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartySampleGenerationApprovals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "ThirdPartySampleHeaders",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedOn",
                table: "ThirdPartySampleHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_ApprovedById",
                table: "ThirdPartySampleHeaders",
                column: "ApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleHeaders_AspNetUsers_ApprovedById",
                table: "ThirdPartySampleHeaders",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleHeaders_AspNetUsers_ApprovedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleHeaders_ApprovedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropColumn(
                name: "ApprovedOn",
                table: "ThirdPartySampleHeaders");
        }
    }
}
