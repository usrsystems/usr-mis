using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorChecklistDetailsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<string>(
                name: "GpsAltitude",
                table: "EnumeratorShadowingCheckLists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLatitude",
                table: "EnumeratorShadowingCheckLists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLongitude",
                table: "EnumeratorShadowingCheckLists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShadowingDate",
                table: "EnumeratorShadowingCheckLists",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists",
                column: "ProvidedReceiptId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists",
                column: "ProvidedReceiptId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "GpsAltitude",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "GpsLatitude",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "GpsLongitude",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "ProvidedReceiptId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "ShadowingDate",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AddColumn<int>(
                name: "ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists",
                column: "ProvidedReceiptIdId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists",
                column: "ProvidedReceiptIdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
