using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SampleHeaderIdModified : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.RenameColumn(
                name: "SampledHeaderId",
                table: "VariabilityCheckHeaders",
                newName: "SampleHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_VariabilityCheckHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders",
                newName: "IX_VariabilityCheckHeaders_SampleHeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampleHeaderId",
                principalTable: "ThirdPartySampleHeaders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders");

            migrationBuilder.RenameColumn(
                name: "SampleHeaderId",
                table: "VariabilityCheckHeaders",
                newName: "SampledHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_VariabilityCheckHeaders_SampleHeaderId",
                table: "VariabilityCheckHeaders",
                newName: "IX_VariabilityCheckHeaders_SampledHeaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId",
                table: "VariabilityCheckHeaders",
                column: "SampledHeaderId",
                principalTable: "ThirdPartySampleHeaders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
