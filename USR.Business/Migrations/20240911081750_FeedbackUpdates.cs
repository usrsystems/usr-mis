using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class FeedbackUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocalizationResourceTranslations");

            migrationBuilder.DropTable(
                name: "LocalizationResources");

            migrationBuilder.DropIndex(
                name: "IX_Households_StatusId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdAssets_AssetTypeId",
                table: "HouseholdAssets");

            migrationBuilder.DropIndex(
                name: "IX_DataValidationExceptions_DataValidationRuleId",
                table: "DataValidationExceptions");

            migrationBuilder.CreateIndex(
                name: "IX_Households_StatusId_CommunityId",
                table: "Households",
                column: "StatusId")
                .Annotation("SqlServer:Include", new[] { "CommunityId" });

            migrationBuilder.CreateIndex(
                name: "IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate",
                table: "Households",
                column: "TypeId")
                .Annotation("SqlServer:Include", new[] { "RegistrationCentreId", "CommunityId", "SurveyDate", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_Households_WelfareScore",
                table: "Households",
                column: "WelfareScore");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_AssetTypeId_AssetId_AssetNumber",
                table: "HouseholdAssets",
                columns: new[] { "AssetTypeId", "HouseholdId" })
                .Annotation("SqlServer:Include", new[] { "AssetId", "AssetNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdMemberId",
                table: "DataValidationExceptions",
                column: "DataValidationRuleId")
                .Annotation("SqlServer:Include", new[] { "CrfHouseholdMemberId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrfHouseholdMembers_ImportId",
                table: "CrfHouseholdMembers",
                column: "ImportId");

            migrationBuilder.AddForeignKey(
                name: "FK_CrfHouseholdMembers_ScopeDataImports_ImportId",
                table: "CrfHouseholdMembers",
                column: "ImportId",
                principalTable: "ScopeDataImports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CrfHouseholdMembers_ScopeDataImports_ImportId",
                table: "CrfHouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_Households_StatusId_CommunityId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_WelfareScore",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdAssets_AssetTypeId_AssetId_AssetNumber",
                table: "HouseholdAssets");

            migrationBuilder.DropIndex(
                name: "IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdMemberId",
                table: "DataValidationExceptions");

            migrationBuilder.DropIndex(
                name: "IX_CrfHouseholdMembers_ImportId",
                table: "CrfHouseholdMembers");

            migrationBuilder.CreateTable(
                name: "LocalizationResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceKey = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationResources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocalizationResourceTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationResourceTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalizationResourceTranslations_LocalizationResources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "LocalizationResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Households_StatusId",
                table: "Households",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_AssetTypeId",
                table: "HouseholdAssets",
                column: "AssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataValidationExceptions_DataValidationRuleId",
                table: "DataValidationExceptions",
                column: "DataValidationRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalizationResourceTranslations_ResourceId",
                table: "LocalizationResourceTranslations",
                column: "ResourceId");
        }
    }
}
