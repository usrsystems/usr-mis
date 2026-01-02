using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class PartnerSelfregistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "Enumerators",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirh",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "SelfRegisteredPartner",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PartnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PartnerTypeId = table.Column<int>(type: "int", nullable: false),
                    RegistrationReasonId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Cellphone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonTelephone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    ContactPersonEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusChangedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusChangeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeOne = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeTwo = table.Column<int>(type: "int", nullable: true),
                    Document = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelfRegisteredPartner", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartner_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartner_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartner_SystemCodeDetails_PartnerTypeId",
                        column: x => x.PartnerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartner_SystemCodeDetails_RegistrationReasonId",
                        column: x => x.RegistrationReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartner_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartner_ApprovedById",
                table: "SelfRegisteredPartner",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartner_DocumentTypeId",
                table: "SelfRegisteredPartner",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartner_PartnerTypeId",
                table: "SelfRegisteredPartner",
                column: "PartnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartner_RegistrationReasonId",
                table: "SelfRegisteredPartner",
                column: "RegistrationReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartner_StatusId",
                table: "SelfRegisteredPartner",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SelfRegisteredPartner");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Enumerators");

            migrationBuilder.DropColumn(
                name: "DateOfBirh",
                table: "AspNetUsers");
        }
    }
}
