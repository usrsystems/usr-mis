using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RandomResponses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ParentMemberUniqueId",
                table: "HouseholdFamilyTrees",
                newName: "ParentUniqueId");

            migrationBuilder.AddColumn<double>(
                name: "Height",
                table: "HouseholdFamilyTrees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Width",
                table: "HouseholdFamilyTrees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "X",
                table: "HouseholdFamilyTrees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Y",
                table: "HouseholdFamilyTrees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Height",
                table: "HouseholdFamilyTrees");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "HouseholdFamilyTrees");

            migrationBuilder.DropColumn(
                name: "X",
                table: "HouseholdFamilyTrees");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "HouseholdFamilyTrees");

            migrationBuilder.RenameColumn(
                name: "ParentUniqueId",
                table: "HouseholdFamilyTrees",
                newName: "ParentMemberUniqueId");
        }
    }
}
