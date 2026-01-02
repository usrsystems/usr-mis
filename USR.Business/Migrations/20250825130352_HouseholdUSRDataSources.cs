using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdUSRDataSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DataSourceId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "ThirdPartyHouseholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DataSourceId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartnerId",
                table: "Households",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds",
                column: "AllAdultsLocatedTogetherId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_DataSourceId",
                table: "ThirdPartyHouseholds",
                column: "DataSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds",
                column: "IsNomadicHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_PartnerId",
                table: "ThirdPartyHouseholds",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_DataSourceId",
                table: "Households",
                column: "DataSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_PartnerId",
                table: "Households",
                column: "PartnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Households_Partners_PartnerId",
                table: "Households",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Households_SystemCodeDetails_DataSourceId",
                table: "Households",
                column: "DataSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_Partners_PartnerId",
                table: "ThirdPartyHouseholds",
                column: "PartnerId",
                principalTable: "Partners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds",
                column: "AllAdultsLocatedTogetherId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_DataSourceId",
                table: "ThirdPartyHouseholds",
                column: "DataSourceId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds",
                column: "IsNomadicHouseholdId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Households_Partners_PartnerId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_Households_SystemCodeDetails_DataSourceId",
                table: "Households");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_Partners_PartnerId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_DataSourceId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropForeignKey(
                name: "FK_ThirdPartyHouseholds_SystemCodeDetails_IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_DataSourceId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_ThirdPartyHouseholds_PartnerId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_Households_DataSourceId",
                table: "Households");

            migrationBuilder.DropIndex(
                name: "IX_Households_PartnerId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "AllAdultsLocatedTogetherId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "DataSourceId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "IsNomadicHouseholdId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "ThirdPartyHouseholds");

            migrationBuilder.DropColumn(
                name: "DataSourceId",
                table: "Households");

            migrationBuilder.DropColumn(
                name: "PartnerId",
                table: "Households");
        }
    }
}
