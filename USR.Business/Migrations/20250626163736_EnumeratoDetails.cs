using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratoDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumeratorTrackingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetailId = table.Column<int>(type: "int", nullable: false),
                    TrackingHeaderId = table.Column<int>(type: "int", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    PrintedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PrintedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumeratorTrackingDetails");
        }
    }
}
