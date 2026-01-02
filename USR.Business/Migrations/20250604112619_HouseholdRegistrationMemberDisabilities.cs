using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdRegistrationMemberDisabilities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdMemberRegistrationDisabilities");

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationMemberDisabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationMemberDisabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMemberDisabilities_HouseholdRegistrationMembers_MemberId",
                        column: x => x.MemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMemberDisabilities_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMemberDisabilities_DisabilityTypeId",
                table: "HouseholdRegistrationMemberDisabilities",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMemberDisabilities_MemberId",
                table: "HouseholdRegistrationMemberDisabilities",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationMemberDisabilities");

            migrationBuilder.CreateTable(
                name: "HouseholdMemberRegistrationDisabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdMemberRegistrationDisabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberRegistrationDisabilities_HouseholdRegistrationMembers_MemberId",
                        column: x => x.MemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberRegistrationDisabilities_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberRegistrationDisabilities_DisabilityTypeId",
                table: "HouseholdMemberRegistrationDisabilities",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberRegistrationDisabilities_MemberId",
                table: "HouseholdMemberRegistrationDisabilities",
                column: "MemberId");
        }
    }
}
