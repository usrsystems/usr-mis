using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartySRNUpdatesYearsDisplacedId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YearsDisplaced",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplacedId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplaced");
        }
    }
}
