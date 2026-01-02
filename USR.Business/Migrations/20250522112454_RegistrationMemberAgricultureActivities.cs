using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationMemberAgricultureActivities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrationMemberAgricultureActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    AgricultureActivityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationMemberAgricultureActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberAgricultureActivities_HouseholdRegistrationMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId",
                        column: x => x.AgricultureActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberAgricultureActivities_AgricultureActivityId",
                table: "RegistrationMemberAgricultureActivities",
                column: "AgricultureActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberAgricultureActivities_HouseholdMemberId",
                table: "RegistrationMemberAgricultureActivities",
                column: "HouseholdMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationMemberAgricultureActivities");
        }
    }
}
