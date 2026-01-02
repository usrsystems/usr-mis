using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationPlanDistrictsAndEnumerationAreas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumerationTeamCommunities");

            migrationBuilder.CreateTable(
                name: "RegistrationPlanDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    Population = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPlanDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_RegistrationPeriods_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnumerationAreas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPlanDistrictId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationAreas_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreas_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreas_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreas_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                        column: x => x.RegistrationPlanDistrictId,
                        principalTable: "RegistrationPlanDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreas_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnumerationTeamAreas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    EnumerationTeamId = table.Column<int>(type: "int", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationTeamAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamAreas_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamAreas_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamAreas_EnumerationAreas_EnumerationAreaId",
                        column: x => x.EnumerationAreaId,
                        principalTable: "EnumerationAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamAreas_EnumerationTeams_EnumerationTeamId",
                        column: x => x.EnumerationTeamId,
                        principalTable: "EnumerationTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_CommunityId",
                table: "EnumerationAreas",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_CreatedById",
                table: "EnumerationAreas",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_ModifiedById",
                table: "EnumerationAreas",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                column: "RegistrationPlanDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_StatusId",
                table: "EnumerationAreas",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamAreas_CreatedById",
                table: "EnumerationTeamAreas",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamAreas_EnumerationAreaId",
                table: "EnumerationTeamAreas",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamAreas_EnumerationTeamId",
                table: "EnumerationTeamAreas",
                column: "EnumerationTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamAreas_ModifiedById",
                table: "EnumerationTeamAreas",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_CreatedById",
                table: "RegistrationPlanDistricts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_DistrictId",
                table: "RegistrationPlanDistricts",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_ModifiedById",
                table: "RegistrationPlanDistricts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumerationTeamAreas");

            migrationBuilder.DropTable(
                name: "EnumerationAreas");

            migrationBuilder.DropTable(
                name: "RegistrationPlanDistricts");

            migrationBuilder.CreateTable(
                name: "EnumerationTeamCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationTeamCommunities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamCommunities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamCommunities_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamCommunities_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamCommunities_EnumerationTeams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "EnumerationTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamCommunities_CommunityId",
                table: "EnumerationTeamCommunities",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamCommunities_CreatedById",
                table: "EnumerationTeamCommunities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamCommunities_ModifiedById",
                table: "EnumerationTeamCommunities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamCommunities_TeamId",
                table: "EnumerationTeamCommunities",
                column: "TeamId");
        }
    }
}
