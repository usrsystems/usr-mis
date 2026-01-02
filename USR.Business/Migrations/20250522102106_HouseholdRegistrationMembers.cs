using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class HouseholdRegistrationMembers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherOtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SexId = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KnowsDOBId = table.Column<int>(type: "int", nullable: true),
                    AgeInYears = table.Column<int>(type: "int", nullable: true),
                    AgeInMonths = table.Column<int>(type: "int", nullable: true),
                    KnowsMonthOfBirthId = table.Column<int>(type: "int", nullable: true),
                    MonthOfBirthId = table.Column<int>(type: "int", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    RelationshipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsMotherResidentId = table.Column<int>(type: "int", nullable: true),
                    MotherSerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherId = table.Column<int>(type: "int", nullable: true),
                    IsFatherResidentId = table.Column<int>(type: "int", nullable: true),
                    FatherSerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherId = table.Column<int>(type: "int", nullable: true),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    IsPregnantId = table.Column<int>(type: "int", nullable: true),
                    IsLactatingId = table.Column<int>(type: "int", nullable: true),
                    MemberCanReadId = table.Column<int>(type: "int", nullable: true),
                    MemberCanWriteId = table.Column<int>(type: "int", nullable: true),
                    IsAttendingSchoolId = table.Column<int>(type: "int", nullable: true),
                    CurrentSchoolLevelId = table.Column<int>(type: "int", nullable: true),
                    HasAttendedSchoolId = table.Column<int>(type: "int", nullable: true),
                    HighestSchoolLevelId = table.Column<int>(type: "int", nullable: true),
                    IsMalnutritionedId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedTreatmentId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedVaccineId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedPreNatalCareId = table.Column<int>(type: "int", nullable: true),
                    HasDisabilityId = table.Column<int>(type: "int", nullable: true),
                    HasChronicIllnessId = table.Column<int>(type: "int", nullable: true),
                    HasHealthInsuranceId = table.Column<int>(type: "int", nullable: true),
                    HasWorkedInMonthId = table.Column<int>(type: "int", nullable: true),
                    MonthMainActivityId = table.Column<int>(type: "int", nullable: true),
                    SectorId = table.Column<int>(type: "int", nullable: true),
                    SectorOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsJobSearchingId = table.Column<int>(type: "int", nullable: true),
                    AgriculturalActivityTypeId = table.Column<int>(type: "int", nullable: true),
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CRFVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberConsentId = table.Column<int>(type: "int", nullable: true),
                    MemberConsentReasonId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NominatedAsAlternateHHHeadId = table.Column<int>(type: "int", nullable: true),
                    WorkedInOwnHouseholdFarmingId = table.Column<int>(type: "int", nullable: true),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: true),
                    PassportPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_HouseholdMembers_FatherId",
                        column: x => x.FatherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_HouseholdMembers_MotherId",
                        column: x => x.MotherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_AgriculturalActivityTypeId",
                        column: x => x.AgriculturalActivityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_CurrentSchoolLevelId",
                        column: x => x.CurrentSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasAttendedSchoolId",
                        column: x => x.HasAttendedSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasChronicIllnessId",
                        column: x => x.HasChronicIllnessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasDisabilityId",
                        column: x => x.HasDisabilityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasHealthInsuranceId",
                        column: x => x.HasHealthInsuranceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasReceivedPreNatalCareId",
                        column: x => x.HasReceivedPreNatalCareId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasReceivedTreatmentId",
                        column: x => x.HasReceivedTreatmentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasReceivedVaccineId",
                        column: x => x.HasReceivedVaccineId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HasWorkedInMonthId",
                        column: x => x.HasWorkedInMonthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_HighestSchoolLevelId",
                        column: x => x.HighestSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsAttendingSchoolId",
                        column: x => x.IsAttendingSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsFatherResidentId",
                        column: x => x.IsFatherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsJobSearchingId",
                        column: x => x.IsJobSearchingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsLactatingId",
                        column: x => x.IsLactatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsMalnutritionedId",
                        column: x => x.IsMalnutritionedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsMotherResidentId",
                        column: x => x.IsMotherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_IsPregnantId",
                        column: x => x.IsPregnantId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_KnowsDOBId",
                        column: x => x.KnowsDOBId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_KnowsMonthOfBirthId",
                        column: x => x.KnowsMonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MemberCanReadId",
                        column: x => x.MemberCanReadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MemberCanWriteId",
                        column: x => x.MemberCanWriteId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MemberConsentId",
                        column: x => x.MemberConsentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MemberConsentReasonId",
                        column: x => x.MemberConsentReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MonthMainActivityId",
                        column: x => x.MonthMainActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_MonthOfBirthId",
                        column: x => x.MonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId",
                        column: x => x.NominatedAsAlternateHHHeadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_RelationshipId",
                        column: x => x.RelationshipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_SectorId",
                        column: x => x.SectorId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_SexId",
                        column: x => x.SexId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId",
                        column: x => x.WorkedInOwnHouseholdFarmingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_AgriculturalActivityTypeId",
                table: "HouseholdRegistrationMembers",
                column: "AgriculturalActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_CurrentSchoolLevelId",
                table: "HouseholdRegistrationMembers",
                column: "CurrentSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_DisabilityTypeId",
                table: "HouseholdRegistrationMembers",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_FatherId",
                table: "HouseholdRegistrationMembers",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasAttendedSchoolId",
                table: "HouseholdRegistrationMembers",
                column: "HasAttendedSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasChronicIllnessId",
                table: "HouseholdRegistrationMembers",
                column: "HasChronicIllnessId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasDisabilityId",
                table: "HouseholdRegistrationMembers",
                column: "HasDisabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasHealthInsuranceId",
                table: "HouseholdRegistrationMembers",
                column: "HasHealthInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasReceivedPreNatalCareId",
                table: "HouseholdRegistrationMembers",
                column: "HasReceivedPreNatalCareId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasReceivedTreatmentId",
                table: "HouseholdRegistrationMembers",
                column: "HasReceivedTreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasReceivedVaccineId",
                table: "HouseholdRegistrationMembers",
                column: "HasReceivedVaccineId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HasWorkedInMonthId",
                table: "HouseholdRegistrationMembers",
                column: "HasWorkedInMonthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HighestSchoolLevelId",
                table: "HouseholdRegistrationMembers",
                column: "HighestSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_HouseholdId",
                table: "HouseholdRegistrationMembers",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IdentityTypeId",
                table: "HouseholdRegistrationMembers",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsAttendingSchoolId",
                table: "HouseholdRegistrationMembers",
                column: "IsAttendingSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsFatherResidentId",
                table: "HouseholdRegistrationMembers",
                column: "IsFatherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsJobSearchingId",
                table: "HouseholdRegistrationMembers",
                column: "IsJobSearchingId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsLactatingId",
                table: "HouseholdRegistrationMembers",
                column: "IsLactatingId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsMalnutritionedId",
                table: "HouseholdRegistrationMembers",
                column: "IsMalnutritionedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsMotherResidentId",
                table: "HouseholdRegistrationMembers",
                column: "IsMotherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_IsPregnantId",
                table: "HouseholdRegistrationMembers",
                column: "IsPregnantId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_KnowsDOBId",
                table: "HouseholdRegistrationMembers",
                column: "KnowsDOBId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_KnowsMonthOfBirthId",
                table: "HouseholdRegistrationMembers",
                column: "KnowsMonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MaritalStatusId",
                table: "HouseholdRegistrationMembers",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MemberCanReadId",
                table: "HouseholdRegistrationMembers",
                column: "MemberCanReadId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MemberCanWriteId",
                table: "HouseholdRegistrationMembers",
                column: "MemberCanWriteId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MemberConsentId",
                table: "HouseholdRegistrationMembers",
                column: "MemberConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MemberConsentReasonId",
                table: "HouseholdRegistrationMembers",
                column: "MemberConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MonthMainActivityId",
                table: "HouseholdRegistrationMembers",
                column: "MonthMainActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MonthOfBirthId",
                table: "HouseholdRegistrationMembers",
                column: "MonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_MotherId",
                table: "HouseholdRegistrationMembers",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_NominatedAsAlternateHHHeadId",
                table: "HouseholdRegistrationMembers",
                column: "NominatedAsAlternateHHHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_RelationshipId",
                table: "HouseholdRegistrationMembers",
                column: "RelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_SectorId",
                table: "HouseholdRegistrationMembers",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_SexId",
                table: "HouseholdRegistrationMembers",
                column: "SexId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_StatusId",
                table: "HouseholdRegistrationMembers",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMembers_WorkedInOwnHouseholdFarmingId",
                table: "HouseholdRegistrationMembers",
                column: "WorkedInOwnHouseholdFarmingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationMembers");
        }
    }
}
