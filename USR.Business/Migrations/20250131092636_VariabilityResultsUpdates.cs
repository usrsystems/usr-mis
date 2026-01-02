using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class VariabilityResultsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityVariablesResults_VariabilityCheckDetails_VariabilityCheckDetailId",
                table: "VariabilityVariablesResults");

            migrationBuilder.RenameColumn(
                name: "VariabilityCheckDetailId",
                table: "VariabilityVariablesResults",
                newName: "HeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_VariabilityVariablesResults_VariabilityCheckDetailId",
                table: "VariabilityVariablesResults",
                newName: "IX_VariabilityVariablesResults_HeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityVariablesResults_VariabilityCheckHeaders_HeaderId",
                table: "VariabilityVariablesResults",
                column: "HeaderId",
                principalTable: "VariabilityCheckHeaders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityVariablesResults_VariabilityCheckHeaders_HeaderId",
                table: "VariabilityVariablesResults");

            migrationBuilder.RenameColumn(
                name: "HeaderId",
                table: "VariabilityVariablesResults",
                newName: "VariabilityCheckDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_VariabilityVariablesResults_HeaderId",
                table: "VariabilityVariablesResults",
                newName: "IX_VariabilityVariablesResults_VariabilityCheckDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityVariablesResults_VariabilityCheckDetails_VariabilityCheckDetailId",
                table: "VariabilityVariablesResults",
                column: "VariabilityCheckDetailId",
                principalTable: "VariabilityCheckDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
