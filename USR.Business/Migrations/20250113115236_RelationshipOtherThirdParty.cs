using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RelationshipOtherThirdParty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_HouseholdCharacteristics_HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_HouseholdServices_HouseholdServicesId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdServices_HouseholdId",
                table: "ThirdPartyHouseholdServices");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdServicesId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMonthsAway_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdIncomes_ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdAssets_ThirdPartyHouseholdId",
                table: "HouseholdAssets");

            migrationBuilder.DropColumn(
                name: "HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "HouseholdServicesId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdAssets");

            migrationBuilder.RenameColumn(
                name: "ApplicantRelationship",
                table: "ThirdPartyHouseholds",
                newName: "ApplicantRelationshipOther");

            migrationBuilder.AddColumn<int>(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_HouseholdId",
                table: "ThirdPartyHouseholdServices",
                column: "HouseholdId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantRelationshipId",
                principalTable: "SystemCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholdServices_HouseholdId",
                table: "ThirdPartyHouseholdServices");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "ApplicantRelationshipId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.RenameColumn(
                name: "ApplicantRelationshipOther",
                table: "ThirdPartyHouseholds",
                newName: "ApplicantRelationship");

            migrationBuilder.AddColumn<int>(
                name: "HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HouseholdServicesId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_HouseholdId",
                table: "ThirdPartyHouseholdServices",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdCharacteristicsHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdServicesId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMonthsAway_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdIncomes_ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_HouseholdCharacteristics_HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdCharacteristicsHouseholdId",
                principalTable: "HouseholdCharacteristics",
                principalColumn: "HouseholdId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_HouseholdServices_HouseholdServicesId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdServicesId",
                principalTable: "HouseholdServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
