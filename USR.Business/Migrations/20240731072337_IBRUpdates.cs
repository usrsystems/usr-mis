using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class IBRUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "HouseholdEnrolments",
                newName: "BenePhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "FeedbackUpdateDetails",
                newName: "MemberSrn");

            migrationBuilder.RenameColumn(
                name: "Benefits",
                table: "FeedbackUpdateDetails",
                newName: "BenePhoneNumber");

            migrationBuilder.AddColumn<int>(
                name: "GenderId",
                table: "HouseholdEnrolments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "HouseholdEnrolmentDetails",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BenefitTypeId",
                table: "HouseholdEnrolmentDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GenderId",
                table: "FeedbackUpdateDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "FeedBackBenefits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetailId = table.Column<int>(type: "int", nullable: false),
                    BenefitTypeId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BenefitName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedBackBenefits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedBackBenefits_FeedbackUpdateDetails_DetailId",
                        column: x => x.DetailId,
                        principalTable: "FeedbackUpdateDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedBackBenefits_SystemCodeDetails_BenefitTypeId",
                        column: x => x.BenefitTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_GenderId",
                table: "HouseholdEnrolments",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolmentDetails_BenefitTypeId",
                table: "HouseholdEnrolmentDetails",
                column: "BenefitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdateDetails_GenderId",
                table: "FeedbackUpdateDetails",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedBackBenefits_BenefitTypeId",
                table: "FeedBackBenefits",
                column: "BenefitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedBackBenefits_DetailId",
                table: "FeedBackBenefits",
                column: "DetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId",
                table: "FeedbackUpdateDetails",
                column: "GenderId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId",
                table: "HouseholdEnrolmentDetails",
                column: "BenefitTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_GenderId",
                table: "HouseholdEnrolments",
                column: "GenderId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId",
                table: "HouseholdEnrolmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdEnrolments_SystemCodeDetails_GenderId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropTable(
                name: "FeedBackBenefits");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolments_GenderId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdEnrolmentDetails_BenefitTypeId",
                table: "HouseholdEnrolmentDetails");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackUpdateDetails_GenderId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "HouseholdEnrolments");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "HouseholdEnrolmentDetails");

            migrationBuilder.DropColumn(
                name: "BenefitTypeId",
                table: "HouseholdEnrolmentDetails");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "FeedbackUpdateDetails");

            migrationBuilder.RenameColumn(
                name: "BenePhoneNumber",
                table: "HouseholdEnrolments",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "MemberSrn",
                table: "FeedbackUpdateDetails",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "BenePhoneNumber",
                table: "FeedbackUpdateDetails",
                newName: "Benefits");
        }
    }
}
