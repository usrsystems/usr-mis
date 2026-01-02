using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddEnumeratorDeviceReceivedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReceivedById",
                table: "EnumeratorDevices",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_ReceivedById",
                table: "EnumeratorDevices",
                column: "ReceivedById");

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_AspNetUsers_ReceivedById",
                table: "EnumeratorDevices",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnumeratorDevices_AspNetUsers_ReceivedById",
                table: "EnumeratorDevices");

            migrationBuilder.DropIndex(
                name: "IX_EnumeratorDevices_ReceivedById",
                table: "EnumeratorDevices");

            migrationBuilder.DropColumn(
                name: "ReceivedById",
                table: "EnumeratorDevices");
        }
    }
}
