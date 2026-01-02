using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SLAUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grievances_SystemCodeDetails_GrievanceCategoryId",
                table: "Grievances");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateReceived",
                table: "Grievances",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Grievances_GrievanceCategories_GrievanceCategoryId",
                table: "Grievances",
                column: "GrievanceCategoryId",
                principalTable: "GrievanceCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grievances_GrievanceCategories_GrievanceCategoryId",
                table: "Grievances");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateReceived",
                table: "Grievances",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddForeignKey(
                name: "FK_Grievances_SystemCodeDetails_GrievanceCategoryId",
                table: "Grievances",
                column: "GrievanceCategoryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
