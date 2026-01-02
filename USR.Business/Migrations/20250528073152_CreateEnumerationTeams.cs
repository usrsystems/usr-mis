using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CreateEnumerationTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumerationTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationTeams_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeams_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeams_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnumerationTeamCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "EnumerationTeamMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationTeamMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamMembers_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamMembers_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamMembers_EnumerationTeams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "EnumerationTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamMembers_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationTeamMembers_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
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

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_CreatedById",
                table: "EnumerationTeamMembers",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_EnumeratorId",
                table: "EnumerationTeamMembers",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_ModifiedById",
                table: "EnumerationTeamMembers",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_StatusId",
                table: "EnumerationTeamMembers",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_TeamId",
                table: "EnumerationTeamMembers",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeams_CreatedById",
                table: "EnumerationTeams",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeams_ModifiedById",
                table: "EnumerationTeams",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeams_PartnerId",
                table: "EnumerationTeams",
                column: "PartnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumerationTeamCommunities");

            migrationBuilder.DropTable(
                name: "EnumerationTeamMembers");

            migrationBuilder.DropTable(
                name: "EnumerationTeams");
        }
    }
}
