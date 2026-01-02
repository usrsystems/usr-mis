using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class IBRLatestFeedBackDetailsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdateDetails_ProgrammeId",
                table: "FeedbackUpdateDetails",
                column: "ProgrammeId");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_Programmes_ProgrammeId",
                table: "FeedbackUpdateDetails",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackUpdateDetails_Programmes_ProgrammeId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackUpdateDetails_ProgrammeId",
                table: "FeedbackUpdateDetails");
        }
    }
}
