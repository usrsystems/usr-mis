using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class VariabilityCheckHeaderDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SampledHeaderId",
                table: "VariabilityCheckHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampledHeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampledHeaderId",
                principalTable: "ThirdPartySampleHeaders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.DropIndex(
                name: "IX_VariabilityCheckHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.DropColumn(
                name: "SampledHeaderId",
                table: "VariabilityCheckHeaders");
        }
    }
}
