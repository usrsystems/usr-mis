using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnrolmentReasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExitReasonId",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_ExitReasonId",
                table: "HouseholdEnrolments",
                column: "ExitReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId",
                table: "HouseholdEnrolments",
                column: "ExitReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_ExitReasonId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "ExitReasonId",
                table: "HouseholdEnrolments");
        }
    }
}
