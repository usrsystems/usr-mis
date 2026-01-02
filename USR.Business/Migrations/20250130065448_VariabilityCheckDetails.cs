using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class VariabilityCheckDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VariabilityCheckDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    Variance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariabilityCheckDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckDetails_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckDetails_SystemCodeDetails_ActionId",
                        column: x => x.ActionId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VariabilityCheckHeaders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Variance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ActionId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActionedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ActionedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariabilityCheckHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_AspNetUsers_ActionedById",
                        column: x => x.ActionedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_SystemCodeDetails_ActionId",
                        column: x => x.ActionId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityCheckHeaders_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VariabilityVariables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ComparisonTypeId = table.Column<int>(type: "int", nullable: false),
                    TargetTypeId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariabilityVariables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariabilityVariables_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityVariables_SystemCodeDetails_ComparisonTypeId",
                        column: x => x.ComparisonTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityVariables_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VariabilityVariables_SystemCodeDetails_TargetTypeId",
                        column: x => x.TargetTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckDetails_ActionId",
                table: "VariabilityCheckDetails",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckDetails_HouseholdId",
                table: "VariabilityCheckDetails",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_ActionedById",
                table: "VariabilityCheckHeaders",
                column: "ActionedById");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_ActionId",
                table: "VariabilityCheckHeaders",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_ApprovedById",
                table: "VariabilityCheckHeaders",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_CreatedById",
                table: "VariabilityCheckHeaders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_DistrictId",
                table: "VariabilityCheckHeaders",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityCheckHeaders_StatusId",
                table: "VariabilityCheckHeaders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariables_ComparisonTypeId",
                table: "VariabilityVariables",
                column: "ComparisonTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariables_CreatedById",
                table: "VariabilityVariables",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariables_StatusId",
                table: "VariabilityVariables",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_VariabilityVariables_TargetTypeId",
                table: "VariabilityVariables",
                column: "TargetTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VariabilityCheckDetails");

            migrationBuilder.DropTable(
                name: "VariabilityCheckHeaders");

            migrationBuilder.DropTable(
                name: "VariabilityVariables");
        }
    }
}
