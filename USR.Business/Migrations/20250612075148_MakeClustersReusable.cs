using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class MakeClustersReusable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClusterDistricts_AspNetUsers_ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Partners_PartnerId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Partners_QAPartnerId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_RegistrationPlans_RegistrationPlanId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_ClusterDistricts_ClusterDistrictId",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_Communities_CommunityId",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_Clusters_PartnerId",
                table: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_Clusters_QAPartnerId",
                table: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_ClusterDistricts_ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "Clusters");

            migrationBuilder.DropColumn(
                name: "QAPartnerId",
                table: "Clusters");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "EstimatedPopulation",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ClusterDistricts");

            migrationBuilder.RenameColumn(
                name: "CommunityId",
                table: "EnumerationAreas",
                newName: "RegistrationPlanClusterDistrictId");

            migrationBuilder.RenameColumn(
                name: "ClusterDistrictId",
                table: "EnumerationAreas",
                newName: "ClusterDistrictCommunityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_CommunityId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_RegistrationPlanClusterDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_ClusterDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_ClusterDistrictCommunityId");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanId",
                table: "Clusters",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Clusters_RegistrationPlanId",
                table: "Clusters",
                newName: "IX_Clusters_StatusId");

            migrationBuilder.AlterColumn<string>(
                name: "ClusterName",
                table: "Clusters",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "ClusterDistricts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ClusterDistrictCommunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterDistrictId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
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
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPlanClusters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    QAPartnerId = table.Column<int>(type: "int", nullable: true),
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
                name: "RegistrationPlanClusterDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterDistrictId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPlanClusterId = table.Column<int>(type: "int", nullable: false),
                    EstimatedPopulation = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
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
                name: "IX_Clusters_ClusterName",
                table: "Clusters",
                column: "ClusterName",
                unique: true,
                filter: "[ClusterName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_StatusId",
                table: "ClusterDistricts",
                column: "StatusId");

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
                name: "FK_ClusterDistricts_SystemCodeDetails_StatusId",
                table: "ClusterDistricts",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_SystemCodeDetails_StatusId",
                table: "Clusters",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClusterDistricts_SystemCodeDetails_StatusId",
                table: "ClusterDistricts");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_SystemCodeDetails_StatusId",
                table: "Clusters");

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
                name: "RegistrationPlanClusters");

            migrationBuilder.DropIndex(
                name: "IX_Clusters_ClusterName",
                table: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_ClusterDistricts_StatusId",
                table: "ClusterDistricts");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "ClusterDistricts");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas",
                newName: "CommunityId");

            migrationBuilder.RenameColumn(
                name: "ClusterDistrictCommunityId",
                table: "EnumerationAreas",
                newName: "ClusterDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_RegistrationPlanClusterDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_CommunityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_ClusterDistrictCommunityId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_ClusterDistrictId");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Clusters",
                newName: "RegistrationPlanId");

            migrationBuilder.RenameIndex(
                name: "IX_Clusters_StatusId",
                table: "Clusters",
                newName: "IX_Clusters_RegistrationPlanId");

            migrationBuilder.AlterColumn<string>(
                name: "ClusterName",
                table: "Clusters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "Clusters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QAPartnerId",
                table: "Clusters",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "ClusterDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstimatedPopulation",
                table: "ClusterDistricts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "ClusterDistricts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClusterDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "ClusterDistricts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_PartnerId",
                table: "Clusters",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_QAPartnerId",
                table: "Clusters",
                column: "QAPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ClusterDistricts_ModifiedById",
                table: "ClusterDistricts",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_ClusterDistricts_AspNetUsers_ModifiedById",
                table: "ClusterDistricts",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Partners_PartnerId",
                table: "Clusters",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Partners_QAPartnerId",
                table: "Clusters",
                column: "QAPartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_RegistrationPlans_RegistrationPlanId",
                table: "Clusters",
                column: "RegistrationPlanId",
                principalTable: "RegistrationPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_ClusterDistricts_ClusterDistrictId",
                table: "EnumerationAreas",
                column: "ClusterDistrictId",
                principalTable: "ClusterDistricts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_Communities_CommunityId",
                table: "EnumerationAreas",
                column: "CommunityId",
                principalTable: "Communities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
