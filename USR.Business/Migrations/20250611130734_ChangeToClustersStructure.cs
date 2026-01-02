using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ChangeToClustersStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                table: "EnumerationAreas");

            migrationBuilder.DropTable(
                name: "RegistrationPlanDistricts");

            migrationBuilder.RenameColumn(
                name: "RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                newName: "ClusterDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_ClusterDistrictId");

            migrationBuilder.AddColumn<string>(
                name: "QAClosedById",
                table: "EnumerationAreas",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QAClosedOn",
                table: "EnumerationAreas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistationClosedOn",
                table: "EnumerationAreas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationClosedById",
                table: "EnumerationAreas",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Clusters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    QAPartnerId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clusters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clusters_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clusters_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clusters_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clusters_Partners_QAPartnerId",
                        column: x => x.QAPartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clusters_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClusterDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClusterId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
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
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_QAClosedById",
                table: "EnumerationAreas",
                column: "QAClosedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreas_RegistrationClosedById",
                table: "EnumerationAreas",
                column: "RegistrationClosedById");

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
                name: "IX_Clusters_CreatedById",
                table: "Clusters",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_ModifiedById",
                table: "Clusters",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_PartnerId",
                table: "Clusters",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_QAPartnerId",
                table: "Clusters",
                column: "QAPartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_RegistrationPlanId",
                table: "Clusters",
                column: "RegistrationPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_AspNetUsers_QAClosedById",
                table: "EnumerationAreas",
                column: "QAClosedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_AspNetUsers_RegistrationClosedById",
                table: "EnumerationAreas",
                column: "RegistrationClosedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_ClusterDistricts_ClusterDistrictId",
                table: "EnumerationAreas",
                column: "ClusterDistrictId",
                principalTable: "ClusterDistricts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_AspNetUsers_QAClosedById",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_AspNetUsers_RegistrationClosedById",
                table: "EnumerationAreas");

            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreas_ClusterDistricts_ClusterDistrictId",
                table: "EnumerationAreas");

            migrationBuilder.DropTable(
                name: "ClusterDistricts");

            migrationBuilder.DropTable(
                name: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_QAClosedById",
                table: "EnumerationAreas");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreas_RegistrationClosedById",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "QAClosedById",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "QAClosedOn",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "RegistationClosedOn",
                table: "EnumerationAreas");

            migrationBuilder.DropColumn(
                name: "RegistrationClosedById",
                table: "EnumerationAreas");

            migrationBuilder.RenameColumn(
                name: "ClusterDistrictId",
                table: "EnumerationAreas",
                newName: "RegistrationPlanDistrictId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumerationAreas_ClusterDistrictId",
                table: "EnumerationAreas",
                newName: "IX_EnumerationAreas_RegistrationPlanDistrictId");

            migrationBuilder.CreateTable(
                name: "RegistrationPlanDistricts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RegistrationPlanId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Population = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true)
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
                        name: "FK_RegistrationPlanDistricts_RegistrationPlans_RegistrationPlanId",
                        column: x => x.RegistrationPlanId,
                        principalTable: "RegistrationPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreas_RegistrationPlanDistricts_RegistrationPlanDistrictId",
                table: "EnumerationAreas",
                column: "RegistrationPlanDistrictId",
                principalTable: "RegistrationPlanDistricts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
