using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class NewQuestionsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "Score",
                table: "HWSScores",
                type: "real",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "YearsDisplacedId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_YearsDisplacedId",
                table: "HouseholdCharacteristics",
                column: "YearsDisplacedId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "HouseholdCharacteristics",
                column: "YearsDisplacedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_YearsDisplacedId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "YearsDisplacedId",
                table: "HouseholdCharacteristics");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                table: "HWSScores",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");
        }
    }
}
