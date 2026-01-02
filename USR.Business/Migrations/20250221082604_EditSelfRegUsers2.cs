using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EditSelfRegUsers2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredEnumerators_Enumerators_SupervisorId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.RenameColumn(
                name: "SupervisorId",
                table: "SelfRegisteredEnumerators",
                newName: "SexId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredEnumerators_SupervisorId",
                table: "SelfRegisteredEnumerators",
                newName: "IX_SelfRegisteredEnumerators_SexId");

            migrationBuilder.AlterColumn<int>(
                name: "UserTypeId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PartnerId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DistrictId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CommunityId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SelfRegisteredEnumerators",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "SelfRegisteredEnumerators",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredEnumerators_SystemCodeDetails_SexId",
                table: "SelfRegisteredEnumerators",
                column: "SexId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredEnumerators_SystemCodeDetails_SexId",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "SelfRegisteredEnumerators");

            migrationBuilder.RenameColumn(
                name: "SexId",
                table: "SelfRegisteredEnumerators",
                newName: "SupervisorId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredEnumerators_SexId",
                table: "SelfRegisteredEnumerators",
                newName: "IX_SelfRegisteredEnumerators_SupervisorId");

            migrationBuilder.AlterColumn<int>(
                name: "UserTypeId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PartnerId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DistrictId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CommunityId",
                table: "SelfRegisteredEnumerators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "SelfRegisteredEnumerators",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredEnumerators_Enumerators_SupervisorId",
                table: "SelfRegisteredEnumerators",
                column: "SupervisorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
