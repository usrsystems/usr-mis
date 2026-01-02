using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdFamilyTreeUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpouseId",
                table: "HouseholdFamilyTrees");

            migrationBuilder.AddColumn<string>(
                name: "SpouseUniqueId",
                table: "HouseholdFamilyTrees",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpouseUniqueId",
                table: "HouseholdFamilyTrees");

            migrationBuilder.AddColumn<int>(
                name: "SpouseId",
                table: "HouseholdFamilyTrees",
                type: "int",
                nullable: true);
        }
    }
}
