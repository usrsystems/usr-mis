using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddAssigndHousehols : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "PartnerUsers",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "AssignedEnumeratorHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    ThirdPartySampleDetailId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignedEnumeratorHouseholds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_AspNetUsers_AssignedById",
                        column: x => x.AssignedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignedEnumeratorHouseholds_ThirdPartySampleDetails_ThirdPartySampleDetailId",
                        column: x => x.ThirdPartySampleDetailId,
                        principalTable: "ThirdPartySampleDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerUsers_UserId",
                table: "PartnerUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_AssignedById",
                table: "AssignedEnumeratorHouseholds",
                column: "AssignedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_CreatedById",
                table: "AssignedEnumeratorHouseholds",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_EnumeratorId",
                table: "AssignedEnumeratorHouseholds",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_ModifiedById",
                table: "AssignedEnumeratorHouseholds",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_StatusId",
                table: "AssignedEnumeratorHouseholds",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignedEnumeratorHouseholds_ThirdPartySampleDetailId",
                table: "AssignedEnumeratorHouseholds",
                column: "ThirdPartySampleDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartnerUsers_AspNetUsers_UserId",
                table: "PartnerUsers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartnerUsers_AspNetUsers_UserId",
                table: "PartnerUsers");

            migrationBuilder.DropTable(
                name: "AssignedEnumeratorHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_PartnerUsers_UserId",
                table: "PartnerUsers");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "PartnerUsers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
