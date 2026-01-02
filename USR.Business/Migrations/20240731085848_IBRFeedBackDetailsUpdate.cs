using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class IBRFeedBackDetailsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgrammeCode",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "ProgrammeName",
                table: "FeedbackUpdateDetails");

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "FeedbackUpdateDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.AddColumn<string>(
                name: "ProgrammeCode",
                table: "FeedbackUpdateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProgrammeName",
                table: "FeedbackUpdateDetails",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
