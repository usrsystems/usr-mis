using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ChangePartnerContactPersonToFocalPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContactPersonTelephone",
                table: "Partners",
                newName: "FocalPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "ContactPersonName",
                table: "Partners",
                newName: "FocalPersonName");

            migrationBuilder.RenameColumn(
                name: "ContactPersonEmail",
                table: "Partners",
                newName: "FocalPersonEmail");

            migrationBuilder.RenameColumn(
                name: "ContactPersonDesignation",
                table: "Partners",
                newName: "FocalPersonDesignation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FocalPersonTelephone",
                table: "Partners",
                newName: "ContactPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "FocalPersonName",
                table: "Partners",
                newName: "ContactPersonName");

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
