using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationMemberFingerPrints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrationMemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerPrintJPEGImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintWSQImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HandTypeId = table.Column<int>(type: "int", nullable: false),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationMemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_HouseholdRegistrationMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_SystemCodeDetails_HandTypeId",
                        column: x => x.HandTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_FingerTypeId",
                table: "RegistrationMemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_HandTypeId",
                table: "RegistrationMemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_HouseholdMemberId",
                table: "RegistrationMemberFingerPrints",
                column: "HouseholdMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationMemberFingerPrints");
        }
    }
}
