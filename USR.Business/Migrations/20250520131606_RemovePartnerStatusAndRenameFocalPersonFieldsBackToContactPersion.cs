using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovePartnerStatusAndRenameFocalPersonFieldsBackToContactPersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateStatusChanged",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "StatusChangeRemarks",
                table: "Partners");

            migrationBuilder.DropColumn(
                name: "StatusChangedById",
                table: "Partners");

            migrationBuilder.RenameColumn(
                name: "FocalPersonTelephone",
                table: "Partners",
                newName: "ContactPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "FocalPersonName",
                table: "Partners",
                newName: "ContactPersonName");

            migrationBuilder.RenameColumn(
                name: "FocalPersonEmail",
                table: "Partners",
                newName: "ContactPersonEmail");

            migrationBuilder.RenameColumn(
                name: "FocalPersonDesignation",
                table: "Partners",
                newName: "ContactPersonDesignation");

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "Partners",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContactPersonTelephone",
                table: "Partners",
                newName: "FocalPersonTelephone");

            migrationBuilder.RenameColumn(
                name: "ContactPersonName",
                table: "Partners",
                newName: "FocalPersonName");

            migrationBuilder.RenameColumn(
                name: "ContactPersonEmail",
                table: "Partners",
                newName: "FocalPersonEmail");

            migrationBuilder.RenameColumn(
                name: "ContactPersonDesignation",
                table: "Partners",
                newName: "FocalPersonDesignation");

            migrationBuilder.AlterColumn<int>(
                name: "StatusId",
                table: "Partners",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateStatusChanged",
                table: "Partners",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusChangeRemarks",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusChangedById",
                table: "Partners",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
