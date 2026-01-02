using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class UpdateThirdPartyTablesToMirrorRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_HandTypeId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyMemberFingerPrints_HandTypeId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropColumn(
                name: "HandTypeId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.RenameColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "RespondentHouseholdId");

            migrationBuilder.RenameColumn(
                name: "FingerPrintWSQImage",
                table: "ThirdPartyMemberFingerPrints",
                newName: "Wsq");

            migrationBuilder.RenameColumn(
                name: "FingerPrintTemplate",
                table: "ThirdPartyMemberFingerPrints",
                newName: "Iso");

            migrationBuilder.RenameColumn(
                name: "FingerPrintJPEGImage",
                table: "ThirdPartyMemberFingerPrints",
                newName: "Bmp");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "IX_ThirdPartyMemberFingerPrints_RespondentHouseholdId");

            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "PassportPhoto",
                table: "ThirdPartyHouseholdMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssetPhoto",
                table: "ThirdPartyHouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsAltitude",
                table: "ThirdPartyHouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLatitude",
                table: "ThirdPartyHouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GpsLongitude",
                table: "ThirdPartyHouseholdAssets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ThirdPartyEnumeratorShadowingCheckLists",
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
                    ProvidedReceiptId = table.Column<int>(type: "int", nullable: false),
                    SatisfiedWithDataQualityId = table.Column<int>(type: "int", nullable: false),
                    InterviewDurationInMinutesId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorAssessmentRatingId = table.Column<int>(type: "int", nullable: false),
                    SupervisorAssessmentRatingId = table.Column<int>(type: "int", nullable: false),
                    SupervisorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShadowingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyEnumeratorShadowingCheckLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AgreedToProvideInfoId",
                        column: x => x.AgreedToProvideInfoId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AllowedQuestionsId",
                        column: x => x.AllowedQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AnsweredQuestionsWellId",
                        column: x => x.AnsweredQuestionsWellId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AppliedHouseholdDefinitionId",
                        column: x => x.AppliedHouseholdDefinitionId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AskedAllQuestionsId",
                        column: x => x.AskedAllQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AskedForIDDocumentsId",
                        column: x => x.AskedForIDDocumentsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_AskedLeadingQuestionsId",
                        column: x => x.AskedLeadingQuestionsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                        column: x => x.CollectedThumbprintId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_EnumeratorAssessmentRatingId",
                        column: x => x.EnumeratorAssessmentRatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_EnumeratorIntroducedId",
                        column: x => x.EnumeratorIntroducedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedObjectiveId",
                        column: x => x.ExplainedObjectiveId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                        column: x => x.InterviewDurationInMinutesId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_PleasantThroughoutId",
                        column: x => x.PleasantThroughoutId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_ProvidedReceiptId",
                        column: x => x.ProvidedReceiptId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_ReadBiometricConsentScriptId",
                        column: x => x.ReadBiometricConsentScriptId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentIsAdultId",
                        column: x => x.RespondentIsAdultId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentIsHouseholdMemberId",
                        column: x => x.RespondentIsHouseholdMemberId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                        column: x => x.RespondentProvidedIDCardsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentUncomfortableId",
                        column: x => x.RespondentUncomfortableId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_SatisfiedWithDataQualityId",
                        column: x => x.SatisfiedWithDataQualityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                        column: x => x.SupervisorAssessmentRatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_UsedIDCardsForDataId",
                        column: x => x.UsedIDCardsForDataId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_VerifiedAssetsId",
                        column: x => x.VerifiedAssetsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyEnumeratorShadowingCheckLists_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdApprovalEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    RejectionResponseId = table.Column<int>(type: "int", nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdApprovalEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdApprovalEntries_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdApprovalEntries_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdApprovalEntries_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdApprovalEntries_SystemCodeDetails_RejectionResponseId",
                        column: x => x.RejectionResponseId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdApprovalEntries_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdFamilyTrees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    ParentUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    SpouseId = table.Column<int>(type: "int", nullable: true),
                    Width = table.Column<double>(type: "float", nullable: false),
                    Height = table.Column<double>(type: "float", nullable: false),
                    X = table.Column<double>(type: "float", nullable: false),
                    Y = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdFamilyTrees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdFamilyTrees_SystemCodeDetails_RelationshipId",
                        column: x => x.RelationshipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdFamilyTrees_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdMemberDisabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: false),
                    ThirdPartyHouseholdMemberId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdMemberDisabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberDisabilities_HouseholdMembers_MemberId",
                        column: x => x.MemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberDisabilities_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                        column: x => x.ThirdPartyHouseholdMemberId,
                        principalTable: "ThirdPartyHouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdMemberMissingFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RespondentHouseholdId = table.Column<int>(type: "int", nullable: true),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: true),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdMemberMissingFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_SystemCodeDetails_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "ThirdPartyHouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMemberMissingFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                        column: x => x.RespondentHouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyMemberAgricultureActivities",
                columns: table => new
                {
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    AgricultureActivityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyMemberAgricultureActivities", x => new { x.HouseholdMemberId, x.AgricultureActivityId });
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId",
                        column: x => x.AgricultureActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyMemberAgricultureActivities_ThirdPartyHouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "ThirdPartyHouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyRandomSurveyResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    ResponseValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyRandomSurveyResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyRandomSurveyResponses_CRFQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "CRFQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyRandomSurveyResponses_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyRegistrationErrorLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    ErrorLogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondentName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyRegistrationErrorLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyRegistrationErrorLogs_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AgreedToProvideInfoId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AgreedToProvideInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AllowedQuestionsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AllowedQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AnsweredQuestionsWellId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AnsweredQuestionsWellId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AppliedHouseholdDefinitionId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AppliedHouseholdDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AskedAllQuestionsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AskedAllQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AskedForIDDocumentsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AskedForIDDocumentsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_AskedLeadingQuestionsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "AskedLeadingQuestionsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_CreatedById",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_EnumeratorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "EnumeratorAssessmentRatingId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_EnumeratorId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_EnumeratorIntroducedId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "EnumeratorIntroducedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_ExplainedObjectiveId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "ExplainedObjectiveId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_ModifiedById",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_PleasantThroughoutId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "PleasantThroughoutId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_ProvidedReceiptId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "ProvidedReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_ReadBiometricConsentScriptId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "ReadBiometricConsentScriptId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentIsAdultId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "RespondentIsAdultId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentIsHouseholdMemberId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "RespondentIsHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentProvidedIDCardsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "RespondentProvidedIDCardsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentUncomfortableId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "RespondentUncomfortableId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_SatisfiedWithDataQualityId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "SatisfiedWithDataQualityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_SupervisorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "SupervisorAssessmentRatingId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_UsedIDCardsForDataId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "UsedIDCardsForDataId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_VerifiedAssetsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "VerifiedAssetsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdApprovalEntries_EnumeratorId",
                table: "ThirdPartyHouseholdApprovalEntries",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdApprovalEntries_HouseholdId",
                table: "ThirdPartyHouseholdApprovalEntries",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdApprovalEntries_RejectionReasonId",
                table: "ThirdPartyHouseholdApprovalEntries",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdApprovalEntries_RejectionResponseId",
                table: "ThirdPartyHouseholdApprovalEntries",
                column: "RejectionResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdApprovalEntries_SupervisorId",
                table: "ThirdPartyHouseholdApprovalEntries",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdFamilyTrees_HouseholdId",
                table: "ThirdPartyHouseholdFamilyTrees",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdFamilyTrees_RelationshipId",
                table: "ThirdPartyHouseholdFamilyTrees",
                column: "RelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberDisabilities_DisabilityTypeId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberDisabilities_MemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberDisabilities_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyHouseholdMemberDisabilities",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_FingerTypeId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_HouseholdMemberId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_ReasonId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMemberMissingFingerPrints_RespondentHouseholdId",
                table: "ThirdPartyHouseholdMemberMissingFingerPrints",
                column: "RespondentHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberAgricultureActivities_AgricultureActivityId",
                table: "ThirdPartyMemberAgricultureActivities",
                column: "AgricultureActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyRandomSurveyResponses_HouseholdId",
                table: "ThirdPartyRandomSurveyResponses",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyRandomSurveyResponses_QuestionId",
                table: "ThirdPartyRandomSurveyResponses",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyRegistrationErrorLogs_EnumeratorId",
                table: "ThirdPartyRegistrationErrorLogs",
                column: "EnumeratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholds_RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints");

            migrationBuilder.DropTable(
                name: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdApprovalEntries");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdFamilyTrees");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdMemberDisabilities");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdMemberMissingFingerPrints");

            migrationBuilder.DropTable(
                name: "ThirdPartyMemberAgricultureActivities");

            migrationBuilder.DropTable(
                name: "ThirdPartyRandomSurveyResponses");

            migrationBuilder.DropTable(
                name: "ThirdPartyRegistrationErrorLogs");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropColumn(
                name: "PassportPhoto",
                table: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropColumn(
                name: "AssetPhoto",
                table: "ThirdPartyHouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsAltitude",
                table: "ThirdPartyHouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsLatitude",
                table: "ThirdPartyHouseholdAssets");

            migrationBuilder.DropColumn(
                name: "GpsLongitude",
                table: "ThirdPartyHouseholdAssets");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.RenameColumn(
                name: "Wsq",
                table: "ThirdPartyMemberFingerPrints",
                newName: "FingerPrintWSQImage");

            migrationBuilder.RenameColumn(
                name: "RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "ThirdPartyHouseholdMemberId");

            migrationBuilder.RenameColumn(
                name: "Iso",
                table: "ThirdPartyMemberFingerPrints",
                newName: "FingerPrintTemplate");

            migrationBuilder.RenameColumn(
                name: "Bmp",
                table: "ThirdPartyMemberFingerPrints",
                newName: "FingerPrintJPEGImage");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyMemberFingerPrints_RespondentHouseholdId",
                table: "ThirdPartyMemberFingerPrints",
                newName: "IX_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMemberId");

            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HandTypeId",
                table: "ThirdPartyMemberFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyMemberFingerPrints_HandTypeId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_HouseholdMembers_HouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HouseholdMemberId",
                principalTable: "HouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_HandTypeId",
                table: "ThirdPartyMemberFingerPrints",
                column: "HandTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "ThirdPartyMemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
