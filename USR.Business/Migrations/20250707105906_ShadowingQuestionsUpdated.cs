using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ShadowingQuestionsUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_Households_HouseholdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_HouseholdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "HouseholdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<string>(
                name: "UniqueHouseholdId",
                table: "EnumeratorShadowingCheckLists",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UniqueHouseholdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<int>(
                name: "HouseholdId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_HouseholdId",
                table: "EnumeratorShadowingCheckLists",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists",
                column: "SupervisorAssessmentRatingId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_Households_HouseholdId",
                table: "EnumeratorShadowingCheckLists",
                column: "HouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists",
                column: "SupervisorAssessmentRatingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
