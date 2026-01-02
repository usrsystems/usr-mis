using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class DataRequestEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CRFFormatTypeId",
                table: "DataRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DataUrgencyId",
                table: "DataRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExludePreviousHouseholdsId",
                table: "DataRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WelfareScore",
                table: "DataRequests",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WelfareScore2",
                table: "DataRequests",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WelfareScoreExpressionId",
                table: "DataRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_CRFFormatTypeId",
                table: "DataRequests",
                column: "CRFFormatTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_DataUrgencyId",
                table: "DataRequests",
                column: "DataUrgencyId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_ExludePreviousHouseholdsId",
                table: "DataRequests",
                column: "ExludePreviousHouseholdsId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_WelfareScoreExpressionId",
                table: "DataRequests",
                column: "WelfareScoreExpressionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_CRFFormatTypeId",
                table: "DataRequests",
                column: "CRFFormatTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_DataUrgencyId",
                table: "DataRequests",
                column: "DataUrgencyId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId",
                table: "DataRequests",
                column: "ExludePreviousHouseholdsId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId",
                table: "DataRequests",
                column: "WelfareScoreExpressionId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_CRFFormatTypeId",
                table: "DataRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_DataUrgencyId",
                table: "DataRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId",
                table: "DataRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId",
                table: "DataRequests");

            migrationBuilder.DropIndex(
                name: "IX_DataRequests_CRFFormatTypeId",
                table: "DataRequests");

            migrationBuilder.DropIndex(
                name: "IX_DataRequests_DataUrgencyId",
                table: "DataRequests");

            migrationBuilder.DropIndex(
                name: "IX_DataRequests_ExludePreviousHouseholdsId",
                table: "DataRequests");

            migrationBuilder.DropIndex(
                name: "IX_DataRequests_WelfareScoreExpressionId",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "CRFFormatTypeId",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "DataUrgencyId",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "ExludePreviousHouseholdsId",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "WelfareScore",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "WelfareScore2",
                table: "DataRequests");

            migrationBuilder.DropColumn(
                name: "WelfareScoreExpressionId",
                table: "DataRequests");
        }
    }
}
