using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdRegistrationIncomes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationIncomes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    IncomeTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationIncomes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationIncomes_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationIncomes_SystemCodeDetails_IncomeTypeId",
                        column: x => x.IncomeTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationIncomes_HouseholdId",
                table: "HouseholdRegistrationIncomes",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationIncomes_IncomeTypeId",
                table: "HouseholdRegistrationIncomes",
                column: "IncomeTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationIncomes");
        }
    }
}
