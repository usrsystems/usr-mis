using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRF13Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.RenameColumn(
                name: "IsLactatingId",
                table: "HouseholdMembers",
                newName: "PhoneOwnershipId");

            migrationBuilder.RenameColumn(
                name: "HasDisabilityId",
                table: "HouseholdMembers",
                newName: "MemberFingerprintConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_HouseholdMembers_IsLactatingId",
                table: "HouseholdMembers",
                newName: "IX_HouseholdMembers_PhoneOwnershipId");

            migrationBuilder.RenameIndex(
                name: "IX_HouseholdMembers_HasDisabilityId",
                table: "HouseholdMembers",
                newName: "IX_HouseholdMembers_MemberFingerprintConsentId");


            migrationBuilder.AddColumn<int>(
                name: "AllAdultsLocatedTogetherId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsNomadicHouseholdId",
                table: "Households",
                type: "int",
                nullable: true);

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

            migrationBuilder.AddColumn<int>(
                name: "AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HasAlternatePhoneId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberConsentOther",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberFacialConsentId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DigitalPaymentsPhoneNumber",
                table: "HouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NumberOfPlots",
                table: "HouseholdCharacteristics",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchasesPhoneNumber",
                table: "HouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_AllAdultsLocatedTogetherId",
                table: "Households",
                column: "AllAdultsLocatedTogetherId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_IsNomadicHouseholdId",
                table: "Households",
                column: "IsNomadicHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_AlternatePhoneOwnershipId",
                table: "HouseholdMembers",
                column: "AlternatePhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers",
                column: "AvaillableToWorkImmidiatelyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasAlternatePhoneId",
                table: "HouseholdMembers",
                column: "HasAlternatePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MemberFacialConsentId",
                table: "HouseholdMembers",
                column: "MemberFacialConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics",
                column: "PurchasesUsingMobilePhoneNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics",
                column: "ReceivesHumanitarianAidId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics",
                column: "PurchasesUsingMobilePhoneNumberId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics",
                column: "ReceivesHumanitarianAidId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AlternatePhoneOwnershipId",
                table: "HouseholdMembers",
                column: "AlternatePhoneOwnershipId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers",
                column: "AvaillableToWorkImmidiatelyId",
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
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberFacialConsentId",
                table: "HouseholdMembers",
                column: "MemberFacialConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberFingerprintConsentId",
                table: "HouseholdMembers",
                column: "MemberFingerprintConsentId",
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

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_AllAdultsLocatedTogetherId",
                table: "Households",
                column: "AllAdultsLocatedTogetherId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_IsNomadicHouseholdId",
                table: "Households",
                column: "IsNomadicHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberFacialConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberFingerprintConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_PhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_AllAdultsLocatedTogetherId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_IsNomadicHouseholdId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_AllAdultsLocatedTogetherId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_IsNomadicHouseholdId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_MemberFacialConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics");


            migrationBuilder.DropColumn(
                name: "AllAdultsLocatedTogetherId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "IsNomadicHouseholdId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "AlternatePhoneOwnershipId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AlternativePhoneNumber",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AvaillableToWorkImmidiatelyId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "HasAlternatePhoneId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentOther",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberFacialConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "DigitalPaymentsPhoneNumber",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "NumberOfPlots",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "PurchasesPhoneNumber",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "PurchasesUsingMobilePhoneNumberId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "ReceivesHumanitarianAidId",
                table: "HouseholdCharacteristics");

            migrationBuilder.RenameColumn(
                name: "PhoneOwnershipId",
                table: "HouseholdMembers",
                newName: "IsLactatingId");

            migrationBuilder.RenameColumn(
                name: "MemberFingerprintConsentId",
                table: "HouseholdMembers",
                newName: "HasDisabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_HouseholdMembers_PhoneOwnershipId",
                table: "HouseholdMembers",
                newName: "IX_HouseholdMembers_IsLactatingId");

            migrationBuilder.RenameIndex(
                name: "IX_HouseholdMembers_MemberFingerprintConsentId",
                table: "HouseholdMembers",
                newName: "IX_HouseholdMembers_HasDisabilityId");

            migrationBuilder.AddColumn<int>(
                name: "IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsMalnutritionedId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId",
                table: "HouseholdMembers",
                column: "HasDisabilityId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "HouseholdMembers",
                column: "IsLactatingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsMalnutritionedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
