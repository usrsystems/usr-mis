using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FeedbackDetailsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_PartnerProgrammes_ProgrammeId",
                table: "FeedbackUpdateDetails",
                column: "ProgrammeId",
                principalTable: "PartnerProgrammes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_SystemCodeDetails_ProgrammeId",
                table: "FeedbackUpdateDetails",
                column: "ProgrammeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
