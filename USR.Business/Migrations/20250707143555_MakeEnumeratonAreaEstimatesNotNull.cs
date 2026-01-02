using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class MakeEnumeratonAreaEstimatesNotNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProposedNoOfTeams",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedPopulation",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "EnumerationAreaClosures",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaClosures_SupervisorId",
                table: "EnumerationAreaClosures",
                column: "SupervisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreaClosures_Enumerators_SupervisorId",
                table: "EnumerationAreaClosures",
                column: "SupervisorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreaClosures_Enumerators_SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreaClosures_SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.AlterColumn<int>(
                name: "ProposedNoOfTeams",
                table: "EnumerationAreas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedPopulation",
                table: "EnumerationAreas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
