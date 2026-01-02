using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantTRlationshipIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
