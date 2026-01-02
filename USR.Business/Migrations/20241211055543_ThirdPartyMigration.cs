using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class ThirdPartyMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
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
                    MotherFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MotherOtherNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApplicantHeadId = table.Column<int>(type: "int", nullable: false),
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
                    RegistrationTimeSpan = table.Column<TimeSpan>(type: "time", nullable: true),
                    HouseholdCharacteristicsHouseholdId = table.Column<int>(type: "int", nullable: true),
                    HouseholdServicesId = table.Column<int>(type: "int", nullable: true),
                    Consent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentWithdrawn = table.Column<bool>(type: "bit", nullable: false),
                    ConsentWithdrawnOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WelfareScore = table.Column<double>(type: "float", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScopeHouseholdId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuplicateReasonId = table.Column<int>(type: "int", nullable: true),
                    IsApplicantHHMemberId = table.Column<int>(type: "int", nullable: true),
                    ApplicantRelationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_HouseholdCharacteristics_HouseholdCharacteristicsHouseholdId",
                        column: x => x.HouseholdCharacteristicsHouseholdId,
                        principalTable: "HouseholdCharacteristics",
                        principalColumn: "HouseholdId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_HouseholdServices_HouseholdServicesId",
                        column: x => x.HouseholdServicesId,
                        principalTable: "HouseholdServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_RegistrationCentres_RegistrationCentreId",
                        column: x => x.RegistrationCentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_AlternatePhoneOwnershipId",
                        column: x => x.AlternatePhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentId",
                        column: x => x.ApplicantConsentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentReasonId",
                        column: x => x.ApplicantConsentReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_CommunityResidenceDurationId",
                        column: x => x.CommunityResidenceDurationId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_DuplicateReasonId",
                        column: x => x.DuplicateReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_HasAlternatePhoneId",
                        column: x => x.HasAlternatePhoneId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_IsApplicantHHMemberId",
                        column: x => x.IsApplicantHHMemberId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_IsApplicantHeadId",
                        column: x => x.IsApplicantHeadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_LostChildrenUnder5YearsId",
                        column: x => x.LostChildrenUnder5YearsId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_PhoneOwnershipId",
                        column: x => x.PhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_ResideInCommunityId",
                        column: x => x.ResideInCommunityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_SurveyConsentedId",
                        column: x => x.SurveyConsentedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholds_SystemCodeDetails_WomanDiedDuringBirthId",
                        column: x => x.WomanDiedDuringBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    AssetTypeId = table.Column<int>(type: "int", nullable: false),
                    AssetNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdAssets_SystemCodeDetails_AssetId",
                        column: x => x.AssetId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdAssets_SystemCodes_AssetTypeId",
                        column: x => x.AssetTypeId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdAssets_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdCharacteristic",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseOwnershipId = table.Column<int>(type: "int", nullable: false),
                    HouseOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsNomadHouseholdId = table.Column<int>(type: "int", nullable: true),
                    IsIdpHouseholdId = table.Column<int>(type: "int", nullable: true),
                    YearsDisplacedId = table.Column<int>(type: "int", nullable: true),
                    IsLivingInIdpCampId = table.Column<int>(type: "int", nullable: true),
                    IsNonIdpLivingAroundCampId = table.Column<int>(type: "int", nullable: true),
                    IsHouseholdReturneeId = table.Column<int>(type: "int", nullable: true),
                    OriginStateId = table.Column<int>(type: "int", nullable: true),
                    OriginDistrictId = table.Column<int>(type: "int", nullable: true),
                    IdpCampId = table.Column<int>(type: "int", nullable: true),
                    ReturneeFromId = table.Column<int>(type: "int", nullable: true),
                    ReturneeStateId = table.Column<int>(type: "int", nullable: true),
                    ReturneeDistrictId = table.Column<int>(type: "int", nullable: true),
                    ReturneeCountryId = table.Column<int>(type: "int", nullable: true),
                    OtherReturneeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRefugeeId = table.Column<int>(type: "int", nullable: true),
                    RefugeeCountryId = table.Column<int>(type: "int", nullable: true),
                    OtherRefugeeCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeLivingArrangementId = table.Column<int>(type: "int", nullable: true),
                    WaterSourceId = table.Column<int>(type: "int", nullable: false),
                    WaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    ElectricitySourceId = table.Column<int>(type: "int", nullable: false),
                    ElectricitySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnergySourceId = table.Column<int>(type: "int", nullable: false),
                    EnergySourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasToiletFacilityOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToiletId = table.Column<int>(type: "int", nullable: true),
                    ToiletOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsToiletFacilitySharedOtherId = table.Column<int>(type: "int", nullable: true),
                    ToiletFacilitySharedBy = table.Column<int>(type: "int", nullable: true),
                    NumberOfRooms = table.Column<int>(type: "int", nullable: false),
                    RoofMaterialId = table.Column<int>(type: "int", nullable: true),
                    RoofOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorMaterialId = table.Column<int>(type: "int", nullable: true),
                    FloorOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasLandAccessId = table.Column<int>(type: "int", nullable: false),
                    TotalPlotsArea = table.Column<int>(type: "int", nullable: true),
                    UnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    LandOwnershipId = table.Column<int>(type: "int", nullable: true),
                    LandOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasNonAgriculturalLandId = table.Column<int>(type: "int", nullable: true),
                    NonAgriculturalLandTotalPlotsArea = table.Column<int>(type: "int", nullable: true),
                    NonAgriculturalLandUnitOfMeasureId = table.Column<int>(type: "int", nullable: true),
                    HasRealEstateId = table.Column<int>(type: "int", nullable: true),
                    HouseHoldRaiseLivestockId = table.Column<int>(type: "int", nullable: true),
                    MainIncomeSourceId = table.Column<int>(type: "int", nullable: true),
                    OtherIncomeSources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HeadOnLivestockMonthsAway = table.Column<int>(type: "int", nullable: true),
                    AnyMemberFishId = table.Column<int>(type: "int", nullable: true),
                    LightingSourceId = table.Column<int>(type: "int", nullable: true),
                    LightingSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrySeasonWaterSourceId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceTimeId = table.Column<int>(type: "int", nullable: true),
                    DrySeasonWaterSourceOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WallTypeId = table.Column<int>(type: "int", nullable: true),
                    WallTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdCharacteristic", x => x.HouseholdId);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_Districts_OriginDistrictId",
                        column: x => x.OriginDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_Districts_ReturneeDistrictId",
                        column: x => x.ReturneeDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_States_OriginStateId",
                        column: x => x.OriginStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_States_ReturneeStateId",
                        column: x => x.ReturneeStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_AnyMemberFishId",
                        column: x => x.AnyMemberFishId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ChangeLivingArrangementId",
                        column: x => x.ChangeLivingArrangementId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceId",
                        column: x => x.DrySeasonWaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceTimeId",
                        column: x => x.DrySeasonWaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ElectricitySourceId",
                        column: x => x.ElectricitySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_EnergySourceId",
                        column: x => x.EnergySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_FloorMaterialId",
                        column: x => x.FloorMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasLandAccessId",
                        column: x => x.HasLandAccessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasNonAgriculturalLandId",
                        column: x => x.HasNonAgriculturalLandId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasRealEstateId",
                        column: x => x.HasRealEstateId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseHoldRaiseLivestockId",
                        column: x => x.HouseHoldRaiseLivestockId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseOwnershipId",
                        column: x => x.HouseOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseTypeId",
                        column: x => x.HouseTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IdpCampId",
                        column: x => x.IdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsHouseholdReturneeId",
                        column: x => x.IsHouseholdReturneeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsIdpHouseholdId",
                        column: x => x.IsIdpHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsLivingInIdpCampId",
                        column: x => x.IsLivingInIdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNomadHouseholdId",
                        column: x => x.IsNomadHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                        column: x => x.IsNonIdpLivingAroundCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsRefugeeId",
                        column: x => x.IsRefugeeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                        column: x => x.IsToiletFacilitySharedOtherId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LandOwnershipId",
                        column: x => x.LandOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LightingSourceId",
                        column: x => x.LightingSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_MainIncomeSourceId",
                        column: x => x.MainIncomeSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                        column: x => x.NonAgriculturalLandUnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RefugeeCountryId",
                        column: x => x.RefugeeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeCountryId",
                        column: x => x.ReturneeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeFromId",
                        column: x => x.ReturneeFromId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RoofMaterialId",
                        column: x => x.RoofMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ToiletId",
                        column: x => x.ToiletId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WallTypeId",
                        column: x => x.WallTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceId",
                        column: x => x.WaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceTimeId",
                        column: x => x.WaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_YearsDisplacedId",
                        column: x => x.YearsDisplacedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdCharacteristic_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdIncomes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    IncomeTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdIncomes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdIncomes_SystemCodeDetails_IncomeTypeId",
                        column: x => x.IncomeTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdIncomes_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdMembers",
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
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CRFVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberConsentId = table.Column<int>(type: "int", nullable: true),
                    MemberConsentReasonId = table.Column<int>(type: "int", nullable: true),
                    ApplicantConsentOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NominatedAsAlternateHHHeadId = table.Column<int>(type: "int", nullable: true),
                    WorkedInOwnHouseholdFarmingId = table.Column<int>(type: "int", nullable: true),
                    DisabilityTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_HouseholdMembers_FatherId",
                        column: x => x.FatherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_HouseholdMembers_MotherId",
                        column: x => x.MotherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId",
                        column: x => x.CurrentSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_DisabilityTypeId",
                        column: x => x.DisabilityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasAttendedSchoolId",
                        column: x => x.HasAttendedSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasChronicIllnessId",
                        column: x => x.HasChronicIllnessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasDisabilityId",
                        column: x => x.HasDisabilityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasHealthInsuranceId",
                        column: x => x.HasHealthInsuranceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId",
                        column: x => x.HasReceivedPreNatalCareId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId",
                        column: x => x.HasReceivedTreatmentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedVaccineId",
                        column: x => x.HasReceivedVaccineId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasWorkedInMonthId",
                        column: x => x.HasWorkedInMonthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HighestSchoolLevelId",
                        column: x => x.HighestSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsAttendingSchoolId",
                        column: x => x.IsAttendingSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsFatherResidentId",
                        column: x => x.IsFatherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsJobSearchingId",
                        column: x => x.IsJobSearchingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsLactatingId",
                        column: x => x.IsLactatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMalnutritionedId",
                        column: x => x.IsMalnutritionedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMotherResidentId",
                        column: x => x.IsMotherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsPregnantId",
                        column: x => x.IsPregnantId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_KnowsDOBId",
                        column: x => x.KnowsDOBId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId",
                        column: x => x.KnowsMonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberCanReadId",
                        column: x => x.MemberCanReadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberCanWriteId",
                        column: x => x.MemberCanWriteId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId",
                        column: x => x.MemberConsentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentReasonId",
                        column: x => x.MemberConsentReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MonthMainActivityId",
                        column: x => x.MonthMainActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MonthOfBirthId",
                        column: x => x.MonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId",
                        column: x => x.NominatedAsAlternateHHHeadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_RelationshipId",
                        column: x => x.RelationshipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_SectorId",
                        column: x => x.SectorId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_SexId",
                        column: x => x.SexId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId",
                        column: x => x.WorkedInOwnHouseholdFarmingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdMembers_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThirdPartyHouseholdServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    PrimarySchoolNearbyId = table.Column<int>(type: "int", nullable: false),
                    QuranicSchoolNearById = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityTravelTimeId = table.Column<int>(type: "int", nullable: true),
                    HealthFacilityDistance = table.Column<int>(type: "int", nullable: true),
                    ClinicFrequencyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThirdPartyHouseholdServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_ClinicFrequencyId",
                        column: x => x.ClinicFrequencyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId",
                        column: x => x.HealthFacilityTravelTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId",
                        column: x => x.PrimarySchoolNearbyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdServices_SystemCodeDetails_QuranicSchoolNearById",
                        column: x => x.QuranicSchoolNearById,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThirdPartyHouseholdServices_ThirdPartyHouseholds_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "ThirdPartyHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                column: "ThirdPartyHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMonthsAway_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdIncomes_ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                column: "ThirdPartyHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdAssets_AssetId",
                table: "ThirdPartyHouseholdAssets",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdAssets_AssetTypeId",
                table: "ThirdPartyHouseholdAssets",
                column: "AssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdAssets_HouseholdId",
                table: "ThirdPartyHouseholdAssets",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_AnyMemberFishId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "AnyMemberFishId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ChangeLivingArrangementId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ChangeLivingArrangementId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "DrySeasonWaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "DrySeasonWaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ElectricitySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ElectricitySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_EnergySourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "EnergySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_FloorMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "FloorMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasLandAccessId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasLandAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasNonAgriculturalLandId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasNonAgriculturalLandId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HasRealEstateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HasRealEstateId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseHoldRaiseLivestockId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseHoldRaiseLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_HouseTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "HouseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsHouseholdReturneeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsHouseholdReturneeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsIdpHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsIdpHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsLivingInIdpCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsLivingInIdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsNomadHouseholdId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsNomadHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsNonIdpLivingAroundCampId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsNonIdpLivingAroundCampId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsRefugeeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsRefugeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_IsToiletFacilitySharedOtherId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "IsToiletFacilitySharedOtherId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_LandOwnershipId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "LandOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_LightingSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "LightingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_MainIncomeSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "MainIncomeSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_NonAgriculturalLandUnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_OriginDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "OriginDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_OriginStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "OriginStateId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_RefugeeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "RefugeeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeCountryId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeDistrictId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeFromId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeFromId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ReturneeStateId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ReturneeStateId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_RoofMaterialId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "RoofMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_ToiletId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "ToiletId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_UnitOfMeasureId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WallTypeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WallTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_WaterSourceTimeId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "WaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdCharacteristic_YearsDisplacedId",
                table: "ThirdPartyHouseholdCharacteristic",
                column: "YearsDisplacedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdIncomes_HouseholdId",
                table: "ThirdPartyHouseholdIncomes",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdIncomes_IncomeTypeId",
                table: "ThirdPartyHouseholdIncomes",
                column: "IncomeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_CurrentSchoolLevelId",
                table: "ThirdPartyHouseholdMembers",
                column: "CurrentSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_DisabilityTypeId",
                table: "ThirdPartyHouseholdMembers",
                column: "DisabilityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_FatherId",
                table: "ThirdPartyHouseholdMembers",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasAttendedSchoolId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasAttendedSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasChronicIllnessId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasChronicIllnessId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasDisabilityId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasDisabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasHealthInsuranceId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasHealthInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasReceivedPreNatalCareId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasReceivedPreNatalCareId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasReceivedTreatmentId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasReceivedTreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasReceivedVaccineId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasReceivedVaccineId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HasWorkedInMonthId",
                table: "ThirdPartyHouseholdMembers",
                column: "HasWorkedInMonthId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HighestSchoolLevelId",
                table: "ThirdPartyHouseholdMembers",
                column: "HighestSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_HouseholdId",
                table: "ThirdPartyHouseholdMembers",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IdentityTypeId",
                table: "ThirdPartyHouseholdMembers",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsAttendingSchoolId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsAttendingSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsFatherResidentId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsFatherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsJobSearchingId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsJobSearchingId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsLactatingId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsLactatingId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMalnutritionedId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsMalnutritionedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsMotherResidentId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsMotherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_IsPregnantId",
                table: "ThirdPartyHouseholdMembers",
                column: "IsPregnantId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_KnowsDOBId",
                table: "ThirdPartyHouseholdMembers",
                column: "KnowsDOBId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_KnowsMonthOfBirthId",
                table: "ThirdPartyHouseholdMembers",
                column: "KnowsMonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MaritalStatusId",
                table: "ThirdPartyHouseholdMembers",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberCanReadId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberCanReadId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberCanWriteId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberCanWriteId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MemberConsentReasonId",
                table: "ThirdPartyHouseholdMembers",
                column: "MemberConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MonthMainActivityId",
                table: "ThirdPartyHouseholdMembers",
                column: "MonthMainActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MonthOfBirthId",
                table: "ThirdPartyHouseholdMembers",
                column: "MonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_MotherId",
                table: "ThirdPartyHouseholdMembers",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_NominatedAsAlternateHHHeadId",
                table: "ThirdPartyHouseholdMembers",
                column: "NominatedAsAlternateHHHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_RelationshipId",
                table: "ThirdPartyHouseholdMembers",
                column: "RelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_SectorId",
                table: "ThirdPartyHouseholdMembers",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_SexId",
                table: "ThirdPartyHouseholdMembers",
                column: "SexId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_StatusId",
                table: "ThirdPartyHouseholdMembers",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdMembers_WorkedInOwnHouseholdFarmingId",
                table: "ThirdPartyHouseholdMembers",
                column: "WorkedInOwnHouseholdFarmingId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_AlternatePhoneOwnershipId",
                table: "ThirdPartyHouseholds",
                column: "AlternatePhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantConsentId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantConsentId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApplicantConsentReasonId",
                table: "ThirdPartyHouseholds",
                column: "ApplicantConsentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ApprovedById",
                table: "ThirdPartyHouseholds",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_CommunityId",
                table: "ThirdPartyHouseholds",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_CommunityResidenceDurationId",
                table: "ThirdPartyHouseholds",
                column: "CommunityResidenceDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_CreatedById",
                table: "ThirdPartyHouseholds",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_DeviceId",
                table: "ThirdPartyHouseholds",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_DistrictId",
                table: "ThirdPartyHouseholds",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_DuplicateReasonId",
                table: "ThirdPartyHouseholds",
                column: "DuplicateReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_EnumeratorId",
                table: "ThirdPartyHouseholds",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HasAlternatePhoneId",
                table: "ThirdPartyHouseholds",
                column: "HasAlternatePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdCharacteristicsHouseholdId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdCharacteristicsHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_HouseholdServicesId",
                table: "ThirdPartyHouseholds",
                column: "HouseholdServicesId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_IdentityTypeId",
                table: "ThirdPartyHouseholds",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_IsApplicantHeadId",
                table: "ThirdPartyHouseholds",
                column: "IsApplicantHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_IsApplicantHHMemberId",
                table: "ThirdPartyHouseholds",
                column: "IsApplicantHHMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_LostChildrenUnder5YearsId",
                table: "ThirdPartyHouseholds",
                column: "LostChildrenUnder5YearsId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ModifiedById",
                table: "ThirdPartyHouseholds",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_PhoneOwnershipId",
                table: "ThirdPartyHouseholds",
                column: "PhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationCentreId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_RegistrationPeriodId",
                table: "ThirdPartyHouseholds",
                column: "RegistrationPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_RejectionReasonId",
                table: "ThirdPartyHouseholds",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_ResideInCommunityId",
                table: "ThirdPartyHouseholds",
                column: "ResideInCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_StatusId",
                table: "ThirdPartyHouseholds",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_SupervisorId",
                table: "ThirdPartyHouseholds",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_SurveyConsentedId",
                table: "ThirdPartyHouseholds",
                column: "SurveyConsentedId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholds_WomanDiedDuringBirthId",
                table: "ThirdPartyHouseholds",
                column: "WomanDiedDuringBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_ClinicFrequencyId",
                table: "ThirdPartyHouseholdServices",
                column: "ClinicFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_HealthFacilityTravelTimeId",
                table: "ThirdPartyHouseholdServices",
                column: "HealthFacilityTravelTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_HouseholdId",
                table: "ThirdPartyHouseholdServices",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_PrimarySchoolNearbyId",
                table: "ThirdPartyHouseholdServices",
                column: "PrimarySchoolNearbyId");

            migrationBuilder.CreateIndex(
                name: "IX_ThirdPartyHouseholdServices_QuranicSchoolNearById",
                table: "ThirdPartyHouseholdServices",
                column: "QuranicSchoolNearById");

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdAssets",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdIncomes",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMembers",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway",
                column: "ThirdPartyHouseholdId",
                principalTable: "ThirdPartyHouseholds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints",
                column: "ThirdPartyHouseholdMemberId",
                principalTable: "ThirdPartyHouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdAssets");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdCharacteristic");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdIncomes");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdMembers");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholdServices");

            migrationBuilder.DropTable(
                name: "ThirdPartyHouseholds");

            migrationBuilder.DropIndex(
                name: "IX_MemberFingerPrints_ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropIndex(
                name: "IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMonthsAway_ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdMembers_ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdIncomes_ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropIndex(
                name: "IX_HouseholdAssets_ThirdPartyHouseholdId",
                table: "HouseholdAssets");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberFingerPrints");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdMemberId",
                table: "MemberAgricultureActivities");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMonthsAway");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdMembers");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdIncomes");

            migrationBuilder.DropColumn(
                name: "ThirdPartyHouseholdId",
                table: "HouseholdAssets");
        }
    }
}
