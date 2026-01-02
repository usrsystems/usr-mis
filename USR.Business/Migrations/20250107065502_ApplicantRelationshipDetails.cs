using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantRelationshipDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApplicantRelationship",
                table: "Households",
                newName: "ApplicantRelationshipOther");

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicantRelationshipId",
                table: "Households",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Households_ApplicantRelationshipId",
                table: "Households",
                column: "ApplicantRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodes_ApplicantRelationshipId",
                table: "Households",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodes_ApplicantRelationshipId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_ApplicantRelationshipId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantRelationshipId",
                table: "Households");

            migrationBuilder.RenameColumn(
                name: "ApplicantRelationshipOther",
                table: "Households",
                newName: "ApplicantRelationship");

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
