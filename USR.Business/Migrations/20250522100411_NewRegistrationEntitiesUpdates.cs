using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class NewRegistrationEntitiesUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Srn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationPeriodId = table.Column<int>(type: "int", nullable: false),
                    RegistrationCentreId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantId = table.Column<int>(type: "int", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApplicantHeadId = table.Column<int>(type: "int", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PhoneOwnershipId = table.Column<int>(type: "int", nullable: true),
                    OtherPhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurveyConsentedId = table.Column<int>(type: "int", nullable: true),
                    SurveyLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurveyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: true),
                    OtherRejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    MembersCount = table.Column<int>(type: "int", nullable: true),
                    FailedCount = table.Column<int>(type: "int", nullable: false),
                    RegistrationStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationTimeSpan = table.Column<TimeSpan>(type: "time", nullable: true),
                    Consent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentWithdrawn = table.Column<bool>(type: "bit", nullable: false),
                    ConsentWithdrawnOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WelfareScore = table.Column<double>(type: "float", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScopeHouseholdId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuplicateReasonId = table.Column<int>(type: "int", nullable: true),
                    IsApplicantHHMemberId = table.Column<int>(type: "int", nullable: true),
                    ApplicantRelationshipId = table.Column<int>(type: "int", nullable: true),
                    HasAlternatePhoneId = table.Column<int>(type: "int", nullable: true),
                    AlternatePhoneOwnershipId = table.Column<int>(type: "int", nullable: true),
                    ResideInCommunityId = table.Column<int>(type: "int", nullable: true),
                    CommunityResidenceDurationId = table.Column<int>(type: "int", nullable: true),
                    ProgrammeRecipientType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScopeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PmtCategoryId = table.Column<int>(type: "int", nullable: true),
                    CRFVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    SupervisedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuperviserDownloadedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuperviserSyncedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppBuild = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceId = table.Column<int>(type: "int", nullable: true),
                    OtherCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LostChildrenUnder5YearsId = table.Column<int>(type: "int", nullable: true),
                    NumberOfChildrenDied = table.Column<int>(type: "int", nullable: true),
                    WomanDiedDuringBirthId = table.Column<int>(type: "int", nullable: true),
                    NumberOfWomenDied = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentReasonId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentReasonsOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantRelationshipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdPartyVerificationStatusId = table.Column<int>(type: "int", nullable: true),
                    ThirdPartyVerificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndRegistrationGpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndRegistrationGpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndRegistrationGpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisionGpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisionGpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisionGpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartnerApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PartnerApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PartnerApproverComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_AspNetUsers_PartnerApprovedById",
                        column: x => x.PartnerApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_RegistrationCentres_RegistrationCentreId",
                        column: x => x.RegistrationCentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_AlternatePhoneOwnershipId",
                        column: x => x.AlternatePhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_ApplicantConsentId",
                        column: x => x.ApplicantConsentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_ApplicantConsentReasonId",
                        column: x => x.ApplicantConsentReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_CommunityResidenceDurationId",
                        column: x => x.CommunityResidenceDurationId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_DuplicateReasonId",
                        column: x => x.DuplicateReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_HasAlternatePhoneId",
                        column: x => x.HasAlternatePhoneId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_IsApplicantHHMemberId",
                        column: x => x.IsApplicantHHMemberId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_IsApplicantHeadId",
                        column: x => x.IsApplicantHeadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_LostChildrenUnder5YearsId",
                        column: x => x.LostChildrenUnder5YearsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_PhoneOwnershipId",
                        column: x => x.PhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_ResideInCommunityId",
                        column: x => x.ResideInCommunityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_SurveyConsentedId",
                        column: x => x.SurveyConsentedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_ThirdPartyVerificationStatusId",
                        column: x => x.ThirdPartyVerificationStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodeDetails_WomanDiedDuringBirthId",
                        column: x => x.WomanDiedDuringBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrations_SystemCodes_ApplicantRelationshipId",
                        column: x => x.ApplicantRelationshipId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_AlternatePhoneOwnershipId",
                table: "HouseholdRegistrations",
                column: "AlternatePhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ApplicantConsentId",
                table: "HouseholdRegistrations",
                column: "ApplicantConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ApplicantConsentReasonId",
                table: "HouseholdRegistrations",
                column: "ApplicantConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ApplicantRelationshipId",
                table: "HouseholdRegistrations",
                column: "ApplicantRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ApprovedById",
                table: "HouseholdRegistrations",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_CommunityId",
                table: "HouseholdRegistrations",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_CommunityResidenceDurationId",
                table: "HouseholdRegistrations",
                column: "CommunityResidenceDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_CreatedById",
                table: "HouseholdRegistrations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_DeviceId",
                table: "HouseholdRegistrations",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_DistrictId",
                table: "HouseholdRegistrations",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_DuplicateReasonId",
                table: "HouseholdRegistrations",
                column: "DuplicateReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_EnumeratorId",
                table: "HouseholdRegistrations",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_HasAlternatePhoneId",
                table: "HouseholdRegistrations",
                column: "HasAlternatePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_IdentityTypeId",
                table: "HouseholdRegistrations",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_IsApplicantHeadId",
                table: "HouseholdRegistrations",
                column: "IsApplicantHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_IsApplicantHHMemberId",
                table: "HouseholdRegistrations",
                column: "IsApplicantHHMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_LostChildrenUnder5YearsId",
                table: "HouseholdRegistrations",
                column: "LostChildrenUnder5YearsId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ModifiedById",
                table: "HouseholdRegistrations",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_PartnerApprovedById",
                table: "HouseholdRegistrations",
                column: "PartnerApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_PhoneOwnershipId",
                table: "HouseholdRegistrations",
                column: "PhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_RegistrationCentreId",
                table: "HouseholdRegistrations",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_RegistrationPeriodId",
                table: "HouseholdRegistrations",
                column: "RegistrationPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_RejectionReasonId",
                table: "HouseholdRegistrations",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ResideInCommunityId",
                table: "HouseholdRegistrations",
                column: "ResideInCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_StatusId",
                table: "HouseholdRegistrations",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_SupervisorId",
                table: "HouseholdRegistrations",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_SurveyConsentedId",
                table: "HouseholdRegistrations",
                column: "SurveyConsentedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_ThirdPartyVerificationStatusId",
                table: "HouseholdRegistrations",
                column: "ThirdPartyVerificationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_WomanDiedDuringBirthId",
                table: "HouseholdRegistrations",
                column: "WomanDiedDuringBirthId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrations");
        }
    }
}
