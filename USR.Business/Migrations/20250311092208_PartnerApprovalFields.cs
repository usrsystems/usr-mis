using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PartnerApprovalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PartnerApprovedById",
                table: "Households",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PartnerApprovedOn",
                table: "Households",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartnerApproverComments",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_PartnerApprovedById",
                table: "Households",
                column: "PartnerApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_AspNetUsers_PartnerApprovedById",
                table: "Households",
                column: "PartnerApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_AspNetUsers_PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApprovedById",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApprovedOn",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerApproverComments",
                table: "Households");
        }
    }
}
