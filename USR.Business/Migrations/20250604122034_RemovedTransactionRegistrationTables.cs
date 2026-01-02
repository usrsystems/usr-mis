using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class RemovedTransactionRegistrationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseholdRegistrationAssets");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrationCharacteristics");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrationIncomes");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrationMemberDisabilities");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrationServices");

            migrationBuilder.DropTable(
                name: "RegistrationMemberAgricultureActivities");

            migrationBuilder.DropTable(
                name: "RegistrationMemberFingerPrints");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrationMembers");

            migrationBuilder.DropTable(
                name: "HouseholdRegistrations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseholdRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlternatePhoneOwnershipId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentReasonId = table.Column<int>(type: "int", nullable: true),
                    ApplicantRelationshipId = table.Column<int>(type: "int", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    CommunityResidenceDurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DeviceId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    DuplicateReasonId = table.Column<int>(type: "int", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true),
                    HasAlternatePhoneId = table.Column<int>(type: "int", nullable: true),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    IsApplicantHeadId = table.Column<int>(type: "int", nullable: true),
                    IsApplicantHHMemberId = table.Column<int>(type: "int", nullable: true),
                    LostChildrenUnder5YearsId = table.Column<int>(type: "int", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PartnerApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PhoneOwnershipId = table.Column<int>(type: "int", nullable: true),
                    RegistrationCentreId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPeriodId = table.Column<int>(type: "int", nullable: false),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: true),
                    ResideInCommunityId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    SurveyConsentedId = table.Column<int>(type: "int", nullable: true),
                    ThirdPartyVerificationStatusId = table.Column<int>(type: "int", nullable: true),
                    TrackingDetailId = table.Column<int>(type: "int", nullable: true),
                    WomanDiedDuringBirthId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppBuild = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantConsentReasonsOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicantId = table.Column<int>(type: "int", nullable: true),
                    ApplicantRelationshipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CRFVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Consent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentWithdrawn = table.Column<bool>(type: "bit", nullable: false),
                    ConsentWithdrawnOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndRegistrationGpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndRegistrationGpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndRegistrationGpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FailedCount = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MembersCount = table.Column<int>(type: "int", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumberOfChildrenDied = table.Column<int>(type: "int", nullable: true),
                    NumberOfWomenDied = table.Column<int>(type: "int", nullable: true),
                    OtherCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherPhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    OtherRejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartnerApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PartnerApproverComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PmtCategoryId = table.Column<int>(type: "int", nullable: true),
                    ProgrammeRecipientType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationStartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationTimeSpan = table.Column<TimeSpan>(type: "time", nullable: true),
                    ScopeHouseholdId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScopeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Srn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuperviserDownloadedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuperviserSyncedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SupervisionGpsAltitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisionGpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisionGpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurveyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SurveyLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdPartyVerificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    UniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WelfareScore = table.Column<double>(type: "float", nullable: true)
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
                        name: "FK_HouseholdRegistrations_RegistrationTrackingDetails_TrackingDetailId",
                        column: x => x.TrackingDetailId,
                        principalTable: "RegistrationTrackingDetails",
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

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    AssetTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    AssetNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationAssets_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationAssets_SystemCodeDetails_AssetId",
                        column: x => x.AssetId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationAssets_SystemCodes_AssetTypeId",
                        column: x => x.AssetTypeId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationCharacteristics",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    AnyMemberFishId = table.Column<int>(type: "int", nullable: true),
                    ChangeLivingArrangementId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonSameAsRainySeasonWaterSourceId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    ElectricitySourceId = table.Column<int>(type: "int", nullable: false),
                    EnergySourceId = table.Column<int>(type: "int", nullable: false),
                    FloorMaterialId = table.Column<int>(type: "int", nullable: true),
                    HasLandAccessId = table.Column<int>(type: "int", nullable: false),
                    HasNonAgriculturalLandId = table.Column<int>(type: "int", nullable: true),
                    HasRealEstateId = table.Column<int>(type: "int", nullable: true),
                    HouseHoldRaiseLivestockId = table.Column<int>(type: "int", nullable: true),
                    HouseOwnershipId = table.Column<int>(type: "int", nullable: true),
                    HouseTypeId = table.Column<int>(type: "int", nullable: false),
                    IdpCampId = table.Column<int>(type: "int", nullable: true),
                    IsHouseholdReturneeId = table.Column<int>(type: "int", nullable: true),
                    IsIdpHouseholdId = table.Column<int>(type: "int", nullable: true),
                    IsLivingInIdpCampId = table.Column<int>(type: "int", nullable: true),
                    IsNomadHouseholdId = table.Column<int>(type: "int", nullable: true),
                    IsNonIdpLivingAroundCampId = table.Column<int>(type: "int", nullable: true),
                    IsRefugeeId = table.Column<int>(type: "int", nullable: true),
                    IsToiletFacilitySharedOtherId = table.Column<int>(type: "int", nullable: true),
                    LandOwnershipId = table.Column<int>(type: "int", nullable: true),
                    LightingSourceId = table.Column<int>(type: "int", nullable: true),
                    MainIncomeSourceId = table.Column<int>(type: "int", nullable: true),
                    NonAgriculturalLandUnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    OriginDistrictId = table.Column<int>(type: "int", nullable: true),
                    OriginStateId = table.Column<int>(type: "int", nullable: true),
                    RefugeeCountryId = table.Column<int>(type: "int", nullable: true),
                    ReturneeCountryId = table.Column<int>(type: "int", nullable: true),
                    ReturneeDistrictId = table.Column<int>(type: "int", nullable: true),
                    ReturneeFromId = table.Column<int>(type: "int", nullable: true),
                    ReturneeStateId = table.Column<int>(type: "int", nullable: true),
                    RoofMaterialId = table.Column<int>(type: "int", nullable: true),
                    ToiletId = table.Column<int>(type: "int", nullable: true),
                    UnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    WallTypeId = table.Column<int>(type: "int", nullable: true),
                    WaterSourceId = table.Column<int>(type: "int", nullable: false),
                    WaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    YearsDisplacedId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ElectricitySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnergySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasToiletFacilityOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeadOnLivestockMonthsAway = table.Column<int>(type: "int", nullable: true),
                    HouseOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LandOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LightingSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NonAgriculturalLandTotalPlotsArea = table.Column<int>(type: "int", nullable: true),
                    NumberOfRooms = table.Column<int>(type: "int", nullable: false),
                    OtherIncomeSources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherRefugeeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherReturneeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoofOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToiletFacilitySharedBy = table.Column<int>(type: "int", nullable: true),
                    ToiletOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalPlotsArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WallTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationCharacteristics", x => x.HouseholdId);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_Districts_OriginDistrictId",
                        column: x => x.OriginDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_Districts_ReturneeDistrictId",
                        column: x => x.ReturneeDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_States_OriginStateId",
                        column: x => x.OriginStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_States_ReturneeStateId",
                        column: x => x.ReturneeStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_AnyMemberFishId",
                        column: x => x.AnyMemberFishId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ChangeLivingArrangementId",
                        column: x => x.ChangeLivingArrangementId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId",
                        column: x => x.DrySeasonSameAsRainySeasonWaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId",
                        column: x => x.DrySeasonWaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                        column: x => x.DrySeasonWaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ElectricitySourceId",
                        column: x => x.ElectricitySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_EnergySourceId",
                        column: x => x.EnergySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_FloorMaterialId",
                        column: x => x.FloorMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasLandAccessId",
                        column: x => x.HasLandAccessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId",
                        column: x => x.HasNonAgriculturalLandId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HasRealEstateId",
                        column: x => x.HasRealEstateId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId",
                        column: x => x.HouseHoldRaiseLivestockId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseOwnershipId",
                        column: x => x.HouseOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_HouseTypeId",
                        column: x => x.HouseTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IdpCampId",
                        column: x => x.IdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsHouseholdReturneeId",
                        column: x => x.IsHouseholdReturneeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsIdpHouseholdId",
                        column: x => x.IsIdpHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsLivingInIdpCampId",
                        column: x => x.IsLivingInIdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsNomadHouseholdId",
                        column: x => x.IsNomadHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                        column: x => x.IsNonIdpLivingAroundCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsRefugeeId",
                        column: x => x.IsRefugeeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                        column: x => x.IsToiletFacilitySharedOtherId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_LandOwnershipId",
                        column: x => x.LandOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_LightingSourceId",
                        column: x => x.LightingSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_MainIncomeSourceId",
                        column: x => x.MainIncomeSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                        column: x => x.NonAgriculturalLandUnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_RefugeeCountryId",
                        column: x => x.RefugeeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ReturneeCountryId",
                        column: x => x.ReturneeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ReturneeFromId",
                        column: x => x.ReturneeFromId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_RoofMaterialId",
                        column: x => x.RoofMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_ToiletId",
                        column: x => x.ToiletId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WallTypeId",
                        column: x => x.WallTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WaterSourceId",
                        column: x => x.WaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_WaterSourceTimeId",
                        column: x => x.WaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationCharacteristics_SystemCodeDetails_YearsDisplacedId",
                        column: x => x.YearsDisplacedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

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

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgriculturalActivityTypeId = table.Column<int>(type: "int", nullable: true),
                    CurrentSchoolLevelId = table.Column<int>(type: "int", nullable: true),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: true),
                    FatherId = table.Column<int>(type: "int", nullable: true),
                    HasAttendedSchoolId = table.Column<int>(type: "int", nullable: true),
                    HasChronicIllnessId = table.Column<int>(type: "int", nullable: true),
                    HasDisabilityId = table.Column<int>(type: "int", nullable: true),
                    HasHealthInsuranceId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedPreNatalCareId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedTreatmentId = table.Column<int>(type: "int", nullable: true),
                    HasReceivedVaccineId = table.Column<int>(type: "int", nullable: true),
                    HasWorkedInMonthId = table.Column<int>(type: "int", nullable: true),
                    HighestSchoolLevelId = table.Column<int>(type: "int", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    IsAttendingSchoolId = table.Column<int>(type: "int", nullable: true),
                    IsFatherResidentId = table.Column<int>(type: "int", nullable: true),
                    IsJobSearchingId = table.Column<int>(type: "int", nullable: true),
                    IsLactatingId = table.Column<int>(type: "int", nullable: true),
                    IsMalnutritionedId = table.Column<int>(type: "int", nullable: true),
                    IsMotherResidentId = table.Column<int>(type: "int", nullable: true),
                    IsPregnantId = table.Column<int>(type: "int", nullable: true),
                    KnowsDOBId = table.Column<int>(type: "int", nullable: true),
                    KnowsMonthOfBirthId = table.Column<int>(type: "int", nullable: true),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    MemberCanReadId = table.Column<int>(type: "int", nullable: true),
                    MemberCanWriteId = table.Column<int>(type: "int", nullable: true),
                    MemberConsentId = table.Column<int>(type: "int", nullable: true),
                    MemberConsentReasonId = table.Column<int>(type: "int", nullable: true),
                    MonthMainActivityId = table.Column<int>(type: "int", nullable: true),
                    MonthOfBirthId = table.Column<int>(type: "int", nullable: true),
                    MotherId = table.Column<int>(type: "int", nullable: true),
                    NominatedAsAlternateHHHeadId = table.Column<int>(type: "int", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    SectorId = table.Column<int>(type: "int", nullable: true),
                    SexId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    WorkedInOwnHouseholdFarmingId = table.Column<int>(type: "int", nullable: true),
                    AgeInMonths = table.Column<int>(type: "int", nullable: true),
                    AgeInYears = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CRFVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FatherSerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherOtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherSerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectorOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicFrequencyId = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityTravelTimeId = table.Column<int>(type: "int", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    PrimarySchoolNearbyId = table.Column<int>(type: "int", nullable: false),
                    PrimarySchoolWalkingTimeId = table.Column<int>(type: "int", nullable: true),
                    QuranicSchoolNearById = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_HouseholdRegistrations_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "HouseholdRegistrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_ClinicFrequencyId",
                        column: x => x.ClinicFrequencyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_HealthFacilityTravelTimeId",
                        column: x => x.HealthFacilityTravelTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_PrimarySchoolNearbyId",
                        column: x => x.PrimarySchoolNearbyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_PrimarySchoolWalkingTimeId",
                        column: x => x.PrimarySchoolWalkingTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationServices_SystemCodeDetails_QuranicSchoolNearById",
                        column: x => x.QuranicSchoolNearById,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdRegistrationMemberDisabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdRegistrationMemberDisabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMemberDisabilities_HouseholdRegistrationMembers_MemberId",
                        column: x => x.MemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdRegistrationMemberDisabilities_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationMemberAgricultureActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgricultureActivityId = table.Column<int>(type: "int", nullable: false),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationMemberAgricultureActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberAgricultureActivities_HouseholdRegistrationMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId",
                        column: x => x.AgricultureActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationMemberFingerPrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FingerTypeId = table.Column<int>(type: "int", nullable: false),
                    HandTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    FingerPrintJPEGImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FingerPrintWSQImage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationMemberFingerPrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_HouseholdRegistrationMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdRegistrationMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_SystemCodeDetails_FingerTypeId",
                        column: x => x.FingerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationMemberFingerPrints_SystemCodeDetails_HandTypeId",
                        column: x => x.HandTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationAssets_AssetId",
                table: "HouseholdRegistrationAssets",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationAssets_AssetTypeId",
                table: "HouseholdRegistrationAssets",
                column: "AssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationAssets_HouseholdId",
                table: "HouseholdRegistrationAssets",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_AnyMemberFishId",
                table: "HouseholdRegistrationCharacteristics",
                column: "AnyMemberFishId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ChangeLivingArrangementId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ChangeLivingArrangementId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonSameAsRainySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonWaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_DrySeasonWaterSourceTimeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "DrySeasonWaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ElectricitySourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ElectricitySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_EnergySourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "EnergySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_FloorMaterialId",
                table: "HouseholdRegistrationCharacteristics",
                column: "FloorMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasLandAccessId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasLandAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasNonAgriculturalLandId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasNonAgriculturalLandId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HasRealEstateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HasRealEstateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseHoldRaiseLivestockId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseHoldRaiseLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseOwnershipId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_HouseTypeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "HouseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IdpCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsHouseholdReturneeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsHouseholdReturneeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsIdpHouseholdId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsIdpHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsLivingInIdpCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsLivingInIdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsNomadHouseholdId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsNomadHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsNonIdpLivingAroundCampId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsNonIdpLivingAroundCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsRefugeeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsRefugeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_IsToiletFacilitySharedOtherId",
                table: "HouseholdRegistrationCharacteristics",
                column: "IsToiletFacilitySharedOtherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_LandOwnershipId",
                table: "HouseholdRegistrationCharacteristics",
                column: "LandOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_LightingSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "LightingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_MainIncomeSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "MainIncomeSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_NonAgriculturalLandUnitOfMeasureId",
                table: "HouseholdRegistrationCharacteristics",
                column: "NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_OriginDistrictId",
                table: "HouseholdRegistrationCharacteristics",
                column: "OriginDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_OriginStateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "OriginStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_RefugeeCountryId",
                table: "HouseholdRegistrationCharacteristics",
                column: "RefugeeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeCountryId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeDistrictId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeFromId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeFromId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ReturneeStateId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ReturneeStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_RoofMaterialId",
                table: "HouseholdRegistrationCharacteristics",
                column: "RoofMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_ToiletId",
                table: "HouseholdRegistrationCharacteristics",
                column: "ToiletId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_UnitOfMeasureId",
                table: "HouseholdRegistrationCharacteristics",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WallTypeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WallTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WaterSourceId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_WaterSourceTimeId",
                table: "HouseholdRegistrationCharacteristics",
                column: "WaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationCharacteristics_YearsDisplacedId",
                table: "HouseholdRegistrationCharacteristics",
                column: "YearsDisplacedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationIncomes_HouseholdId",
                table: "HouseholdRegistrationIncomes",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationIncomes_IncomeTypeId",
                table: "HouseholdRegistrationIncomes",
                column: "IncomeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMemberDisabilities_DisabilityTypeId",
                table: "HouseholdRegistrationMemberDisabilities",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationMemberDisabilities_MemberId",
                table: "HouseholdRegistrationMemberDisabilities",
                column: "MemberId");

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
                name: "IX_HouseholdRegistrations_TrackingDetailId",
                table: "HouseholdRegistrations",
                column: "TrackingDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrations_WomanDiedDuringBirthId",
                table: "HouseholdRegistrations",
                column: "WomanDiedDuringBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_ClinicFrequencyId",
                table: "HouseholdRegistrationServices",
                column: "ClinicFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_HealthFacilityTravelTimeId",
                table: "HouseholdRegistrationServices",
                column: "HealthFacilityTravelTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_HouseholdId",
                table: "HouseholdRegistrationServices",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_PrimarySchoolNearbyId",
                table: "HouseholdRegistrationServices",
                column: "PrimarySchoolNearbyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_PrimarySchoolWalkingTimeId",
                table: "HouseholdRegistrationServices",
                column: "PrimarySchoolWalkingTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdRegistrationServices_QuranicSchoolNearById",
                table: "HouseholdRegistrationServices",
                column: "QuranicSchoolNearById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberAgricultureActivities_AgricultureActivityId",
                table: "RegistrationMemberAgricultureActivities",
                column: "AgricultureActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberAgricultureActivities_HouseholdMemberId",
                table: "RegistrationMemberAgricultureActivities",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_FingerTypeId",
                table: "RegistrationMemberFingerPrints",
                column: "FingerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_HandTypeId",
                table: "RegistrationMemberFingerPrints",
                column: "HandTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationMemberFingerPrints_HouseholdMemberId",
                table: "RegistrationMemberFingerPrints",
                column: "HouseholdMemberId");
        }
    }
}
