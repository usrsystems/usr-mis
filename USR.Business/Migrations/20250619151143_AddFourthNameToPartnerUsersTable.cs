using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddFourthNameToPartnerUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Surname",
                table: "PartnerUsers",
                newName: "ThirdName");

            migrationBuilder.RenameColumn(
                name: "MiddleName",
                table: "PartnerUsers",
                newName: "SecondName");

            migrationBuilder.AddColumn<string>(
                name: "FourthName",
                table: "PartnerUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FourthName",
                table: "PartnerUsers");

            migrationBuilder.RenameColumn(
                name: "ThirdName",
                table: "PartnerUsers",
                newName: "Surname");

            migrationBuilder.RenameColumn(
                name: "SecondName",
                table: "PartnerUsers",
                newName: "MiddleName");
        }
    }
}
