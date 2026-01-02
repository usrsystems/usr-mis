using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovedMotherNamesOnHouseholdTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotherFirstName",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "MotherLastName",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "MotherMiddleName",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "MotherOtherNames",
                table: "Households");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotherFirstName",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherLastName",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherMiddleName",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherOtherNames",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
