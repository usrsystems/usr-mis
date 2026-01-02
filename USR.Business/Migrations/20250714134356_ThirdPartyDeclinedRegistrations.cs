using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyDeclinedRegistrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ThirdPartyDeclinedRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdPartySampleDetailId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true),
                    SurveyDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfMembers = table.Column<int>(type: "int", nullable: true),
                    GpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyDeclinedRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyDeclinedRegistrations_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyDeclinedRegistrations_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_CommunityId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_EnumeratorId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "EnumeratorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThirdPartyDeclinedRegistrations");
        }
    }
}
