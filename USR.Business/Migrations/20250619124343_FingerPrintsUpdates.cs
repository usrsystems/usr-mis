using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FingerPrintsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberFingerPrints");

            migrationBuilder.CreateTable(
                name: "HouseholdMemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    Iso = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bmp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Wsq = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdMemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdMemberMissingFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdMemberMissingFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberMissingFingerPrints_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMemberMissingFingerPrints_SystemCodeDetails_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberFingerPrints_FingerTypeId",
                table: "HouseholdMemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberFingerPrints_HouseholdMemberId",
                table: "HouseholdMemberFingerPrints",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_HouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_ReasonId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "ReasonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdMemberFingerPrints");

            migrationBuilder.DropTable(
                name: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.CreateTable(
                name: "MemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false),
                    HandTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerPrintJPEGImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintWSQImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberFingerPrints_SystemCodeDetails_HandTypeId",
                        column: x => x.HandTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_FingerTypeId",
                table: "MemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_HandTypeId",
                table: "MemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_HouseholdMemberId",
                table: "MemberFingerPrints",
                column: "HouseholdMemberId");
        }
    }
}
