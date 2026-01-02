using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RenameSelfReg3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SelfRegisteredPartners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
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
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelfRegisteredPartners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartners_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartners_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartners_SystemCodeDetails_PartnerTypeId",
                        column: x => x.PartnerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartners_SystemCodeDetails_RegistrationReasonId",
                        column: x => x.RegistrationReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredPartners_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_ApprovedById",
                table: "SelfRegisteredPartners",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_DocumentTypeId",
                table: "SelfRegisteredPartners",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_PartnerTypeId",
                table: "SelfRegisteredPartners",
                column: "PartnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_RegistrationReasonId",
                table: "SelfRegisteredPartners",
                column: "RegistrationReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_StatusId",
                table: "SelfRegisteredPartners",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SelfRegisteredPartners");
        }
    }
}
