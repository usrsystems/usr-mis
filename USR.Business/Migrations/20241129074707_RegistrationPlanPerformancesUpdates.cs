using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationPlanPerformancesUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "RegistrationPlanPerformances",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "RegistrationPlanPerformances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "RegistrationPlanPerformances",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "RegistrationPlanPerformances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanPerformances_CreatedById",
                table: "RegistrationPlanPerformances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanPerformances_ModifiedById",
                table: "RegistrationPlanPerformances",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanPerformances_AspNetUsers_CreatedById",
                table: "RegistrationPlanPerformances",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanPerformances_AspNetUsers_ModifiedById",
                table: "RegistrationPlanPerformances",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanPerformances_AspNetUsers_CreatedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanPerformances_AspNetUsers_ModifiedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanPerformances_CreatedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanPerformances_ModifiedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "RegistrationPlanPerformances");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "RegistrationPlanPerformances");
        }
    }
}
