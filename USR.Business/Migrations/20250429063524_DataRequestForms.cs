using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DataRequestForms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentTypeOne",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "DocumentTypeTwo",
                table: "SelfRegisteredPartners");

            migrationBuilder.AddColumn<string>(
                name: "AuthorizedDataRequestForm",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataPrivacyDocument",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataProtectionPolicy",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MOUForm",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationCertificateForm",
                table: "SelfRegisteredPartners",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorizedDataRequestForm",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "DataPrivacyDocument",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "DataProtectionPolicy",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "MOUForm",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "RegistrationCertificateForm",
                table: "SelfRegisteredPartners");

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeOne",
                table: "SelfRegisteredPartners",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeTwo",
                table: "SelfRegisteredPartners",
                type: "int",
                nullable: true);
        }
    }
}
