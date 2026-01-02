using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyDeclinedRegistrationThirdparty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "DeclineReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyDeclinedRegistrations_SystemCodeDetails_DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "DeclineReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyDeclinedRegistrations_SystemCodeDetails_DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "DeclineReasonId",
                table: "ThirdPartyDeclinedRegistrations");
        }
    }
}
