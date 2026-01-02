using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddSelfRegUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SelfRegisteredEnumerators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    RegistrationCentreId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserTypeId = table.Column<int>(type: "int", nullable: true),
                    PartnerId = table.Column<int>(type: "int", nullable: true),
                    Document = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelfRegisteredEnumerators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_RegistrationCentres_RegistrationCentreId",
                        column: x => x.RegistrationCentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumerators_SystemCodeDetails_UserTypeId",
                        column: x => x.UserTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_ApprovedById",
                table: "SelfRegisteredEnumerators",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_CommunityId",
                table: "SelfRegisteredEnumerators",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_DistrictId",
                table: "SelfRegisteredEnumerators",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_PartnerId",
                table: "SelfRegisteredEnumerators",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_RegistrationCentreId",
                table: "SelfRegisteredEnumerators",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_SupervisorId",
                table: "SelfRegisteredEnumerators",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumerators_UserTypeId",
                table: "SelfRegisteredEnumerators",
                column: "UserTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SelfRegisteredEnumerators");
        }
    }
}
