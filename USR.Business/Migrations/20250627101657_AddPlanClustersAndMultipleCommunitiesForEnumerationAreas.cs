using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanClustersAndMultipleCommunitiesForEnumerationAreas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_ClusterCommunities_ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "EnumerationAreas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EnumerationAreaCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    ClusterCommunityId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationAreaCommunities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaCommunities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaCommunities_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaCommunities_ClusterCommunities_ClusterCommunityId",
                        column: x => x.ClusterCommunityId,
                        principalTable: "ClusterCommunities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaCommunities_EnumerationAreas_EnumerationAreaId",
                        column: x => x.EnumerationAreaId,
                        principalTable: "EnumerationAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaCommunities_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPlanClusters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPlanClusters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_Clusters_ClusterId",
                        column: x => x.ClusterId,
                        principalTable: "Clusters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaCommunities_ClusterCommunityId",
                table: "EnumerationAreaCommunities",
                column: "ClusterCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaCommunities_CreatedById",
                table: "EnumerationAreaCommunities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaCommunities_EnumerationAreaId",
                table: "EnumerationAreaCommunities",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaCommunities_ModifiedById",
                table: "EnumerationAreaCommunities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaCommunities_StatusId",
                table: "EnumerationAreaCommunities",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_ClusterId",
                table: "RegistrationPlanClusters",
                column: "ClusterId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_CreatedById",
                table: "RegistrationPlanClusters",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_ModifiedById",
                table: "RegistrationPlanClusters",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_RegistrationPlanId",
                table: "RegistrationPlanClusters",
                column: "RegistrationPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_StatusId",
                table: "RegistrationPlanClusters",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumerationAreaCommunities");

            migrationBuilder.DropTable(
                name: "RegistrationPlanClusters");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "EnumerationAreas");

            migrationBuilder.AddColumn<int>(
                name: "ClusterCommunityId",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_ClusterCommunityId",
                table: "EnumerationAreas",
                column: "ClusterCommunityId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_ClusterCommunities_ClusterCommunityId",
                table: "EnumerationAreas",
                column: "ClusterCommunityId",
                principalTable: "ClusterCommunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
