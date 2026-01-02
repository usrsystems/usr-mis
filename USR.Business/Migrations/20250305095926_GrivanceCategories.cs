using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class GrivanceCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId",
                table: "GrievanceCategoryTasks");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "GrievanceCategories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_GrievanceCategoryTasks_GrievanceCategories_CategoryId",
                table: "GrievanceCategoryTasks",
                column: "CategoryId",
                principalTable: "GrievanceCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GrievanceCategoryTasks_GrievanceCategories_CategoryId",
                table: "GrievanceCategoryTasks");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "GrievanceCategories");

            migrationBuilder.AddForeignKey(
                name: "FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId",
                table: "GrievanceCategoryTasks",
                column: "CategoryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
