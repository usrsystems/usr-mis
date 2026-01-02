using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CompleteEnrolmentUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "DistrictId1",
                table: "HouseholdEnrolments");

            migrationBuilder.AlterColumn<int>(
                name: "DistrictId",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_DistrictId",
                table: "HouseholdEnrolments",
                column: "DistrictId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId",
                table: "HouseholdEnrolments",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_DistrictId",
                table: "HouseholdEnrolments");

            migrationBuilder.AlterColumn<string>(
                name: "DistrictId",
                table: "HouseholdEnrolments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DistrictId1",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_DistrictId1",
                table: "HouseholdEnrolments",
                column: "DistrictId1");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_Districts_DistrictId1",
                table: "HouseholdEnrolments",
                column: "DistrictId1",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
