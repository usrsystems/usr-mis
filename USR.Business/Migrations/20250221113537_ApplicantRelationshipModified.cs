using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ApplicantRelationshipModified : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsAltitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLatitude",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "StartRegistrationGpsLongitude",
                table: "Households");

            migrationBuilder.AlterColumn<int>(
                name: "IsApplicantHeadId",
                table: "Households",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "PassportPhoto",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PassportPhoto",
                table: "HouseholdMembers");

            migrationBuilder.AlterColumn<int>(
                name: "IsApplicantHeadId",
                table: "Households",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsAltitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLatitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartRegistrationGpsLongitude",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
