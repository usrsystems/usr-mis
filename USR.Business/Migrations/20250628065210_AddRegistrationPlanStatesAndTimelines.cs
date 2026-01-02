using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationPlanStatesAndTimelines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "RegistrationPlanDistricts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationPlanStateId",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "RegistrationPlanDistricts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "RegistrationPlanClusters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "RegistrationPlanClusters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "EnumerationAreas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "EnumerationAreas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "RegistrationPlanStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPlanClusterId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPlanStates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_RegistrationPlanClusters_RegistrationPlanClusterId",
                        column: x => x.RegistrationPlanClusterId,
                        principalTable: "RegistrationPlanClusters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanStates_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_ModifiedById",
                table: "RegistrationPlanDistricts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanStateId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanStateId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_StatusId",
                table: "RegistrationPlanDistricts",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_CreatedById",
                table: "RegistrationPlanStates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_ModifiedById",
                table: "RegistrationPlanStates",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_RegistrationPlanClusterId",
                table: "RegistrationPlanStates",
                column: "RegistrationPlanClusterId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_RegistrationPlanId",
                table: "RegistrationPlanStates",
                column: "RegistrationPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_StateId",
                table: "RegistrationPlanStates",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanStates_StatusId",
                table: "RegistrationPlanStates",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_AspNetUsers_ModifiedById",
                table: "RegistrationPlanDistricts",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlanStates_RegistrationPlanStateId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanStateId",
                principalTable: "RegistrationPlanStates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrationPlanDistricts_SystemCodeDetails_StatusId",
                table: "RegistrationPlanDistricts",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_AspNetUsers_ModifiedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_RegistrationPlanStates_RegistrationPlanStateId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationPlanDistricts_SystemCodeDetails_StatusId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropTable(
                name: "RegistrationPlanStates");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanDistricts_ModifiedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanStateId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationPlanDistricts_StatusId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "RegistrationPlanStateId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "RegistrationPlanDistricts");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "RegistrationPlanClusters");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "RegistrationPlanClusters");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "EnumerationAreas");

            migrationBuilder.AlterColumn<int>(
                name: "RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
