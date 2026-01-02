using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class LeveofUrgency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GrievanceCategoryTasks_SystemCodeDetails_UrgencyId",
                table: "GrievanceCategoryTasks");

            migrationBuilder.DropIndex(
                name: "IX_GrievanceCategoryTasks_UrgencyId",
                table: "GrievanceCategoryTasks");

            migrationBuilder.DropColumn(
                name: "UrgencyId",
                table: "GrievanceCategoryTasks");

            migrationBuilder.AddColumn<int>(
                name: "UrgencyId",
                table: "GrievanceCategories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategories_UrgencyId",
                table: "GrievanceCategories",
                column: "UrgencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GrievanceCategories_SystemCodeDetails_UrgencyId",
                table: "GrievanceCategories",
                column: "UrgencyId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GrievanceCategories_SystemCodeDetails_UrgencyId",
                table: "GrievanceCategories");

            migrationBuilder.DropIndex(
                name: "IX_GrievanceCategories_UrgencyId",
                table: "GrievanceCategories");

            migrationBuilder.DropColumn(
                name: "UrgencyId",
                table: "GrievanceCategories");

            migrationBuilder.AddColumn<int>(
                name: "UrgencyId",
                table: "GrievanceCategoryTasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategoryTasks_UrgencyId",
                table: "GrievanceCategoryTasks",
                column: "UrgencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GrievanceCategoryTasks_SystemCodeDetails_UrgencyId",
                table: "GrievanceCategoryTasks",
                column: "UrgencyId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
