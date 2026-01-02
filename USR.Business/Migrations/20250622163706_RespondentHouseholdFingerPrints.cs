using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RespondentHouseholdFingerPrints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "HouseholdMemberFingerPrints",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "RespondentHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMemberFingerPrints_RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints",
                column: "RespondentHouseholdId");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMemberFingerPrints_Households_RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints",
                column: "RespondentHouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_Households_RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints",
                column: "RespondentHouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMemberFingerPrints_Households_RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMemberMissingFingerPrints_Households_RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMemberMissingFingerPrints_RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMemberFingerPrints_RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints");

            migrationBuilder.DropColumn(
                name: "RespondentHouseholdId",
                table: "HouseholdMemberMissingFingerPrints");

            migrationBuilder.DropColumn(
                name: "RespondentHouseholdId",
                table: "HouseholdMemberFingerPrints");

            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "HouseholdMemberMissingFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HouseholdMemberId",
                table: "HouseholdMemberFingerPrints",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
