using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorChecklist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumeratorShadowingCheckLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    AgreedToProvideInfoId = table.Column<int>(type: "int", nullable: false),
                    ReasonForNotAgreeing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InterviewLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorIntroducedId = table.Column<int>(type: "int", nullable: false),
                    ExplainedObjectiveId = table.Column<int>(type: "int", nullable: false),
                    AllowedQuestionsId = table.Column<int>(type: "int", nullable: false),
                    AnsweredQuestionsWellId = table.Column<int>(type: "int", nullable: false),
                    AppliedHouseholdDefinitionId = table.Column<int>(type: "int", nullable: false),
                    HouseholdDefinition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RespondentIsAdultId = table.Column<int>(type: "int", nullable: false),
                    RespondentIsHouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    AskedForIDDocumentsId = table.Column<int>(type: "int", nullable: false),
                    RespondentProvidedIDCardsId = table.Column<int>(type: "int", nullable: false),
                    UsedIDCardsForDataId = table.Column<int>(type: "int", nullable: false),
                    AskedAllQuestionsId = table.Column<int>(type: "int", nullable: false),
                    EffortToGetPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AskedLeadingQuestionsId = table.Column<int>(type: "int", nullable: false),
                    VerifiedAssetsId = table.Column<int>(type: "int", nullable: false),
                    PleasantThroughoutId = table.Column<int>(type: "int", nullable: false),
                    RespondentUncomfortableId = table.Column<int>(type: "int", nullable: false),
                    ReasonUncomfortable = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReadBiometricConsentScriptId = table.Column<int>(type: "int", nullable: false),
                    CollectedThumbprintId = table.Column<int>(type: "int", nullable: false),
                    ProvidedReceiptIdId = table.Column<int>(type: "int", nullable: true),
                    SatisfiedWithDataQualityId = table.Column<int>(type: "int", nullable: false),
                    InterviewDurationInMinutesId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorAssessmentRatingId = table.Column<int>(type: "int", nullable: false),
                    SupervisorAssessmentRatingId = table.Column<int>(type: "int", nullable: false),
                    SupervisorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorShadowingCheckLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AgreedToProvideInfoId",
                        column: x => x.AgreedToProvideInfoId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AllowedQuestionsId",
                        column: x => x.AllowedQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AnsweredQuestionsWellId",
                        column: x => x.AnsweredQuestionsWellId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AppliedHouseholdDefinitionId",
                        column: x => x.AppliedHouseholdDefinitionId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AskedAllQuestionsId",
                        column: x => x.AskedAllQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AskedForIDDocumentsId",
                        column: x => x.AskedForIDDocumentsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_AskedLeadingQuestionsId",
                        column: x => x.AskedLeadingQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_EnumeratorAssessmentRatingId",
                        column: x => x.EnumeratorAssessmentRatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_EnumeratorIntroducedId",
                        column: x => x.EnumeratorIntroducedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedObjectiveId",
                        column: x => x.ExplainedObjectiveId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                        column: x => x.InterviewDurationInMinutesId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_PleasantThroughoutId",
                        column: x => x.PleasantThroughoutId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptIdId",
                        column: x => x.ProvidedReceiptIdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ReadBiometricConsentScriptId",
                        column: x => x.ReadBiometricConsentScriptId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentIsAdultId",
                        column: x => x.RespondentIsAdultId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentIsHouseholdMemberId",
                        column: x => x.RespondentIsHouseholdMemberId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                        column: x => x.RespondentProvidedIDCardsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentUncomfortableId",
                        column: x => x.RespondentUncomfortableId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_SatisfiedWithDataQualityId",
                        column: x => x.SatisfiedWithDataQualityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                        column: x => x.SupervisorAssessmentRatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_UsedIDCardsForDataId",
                        column: x => x.UsedIDCardsForDataId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_VerifiedAssetsId",
                        column: x => x.VerifiedAssetsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AgreedToProvideInfoId",
                table: "EnumeratorShadowingCheckLists",
                column: "AgreedToProvideInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AllowedQuestionsId",
                table: "EnumeratorShadowingCheckLists",
                column: "AllowedQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AnsweredQuestionsWellId",
                table: "EnumeratorShadowingCheckLists",
                column: "AnsweredQuestionsWellId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AppliedHouseholdDefinitionId",
                table: "EnumeratorShadowingCheckLists",
                column: "AppliedHouseholdDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AskedAllQuestionsId",
                table: "EnumeratorShadowingCheckLists",
                column: "AskedAllQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AskedForIDDocumentsId",
                table: "EnumeratorShadowingCheckLists",
                column: "AskedForIDDocumentsId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_AskedLeadingQuestionsId",
                table: "EnumeratorShadowingCheckLists",
                column: "AskedLeadingQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_CreatedById",
                table: "EnumeratorShadowingCheckLists",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_EnumeratorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists",
                column: "EnumeratorAssessmentRatingId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_EnumeratorId",
                table: "EnumeratorShadowingCheckLists",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_EnumeratorIntroducedId",
                table: "EnumeratorShadowingCheckLists",
                column: "EnumeratorIntroducedId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ExplainedObjectiveId",
                table: "EnumeratorShadowingCheckLists",
                column: "ExplainedObjectiveId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_HouseholdId",
                table: "EnumeratorShadowingCheckLists",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ModifiedById",
                table: "EnumeratorShadowingCheckLists",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_PleasantThroughoutId",
                table: "EnumeratorShadowingCheckLists",
                column: "PleasantThroughoutId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ProvidedReceiptIdId",
                table: "EnumeratorShadowingCheckLists",
                column: "ProvidedReceiptIdId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_ReadBiometricConsentScriptId",
                table: "EnumeratorShadowingCheckLists",
                column: "ReadBiometricConsentScriptId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_RespondentIsAdultId",
                table: "EnumeratorShadowingCheckLists",
                column: "RespondentIsAdultId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_RespondentIsHouseholdMemberId",
                table: "EnumeratorShadowingCheckLists",
                column: "RespondentIsHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_RespondentProvidedIDCardsId",
                table: "EnumeratorShadowingCheckLists",
                column: "RespondentProvidedIDCardsId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_RespondentUncomfortableId",
                table: "EnumeratorShadowingCheckLists",
                column: "RespondentUncomfortableId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_SatisfiedWithDataQualityId",
                table: "EnumeratorShadowingCheckLists",
                column: "SatisfiedWithDataQualityId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_SupervisorAssessmentRatingId",
                table: "EnumeratorShadowingCheckLists",
                column: "SupervisorAssessmentRatingId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_UsedIDCardsForDataId",
                table: "EnumeratorShadowingCheckLists",
                column: "UsedIDCardsForDataId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_VerifiedAssetsId",
                table: "EnumeratorShadowingCheckLists",
                column: "VerifiedAssetsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumeratorShadowingCheckLists");
        }
    }
}
