using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RenameProposedTeamsInEnumerationAreasTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProposedNoOfTeams",
                table: "EnumerationAreas",
                newName: "ProposedNoOfDataCollectionTeams");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProposedNoOfDataCollectionTeams",
                table: "EnumerationAreas",
                newName: "ProposedNoOfTeams");
        }
    }
}
