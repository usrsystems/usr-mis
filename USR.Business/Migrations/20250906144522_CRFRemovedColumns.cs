using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRFRemovedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_PhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_PhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AlternativePhoneNumber",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "CRFVersion",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "Phase",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "PhoneOwnershipId",
                table: "HouseholdMembers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AlternatePhoneOwnershipId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlternativePhoneNumber",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CRFVersion",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisabilityTypeId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HasAlternatePhoneId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phase",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PhoneOwnershipId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_AlternatePhoneOwnershipId",
                table: "HouseholdMembers",
                column: "AlternatePhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_DisabilityTypeId",
                table: "HouseholdMembers",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasAlternatePhoneId",
                table: "HouseholdMembers",
                column: "HasAlternatePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_PhoneOwnershipId",
                table: "HouseholdMembers",
                column: "PhoneOwnershipId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AlternatePhoneOwnershipId",
                table: "HouseholdMembers",
                column: "AlternatePhoneOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                table: "HouseholdMembers",
                column: "DisabilityTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasAlternatePhoneId",
                table: "HouseholdMembers",
                column: "HasAlternatePhoneId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_PhoneOwnershipId",
                table: "HouseholdMembers",
                column: "PhoneOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
