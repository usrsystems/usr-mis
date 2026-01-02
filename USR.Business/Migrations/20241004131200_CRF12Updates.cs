using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class CRF12Updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicantConsentId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicantConsentReasonId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicantConsentReasonsOther",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LostChildrenUnder5YearsId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfChildrenDied",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfWomenDied",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherCountryCode",
                table: "Households",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WomanDiedDuringBirthId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicantConsentOther",
                table: "HouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisabilityTypeId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberConsentId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberConsentReasonId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DrySeasonWaterSourceOther",
                table: "HouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LightingSourceId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LightingSourceOther",
                table: "HouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WallTypeId",
                table: "HouseholdCharacteristics",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WallTypeOther",
                table: "HouseholdCharacteristics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Households_ApplicantConsentId",
                table: "Households",
                column: "ApplicantConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_ApplicantConsentReasonId",
                table: "Households",
                column: "ApplicantConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_LostChildrenUnder5YearsId",
                table: "Households",
                column: "LostChildrenUnder5YearsId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_WomanDiedDuringBirthId",
                table: "Households",
                column: "WomanDiedDuringBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_DisabilityTypeId",
                table: "HouseholdMembers",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MemberConsentId",
                table: "HouseholdMembers",
                column: "MemberConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MemberConsentReasonId",
                table: "HouseholdMembers",
                column: "MemberConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers",
                column: "NominatedAsAlternateHHHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers",
                column: "WorkedInOwnHouseholdFarmingId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonWaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_LightingSourceId",
                table: "HouseholdCharacteristics",
                column: "LightingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_WallTypeId",
                table: "HouseholdCharacteristics",
                column: "WallTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonWaterSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics",
                column: "DrySeasonWaterSourceTimeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_LightingSourceId",
                table: "HouseholdCharacteristics",
                column: "LightingSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_WallTypeId",
                table: "HouseholdCharacteristics",
                column: "WallTypeId",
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
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "HouseholdMembers",
                column: "MemberConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberConsentReasonId",
                table: "HouseholdMembers",
                column: "MemberConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers",
                column: "NominatedAsAlternateHHHeadId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers",
                column: "WorkedInOwnHouseholdFarmingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentId",
                table: "Households",
                column: "ApplicantConsentId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentReasonId",
                table: "Households",
                column: "ApplicantConsentReasonId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_LostChildrenUnder5YearsId",
                table: "Households",
                column: "LostChildrenUnder5YearsId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_WomanDiedDuringBirthId",
                table: "Households",
                column: "WomanDiedDuringBirthId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_LightingSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdCharacteristics_SystemCodeDetails_WallTypeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_MemberConsentReasonId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_ApplicantConsentReasonId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_LostChildrenUnder5YearsId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_WomanDiedDuringBirthId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_ApplicantConsentId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_ApplicantConsentReasonId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_LostChildrenUnder5YearsId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_WomanDiedDuringBirthId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_MemberConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_MemberConsentReasonId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_LightingSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdCharacteristics_WallTypeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentReasonId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentReasonsOther",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "LostChildrenUnder5YearsId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "NumberOfChildrenDied",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "NumberOfWomenDied",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "OtherCountryCode",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "WomanDiedDuringBirthId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "ApplicantConsentOther",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "DisabilityTypeId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "MemberConsentReasonId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "NominatedAsAlternateHHHeadId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "WorkedInOwnHouseholdFarmingId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "DrySeasonWaterSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "DrySeasonWaterSourceOther",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "DrySeasonWaterSourceTimeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "LightingSourceId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "LightingSourceOther",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "WallTypeId",
                table: "HouseholdCharacteristics");

            migrationBuilder.DropColumn(
                name: "WallTypeOther",
                table: "HouseholdCharacteristics");
        }
    }
}
