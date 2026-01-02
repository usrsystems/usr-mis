using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddCreateFieldsOnThirdPartySampleDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "ThirdPartySampleDetails",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThirdPartySampleDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseholdHead",
                table: "ThirdPartyRegistrationErrorLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleDetails_CreatedById",
                table: "ThirdPartySampleDetails",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleDetails_AspNetUsers_CreatedById",
                table: "ThirdPartySampleDetails",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleDetails_AspNetUsers_CreatedById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleDetails_CreatedById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThirdPartySampleDetails");

            migrationBuilder.DropColumn(
                name: "HouseholdHead",
                table: "ThirdPartyRegistrationErrorLogs");
        }
    }
}
