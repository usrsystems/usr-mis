using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddFullFocalPersonNamesToSelfRegisteredPartnersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContactPersonTelephone",
                table: "SelfRegisteredPartners",
                newName: "FocalPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "ContactPersonName",
                table: "SelfRegisteredPartners",
                newName: "FocalPersonName");

            migrationBuilder.RenameColumn(
                name: "ContactPersonEmail",
                table: "SelfRegisteredPartners",
                newName: "FocalPersonEmail");

            migrationBuilder.RenameColumn(
                name: "ContactPersonDesignation",
                table: "SelfRegisteredPartners",
                newName: "FocalPersonDesignation");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonFirstName",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonFourthName",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonSecondName",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FocalPersonThirdName",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FocalPersonFirstName",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "FocalPersonFourthName",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "FocalPersonSecondName",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "FocalPersonThirdName",
                table: "SelfRegisteredPartners");

            migrationBuilder.RenameColumn(
                name: "FocalPersonTelephone",
                table: "SelfRegisteredPartners",
                newName: "ContactPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "FocalPersonName",
                table: "SelfRegisteredPartners",
                newName: "ContactPersonName");

            migrationBuilder.RenameColumn(
                name: "FocalPersonEmail",
                table: "SelfRegisteredPartners",
                newName: "ContactPersonEmail");

            migrationBuilder.RenameColumn(
                name: "FocalPersonDesignation",
                table: "SelfRegisteredPartners",
                newName: "ContactPersonDesignation");
        }
    }
}
