using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddFullFocalPersonNamesToPartnersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContactPersonTelephone",
                table: "Partners",
                newName: "FocalPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "ContactPersonEmail",
                table: "Partners",
                newName: "FocalPersonEmail");

            migrationBuilder.RenameColumn(
                name: "ContactPersonDesignation",
                table: "Partners",
                newName: "FocalPersonDesignation");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonFirstName",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonFourthName",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonSecondName",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonThirdName",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FocalPersonFirstName",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "FocalPersonFourthName",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "FocalPersonSecondName",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "FocalPersonThirdName",
                table: "Partners");

            migrationBuilder.RenameColumn(
                name: "FocalPersonTelephone",
                table: "Partners",
                newName: "ContactPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "FocalPersonEmail",
                table: "Partners",
                newName: "ContactPersonEmail");

            migrationBuilder.RenameColumn(
                name: "FocalPersonDesignation",
                table: "Partners",
                newName: "ContactPersonDesignation");
        }
    }
}
