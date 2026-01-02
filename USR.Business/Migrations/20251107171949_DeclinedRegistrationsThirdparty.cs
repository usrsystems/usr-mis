using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeclinedRegistrationsThirdparty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_ThirdPartySampleDetailId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "ThirdPartySampleDetailId");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_ThirdPartySampleDetailId",
                table: "ThirdPartyDeclinedRegistrations");

        }
    }
}
