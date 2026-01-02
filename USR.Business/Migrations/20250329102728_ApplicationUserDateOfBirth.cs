using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ApplicationUserDateOfBirth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateOfBirh",
                table: "AspNetUsers",
                newName: "DateOfBirth");

            migrationBuilder.AddColumn<string>(
                name: "ClosedById",
                table: "RegistrationPeriodCentres",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedOn",
                table: "RegistrationPeriodCentres",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "EnumeratorDevices",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriodCentres_ClosedById",
                table: "RegistrationPeriodCentres",
                column: "ClosedById");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPeriodCentres_AspNetUsers_ClosedById",
                table: "RegistrationPeriodCentres",
                column: "ClosedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPeriodCentres_AspNetUsers_ClosedById",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPeriodCentres_ClosedById",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropColumn(
                name: "ClosedById",
                table: "RegistrationPeriodCentres");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                table: "RegistrationPeriodCentres");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "AspNetUsers",
                newName: "DateOfBirh");

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "EnumeratorDevices",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
