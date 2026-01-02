using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddDistrictPlanChangesApproverFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalRemarks",
                table: "DistrictPlanQAChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "DistrictPlanQAChanges",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedOn",
                table: "DistrictPlanQAChanges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "DistrictPlanQAChanges",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "DistrictPlanQAChanges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalRemarks",
                table: "DistrictPlanChanges",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedById",
                table: "DistrictPlanChanges",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedOn",
                table: "DistrictPlanChanges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "DistrictPlanChanges",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "DistrictPlanChanges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanQAChanges_ApprovedById",
                table: "DistrictPlanQAChanges",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanQAChanges_CreatedById",
                table: "DistrictPlanQAChanges",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanChanges_ApprovedById",
                table: "DistrictPlanChanges",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictPlanChanges_CreatedById",
                table: "DistrictPlanChanges",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DistrictPlanChanges_AspNetUsers_ApprovedById",
                table: "DistrictPlanChanges",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DistrictPlanChanges_AspNetUsers_CreatedById",
                table: "DistrictPlanChanges",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DistrictPlanQAChanges_AspNetUsers_ApprovedById",
                table: "DistrictPlanQAChanges",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DistrictPlanQAChanges_AspNetUsers_CreatedById",
                table: "DistrictPlanQAChanges",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DistrictPlanChanges_AspNetUsers_ApprovedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropForeignKey(
                name: "FK_DistrictPlanChanges_AspNetUsers_CreatedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropForeignKey(
                name: "FK_DistrictPlanQAChanges_AspNetUsers_ApprovedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropForeignKey(
                name: "FK_DistrictPlanQAChanges_AspNetUsers_CreatedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropIndex(
                name: "IX_DistrictPlanQAChanges_ApprovedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropIndex(
                name: "IX_DistrictPlanQAChanges_CreatedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropIndex(
                name: "IX_DistrictPlanChanges_ApprovedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropIndex(
                name: "IX_DistrictPlanChanges_CreatedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropColumn(
                name: "ApprovalRemarks",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropColumn(
                name: "ApprovedOn",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "DistrictPlanQAChanges");

            migrationBuilder.DropColumn(
                name: "ApprovalRemarks",
                table: "DistrictPlanChanges");

            migrationBuilder.DropColumn(
                name: "ApprovedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropColumn(
                name: "ApprovedOn",
                table: "DistrictPlanChanges");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "DistrictPlanChanges");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "DistrictPlanChanges");
        }
    }
}
