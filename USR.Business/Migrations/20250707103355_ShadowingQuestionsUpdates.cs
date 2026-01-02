using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ShadowingQuestionsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.DropColumn(
                name: "InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AlterColumn<int>(
                name: "AnsweredQuestionsWellId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<decimal>(
                name: "InterviewDurationInMinutes",
                table: "EnumeratorShadowingCheckLists",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InterviewDurationInMinutes",
                table: "EnumeratorShadowingCheckLists");

            migrationBuilder.AlterColumn<int>(
                name: "AnsweredQuestionsWellId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorShadowingCheckLists_InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorShadowingCheckLists_SystemCodeDetails_InterviewDurationInMinutesId",
                table: "EnumeratorShadowingCheckLists",
                column: "InterviewDurationInMinutesId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
