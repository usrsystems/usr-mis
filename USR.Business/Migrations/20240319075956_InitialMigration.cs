using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditTrailTables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Module = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tables = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTrailTables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrfHouseholdMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    member_serial_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    first_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    second_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    third_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fourth_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    national_id_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    other_id_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    other_id_type_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    other_id_type_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoH_mother_1st_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoH_mother_2nd_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoH_mother_3rd_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HoH_mother_4th_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    know_exact_age = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date_of_birth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    age_years = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    age_in_months_less_than_1_yr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Birth_month = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    relationship_to_HoH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    relationship_to_HoH_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mother_resides_in_HH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_number_mother = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    father_resides_in_HH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_number_father = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    marital_status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lactating = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pregnant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    can_read = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    can_write = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schooling_currently = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    level_of_schooling = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schooled_before = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    highest_education = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    malnutrition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    treatment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    vaccination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pre_natal_care = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    disability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    chronic_illness = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    health_insurance = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    worked_last_7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    main_activity_last7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sector_last7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sector_last7days_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    agriculture_types = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    willing_to_work_last7_days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PARENT_KEY = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ROSTER_KEY = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrfHouseholdMembers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrfHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    registration_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    programme_recipient_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    scope_id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    consent_given = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    declaration_first_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    declaration_second_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    declaration_third_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    declaration_fourth_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    unique_id_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    unique_id_type_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unique_ID_No = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    district = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    village = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    first_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    second_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    third_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fourth_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_no_in_individuals_sheet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_household_member = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    relationship_of_applicant = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_hh_head = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    main_phone_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    main_phone_no_owner = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    has_alternative_phone_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    alternative_phone_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    onwer_alternative_phone_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    gps_location_Latitude = table.Column<double>(type: "float", nullable: false),
                    gps_location_Longitude = table.Column<double>(type: "float", nullable: false),
                    gps_location_Altitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    no_of_members_in_hh = table.Column<int>(type: "int", nullable: false),
                    is_a_resident = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    resident_period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_an_idp_household = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    state_IDP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    district_IDP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_in_idp_camp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDP_Camp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_in_host_community = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_returnee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    returnee_from = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    returnee_state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    returnee_district = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    returnee_country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    returnee_country_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    refugee_status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    refugees_country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    refugees_country_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    members_move = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    movement_months = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_housetype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_housetype_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_living_arrangement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_living_arrangement_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_drinking_water_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_drinking_water_source_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_time_to_water_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_lighting_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_lighting_source_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_energy_cooking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_energy_cooking_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_present = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_type_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_shared_with_other_hhs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_hh_sharing_toilet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_rooms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_roof_material = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_roof_material_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_floor_material = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_floor_material_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_income_sources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_income_sources_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_main_income_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_months_hh_head_away = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_engage_fishing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_agric_land = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    area_agric_land = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    unit_of_land_measure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    land_tenure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    land_tenure_other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_members_own_non_agric_land = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hh_own_real_estate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    raise_livestock = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cattle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    goats_sheep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    chikcen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    horses = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    camels = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    donkeys = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    air_conditioner = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    refrigerator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    washing_machine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    charcoal_stove = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    electric_stove = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    gas_stove = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    television = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    computer_equipment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    satellite_dish = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    generator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    solar_panel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    car = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    motorcycle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    truck = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mini_bus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tractor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    boat_motorized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    boat_non_monitorized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_primary_school_non_quranic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_primary_school_quranic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_time_to_reach_health_facility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_distance_health_facility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_freq_mobile_clinic_visits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PARENT_KEY = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrfHouseholds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataValidationRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataValidationRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnumeratorTestDataDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorTestDataId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorTestDataDetail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocalizationResources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceKey = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationResources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    English = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Somali = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileTranslations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RawImports",
                columns: table => new
                {
                    ImportId = table.Column<int>(type: "int", nullable: false),
                    HouseholdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResidenceStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    District = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Village = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdSize = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdRole = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipientStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhysicalDisability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentalDisability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MalnutritionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ScopeHouseholdMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdRole = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipientStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhysicalDisability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentalDisability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MalnutritionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScopeHouseholdMembers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemTasks_SystemTasks_ParentId",
                        column: x => x.ParentId,
                        principalTable: "SystemTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WfpHouseholdMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    member_serial_no = table.Column<int>(type: "int", nullable: false),
                    national_id_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    first_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    second_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    third_member_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    age = table.Column<double>(type: "float", nullable: false),
                    lactating = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date_of_birth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mother_alive = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mother_resides_in_HH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_number_mother = table.Column<int>(type: "int", nullable: true),
                    father_alive = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    father_resides_in_HH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_number_father = table.Column<int>(type: "int", nullable: true),
                    marital_status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    can_read = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    can_write = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schooling = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    level_of_schooling = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schooled_before = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    highest_education = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    disability = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    chronic_illness = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    health_insurance = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    malnutrition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    treatment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    vaccination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pre_natal_care = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    worked_last_7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    main_activity_last7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sector_last7days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    willing_to_work_last7_days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WfpHouseholdMembers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WfpHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    programme_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    district = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    village = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    registration_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    main_mobile_no = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mobile_no_alternative = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    household_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    serial_no_in_individuals_sheet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    applicant_data_full_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    household_id = table.Column<int>(type: "int", nullable: false),
                    applicant_is_head = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    gps_location_Latitude = table.Column<double>(type: "float", nullable: false),
                    gps_location_Longitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    gps_location_Altitude = table.Column<double>(type: "float", nullable: false),
                    consent_given = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    no_of_members_in_hh = table.Column<int>(type: "int", nullable: false),
                    housing_housetype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_living_arrangement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_hh_an_idp_household = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_hh_in_idp_camp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_hh_in_host_community = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_hh_returnee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_members_move = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_movement_months = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_drinking_water_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_lighting_source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_energy_cooking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_present = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_toilet_shared_with_other_hhs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_no_hh_sharing_toilet = table.Column<int>(type: "int", nullable: true),
                    housing_rooms = table.Column<int>(type: "int", nullable: false),
                    housing_roof_material = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    housing_floor_material = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_income_sources = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    livelihood_no_months_hh_head_away = table.Column<int>(type: "int", nullable: false),
                    livelihood_engage_fishing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_access_to_agric_land = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_area_agric_land = table.Column<int>(type: "int", nullable: true),
                    sources_of_income_unit_of_land_measure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_land_tenure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_hh_members_own_non_agric_land = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_hh_own_real_estate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sources_of_income_raise_livestock = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    count_cattle = table.Column<int>(type: "int", nullable: true),
                    count_goats_sheep = table.Column<int>(type: "int", nullable: true),
                    count_chikcen = table.Column<int>(type: "int", nullable: false),
                    count_horses = table.Column<int>(type: "int", nullable: true),
                    count_camels = table.Column<int>(type: "int", nullable: true),
                    count_donkeys = table.Column<int>(type: "int", nullable: true),
                    count_air_conditioner = table.Column<int>(type: "int", nullable: false),
                    count_refrigerator = table.Column<int>(type: "int", nullable: false),
                    count_washing_machine = table.Column<int>(type: "int", nullable: false),
                    count_charcoal_stove = table.Column<int>(type: "int", nullable: false),
                    count_electric_stove = table.Column<int>(type: "int", nullable: false),
                    count_gas_stove = table.Column<int>(type: "int", nullable: false),
                    count_television = table.Column<int>(type: "int", nullable: false),
                    count_computer_equipment = table.Column<int>(type: "int", nullable: false),
                    count_satellite_dish = table.Column<int>(type: "int", nullable: false),
                    count_generator = table.Column<int>(type: "int", nullable: false),
                    count_solar_panel = table.Column<int>(type: "int", nullable: false),
                    count_car = table.Column<int>(type: "int", nullable: false),
                    count_motorcycle = table.Column<int>(type: "int", nullable: false),
                    count_truck = table.Column<int>(type: "int", nullable: false),
                    count_mini_bus = table.Column<int>(type: "int", nullable: false),
                    count_tractor = table.Column<int>(type: "int", nullable: false),
                    count_boat_motorized = table.Column<int>(type: "int", nullable: false),
                    count_boat_non_monitorized = table.Column<int>(type: "int", nullable: false),
                    access_to_services_primary_school_non_quranic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_primary_school_quranic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_time_to_reach_health_facility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    access_to_services_distance_health_facilitykm = table.Column<double>(type: "float", nullable: false),
                    access_to_services_freq_mobile_clinic_visits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    key = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WfpHouseholds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataValidationExceptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataValidationRuleId = table.Column<int>(type: "int", nullable: false),
                    CrfHouseholdId = table.Column<int>(type: "int", nullable: true),
                    CrfHouseholdMemberId = table.Column<int>(type: "int", nullable: true),
                    ExceptionValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataValidationExceptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataValidationExceptions_CrfHouseholdMembers_CrfHouseholdMemberId",
                        column: x => x.CrfHouseholdMemberId,
                        principalTable: "CrfHouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataValidationExceptions_CrfHouseholds_CrfHouseholdId",
                        column: x => x.CrfHouseholdId,
                        principalTable: "CrfHouseholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataValidationExceptions_DataValidationRules_DataValidationRuleId",
                        column: x => x.DataValidationRuleId,
                        principalTable: "DataValidationRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LocalizationResourceTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationResourceTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalizationResourceTranslations_LocalizationResources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "LocalizationResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemCodeDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SystemCodeId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderNo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCodeDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemCodeDetails_SystemCodes_SystemCodeId",
                        column: x => x.SystemCodeId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleProfiles",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleProfiles", x => new { x.RoleId, x.TaskId });
                    table.ForeignKey(
                        name: "FK_RoleProfiles_SystemTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "SystemTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccessLevelId = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoles_SystemCodeDetails_AccessLevelId",
                        column: x => x.AccessLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastActivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeactivateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastPasswordChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ActivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    LoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordChangedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    SecurityStamp = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    StaffNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NationalIdNo = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    UserStateId = table.Column<int>(type: "int", nullable: true),
                    UserRegionId = table.Column<int>(type: "int", nullable: true),
                    RegistrationPointId = table.Column<int>(type: "int", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditTrail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PCName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditTrail_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataBreaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CauseId = table.Column<int>(type: "int", nullable: false),
                    ActionTaken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NotificationMethodId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ClosedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataBreaches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataBreaches_AspNetUsers_ClosedById",
                        column: x => x.ClosedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBreaches_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBreaches_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBreaches_SystemCodeDetails_CauseId",
                        column: x => x.CauseId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBreaches_SystemCodeDetails_NotificationMethodId",
                        column: x => x.NotificationMethodId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataBreaches_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataSharingMatrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerTypeId = table.Column<int>(type: "int", nullable: false),
                    DataRequestTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSharingMatrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrices_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrices_SystemCodeDetails_DataRequestTypeId",
                        column: x => x.DataRequestTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrices_SystemCodeDetails_PartnerTypeId",
                        column: x => x.PartnerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BluetoothAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Blacklisted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Devices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devices_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devices_SystemCodeDetails_TypeId",
                        column: x => x.TypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeedbackUpdates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordsCount = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusChangedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusChangeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    DateProcessed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackUpdates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedbackUpdates_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedbackUpdates_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedbackUpdates_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrievanceCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SLA = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrievanceCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrievanceCategories_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceCategories_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrievanceCategoryTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    OrderNo = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrievanceCategoryTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrievanceCategoryTasks_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceCategoryTasks_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HWSConstants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PMTParameterId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HWSConstants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HWSConstants_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HWSConstants_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HWSConstants_SystemCodeDetails_PMTParameterId",
                        column: x => x.PMTParameterId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Programmes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Programmes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Programmes_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RegistrationPoints = table.Column<int>(type: "int", nullable: false),
                    Target = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPeriods_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPeriods_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPeriods_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScopeDataImports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileTypeId = table.Column<int>(type: "int", nullable: true),
                    Records = table.Column<int>(type: "int", nullable: true),
                    WithExceptions = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScopeDataImports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScopeDataImports_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeDataImports_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeDataImports_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeDataImports_SystemCodeDetails_FileTypeId",
                        column: x => x.FileTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeDataImports_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScopeHouseholds",
                columns: table => new
                {
                    HouseholdNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ImportId = table.Column<int>(type: "int", nullable: false),
                    ResidenceStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    District = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Village = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdSize = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScopeHouseholds", x => x.HouseholdNumber);
                    table.ForeignKey(
                        name: "FK_ScopeHouseholds_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeHouseholds_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScopeHouseholds_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                    table.ForeignKey(
                        name: "FK_States_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_States_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataSharingMatrixDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataSharingMatrixId = table.Column<int>(type: "int", nullable: false),
                    DataRequestFormatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataSharingMatrixDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrixDetails_DataSharingMatrices_DataSharingMatrixId",
                        column: x => x.DataSharingMatrixId,
                        principalTable: "DataSharingMatrices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataSharingMatrixDetails_SystemCodeDetails_DataRequestFormatId",
                        column: x => x.DataRequestFormatId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeedbackUpdateDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeedbackUpdateId = table.Column<int>(type: "int", nullable: false),
                    Srn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgrammeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgrammeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrolmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Benefits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FourthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeographicalLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessResult = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackUpdateDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedbackUpdateDetails_FeedbackUpdates_FeedbackUpdateId",
                        column: x => x.FeedbackUpdateId,
                        principalTable: "FeedbackUpdates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HWSWeights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HWSConstantId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HWSWeights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HWSWeights_HWSConstants_HWSConstantId",
                        column: x => x.HWSConstantId,
                        principalTable: "HWSConstants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HWSWeights_SystemCodeDetails_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdSynchronizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPeriodId = table.Column<int>(type: "int", nullable: false),
                    Households = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdSynchronizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdSynchronizations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "County",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_County", x => x.Id);
                    table.ForeignKey(
                        name: "FK_County_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_County_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_County_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Regions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Regions_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Regions_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Town",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountyId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Town", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Town_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Town_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Town_County_CountyId",
                        column: x => x.CountyId,
                        principalTable: "County",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Villages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TownId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Villages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Villages_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Villages_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Villages_Town_TownId",
                        column: x => x.TownId,
                        principalTable: "Town",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Communities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Communities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Communities_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Communities_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Communities_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Communities_SystemCodeDetails_DesignationId",
                        column: x => x.DesignationId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Partners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PartnerTypeId = table.Column<int>(type: "int", nullable: false),
                    RegistrationReasonId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Cellphone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonTelephone = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    ContactPersonEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusChangedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusChangeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Partners_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Partners_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Partners_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Partners_SystemCodeDetails_PartnerTypeId",
                        column: x => x.PartnerTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Partners_SystemCodeDetails_RegistrationReasonId",
                        column: x => x.RegistrationReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Partners_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationVisits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPeriodId = table.Column<int>(type: "int", nullable: true),
                    Households = table.Column<int>(type: "int", nullable: true),
                    Captured = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    VerificationTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisits_SystemCodeDetails_VerificationTypeId",
                        column: x => x.VerificationTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommunityValidations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationPoints = table.Column<int>(type: "int", nullable: false),
                    Households = table.Column<int>(type: "int", nullable: false),
                    Rejected = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    RegionId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunityValidations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidations_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    DataFormatId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusChangedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusChangeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    DateProcessed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataTypeId = table.Column<int>(type: "int", nullable: false),
                    DisplayParameters = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetHouseholds = table.Column<int>(type: "int", nullable: true),
                    HouseholdsQueryResults = table.Column<int>(type: "int", nullable: false),
                    FilterParameters = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataRequests_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataRequests_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataRequests_SystemCodeDetails_DataFormatId",
                        column: x => x.DataFormatId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataRequests_SystemCodeDetails_DataTypeId",
                        column: x => x.DataTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DataRequests_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartnerDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartnerDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartnerDocuments_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartnerDocuments_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PartnerUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartnerUsers_Partners_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommunityValidationLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommunityValidationId = table.Column<int>(type: "int", nullable: false),
                    CommunityId = table.Column<int>(type: "int", nullable: false),
                    Households = table.Column<int>(type: "int", nullable: false),
                    Rejected = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovalRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignedValidationList = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunityValidationLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommunityValidationLists_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationLists_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationLists_CommunityValidations_CommunityValidationId",
                        column: x => x.CommunityValidationId,
                        principalTable: "CommunityValidations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationLists_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DataRequestDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataRequestId = table.Column<int>(type: "int", nullable: false),
                    DataField = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataOperator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataValueOne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataValueTwo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataRequestDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataRequestDetails_DataRequests_DataRequestId",
                        column: x => x.DataRequestId,
                        principalTable: "DataRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChangeDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChangeId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChangeDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChangeDocuments_SystemCodeDetails_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChangeHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChangeId = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChangeHistory_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChangeHistory_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChangeHistory_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChangeNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChangeId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChangeNotes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Changes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    ChangeTypeId = table.Column<int>(type: "int", nullable: false),
                    ReportedByTypeId = table.Column<int>(type: "int", nullable: true),
                    ReportedByName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportedByIdNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportedByPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportedBySexId = table.Column<int>(type: "int", nullable: true),
                    ReceivedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: true),
                    DeceasedMemberId = table.Column<int>(type: "int", nullable: true),
                    UpdatedMemberId = table.Column<int>(type: "int", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherIdentityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityTypeId = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReporterDistrictId = table.Column<int>(type: "int", nullable: true),
                    CommunityId = table.Column<int>(type: "int", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    UpdatedCommunityId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Changes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Changes_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_Communities_UpdatedCommunityId",
                        column: x => x.UpdatedCommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_Districts_ReporterDistrictId",
                        column: x => x.ReporterDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_SystemCodeDetails_ChangeTypeId",
                        column: x => x.ChangeTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_SystemCodeDetails_ReportedBySexId",
                        column: x => x.ReportedBySexId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_SystemCodeDetails_ReportedByTypeId",
                        column: x => x.ReportedByTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Changes_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommunityValidationListDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    CommunityValidationListId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: true),
                    ActionedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActionedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunityValidationListDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommunityValidationListDetails_AspNetUsers_ActionedById",
                        column: x => x.ActionedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationListDetails_CommunityValidationLists_CommunityValidationListId",
                        column: x => x.CommunityValidationListId,
                        principalTable: "CommunityValidationLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationListDetails_SystemCodeDetails_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommunityValidationListDetails_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnumeratorDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    IssuedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToBeReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumeratorDevices_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorDevices_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorDevices_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnumeratorDevices_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enumerators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSupervisor = table.Column<bool>(type: "bit", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastActivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DeactivatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeactivatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PasswordChangedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEndDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RegistrationCentreId = table.Column<int>(type: "int", nullable: true),
                    AccessTypeId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enumerators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enumerators_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enumerators_SystemCodeDetails_AccessTypeId",
                        column: x => x.AccessTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnumeratorTestData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumeratorId = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Number = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumeratorTestData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnumeratorTestData_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationCentres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationCentres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationCentres_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationCentres_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationCentres_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationCentres_Enumerators_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationCentres_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Households",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Srn = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    PhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    PhoneOwnershipId = table.Column<int>(type: "int", nullable: true),
                    OtherPhoneNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLongitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GpsLatitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Households", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Households_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_Communities_CommunityId",
                        column: x => x.CommunityId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_RegistrationCentres_RegistrationCentreId",
                        column: x => x.RegistrationCentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_RegistrationPeriods_RegistrationPeriodId",
                        column: x => x.RegistrationPeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_AlternatePhoneOwnershipId",
                        column: x => x.AlternatePhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_CommunityResidenceDurationId",
                        column: x => x.CommunityResidenceDurationId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_DuplicateReasonId",
                        column: x => x.DuplicateReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_HasAlternatePhoneId",
                        column: x => x.HasAlternatePhoneId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_IsApplicantHHMemberId",
                        column: x => x.IsApplicantHHMemberId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_IsApplicantHeadId",
                        column: x => x.IsApplicantHeadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_PhoneOwnershipId",
                        column: x => x.PhoneOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_ResideInCommunityId",
                        column: x => x.ResideInCommunityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Households_SystemCodeDetails_SurveyConsentedId",
                        column: x => x.SurveyConsentedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationPeriodCentres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodId = table.Column<int>(type: "int", nullable: false),
                    CentreId = table.Column<int>(type: "int", nullable: false),
                    Target = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationPeriodCentres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrationPeriodCentres_RegistrationCentres_CentreId",
                        column: x => x.CentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId",
                        column: x => x.PeriodId,
                        principalTable: "RegistrationPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdAssets",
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
                    table.PrimaryKey("PK_HouseholdAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdAssets_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdAssets_SystemCodeDetails_AssetId",
                        column: x => x.AssetId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdAssets_SystemCodes_AssetTypeId",
                        column: x => x.AssetTypeId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdCharacteristics",
                columns: table => new
                {
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeId = table.Column<int>(type: "int", nullable: false),
                    HouseTypeOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseOwnershipId = table.Column<int>(type: "int", nullable: false),
                    HouseOwnershipOther = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsNomadHouseholdId = table.Column<int>(type: "int", nullable: true),
                    IsIdpHouseholdId = table.Column<int>(type: "int", nullable: true),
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
                    HasToiletFacilityId = table.Column<int>(type: "int", nullable: false),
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
                    AnyMemberFishId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdCharacteristics", x => x.HouseholdId);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_Districts_OriginDistrictId",
                        column: x => x.OriginDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_Districts_ReturneeDistrictId",
                        column: x => x.ReturneeDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_States_OriginStateId",
                        column: x => x.OriginStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_States_ReturneeStateId",
                        column: x => x.ReturneeStateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId",
                        column: x => x.AnyMemberFishId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId",
                        column: x => x.ChangeLivingArrangementId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId",
                        column: x => x.ElectricitySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_EnergySourceId",
                        column: x => x.EnergySourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_FloorMaterialId",
                        column: x => x.FloorMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasLandAccessId",
                        column: x => x.HasLandAccessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId",
                        column: x => x.HasNonAgriculturalLandId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasRealEstateId",
                        column: x => x.HasRealEstateId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId",
                        column: x => x.HasToiletFacilityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId",
                        column: x => x.HouseHoldRaiseLivestockId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId",
                        column: x => x.HouseOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_HouseTypeId",
                        column: x => x.HouseTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IdpCampId",
                        column: x => x.IdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId",
                        column: x => x.IsHouseholdReturneeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId",
                        column: x => x.IsIdpHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId",
                        column: x => x.IsLivingInIdpCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId",
                        column: x => x.IsNomadHouseholdId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId",
                        column: x => x.IsNonIdpLivingAroundCampId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsRefugeeId",
                        column: x => x.IsRefugeeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId",
                        column: x => x.IsToiletFacilitySharedOtherId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_LandOwnershipId",
                        column: x => x.LandOwnershipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId",
                        column: x => x.MainIncomeSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId",
                        column: x => x.NonAgriculturalLandUnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId",
                        column: x => x.RefugeeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId",
                        column: x => x.ReturneeCountryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeFromId",
                        column: x => x.ReturneeFromId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_RoofMaterialId",
                        column: x => x.RoofMaterialId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_ToiletId",
                        column: x => x.ToiletId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceId",
                        column: x => x.WaterSourceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId",
                        column: x => x.WaterSourceTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdDuplicates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    DuplicateId = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdDuplicates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdDuplicates_Households_DuplicateId",
                        column: x => x.DuplicateId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdEnrolments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FourthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeographicalLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProgrammeId = table.Column<int>(type: "int", nullable: false),
                    EnrolmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FeedbackUpdateDetailId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdEnrolments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolments_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolments_FeedbackUpdateDetails_FeedbackUpdateDetailId",
                        column: x => x.FeedbackUpdateDetailId,
                        principalTable: "FeedbackUpdateDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolments_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolments_SystemCodeDetails_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdIncomes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    IncomeTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdIncomes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdIncomes_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdIncomes_SystemCodeDetails_IncomeTypeId",
                        column: x => x.IncomeTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    IdentificationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_HouseholdMembers_FatherId",
                        column: x => x.FatherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_HouseholdMembers_MotherId",
                        column: x => x.MotherId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId",
                        column: x => x.CurrentSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasAttendedSchoolId",
                        column: x => x.HasAttendedSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasChronicIllnessId",
                        column: x => x.HasChronicIllnessId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId",
                        column: x => x.HasDisabilityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasHealthInsuranceId",
                        column: x => x.HasHealthInsuranceId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId",
                        column: x => x.HasReceivedPreNatalCareId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId",
                        column: x => x.HasReceivedTreatmentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasReceivedVaccineId",
                        column: x => x.HasReceivedVaccineId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HasWorkedInMonthId",
                        column: x => x.HasWorkedInMonthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_HighestSchoolLevelId",
                        column: x => x.HighestSchoolLevelId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IdentityTypeId",
                        column: x => x.IdentityTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsAttendingSchoolId",
                        column: x => x.IsAttendingSchoolId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsFatherResidentId",
                        column: x => x.IsFatherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsJobSearchingId",
                        column: x => x.IsJobSearchingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsLactatingId",
                        column: x => x.IsLactatingId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsMalnutritionedId",
                        column: x => x.IsMalnutritionedId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsMotherResidentId",
                        column: x => x.IsMotherResidentId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_IsPregnantId",
                        column: x => x.IsPregnantId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_KnowsDOBId",
                        column: x => x.KnowsDOBId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId",
                        column: x => x.KnowsMonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_MemberCanReadId",
                        column: x => x.MemberCanReadId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_MemberCanWriteId",
                        column: x => x.MemberCanWriteId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_MonthMainActivityId",
                        column: x => x.MonthMainActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_MonthOfBirthId",
                        column: x => x.MonthOfBirthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_RelationshipId",
                        column: x => x.RelationshipId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_SectorId",
                        column: x => x.SectorId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_SexId",
                        column: x => x.SexId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMembers_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdMonthsAway",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    MonthId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdMonthsAway", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdMonthsAway_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdMonthsAway_SystemCodeDetails_MonthId",
                        column: x => x.MonthId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdServices",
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
                    table.PrimaryKey("PK_HouseholdServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdServices_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdServices_SystemCodeDetails_ClinicFrequencyId",
                        column: x => x.ClinicFrequencyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId",
                        column: x => x.HealthFacilityTravelTimeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId",
                        column: x => x.PrimarySchoolNearbyId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdServices_SystemCodeDetails_QuranicSchoolNearById",
                        column: x => x.QuranicSchoolNearById,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdUpdates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: false),
                    RegistrationCentreId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: true),
                    OtherRejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true),
                    WelfareScore = table.Column<double>(type: "float", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdUpdates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_Households_UpdateId",
                        column: x => x.UpdateId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_RegistrationCentres_RegistrationCentreId",
                        column: x => x.RegistrationCentreId,
                        principalTable: "RegistrationCentres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HouseholdUpdates_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HWSScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    HWSConstantId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HWSScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HWSScores_HWSConstants_HWSConstantId",
                        column: x => x.HWSConstantId,
                        principalTable: "HWSConstants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HWSScores_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsrHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommunityValidationListId = table.Column<int>(type: "int", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    WelfareScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsrHouseholds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId",
                        column: x => x.CommunityValidationListId,
                        principalTable: "CommunityValidationLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsrHouseholds_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationVisitHouseholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationVisitId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: false),
                    VerifiedHouseholdId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    EnumeratorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationVisitHouseholds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationVisitHouseholds_Enumerators_EnumeratorId",
                        column: x => x.EnumeratorId,
                        principalTable: "Enumerators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisitHouseholds_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisitHouseholds_Households_VerifiedHouseholdId",
                        column: x => x.VerifiedHouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisitHouseholds_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationVisitHouseholds_VerificationVisits_VerificationVisitId",
                        column: x => x.VerificationVisitId,
                        principalTable: "VerificationVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HouseholdEnrolmentDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseholdEnrolmentId = table.Column<int>(type: "int", nullable: false),
                    BenefitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateReceived = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseholdEnrolmentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseholdEnrolmentDetails_HouseholdEnrolments_HouseholdEnrolmentId",
                        column: x => x.HouseholdEnrolmentId,
                        principalTable: "HouseholdEnrolments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grievances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrievanceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChannelId = table.Column<int>(type: "int", nullable: true),
                    DateReceived = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceiverName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiverAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiverTelephone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VillageId = table.Column<int>(type: "int", nullable: true),
                    GrievanceDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissibilityId = table.Column<int>(type: "int", nullable: true),
                    GrievanceCategoryId = table.Column<int>(type: "int", nullable: true),
                    DateResolved = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ResolutionDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeedbackDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FeedbackDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeedbackOutcomeId = table.Column<int>(type: "int", nullable: true),
                    DateClosed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ClosureDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectionReasonId = table.Column<int>(type: "int", nullable: true),
                    OtherRejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    ApprovalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SexId = table.Column<int>(type: "int", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantNationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    IsAppeal = table.Column<bool>(type: "bit", nullable: false),
                    GrievanceId = table.Column<int>(type: "int", nullable: true),
                    HouseholdId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    ClaimantFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantTelephone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantGenderId = table.Column<int>(type: "int", nullable: true),
                    ClaimantTypeId = table.Column<int>(type: "int", nullable: true),
                    IsAnonymousId = table.Column<int>(type: "int", nullable: true),
                    IsUsrRegisteredId = table.Column<int>(type: "int", nullable: true),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: true),
                    ApprovedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GrievanceTaskId = table.Column<int>(type: "int", nullable: true),
                    AllocationNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllocatedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    GrievanceStatusId = table.Column<int>(type: "int", nullable: true),
                    GrievanceCommunicationModeId = table.Column<int>(type: "int", nullable: true),
                    DateIncidentOccurred = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReasonId = table.Column<int>(type: "int", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grievances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_AllocatedToId",
                        column: x => x.AllocatedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_ClosedById",
                        column: x => x.ClosedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_AspNetUsers_ResolvedById",
                        column: x => x.ResolvedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_Communities_VillageId",
                        column: x => x.VillageId,
                        principalTable: "Communities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_AdmissibilityId",
                        column: x => x.AdmissibilityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_ClaimantGenderId",
                        column: x => x.ClaimantGenderId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_ClaimantTypeId",
                        column: x => x.ClaimantTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_FeedbackOutcomeId",
                        column: x => x.FeedbackOutcomeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_GrievanceCategoryId",
                        column: x => x.GrievanceCategoryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_GrievanceCommunicationModeId",
                        column: x => x.GrievanceCommunicationModeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_GrievanceStatusId",
                        column: x => x.GrievanceStatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_GrievanceTaskId",
                        column: x => x.GrievanceTaskId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_IsAnonymousId",
                        column: x => x.IsAnonymousId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_IsUsrRegisteredId",
                        column: x => x.IsUsrRegisteredId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_SexId",
                        column: x => x.SexId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Grievances_SystemCodes_ChannelId",
                        column: x => x.ChannelId,
                        principalTable: "SystemCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MemberAgricultureActivities",
                columns: table => new
                {
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: false),
                    AgricultureActivityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberAgricultureActivities", x => new { x.HouseholdMemberId, x.AgricultureActivityId });
                    table.ForeignKey(
                        name: "FK_MemberAgricultureActivities_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId",
                        column: x => x.AgricultureActivityId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrievanceActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrievanceId = table.Column<int>(type: "int", nullable: false),
                    ActionTypeId = table.Column<int>(type: "int", nullable: false),
                    ResponsibleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpectedResolutionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateClaimantInformed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllocatedToId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    GrievanceTaskId = table.Column<int>(type: "int", nullable: true),
                    FeedbackOutcomeId = table.Column<int>(type: "int", nullable: true),
                    FeedbackDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrievanceActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_AspNetUsers_AllocatedToId",
                        column: x => x.AllocatedToId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_Grievances_GrievanceId",
                        column: x => x.GrievanceId,
                        principalTable: "Grievances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_SystemCodeDetails_ActionTypeId",
                        column: x => x.ActionTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceActions_SystemCodeDetails_GrievanceTaskId",
                        column: x => x.GrievanceTaskId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrievanceDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrievanceId = table.Column<int>(type: "int", nullable: false),
                    ClaimantFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantTelephone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimantGenderId = table.Column<int>(type: "int", nullable: false),
                    ClaimantTypeId = table.Column<int>(type: "int", nullable: false),
                    IsAnonymousId = table.Column<int>(type: "int", nullable: false),
                    IsUsrRegisteredId = table.Column<int>(type: "int", nullable: false),
                    HouseholdId = table.Column<int>(type: "int", nullable: true),
                    HouseholdMemberId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrievanceDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_Grievances_GrievanceId",
                        column: x => x.GrievanceId,
                        principalTable: "Grievances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_HouseholdMembers_HouseholdMemberId",
                        column: x => x.HouseholdMemberId,
                        principalTable: "HouseholdMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_Households_HouseholdId",
                        column: x => x.HouseholdId,
                        principalTable: "Households",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_SystemCodeDetails_ClaimantGenderId",
                        column: x => x.ClaimantGenderId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_SystemCodeDetails_ClaimantTypeId",
                        column: x => x.ClaimantTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_SystemCodeDetails_IsAnonymousId",
                        column: x => x.IsAnonymousId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDetails_SystemCodeDetails_IsUsrRegisteredId",
                        column: x => x.IsUsrRegisteredId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GrievanceDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrievanceId = table.Column<int>(type: "int", nullable: false),
                    GrievanceActionId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrievanceDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrievanceDocuments_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDocuments_GrievanceActions_GrievanceActionId",
                        column: x => x.GrievanceActionId,
                        principalTable: "GrievanceActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDocuments_Grievances_GrievanceId",
                        column: x => x.GrievanceId,
                        principalTable: "Grievances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GrievanceDocuments_SystemCodeDetails_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_AccessLevelId",
                table: "AspNetRoles",
                column: "AccessLevelId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ApprovedById",
                table: "AspNetUsers",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DistrictId",
                table: "AspNetUsers",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_UserId",
                table: "AuditTrail",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeDocuments_CategoryId",
                table: "ChangeDocuments",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeDocuments_ChangeId",
                table: "ChangeDocuments",
                column: "ChangeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeDocuments_CreatedById",
                table: "ChangeDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeHistory_ChangeId",
                table: "ChangeHistory",
                column: "ChangeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeHistory_CommunityId",
                table: "ChangeHistory",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeHistory_CreatedById",
                table: "ChangeHistory",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeHistory_IdentityTypeId",
                table: "ChangeHistory",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeNotes_ChangeId",
                table: "ChangeNotes",
                column: "ChangeId");

            migrationBuilder.CreateIndex(
                name: "IX_ChangeNotes_CreatedById",
                table: "ChangeNotes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ApprovedById",
                table: "Changes",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ChangeTypeId",
                table: "Changes",
                column: "ChangeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_CommunityId",
                table: "Changes",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_CreatedById",
                table: "Changes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_DeceasedMemberId",
                table: "Changes",
                column: "DeceasedMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_HouseholdId",
                table: "Changes",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_HouseholdMemberId",
                table: "Changes",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_IdentityTypeId",
                table: "Changes",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ModifiedById",
                table: "Changes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ReportedBySexId",
                table: "Changes",
                column: "ReportedBySexId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ReportedByTypeId",
                table: "Changes",
                column: "ReportedByTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_ReporterDistrictId",
                table: "Changes",
                column: "ReporterDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_StatusId",
                table: "Changes",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_UpdatedCommunityId",
                table: "Changes",
                column: "UpdatedCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Changes_UpdatedMemberId",
                table: "Changes",
                column: "UpdatedMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Communities_CreatedById",
                table: "Communities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Communities_DesignationId",
                table: "Communities",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_Communities_DistrictId",
                table: "Communities",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Communities_ModifiedById",
                table: "Communities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationListDetails_ActionedById",
                table: "CommunityValidationListDetails",
                column: "ActionedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationListDetails_CommunityValidationListId",
                table: "CommunityValidationListDetails",
                column: "CommunityValidationListId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationListDetails_HouseholdId",
                table: "CommunityValidationListDetails",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationListDetails_ReasonId",
                table: "CommunityValidationListDetails",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationListDetails_StatusId",
                table: "CommunityValidationListDetails",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationLists_ApprovedById",
                table: "CommunityValidationLists",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationLists_CommunityId",
                table: "CommunityValidationLists",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationLists_CommunityValidationId",
                table: "CommunityValidationLists",
                column: "CommunityValidationId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidationLists_StatusId",
                table: "CommunityValidationLists",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_ApprovedById",
                table: "CommunityValidations",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_CommunityId",
                table: "CommunityValidations",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_CreatedById",
                table: "CommunityValidations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_DistrictId",
                table: "CommunityValidations",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_RegionId",
                table: "CommunityValidations",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_StateId",
                table: "CommunityValidations",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_CommunityValidations_StatusId",
                table: "CommunityValidations",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_County_CreatedById",
                table: "County",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_County_ModifiedById",
                table: "County",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_County_StateId",
                table: "County",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_CauseId",
                table: "DataBreaches",
                column: "CauseId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_ClosedById",
                table: "DataBreaches",
                column: "ClosedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_CreatedById",
                table: "DataBreaches",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_ModifiedById",
                table: "DataBreaches",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_NotificationMethodId",
                table: "DataBreaches",
                column: "NotificationMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_DataBreaches_StatusId",
                table: "DataBreaches",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequestDetails_DataRequestId",
                table: "DataRequestDetails",
                column: "DataRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_CreatedById",
                table: "DataRequests",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_DataFormatId",
                table: "DataRequests",
                column: "DataFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_DataTypeId",
                table: "DataRequests",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_PartnerId",
                table: "DataRequests",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_DataRequests_StatusId",
                table: "DataRequests",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrices_CreatedById",
                table: "DataSharingMatrices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrices_DataRequestTypeId",
                table: "DataSharingMatrices",
                column: "DataRequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrices_ModifiedById",
                table: "DataSharingMatrices",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrices_PartnerTypeId",
                table: "DataSharingMatrices",
                column: "PartnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrixDetails_DataRequestFormatId",
                table: "DataSharingMatrixDetails",
                column: "DataRequestFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_DataSharingMatrixDetails_DataSharingMatrixId",
                table: "DataSharingMatrixDetails",
                column: "DataSharingMatrixId");

            migrationBuilder.CreateIndex(
                name: "IX_DataValidationExceptions_CrfHouseholdId",
                table: "DataValidationExceptions",
                column: "CrfHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_DataValidationExceptions_CrfHouseholdMemberId",
                table: "DataValidationExceptions",
                column: "CrfHouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_DataValidationExceptions_DataValidationRuleId",
                table: "DataValidationExceptions",
                column: "DataValidationRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_CreatedById",
                table: "Devices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_ModifiedById",
                table: "Devices",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_TypeId",
                table: "Devices",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_RegionId",
                table: "Districts",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_CreatedById",
                table: "EnumeratorDevices",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_DeviceId",
                table: "EnumeratorDevices",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_EnumeratorId",
                table: "EnumeratorDevices",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_ModifiedById",
                table: "EnumeratorDevices",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorDevices_StatusId",
                table: "EnumeratorDevices",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_AccessTypeId",
                table: "Enumerators",
                column: "AccessTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_ApprovedById",
                table: "Enumerators",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_CreatedById",
                table: "Enumerators",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_ModifiedById",
                table: "Enumerators",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_RegistrationCentreId",
                table: "Enumerators",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_RoleId",
                table: "Enumerators",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_SupervisorId",
                table: "Enumerators",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_Enumerators_UserId",
                table: "Enumerators",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EnumeratorTestData_EnumeratorId",
                table: "EnumeratorTestData",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdateDetails_FeedbackUpdateId",
                table: "FeedbackUpdateDetails",
                column: "FeedbackUpdateId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdates_CreatedById",
                table: "FeedbackUpdates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdates_ModifiedById",
                table: "FeedbackUpdates",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackUpdates_StatusId",
                table: "FeedbackUpdates",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_ActionTypeId",
                table: "GrievanceActions",
                column: "ActionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_AllocatedToId",
                table: "GrievanceActions",
                column: "AllocatedToId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_CreatedById",
                table: "GrievanceActions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_DocumentTypeId",
                table: "GrievanceActions",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_GrievanceId",
                table: "GrievanceActions",
                column: "GrievanceId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceActions_GrievanceTaskId",
                table: "GrievanceActions",
                column: "GrievanceTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategories_CreatedById",
                table: "GrievanceCategories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategories_ModifiedById",
                table: "GrievanceCategories",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategoryTasks_CategoryId",
                table: "GrievanceCategoryTasks",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategoryTasks_CreatedById",
                table: "GrievanceCategoryTasks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceCategoryTasks_ModifiedById",
                table: "GrievanceCategoryTasks",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_ClaimantGenderId",
                table: "GrievanceDetails",
                column: "ClaimantGenderId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_ClaimantTypeId",
                table: "GrievanceDetails",
                column: "ClaimantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_GrievanceId",
                table: "GrievanceDetails",
                column: "GrievanceId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_HouseholdId",
                table: "GrievanceDetails",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_HouseholdMemberId",
                table: "GrievanceDetails",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_IsAnonymousId",
                table: "GrievanceDetails",
                column: "IsAnonymousId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDetails_IsUsrRegisteredId",
                table: "GrievanceDetails",
                column: "IsUsrRegisteredId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDocuments_CreatedById",
                table: "GrievanceDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDocuments_DocumentTypeId",
                table: "GrievanceDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDocuments_GrievanceActionId",
                table: "GrievanceDocuments",
                column: "GrievanceActionId");

            migrationBuilder.CreateIndex(
                name: "IX_GrievanceDocuments_GrievanceId",
                table: "GrievanceDocuments",
                column: "GrievanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_AdmissibilityId",
                table: "Grievances",
                column: "AdmissibilityId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_AllocatedToId",
                table: "Grievances",
                column: "AllocatedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ApprovedById",
                table: "Grievances",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ChannelId",
                table: "Grievances",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ClaimantGenderId",
                table: "Grievances",
                column: "ClaimantGenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ClaimantTypeId",
                table: "Grievances",
                column: "ClaimantTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ClosedById",
                table: "Grievances",
                column: "ClosedById");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_CreatedById",
                table: "Grievances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_DistrictId",
                table: "Grievances",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_DocumentTypeId",
                table: "Grievances",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_FeedbackOutcomeId",
                table: "Grievances",
                column: "FeedbackOutcomeId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_GrievanceCategoryId",
                table: "Grievances",
                column: "GrievanceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_GrievanceCommunicationModeId",
                table: "Grievances",
                column: "GrievanceCommunicationModeId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_GrievanceStatusId",
                table: "Grievances",
                column: "GrievanceStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_GrievanceTaskId",
                table: "Grievances",
                column: "GrievanceTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_HouseholdId",
                table: "Grievances",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_HouseholdMemberId",
                table: "Grievances",
                column: "HouseholdMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_IsAnonymousId",
                table: "Grievances",
                column: "IsAnonymousId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_IsUsrRegisteredId",
                table: "Grievances",
                column: "IsUsrRegisteredId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ModifiedById",
                table: "Grievances",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ReasonId",
                table: "Grievances",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_RejectionReasonId",
                table: "Grievances",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_ResolvedById",
                table: "Grievances",
                column: "ResolvedById");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_SexId",
                table: "Grievances",
                column: "SexId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_StatusId",
                table: "Grievances",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Grievances_VillageId",
                table: "Grievances",
                column: "VillageId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_AssetId",
                table: "HouseholdAssets",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_AssetTypeId",
                table: "HouseholdAssets",
                column: "AssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdAssets_HouseholdId",
                table: "HouseholdAssets",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_AnyMemberFishId",
                table: "HouseholdCharacteristics",
                column: "AnyMemberFishId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ChangeLivingArrangementId",
                table: "HouseholdCharacteristics",
                column: "ChangeLivingArrangementId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ElectricitySourceId",
                table: "HouseholdCharacteristics",
                column: "ElectricitySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_EnergySourceId",
                table: "HouseholdCharacteristics",
                column: "EnergySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_FloorMaterialId",
                table: "HouseholdCharacteristics",
                column: "FloorMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HasLandAccessId",
                table: "HouseholdCharacteristics",
                column: "HasLandAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HasNonAgriculturalLandId",
                table: "HouseholdCharacteristics",
                column: "HasNonAgriculturalLandId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HasRealEstateId",
                table: "HouseholdCharacteristics",
                column: "HasRealEstateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HasToiletFacilityId",
                table: "HouseholdCharacteristics",
                column: "HasToiletFacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HouseHoldRaiseLivestockId",
                table: "HouseholdCharacteristics",
                column: "HouseHoldRaiseLivestockId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HouseOwnershipId",
                table: "HouseholdCharacteristics",
                column: "HouseOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_HouseTypeId",
                table: "HouseholdCharacteristics",
                column: "HouseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IdpCampId",
                table: "HouseholdCharacteristics",
                column: "IdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsHouseholdReturneeId",
                table: "HouseholdCharacteristics",
                column: "IsHouseholdReturneeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsIdpHouseholdId",
                table: "HouseholdCharacteristics",
                column: "IsIdpHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsLivingInIdpCampId",
                table: "HouseholdCharacteristics",
                column: "IsLivingInIdpCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsNomadHouseholdId",
                table: "HouseholdCharacteristics",
                column: "IsNomadHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsNonIdpLivingAroundCampId",
                table: "HouseholdCharacteristics",
                column: "IsNonIdpLivingAroundCampId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsRefugeeId",
                table: "HouseholdCharacteristics",
                column: "IsRefugeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_IsToiletFacilitySharedOtherId",
                table: "HouseholdCharacteristics",
                column: "IsToiletFacilitySharedOtherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_LandOwnershipId",
                table: "HouseholdCharacteristics",
                column: "LandOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_MainIncomeSourceId",
                table: "HouseholdCharacteristics",
                column: "MainIncomeSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId",
                table: "HouseholdCharacteristics",
                column: "NonAgriculturalLandUnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_OriginDistrictId",
                table: "HouseholdCharacteristics",
                column: "OriginDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_OriginStateId",
                table: "HouseholdCharacteristics",
                column: "OriginStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_RefugeeCountryId",
                table: "HouseholdCharacteristics",
                column: "RefugeeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ReturneeCountryId",
                table: "HouseholdCharacteristics",
                column: "ReturneeCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ReturneeDistrictId",
                table: "HouseholdCharacteristics",
                column: "ReturneeDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ReturneeFromId",
                table: "HouseholdCharacteristics",
                column: "ReturneeFromId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ReturneeStateId",
                table: "HouseholdCharacteristics",
                column: "ReturneeStateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_RoofMaterialId",
                table: "HouseholdCharacteristics",
                column: "RoofMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_ToiletId",
                table: "HouseholdCharacteristics",
                column: "ToiletId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_UnitOfMeasureId",
                table: "HouseholdCharacteristics",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_WaterSourceId",
                table: "HouseholdCharacteristics",
                column: "WaterSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdCharacteristics_WaterSourceTimeId",
                table: "HouseholdCharacteristics",
                column: "WaterSourceTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdDuplicates_DuplicateId",
                table: "HouseholdDuplicates",
                column: "DuplicateId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolmentDetails_HouseholdEnrolmentId",
                table: "HouseholdEnrolmentDetails",
                column: "HouseholdEnrolmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_CreatedById",
                table: "HouseholdEnrolments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_FeedbackUpdateDetailId",
                table: "HouseholdEnrolments",
                column: "FeedbackUpdateDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_HouseholdId",
                table: "HouseholdEnrolments",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_ModifiedById",
                table: "HouseholdEnrolments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdEnrolments_ProgrammeId",
                table: "HouseholdEnrolments",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdIncomes_HouseholdId",
                table: "HouseholdIncomes",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdIncomes_IncomeTypeId",
                table: "HouseholdIncomes",
                column: "IncomeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_CurrentSchoolLevelId",
                table: "HouseholdMembers",
                column: "CurrentSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_FatherId",
                table: "HouseholdMembers",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasAttendedSchoolId",
                table: "HouseholdMembers",
                column: "HasAttendedSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasChronicIllnessId",
                table: "HouseholdMembers",
                column: "HasChronicIllnessId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasDisabilityId",
                table: "HouseholdMembers",
                column: "HasDisabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasHealthInsuranceId",
                table: "HouseholdMembers",
                column: "HasHealthInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasReceivedPreNatalCareId",
                table: "HouseholdMembers",
                column: "HasReceivedPreNatalCareId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasReceivedTreatmentId",
                table: "HouseholdMembers",
                column: "HasReceivedTreatmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasReceivedVaccineId",
                table: "HouseholdMembers",
                column: "HasReceivedVaccineId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HasWorkedInMonthId",
                table: "HouseholdMembers",
                column: "HasWorkedInMonthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HighestSchoolLevelId",
                table: "HouseholdMembers",
                column: "HighestSchoolLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_HouseholdId",
                table: "HouseholdMembers",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IdentityTypeId",
                table: "HouseholdMembers",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsAttendingSchoolId",
                table: "HouseholdMembers",
                column: "IsAttendingSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsFatherResidentId",
                table: "HouseholdMembers",
                column: "IsFatherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsJobSearchingId",
                table: "HouseholdMembers",
                column: "IsJobSearchingId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsLactatingId",
                table: "HouseholdMembers",
                column: "IsLactatingId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsMalnutritionedId",
                table: "HouseholdMembers",
                column: "IsMalnutritionedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsMotherResidentId",
                table: "HouseholdMembers",
                column: "IsMotherResidentId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_IsPregnantId",
                table: "HouseholdMembers",
                column: "IsPregnantId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_KnowsDOBId",
                table: "HouseholdMembers",
                column: "KnowsDOBId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_KnowsMonthOfBirthId",
                table: "HouseholdMembers",
                column: "KnowsMonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MaritalStatusId",
                table: "HouseholdMembers",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MemberCanReadId",
                table: "HouseholdMembers",
                column: "MemberCanReadId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MemberCanWriteId",
                table: "HouseholdMembers",
                column: "MemberCanWriteId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MonthMainActivityId",
                table: "HouseholdMembers",
                column: "MonthMainActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MonthOfBirthId",
                table: "HouseholdMembers",
                column: "MonthOfBirthId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_MotherId",
                table: "HouseholdMembers",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_RelationshipId",
                table: "HouseholdMembers",
                column: "RelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_SectorId",
                table: "HouseholdMembers",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_SexId",
                table: "HouseholdMembers",
                column: "SexId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMembers_StatusId",
                table: "HouseholdMembers",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMonthsAway_HouseholdId",
                table: "HouseholdMonthsAway",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdMonthsAway_MonthId",
                table: "HouseholdMonthsAway",
                column: "MonthId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_AlternatePhoneOwnershipId",
                table: "Households",
                column: "AlternatePhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_ApprovedById",
                table: "Households",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_Households_CommunityId",
                table: "Households",
                column: "CommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_CommunityResidenceDurationId",
                table: "Households",
                column: "CommunityResidenceDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_CreatedById",
                table: "Households",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Households_DistrictId",
                table: "Households",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_DuplicateReasonId",
                table: "Households",
                column: "DuplicateReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_EnumeratorId",
                table: "Households",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_HasAlternatePhoneId",
                table: "Households",
                column: "HasAlternatePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_IdentityTypeId",
                table: "Households",
                column: "IdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_IsApplicantHeadId",
                table: "Households",
                column: "IsApplicantHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_IsApplicantHHMemberId",
                table: "Households",
                column: "IsApplicantHHMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_ModifiedById",
                table: "Households",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Households_PhoneOwnershipId",
                table: "Households",
                column: "PhoneOwnershipId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_RegistrationCentreId",
                table: "Households",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_RegistrationPeriodId",
                table: "Households",
                column: "RegistrationPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_RejectionReasonId",
                table: "Households",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_ResideInCommunityId",
                table: "Households",
                column: "ResideInCommunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_StatusId",
                table: "Households",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Households_SurveyConsentedId",
                table: "Households",
                column: "SurveyConsentedId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_ClinicFrequencyId",
                table: "HouseholdServices",
                column: "ClinicFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_HealthFacilityTravelTimeId",
                table: "HouseholdServices",
                column: "HealthFacilityTravelTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_HouseholdId",
                table: "HouseholdServices",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_PrimarySchoolNearbyId",
                table: "HouseholdServices",
                column: "PrimarySchoolNearbyId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdServices_QuranicSchoolNearById",
                table: "HouseholdServices",
                column: "QuranicSchoolNearById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdSynchronizations_CreatedById",
                table: "HouseholdSynchronizations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdSynchronizations_RegistrationPeriodId",
                table: "HouseholdSynchronizations",
                column: "RegistrationPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_ApprovedById",
                table: "HouseholdUpdates",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_CreatedById",
                table: "HouseholdUpdates",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_EnumeratorId",
                table: "HouseholdUpdates",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_HouseholdId",
                table: "HouseholdUpdates",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_ModifiedById",
                table: "HouseholdUpdates",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_RegistrationCentreId",
                table: "HouseholdUpdates",
                column: "RegistrationCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_RejectionReasonId",
                table: "HouseholdUpdates",
                column: "RejectionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_StatusId",
                table: "HouseholdUpdates",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HouseholdUpdates_UpdateId",
                table: "HouseholdUpdates",
                column: "UpdateId");

            migrationBuilder.CreateIndex(
                name: "IX_HWSConstants_CreatedById",
                table: "HWSConstants",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HWSConstants_ModifiedById",
                table: "HWSConstants",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HWSConstants_PMTParameterId",
                table: "HWSConstants",
                column: "PMTParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_HWSScores_HouseholdId",
                table: "HWSScores",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_HWSScores_HWSConstantId",
                table: "HWSScores",
                column: "HWSConstantId");

            migrationBuilder.CreateIndex(
                name: "IX_HWSWeights_CategoryId",
                table: "HWSWeights",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_HWSWeights_HWSConstantId",
                table: "HWSWeights",
                column: "HWSConstantId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalizationResourceTranslations_ResourceId",
                table: "LocalizationResourceTranslations",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAgricultureActivities_AgricultureActivityId",
                table: "MemberAgricultureActivities",
                column: "AgricultureActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerDocuments_CreatedById",
                table: "PartnerDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerDocuments_DocumentTypeId",
                table: "PartnerDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerDocuments_PartnerId",
                table: "PartnerDocuments",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_CreatedById",
                table: "Partners",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_DistrictId",
                table: "Partners",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_ModifiedById",
                table: "Partners",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_PartnerTypeId",
                table: "Partners",
                column: "PartnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_RegistrationReasonId",
                table: "Partners",
                column: "RegistrationReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Partners_StatusId",
                table: "Partners",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerUsers_PartnerId",
                table: "PartnerUsers",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_CreatedById",
                table: "Programmes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_ModifiedById",
                table: "Programmes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Regions_CreatedById",
                table: "Regions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Regions_ModifiedById",
                table: "Regions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Regions_StateId",
                table: "Regions",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_CreatedById",
                table: "RegistrationCentres",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_DistrictId",
                table: "RegistrationCentres",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_ModifiedById",
                table: "RegistrationCentres",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_StateId",
                table: "RegistrationCentres",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationCentres_SupervisorId",
                table: "RegistrationCentres",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriodCentres_CentreId",
                table: "RegistrationPeriodCentres",
                column: "CentreId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriodCentres_PeriodId",
                table: "RegistrationPeriodCentres",
                column: "PeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriods_CreatedById",
                table: "RegistrationPeriods",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriods_ModifiedById",
                table: "RegistrationPeriods",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationPeriods_StatusId",
                table: "RegistrationPeriods",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleProfiles_TaskId",
                table: "RoleProfiles",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeDataImports_ApprovedById",
                table: "ScopeDataImports",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeDataImports_CreatedById",
                table: "ScopeDataImports",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeDataImports_FileTypeId",
                table: "ScopeDataImports",
                column: "FileTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeDataImports_ModifiedById",
                table: "ScopeDataImports",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeDataImports_StatusId",
                table: "ScopeDataImports",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeHouseholds_ApprovedById",
                table: "ScopeHouseholds",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeHouseholds_CreatedById",
                table: "ScopeHouseholds",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ScopeHouseholds_ModifiedById",
                table: "ScopeHouseholds",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_States_CreatedById",
                table: "States",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_States_ModifiedById",
                table: "States",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCodeDetails_SystemCodeId",
                table: "SystemCodeDetails",
                column: "SystemCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemTasks_ParentId",
                table: "SystemTasks",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Town_CountyId",
                table: "Town",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_Town_CreatedById",
                table: "Town",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Town_ModifiedById",
                table: "Town",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_UsrHouseholds_CommunityValidationListId",
                table: "UsrHouseholds",
                column: "CommunityValidationListId");

            migrationBuilder.CreateIndex(
                name: "IX_UsrHouseholds_HouseholdId",
                table: "UsrHouseholds",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisitHouseholds_EnumeratorId",
                table: "VerificationVisitHouseholds",
                column: "EnumeratorId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisitHouseholds_HouseholdId",
                table: "VerificationVisitHouseholds",
                column: "HouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisitHouseholds_StatusId",
                table: "VerificationVisitHouseholds",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisitHouseholds_VerificationVisitId",
                table: "VerificationVisitHouseholds",
                column: "VerificationVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisitHouseholds_VerifiedHouseholdId",
                table: "VerificationVisitHouseholds",
                column: "VerifiedHouseholdId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_CreatedById",
                table: "VerificationVisits",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_DistrictId",
                table: "VerificationVisits",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_RegionId",
                table: "VerificationVisits",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_RegistrationPeriodId",
                table: "VerificationVisits",
                column: "RegistrationPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_StateId",
                table: "VerificationVisits",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_StatusId",
                table: "VerificationVisits",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationVisits_VerificationTypeId",
                table: "VerificationVisits",
                column: "VerificationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_CreatedById",
                table: "Villages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_ModifiedById",
                table: "Villages",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Villages_TownId",
                table: "Villages",
                column: "TownId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Districts_DistrictId",
                table: "AspNetUsers",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChangeDocuments_Changes_ChangeId",
                table: "ChangeDocuments",
                column: "ChangeId",
                principalTable: "Changes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChangeHistory_Changes_ChangeId",
                table: "ChangeHistory",
                column: "ChangeId",
                principalTable: "Changes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChangeNotes_Changes_ChangeId",
                table: "ChangeNotes",
                column: "ChangeId",
                principalTable: "Changes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Changes_HouseholdMembers_DeceasedMemberId",
                table: "Changes",
                column: "DeceasedMemberId",
                principalTable: "HouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Changes_HouseholdMembers_HouseholdMemberId",
                table: "Changes",
                column: "HouseholdMemberId",
                principalTable: "HouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Changes_HouseholdMembers_UpdatedMemberId",
                table: "Changes",
                column: "UpdatedMemberId",
                principalTable: "HouseholdMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Changes_Households_HouseholdId",
                table: "Changes",
                column: "HouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommunityValidationListDetails_Households_HouseholdId",
                table: "CommunityValidationListDetails",
                column: "HouseholdId",
                principalTable: "Households",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnumeratorDevices_Enumerators_EnumeratorId",
                table: "EnumeratorDevices",
                column: "EnumeratorId",
                principalTable: "Enumerators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enumerators_RegistrationCentres_RegistrationCentreId",
                table: "Enumerators",
                column: "RegistrationCentreId",
                principalTable: "RegistrationCentres",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RoleId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_AspNetRoles_RoleId",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_SystemCodeDetails_AccessTypeId",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_AspNetUsers_ApprovedById",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_AspNetUsers_CreatedById",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_AspNetUsers_ModifiedById",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Enumerators_AspNetUsers_UserId",
                table: "Enumerators");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_AspNetUsers_CreatedById",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_AspNetUsers_ModifiedById",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_AspNetUsers_CreatedById",
                table: "RegistrationCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_AspNetUsers_ModifiedById",
                table: "RegistrationCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_States_AspNetUsers_CreatedById",
                table: "States");

            migrationBuilder.DropForeignKey(
                name: "FK_States_AspNetUsers_ModifiedById",
                table: "States");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_Districts_DistrictId",
                table: "RegistrationCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_States_StateId",
                table: "RegistrationCentres");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrationCentres_Enumerators_SupervisorId",
                table: "RegistrationCentres");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AuditTrail");

            migrationBuilder.DropTable(
                name: "AuditTrailTables");

            migrationBuilder.DropTable(
                name: "ChangeDocuments");

            migrationBuilder.DropTable(
                name: "ChangeHistory");

            migrationBuilder.DropTable(
                name: "ChangeNotes");

            migrationBuilder.DropTable(
                name: "CommunityValidationListDetails");

            migrationBuilder.DropTable(
                name: "DataBreaches");

            migrationBuilder.DropTable(
                name: "DataRequestDetails");

            migrationBuilder.DropTable(
                name: "DataSharingMatrixDetails");

            migrationBuilder.DropTable(
                name: "DataValidationExceptions");

            migrationBuilder.DropTable(
                name: "EnumeratorDevices");

            migrationBuilder.DropTable(
                name: "EnumeratorTestData");

            migrationBuilder.DropTable(
                name: "EnumeratorTestDataDetail");

            migrationBuilder.DropTable(
                name: "GrievanceCategories");

            migrationBuilder.DropTable(
                name: "GrievanceCategoryTasks");

            migrationBuilder.DropTable(
                name: "GrievanceDetails");

            migrationBuilder.DropTable(
                name: "GrievanceDocuments");

            migrationBuilder.DropTable(
                name: "HouseholdAssets");

            migrationBuilder.DropTable(
                name: "HouseholdCharacteristics");

            migrationBuilder.DropTable(
                name: "HouseholdDuplicates");

            migrationBuilder.DropTable(
                name: "HouseholdEnrolmentDetails");

            migrationBuilder.DropTable(
                name: "HouseholdIncomes");

            migrationBuilder.DropTable(
                name: "HouseholdMonthsAway");

            migrationBuilder.DropTable(
                name: "HouseholdServices");

            migrationBuilder.DropTable(
                name: "HouseholdSynchronizations");

            migrationBuilder.DropTable(
                name: "HouseholdUpdates");

            migrationBuilder.DropTable(
                name: "HWSScores");

            migrationBuilder.DropTable(
                name: "HWSWeights");

            migrationBuilder.DropTable(
                name: "LocalizationResourceTranslations");

            migrationBuilder.DropTable(
                name: "MemberAgricultureActivities");

            migrationBuilder.DropTable(
                name: "MobileTranslations");

            migrationBuilder.DropTable(
                name: "PartnerDocuments");

            migrationBuilder.DropTable(
                name: "PartnerUsers");

            migrationBuilder.DropTable(
                name: "Programmes");

            migrationBuilder.DropTable(
                name: "RawImports");

            migrationBuilder.DropTable(
                name: "RegistrationPeriodCentres");

            migrationBuilder.DropTable(
                name: "RoleProfiles");

            migrationBuilder.DropTable(
                name: "ScopeDataImports");

            migrationBuilder.DropTable(
                name: "ScopeHouseholdMembers");

            migrationBuilder.DropTable(
                name: "ScopeHouseholds");

            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropTable(
                name: "UsrHouseholds");

            migrationBuilder.DropTable(
                name: "VerificationVisitHouseholds");

            migrationBuilder.DropTable(
                name: "Villages");

            migrationBuilder.DropTable(
                name: "WfpHouseholdMembers");

            migrationBuilder.DropTable(
                name: "WfpHouseholds");

            migrationBuilder.DropTable(
                name: "Changes");

            migrationBuilder.DropTable(
                name: "DataRequests");

            migrationBuilder.DropTable(
                name: "DataSharingMatrices");

            migrationBuilder.DropTable(
                name: "CrfHouseholdMembers");

            migrationBuilder.DropTable(
                name: "CrfHouseholds");

            migrationBuilder.DropTable(
                name: "DataValidationRules");

            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.DropTable(
                name: "GrievanceActions");

            migrationBuilder.DropTable(
                name: "HouseholdEnrolments");

            migrationBuilder.DropTable(
                name: "HWSConstants");

            migrationBuilder.DropTable(
                name: "LocalizationResources");

            migrationBuilder.DropTable(
                name: "SystemTasks");

            migrationBuilder.DropTable(
                name: "CommunityValidationLists");

            migrationBuilder.DropTable(
                name: "VerificationVisits");

            migrationBuilder.DropTable(
                name: "Town");

            migrationBuilder.DropTable(
                name: "Partners");

            migrationBuilder.DropTable(
                name: "Grievances");

            migrationBuilder.DropTable(
                name: "FeedbackUpdateDetails");

            migrationBuilder.DropTable(
                name: "CommunityValidations");

            migrationBuilder.DropTable(
                name: "County");

            migrationBuilder.DropTable(
                name: "HouseholdMembers");

            migrationBuilder.DropTable(
                name: "FeedbackUpdates");

            migrationBuilder.DropTable(
                name: "Households");

            migrationBuilder.DropTable(
                name: "Communities");

            migrationBuilder.DropTable(
                name: "RegistrationPeriods");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "SystemCodeDetails");

            migrationBuilder.DropTable(
                name: "SystemCodes");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Regions");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "Enumerators");

            migrationBuilder.DropTable(
                name: "RegistrationCentres");
        }
    }
}
