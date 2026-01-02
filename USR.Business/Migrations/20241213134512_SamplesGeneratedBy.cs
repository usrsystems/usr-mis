using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SamplesGeneratedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GeneratedById",
                table: "ThirdPartySampleHeaders",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GeneratedOn",
                table: "ThirdPartySampleHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_GeneratedById",
                table: "ThirdPartySampleHeaders",
                column: "GeneratedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleHeaders_AspNetUsers_GeneratedById",
                table: "ThirdPartySampleHeaders",
                column: "GeneratedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleHeaders_AspNetUsers_GeneratedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleHeaders_GeneratedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropColumn(
                name: "GeneratedById",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropColumn(
                name: "GeneratedOn",
                table: "ThirdPartySampleHeaders");
        }
    }
}
