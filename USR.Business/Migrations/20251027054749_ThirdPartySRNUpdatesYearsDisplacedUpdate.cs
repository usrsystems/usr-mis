using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartySRNUpdatesYearsDisplacedUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplaced");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YearsDisplaced",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplacedId");
        }
    }
}
