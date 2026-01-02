using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdpartyFingerPrintsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThirdPartyMemberFingerPrints",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.RenameTable(
                name: "ThirdPartyMemberFingerPrints",
                newName: "ThirdPartyHouseholdMemberFingerPrints");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyMemberFingerPrints_RespondentHouseholdId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                newName: "IX_ThirdPartyHouseholdMemberFingerPrints_RespondentHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyMemberFingerPrints_HouseholdMemberId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                newName: "IX_ThirdPartyHouseholdMemberFingerPrints_HouseholdMemberId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyMemberFingerPrints_FingerTypeId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                newName: "IX_ThirdPartyHouseholdMemberFingerPrints_FingerTypeId");

            migrationBuilder.AlterColumn<decimal>(
                name: "HealthFacilityDistance",
                table: "ThirdPartyHouseholdServices",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "NonAgriculturalLandTotalPlotsArea",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThirdPartyHouseholdMemberFingerPrints",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                column: "FingerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                column: "HouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                table: "ThirdPartyHouseholdMemberFingerPrints",
                column: "RespondentHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyHouseholdMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyHouseholdMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholdMemberFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                table: "ThirdPartyHouseholdMemberFingerPrints");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ThirdPartyHouseholdMemberFingerPrints",
                table: "ThirdPartyHouseholdMemberFingerPrints");

            migrationBuilder.RenameTable(
                name: "ThirdPartyHouseholdMemberFingerPrints",
                newName: "ThirdPartyMemberFingerPrints");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMemberFingerPrints_RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "IX_ThirdPartyMemberFingerPrints_RespondentHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMemberFingerPrints_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "IX_ThirdPartyMemberFingerPrints_HouseholdMemberId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyHouseholdMemberFingerPrints_FingerTypeId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "IX_ThirdPartyMemberFingerPrints_FingerTypeId");

            migrationBuilder.AlterColumn<int>(
                name: "HealthFacilityDistance",
                table: "ThirdPartyHouseholdServices",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NonAgriculturalLandTotalPlotsArea",
                table: "ThirdPartyHouseholdCharacteristics",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ThirdPartyMemberFingerPrints",
                table: "ThirdPartyMemberFingerPrints",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                table: "ThirdPartyMemberFingerPrints",
                column: "FingerTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints",
                column: "RespondentHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
