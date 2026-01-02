using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorShadowingUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.RenameColumn(
                name: "RespondentProvidedIDCardsId",
                table: "EnumeratorShadowingCheckLists",
                newName: "ExplainedAnotherEnuemratorVisitId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorShadowingCheckLists_RespondentProvidedIDCardsId",
                table: "EnumeratorShadowingCheckLists",
                newName: "IX_EnumeratorShadowingCheckLists_ExplainedAnotherEnuemratorVisitId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedAnotherEnuemratorVisitId",
                table: "EnumeratorShadowingCheckLists",
                column: "ExplainedAnotherEnuemratorVisitId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_ExplainedAnotherEnuemratorVisitId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.RenameColumn(
                name: "ExplainedAnotherEnuemratorVisitId",
                table: "EnumeratorShadowingCheckLists",
                newName: "RespondentProvidedIDCardsId");

            migrationBuilder.RenameIndex(
                name: "IX_EnumeratorShadowingCheckLists_ExplainedAnotherEnuemratorVisitId",
                table: "EnumeratorShadowingCheckLists",
                newName: "IX_EnumeratorShadowingCheckLists_RespondentProvidedIDCardsId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_RespondentProvidedIDCardsId",
                table: "EnumeratorShadowingCheckLists",
                column: "RespondentProvidedIDCardsId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
