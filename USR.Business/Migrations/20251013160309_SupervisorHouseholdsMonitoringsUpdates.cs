using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class SupervisorHouseholdsMonitoringsUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppBuild",
                table: "SupervisorHouseholdsMonitorings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppVersion",
                table: "SupervisorHouseholdsMonitorings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppBuild",
                table: "SupervisorHouseholdsMonitorings");

            migrationBuilder.DropColumn(
                name: "AppVersion",
                table: "SupervisorHouseholdsMonitorings");
        }
    }
}
