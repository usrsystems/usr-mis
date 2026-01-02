using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeclinedRegistrationThirdparty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeclineReasonId",
                table: "DeclinedRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeclinedRegistrations_DeclineReasonId",
                table: "DeclinedRegistrations",
                column: "DeclineReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeclinedRegistrations_SystemCodeDetails_DeclineReasonId",
                table: "DeclinedRegistrations",
                column: "DeclineReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeclinedRegistrations_SystemCodeDetails_DeclineReasonId",
                table: "DeclinedRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_DeclinedRegistrations_DeclineReasonId",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "DeclineReasonId",
                table: "DeclinedRegistrations");
        }
    }
}
