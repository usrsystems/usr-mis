using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdpartyShadowingQuestionsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.RenameColumn(
                name: "SupervisorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "ExplainedAnotherEnuemratorVisitId");

            migrationBuilder.RenameColumn(
                name: "RespondentProvidedIDCardsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "EffortToGetPhoneNumberId");

            migrationBuilder.RenameColumn(
                name: "EffortToGetPhoneNumber",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "UniqueHouseholdId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_SupervisorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "IX_ThirdPartyEnumeratorShadowingCheckLists_ExplainedAnotherEnuemratorVisitId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentProvidedIDCardsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "IX_ThirdPartyEnumeratorShadowingCheckLists_EffortToGetPhoneNumberId");

            migrationBuilder.AlterColumn<int>(
                name: "AnsweredQuestionsWellId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "InterviewDurationInMinutes",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_EffortToGetPhoneNumberId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "EffortToGetPhoneNumberId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedAnotherEnuemratorVisitId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "ExplainedAnotherEnuemratorVisitId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_EffortToGetPhoneNumberId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedAnotherEnuemratorVisitId",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "InterviewDurationInMinutes",
                table: "ThirdPartyEnumeratorShadowingCheckLists");

            migrationBuilder.RenameColumn(
                name: "UniqueHouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "EffortToGetPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "ExplainedAnotherEnuemratorVisitId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "SupervisorAssessmentRatingId");

            migrationBuilder.RenameColumn(
                name: "EffortToGetPhoneNumberId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "RespondentProvidedIDCardsId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_ExplainedAnotherEnuemratorVisitId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "IX_ThirdPartyEnumeratorShadowingCheckLists_SupervisorAssessmentRatingId");

            migrationBuilder.RenameIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_EffortToGetPhoneNumberId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                newName: "IX_ThirdPartyEnumeratorShadowingCheckLists_RespondentProvidedIDCardsId");

            migrationBuilder.AlterColumn<int>(
                name: "AnsweredQuestionsWellId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyEnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_CollectedThumbprintId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "CollectedThumbprintId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "RespondentProvidedIDCardsId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_SystemCodeDetails_SupervisorAssessmentRatingId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "SupervisorAssessmentRatingId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyEnumeratorShadowingCheckLists_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyEnumeratorShadowingCheckLists",
                column: "HouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
