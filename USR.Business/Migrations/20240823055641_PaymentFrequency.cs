using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PaymentFrequency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentFrequencyId",
                table: "PartnerProgrammes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerProgrammes_PaymentFrequencyId",
                table: "PartnerProgrammes",
                column: "PaymentFrequencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId",
                table: "PartnerProgrammes",
                column: "PaymentFrequencyId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId",
                table: "PartnerProgrammes");

            migrationBuilder.DropIndex(
                name: "IX_PartnerProgrammes_PaymentFrequencyId",
                table: "PartnerProgrammes");

            migrationBuilder.DropColumn(
                name: "PaymentFrequencyId",
                table: "PartnerProgrammes");
        }
    }
}
