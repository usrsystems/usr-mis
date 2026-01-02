using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddEnumerationAreaClosure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumerationAreaClosures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    EstimatedPopulation = table.Column<int>(type: "int", nullable: false),
                    TotalRegisteredHouseholdMembers = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    VillageCommitteeHeadFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VillageCommitteeHeadSecondName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VillageCommitteeHeadThirdName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VillageCommitteeHeadFourthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorIdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumerationAreaClosures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaClosures_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaClosures_EnumerationAreas_EnumerationAreaId",
                        column: x => x.EnumerationAreaId,
                        principalTable: "EnumerationAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumerationAreaClosures_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaClosures_CreatedById",
                table: "EnumerationAreaClosures",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaClosures_EnumerationAreaId",
                table: "EnumerationAreaClosures",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaClosures_SupervisorId",
                table: "EnumerationAreaClosures",
                column: "SupervisorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumerationAreaClosures");
        }
    }
}
