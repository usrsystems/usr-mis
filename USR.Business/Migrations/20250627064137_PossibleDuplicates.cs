using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PossibleDuplicates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PossibleDuplicateId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_PossibleDuplicateId",
                table: "Households",
                column: "PossibleDuplicateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_PossibleDuplicateId",
                table: "Households",
                column: "PossibleDuplicateId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_PossibleDuplicateId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_PossibleDuplicateId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PossibleDuplicateId",
                table: "Households");
        }
    }
}
