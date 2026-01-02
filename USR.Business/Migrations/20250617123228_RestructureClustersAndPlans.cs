using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RestructureClustersAndPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_ClusterDistrictCommunities_ClusterDistrictCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanClusterDistricts_RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas");

            migrationBuilder.DropTable(
                name: "ClusterDistrictCommunities");

            migrationBuilder.DropTable(
                name: "RegistrationPlanClusterDistricts");

            migrationBuilder.DropTable(
                name: "ClusterDistricts");

            migrationBuilder.DropTable(
                name: "RegistrationPlanClusters");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_ClusterDistrictCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "EnumerationTeamAreas");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas",
                newName: "RegistrationPlanDistrictId");

            migrationBuilder.RenameColumn(
                name: "RegistationClosedOn",
                table: "EnumerationAreas",
                newName: "RegistrationClosedOn");

            migrationBuilder.RenameColumn(
                name: "ClusterDistrictCommunityId",
                table: "EnumerationAreas",
                newName: "ProposedNoOfTeams");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_RegistrationPlanDistrictId");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "EnumerationTeamAreas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClusterCommunityId",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstimatedPopulation",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "EnumerationAreas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QAPartnerId",
                table: "EnumerationAreas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClusterCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterCommunities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClusterCommunities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterCommunities_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterCommunities_Clusters_ClusterId",
                        column: x => x.ClusterId,
                        principalTable: "Clusters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterCommunities_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterCommunities_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPlanDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPlanDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamAreas_StatusId",
                table: "EnumerationTeamAreas",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_ClusterCommunityId",
                table: "EnumerationAreas",
                column: "ClusterCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_PartnerId",
                table: "EnumerationAreas",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_QAPartnerId",
                table: "EnumerationAreas",
                column: "QAPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterCommunities_ClusterId",
                table: "ClusterCommunities",
                column: "ClusterId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterCommunities_CommunityId",
                table: "ClusterCommunities",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterCommunities_CreatedById",
                table: "ClusterCommunities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterCommunities_ModifiedById",
                table: "ClusterCommunities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterCommunities_StatusId",
                table: "ClusterCommunities",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_DistrictId",
                table: "RegistrationPlanDistricts",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanDistricts_RegistrationPlanId",
                table: "RegistrationPlanDistricts",
                column: "RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_ClusterCommunities_ClusterCommunityId",
                table: "EnumerationAreas",
                column: "ClusterCommunityId",
                principalTable: "ClusterCommunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_Partners_PartnerId",
                table: "EnumerationAreas",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_Partners_QAPartnerId",
                table: "EnumerationAreas",
                column: "QAPartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                column: "RegistrationPlanDistrictId",
                principalTable: "RegistrationPlanDistricts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationTeamAreas_SystemCodeDetails_StatusId",
                table: "EnumerationTeamAreas",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_ClusterCommunities_ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_Partners_PartnerId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_Partners_QAPartnerId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationTeamAreas_SystemCodeDetails_StatusId",
                table: "EnumerationTeamAreas");

            migrationBuilder.DropTable(
                name: "ClusterCommunities");

            migrationBuilder.DropTable(
                name: "RegistrationPlanDistricts");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationTeamAreas_StatusId",
                table: "EnumerationTeamAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_PartnerId",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_QAPartnerId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "EnumerationTeamAreas");

            migrationBuilder.DropColumn(
                name: "ClusterCommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "EstimatedPopulation",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "QAPartnerId",
                table: "EnumerationAreas");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                newName: "RegistrationPlanClusterDistrictId");

            migrationBuilder.RenameColumn(
                name: "RegistrationClosedOn",
                table: "EnumerationAreas",
                newName: "RegistationClosedOn");

            migrationBuilder.RenameColumn(
                name: "ProposedNoOfTeams",
                table: "EnumerationAreas",
                newName: "ClusterDistrictCommunityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_RegistrationPlanClusterDistrictId");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "EnumerationTeamAreas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ClusterDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClusterDistricts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistricts_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistricts_Clusters_ClusterId",
                        column: x => x.ClusterId,
                        principalTable: "Clusters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistricts_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistricts_SystemCodeDetails_StatusId",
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
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    QAPartnerId = table.Column<int>(type: "int", nullable: true),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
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
                        name: "FK_RegistrationPlanClusters_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_Partners_QAPartnerId",
                        column: x => x.QAPartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusters_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClusterDistrictCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterDistrictId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClusterDistrictCommunities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClusterDistrictCommunities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistrictCommunities_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistrictCommunities_ClusterDistricts_ClusterDistrictId",
                        column: x => x.ClusterDistrictId,
                        principalTable: "ClusterDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistrictCommunities_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClusterDistrictCommunities_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPlanClusterDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterDistrictId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RegistrationPlanClusterId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedPopulation = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPlanClusterDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusterDistricts_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusterDistricts_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusterDistricts_ClusterDistricts_ClusterDistrictId",
                        column: x => x.ClusterDistrictId,
                        principalTable: "ClusterDistricts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPlanClusterDistricts_RegistrationPlanClusters_RegistrationPlanClusterId",
                        column: x => x.RegistrationPlanClusterId,
                        principalTable: "RegistrationPlanClusters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_ClusterDistrictCommunityId",
                table: "EnumerationAreas",
                column: "ClusterDistrictCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_ClusterDistrictId",
                table: "ClusterDistrictCommunities",
                column: "ClusterDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_CommunityId",
                table: "ClusterDistrictCommunities",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_CreatedById",
                table: "ClusterDistrictCommunities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_ModifiedById",
                table: "ClusterDistrictCommunities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistrictCommunities_StatusId",
                table: "ClusterDistrictCommunities",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_ClusterId",
                table: "ClusterDistricts",
                column: "ClusterId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_CreatedById",
                table: "ClusterDistricts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_DistrictId",
                table: "ClusterDistricts",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_ModifiedById",
                table: "ClusterDistricts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_StatusId",
                table: "ClusterDistricts",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusterDistricts_ClusterDistrictId",
                table: "RegistrationPlanClusterDistricts",
                column: "ClusterDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusterDistricts_CreatedById",
                table: "RegistrationPlanClusterDistricts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusterDistricts_ModifiedById",
                table: "RegistrationPlanClusterDistricts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusterDistricts_RegistrationPlanClusterId",
                table: "RegistrationPlanClusterDistricts",
                column: "RegistrationPlanClusterId");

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
                name: "IX_RegistrationPlanClusters_PartnerId",
                table: "RegistrationPlanClusters",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_QAPartnerId",
                table: "RegistrationPlanClusters",
                column: "QAPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPlanClusters_RegistrationPlanId",
                table: "RegistrationPlanClusters",
                column: "RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_ClusterDistrictCommunities_ClusterDistrictCommunityId",
                table: "EnumerationAreas",
                column: "ClusterDistrictCommunityId",
                principalTable: "ClusterDistrictCommunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanClusterDistricts_RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas",
                column: "RegistrationPlanClusterDistrictId",
                principalTable: "RegistrationPlanClusterDistricts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
