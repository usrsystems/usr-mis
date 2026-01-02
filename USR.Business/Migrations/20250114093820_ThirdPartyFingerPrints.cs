using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyFingerPrints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_MemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.CreateTable(
                name: "ThirdPartyMemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerPrintJPEGImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintWSQImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HandTypeId = table.Column<int>(type: "int", nullable: false),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false),
                    ThirdPartyHouseholdMemberId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyMemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_HandTypeId",
                        column: x => x.HandTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                        column: x => x.ThirdPartyHouseholdMemberId,
                        principalTable: "ThirdPartyHouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberFingerPrints_FingerTypeId",
                table: "ThirdPartyMemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberFingerPrints_HandTypeId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberFingerPrints_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThirdPartyMemberFingerPrints");

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
