using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DeclinedRegistrationsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnumeratorId",
                table: "DeclinedRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsAltitude",
                table: "DeclinedRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLatitude",
                table: "DeclinedRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLongitude",
                table: "DeclinedRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfMembers",
                table: "DeclinedRegistrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SurveyDate",
                table: "DeclinedRegistrations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeclinedRegistrations_EnumeratorId",
                table: "DeclinedRegistrations",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeclinedRegistrations_Enumerators_EnumeratorId",
                table: "DeclinedRegistrations",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeclinedRegistrations_Enumerators_EnumeratorId",
                table: "DeclinedRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_DeclinedRegistrations_EnumeratorId",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "EnumeratorId",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "GpsAltitude",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "GpsLatitude",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "GpsLongitude",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "NoOfMembers",
                table: "DeclinedRegistrations");

            migrationBuilder.DropColumn(
                name: "SurveyDate",
                table: "DeclinedRegistrations");
        }
    }
}
