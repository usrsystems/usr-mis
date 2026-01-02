using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyTablesUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasDisabilityId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics");


            migrationBuilder.DropColumn(
                name: "Srn",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "SpouseId",
                table: "ThirdPartyHouseholdFamilyTrees");


            migrationBuilder.RenameColumn(
                name: "Phase",
                table: "ThirdPartyHouseholdMembers",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "IsLactatingId",
                table: "ThirdPartyHouseholdMembers",
                newName: "RelationshipToHeadId");

            migrationBuilder.RenameColumn(
                name: "HasDisabilityId",
                table: "ThirdPartyHouseholdMembers",
                newName: "MemberFingerprintConsentId");

            migrationBuilder.RenameColumn(
                name: "DisabilityTypeId",
                table: "ThirdPartyHouseholdMembers",
                newName: "MemberFacialConsentId");

            migrationBuilder.RenameColumn(
                name: "CRFVersion",
                table: "ThirdPartyHouseholdMembers",
                newName: "ParentNodeUniqueId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsLactatingId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_RelationshipToHeadId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasDisabilityId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_MemberFingerprintConsentId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_DisabilityTypeId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_MemberFacialConsentId");

            migrationBuilder.RenameColumn(
                name: "YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplaced");

            migrationBuilder.AddColumn<int>(
                name: "AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberConsentOther",
                table: "ThirdPartyHouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpouseUniqueId",
                table: "ThirdPartyHouseholdFamilyTrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DigitalPaymentsPhoneNumber",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NumberOfPlots",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchasesPhoneNumber",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers",
                column: "AvaillableToWorkImmidiatelyId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsMalnutritionedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "PurchasesUsingMobilePhoneNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReceivesHumanitarianAidId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "PurchasesUsingMobilePhoneNumberId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "ReceivesHumanitarianAidId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers",
                column: "AvaillableToWorkImmidiatelyId",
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

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberFacialConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberFacialConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberFingerprintConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberFingerprintConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_RelationshipToHeadId",
                table: "ThirdPartyHouseholdMembers",
                column: "RelationshipToHeadId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberFacialConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberFingerprintConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_RelationshipToHeadId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "AvaillableToWorkImmidiatelyId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentId",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentOther",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "SpouseUniqueId",
                table: "ThirdPartyHouseholdFamilyTrees");

            migrationBuilder.DropColumn(
                name: "DigitalPaymentsPhoneNumber",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "NumberOfPlots",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "PurchasesPhoneNumber",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "PurchasesUsingMobilePhoneNumberId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "ReceivesHumanitarianAidId",
                table: "ThirdPartyHouseholdCharacteristics");

            migrationBuilder.RenameColumn(
                name: "RelationshipToHeadId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IsLactatingId");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "ThirdPartyHouseholdMembers",
                newName: "Phase");

            migrationBuilder.RenameColumn(
                name: "ParentNodeUniqueId",
                table: "ThirdPartyHouseholdMembers",
                newName: "CRFVersion");

            migrationBuilder.RenameColumn(
                name: "MemberFingerprintConsentId",
                table: "ThirdPartyHouseholdMembers",
                newName: "HasDisabilityId");

            migrationBuilder.RenameColumn(
                name: "MemberFacialConsentId",
                table: "ThirdPartyHouseholdMembers",
                newName: "DisabilityTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_RelationshipToHeadId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_IsLactatingId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberFingerprintConsentId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_HasDisabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberFacialConsentId",
                table: "ThirdPartyHouseholdMembers",
                newName: "IX_ThirdPartyHouseholdMembers_DisabilityTypeId");

            migrationBuilder.RenameColumn(
                name: "YearsDisplaced",
                table: "ThirdPartyHouseholdCharacteristics",
                newName: "YearsDisplacedId");

            migrationBuilder.AddColumn<string>(
                name: "Srn",
                table: "ThirdPartyHouseholds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SpouseId",
                table: "ThirdPartyHouseholdFamilyTrees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartySampleDetailId",
                table: "ThirdPartyDeclinedRegistrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristics_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "YearsDisplacedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyDeclinedRegistrations_ThirdPartySampleDetailId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "ThirdPartySampleDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyDeclinedRegistrations_ThirdPartySampleDetails_ThirdPartySampleDetailId",
                table: "ThirdPartyDeclinedRegistrations",
                column: "ThirdPartySampleDetailId",
                principalTable: "ThirdPartySampleDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristics",
                column: "YearsDisplacedId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                table: "ThirdPartyHouseholdMembers",
                column: "DisabilityTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasDisabilityId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasDisabilityId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsLactatingId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsLactatingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
