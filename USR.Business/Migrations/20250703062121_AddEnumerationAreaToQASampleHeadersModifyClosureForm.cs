using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddEnumerationAreaToQASampleHeadersModifyClosureForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationAreaClosures_Enumerators_SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationAreaClosures_SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "EnumerationAreaClosures");

            migrationBuilder.RenameColumn(
                name: "TotalRegisteredHouseholdMembers",
                table: "EnumerationAreaClosures",
                newName: "TotalHouseholdMembersRegistered");

            migrationBuilder.RenameColumn(
                name: "SupervisorPhoneNumber",
                table: "EnumerationAreaClosures",
                newName: "VillageCommitteeHeadPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "SupervisorIdNumber",
                table: "EnumerationAreaClosures",
                newName: "VillageCommitteeHeadIdNumber");

            migrationBuilder.AddColumn<int>(
                name: "EnumerationAreaId",
                table: "ThirdPartySampleHeaders",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EnumeratorId",
                table: "EnumerationTeamMembers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "EnumerationTeamMembers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorName",
                table: "EnumerationAreaClosures",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartySampleHeaders_EnumerationAreaId",
                table: "ThirdPartySampleHeaders",
                column: "EnumerationAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationTeamMembers_ApplicationUserId",
                table: "EnumerationTeamMembers",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationTeamMembers_AspNetUsers_ApplicationUserId",
                table: "EnumerationTeamMembers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartySampleHeaders_EnumerationAreas_EnumerationAreaId",
                table: "ThirdPartySampleHeaders",
                column: "EnumerationAreaId",
                principalTable: "EnumerationAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumerationTeamMembers_AspNetUsers_ApplicationUserId",
                table: "EnumerationTeamMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartySampleHeaders_EnumerationAreas_EnumerationAreaId",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartySampleHeaders_EnumerationAreaId",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropIndex(
                name: "IX_EnumerationTeamMembers_ApplicationUserId",
                table: "EnumerationTeamMembers");

            migrationBuilder.DropColumn(
                name: "EnumerationAreaId",
                table: "ThirdPartySampleHeaders");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "EnumerationTeamMembers");

            migrationBuilder.DropColumn(
                name: "SupervisorName",
                table: "EnumerationAreaClosures");

            migrationBuilder.RenameColumn(
                name: "VillageCommitteeHeadPhoneNumber",
                table: "EnumerationAreaClosures",
                newName: "SupervisorPhoneNumber");

            migrationBuilder.RenameColumn(
                name: "VillageCommitteeHeadIdNumber",
                table: "EnumerationAreaClosures",
                newName: "SupervisorIdNumber");

            migrationBuilder.RenameColumn(
                name: "TotalHouseholdMembersRegistered",
                table: "EnumerationAreaClosures",
                newName: "TotalRegisteredHouseholdMembers");

            migrationBuilder.AlterColumn<int>(
                name: "EnumeratorId",
                table: "EnumerationTeamMembers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "EnumerationAreaClosures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EnumerationAreaClosures_SupervisorId",
                table: "EnumerationAreaClosures",
                column: "SupervisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumerationAreaClosures_Enumerators_SupervisorId",
                table: "EnumerationAreaClosures",
                column: "SupervisorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
