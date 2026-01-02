using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumeratorFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    Bmp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Iso = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Wsq = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorFingerPrints", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumeratorFingerPrints");
        }
    }
}
