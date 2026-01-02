using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class OnDeviceStatistics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumeratorDeviceHouseholdsStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    HouseholdUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    HouseholdSize = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeclinedRegistration = table.Column<bool>(type: "bit", nullable: false),
                    SharedWithSupervisor = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorDeviceHouseholdsStatistics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupervisorDeviceHouseholdsStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    HouseholdUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumerationAreaId = table.Column<int>(type: "int", nullable: false),
                    HouseholdSize = table.Column<int>(type: "int", nullable: false),
                    DeclinedRegistration = table.Column<bool>(type: "bit", nullable: false),
                    SharedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploadedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorDeviceHouseholdsStatistics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumeratorDeviceHouseholdsStatistics");

            migrationBuilder.DropTable(
                name: "SupervisorDeviceHouseholdsStatistics");
        }
    }
}
