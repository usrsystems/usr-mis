using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorTrackingDetailsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationTrackingDetails_Enumerators_EnumeratorId",
                table: "RegistrationTrackingDetails");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationTrackingDetails_EnumeratorId",
                table: "RegistrationTrackingDetails");

            migrationBuilder.DropColumn(
                name: "EnumeratorId",
                table: "RegistrationTrackingDetails");

            migrationBuilder.AddColumn<int>(
                name: "EnumeratorId",
                table: "RegistrationTrackingHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingHeaders_EnumeratorId",
                table: "RegistrationTrackingHeaders",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationTrackingHeaders_Enumerators_EnumeratorId",
                table: "RegistrationTrackingHeaders",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationTrackingHeaders_Enumerators_EnumeratorId",
                table: "RegistrationTrackingHeaders");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationTrackingHeaders_EnumeratorId",
                table: "RegistrationTrackingHeaders");

            migrationBuilder.DropColumn(
                name: "EnumeratorId",
                table: "RegistrationTrackingHeaders");

            migrationBuilder.AddColumn<int>(
                name: "EnumeratorId",
                table: "RegistrationTrackingDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationTrackingDetails_EnumeratorId",
                table: "RegistrationTrackingDetails",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationTrackingDetails_Enumerators_EnumeratorId",
                table: "RegistrationTrackingDetails",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
