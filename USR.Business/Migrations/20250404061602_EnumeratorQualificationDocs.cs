using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class EnumeratorQualificationDocs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SelfRegisteredEnumeratorQualificationDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true),
                    SelfRegisteredEnumeratorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelfRegisteredEnumeratorQualificationDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumeratorQualificationDocument_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumeratorQualificationDocument_SelfRegisteredEnumerators_SelfRegisteredEnumeratorId",
                        column: x => x.SelfRegisteredEnumeratorId,
                        principalTable: "SelfRegisteredEnumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SelfRegisteredEnumeratorQualificationDocument_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumeratorQualificationDocument_DocumentTypeId",
                table: "SelfRegisteredEnumeratorQualificationDocument",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumeratorQualificationDocument_EnumeratorId",
                table: "SelfRegisteredEnumeratorQualificationDocument",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_SelfRegisteredEnumeratorQualificationDocument_SelfRegisteredEnumeratorId",
                table: "SelfRegisteredEnumeratorQualificationDocument",
                column: "SelfRegisteredEnumeratorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SelfRegisteredEnumeratorQualificationDocument");
        }
    }
}
