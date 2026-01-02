using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorTrackingDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumeratorTrackingDetails");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "EnumeratorTrackingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    PrintedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TrackingHeaderId = table.Column<int>(type: "int", nullable: true),
                    DetailId = table.Column<int>(type: "int", nullable: false),
                    PrintedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorTrackingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumeratorTrackingDetails_AspNetUsers_PrintedById",
                        column: x => x.PrintedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorTrackingDetails_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorTrackingDetails_RegistrationTrackingDetails_TrackingHeaderId",
                        column: x => x.TrackingHeaderId,
                        principalTable: "RegistrationTrackingDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorTrackingDetails_EnumeratorId",
                table: "EnumeratorTrackingDetails",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorTrackingDetails_PrintedById",
                table: "EnumeratorTrackingDetails",
                column: "PrintedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorTrackingDetails_TrackingHeaderId",
                table: "EnumeratorTrackingDetails",
                column: "TrackingHeaderId");
        }
    }
}
