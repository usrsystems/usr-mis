using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanClusterIdToPlanDistrictsTableAndEASecurityStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SecurityStatusId",
                table: "EnumerationAreas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_SecurityStatusId",
                table: "EnumerationAreas",
                column: "SecurityStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_SystemCodeDetails_SecurityStatusId",
                table: "EnumerationAreas",
                column: "SecurityStatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_SystemCodeDetails_SecurityStatusId",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_SecurityStatusId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "SecurityStatusId",
                table: "EnumerationAreas");
        }
    }
}
