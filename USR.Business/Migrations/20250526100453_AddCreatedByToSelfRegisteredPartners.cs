using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByToSelfRegisteredPartners : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "SelfRegisteredPartners",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredPartners_CreatedById",
                table: "SelfRegisteredPartners",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_CreatedById",
                table: "SelfRegisteredPartners",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfRegisteredPartners_AspNetUsers_CreatedById",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropIndex(
                name: "IX_SelfRegisteredPartners_CreatedById",
                table: "SelfRegisteredPartners");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "SelfRegisteredPartners");
        }
    }
}
