using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ReceivedByToDataCollectionFirmDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReceivedById",
                table: "DataCollectionFirmDevices",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataCollectionFirmDevices_ReceivedById",
                table: "DataCollectionFirmDevices",
                column: "ReceivedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DataCollectionFirmDevices_AspNetUsers_ReceivedById",
                table: "DataCollectionFirmDevices",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DataCollectionFirmDevices_AspNetUsers_ReceivedById",
                table: "DataCollectionFirmDevices");

            migrationBuilder.DropIndex(
                name: "IX_DataCollectionFirmDevices_ReceivedById",
                table: "DataCollectionFirmDevices");

            migrationBuilder.DropColumn(
                name: "ReceivedById",
                table: "DataCollectionFirmDevices");
        }
    }
}
