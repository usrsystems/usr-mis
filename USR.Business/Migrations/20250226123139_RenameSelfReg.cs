using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RenameSelfReg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartner_AspNetUsers_ApprovedById",
                table: "SelfRegisteredPartner");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_DocumentTypeId",
                table: "SelfRegisteredPartner");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_PartnerTypeId",
                table: "SelfRegisteredPartner");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_RegistrationReasonId",
                table: "SelfRegisteredPartner");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_StatusId",
                table: "SelfRegisteredPartner");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SelfRegisteredPartner",
                table: "SelfRegisteredPartner");

            migrationBuilder.RenameTable(
                name: "SelfRegisteredPartner",
                newName: "SelfRegisteredPartners");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartner_StatusId",
                table: "SelfRegisteredPartners",
                newName: "IX_SelfRegisteredPartners_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartner_RegistrationReasonId",
                table: "SelfRegisteredPartners",
                newName: "IX_SelfRegisteredPartners_RegistrationReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartner_PartnerTypeId",
                table: "SelfRegisteredPartners",
                newName: "IX_SelfRegisteredPartners_PartnerTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartner_DocumentTypeId",
                table: "SelfRegisteredPartners",
                newName: "IX_SelfRegisteredPartners_DocumentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartner_ApprovedById",
                table: "SelfRegisteredPartners",
                newName: "IX_SelfRegisteredPartners_ApprovedById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SelfRegisteredPartners",
                table: "SelfRegisteredPartners",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_ApprovedById",
                table: "SelfRegisteredPartners",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_DocumentTypeId",
                table: "SelfRegisteredPartners",
                column: "DocumentTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_PartnerTypeId",
                table: "SelfRegisteredPartners",
                column: "PartnerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_RegistrationReasonId",
                table: "SelfRegisteredPartners",
                column: "RegistrationReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_StatusId",
                table: "SelfRegisteredPartners",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_ApprovedById",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_DocumentTypeId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_PartnerTypeId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_RegistrationReasonId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_SystemCodeDetails_StatusId",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SelfRegisteredPartners",
                table: "SelfRegisteredPartners");

            migrationBuilder.RenameTable(
                name: "SelfRegisteredPartners",
                newName: "SelfRegisteredPartner");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartners_StatusId",
                table: "SelfRegisteredPartner",
                newName: "IX_SelfRegisteredPartner_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartners_RegistrationReasonId",
                table: "SelfRegisteredPartner",
                newName: "IX_SelfRegisteredPartner_RegistrationReasonId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartners_PartnerTypeId",
                table: "SelfRegisteredPartner",
                newName: "IX_SelfRegisteredPartner_PartnerTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartners_DocumentTypeId",
                table: "SelfRegisteredPartner",
                newName: "IX_SelfRegisteredPartner_DocumentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SelfRegisteredPartners_ApprovedById",
                table: "SelfRegisteredPartner",
                newName: "IX_SelfRegisteredPartner_ApprovedById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SelfRegisteredPartner",
                table: "SelfRegisteredPartner",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartner_AspNetUsers_ApprovedById",
                table: "SelfRegisteredPartner",
                column: "ApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_DocumentTypeId",
                table: "SelfRegisteredPartner",
                column: "DocumentTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_PartnerTypeId",
                table: "SelfRegisteredPartner",
                column: "PartnerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_RegistrationReasonId",
                table: "SelfRegisteredPartner",
                column: "RegistrationReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartner_SystemCodeDetails_StatusId",
                table: "SelfRegisteredPartner",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
