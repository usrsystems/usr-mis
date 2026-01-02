IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [AuditTrailTables] (
    [Id] int NOT NULL IDENTITY,
    [Module] nvarchar(max) NULL,
    [Tables] nvarchar(max) NULL,
    [Link] nvarchar(max) NULL,
    CONSTRAINT [PK_AuditTrailTables] PRIMARY KEY ([Id])
);

CREATE TABLE [CrfHouseholdMembers] (
    [Id] int NOT NULL IDENTITY,
    [member_serial_no] nvarchar(max) NULL,
    [first_member_name] nvarchar(max) NULL,
    [second_member_name] nvarchar(max) NULL,
    [third_member_name] nvarchar(max) NULL,
    [fourth_member_name] nvarchar(max) NULL,
    [national_id_no] nvarchar(max) NULL,
    [other_id_type] nvarchar(max) NULL,
    [other_id_type_other] nvarchar(max) NULL,
    [other_id_type_number] nvarchar(max) NULL,
    [HoH_mother_1st_name] nvarchar(max) NULL,
    [HoH_mother_2nd_name] nvarchar(max) NULL,
    [HoH_mother_3rd_name] nvarchar(max) NULL,
    [HoH_mother_4th_name] nvarchar(max) NULL,
    [sex] nvarchar(max) NULL,
    [know_exact_age] nvarchar(max) NULL,
    [date_of_birth] nvarchar(max) NULL,
    [age_years] nvarchar(max) NULL,
    [age_in_months_less_than_1_yr] nvarchar(max) NULL,
    [Birth_month] nvarchar(max) NULL,
    [relationship_to_HoH] nvarchar(max) NULL,
    [relationship_to_HoH_other] nvarchar(max) NULL,
    [mother_resides_in_HH] nvarchar(max) NULL,
    [serial_number_mother] nvarchar(max) NULL,
    [father_resides_in_HH] nvarchar(max) NULL,
    [serial_number_father] nvarchar(max) NULL,
    [marital_status] nvarchar(max) NULL,
    [lactating] nvarchar(max) NULL,
    [pregnant] nvarchar(max) NULL,
    [can_read] nvarchar(max) NULL,
    [can_write] nvarchar(max) NULL,
    [schooling_currently] nvarchar(max) NULL,
    [level_of_schooling] nvarchar(max) NULL,
    [schooled_before] nvarchar(max) NULL,
    [highest_education] nvarchar(max) NULL,
    [malnutrition] nvarchar(max) NULL,
    [treatment] nvarchar(max) NULL,
    [vaccination] nvarchar(max) NULL,
    [pre_natal_care] nvarchar(max) NULL,
    [disability] nvarchar(max) NULL,
    [chronic_illness] nvarchar(max) NULL,
    [health_insurance] nvarchar(max) NULL,
    [worked_last_7days] nvarchar(max) NULL,
    [main_activity_last7days] nvarchar(max) NULL,
    [sector_last7days] nvarchar(max) NULL,
    [sector_last7days_other] nvarchar(max) NULL,
    [agriculture_types] nvarchar(max) NULL,
    [willing_to_work_last7_days] nvarchar(max) NULL,
    [PARENT_KEY] nvarchar(max) NULL,
    [ROSTER_KEY] nvarchar(max) NULL,
    [ImportId] int NULL,
    CONSTRAINT [PK_CrfHouseholdMembers] PRIMARY KEY ([Id])
);

CREATE TABLE [CrfHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [registration_date] nvarchar(max) NULL,
    [programme_recipient_type] nvarchar(max) NULL,
    [scope_id] nvarchar(max) NULL,
    [consent_given] nvarchar(max) NULL,
    [declaration_first_name] nvarchar(max) NULL,
    [declaration_second_name] nvarchar(max) NULL,
    [declaration_third_name] nvarchar(max) NULL,
    [declaration_fourth_name] nvarchar(max) NULL,
    [unique_id_type] nvarchar(max) NULL,
    [unique_id_type_other] nvarchar(max) NULL,
    [Unique_ID_No] nvarchar(max) NULL,
    [state] nvarchar(max) NULL,
    [district] nvarchar(max) NULL,
    [village] nvarchar(max) NULL,
    [first_name] nvarchar(max) NULL,
    [second_name] nvarchar(max) NULL,
    [third_name] nvarchar(max) NULL,
    [fourth_name] nvarchar(max) NULL,
    [serial_no_in_individuals_sheet] nvarchar(max) NULL,
    [is_household_member] nvarchar(max) NULL,
    [relationship_of_applicant] nvarchar(max) NULL,
    [is_hh_head] nvarchar(max) NULL,
    [main_phone_no] nvarchar(max) NULL,
    [main_phone_no_owner] nvarchar(max) NULL,
    [has_alternative_phone_no] nvarchar(max) NULL,
    [alternative_phone_no] nvarchar(max) NULL,
    [onwer_alternative_phone_no] nvarchar(max) NULL,
    [address] nvarchar(max) NULL,
    [gps_location_Latitude] float NOT NULL,
    [gps_location_Longitude] float NOT NULL,
    [gps_location_Altitude] nvarchar(max) NULL,
    [no_of_members_in_hh] int NOT NULL,
    [is_a_resident] nvarchar(max) NULL,
    [resident_period] nvarchar(max) NULL,
    [hh_an_idp_household] nvarchar(max) NULL,
    [state_IDP] nvarchar(max) NULL,
    [district_IDP] nvarchar(max) NULL,
    [hh_in_idp_camp] nvarchar(max) NULL,
    [IDP_Camp] nvarchar(max) NULL,
    [hh_in_host_community] nvarchar(max) NULL,
    [hh_returnee] nvarchar(max) NULL,
    [returnee_from] nvarchar(max) NULL,
    [returnee_state] nvarchar(max) NULL,
    [returnee_district] nvarchar(max) NULL,
    [returnee_country] nvarchar(max) NULL,
    [returnee_country_other] nvarchar(max) NULL,
    [refugee_status] nvarchar(max) NULL,
    [refugees_country] nvarchar(max) NULL,
    [refugees_country_other] nvarchar(max) NULL,
    [members_move] nvarchar(max) NULL,
    [movement_months] nvarchar(max) NULL,
    [housing_housetype] nvarchar(max) NULL,
    [housing_housetype_other] nvarchar(max) NULL,
    [housing_living_arrangement] nvarchar(max) NULL,
    [housing_living_arrangement_other] nvarchar(max) NULL,
    [housing_drinking_water_source] nvarchar(max) NULL,
    [housing_drinking_water_source_other] nvarchar(max) NULL,
    [housing_time_to_water_source] nvarchar(max) NULL,
    [housing_lighting_source] nvarchar(max) NULL,
    [housing_lighting_source_other] nvarchar(max) NULL,
    [housing_energy_cooking] nvarchar(max) NULL,
    [housing_energy_cooking_other] nvarchar(max) NULL,
    [housing_toilet_present] nvarchar(max) NULL,
    [housing_toilet_type] nvarchar(max) NULL,
    [housing_toilet_type_other] nvarchar(max) NULL,
    [housing_toilet_shared_with_other_hhs] nvarchar(max) NULL,
    [housing_hh_sharing_toilet] nvarchar(max) NULL,
    [housing_rooms] nvarchar(max) NULL,
    [housing_roof_material] nvarchar(max) NULL,
    [housing_roof_material_other] nvarchar(max) NULL,
    [housing_floor_material] nvarchar(max) NULL,
    [housing_floor_material_other] nvarchar(max) NULL,
    [livelihood_income_sources] nvarchar(max) NULL,
    [livelihood_income_sources_other] nvarchar(max) NULL,
    [livelihood_main_income_source] nvarchar(max) NULL,
    [livelihood_months_hh_head_away] nvarchar(max) NULL,
    [livelihood_engage_fishing] nvarchar(max) NULL,
    [access_to_agric_land] nvarchar(max) NULL,
    [area_agric_land] nvarchar(max) NULL,
    [unit_of_land_measure] nvarchar(max) NULL,
    [land_tenure] nvarchar(max) NULL,
    [land_tenure_other] nvarchar(max) NULL,
    [hh_members_own_non_agric_land] nvarchar(max) NULL,
    [hh_own_real_estate] nvarchar(max) NULL,
    [raise_livestock] nvarchar(max) NULL,
    [cattle] nvarchar(max) NULL,
    [goats_sheep] nvarchar(max) NULL,
    [chikcen] nvarchar(max) NULL,
    [horses] nvarchar(max) NULL,
    [camels] nvarchar(max) NULL,
    [donkeys] nvarchar(max) NULL,
    [air_conditioner] nvarchar(max) NULL,
    [refrigerator] nvarchar(max) NULL,
    [washing_machine] nvarchar(max) NULL,
    [charcoal_stove] nvarchar(max) NULL,
    [electric_stove] nvarchar(max) NULL,
    [gas_stove] nvarchar(max) NULL,
    [television] nvarchar(max) NULL,
    [computer_equipment] nvarchar(max) NULL,
    [satellite_dish] nvarchar(max) NULL,
    [generator] nvarchar(max) NULL,
    [solar_panel] nvarchar(max) NULL,
    [car] nvarchar(max) NULL,
    [motorcycle] nvarchar(max) NULL,
    [truck] nvarchar(max) NULL,
    [mini_bus] nvarchar(max) NULL,
    [tractor] nvarchar(max) NULL,
    [boat_motorized] nvarchar(max) NULL,
    [boat_non_monitorized] nvarchar(max) NULL,
    [access_to_services_primary_school_non_quranic] nvarchar(max) NULL,
    [access_to_services_primary_school_quranic] nvarchar(max) NULL,
    [access_to_services_time_to_reach_health_facility] nvarchar(max) NULL,
    [access_to_services_distance_health_facility] nvarchar(max) NULL,
    [access_to_services_freq_mobile_clinic_visits] nvarchar(max) NULL,
    [PARENT_KEY] nvarchar(max) NULL,
    [ImportId] int NULL,
    CONSTRAINT [PK_CrfHouseholds] PRIMARY KEY ([Id])
);

CREATE TABLE [DataValidationRules] (
    [Id] int NOT NULL IDENTITY,
    [Description] nvarchar(max) NULL,
    [TypeId] int NOT NULL,
    CONSTRAINT [PK_DataValidationRules] PRIMARY KEY ([Id])
);

CREATE TABLE [EnumeratorTestDataDetail] (
    [Id] int NOT NULL IDENTITY,
    [EnumeratorTestDataId] int NOT NULL,
    [HouseholdId] int NOT NULL,
    [MemberId] int NOT NULL,
    CONSTRAINT [PK_EnumeratorTestDataDetail] PRIMARY KEY ([Id])
);

CREATE TABLE [LocalizationResources] (
    [Id] int NOT NULL IDENTITY,
    [ResourceKey] nvarchar(max) NULL,
    CONSTRAINT [PK_LocalizationResources] PRIMARY KEY ([Id])
);

CREATE TABLE [MobileTranslations] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [English] nvarchar(max) NULL,
    [Somali] nvarchar(max) NULL,
    CONSTRAINT [PK_MobileTranslations] PRIMARY KEY ([Id])
);

CREATE TABLE [RawImports] (
    [ImportId] int NOT NULL,
    [HouseholdNumber] nvarchar(max) NULL,
    [ResidenceStatus] nvarchar(max) NULL,
    [Region] nvarchar(max) NULL,
    [District] nvarchar(max) NULL,
    [Village] nvarchar(max) NULL,
    [HouseholdSize] int NOT NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [Gender] nvarchar(max) NULL,
    [Dob] nvarchar(max) NULL,
    [MaritalStatus] nvarchar(max) NULL,
    [HouseholdRole] nvarchar(max) NULL,
    [RecipientStatus] nvarchar(max) NULL,
    [PhysicalDisability] nvarchar(max) NULL,
    [MentalDisability] nvarchar(max) NULL,
    [MalnutritionStatus] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL
);

CREATE TABLE [ScopeHouseholdMembers] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdNumber] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [Gender] nvarchar(max) NULL,
    [Dob] nvarchar(max) NULL,
    [MaritalStatus] nvarchar(max) NULL,
    [HouseholdRole] nvarchar(max) NULL,
    [RecipientStatus] nvarchar(max) NULL,
    [PhysicalDisability] nvarchar(max) NULL,
    [MentalDisability] nvarchar(max) NULL,
    [MalnutritionStatus] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    CONSTRAINT [PK_ScopeHouseholdMembers] PRIMARY KEY ([Id])
);

CREATE TABLE [SystemCodes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_SystemCodes] PRIMARY KEY ([Id])
);

CREATE TABLE [SystemSettings] (
    [Id] int NOT NULL IDENTITY,
    [key] nvarchar(max) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Id])
);

CREATE TABLE [SystemTasks] (
    [Id] int NOT NULL IDENTITY,
    [ParentId] int NULL,
    [Name] nvarchar(max) NULL,
    [Order] int NULL,
    CONSTRAINT [PK_SystemTasks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SystemTasks_SystemTasks_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [SystemTasks] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [WfpHouseholdMembers] (
    [Id] int NOT NULL IDENTITY,
    [member_serial_no] int NOT NULL,
    [national_id_no] nvarchar(max) NULL,
    [first_member_name] nvarchar(max) NULL,
    [second_member_name] nvarchar(max) NULL,
    [third_member_name] nvarchar(max) NULL,
    [sex] nvarchar(max) NULL,
    [age] float NOT NULL,
    [lactating] nvarchar(max) NULL,
    [date_of_birth] datetime2 NOT NULL,
    [relationship] nvarchar(max) NULL,
    [mother_alive] nvarchar(max) NULL,
    [mother_resides_in_HH] nvarchar(max) NULL,
    [serial_number_mother] int NULL,
    [father_alive] nvarchar(max) NULL,
    [father_resides_in_HH] nvarchar(max) NULL,
    [serial_number_father] int NULL,
    [marital_status] nvarchar(max) NULL,
    [can_read] nvarchar(max) NULL,
    [can_write] nvarchar(max) NULL,
    [schooling] nvarchar(max) NULL,
    [level_of_schooling] nvarchar(max) NULL,
    [schooled_before] nvarchar(max) NULL,
    [highest_education] nvarchar(max) NULL,
    [disability] nvarchar(max) NULL,
    [chronic_illness] nvarchar(max) NULL,
    [health_insurance] nvarchar(max) NULL,
    [malnutrition] nvarchar(max) NULL,
    [treatment] nvarchar(max) NULL,
    [vaccination] nvarchar(max) NULL,
    [pre_natal_care] nvarchar(max) NULL,
    [worked_last_7days] nvarchar(max) NULL,
    [main_activity_last7days] nvarchar(max) NULL,
    [sector_last7days] nvarchar(max) NULL,
    [willing_to_work_last7_days] nvarchar(max) NULL,
    [key] nvarchar(max) NULL,
    CONSTRAINT [PK_WfpHouseholdMembers] PRIMARY KEY ([Id])
);

CREATE TABLE [WfpHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [programme_type] nvarchar(max) NULL,
    [state] nvarchar(max) NULL,
    [region] nvarchar(max) NULL,
    [district] nvarchar(max) NULL,
    [village] nvarchar(max) NULL,
    [registration_date] nvarchar(max) NULL,
    [main_mobile_no] nvarchar(max) NULL,
    [mobile_no_alternative] nvarchar(max) NULL,
    [household_name] nvarchar(max) NULL,
    [serial_no_in_individuals_sheet] nvarchar(max) NULL,
    [applicant_data_full_name] nvarchar(max) NULL,
    [household_id] int NOT NULL,
    [applicant_is_head] nvarchar(max) NULL,
    [gps_location_Latitude] float NOT NULL,
    [gps_location_Longitude] nvarchar(max) NULL,
    [gps_location_Altitude] float NOT NULL,
    [consent_given] nvarchar(max) NULL,
    [no_of_members_in_hh] int NOT NULL,
    [housing_housetype] nvarchar(max) NULL,
    [housing_living_arrangement] nvarchar(max) NULL,
    [housing_hh_an_idp_household] nvarchar(max) NULL,
    [housing_hh_in_idp_camp] nvarchar(max) NULL,
    [housing_hh_in_host_community] nvarchar(max) NULL,
    [housing_hh_returnee] nvarchar(max) NULL,
    [housing_members_move] nvarchar(max) NULL,
    [housing_movement_months] nvarchar(max) NULL,
    [housing_drinking_water_source] nvarchar(max) NULL,
    [housing_lighting_source] nvarchar(max) NULL,
    [housing_energy_cooking] nvarchar(max) NULL,
    [housing_toilet_present] nvarchar(max) NULL,
    [housing_toilet_type] nvarchar(max) NULL,
    [housing_toilet_shared_with_other_hhs] nvarchar(max) NULL,
    [housing_no_hh_sharing_toilet] int NULL,
    [housing_rooms] int NOT NULL,
    [housing_roof_material] nvarchar(max) NULL,
    [housing_floor_material] nvarchar(max) NULL,
    [livelihood_income_sources] nvarchar(max) NULL,
    [livelihood_no_months_hh_head_away] int NOT NULL,
    [livelihood_engage_fishing] nvarchar(max) NULL,
    [sources_of_income_access_to_agric_land] nvarchar(max) NULL,
    [sources_of_income_area_agric_land] int NULL,
    [sources_of_income_unit_of_land_measure] nvarchar(max) NULL,
    [sources_of_income_land_tenure] nvarchar(max) NULL,
    [sources_of_income_hh_members_own_non_agric_land] nvarchar(max) NULL,
    [sources_of_income_hh_own_real_estate] nvarchar(max) NULL,
    [sources_of_income_raise_livestock] nvarchar(max) NULL,
    [count_cattle] int NULL,
    [count_goats_sheep] int NULL,
    [count_chikcen] int NOT NULL,
    [count_horses] int NULL,
    [count_camels] int NULL,
    [count_donkeys] int NULL,
    [count_air_conditioner] int NOT NULL,
    [count_refrigerator] int NOT NULL,
    [count_washing_machine] int NOT NULL,
    [count_charcoal_stove] int NOT NULL,
    [count_electric_stove] int NOT NULL,
    [count_gas_stove] int NOT NULL,
    [count_television] int NOT NULL,
    [count_computer_equipment] int NOT NULL,
    [count_satellite_dish] int NOT NULL,
    [count_generator] int NOT NULL,
    [count_solar_panel] int NOT NULL,
    [count_car] int NOT NULL,
    [count_motorcycle] int NOT NULL,
    [count_truck] int NOT NULL,
    [count_mini_bus] int NOT NULL,
    [count_tractor] int NOT NULL,
    [count_boat_motorized] int NOT NULL,
    [count_boat_non_monitorized] int NOT NULL,
    [access_to_services_primary_school_non_quranic] nvarchar(max) NULL,
    [access_to_services_primary_school_quranic] nvarchar(max) NULL,
    [access_to_services_time_to_reach_health_facility] nvarchar(max) NULL,
    [access_to_services_distance_health_facilitykm] float NOT NULL,
    [access_to_services_freq_mobile_clinic_visits] nvarchar(max) NULL,
    [key] nvarchar(max) NULL,
    CONSTRAINT [PK_WfpHouseholds] PRIMARY KEY ([Id])
);

CREATE TABLE [DataValidationExceptions] (
    [Id] int NOT NULL IDENTITY,
    [DataValidationRuleId] int NOT NULL,
    [CrfHouseholdId] int NULL,
    [CrfHouseholdMemberId] int NULL,
    [ExceptionValue] nvarchar(max) NULL,
    CONSTRAINT [PK_DataValidationExceptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataValidationExceptions_CrfHouseholdMembers_CrfHouseholdMemberId] FOREIGN KEY ([CrfHouseholdMemberId]) REFERENCES [CrfHouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataValidationExceptions_CrfHouseholds_CrfHouseholdId] FOREIGN KEY ([CrfHouseholdId]) REFERENCES [CrfHouseholds] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataValidationExceptions_DataValidationRules_DataValidationRuleId] FOREIGN KEY ([DataValidationRuleId]) REFERENCES [DataValidationRules] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [LocalizationResourceTranslations] (
    [Id] int NOT NULL IDENTITY,
    [ResourceId] int NOT NULL,
    [Language] nvarchar(max) NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_LocalizationResourceTranslations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LocalizationResourceTranslations_LocalizationResources_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [LocalizationResources] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [SystemCodeDetails] (
    [Id] int NOT NULL IDENTITY,
    [SystemCodeId] int NOT NULL,
    [Code] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [OrderNo] int NULL,
    CONSTRAINT [PK_SystemCodeDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId] FOREIGN KEY ([SystemCodeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [RoleProfiles] (
    [TaskId] int NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_RoleProfiles] PRIMARY KEY ([RoleId], [TaskId]),
    CONSTRAINT [FK_RoleProfiles_SystemTasks_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [SystemTasks] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedById] nvarchar(max) NULL,
    [AccessLevelId] int NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ReviewedOn] datetime2 NULL,
    [ReviewedById] nvarchar(max) NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoles_SystemCodeDetails_AccessLevelId] FOREIGN KEY ([AccessLevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey])
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [MiddleName] nvarchar(50) NULL,
    [LastName] nvarchar(50) NOT NULL,
    [LastActivityDate] datetime2 NULL,
    [Avatar] nvarchar(70) NULL,
    [CreatedById] nvarchar(max) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [DeactivateDate] datetime2 NULL,
    [LastPasswordChangedDate] datetime2 NULL,
    [Department] nvarchar(100) NULL,
    [Email] nvarchar(256) NOT NULL,
    [EmailConfirmed] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [ActivityDate] datetime2 NULL,
    [IsApproved] bit NOT NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    [IsLocked] bit NOT NULL,
    [LoginDate] datetime2 NULL,
    [ModifiedById] nvarchar(max) NULL,
    [ModifiedOn] datetime2 NULL,
    [PasswordChangedOn] datetime2 NULL,
    [PasswordHash] nvarchar(256) NULL,
    [PhoneNumber] nvarchar(12) NOT NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [SecurityStamp] nvarchar(256) NULL,
    [UserName] nvarchar(256) NOT NULL,
    [StaffNo] nvarchar(100) NULL,
    [NationalIdNo] nvarchar(12) NULL,
    [RoleId] nvarchar(450) NULL,
    [DistrictId] int NULL,
    [UserStateId] int NULL,
    [UserRegionId] int NULL,
    [RegistrationPointId] int NULL,
    [ExpiryDate] datetime2 NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUsers_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AspNetUsers_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AuditTrail] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NULL,
    [Date] datetime2 NOT NULL,
    [UserAgent] nvarchar(max) NULL,
    [RequestIpAddress] nvarchar(max) NULL,
    [ChangeType] nvarchar(max) NULL,
    [TableName] nvarchar(max) NULL,
    [RecordId] nvarchar(max) NULL,
    [OldValue] nvarchar(max) NULL,
    [NewValue] nvarchar(max) NULL,
    [PCName] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_AuditTrail] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AuditTrail_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DataBreaches] (
    [Id] int NOT NULL IDENTITY,
    [Description] nvarchar(max) NOT NULL,
    [Scope] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NULL,
    [CauseId] int NOT NULL,
    [ActionTaken] nvarchar(max) NULL,
    [NotifiedOn] datetime2 NULL,
    [NotificationMethodId] int NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ClosedOn] datetime2 NULL,
    [ClosedById] nvarchar(450) NULL,
    CONSTRAINT [PK_DataBreaches] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataBreaches_AspNetUsers_ClosedById] FOREIGN KEY ([ClosedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataBreaches_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataBreaches_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataBreaches_SystemCodeDetails_CauseId] FOREIGN KEY ([CauseId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataBreaches_SystemCodeDetails_NotificationMethodId] FOREIGN KEY ([NotificationMethodId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataBreaches_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DataSharingMatrices] (
    [Id] int NOT NULL IDENTITY,
    [PartnerTypeId] int NOT NULL,
    [DataRequestTypeId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_DataSharingMatrices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_DataRequestTypeId] FOREIGN KEY ([DataRequestTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_PartnerTypeId] FOREIGN KEY ([PartnerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Devices] (
    [Id] int NOT NULL IDENTITY,
    [SerialNumber] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [TypeId] int NOT NULL,
    [Number] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [BluetoothAddress] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [Blacklisted] bit NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Devices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Devices_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Devices_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Devices_SystemCodeDetails_TypeId] FOREIGN KEY ([TypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [FeedbackUpdates] (
    [Id] int NOT NULL IDENTITY,
    [RecordsCount] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [StatusChangedById] nvarchar(max) NULL,
    [DateStatusChanged] datetime2 NULL,
    [StatusChangeRemarks] nvarchar(max) NULL,
    [Processed] bit NOT NULL,
    [DateProcessed] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_FeedbackUpdates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FeedbackUpdates_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [GrievanceCategories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NULL,
    [SLA] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_GrievanceCategories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GrievanceCategories_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceCategories_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [GrievanceCategoryTasks] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [OrderNo] int NOT NULL,
    [Name] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_GrievanceCategoryTasks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HWSConstants] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NULL,
    [PMTParameterId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_HWSConstants] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HWSConstants_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HWSConstants_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HWSConstants_SystemCodeDetails_PMTParameterId] FOREIGN KEY ([PMTParameterId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Programmes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Programmes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Programmes_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Programmes_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [RegistrationPeriods] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [EffectiveDate] datetime2 NOT NULL,
    [StatusId] int NOT NULL,
    [RegistrationPoints] int NOT NULL,
    [Target] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_RegistrationPeriods] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationPeriods_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ScopeDataImports] (
    [Id] int NOT NULL IDENTITY,
    [FileTypeId] int NULL,
    [Records] int NULL,
    [WithExceptions] int NULL,
    [StatusId] int NULL,
    [EffectiveDate] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ScopeDataImports] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeDataImports_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_FileTypeId] FOREIGN KEY ([FileTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ScopeHouseholds] (
    [HouseholdNumber] nvarchar(450) NOT NULL,
    [ImportId] int NOT NULL,
    [ResidenceStatus] nvarchar(max) NULL,
    [Region] nvarchar(max) NULL,
    [District] nvarchar(max) NULL,
    [Village] nvarchar(max) NULL,
    [HouseholdSize] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ScopeHouseholds] PRIMARY KEY ([HouseholdNumber]),
    CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [States] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_States] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_States_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_States_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DataSharingMatrixDetails] (
    [Id] int NOT NULL IDENTITY,
    [DataSharingMatrixId] int NOT NULL,
    [DataRequestFormatId] int NOT NULL,
    CONSTRAINT [PK_DataSharingMatrixDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataSharingMatrixDetails_DataSharingMatrices_DataSharingMatrixId] FOREIGN KEY ([DataSharingMatrixId]) REFERENCES [DataSharingMatrices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataSharingMatrixDetails_SystemCodeDetails_DataRequestFormatId] FOREIGN KEY ([DataRequestFormatId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [FeedbackUpdateDetails] (
    [Id] int NOT NULL IDENTITY,
    [FeedbackUpdateId] int NOT NULL,
    [Srn] nvarchar(max) NULL,
    [ProgrammeCode] nvarchar(max) NULL,
    [ProgrammeName] nvarchar(max) NULL,
    [EnrolmentDate] datetime2 NOT NULL,
    [Benefits] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [FourthName] nvarchar(max) NULL,
    [Gender] nvarchar(max) NULL,
    [GeographicalLocation] nvarchar(max) NULL,
    [RegistrationDate] datetime2 NOT NULL,
    [ProcessResult] bit NOT NULL,
    [ErrorMessage] nvarchar(max) NULL,
    CONSTRAINT [PK_FeedbackUpdateDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FeedbackUpdateDetails_FeedbackUpdates_FeedbackUpdateId] FOREIGN KEY ([FeedbackUpdateId]) REFERENCES [FeedbackUpdates] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HWSWeights] (
    [Id] int NOT NULL IDENTITY,
    [HWSConstantId] int NOT NULL,
    [CategoryId] int NOT NULL,
    [Weight] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_HWSWeights] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HWSWeights_HWSConstants_HWSConstantId] FOREIGN KEY ([HWSConstantId]) REFERENCES [HWSConstants] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HWSWeights_SystemCodeDetails_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdSynchronizations] (
    [Id] int NOT NULL IDENTITY,
    [RegistrationPeriodId] int NOT NULL,
    [Households] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_HouseholdSynchronizations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdSynchronizations_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY ([RegistrationPeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [County] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [StateId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_County] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_County_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_County_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_County_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Regions] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [OtherName] nvarchar(max) NULL,
    [StateId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Regions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Regions_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Regions_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Regions_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Town] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [CountyId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Town] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Town_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Town_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Town_County_CountyId] FOREIGN KEY ([CountyId]) REFERENCES [County] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Districts] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [OtherName] nvarchar(max) NULL,
    [RegionId] int NULL,
    CONSTRAINT [PK_Districts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Districts_Regions_RegionId] FOREIGN KEY ([RegionId]) REFERENCES [Regions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Villages] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [TownId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Villages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Villages_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Villages_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Villages_Town_TownId] FOREIGN KEY ([TownId]) REFERENCES [Town] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Communities] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [DesignationId] int NULL,
    [DistrictId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Communities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Communities_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Communities_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Communities_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Communities_SystemCodeDetails_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Partners] (
    [Id] int NOT NULL IDENTITY,
    [PartnerName] nvarchar(max) NOT NULL,
    [PartnerTypeId] int NOT NULL,
    [RegistrationReasonId] int NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [DistrictId] int NOT NULL,
    [Telephone] nvarchar(12) NOT NULL,
    [Cellphone] nvarchar(12) NULL,
    [Email] nvarchar(max) NOT NULL,
    [ContactPersonName] nvarchar(max) NOT NULL,
    [ContactPersonDesignation] nvarchar(max) NOT NULL,
    [ContactPersonTelephone] nvarchar(12) NULL,
    [ContactPersonEmail] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [StatusChangedById] nvarchar(max) NULL,
    [DateStatusChanged] datetime2 NULL,
    [StatusChangeRemarks] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Partners] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Partners_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Partners_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Partners_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Partners_SystemCodeDetails_PartnerTypeId] FOREIGN KEY ([PartnerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Partners_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY ([RegistrationReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Partners_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VerificationVisits] (
    [Id] int NOT NULL IDENTITY,
    [RegistrationPeriodId] int NULL,
    [Households] int NULL,
    [Captured] int NULL,
    [DistrictId] int NULL,
    [RegionId] int NULL,
    [StateId] int NULL,
    [Notes] nvarchar(max) NULL,
    [StatusId] int NULL,
    [VerificationTypeId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_VerificationVisits] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VerificationVisits_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_Regions_RegionId] FOREIGN KEY ([RegionId]) REFERENCES [Regions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY ([RegistrationPeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_VerificationTypeId] FOREIGN KEY ([VerificationTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CommunityValidations] (
    [Id] int NOT NULL IDENTITY,
    [RegistrationPoints] int NOT NULL,
    [Households] int NOT NULL,
    [Rejected] int NOT NULL,
    [DistrictId] int NULL,
    [CommunityId] int NULL,
    [RegionId] int NULL,
    [StateId] int NULL,
    [Notes] nvarchar(max) NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_CommunityValidations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CommunityValidations_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_Regions_RegionId] FOREIGN KEY ([RegionId]) REFERENCES [Regions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidations_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DataRequests] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [DataFormatId] int NOT NULL,
    [Remarks] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [StatusChangedById] nvarchar(max) NULL,
    [DateStatusChanged] datetime2 NULL,
    [StatusChangeRemarks] nvarchar(max) NULL,
    [Processed] bit NOT NULL,
    [DateProcessed] datetime2 NULL,
    [FileName] nvarchar(max) NULL,
    [FilePassword] nvarchar(max) NULL,
    [DataTypeId] int NOT NULL,
    [DisplayParameters] nvarchar(max) NULL,
    [TargetHouseholds] int NULL,
    [HouseholdsQueryResults] int NOT NULL,
    [FilterParameters] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_DataRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataRequests_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataRequests_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataFormatId] FOREIGN KEY ([DataFormatId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataTypeId] FOREIGN KEY ([DataTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataRequests_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PartnerDocuments] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [DocumentTypeId] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_PartnerDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PartnerDocuments_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerDocuments_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PartnerUsers] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [UserId] nvarchar(max) NULL,
    [IsAdmin] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [Surname] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Telephone] nvarchar(max) NULL,
    CONSTRAINT [PK_PartnerUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PartnerUsers_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CommunityValidationLists] (
    [Id] int NOT NULL IDENTITY,
    [CommunityValidationId] int NOT NULL,
    [CommunityId] int NOT NULL,
    [Households] int NOT NULL,
    [Rejected] int NOT NULL,
    [StatusId] int NOT NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    [ApprovalRemarks] nvarchar(max) NULL,
    [SignedValidationList] nvarchar(max) NULL,
    CONSTRAINT [PK_CommunityValidationLists] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CommunityValidationLists_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationLists_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationLists_CommunityValidations_CommunityValidationId] FOREIGN KEY ([CommunityValidationId]) REFERENCES [CommunityValidations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationLists_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DataRequestDetails] (
    [Id] int NOT NULL IDENTITY,
    [DataRequestId] int NOT NULL,
    [DataField] nvarchar(max) NULL,
    [DataOperator] nvarchar(max) NULL,
    [DataValueOne] nvarchar(max) NULL,
    [DataValueTwo] nvarchar(max) NULL,
    CONSTRAINT [PK_DataRequestDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataRequestDetails_DataRequests_DataRequestId] FOREIGN KEY ([DataRequestId]) REFERENCES [DataRequests] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ChangeDocuments] (
    [Id] int NOT NULL IDENTITY,
    [ChangeId] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [CategoryId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ChangeDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChangeDocuments_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ChangeDocuments_SystemCodeDetails_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ChangeHistory] (
    [Id] int NOT NULL IDENTITY,
    [ChangeId] int NOT NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [CommunityId] int NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [IdentityTypeId] int NULL,
    [DateOfBirth] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ChangeHistory] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChangeHistory_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ChangeHistory_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ChangeHistory_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ChangeNotes] (
    [Id] int NOT NULL IDENTITY,
    [ChangeId] int NOT NULL,
    [CreatedById] nvarchar(450) NULL,
    [CreatedOn] datetime2 NULL,
    [Note] nvarchar(max) NULL,
    CONSTRAINT [PK_ChangeNotes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChangeNotes_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Changes] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [ChangeTypeId] int NOT NULL,
    [ReportedByTypeId] int NULL,
    [ReportedByName] nvarchar(max) NULL,
    [ReportedByIdNo] nvarchar(max) NULL,
    [ReportedByPhone] nvarchar(max) NULL,
    [ReportedBySexId] int NULL,
    [ReceivedBy] nvarchar(max) NULL,
    [ReceivedOn] datetime2 NOT NULL,
    [Designation] nvarchar(max) NULL,
    [RejectedById] nvarchar(max) NULL,
    [RejectedOn] datetime2 NULL,
    [HouseholdMemberId] int NULL,
    [DeceasedMemberId] int NULL,
    [UpdatedMemberId] int NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [IdentityTypeId] int NULL,
    [DateOfBirth] datetime2 NULL,
    [ReporterDistrictId] int NULL,
    [CommunityId] int NULL,
    [Reason] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [UpdatedCommunityId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Changes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Changes_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_Communities_UpdatedCommunityId] FOREIGN KEY ([UpdatedCommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_Districts_ReporterDistrictId] FOREIGN KEY ([ReporterDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_SystemCodeDetails_ChangeTypeId] FOREIGN KEY ([ChangeTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedBySexId] FOREIGN KEY ([ReportedBySexId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedByTypeId] FOREIGN KEY ([ReportedByTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Changes_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CommunityValidationListDetails] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [CommunityValidationListId] int NOT NULL,
    [StatusId] int NOT NULL,
    [ReasonId] int NULL,
    [ActionedOn] datetime2 NULL,
    [ActionedById] nvarchar(450) NULL,
    [Remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_CommunityValidationListDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CommunityValidationListDetails_AspNetUsers_ActionedById] FOREIGN KEY ([ActionedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationListDetails_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY ([CommunityValidationListId]) REFERENCES [CommunityValidationLists] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_ReasonId] FOREIGN KEY ([ReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [EnumeratorDevices] (
    [Id] int NOT NULL IDENTITY,
    [EnumeratorId] int NOT NULL,
    [DeviceId] int NOT NULL,
    [IssuedOn] datetime2 NOT NULL,
    [ToBeReturnedOn] datetime2 NOT NULL,
    [ReturnedOn] datetime2 NULL,
    [Remarks] nvarchar(max) NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_EnumeratorDevices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnumeratorDevices_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_EnumeratorDevices_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Enumerators] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [IdNumber] nvarchar(max) NULL,
    [Username] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(12) NULL,
    [Email] nvarchar(max) NULL,
    [PasswordHash] nvarchar(max) NULL,
    [IsSupervisor] bit NOT NULL,
    [LastLoginDate] datetime2 NULL,
    [LastActivityDate] datetime2 NULL,
    [AccessFailedCount] int NOT NULL,
    [IsActive] bit NOT NULL,
    [DeactivatedById] nvarchar(max) NULL,
    [DeactivatedOn] datetime2 NULL,
    [PasswordChangedOn] datetime2 NULL,
    [LockoutEnabled] bit NOT NULL,
    [LockoutEndDateUtc] datetime2 NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [IsApproved] bit NOT NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    [SupervisorId] int NULL,
    [RoleId] nvarchar(450) NULL,
    [RegistrationCentreId] int NULL,
    [AccessTypeId] int NULL,
    [UserId] nvarchar(450) NULL,
    [ExpiryDate] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Enumerators] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Enumerators_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_Enumerators_SupervisorId] FOREIGN KEY ([SupervisorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enumerators_SystemCodeDetails_AccessTypeId] FOREIGN KEY ([AccessTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [EnumeratorTestData] (
    [Id] int NOT NULL IDENTITY,
    [EnumeratorId] int NOT NULL,
    [Day] nvarchar(max) NULL,
    [Number] int NOT NULL,
    CONSTRAINT [PK_EnumeratorTestData] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EnumeratorTestData_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [RegistrationCentres] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [SupervisorId] int NULL,
    [StateId] int NULL,
    [DistrictId] int NULL,
    [IsActive] bit NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_RegistrationCentres] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RegistrationCentres_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationCentres_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationCentres_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationCentres_Enumerators_SupervisorId] FOREIGN KEY ([SupervisorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationCentres_States_StateId] FOREIGN KEY ([StateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Households] (
    [Id] int NOT NULL IDENTITY,
    [Srn] nvarchar(max) NULL,
    [RegistrationPeriodId] int NOT NULL,
    [RegistrationCentreId] int NOT NULL,
    [DistrictId] int NOT NULL,
    [CommunityId] int NULL,
    [IdentityTypeId] int NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [ApplicantId] int NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [OtherNames] nvarchar(max) NULL,
    [MotherFirstName] nvarchar(max) NULL,
    [MotherMiddleName] nvarchar(max) NULL,
    [MotherLastName] nvarchar(max) NULL,
    [MotherOtherNames] nvarchar(max) NULL,
    [IsApplicantHeadId] int NOT NULL,
    [PhoneNumber] nvarchar(12) NULL,
    [PhoneOwnershipId] int NULL,
    [OtherPhoneNumber] nvarchar(12) NULL,
    [Address] nvarchar(max) NULL,
    [GpsLongitude] nvarchar(max) NULL,
    [GpsLatitude] nvarchar(max) NULL,
    [SurveyConsentedId] int NULL,
    [SurveyLocation] nvarchar(max) NULL,
    [SurveyDate] datetime2 NULL,
    [IsActive] bit NOT NULL,
    [StatusId] int NULL,
    [RejectionReasonId] int NULL,
    [OtherRejectionReason] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [EnumeratorComments] nvarchar(max) NULL,
    [SupervisorComments] nvarchar(max) NULL,
    [EnumeratorId] int NULL,
    [TypeId] int NULL,
    [MembersCount] int NULL,
    [FailedCount] int NOT NULL,
    [RegistrationTimeSpan] time NULL,
    [Consent] nvarchar(max) NULL,
    [ConsentWithdrawn] bit NOT NULL,
    [ConsentWithdrawnOn] datetime2 NULL,
    [IdentificationPhoto] nvarchar(max) NULL,
    [WelfareScore] float NULL,
    [RefId] nvarchar(max) NULL,
    [ScopeHouseholdId] nvarchar(max) NULL,
    [DuplicateReasonId] int NULL,
    [IsApplicantHHMemberId] int NULL,
    [ApplicantRelationship] nvarchar(max) NULL,
    [HasAlternatePhoneId] int NULL,
    [AlternatePhoneOwnershipId] int NULL,
    [ResideInCommunityId] int NULL,
    [CommunityResidenceDurationId] int NULL,
    [ProgrammeRecipientType] nvarchar(max) NULL,
    [ScopeId] nvarchar(max) NULL,
    [PmtCategoryId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Households] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Households_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_RegistrationCentres_RegistrationCentreId] FOREIGN KEY ([RegistrationCentreId]) REFERENCES [RegistrationCentres] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY ([RegistrationPeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_AlternatePhoneOwnershipId] FOREIGN KEY ([AlternatePhoneOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_CommunityResidenceDurationId] FOREIGN KEY ([CommunityResidenceDurationId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_DuplicateReasonId] FOREIGN KEY ([DuplicateReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_HasAlternatePhoneId] FOREIGN KEY ([HasAlternatePhoneId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHHMemberId] FOREIGN KEY ([IsApplicantHHMemberId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHeadId] FOREIGN KEY ([IsApplicantHeadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_PhoneOwnershipId] FOREIGN KEY ([PhoneOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_RejectionReasonId] FOREIGN KEY ([RejectionReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_ResideInCommunityId] FOREIGN KEY ([ResideInCommunityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Households_SystemCodeDetails_SurveyConsentedId] FOREIGN KEY ([SurveyConsentedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [RegistrationPeriodCentres] (
    [Id] int NOT NULL IDENTITY,
    [PeriodId] int NOT NULL,
    [CentreId] int NOT NULL,
    [Target] int NOT NULL,
    CONSTRAINT [PK_RegistrationPeriodCentres] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationCentres_CentreId] FOREIGN KEY ([CentreId]) REFERENCES [RegistrationCentres] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId] FOREIGN KEY ([PeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdAssets] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [AssetId] int NOT NULL,
    [AssetTypeId] int NOT NULL,
    [AssetNumber] int NOT NULL,
    CONSTRAINT [PK_HouseholdAssets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdAssets_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdAssets_SystemCodeDetails_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdAssets_SystemCodes_AssetTypeId] FOREIGN KEY ([AssetTypeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdCharacteristics] (
    [HouseholdId] int NOT NULL,
    [HouseTypeId] int NOT NULL,
    [HouseTypeOther] nvarchar(max) NULL,
    [HouseOwnershipId] int NOT NULL,
    [HouseOwnershipOther] nvarchar(max) NULL,
    [IsNomadHouseholdId] int NULL,
    [IsIdpHouseholdId] int NULL,
    [IsLivingInIdpCampId] int NULL,
    [IsNonIdpLivingAroundCampId] int NULL,
    [IsHouseholdReturneeId] int NULL,
    [OriginStateId] int NULL,
    [OriginDistrictId] int NULL,
    [IdpCampId] int NULL,
    [ReturneeFromId] int NULL,
    [ReturneeStateId] int NULL,
    [ReturneeDistrictId] int NULL,
    [ReturneeCountryId] int NULL,
    [OtherReturneeCountry] nvarchar(max) NULL,
    [IsRefugeeId] int NULL,
    [RefugeeCountryId] int NULL,
    [OtherRefugeeCountry] nvarchar(max) NULL,
    [ChangeLivingArrangementId] int NULL,
    [WaterSourceId] int NOT NULL,
    [WaterSourceOther] nvarchar(max) NULL,
    [WaterSourceTimeId] int NULL,
    [ElectricitySourceId] int NOT NULL,
    [ElectricitySourceOther] nvarchar(max) NULL,
    [EnergySourceId] int NOT NULL,
    [EnergySourceOther] nvarchar(max) NULL,
    [HasToiletFacilityId] int NOT NULL,
    [HasToiletFacilityOther] nvarchar(max) NULL,
    [ToiletId] int NULL,
    [ToiletOther] nvarchar(max) NULL,
    [IsToiletFacilitySharedOtherId] int NULL,
    [ToiletFacilitySharedBy] int NULL,
    [NumberOfRooms] int NOT NULL,
    [RoofMaterialId] int NULL,
    [RoofOther] nvarchar(max) NULL,
    [FloorMaterialId] int NULL,
    [FloorOther] nvarchar(max) NULL,
    [HasLandAccessId] int NOT NULL,
    [TotalPlotsArea] int NULL,
    [UnitOfMeasureId] int NULL,
    [LandOwnershipId] int NULL,
    [LandOwnershipOther] nvarchar(max) NULL,
    [HasNonAgriculturalLandId] int NULL,
    [NonAgriculturalLandTotalPlotsArea] int NULL,
    [NonAgriculturalLandUnitOfMeasureId] int NULL,
    [HasRealEstateId] int NULL,
    [HouseHoldRaiseLivestockId] int NULL,
    [MainIncomeSourceId] int NULL,
    [OtherIncomeSources] nvarchar(max) NULL,
    [HeadOnLivestockMonthsAway] int NULL,
    [AnyMemberFishId] int NULL,
    CONSTRAINT [PK_HouseholdCharacteristics] PRIMARY KEY ([HouseholdId]),
    CONSTRAINT [FK_HouseholdCharacteristics_Districts_OriginDistrictId] FOREIGN KEY ([OriginDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_Districts_ReturneeDistrictId] FOREIGN KEY ([ReturneeDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_States_OriginStateId] FOREIGN KEY ([OriginStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_States_ReturneeStateId] FOREIGN KEY ([ReturneeStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId] FOREIGN KEY ([AnyMemberFishId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId] FOREIGN KEY ([ChangeLivingArrangementId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId] FOREIGN KEY ([ElectricitySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_EnergySourceId] FOREIGN KEY ([EnergySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_FloorMaterialId] FOREIGN KEY ([FloorMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasLandAccessId] FOREIGN KEY ([HasLandAccessId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId] FOREIGN KEY ([HasNonAgriculturalLandId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasRealEstateId] FOREIGN KEY ([HasRealEstateId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId] FOREIGN KEY ([HasToiletFacilityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId] FOREIGN KEY ([HouseHoldRaiseLivestockId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId] FOREIGN KEY ([HouseOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseTypeId] FOREIGN KEY ([HouseTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IdpCampId] FOREIGN KEY ([IdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId] FOREIGN KEY ([IsHouseholdReturneeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId] FOREIGN KEY ([IsIdpHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId] FOREIGN KEY ([IsLivingInIdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId] FOREIGN KEY ([IsNomadHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId] FOREIGN KEY ([IsNonIdpLivingAroundCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsRefugeeId] FOREIGN KEY ([IsRefugeeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId] FOREIGN KEY ([IsToiletFacilitySharedOtherId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LandOwnershipId] FOREIGN KEY ([LandOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId] FOREIGN KEY ([MainIncomeSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId] FOREIGN KEY ([NonAgriculturalLandUnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId] FOREIGN KEY ([RefugeeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId] FOREIGN KEY ([ReturneeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeFromId] FOREIGN KEY ([ReturneeFromId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RoofMaterialId] FOREIGN KEY ([RoofMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ToiletId] FOREIGN KEY ([ToiletId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId] FOREIGN KEY ([UnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceId] FOREIGN KEY ([WaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId] FOREIGN KEY ([WaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdDuplicates] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [DuplicateId] int NOT NULL,
    [ReasonId] int NOT NULL,
    CONSTRAINT [PK_HouseholdDuplicates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdDuplicates_Households_DuplicateId] FOREIGN KEY ([DuplicateId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdEnrolments] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [FourthName] nvarchar(max) NULL,
    [Gender] nvarchar(max) NULL,
    [GeographicalLocation] nvarchar(max) NULL,
    [RegistrationDate] datetime2 NOT NULL,
    [ProgrammeId] int NOT NULL,
    [EnrolmentDate] datetime2 NOT NULL,
    [FeedbackUpdateDetailId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_HouseholdEnrolments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdEnrolments_FeedbackUpdateDetails_FeedbackUpdateDetailId] FOREIGN KEY ([FeedbackUpdateDetailId]) REFERENCES [FeedbackUpdateDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdEnrolments_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdIncomes] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [IncomeTypeId] int NOT NULL,
    CONSTRAINT [PK_HouseholdIncomes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdIncomes_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdIncomes_SystemCodeDetails_IncomeTypeId] FOREIGN KEY ([IncomeTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdMembers] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [SerialNumber] nvarchar(max) NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [IdentityTypeId] int NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [OtherIdentityNumber] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [OtherNames] nvarchar(max) NULL,
    [MotherFirstName] nvarchar(max) NULL,
    [MotherMiddleName] nvarchar(max) NULL,
    [MotherLastName] nvarchar(max) NULL,
    [MotherOtherNames] nvarchar(max) NULL,
    [SexId] int NULL,
    [DateOfBirth] datetime2 NULL,
    [KnowsDOBId] int NULL,
    [AgeInYears] int NULL,
    [AgeInMonths] int NULL,
    [KnowsMonthOfBirthId] int NULL,
    [MonthOfBirthId] int NULL,
    [RelationshipId] int NULL,
    [RelationshipOther] nvarchar(max) NULL,
    [IsMotherResidentId] int NULL,
    [MotherSerialNumber] nvarchar(max) NULL,
    [MotherId] int NULL,
    [IsFatherResidentId] int NULL,
    [FatherSerialNumber] nvarchar(max) NULL,
    [FatherId] int NULL,
    [MaritalStatusId] int NULL,
    [StatusId] int NULL,
    [IsPregnantId] int NULL,
    [IsLactatingId] int NULL,
    [MemberCanReadId] int NULL,
    [MemberCanWriteId] int NULL,
    [IsAttendingSchoolId] int NULL,
    [CurrentSchoolLevelId] int NULL,
    [HasAttendedSchoolId] int NULL,
    [HighestSchoolLevelId] int NULL,
    [IsMalnutritionedId] int NULL,
    [HasReceivedTreatmentId] int NULL,
    [HasReceivedVaccineId] int NULL,
    [HasReceivedPreNatalCareId] int NULL,
    [HasDisabilityId] int NULL,
    [HasChronicIllnessId] int NULL,
    [HasHealthInsuranceId] int NULL,
    [HasWorkedInMonthId] int NULL,
    [MonthMainActivityId] int NULL,
    [SectorId] int NULL,
    [SectorOther] nvarchar(max) NULL,
    [IsJobSearchingId] int NULL,
    [IdentificationPhoto] nvarchar(max) NULL,
    CONSTRAINT [PK_HouseholdMembers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_FatherId] FOREIGN KEY ([FatherId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_MotherId] FOREIGN KEY ([MotherId]) REFERENCES [HouseholdMembers] ([Id]),
    CONSTRAINT [FK_HouseholdMembers_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId] FOREIGN KEY ([CurrentSchoolLevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasAttendedSchoolId] FOREIGN KEY ([HasAttendedSchoolId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasChronicIllnessId] FOREIGN KEY ([HasChronicIllnessId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId] FOREIGN KEY ([HasDisabilityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasHealthInsuranceId] FOREIGN KEY ([HasHealthInsuranceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId] FOREIGN KEY ([HasReceivedPreNatalCareId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId] FOREIGN KEY ([HasReceivedTreatmentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedVaccineId] FOREIGN KEY ([HasReceivedVaccineId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasWorkedInMonthId] FOREIGN KEY ([HasWorkedInMonthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HighestSchoolLevelId] FOREIGN KEY ([HighestSchoolLevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsAttendingSchoolId] FOREIGN KEY ([IsAttendingSchoolId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsFatherResidentId] FOREIGN KEY ([IsFatherResidentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsJobSearchingId] FOREIGN KEY ([IsJobSearchingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId] FOREIGN KEY ([IsLactatingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMalnutritionedId] FOREIGN KEY ([IsMalnutritionedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMotherResidentId] FOREIGN KEY ([IsMotherResidentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsPregnantId] FOREIGN KEY ([IsPregnantId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsDOBId] FOREIGN KEY ([KnowsDOBId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId] FOREIGN KEY ([KnowsMonthOfBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MaritalStatusId] FOREIGN KEY ([MaritalStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanReadId] FOREIGN KEY ([MemberCanReadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanWriteId] FOREIGN KEY ([MemberCanWriteId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthMainActivityId] FOREIGN KEY ([MonthMainActivityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthOfBirthId] FOREIGN KEY ([MonthOfBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_RelationshipId] FOREIGN KEY ([RelationshipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SectorId] FOREIGN KEY ([SectorId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SexId] FOREIGN KEY ([SexId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdMonthsAway] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [MonthId] int NOT NULL,
    CONSTRAINT [PK_HouseholdMonthsAway] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdMonthsAway_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMonthsAway_SystemCodeDetails_MonthId] FOREIGN KEY ([MonthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdServices] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [PrimarySchoolNearbyId] int NOT NULL,
    [QuranicSchoolNearById] int NULL,
    [HealthFacilityTravelTimeId] int NULL,
    [HealthFacilityDistance] int NULL,
    [ClinicFrequencyId] int NULL,
    CONSTRAINT [PK_HouseholdServices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdServices_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_ClinicFrequencyId] FOREIGN KEY ([ClinicFrequencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId] FOREIGN KEY ([HealthFacilityTravelTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId] FOREIGN KEY ([PrimarySchoolNearbyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_QuranicSchoolNearById] FOREIGN KEY ([QuranicSchoolNearById]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdUpdates] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [UpdateId] int NOT NULL,
    [RegistrationCentreId] int NULL,
    [StatusId] int NULL,
    [RejectionReasonId] int NULL,
    [OtherRejectionReason] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [EnumeratorId] int NULL,
    [WelfareScore] float NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_HouseholdUpdates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_Households_UpdateId] FOREIGN KEY ([UpdateId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_RegistrationCentres_RegistrationCentreId] FOREIGN KEY ([RegistrationCentreId]) REFERENCES [RegistrationCentres] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_RejectionReasonId] FOREIGN KEY ([RejectionReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HWSScores] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [HWSConstantId] int NOT NULL,
    [Score] decimal(18,2) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    CONSTRAINT [PK_HWSScores] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HWSScores_HWSConstants_HWSConstantId] FOREIGN KEY ([HWSConstantId]) REFERENCES [HWSConstants] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HWSScores_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [UsrHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [CommunityValidationListId] int NULL,
    [HouseholdId] int NOT NULL,
    [WelfareScore] decimal(18,2) NULL,
    CONSTRAINT [PK_UsrHouseholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY ([CommunityValidationListId]) REFERENCES [CommunityValidationLists] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_UsrHouseholds_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VerificationVisitHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [VerificationVisitId] int NOT NULL,
    [HouseholdId] int NOT NULL,
    [VerifiedHouseholdId] int NULL,
    [StatusId] int NOT NULL,
    [EnumeratorId] int NULL,
    CONSTRAINT [PK_VerificationVisitHouseholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VerificationVisitHouseholds_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisitHouseholds_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisitHouseholds_Households_VerifiedHouseholdId] FOREIGN KEY ([VerifiedHouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisitHouseholds_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VerificationVisitHouseholds_VerificationVisits_VerificationVisitId] FOREIGN KEY ([VerificationVisitId]) REFERENCES [VerificationVisits] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [HouseholdEnrolmentDetails] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdEnrolmentId] int NOT NULL,
    [BenefitName] nvarchar(max) NULL,
    [DateReceived] datetime2 NOT NULL,
    CONSTRAINT [PK_HouseholdEnrolmentDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdEnrolmentDetails_HouseholdEnrolments_HouseholdEnrolmentId] FOREIGN KEY ([HouseholdEnrolmentId]) REFERENCES [HouseholdEnrolments] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Grievances] (
    [Id] int NOT NULL IDENTITY,
    [GrievanceNumber] nvarchar(max) NULL,
    [ChannelId] int NULL,
    [DateReceived] datetime2 NULL,
    [ReceiverName] nvarchar(max) NULL,
    [ReceiverAddress] nvarchar(max) NULL,
    [ReceiverTelephone] nvarchar(max) NULL,
    [VillageId] int NULL,
    [GrievanceDescription] nvarchar(max) NULL,
    [AdmissibilityId] int NULL,
    [GrievanceCategoryId] int NULL,
    [DateResolved] datetime2 NULL,
    [ResolvedById] nvarchar(450) NULL,
    [ResolutionDetails] nvarchar(max) NULL,
    [FeedbackDate] datetime2 NULL,
    [FeedbackDetails] nvarchar(max) NULL,
    [FeedbackOutcomeId] int NULL,
    [DateClosed] datetime2 NULL,
    [ClosedById] nvarchar(450) NULL,
    [ClosureDetails] nvarchar(max) NULL,
    [RejectionReasonId] int NULL,
    [OtherRejectionReason] nvarchar(max) NULL,
    [StatusId] int NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [DocumentName] nvarchar(max) NULL,
    [SexId] int NULL,
    [NationalId] nvarchar(max) NULL,
    [ClaimantNationalId] nvarchar(max) NULL,
    [DistrictId] int NOT NULL,
    [IsAppeal] bit NOT NULL,
    [GrievanceId] int NULL,
    [HouseholdId] int NULL,
    [DocumentTypeId] int NULL,
    [ClaimantFullName] nvarchar(max) NULL,
    [ClaimantAddress] nvarchar(max) NULL,
    [ClaimantTelephone] nvarchar(max) NULL,
    [ClaimantGenderId] int NULL,
    [ClaimantTypeId] int NULL,
    [IsAnonymousId] int NULL,
    [IsUsrRegisteredId] int NULL,
    [HouseholdMemberId] int NULL,
    [ApprovedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [GrievanceTaskId] int NULL,
    [AllocationNotes] nvarchar(max) NULL,
    [AllocatedToId] nvarchar(450) NULL,
    [GrievanceStatusId] int NULL,
    [GrievanceCommunicationModeId] int NULL,
    [DateIncidentOccurred] datetime2 NULL,
    [ReasonId] int NULL,
    [Comments] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_Grievances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Grievances_AspNetUsers_AllocatedToId] FOREIGN KEY ([AllocatedToId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_AspNetUsers_ClosedById] FOREIGN KEY ([ClosedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_AspNetUsers_ResolvedById] FOREIGN KEY ([ResolvedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_Communities_VillageId] FOREIGN KEY ([VillageId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_AdmissibilityId] FOREIGN KEY ([AdmissibilityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY ([ClaimantGenderId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY ([ClaimantTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_FeedbackOutcomeId] FOREIGN KEY ([FeedbackOutcomeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCategoryId] FOREIGN KEY ([GrievanceCategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCommunicationModeId] FOREIGN KEY ([GrievanceCommunicationModeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceStatusId] FOREIGN KEY ([GrievanceStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY ([GrievanceTaskId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_IsAnonymousId] FOREIGN KEY ([IsAnonymousId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY ([IsUsrRegisteredId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_ReasonId] FOREIGN KEY ([ReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_RejectionReasonId] FOREIGN KEY ([RejectionReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_SexId] FOREIGN KEY ([SexId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Grievances_SystemCodes_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [MemberAgricultureActivities] (
    [HouseholdMemberId] int NOT NULL,
    [AgricultureActivityId] int NOT NULL,
    CONSTRAINT [PK_MemberAgricultureActivities] PRIMARY KEY ([HouseholdMemberId], [AgricultureActivityId]),
    CONSTRAINT [FK_MemberAgricultureActivities_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId] FOREIGN KEY ([AgricultureActivityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [GrievanceActions] (
    [Id] int NOT NULL IDENTITY,
    [GrievanceId] int NOT NULL,
    [ActionTypeId] int NOT NULL,
    [ResponsibleName] nvarchar(max) NULL,
    [ExpectedResolutionDate] datetime2 NULL,
    [Comments] nvarchar(max) NULL,
    [DateClaimantInformed] datetime2 NULL,
    [DocumentTypeId] int NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [AllocatedToId] nvarchar(450) NULL,
    [GrievanceTaskId] int NULL,
    [FeedbackOutcomeId] int NULL,
    [FeedbackDate] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_GrievanceActions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GrievanceActions_AspNetUsers_AllocatedToId] FOREIGN KEY ([AllocatedToId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceActions_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceActions_Grievances_GrievanceId] FOREIGN KEY ([GrievanceId]) REFERENCES [Grievances] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_ActionTypeId] FOREIGN KEY ([ActionTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY ([GrievanceTaskId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [GrievanceDetails] (
    [Id] int NOT NULL IDENTITY,
    [GrievanceId] int NOT NULL,
    [ClaimantFullName] nvarchar(max) NULL,
    [ClaimantAddress] nvarchar(max) NULL,
    [ClaimantTelephone] nvarchar(max) NULL,
    [ClaimantGenderId] int NOT NULL,
    [ClaimantTypeId] int NOT NULL,
    [IsAnonymousId] int NOT NULL,
    [IsUsrRegisteredId] int NOT NULL,
    [HouseholdId] int NULL,
    [HouseholdMemberId] int NULL,
    CONSTRAINT [PK_GrievanceDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GrievanceDetails_Grievances_GrievanceId] FOREIGN KEY ([GrievanceId]) REFERENCES [Grievances] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY ([ClaimantGenderId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY ([ClaimantTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsAnonymousId] FOREIGN KEY ([IsAnonymousId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY ([IsUsrRegisteredId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [GrievanceDocuments] (
    [Id] int NOT NULL IDENTITY,
    [GrievanceId] int NOT NULL,
    [GrievanceActionId] int NOT NULL,
    [DocumentTypeId] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_GrievanceDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_GrievanceDocuments_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDocuments_GrievanceActions_GrievanceActionId] FOREIGN KEY ([GrievanceActionId]) REFERENCES [GrievanceActions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDocuments_Grievances_GrievanceId] FOREIGN KEY ([GrievanceId]) REFERENCES [Grievances] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GrievanceDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE INDEX [IX_AspNetRoles_AccessLevelId] ON [AspNetRoles] ([AccessLevelId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE INDEX [IX_AspNetUsers_ApprovedById] ON [AspNetUsers] ([ApprovedById]);

CREATE INDEX [IX_AspNetUsers_DistrictId] ON [AspNetUsers] ([DistrictId]);

CREATE INDEX [IX_AspNetUsers_RoleId] ON [AspNetUsers] ([RoleId]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE INDEX [IX_AuditTrail_UserId] ON [AuditTrail] ([UserId]);

CREATE INDEX [IX_ChangeDocuments_CategoryId] ON [ChangeDocuments] ([CategoryId]);

CREATE INDEX [IX_ChangeDocuments_ChangeId] ON [ChangeDocuments] ([ChangeId]);

CREATE INDEX [IX_ChangeDocuments_CreatedById] ON [ChangeDocuments] ([CreatedById]);

CREATE INDEX [IX_ChangeHistory_ChangeId] ON [ChangeHistory] ([ChangeId]);

CREATE INDEX [IX_ChangeHistory_CommunityId] ON [ChangeHistory] ([CommunityId]);

CREATE INDEX [IX_ChangeHistory_CreatedById] ON [ChangeHistory] ([CreatedById]);

CREATE INDEX [IX_ChangeHistory_IdentityTypeId] ON [ChangeHistory] ([IdentityTypeId]);

CREATE INDEX [IX_ChangeNotes_ChangeId] ON [ChangeNotes] ([ChangeId]);

CREATE INDEX [IX_ChangeNotes_CreatedById] ON [ChangeNotes] ([CreatedById]);

CREATE INDEX [IX_Changes_ApprovedById] ON [Changes] ([ApprovedById]);

CREATE INDEX [IX_Changes_ChangeTypeId] ON [Changes] ([ChangeTypeId]);

CREATE INDEX [IX_Changes_CommunityId] ON [Changes] ([CommunityId]);

CREATE INDEX [IX_Changes_CreatedById] ON [Changes] ([CreatedById]);

CREATE INDEX [IX_Changes_DeceasedMemberId] ON [Changes] ([DeceasedMemberId]);

CREATE INDEX [IX_Changes_HouseholdId] ON [Changes] ([HouseholdId]);

CREATE INDEX [IX_Changes_HouseholdMemberId] ON [Changes] ([HouseholdMemberId]);

CREATE INDEX [IX_Changes_IdentityTypeId] ON [Changes] ([IdentityTypeId]);

CREATE INDEX [IX_Changes_ModifiedById] ON [Changes] ([ModifiedById]);

CREATE INDEX [IX_Changes_ReportedBySexId] ON [Changes] ([ReportedBySexId]);

CREATE INDEX [IX_Changes_ReportedByTypeId] ON [Changes] ([ReportedByTypeId]);

CREATE INDEX [IX_Changes_ReporterDistrictId] ON [Changes] ([ReporterDistrictId]);

CREATE INDEX [IX_Changes_StatusId] ON [Changes] ([StatusId]);

CREATE INDEX [IX_Changes_UpdatedCommunityId] ON [Changes] ([UpdatedCommunityId]);

CREATE INDEX [IX_Changes_UpdatedMemberId] ON [Changes] ([UpdatedMemberId]);

CREATE INDEX [IX_Communities_CreatedById] ON [Communities] ([CreatedById]);

CREATE INDEX [IX_Communities_DesignationId] ON [Communities] ([DesignationId]);

CREATE INDEX [IX_Communities_DistrictId] ON [Communities] ([DistrictId]);

CREATE INDEX [IX_Communities_ModifiedById] ON [Communities] ([ModifiedById]);

CREATE INDEX [IX_CommunityValidationListDetails_ActionedById] ON [CommunityValidationListDetails] ([ActionedById]);

CREATE INDEX [IX_CommunityValidationListDetails_CommunityValidationListId] ON [CommunityValidationListDetails] ([CommunityValidationListId]);

CREATE INDEX [IX_CommunityValidationListDetails_HouseholdId] ON [CommunityValidationListDetails] ([HouseholdId]);

CREATE INDEX [IX_CommunityValidationListDetails_ReasonId] ON [CommunityValidationListDetails] ([ReasonId]);

CREATE INDEX [IX_CommunityValidationListDetails_StatusId] ON [CommunityValidationListDetails] ([StatusId]);

CREATE INDEX [IX_CommunityValidationLists_ApprovedById] ON [CommunityValidationLists] ([ApprovedById]);

CREATE INDEX [IX_CommunityValidationLists_CommunityId] ON [CommunityValidationLists] ([CommunityId]);

CREATE INDEX [IX_CommunityValidationLists_CommunityValidationId] ON [CommunityValidationLists] ([CommunityValidationId]);

CREATE INDEX [IX_CommunityValidationLists_StatusId] ON [CommunityValidationLists] ([StatusId]);

CREATE INDEX [IX_CommunityValidations_ApprovedById] ON [CommunityValidations] ([ApprovedById]);

CREATE INDEX [IX_CommunityValidations_CommunityId] ON [CommunityValidations] ([CommunityId]);

CREATE INDEX [IX_CommunityValidations_CreatedById] ON [CommunityValidations] ([CreatedById]);

CREATE INDEX [IX_CommunityValidations_DistrictId] ON [CommunityValidations] ([DistrictId]);

CREATE INDEX [IX_CommunityValidations_RegionId] ON [CommunityValidations] ([RegionId]);

CREATE INDEX [IX_CommunityValidations_StateId] ON [CommunityValidations] ([StateId]);

CREATE INDEX [IX_CommunityValidations_StatusId] ON [CommunityValidations] ([StatusId]);

CREATE INDEX [IX_County_CreatedById] ON [County] ([CreatedById]);

CREATE INDEX [IX_County_ModifiedById] ON [County] ([ModifiedById]);

CREATE INDEX [IX_County_StateId] ON [County] ([StateId]);

CREATE INDEX [IX_DataBreaches_CauseId] ON [DataBreaches] ([CauseId]);

CREATE INDEX [IX_DataBreaches_ClosedById] ON [DataBreaches] ([ClosedById]);

CREATE INDEX [IX_DataBreaches_CreatedById] ON [DataBreaches] ([CreatedById]);

CREATE INDEX [IX_DataBreaches_ModifiedById] ON [DataBreaches] ([ModifiedById]);

CREATE INDEX [IX_DataBreaches_NotificationMethodId] ON [DataBreaches] ([NotificationMethodId]);

CREATE INDEX [IX_DataBreaches_StatusId] ON [DataBreaches] ([StatusId]);

CREATE INDEX [IX_DataRequestDetails_DataRequestId] ON [DataRequestDetails] ([DataRequestId]);

CREATE INDEX [IX_DataRequests_CreatedById] ON [DataRequests] ([CreatedById]);

CREATE INDEX [IX_DataRequests_DataFormatId] ON [DataRequests] ([DataFormatId]);

CREATE INDEX [IX_DataRequests_DataTypeId] ON [DataRequests] ([DataTypeId]);

CREATE INDEX [IX_DataRequests_PartnerId] ON [DataRequests] ([PartnerId]);

CREATE INDEX [IX_DataRequests_StatusId] ON [DataRequests] ([StatusId]);

CREATE INDEX [IX_DataSharingMatrices_CreatedById] ON [DataSharingMatrices] ([CreatedById]);

CREATE INDEX [IX_DataSharingMatrices_DataRequestTypeId] ON [DataSharingMatrices] ([DataRequestTypeId]);

CREATE INDEX [IX_DataSharingMatrices_ModifiedById] ON [DataSharingMatrices] ([ModifiedById]);

CREATE INDEX [IX_DataSharingMatrices_PartnerTypeId] ON [DataSharingMatrices] ([PartnerTypeId]);

CREATE INDEX [IX_DataSharingMatrixDetails_DataRequestFormatId] ON [DataSharingMatrixDetails] ([DataRequestFormatId]);

CREATE INDEX [IX_DataSharingMatrixDetails_DataSharingMatrixId] ON [DataSharingMatrixDetails] ([DataSharingMatrixId]);

CREATE INDEX [IX_DataValidationExceptions_CrfHouseholdId] ON [DataValidationExceptions] ([CrfHouseholdId]);

CREATE INDEX [IX_DataValidationExceptions_CrfHouseholdMemberId] ON [DataValidationExceptions] ([CrfHouseholdMemberId]);

CREATE INDEX [IX_DataValidationExceptions_DataValidationRuleId] ON [DataValidationExceptions] ([DataValidationRuleId]);

CREATE INDEX [IX_Devices_CreatedById] ON [Devices] ([CreatedById]);

CREATE INDEX [IX_Devices_ModifiedById] ON [Devices] ([ModifiedById]);

CREATE INDEX [IX_Devices_TypeId] ON [Devices] ([TypeId]);

CREATE INDEX [IX_Districts_RegionId] ON [Districts] ([RegionId]);

CREATE INDEX [IX_EnumeratorDevices_CreatedById] ON [EnumeratorDevices] ([CreatedById]);

CREATE INDEX [IX_EnumeratorDevices_DeviceId] ON [EnumeratorDevices] ([DeviceId]);

CREATE INDEX [IX_EnumeratorDevices_EnumeratorId] ON [EnumeratorDevices] ([EnumeratorId]);

CREATE INDEX [IX_EnumeratorDevices_ModifiedById] ON [EnumeratorDevices] ([ModifiedById]);

CREATE INDEX [IX_EnumeratorDevices_StatusId] ON [EnumeratorDevices] ([StatusId]);

CREATE INDEX [IX_Enumerators_AccessTypeId] ON [Enumerators] ([AccessTypeId]);

CREATE INDEX [IX_Enumerators_ApprovedById] ON [Enumerators] ([ApprovedById]);

CREATE INDEX [IX_Enumerators_CreatedById] ON [Enumerators] ([CreatedById]);

CREATE INDEX [IX_Enumerators_ModifiedById] ON [Enumerators] ([ModifiedById]);

CREATE INDEX [IX_Enumerators_RegistrationCentreId] ON [Enumerators] ([RegistrationCentreId]);

CREATE INDEX [IX_Enumerators_RoleId] ON [Enumerators] ([RoleId]);

CREATE INDEX [IX_Enumerators_SupervisorId] ON [Enumerators] ([SupervisorId]);

CREATE INDEX [IX_Enumerators_UserId] ON [Enumerators] ([UserId]);

CREATE INDEX [IX_EnumeratorTestData_EnumeratorId] ON [EnumeratorTestData] ([EnumeratorId]);

CREATE INDEX [IX_FeedbackUpdateDetails_FeedbackUpdateId] ON [FeedbackUpdateDetails] ([FeedbackUpdateId]);

CREATE INDEX [IX_FeedbackUpdates_CreatedById] ON [FeedbackUpdates] ([CreatedById]);

CREATE INDEX [IX_FeedbackUpdates_ModifiedById] ON [FeedbackUpdates] ([ModifiedById]);

CREATE INDEX [IX_FeedbackUpdates_StatusId] ON [FeedbackUpdates] ([StatusId]);

CREATE INDEX [IX_GrievanceActions_ActionTypeId] ON [GrievanceActions] ([ActionTypeId]);

CREATE INDEX [IX_GrievanceActions_AllocatedToId] ON [GrievanceActions] ([AllocatedToId]);

CREATE INDEX [IX_GrievanceActions_CreatedById] ON [GrievanceActions] ([CreatedById]);

CREATE INDEX [IX_GrievanceActions_DocumentTypeId] ON [GrievanceActions] ([DocumentTypeId]);

CREATE INDEX [IX_GrievanceActions_GrievanceId] ON [GrievanceActions] ([GrievanceId]);

CREATE INDEX [IX_GrievanceActions_GrievanceTaskId] ON [GrievanceActions] ([GrievanceTaskId]);

CREATE INDEX [IX_GrievanceCategories_CreatedById] ON [GrievanceCategories] ([CreatedById]);

CREATE INDEX [IX_GrievanceCategories_ModifiedById] ON [GrievanceCategories] ([ModifiedById]);

CREATE INDEX [IX_GrievanceCategoryTasks_CategoryId] ON [GrievanceCategoryTasks] ([CategoryId]);

CREATE INDEX [IX_GrievanceCategoryTasks_CreatedById] ON [GrievanceCategoryTasks] ([CreatedById]);

CREATE INDEX [IX_GrievanceCategoryTasks_ModifiedById] ON [GrievanceCategoryTasks] ([ModifiedById]);

CREATE INDEX [IX_GrievanceDetails_ClaimantGenderId] ON [GrievanceDetails] ([ClaimantGenderId]);

CREATE INDEX [IX_GrievanceDetails_ClaimantTypeId] ON [GrievanceDetails] ([ClaimantTypeId]);

CREATE INDEX [IX_GrievanceDetails_GrievanceId] ON [GrievanceDetails] ([GrievanceId]);

CREATE INDEX [IX_GrievanceDetails_HouseholdId] ON [GrievanceDetails] ([HouseholdId]);

CREATE INDEX [IX_GrievanceDetails_HouseholdMemberId] ON [GrievanceDetails] ([HouseholdMemberId]);

CREATE INDEX [IX_GrievanceDetails_IsAnonymousId] ON [GrievanceDetails] ([IsAnonymousId]);

CREATE INDEX [IX_GrievanceDetails_IsUsrRegisteredId] ON [GrievanceDetails] ([IsUsrRegisteredId]);

CREATE INDEX [IX_GrievanceDocuments_CreatedById] ON [GrievanceDocuments] ([CreatedById]);

CREATE INDEX [IX_GrievanceDocuments_DocumentTypeId] ON [GrievanceDocuments] ([DocumentTypeId]);

CREATE INDEX [IX_GrievanceDocuments_GrievanceActionId] ON [GrievanceDocuments] ([GrievanceActionId]);

CREATE INDEX [IX_GrievanceDocuments_GrievanceId] ON [GrievanceDocuments] ([GrievanceId]);

CREATE INDEX [IX_Grievances_AdmissibilityId] ON [Grievances] ([AdmissibilityId]);

CREATE INDEX [IX_Grievances_AllocatedToId] ON [Grievances] ([AllocatedToId]);

CREATE INDEX [IX_Grievances_ApprovedById] ON [Grievances] ([ApprovedById]);

CREATE INDEX [IX_Grievances_ChannelId] ON [Grievances] ([ChannelId]);

CREATE INDEX [IX_Grievances_ClaimantGenderId] ON [Grievances] ([ClaimantGenderId]);

CREATE INDEX [IX_Grievances_ClaimantTypeId] ON [Grievances] ([ClaimantTypeId]);

CREATE INDEX [IX_Grievances_ClosedById] ON [Grievances] ([ClosedById]);

CREATE INDEX [IX_Grievances_CreatedById] ON [Grievances] ([CreatedById]);

CREATE INDEX [IX_Grievances_DistrictId] ON [Grievances] ([DistrictId]);

CREATE INDEX [IX_Grievances_DocumentTypeId] ON [Grievances] ([DocumentTypeId]);

CREATE INDEX [IX_Grievances_FeedbackOutcomeId] ON [Grievances] ([FeedbackOutcomeId]);

CREATE INDEX [IX_Grievances_GrievanceCategoryId] ON [Grievances] ([GrievanceCategoryId]);

CREATE INDEX [IX_Grievances_GrievanceCommunicationModeId] ON [Grievances] ([GrievanceCommunicationModeId]);

CREATE INDEX [IX_Grievances_GrievanceStatusId] ON [Grievances] ([GrievanceStatusId]);

CREATE INDEX [IX_Grievances_GrievanceTaskId] ON [Grievances] ([GrievanceTaskId]);

CREATE INDEX [IX_Grievances_HouseholdId] ON [Grievances] ([HouseholdId]);

CREATE INDEX [IX_Grievances_HouseholdMemberId] ON [Grievances] ([HouseholdMemberId]);

CREATE INDEX [IX_Grievances_IsAnonymousId] ON [Grievances] ([IsAnonymousId]);

CREATE INDEX [IX_Grievances_IsUsrRegisteredId] ON [Grievances] ([IsUsrRegisteredId]);

CREATE INDEX [IX_Grievances_ModifiedById] ON [Grievances] ([ModifiedById]);

CREATE INDEX [IX_Grievances_ReasonId] ON [Grievances] ([ReasonId]);

CREATE INDEX [IX_Grievances_RejectionReasonId] ON [Grievances] ([RejectionReasonId]);

CREATE INDEX [IX_Grievances_ResolvedById] ON [Grievances] ([ResolvedById]);

CREATE INDEX [IX_Grievances_SexId] ON [Grievances] ([SexId]);

CREATE INDEX [IX_Grievances_StatusId] ON [Grievances] ([StatusId]);

CREATE INDEX [IX_Grievances_VillageId] ON [Grievances] ([VillageId]);

CREATE INDEX [IX_HouseholdAssets_AssetId] ON [HouseholdAssets] ([AssetId]);

CREATE INDEX [IX_HouseholdAssets_AssetTypeId] ON [HouseholdAssets] ([AssetTypeId]);

CREATE INDEX [IX_HouseholdAssets_HouseholdId] ON [HouseholdAssets] ([HouseholdId]);

CREATE INDEX [IX_HouseholdCharacteristics_AnyMemberFishId] ON [HouseholdCharacteristics] ([AnyMemberFishId]);

CREATE INDEX [IX_HouseholdCharacteristics_ChangeLivingArrangementId] ON [HouseholdCharacteristics] ([ChangeLivingArrangementId]);

CREATE INDEX [IX_HouseholdCharacteristics_ElectricitySourceId] ON [HouseholdCharacteristics] ([ElectricitySourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_EnergySourceId] ON [HouseholdCharacteristics] ([EnergySourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_FloorMaterialId] ON [HouseholdCharacteristics] ([FloorMaterialId]);

CREATE INDEX [IX_HouseholdCharacteristics_HasLandAccessId] ON [HouseholdCharacteristics] ([HasLandAccessId]);

CREATE INDEX [IX_HouseholdCharacteristics_HasNonAgriculturalLandId] ON [HouseholdCharacteristics] ([HasNonAgriculturalLandId]);

CREATE INDEX [IX_HouseholdCharacteristics_HasRealEstateId] ON [HouseholdCharacteristics] ([HasRealEstateId]);

CREATE INDEX [IX_HouseholdCharacteristics_HasToiletFacilityId] ON [HouseholdCharacteristics] ([HasToiletFacilityId]);

CREATE INDEX [IX_HouseholdCharacteristics_HouseHoldRaiseLivestockId] ON [HouseholdCharacteristics] ([HouseHoldRaiseLivestockId]);

CREATE INDEX [IX_HouseholdCharacteristics_HouseOwnershipId] ON [HouseholdCharacteristics] ([HouseOwnershipId]);

CREATE INDEX [IX_HouseholdCharacteristics_HouseTypeId] ON [HouseholdCharacteristics] ([HouseTypeId]);

CREATE INDEX [IX_HouseholdCharacteristics_IdpCampId] ON [HouseholdCharacteristics] ([IdpCampId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsHouseholdReturneeId] ON [HouseholdCharacteristics] ([IsHouseholdReturneeId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsIdpHouseholdId] ON [HouseholdCharacteristics] ([IsIdpHouseholdId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsLivingInIdpCampId] ON [HouseholdCharacteristics] ([IsLivingInIdpCampId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsNomadHouseholdId] ON [HouseholdCharacteristics] ([IsNomadHouseholdId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsNonIdpLivingAroundCampId] ON [HouseholdCharacteristics] ([IsNonIdpLivingAroundCampId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsRefugeeId] ON [HouseholdCharacteristics] ([IsRefugeeId]);

CREATE INDEX [IX_HouseholdCharacteristics_IsToiletFacilitySharedOtherId] ON [HouseholdCharacteristics] ([IsToiletFacilitySharedOtherId]);

CREATE INDEX [IX_HouseholdCharacteristics_LandOwnershipId] ON [HouseholdCharacteristics] ([LandOwnershipId]);

CREATE INDEX [IX_HouseholdCharacteristics_MainIncomeSourceId] ON [HouseholdCharacteristics] ([MainIncomeSourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId] ON [HouseholdCharacteristics] ([NonAgriculturalLandUnitOfMeasureId]);

CREATE INDEX [IX_HouseholdCharacteristics_OriginDistrictId] ON [HouseholdCharacteristics] ([OriginDistrictId]);

CREATE INDEX [IX_HouseholdCharacteristics_OriginStateId] ON [HouseholdCharacteristics] ([OriginStateId]);

CREATE INDEX [IX_HouseholdCharacteristics_RefugeeCountryId] ON [HouseholdCharacteristics] ([RefugeeCountryId]);

CREATE INDEX [IX_HouseholdCharacteristics_ReturneeCountryId] ON [HouseholdCharacteristics] ([ReturneeCountryId]);

CREATE INDEX [IX_HouseholdCharacteristics_ReturneeDistrictId] ON [HouseholdCharacteristics] ([ReturneeDistrictId]);

CREATE INDEX [IX_HouseholdCharacteristics_ReturneeFromId] ON [HouseholdCharacteristics] ([ReturneeFromId]);

CREATE INDEX [IX_HouseholdCharacteristics_ReturneeStateId] ON [HouseholdCharacteristics] ([ReturneeStateId]);

CREATE INDEX [IX_HouseholdCharacteristics_RoofMaterialId] ON [HouseholdCharacteristics] ([RoofMaterialId]);

CREATE INDEX [IX_HouseholdCharacteristics_ToiletId] ON [HouseholdCharacteristics] ([ToiletId]);

CREATE INDEX [IX_HouseholdCharacteristics_UnitOfMeasureId] ON [HouseholdCharacteristics] ([UnitOfMeasureId]);

CREATE INDEX [IX_HouseholdCharacteristics_WaterSourceId] ON [HouseholdCharacteristics] ([WaterSourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_WaterSourceTimeId] ON [HouseholdCharacteristics] ([WaterSourceTimeId]);

CREATE INDEX [IX_HouseholdDuplicates_DuplicateId] ON [HouseholdDuplicates] ([DuplicateId]);

CREATE INDEX [IX_HouseholdEnrolmentDetails_HouseholdEnrolmentId] ON [HouseholdEnrolmentDetails] ([HouseholdEnrolmentId]);

CREATE INDEX [IX_HouseholdEnrolments_CreatedById] ON [HouseholdEnrolments] ([CreatedById]);

CREATE INDEX [IX_HouseholdEnrolments_FeedbackUpdateDetailId] ON [HouseholdEnrolments] ([FeedbackUpdateDetailId]);

CREATE INDEX [IX_HouseholdEnrolments_HouseholdId] ON [HouseholdEnrolments] ([HouseholdId]);

CREATE INDEX [IX_HouseholdEnrolments_ModifiedById] ON [HouseholdEnrolments] ([ModifiedById]);

CREATE INDEX [IX_HouseholdEnrolments_ProgrammeId] ON [HouseholdEnrolments] ([ProgrammeId]);

CREATE INDEX [IX_HouseholdIncomes_HouseholdId] ON [HouseholdIncomes] ([HouseholdId]);

CREATE INDEX [IX_HouseholdIncomes_IncomeTypeId] ON [HouseholdIncomes] ([IncomeTypeId]);

CREATE INDEX [IX_HouseholdMembers_CurrentSchoolLevelId] ON [HouseholdMembers] ([CurrentSchoolLevelId]);

CREATE INDEX [IX_HouseholdMembers_FatherId] ON [HouseholdMembers] ([FatherId]);

CREATE INDEX [IX_HouseholdMembers_HasAttendedSchoolId] ON [HouseholdMembers] ([HasAttendedSchoolId]);

CREATE INDEX [IX_HouseholdMembers_HasChronicIllnessId] ON [HouseholdMembers] ([HasChronicIllnessId]);

CREATE INDEX [IX_HouseholdMembers_HasDisabilityId] ON [HouseholdMembers] ([HasDisabilityId]);

CREATE INDEX [IX_HouseholdMembers_HasHealthInsuranceId] ON [HouseholdMembers] ([HasHealthInsuranceId]);

CREATE INDEX [IX_HouseholdMembers_HasReceivedPreNatalCareId] ON [HouseholdMembers] ([HasReceivedPreNatalCareId]);

CREATE INDEX [IX_HouseholdMembers_HasReceivedTreatmentId] ON [HouseholdMembers] ([HasReceivedTreatmentId]);

CREATE INDEX [IX_HouseholdMembers_HasReceivedVaccineId] ON [HouseholdMembers] ([HasReceivedVaccineId]);

CREATE INDEX [IX_HouseholdMembers_HasWorkedInMonthId] ON [HouseholdMembers] ([HasWorkedInMonthId]);

CREATE INDEX [IX_HouseholdMembers_HighestSchoolLevelId] ON [HouseholdMembers] ([HighestSchoolLevelId]);

CREATE INDEX [IX_HouseholdMembers_HouseholdId] ON [HouseholdMembers] ([HouseholdId]);

CREATE INDEX [IX_HouseholdMembers_IdentityTypeId] ON [HouseholdMembers] ([IdentityTypeId]);

CREATE INDEX [IX_HouseholdMembers_IsAttendingSchoolId] ON [HouseholdMembers] ([IsAttendingSchoolId]);

CREATE INDEX [IX_HouseholdMembers_IsFatherResidentId] ON [HouseholdMembers] ([IsFatherResidentId]);

CREATE INDEX [IX_HouseholdMembers_IsJobSearchingId] ON [HouseholdMembers] ([IsJobSearchingId]);

CREATE INDEX [IX_HouseholdMembers_IsLactatingId] ON [HouseholdMembers] ([IsLactatingId]);

CREATE INDEX [IX_HouseholdMembers_IsMalnutritionedId] ON [HouseholdMembers] ([IsMalnutritionedId]);

CREATE INDEX [IX_HouseholdMembers_IsMotherResidentId] ON [HouseholdMembers] ([IsMotherResidentId]);

CREATE INDEX [IX_HouseholdMembers_IsPregnantId] ON [HouseholdMembers] ([IsPregnantId]);

CREATE INDEX [IX_HouseholdMembers_KnowsDOBId] ON [HouseholdMembers] ([KnowsDOBId]);

CREATE INDEX [IX_HouseholdMembers_KnowsMonthOfBirthId] ON [HouseholdMembers] ([KnowsMonthOfBirthId]);

CREATE INDEX [IX_HouseholdMembers_MaritalStatusId] ON [HouseholdMembers] ([MaritalStatusId]);

CREATE INDEX [IX_HouseholdMembers_MemberCanReadId] ON [HouseholdMembers] ([MemberCanReadId]);

CREATE INDEX [IX_HouseholdMembers_MemberCanWriteId] ON [HouseholdMembers] ([MemberCanWriteId]);

CREATE INDEX [IX_HouseholdMembers_MonthMainActivityId] ON [HouseholdMembers] ([MonthMainActivityId]);

CREATE INDEX [IX_HouseholdMembers_MonthOfBirthId] ON [HouseholdMembers] ([MonthOfBirthId]);

CREATE INDEX [IX_HouseholdMembers_MotherId] ON [HouseholdMembers] ([MotherId]);

CREATE INDEX [IX_HouseholdMembers_RelationshipId] ON [HouseholdMembers] ([RelationshipId]);

CREATE INDEX [IX_HouseholdMembers_SectorId] ON [HouseholdMembers] ([SectorId]);

CREATE INDEX [IX_HouseholdMembers_SexId] ON [HouseholdMembers] ([SexId]);

CREATE INDEX [IX_HouseholdMembers_StatusId] ON [HouseholdMembers] ([StatusId]);

CREATE INDEX [IX_HouseholdMonthsAway_HouseholdId] ON [HouseholdMonthsAway] ([HouseholdId]);

CREATE INDEX [IX_HouseholdMonthsAway_MonthId] ON [HouseholdMonthsAway] ([MonthId]);

CREATE INDEX [IX_Households_AlternatePhoneOwnershipId] ON [Households] ([AlternatePhoneOwnershipId]);

CREATE INDEX [IX_Households_ApprovedById] ON [Households] ([ApprovedById]);

CREATE INDEX [IX_Households_CommunityId] ON [Households] ([CommunityId]);

CREATE INDEX [IX_Households_CommunityResidenceDurationId] ON [Households] ([CommunityResidenceDurationId]);

CREATE INDEX [IX_Households_CreatedById] ON [Households] ([CreatedById]);

CREATE INDEX [IX_Households_DistrictId] ON [Households] ([DistrictId]);

CREATE INDEX [IX_Households_DuplicateReasonId] ON [Households] ([DuplicateReasonId]);

CREATE INDEX [IX_Households_EnumeratorId] ON [Households] ([EnumeratorId]);

CREATE INDEX [IX_Households_HasAlternatePhoneId] ON [Households] ([HasAlternatePhoneId]);

CREATE INDEX [IX_Households_IdentityTypeId] ON [Households] ([IdentityTypeId]);

CREATE INDEX [IX_Households_IsApplicantHeadId] ON [Households] ([IsApplicantHeadId]);

CREATE INDEX [IX_Households_IsApplicantHHMemberId] ON [Households] ([IsApplicantHHMemberId]);

CREATE INDEX [IX_Households_ModifiedById] ON [Households] ([ModifiedById]);

CREATE INDEX [IX_Households_PhoneOwnershipId] ON [Households] ([PhoneOwnershipId]);

CREATE INDEX [IX_Households_RegistrationCentreId] ON [Households] ([RegistrationCentreId]);

CREATE INDEX [IX_Households_RegistrationPeriodId] ON [Households] ([RegistrationPeriodId]);

CREATE INDEX [IX_Households_RejectionReasonId] ON [Households] ([RejectionReasonId]);

CREATE INDEX [IX_Households_ResideInCommunityId] ON [Households] ([ResideInCommunityId]);

CREATE INDEX [IX_Households_StatusId] ON [Households] ([StatusId]);

CREATE INDEX [IX_Households_SurveyConsentedId] ON [Households] ([SurveyConsentedId]);

CREATE INDEX [IX_HouseholdServices_ClinicFrequencyId] ON [HouseholdServices] ([ClinicFrequencyId]);

CREATE INDEX [IX_HouseholdServices_HealthFacilityTravelTimeId] ON [HouseholdServices] ([HealthFacilityTravelTimeId]);

CREATE INDEX [IX_HouseholdServices_HouseholdId] ON [HouseholdServices] ([HouseholdId]);

CREATE INDEX [IX_HouseholdServices_PrimarySchoolNearbyId] ON [HouseholdServices] ([PrimarySchoolNearbyId]);

CREATE INDEX [IX_HouseholdServices_QuranicSchoolNearById] ON [HouseholdServices] ([QuranicSchoolNearById]);

CREATE INDEX [IX_HouseholdSynchronizations_CreatedById] ON [HouseholdSynchronizations] ([CreatedById]);

CREATE INDEX [IX_HouseholdSynchronizations_RegistrationPeriodId] ON [HouseholdSynchronizations] ([RegistrationPeriodId]);

CREATE INDEX [IX_HouseholdUpdates_ApprovedById] ON [HouseholdUpdates] ([ApprovedById]);

CREATE INDEX [IX_HouseholdUpdates_CreatedById] ON [HouseholdUpdates] ([CreatedById]);

CREATE INDEX [IX_HouseholdUpdates_EnumeratorId] ON [HouseholdUpdates] ([EnumeratorId]);

CREATE INDEX [IX_HouseholdUpdates_HouseholdId] ON [HouseholdUpdates] ([HouseholdId]);

CREATE INDEX [IX_HouseholdUpdates_ModifiedById] ON [HouseholdUpdates] ([ModifiedById]);

CREATE INDEX [IX_HouseholdUpdates_RegistrationCentreId] ON [HouseholdUpdates] ([RegistrationCentreId]);

CREATE INDEX [IX_HouseholdUpdates_RejectionReasonId] ON [HouseholdUpdates] ([RejectionReasonId]);

CREATE INDEX [IX_HouseholdUpdates_StatusId] ON [HouseholdUpdates] ([StatusId]);

CREATE INDEX [IX_HouseholdUpdates_UpdateId] ON [HouseholdUpdates] ([UpdateId]);

CREATE INDEX [IX_HWSConstants_CreatedById] ON [HWSConstants] ([CreatedById]);

CREATE INDEX [IX_HWSConstants_ModifiedById] ON [HWSConstants] ([ModifiedById]);

CREATE INDEX [IX_HWSConstants_PMTParameterId] ON [HWSConstants] ([PMTParameterId]);

CREATE INDEX [IX_HWSScores_HouseholdId] ON [HWSScores] ([HouseholdId]);

CREATE INDEX [IX_HWSScores_HWSConstantId] ON [HWSScores] ([HWSConstantId]);

CREATE INDEX [IX_HWSWeights_CategoryId] ON [HWSWeights] ([CategoryId]);

CREATE INDEX [IX_HWSWeights_HWSConstantId] ON [HWSWeights] ([HWSConstantId]);

CREATE INDEX [IX_LocalizationResourceTranslations_ResourceId] ON [LocalizationResourceTranslations] ([ResourceId]);

CREATE INDEX [IX_MemberAgricultureActivities_AgricultureActivityId] ON [MemberAgricultureActivities] ([AgricultureActivityId]);

CREATE INDEX [IX_PartnerDocuments_CreatedById] ON [PartnerDocuments] ([CreatedById]);

CREATE INDEX [IX_PartnerDocuments_DocumentTypeId] ON [PartnerDocuments] ([DocumentTypeId]);

CREATE INDEX [IX_PartnerDocuments_PartnerId] ON [PartnerDocuments] ([PartnerId]);

CREATE INDEX [IX_Partners_CreatedById] ON [Partners] ([CreatedById]);

CREATE INDEX [IX_Partners_DistrictId] ON [Partners] ([DistrictId]);

CREATE INDEX [IX_Partners_ModifiedById] ON [Partners] ([ModifiedById]);

CREATE INDEX [IX_Partners_PartnerTypeId] ON [Partners] ([PartnerTypeId]);

CREATE INDEX [IX_Partners_RegistrationReasonId] ON [Partners] ([RegistrationReasonId]);

CREATE INDEX [IX_Partners_StatusId] ON [Partners] ([StatusId]);

CREATE INDEX [IX_PartnerUsers_PartnerId] ON [PartnerUsers] ([PartnerId]);

CREATE INDEX [IX_Programmes_CreatedById] ON [Programmes] ([CreatedById]);

CREATE INDEX [IX_Programmes_ModifiedById] ON [Programmes] ([ModifiedById]);

CREATE INDEX [IX_Regions_CreatedById] ON [Regions] ([CreatedById]);

CREATE INDEX [IX_Regions_ModifiedById] ON [Regions] ([ModifiedById]);

CREATE INDEX [IX_Regions_StateId] ON [Regions] ([StateId]);

CREATE INDEX [IX_RegistrationCentres_CreatedById] ON [RegistrationCentres] ([CreatedById]);

CREATE INDEX [IX_RegistrationCentres_DistrictId] ON [RegistrationCentres] ([DistrictId]);

CREATE INDEX [IX_RegistrationCentres_ModifiedById] ON [RegistrationCentres] ([ModifiedById]);

CREATE INDEX [IX_RegistrationCentres_StateId] ON [RegistrationCentres] ([StateId]);

CREATE INDEX [IX_RegistrationCentres_SupervisorId] ON [RegistrationCentres] ([SupervisorId]);

CREATE INDEX [IX_RegistrationPeriodCentres_CentreId] ON [RegistrationPeriodCentres] ([CentreId]);

CREATE INDEX [IX_RegistrationPeriodCentres_PeriodId] ON [RegistrationPeriodCentres] ([PeriodId]);

CREATE INDEX [IX_RegistrationPeriods_CreatedById] ON [RegistrationPeriods] ([CreatedById]);

CREATE INDEX [IX_RegistrationPeriods_ModifiedById] ON [RegistrationPeriods] ([ModifiedById]);

CREATE INDEX [IX_RegistrationPeriods_StatusId] ON [RegistrationPeriods] ([StatusId]);

CREATE INDEX [IX_RoleProfiles_TaskId] ON [RoleProfiles] ([TaskId]);

CREATE INDEX [IX_ScopeDataImports_ApprovedById] ON [ScopeDataImports] ([ApprovedById]);

CREATE INDEX [IX_ScopeDataImports_CreatedById] ON [ScopeDataImports] ([CreatedById]);

CREATE INDEX [IX_ScopeDataImports_FileTypeId] ON [ScopeDataImports] ([FileTypeId]);

CREATE INDEX [IX_ScopeDataImports_ModifiedById] ON [ScopeDataImports] ([ModifiedById]);

CREATE INDEX [IX_ScopeDataImports_StatusId] ON [ScopeDataImports] ([StatusId]);

CREATE INDEX [IX_ScopeHouseholds_ApprovedById] ON [ScopeHouseholds] ([ApprovedById]);

CREATE INDEX [IX_ScopeHouseholds_CreatedById] ON [ScopeHouseholds] ([CreatedById]);

CREATE INDEX [IX_ScopeHouseholds_ModifiedById] ON [ScopeHouseholds] ([ModifiedById]);

CREATE INDEX [IX_States_CreatedById] ON [States] ([CreatedById]);

CREATE INDEX [IX_States_ModifiedById] ON [States] ([ModifiedById]);

CREATE INDEX [IX_SystemCodeDetails_SystemCodeId] ON [SystemCodeDetails] ([SystemCodeId]);

CREATE INDEX [IX_SystemTasks_ParentId] ON [SystemTasks] ([ParentId]);

CREATE INDEX [IX_Town_CountyId] ON [Town] ([CountyId]);

CREATE INDEX [IX_Town_CreatedById] ON [Town] ([CreatedById]);

CREATE INDEX [IX_Town_ModifiedById] ON [Town] ([ModifiedById]);

CREATE INDEX [IX_UsrHouseholds_CommunityValidationListId] ON [UsrHouseholds] ([CommunityValidationListId]);

CREATE INDEX [IX_UsrHouseholds_HouseholdId] ON [UsrHouseholds] ([HouseholdId]);

CREATE INDEX [IX_VerificationVisitHouseholds_EnumeratorId] ON [VerificationVisitHouseholds] ([EnumeratorId]);

CREATE INDEX [IX_VerificationVisitHouseholds_HouseholdId] ON [VerificationVisitHouseholds] ([HouseholdId]);

CREATE INDEX [IX_VerificationVisitHouseholds_StatusId] ON [VerificationVisitHouseholds] ([StatusId]);

CREATE INDEX [IX_VerificationVisitHouseholds_VerificationVisitId] ON [VerificationVisitHouseholds] ([VerificationVisitId]);

CREATE INDEX [IX_VerificationVisitHouseholds_VerifiedHouseholdId] ON [VerificationVisitHouseholds] ([VerifiedHouseholdId]);

CREATE INDEX [IX_VerificationVisits_CreatedById] ON [VerificationVisits] ([CreatedById]);

CREATE INDEX [IX_VerificationVisits_DistrictId] ON [VerificationVisits] ([DistrictId]);

CREATE INDEX [IX_VerificationVisits_RegionId] ON [VerificationVisits] ([RegionId]);

CREATE INDEX [IX_VerificationVisits_RegistrationPeriodId] ON [VerificationVisits] ([RegistrationPeriodId]);

CREATE INDEX [IX_VerificationVisits_StateId] ON [VerificationVisits] ([StateId]);

CREATE INDEX [IX_VerificationVisits_StatusId] ON [VerificationVisits] ([StatusId]);

CREATE INDEX [IX_VerificationVisits_VerificationTypeId] ON [VerificationVisits] ([VerificationTypeId]);

CREATE INDEX [IX_Villages_CreatedById] ON [Villages] ([CreatedById]);

CREATE INDEX [IX_Villages_ModifiedById] ON [Villages] ([ModifiedById]);

CREATE INDEX [IX_Villages_TownId] ON [Villages] ([TownId]);

ALTER TABLE [AspNetUserClaims] ADD CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserLogins] ADD CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUserRoles] ADD CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ChangeDocuments] ADD CONSTRAINT [FK_ChangeDocuments_Changes_ChangeId] FOREIGN KEY ([ChangeId]) REFERENCES [Changes] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ChangeHistory] ADD CONSTRAINT [FK_ChangeHistory_Changes_ChangeId] FOREIGN KEY ([ChangeId]) REFERENCES [Changes] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ChangeNotes] ADD CONSTRAINT [FK_ChangeNotes_Changes_ChangeId] FOREIGN KEY ([ChangeId]) REFERENCES [Changes] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Changes] ADD CONSTRAINT [FK_Changes_HouseholdMembers_DeceasedMemberId] FOREIGN KEY ([DeceasedMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Changes] ADD CONSTRAINT [FK_Changes_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Changes] ADD CONSTRAINT [FK_Changes_HouseholdMembers_UpdatedMemberId] FOREIGN KEY ([UpdatedMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Changes] ADD CONSTRAINT [FK_Changes_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [CommunityValidationListDetails] ADD CONSTRAINT [FK_CommunityValidationListDetails_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [EnumeratorDevices] ADD CONSTRAINT [FK_EnumeratorDevices_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Enumerators] ADD CONSTRAINT [FK_Enumerators_RegistrationCentres_RegistrationCentreId] FOREIGN KEY ([RegistrationCentreId]) REFERENCES [RegistrationCentres] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240319075956_InitialMigration', N'9.0.4');

EXEC sp_rename N'[WfpHouseholds].[village]', N'Village', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[state]', N'State', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[region]', N'Region', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[key]', N'Key', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[district]', N'District', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_unit_of_land_measure]', N'SourcesOfIncomeUnitOfLandMeasure', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_raise_livestock]', N'SourcesOfIncomeRaiseLivestock', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_land_tenure]', N'SourcesOfIncomeLandTenure', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_hh_own_real_estate]', N'SourcesOfIncomeHHOwnRealEstate', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_hh_members_own_non_agric_land]', N'SourcesOfIncomeHHMembersOwnNonAgricLand', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_area_agric_land]', N'SourcesOfIncomeAreaAgricLand', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[sources_of_income_access_to_agric_land]', N'SourcesOfIncomeAccessToAgricLand', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[serial_no_in_individuals_sheet]', N'SerialNoInIndividualsSheet', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[registration_date]', N'RegistrationDate', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[programme_type]', N'ProgrammeType', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[no_of_members_in_hh]', N'NoOfMembersInHH', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[mobile_no_alternative]', N'MobileNoAlternative', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[main_mobile_no]', N'MainMobileNo', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[livelihood_no_months_hh_head_away]', N'LivelihoodNoMonthsHHHeadAway', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[livelihood_income_sources]', N'LivelihoodIncomeSources', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[livelihood_engage_fishing]', N'LivelihoodEngageFishing', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_toilet_type]', N'HousingToiletType', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_toilet_shared_with_other_hhs]', N'HousingToiletSharedWithOtherHHs', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_toilet_present]', N'HousingToiletPresent', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_rooms]', N'HousingRooms', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_roof_material]', N'HousingRoofMaterial', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_no_hh_sharing_toilet]', N'HousingNoHHSharingToilet', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_movement_months]', N'HousingMovementMonths', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_members_move]', N'HousingMembersMove', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_living_arrangement]', N'HousingLivingArrangement', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_lighting_source]', N'HousingLightingSource', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_housetype]', N'HousingHousetype', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_hh_returnee]', N'HousingHHReturnee', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_hh_in_idp_camp]', N'HousingHHInIdpCamp', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_hh_in_host_community]', N'HousingHHInHostCommunity', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_hh_an_idp_household]', N'HousingHHAnIdpHousehold', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_floor_material]', N'HousingFloorMaterial', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_energy_cooking]', N'HousingEnergyCooking', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[housing_drinking_water_source]', N'HousingDrinkingWaterSource', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[household_name]', N'HouseholdName', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[household_id]', N'HouseholdId', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[gps_location_Longitude]', N'GpsLocationLongitude', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[gps_location_Latitude]', N'GpsLocationLatitude', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[gps_location_Altitude]', N'GpsLocationAltitude', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_washing_machine]', N'CountWashingMachine', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_truck]', N'CountTruck', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_tractor]', N'CountTractor', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_television]', N'CountTelevision', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_solar_panel]', N'CountSolarPanel', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_satellite_dish]', N'CountSatelliteDish', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_refrigerator]', N'CountRefrigerator', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_motorcycle]', N'CountMotorcycle', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_mini_bus]', N'CountMiniBus', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_horses]', N'CountHorses', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_goats_sheep]', N'CountGoatsSheep', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_generator]', N'CountGenerator', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_gas_stove]', N'CountGasStove', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_electric_stove]', N'CountElectricStove', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_donkeys]', N'CountDonkeys', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_computer_equipment]', N'CountComputerEquipment', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_chikcen]', N'CountChicken', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_charcoal_stove]', N'CountCharcoalStove', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_cattle]', N'CountCattle', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_car]', N'CountCar', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_camels]', N'CountCamels', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_boat_non_monitorized]', N'CountBoatNonMonitorized', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_boat_motorized]', N'CountBoatMotorized', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[count_air_conditioner]', N'CountAirConditioner', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[consent_given]', N'ConsentGiven', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[applicant_is_head]', N'ApplicantIsHead', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[applicant_data_full_name]', N'ApplicantDataFullName', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[access_to_services_time_to_reach_health_facility]', N'AccessToServicesTimeToReachHealthFacility', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[access_to_services_primary_school_quranic]', N'AccessToServicesPrimarySchoolQuranic', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[access_to_services_primary_school_non_quranic]', N'AccessToServicesPrimarySchoolNonQuranic', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[access_to_services_freq_mobile_clinic_visits]', N'AccessToServicesFreqMobileClinicVisits', 'COLUMN';

EXEC sp_rename N'[WfpHouseholds].[access_to_services_distance_health_facilitykm]', N'AccessToServicesDistanceHealthFacilityKm', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[vaccination]', N'Vaccination', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[treatment]', N'Treatment', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[sex]', N'Sex', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[schooling]', N'Schooling', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[relationship]', N'Relationship', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[malnutrition]', N'Malnutrition', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[lactating]', N'Lactating', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[key]', N'Key', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[disability]', N'Disability', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[age]', N'Age', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[worked_last_7days]', N'WorkedLast7Days', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[willing_to_work_last7_days]', N'WillingToWorkLast7Days', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[third_member_name]', N'ThirdMemberName', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[serial_number_mother]', N'SerialNumberMother', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[serial_number_father]', N'SerialNumberFather', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[sector_last7days]', N'SectorLast7Days', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[second_member_name]', N'SecondMemberName', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[schooled_before]', N'SchooledBefore', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[pre_natal_care]', N'PreNatalCare', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[national_id_no]', N'NationalIdNo', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[mother_resides_in_HH]', N'MotherResidesInHH', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[mother_alive]', N'MotherAlive', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[member_serial_no]', N'MemberSerialNo', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[marital_status]', N'MaritalStatus', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[main_activity_last7days]', N'MainActivityLast7Days', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[level_of_schooling]', N'LevelOfSchooling', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[highest_education]', N'HighestEducation', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[health_insurance]', N'HealthInsurance', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[first_member_name]', N'FirstMemberName', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[father_resides_in_HH]', N'FatherResidesInHH', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[father_alive]', N'FatherAlive', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[date_of_birth]', N'DateOfBirth', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[chronic_illness]', N'ChronicIllness', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[can_write]', N'CanWrite', 'COLUMN';

EXEC sp_rename N'[WfpHouseholdMembers].[can_read]', N'CanRead', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[village]', N'Village', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[truck]', N'Truck', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[tractor]', N'Tractor', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[television]', N'Television', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[state]', N'State', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[refrigerator]', N'Refrigerator', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[motorcycle]', N'Motorcycle', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[horses]', N'Horses', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[generator]', N'Generator', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[donkeys]', N'Donkeys', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[district]', N'District', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[cattle]', N'Cattle', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[car]', N'Car', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[camels]', N'Camels', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[address]', N'Address', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[washing_machine]', N'WashingMachine', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[unit_of_land_measure]', N'UnitOfLandMeasure', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[unique_id_type_other]', N'UniqueIdTypeOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[unique_id_type]', N'UniqueIdType', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[third_name]', N'UniqueIdNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[state_IDP]', N'ThirdName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[solar_panel]', N'StateIdp', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[serial_no_in_individuals_sheet]', N'SolarPanel', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[second_name]', N'SerialNoInIndividualsSheet', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[scope_id]', N'SecondName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[satellite_dish]', N'ScopeId', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[returnee_state]', N'SatelliteDish', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[returnee_from]', N'ReturneeState', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[returnee_district]', N'ReturneeFrom', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[returnee_country_other]', N'ReturneeDistrict', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[returnee_country]', N'ReturneeCountryOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[resident_period]', N'ReturneeCountry', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[relationship_of_applicant]', N'ResidentPeriod', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[registration_date]', N'RelationshipOfApplicant', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[refugees_country_other]', N'RegistrationDate', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[refugees_country]', N'RefugeesCountryOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[refugee_status]', N'RefugeesCountry', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[raise_livestock]', N'RefugeeStatus', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[programme_recipient_type]', N'RaiseLivestock', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[onwer_alternative_phone_no]', N'ProgrammeRecipientType', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[no_of_members_in_hh]', N'NoOfMembersInHH', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[movement_months]', N'ParentKey', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[mini_bus]', N'OnwerAlternativePhoneNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[members_move]', N'MovementMonths', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[main_phone_no_owner]', N'MiniBus', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[main_phone_no]', N'MembersMove', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[livelihood_months_hh_head_away]', N'MainPhoneNoOwner', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[livelihood_main_income_source]', N'MainPhoneNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[livelihood_income_sources_other]', N'LivelihoodMonthsHhHeadAway', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[livelihood_income_sources]', N'LivelihoodMainIncomeSource', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[livelihood_engage_fishing]', N'LivelihoodIncomeSourcesOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[land_tenure_other]', N'LivelihoodIncomeSources', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[land_tenure]', N'LivelihoodEngageFishing', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[is_household_member]', N'LandTenureOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[is_hh_head]', N'LandTenure', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[is_a_resident]', N'IsHouseholdMember', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_toilet_type_other]', N'IsHHHead', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_toilet_type]', N'IsAResident', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_toilet_shared_with_other_hhs]', N'IdpCamp', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_toilet_present]', N'HousingToiletTypeOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_time_to_water_source]', N'HousingToiletType', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_rooms]', N'HousingToiletSharedWithOtherHhs', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_roof_material_other]', N'HousingToiletPresent', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_roof_material]', N'HousingTimeToWaterSource', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_living_arrangement_other]', N'HousingRooms', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_living_arrangement]', N'HousingRoofMaterialOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_lighting_source_other]', N'HousingRoofMaterial', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_lighting_source]', N'HousingLivingArrangementOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_housetype_other]', N'HousingLivingArrangement', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_housetype]', N'HousingLightingSourceOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_hh_sharing_toilet]', N'HousingLightingSource', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_floor_material_other]', N'HousingHousetypeOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_floor_material]', N'HousingHousetype', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_energy_cooking_other]', N'HousingHHSharingToilet', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_energy_cooking]', N'HousingFloorMaterialOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_drinking_water_source_other]', N'HousingFloorMaterial', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[housing_drinking_water_source]', N'HousingEnergyCookingOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_returnee]', N'HousingEnergyCooking', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_own_real_estate]', N'HousingDrinkingWaterSourceOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_members_own_non_agric_land]', N'HousingDrinkingWaterSource', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_in_idp_camp]', N'HasAlternativePhoneNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_in_host_community]', N'HHReturnee', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[hh_an_idp_household]', N'HHOwnRealEstate', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[has_alternative_phone_no]', N'HHMembersOwnNonAgricLand', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[gps_location_Longitude]', N'GpsLocationLongitude', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[gps_location_Latitude]', N'GpsLocationLatitude', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[gps_location_Altitude]', N'HHInIdpCamp', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[goats_sheep]', N'HHInHostCommunity', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[gas_stove]', N'HHAnIdpHousehold', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[fourth_name]', N'GpsLocationAltitude', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[first_name]', N'GoatsSheep', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[electric_stove]', N'GasStove', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[district_IDP]', N'FourthName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[declaration_third_name]', N'FirstName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[declaration_second_name]', N'ElectricStove', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[declaration_fourth_name]', N'DistrictIdp', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[declaration_first_name]', N'DeclarationThirdName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[consent_given]', N'DeclarationSecondName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[computer_equipment]', N'DeclarationFourthName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[chikcen]', N'DeclarationFirstName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[charcoal_stove]', N'ConsentGiven', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[boat_non_monitorized]', N'ComputerEquipment', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[boat_motorized]', N'Chicken', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[area_agric_land]', N'CharcoalStove', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[alternative_phone_no]', N'BoatNonMonitorized', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[air_conditioner]', N'BoatMotorized', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_services_time_to_reach_health_facility]', N'AreaAgricLand', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_services_primary_school_quranic]', N'AlternativePhoneNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_services_primary_school_non_quranic]', N'AirConditioner', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_services_freq_mobile_clinic_visits]', N'AccessToServicesTimeToReachHealthFacility', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_services_distance_health_facility]', N'AccessToServicesPrimarySchoolQuranic', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[access_to_agric_land]', N'AccessToServicesPrimarySchoolNonQuranic', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[Unique_ID_No]', N'AccessToServicesFreqMobileClinicVisits', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[PARENT_KEY]', N'AccessToServicesDistanceHealthFacility', 'COLUMN';

EXEC sp_rename N'[CrfHouseholds].[IDP_Camp]', N'AccessToAgricLand', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[vaccination]', N'Vaccination', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[treatment]', N'Treatment', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[sex]', N'Sex', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[pregnant]', N'Pregnant', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[malnutrition]', N'Malnutrition', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[lactating]', N'Lactating', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[disability]', N'Disability', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[worked_last_7days]', N'WorkedLast7Days', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[willing_to_work_last7_days]', N'WillingToWorkLast7Days', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[third_member_name]', N'ThirdMemberName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[serial_number_mother]', N'SerialNumberMother', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[serial_number_father]', N'SerialNumberFather', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[sector_last7days_other]', N'SectorLast7DaysOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[sector_last7days]', N'SectorLast7Days', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[second_member_name]', N'SecondMemberName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[schooling_currently]', N'SchoolingCurrently', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[schooled_before]', N'SchooledBefore', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[relationship_to_HoH_other]', N'RosterKey', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[relationship_to_HoH]', N'RelationshipToHoHOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[pre_natal_care]', N'RelationshipToHoH', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[other_id_type_other]', N'PreNatalCare', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[other_id_type_number]', N'ParentKey', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[other_id_type]', N'OtherIdTypeOther', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[national_id_no]', N'OtherIdTypeNumber', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[mother_resides_in_HH]', N'OtherIdType', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[member_serial_no]', N'NationalIdNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[marital_status]', N'MotherResidesInHH', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[main_activity_last7days]', N'MemberSerialNo', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[level_of_schooling]', N'MaritalStatus', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[know_exact_age]', N'MainActivityLast7Days', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[highest_education]', N'LevelOfSchooling', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[health_insurance]', N'KnowExactAge', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[fourth_member_name]', N'HoHMother4thName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[first_member_name]', N'HoHMother3rdName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[father_resides_in_HH]', N'HoHMother2ndName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[date_of_birth]', N'HoHMother1stName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[chronic_illness]', N'HighestEducation', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[can_write]', N'HealthInsurance', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[can_read]', N'FourthMemberName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[agriculture_types]', N'FirstMemberName', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[age_years]', N'FatherResidesInHH', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[age_in_months_less_than_1_yr]', N'DateOfBirth', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[ROSTER_KEY]', N'ChronicIllness', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[PARENT_KEY]', N'CanWrite', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[HoH_mother_4th_name]', N'CanRead', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[HoH_mother_3rd_name]', N'BirthMonth', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[HoH_mother_2nd_name]', N'AgricultureTypes', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[HoH_mother_1st_name]', N'AgeYears', 'COLUMN';

EXEC sp_rename N'[CrfHouseholdMembers].[Birth_month]', N'AgeInMonthsLessThan1Yr', 'COLUMN';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240319103129_MovingToPascalCase', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240416063101_UpdateMigrationsForJim', N'9.0.4');

ALTER TABLE [ScopeDataImports] ADD [CRFVersion] nvarchar(max) NULL;

ALTER TABLE [ScopeDataImports] ADD [Phase] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240717125152_AddingMigrationModuleChanges', N'9.0.4');

ALTER TABLE [HouseholdMembers] ADD [CRFVersion] nvarchar(max) NULL;

ALTER TABLE [HouseholdMembers] ADD [Phase] nvarchar(max) NULL;

ALTER TABLE [HouseholdMembers] ADD [RefId] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240718092616_AddingMemberChanges', N'9.0.4');

DROP INDEX [IX_HouseholdServices_HouseholdId] ON [HouseholdServices];

ALTER TABLE [Households] ADD [AppBuild] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [AppVersion] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [DeviceId] int NULL;

ALTER TABLE [Households] ADD [SupervisedOn] datetime2 NULL;

ALTER TABLE [Households] ADD [SupervisorId] int NULL;

CREATE TABLE [MemberFingerPrints] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdMemberId] int NOT NULL,
    [FingerPrintJPEGImage] nvarchar(max) NULL,
    [FingerPrintTemplate] nvarchar(max) NULL,
    [FingerPrintWSQImage] nvarchar(max) NULL,
    [HandTypeId] int NOT NULL,
    [FingerTypeId] int NOT NULL,
    CONSTRAINT [PK_MemberFingerPrints] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId] FOREIGN KEY ([FingerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_HandTypeId] FOREIGN KEY ([HandTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_HouseholdServices_HouseholdId] ON [HouseholdServices] ([HouseholdId]);

CREATE INDEX [IX_Households_DeviceId] ON [Households] ([DeviceId]);

CREATE INDEX [IX_Households_SupervisorId] ON [Households] ([SupervisorId]);

CREATE INDEX [IX_MemberFingerPrints_FingerTypeId] ON [MemberFingerPrints] ([FingerTypeId]);

CREATE INDEX [IX_MemberFingerPrints_HandTypeId] ON [MemberFingerPrints] ([HandTypeId]);

CREATE INDEX [IX_MemberFingerPrints_HouseholdMemberId] ON [MemberFingerPrints] ([HouseholdMemberId]);

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_Enumerators_SupervisorId] FOREIGN KEY ([SupervisorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723110240_SupervisorFeeddback', N'9.0.4');

DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'PhoneNumber');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [Households] ALTER COLUMN [PhoneNumber] nvarchar(15) NULL;

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'OtherPhoneNumber');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Households] ALTER COLUMN [OtherPhoneNumber] nvarchar(15) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723131421_SupervisorFeedbackUpdates', N'9.0.4');

ALTER TABLE [Households] ADD [CRFVersion] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [Phase] nvarchar(max) NULL;

ALTER TABLE [CrfHouseholds] ADD [Clean] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240729081026_MigrationsJUL292024Update', N'9.0.4');

EXEC sp_rename N'[HouseholdEnrolments].[Gender]', N'BenePhoneNumber', 'COLUMN';

EXEC sp_rename N'[FeedbackUpdateDetails].[Gender]', N'MemberSrn', 'COLUMN';

EXEC sp_rename N'[FeedbackUpdateDetails].[Benefits]', N'BenePhoneNumber', 'COLUMN';

ALTER TABLE [HouseholdEnrolments] ADD [GenderId] int NOT NULL DEFAULT 0;

ALTER TABLE [HouseholdEnrolmentDetails] ADD [Amount] decimal(18,2) NULL;

ALTER TABLE [HouseholdEnrolmentDetails] ADD [BenefitTypeId] int NOT NULL DEFAULT 0;

ALTER TABLE [FeedbackUpdateDetails] ADD [GenderId] int NOT NULL DEFAULT 0;

CREATE TABLE [FeedBackBenefits] (
    [Id] int NOT NULL IDENTITY,
    [DetailId] int NOT NULL,
    [BenefitTypeId] int NOT NULL,
    [Amount] decimal(18,2) NULL,
    [BenefitName] nvarchar(max) NULL,
    CONSTRAINT [PK_FeedBackBenefits] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FeedBackBenefits_FeedbackUpdateDetails_DetailId] FOREIGN KEY ([DetailId]) REFERENCES [FeedbackUpdateDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FeedBackBenefits_SystemCodeDetails_BenefitTypeId] FOREIGN KEY ([BenefitTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_HouseholdEnrolments_GenderId] ON [HouseholdEnrolments] ([GenderId]);

CREATE INDEX [IX_HouseholdEnrolmentDetails_BenefitTypeId] ON [HouseholdEnrolmentDetails] ([BenefitTypeId]);

CREATE INDEX [IX_FeedbackUpdateDetails_GenderId] ON [FeedbackUpdateDetails] ([GenderId]);

CREATE INDEX [IX_FeedBackBenefits_BenefitTypeId] ON [FeedBackBenefits] ([BenefitTypeId]);

CREATE INDEX [IX_FeedBackBenefits_DetailId] ON [FeedBackBenefits] ([DetailId]);

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId] FOREIGN KEY ([GenderId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdEnrolmentDetails] ADD CONSTRAINT [FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId] FOREIGN KEY ([BenefitTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdEnrolments] ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_GenderId] FOREIGN KEY ([GenderId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731072337_IBRUpdates', N'9.0.4');

ALTER TABLE [FeedbackUpdateDetails] ADD [BeneficiaryNo] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731072711_IBRUpdatesBenefits', N'9.0.4');

ALTER TABLE [HouseholdEnrolments] ADD [BeneficiaryNo] nvarchar(max) NULL;

ALTER TABLE [FeedBackBenefits] ADD [DateReceived] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731082212_IBRUpdatesBenefitsUpdates', N'9.0.4');

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FeedbackUpdateDetails]') AND [c].[name] = N'ProgrammeCode');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [FeedbackUpdateDetails] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [FeedbackUpdateDetails] DROP COLUMN [ProgrammeCode];

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FeedbackUpdateDetails]') AND [c].[name] = N'ProgrammeName');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [FeedbackUpdateDetails] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [FeedbackUpdateDetails] DROP COLUMN [ProgrammeName];

ALTER TABLE [FeedbackUpdateDetails] ADD [ProgrammeId] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731085848_IBRFeedBackDetailsUpdate', N'9.0.4');

CREATE INDEX [IX_FeedbackUpdateDetails_ProgrammeId] ON [FeedbackUpdateDetails] ([ProgrammeId]);

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_Programmes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [Programmes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731134649_IBRLatestFeedBackDetailsUpdate', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731135736_IBRProgrammeFeedBackDetailsUpdate', N'9.0.4');

ALTER TABLE [FeedbackUpdateDetails] DROP CONSTRAINT [FK_FeedbackUpdateDetails_Programmes_ProgrammeId];

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240731140746_IBRProgrammeFeedBackDetails', N'9.0.4');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240802175635_IndexesMigrations', N'9.0.4');

ALTER TABLE [CrfHouseholds] ADD [Migrated] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240806111109_CRFHouseholdsUpdates', N'9.0.4');

ALTER TABLE [FeedbackUpdateDetails] ADD [BiometricID] nvarchar(max) NULL;

ALTER TABLE [FeedbackUpdateDetails] ADD [DateofBirth] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [FeedbackUpdateDetails] ADD [DistrictId] nvarchar(max) NULL;

ALTER TABLE [FeedbackUpdateDetails] ADD [DistrictId1] int NULL;

ALTER TABLE [FeedbackUpdateDetails] ADD [EnrolmentStatusId] int NOT NULL DEFAULT 0;

ALTER TABLE [FeedbackUpdateDetails] ADD [IsHouseholdHead] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [FeedbackUpdateDetails] ADD [IsPersonwDisability] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE INDEX [IX_FeedbackUpdateDetails_DistrictId1] ON [FeedbackUpdateDetails] ([DistrictId1]);

CREATE INDEX [IX_FeedbackUpdateDetails_EnrolmentStatusId] ON [FeedbackUpdateDetails] ([EnrolmentStatusId]);

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_Districts_DistrictId1] FOREIGN KEY ([DistrictId1]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY ([EnrolmentStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240808084219_FeedbackAdditionalWork', N'9.0.4');

ALTER TABLE [HouseholdEnrolments] ADD [BiometricID] nvarchar(max) NULL;

ALTER TABLE [HouseholdEnrolments] ADD [DateofBirth] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [HouseholdEnrolments] ADD [DistrictId] nvarchar(max) NULL;

ALTER TABLE [HouseholdEnrolments] ADD [DistrictId1] int NULL;

ALTER TABLE [HouseholdEnrolments] ADD [EnrolmentStatusId] int NOT NULL DEFAULT 0;

ALTER TABLE [HouseholdEnrolments] ADD [IsHouseholdHead] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [HouseholdEnrolments] ADD [IsPersonwDisability] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE INDEX [IX_HouseholdEnrolments_DistrictId1] ON [HouseholdEnrolments] ([DistrictId1]);

CREATE INDEX [IX_HouseholdEnrolments_EnrolmentStatusId] ON [HouseholdEnrolments] ([EnrolmentStatusId]);

ALTER TABLE [HouseholdEnrolments] ADD CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId1] FOREIGN KEY ([DistrictId1]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdEnrolments] ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY ([EnrolmentStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240808092311_FeedbackEnrolmentUpdates', N'9.0.4');

ALTER TABLE [HouseholdEnrolments] DROP CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId1];

DROP INDEX [IX_HouseholdEnrolments_DistrictId1] ON [HouseholdEnrolments];

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdEnrolments]') AND [c].[name] = N'DistrictId1');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdEnrolments] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [HouseholdEnrolments] DROP COLUMN [DistrictId1];

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdEnrolments]') AND [c].[name] = N'DistrictId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdEnrolments] DROP CONSTRAINT [' + @var5 + '];');
UPDATE [HouseholdEnrolments] SET [DistrictId] = 0 WHERE [DistrictId] IS NULL;
ALTER TABLE [HouseholdEnrolments] ALTER COLUMN [DistrictId] int NOT NULL;
ALTER TABLE [HouseholdEnrolments] ADD DEFAULT 0 FOR [DistrictId];

CREATE INDEX [IX_HouseholdEnrolments_DistrictId] ON [HouseholdEnrolments] ([DistrictId]);

ALTER TABLE [HouseholdEnrolments] ADD CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240808141502_CompleteEnrolmentUpdates', N'9.0.4');

ALTER TABLE [HouseholdEnrolments] ADD [ExitReasonId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_HouseholdEnrolments_ExitReasonId] ON [HouseholdEnrolments] ([ExitReasonId]);

ALTER TABLE [HouseholdEnrolments] ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId] FOREIGN KEY ([ExitReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240809062805_EnrolmentReasons', N'9.0.4');

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdEnrolments]') AND [c].[name] = N'ExitReasonId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdEnrolments] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [HouseholdEnrolments] ALTER COLUMN [ExitReasonId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240809102621_EnrolmentReasonsModified', N'9.0.4');

CREATE TABLE [IDPs] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [DistrictId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_IDPs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IDPs_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_IDPs_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_IDPs_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_IDPs_CreatedById] ON [IDPs] ([CreatedById]);

CREATE INDEX [IX_IDPs_DistrictId] ON [IDPs] ([DistrictId]);

CREATE INDEX [IX_IDPs_ModifiedById] ON [IDPs] ([ModifiedById]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240816091343_IDPinfromation', N'9.0.4');

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DataRequests]') AND [c].[name] = N'FilterParameters');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [DataRequests] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [DataRequests] DROP COLUMN [FilterParameters];

CREATE TABLE [DataRequestFields] (
    [Id] int NOT NULL IDENTITY,
    [DataRequestId] int NOT NULL,
    [FieldName] nvarchar(max) NULL,
    [IsAllowed] bit NOT NULL,
    CONSTRAINT [PK_DataRequestFields] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataRequestFields_DataRequests_DataRequestId] FOREIGN KEY ([DataRequestId]) REFERENCES [DataRequests] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_DataRequestFields_DataRequestId] ON [DataRequestFields] ([DataRequestId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240816150504_DataRequestFields', N'9.0.4');

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DataRequests]') AND [c].[name] = N'DisplayParameters');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [DataRequests] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [DataRequests] DROP COLUMN [DisplayParameters];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240816151528_DataRequestFieldUpdated', N'9.0.4');

DROP TABLE [Programmes];

CREATE TABLE [PartnerProgrammes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [BeneficiaryTypeId] int NOT NULL,
    [BenefitTypeId] int NOT NULL,
    [ExitReasonId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_PartnerProgrammes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BeneficiaryTypeId] FOREIGN KEY ([BeneficiaryTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BenefitTypeId] FOREIGN KEY ([BenefitTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_ExitReasonId] FOREIGN KEY ([ExitReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_PartnerProgrammes_BeneficiaryTypeId] ON [PartnerProgrammes] ([BeneficiaryTypeId]);

CREATE INDEX [IX_PartnerProgrammes_BenefitTypeId] ON [PartnerProgrammes] ([BenefitTypeId]);

CREATE INDEX [IX_PartnerProgrammes_CreatedById] ON [PartnerProgrammes] ([CreatedById]);

CREATE INDEX [IX_PartnerProgrammes_ExitReasonId] ON [PartnerProgrammes] ([ExitReasonId]);

CREATE INDEX [IX_PartnerProgrammes_ModifiedById] ON [PartnerProgrammes] ([ModifiedById]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240819073607_PartnerProgrammes', N'9.0.4');

CREATE TABLE [DataRequestHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [DataRequestId] int NOT NULL,
    CONSTRAINT [PK_DataRequestHouseholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataRequestHouseholds_DataRequests_DataRequestId] FOREIGN KEY ([DataRequestId]) REFERENCES [DataRequests] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataRequestHouseholds_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_DataRequestHouseholds_DataRequestId] ON [DataRequestHouseholds] ([DataRequestId]);

CREATE INDEX [IX_DataRequestHouseholds_HouseholdId] ON [DataRequestHouseholds] ([HouseholdId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240822113753_DataRequestHouseholds', N'9.0.4');

ALTER TABLE [PartnerProgrammes] ADD [PaymentFrequencyId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_PartnerProgrammes_PaymentFrequencyId] ON [PartnerProgrammes] ([PaymentFrequencyId]);

ALTER TABLE [PartnerProgrammes] ADD CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId] FOREIGN KEY ([PaymentFrequencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240823055641_PaymentFrequency', N'9.0.4');

ALTER TABLE [PartnerProgrammes] ADD [PartnerId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_PartnerProgrammes_PartnerId] ON [PartnerProgrammes] ([PartnerId]);

ALTER TABLE [PartnerProgrammes] ADD CONSTRAINT [FK_PartnerProgrammes_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240823060109_PartnerDetails', N'9.0.4');

ALTER TABLE [DataRequests] ADD [DataRequestCode] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240823081942_DataRequestCodes', N'9.0.4');

DROP TABLE [LocalizationResourceTranslations];

DROP TABLE [LocalizationResources];

DROP INDEX [IX_Households_StatusId] ON [Households];

DROP INDEX [IX_HouseholdAssets_AssetTypeId] ON [HouseholdAssets];

DROP INDEX [IX_DataValidationExceptions_DataValidationRuleId] ON [DataValidationExceptions];

CREATE INDEX [IX_Households_StatusId_CommunityId] ON [Households] ([StatusId]) INCLUDE ([CommunityId]);

CREATE INDEX [IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate] ON [Households] ([TypeId]) INCLUDE ([RegistrationCentreId], [CommunityId], [SurveyDate], [StatusId]);

CREATE INDEX [IX_Households_WelfareScore] ON [Households] ([WelfareScore]);

CREATE INDEX [IX_HouseholdAssets_AssetTypeId_AssetId_AssetNumber] ON [HouseholdAssets] ([AssetTypeId], [HouseholdId]) INCLUDE ([AssetId], [AssetNumber]);

CREATE INDEX [IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdMemberId] ON [DataValidationExceptions] ([DataValidationRuleId]) INCLUDE ([CrfHouseholdMemberId]);

CREATE INDEX [IX_CrfHouseholdMembers_ImportId] ON [CrfHouseholdMembers] ([ImportId]);

ALTER TABLE [CrfHouseholdMembers] ADD CONSTRAINT [FK_CrfHouseholdMembers_ScopeDataImports_ImportId] FOREIGN KEY ([ImportId]) REFERENCES [ScopeDataImports] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240911081750_FeedbackUpdates', N'9.0.4');

DROP TABLE [AuditTrailTables];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240911082503_RemovedUnnecessaryTables', N'9.0.4');

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PartnerUsers]') AND [c].[name] = N'Telephone');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [PartnerUsers] DROP CONSTRAINT [' + @var9 + '];');
UPDATE [PartnerUsers] SET [Telephone] = N'' WHERE [Telephone] IS NULL;
ALTER TABLE [PartnerUsers] ALTER COLUMN [Telephone] nvarchar(12) NOT NULL;
ALTER TABLE [PartnerUsers] ADD DEFAULT N'' FOR [Telephone];

ALTER TABLE [Households] ADD [GpsAltitude] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241004044614_GeoLocationUpdates', N'9.0.4');

ALTER TABLE [Households] ADD [ApplicantConsentId] int NULL;

ALTER TABLE [Households] ADD [ApplicantConsentReasonId] int NULL;

ALTER TABLE [Households] ADD [ApplicantConsentReasonsOther] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [LostChildrenUnder5YearsId] int NULL;

ALTER TABLE [Households] ADD [NumberOfChildrenDied] int NULL;

ALTER TABLE [Households] ADD [NumberOfWomenDied] int NULL;

ALTER TABLE [Households] ADD [OtherCountryCode] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [WomanDiedDuringBirthId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [ApplicantConsentOther] nvarchar(max) NULL;

ALTER TABLE [HouseholdMembers] ADD [DisabilityTypeId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [MemberConsentId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [MemberConsentReasonId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [NominatedAsAlternateHHHeadId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [WorkedInOwnHouseholdFarmingId] int NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [DrySeasonWaterSourceId] int NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [DrySeasonWaterSourceOther] nvarchar(max) NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [DrySeasonWaterSourceTimeId] int NULL DEFAULT 0;

ALTER TABLE [HouseholdCharacteristics] ADD [LightingSourceId] int NULL DEFAULT 0;

ALTER TABLE [HouseholdCharacteristics] ADD [LightingSourceOther] nvarchar(max) NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [WallTypeId] int NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [WallTypeOther] nvarchar(max) NULL;

CREATE INDEX [IX_Households_ApplicantConsentId] ON [Households] ([ApplicantConsentId]);

CREATE INDEX [IX_Households_ApplicantConsentReasonId] ON [Households] ([ApplicantConsentReasonId]);

CREATE INDEX [IX_Households_LostChildrenUnder5YearsId] ON [Households] ([LostChildrenUnder5YearsId]);

CREATE INDEX [IX_Households_WomanDiedDuringBirthId] ON [Households] ([WomanDiedDuringBirthId]);

CREATE INDEX [IX_HouseholdMembers_DisabilityTypeId] ON [HouseholdMembers] ([DisabilityTypeId]);

CREATE INDEX [IX_HouseholdMembers_MemberConsentId] ON [HouseholdMembers] ([MemberConsentId]);

CREATE INDEX [IX_HouseholdMembers_MemberConsentReasonId] ON [HouseholdMembers] ([MemberConsentReasonId]);

CREATE INDEX [IX_HouseholdMembers_NominatedAsAlternateHHHeadId] ON [HouseholdMembers] ([NominatedAsAlternateHHHeadId]);

CREATE INDEX [IX_HouseholdMembers_WorkedInOwnHouseholdFarmingId] ON [HouseholdMembers] ([WorkedInOwnHouseholdFarmingId]);

CREATE INDEX [IX_HouseholdCharacteristics_DrySeasonWaterSourceId] ON [HouseholdCharacteristics] ([DrySeasonWaterSourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_DrySeasonWaterSourceTimeId] ON [HouseholdCharacteristics] ([DrySeasonWaterSourceTimeId]);

CREATE INDEX [IX_HouseholdCharacteristics_LightingSourceId] ON [HouseholdCharacteristics] ([LightingSourceId]);

CREATE INDEX [IX_HouseholdCharacteristics_WallTypeId] ON [HouseholdCharacteristics] ([WallTypeId]);

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId] FOREIGN KEY ([DrySeasonWaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId] FOREIGN KEY ([DrySeasonWaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LightingSourceId] FOREIGN KEY ([LightingSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WallTypeId] FOREIGN KEY ([WallTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId] FOREIGN KEY ([DisabilityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentId] FOREIGN KEY ([MemberConsentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentReasonId] FOREIGN KEY ([MemberConsentReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId] FOREIGN KEY ([NominatedAsAlternateHHHeadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId] FOREIGN KEY ([WorkedInOwnHouseholdFarmingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentId] FOREIGN KEY ([ApplicantConsentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentReasonId] FOREIGN KEY ([ApplicantConsentReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodeDetails_LostChildrenUnder5YearsId] FOREIGN KEY ([LostChildrenUnder5YearsId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodeDetails_WomanDiedDuringBirthId] FOREIGN KEY ([WomanDiedDuringBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241004131200_CRF12Updates', N'9.0.4');

ALTER TABLE [Households] ADD [UniqueId] nvarchar(max) NULL;

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdCharacteristics]') AND [c].[name] = N'LightingSourceId');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [HouseholdCharacteristics] ALTER COLUMN [LightingSourceId] int NULL;

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdCharacteristics]') AND [c].[name] = N'DrySeasonWaterSourceTimeId');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [HouseholdCharacteristics] ALTER COLUMN [DrySeasonWaterSourceTimeId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241014164012_AddingUniqueIdColmn', N'9.0.4');

ALTER TABLE [HouseholdMembers] ADD [MemberUniqueId] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241015074326_MemberUniqueId', N'9.0.4');

ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId];

DROP INDEX [IX_HouseholdCharacteristics_HasToiletFacilityId] ON [HouseholdCharacteristics];

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdCharacteristics]') AND [c].[name] = N'HasToiletFacilityId');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [HouseholdCharacteristics] DROP COLUMN [HasToiletFacilityId];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241016091136_RemovingHasToiletFacilityId', N'9.0.4');

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HWSWeights]') AND [c].[name] = N'Weight');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [HWSWeights] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [HWSWeights] ALTER COLUMN [Weight] real NOT NULL;

CREATE TABLE [Smses] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [Code] nvarchar(max) NULL,
    [Message] nvarchar(max) NULL,
    [AllowedTags] nvarchar(max) NULL,
    CONSTRAINT [PK_Smses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Smses_SystemCodeDetails_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Smses_CategoryId] ON [Smses] ([CategoryId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241107134558_HWWeightsChanges', N'9.0.4');

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HWSScores]') AND [c].[name] = N'Score');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [HWSScores] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [HWSScores] ALTER COLUMN [Score] real NOT NULL;

ALTER TABLE [HouseholdCharacteristics] ADD [YearsDisplacedId] int NULL;

CREATE INDEX [IX_HouseholdCharacteristics_YearsDisplacedId] ON [HouseholdCharacteristics] ([YearsDisplacedId]);

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId] FOREIGN KEY ([YearsDisplacedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241108123047_NewQuestionsUpdates', N'9.0.4');

ALTER TABLE [DataRequests] ADD [CRFFormatTypeId] int NULL;

ALTER TABLE [DataRequests] ADD [DataUrgencyId] int NULL;

ALTER TABLE [DataRequests] ADD [ExludePreviousHouseholdsId] int NULL;

ALTER TABLE [DataRequests] ADD [WelfareScore] float NULL;

ALTER TABLE [DataRequests] ADD [WelfareScore2] float NULL;

ALTER TABLE [DataRequests] ADD [WelfareScoreExpressionId] int NULL;

CREATE INDEX [IX_DataRequests_CRFFormatTypeId] ON [DataRequests] ([CRFFormatTypeId]);

CREATE INDEX [IX_DataRequests_DataUrgencyId] ON [DataRequests] ([DataUrgencyId]);

CREATE INDEX [IX_DataRequests_ExludePreviousHouseholdsId] ON [DataRequests] ([ExludePreviousHouseholdsId]);

CREATE INDEX [IX_DataRequests_WelfareScoreExpressionId] ON [DataRequests] ([WelfareScoreExpressionId]);

ALTER TABLE [DataRequests] ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_CRFFormatTypeId] FOREIGN KEY ([CRFFormatTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [DataRequests] ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataUrgencyId] FOREIGN KEY ([DataUrgencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [DataRequests] ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId] FOREIGN KEY ([ExludePreviousHouseholdsId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [DataRequests] ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId] FOREIGN KEY ([WelfareScoreExpressionId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241115152012_DataRequestEnhancements', N'9.0.4');

ALTER TABLE [FeedbackUpdateDetails] ADD CONSTRAINT [FK_FeedbackUpdateDetails_PartnerProgrammes_ProgrammeId] FOREIGN KEY ([ProgrammeId]) REFERENCES [PartnerProgrammes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241128113257_FeedbackDetailsUpdate', N'9.0.4');

ALTER TABLE [SystemSettings] ADD [MaxValue] nvarchar(max) NULL;

ALTER TABLE [SystemSettings] ADD [MinValue] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129064602_SystemSettingsUpdated', N'9.0.4');

CREATE TABLE [RegistrationPlanPerformances] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [ColorCode] nvarchar(max) NULL,
    [RegistrationPeriodId] int NOT NULL,
    [MinValue] nvarchar(max) NULL,
    [MaxValue] nvarchar(max) NULL,
    CONSTRAINT [PK_RegistrationPlanPerformances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RegistrationPlanPerformances_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY ([RegistrationPeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_RegistrationPlanPerformances_RegistrationPeriodId] ON [RegistrationPlanPerformances] ([RegistrationPeriodId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129074149_RegistrationPlanPerformances', N'9.0.4');

ALTER TABLE [RegistrationPlanPerformances] ADD [CreatedById] nvarchar(450) NULL;

ALTER TABLE [RegistrationPlanPerformances] ADD [CreatedOn] datetime2 NULL;

ALTER TABLE [RegistrationPlanPerformances] ADD [ModifiedById] nvarchar(450) NULL;

ALTER TABLE [RegistrationPlanPerformances] ADD [ModifiedOn] datetime2 NULL;

CREATE INDEX [IX_RegistrationPlanPerformances_CreatedById] ON [RegistrationPlanPerformances] ([CreatedById]);

CREATE INDEX [IX_RegistrationPlanPerformances_ModifiedById] ON [RegistrationPlanPerformances] ([ModifiedById]);

ALTER TABLE [RegistrationPlanPerformances] ADD CONSTRAINT [FK_RegistrationPlanPerformances_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [RegistrationPlanPerformances] ADD CONSTRAINT [FK_RegistrationPlanPerformances_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129074707_RegistrationPlanPerformancesUpdates', N'9.0.4');

ALTER TABLE [Devices] ADD [LactActivityDate] datetime2 NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241202072150_DeviceActivity', N'9.0.4');

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegistrationPlanPerformances]') AND [c].[name] = N'ColorCode');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [RegistrationPlanPerformances] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [RegistrationPlanPerformances] DROP COLUMN [ColorCode];

ALTER TABLE [RegistrationPlanPerformances] ADD [ColorCodeId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_RegistrationPlanPerformances_ColorCodeId] ON [RegistrationPlanPerformances] ([ColorCodeId]);

ALTER TABLE [RegistrationPlanPerformances] ADD CONSTRAINT [FK_RegistrationPlanPerformances_SystemCodeDetails_ColorCodeId] FOREIGN KEY ([ColorCodeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241206141711_RegistrationsPerformance', N'9.0.4');

ALTER TABLE [Enumerators] ADD [UserTypeId] int NULL;

CREATE INDEX [IX_Enumerators_UserTypeId] ON [Enumerators] ([UserTypeId]);

ALTER TABLE [Enumerators] ADD CONSTRAINT [FK_Enumerators_SystemCodeDetails_UserTypeId] FOREIGN KEY ([UserTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241210072528_EnumeratorUserType', N'9.0.4');

ALTER TABLE [MemberFingerPrints] ADD [ThirdPartyHouseholdMemberId] int NULL;

ALTER TABLE [MemberAgricultureActivities] ADD [ThirdPartyHouseholdMemberId] int NULL;

ALTER TABLE [HouseholdMonthsAway] ADD [ThirdPartyHouseholdId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [ThirdPartyHouseholdId] int NULL;

ALTER TABLE [HouseholdIncomes] ADD [ThirdPartyHouseholdId] int NULL;

ALTER TABLE [HouseholdAssets] ADD [ThirdPartyHouseholdId] int NULL;

CREATE TABLE [ThirdPartyHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [Srn] nvarchar(max) NULL,
    [UniqueId] nvarchar(max) NULL,
    [RegistrationPeriodId] int NOT NULL,
    [RegistrationCentreId] int NOT NULL,
    [DistrictId] int NOT NULL,
    [CommunityId] int NULL,
    [IdentityTypeId] int NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [ApplicantId] int NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [OtherNames] nvarchar(max) NULL,
    [MotherFirstName] nvarchar(max) NULL,
    [MotherMiddleName] nvarchar(max) NULL,
    [MotherLastName] nvarchar(max) NULL,
    [MotherOtherNames] nvarchar(max) NULL,
    [IsApplicantHeadId] int NOT NULL,
    [PhoneNumber] nvarchar(15) NULL,
    [PhoneOwnershipId] int NULL,
    [OtherPhoneNumber] nvarchar(15) NULL,
    [Address] nvarchar(max) NULL,
    [GpsLongitude] nvarchar(max) NULL,
    [GpsLatitude] nvarchar(max) NULL,
    [GpsAltitude] nvarchar(max) NULL,
    [SurveyConsentedId] int NULL,
    [SurveyLocation] nvarchar(max) NULL,
    [SurveyDate] datetime2 NULL,
    [IsActive] bit NOT NULL,
    [StatusId] int NULL,
    [RejectionReasonId] int NULL,
    [OtherRejectionReason] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [EnumeratorComments] nvarchar(max) NULL,
    [SupervisorComments] nvarchar(max) NULL,
    [EnumeratorId] int NULL,
    [TypeId] int NULL,
    [MembersCount] int NULL,
    [FailedCount] int NOT NULL,
    [RegistrationTimeSpan] time NULL,
    [HouseholdCharacteristicsHouseholdId] int NULL,
    [HouseholdServicesId] int NULL,
    [Consent] nvarchar(max) NULL,
    [ConsentWithdrawn] bit NOT NULL,
    [ConsentWithdrawnOn] datetime2 NULL,
    [IdentificationPhoto] nvarchar(max) NULL,
    [WelfareScore] float NULL,
    [RefId] nvarchar(max) NULL,
    [ScopeHouseholdId] nvarchar(max) NULL,
    [DuplicateReasonId] int NULL,
    [IsApplicantHHMemberId] int NULL,
    [ApplicantRelationship] nvarchar(max) NULL,
    [HasAlternatePhoneId] int NULL,
    [AlternatePhoneOwnershipId] int NULL,
    [ResideInCommunityId] int NULL,
    [CommunityResidenceDurationId] int NULL,
    [ProgrammeRecipientType] nvarchar(max) NULL,
    [ScopeId] nvarchar(max) NULL,
    [PmtCategoryId] int NULL,
    [CRFVersion] nvarchar(max) NULL,
    [Phase] nvarchar(max) NULL,
    [SupervisorId] int NULL,
    [SupervisedOn] datetime2 NULL,
    [AppVersion] nvarchar(max) NULL,
    [AppBuild] nvarchar(max) NULL,
    [DeviceId] int NULL,
    [OtherCountryCode] nvarchar(max) NULL,
    [LostChildrenUnder5YearsId] int NULL,
    [NumberOfChildrenDied] int NULL,
    [WomanDiedDuringBirthId] int NULL,
    [NumberOfWomenDied] int NULL,
    [ApplicantConsentId] int NULL,
    [ApplicantConsentReasonId] int NULL,
    [ApplicantConsentReasonsOther] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ThirdPartyHouseholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHouseholds_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Enumerators_SupervisorId] FOREIGN KEY ([SupervisorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_HouseholdCharacteristics_HouseholdCharacteristicsHouseholdId] FOREIGN KEY ([HouseholdCharacteristicsHouseholdId]) REFERENCES [HouseholdCharacteristics] ([HouseholdId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_HouseholdServices_HouseholdServicesId] FOREIGN KEY ([HouseholdServicesId]) REFERENCES [HouseholdServices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_RegistrationCentres_RegistrationCentreId] FOREIGN KEY ([RegistrationCentreId]) REFERENCES [RegistrationCentres] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY ([RegistrationPeriodId]) REFERENCES [RegistrationPeriods] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_AlternatePhoneOwnershipId] FOREIGN KEY ([AlternatePhoneOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentId] FOREIGN KEY ([ApplicantConsentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantConsentReasonId] FOREIGN KEY ([ApplicantConsentReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_CommunityResidenceDurationId] FOREIGN KEY ([CommunityResidenceDurationId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_DuplicateReasonId] FOREIGN KEY ([DuplicateReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_HasAlternatePhoneId] FOREIGN KEY ([HasAlternatePhoneId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_IsApplicantHHMemberId] FOREIGN KEY ([IsApplicantHHMemberId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_IsApplicantHeadId] FOREIGN KEY ([IsApplicantHeadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_LostChildrenUnder5YearsId] FOREIGN KEY ([LostChildrenUnder5YearsId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_PhoneOwnershipId] FOREIGN KEY ([PhoneOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_RejectionReasonId] FOREIGN KEY ([RejectionReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_ResideInCommunityId] FOREIGN KEY ([ResideInCommunityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_SurveyConsentedId] FOREIGN KEY ([SurveyConsentedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_WomanDiedDuringBirthId] FOREIGN KEY ([WomanDiedDuringBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartyHouseholdAssets] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [AssetId] int NOT NULL,
    [AssetTypeId] int NOT NULL,
    [AssetNumber] int NOT NULL,
    CONSTRAINT [PK_ThirdPartyHouseholdAssets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHouseholdAssets_SystemCodeDetails_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdAssets_SystemCodes_AssetTypeId] FOREIGN KEY ([AssetTypeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdAssets_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartyHouseholdCharacteristic] (
    [HouseholdId] int NOT NULL,
    [HouseTypeId] int NOT NULL,
    [HouseTypeOther] nvarchar(max) NULL,
    [HouseOwnershipId] int NOT NULL,
    [HouseOwnershipOther] nvarchar(max) NULL,
    [IsNomadHouseholdId] int NULL,
    [IsIdpHouseholdId] int NULL,
    [YearsDisplacedId] int NULL,
    [IsLivingInIdpCampId] int NULL,
    [IsNonIdpLivingAroundCampId] int NULL,
    [IsHouseholdReturneeId] int NULL,
    [OriginStateId] int NULL,
    [OriginDistrictId] int NULL,
    [IdpCampId] int NULL,
    [ReturneeFromId] int NULL,
    [ReturneeStateId] int NULL,
    [ReturneeDistrictId] int NULL,
    [ReturneeCountryId] int NULL,
    [OtherReturneeCountry] nvarchar(max) NULL,
    [IsRefugeeId] int NULL,
    [RefugeeCountryId] int NULL,
    [OtherRefugeeCountry] nvarchar(max) NULL,
    [ChangeLivingArrangementId] int NULL,
    [WaterSourceId] int NOT NULL,
    [WaterSourceOther] nvarchar(max) NULL,
    [WaterSourceTimeId] int NULL,
    [ElectricitySourceId] int NOT NULL,
    [ElectricitySourceOther] nvarchar(max) NULL,
    [EnergySourceId] int NOT NULL,
    [EnergySourceOther] nvarchar(max) NULL,
    [HasToiletFacilityOther] nvarchar(max) NULL,
    [ToiletId] int NULL,
    [ToiletOther] nvarchar(max) NULL,
    [IsToiletFacilitySharedOtherId] int NULL,
    [ToiletFacilitySharedBy] int NULL,
    [NumberOfRooms] int NOT NULL,
    [RoofMaterialId] int NULL,
    [RoofOther] nvarchar(max) NULL,
    [FloorMaterialId] int NULL,
    [FloorOther] nvarchar(max) NULL,
    [HasLandAccessId] int NOT NULL,
    [TotalPlotsArea] int NULL,
    [UnitOfMeasureId] int NULL,
    [LandOwnershipId] int NULL,
    [LandOwnershipOther] nvarchar(max) NULL,
    [HasNonAgriculturalLandId] int NULL,
    [NonAgriculturalLandTotalPlotsArea] int NULL,
    [NonAgriculturalLandUnitOfMeasureId] int NULL,
    [HasRealEstateId] int NULL,
    [HouseHoldRaiseLivestockId] int NULL,
    [MainIncomeSourceId] int NULL,
    [OtherIncomeSources] nvarchar(max) NULL,
    [HeadOnLivestockMonthsAway] int NULL,
    [AnyMemberFishId] int NULL,
    [LightingSourceId] int NULL,
    [LightingSourceOther] nvarchar(max) NULL,
    [DrySeasonWaterSourceId] int NULL,
    [DrySeasonWaterSourceTimeId] int NULL,
    [DrySeasonWaterSourceOther] nvarchar(max) NULL,
    [WallTypeId] int NULL,
    [WallTypeOther] nvarchar(max) NULL,
    CONSTRAINT [PK_ThirdPartyHouseholdCharacteristic] PRIMARY KEY ([HouseholdId]),
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_Districts_OriginDistrictId] FOREIGN KEY ([OriginDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_Districts_ReturneeDistrictId] FOREIGN KEY ([ReturneeDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_States_OriginStateId] FOREIGN KEY ([OriginStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_States_ReturneeStateId] FOREIGN KEY ([ReturneeStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_AnyMemberFishId] FOREIGN KEY ([AnyMemberFishId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ChangeLivingArrangementId] FOREIGN KEY ([ChangeLivingArrangementId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceId] FOREIGN KEY ([DrySeasonWaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceTimeId] FOREIGN KEY ([DrySeasonWaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ElectricitySourceId] FOREIGN KEY ([ElectricitySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_EnergySourceId] FOREIGN KEY ([EnergySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_FloorMaterialId] FOREIGN KEY ([FloorMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasLandAccessId] FOREIGN KEY ([HasLandAccessId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasNonAgriculturalLandId] FOREIGN KEY ([HasNonAgriculturalLandId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasRealEstateId] FOREIGN KEY ([HasRealEstateId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseHoldRaiseLivestockId] FOREIGN KEY ([HouseHoldRaiseLivestockId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseOwnershipId] FOREIGN KEY ([HouseOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseTypeId] FOREIGN KEY ([HouseTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IdpCampId] FOREIGN KEY ([IdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsHouseholdReturneeId] FOREIGN KEY ([IsHouseholdReturneeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsIdpHouseholdId] FOREIGN KEY ([IsIdpHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsLivingInIdpCampId] FOREIGN KEY ([IsLivingInIdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNomadHouseholdId] FOREIGN KEY ([IsNomadHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNonIdpLivingAroundCampId] FOREIGN KEY ([IsNonIdpLivingAroundCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsRefugeeId] FOREIGN KEY ([IsRefugeeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsToiletFacilitySharedOtherId] FOREIGN KEY ([IsToiletFacilitySharedOtherId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LandOwnershipId] FOREIGN KEY ([LandOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LightingSourceId] FOREIGN KEY ([LightingSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_MainIncomeSourceId] FOREIGN KEY ([MainIncomeSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId] FOREIGN KEY ([NonAgriculturalLandUnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RefugeeCountryId] FOREIGN KEY ([RefugeeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeCountryId] FOREIGN KEY ([ReturneeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeFromId] FOREIGN KEY ([ReturneeFromId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RoofMaterialId] FOREIGN KEY ([RoofMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ToiletId] FOREIGN KEY ([ToiletId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_UnitOfMeasureId] FOREIGN KEY ([UnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WallTypeId] FOREIGN KEY ([WallTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceId] FOREIGN KEY ([WaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceTimeId] FOREIGN KEY ([WaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_YearsDisplacedId] FOREIGN KEY ([YearsDisplacedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartyHouseholdIncomes] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [IncomeTypeId] int NOT NULL,
    CONSTRAINT [PK_ThirdPartyHouseholdIncomes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHouseholdIncomes_SystemCodeDetails_IncomeTypeId] FOREIGN KEY ([IncomeTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdIncomes_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartyHouseholdMembers] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [SerialNumber] nvarchar(max) NULL,
    [MemberUniqueId] nvarchar(max) NULL,
    [IdentityNumber] nvarchar(max) NULL,
    [IdentityTypeId] int NULL,
    [OtherIdentityType] nvarchar(max) NULL,
    [OtherIdentityNumber] nvarchar(max) NULL,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [OtherNames] nvarchar(max) NULL,
    [MotherFirstName] nvarchar(max) NULL,
    [MotherMiddleName] nvarchar(max) NULL,
    [MotherLastName] nvarchar(max) NULL,
    [MotherOtherNames] nvarchar(max) NULL,
    [SexId] int NULL,
    [DateOfBirth] datetime2 NULL,
    [KnowsDOBId] int NULL,
    [AgeInYears] int NULL,
    [AgeInMonths] int NULL,
    [KnowsMonthOfBirthId] int NULL,
    [MonthOfBirthId] int NULL,
    [RelationshipId] int NULL,
    [RelationshipOther] nvarchar(max) NULL,
    [IsMotherResidentId] int NULL,
    [MotherSerialNumber] nvarchar(max) NULL,
    [MotherId] int NULL,
    [IsFatherResidentId] int NULL,
    [FatherSerialNumber] nvarchar(max) NULL,
    [FatherId] int NULL,
    [MaritalStatusId] int NULL,
    [StatusId] int NULL,
    [IsPregnantId] int NULL,
    [IsLactatingId] int NULL,
    [MemberCanReadId] int NULL,
    [MemberCanWriteId] int NULL,
    [IsAttendingSchoolId] int NULL,
    [CurrentSchoolLevelId] int NULL,
    [HasAttendedSchoolId] int NULL,
    [HighestSchoolLevelId] int NULL,
    [IsMalnutritionedId] int NULL,
    [HasReceivedTreatmentId] int NULL,
    [HasReceivedVaccineId] int NULL,
    [HasReceivedPreNatalCareId] int NULL,
    [HasDisabilityId] int NULL,
    [HasChronicIllnessId] int NULL,
    [HasHealthInsuranceId] int NULL,
    [HasWorkedInMonthId] int NULL,
    [MonthMainActivityId] int NULL,
    [SectorId] int NULL,
    [SectorOther] nvarchar(max) NULL,
    [IsJobSearchingId] int NULL,
    [IdentificationPhoto] nvarchar(max) NULL,
    [RefId] nvarchar(max) NULL,
    [CRFVersion] nvarchar(max) NULL,
    [Phase] nvarchar(max) NULL,
    [MemberConsentId] int NULL,
    [MemberConsentReasonId] int NULL,
    [ApplicantConsentOther] nvarchar(max) NULL,
    [NominatedAsAlternateHHHeadId] int NULL,
    [WorkedInOwnHouseholdFarmingId] int NULL,
    [DisabilityTypeId] int NULL,
    CONSTRAINT [PK_ThirdPartyHouseholdMembers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_HouseholdMembers_FatherId] FOREIGN KEY ([FatherId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_HouseholdMembers_MotherId] FOREIGN KEY ([MotherId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId] FOREIGN KEY ([CurrentSchoolLevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_DisabilityTypeId] FOREIGN KEY ([DisabilityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasAttendedSchoolId] FOREIGN KEY ([HasAttendedSchoolId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasChronicIllnessId] FOREIGN KEY ([HasChronicIllnessId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasDisabilityId] FOREIGN KEY ([HasDisabilityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasHealthInsuranceId] FOREIGN KEY ([HasHealthInsuranceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId] FOREIGN KEY ([HasReceivedPreNatalCareId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId] FOREIGN KEY ([HasReceivedTreatmentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasReceivedVaccineId] FOREIGN KEY ([HasReceivedVaccineId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HasWorkedInMonthId] FOREIGN KEY ([HasWorkedInMonthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_HighestSchoolLevelId] FOREIGN KEY ([HighestSchoolLevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IdentityTypeId] FOREIGN KEY ([IdentityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsAttendingSchoolId] FOREIGN KEY ([IsAttendingSchoolId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsFatherResidentId] FOREIGN KEY ([IsFatherResidentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsJobSearchingId] FOREIGN KEY ([IsJobSearchingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsLactatingId] FOREIGN KEY ([IsLactatingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMalnutritionedId] FOREIGN KEY ([IsMalnutritionedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsMotherResidentId] FOREIGN KEY ([IsMotherResidentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_IsPregnantId] FOREIGN KEY ([IsPregnantId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_KnowsDOBId] FOREIGN KEY ([KnowsDOBId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId] FOREIGN KEY ([KnowsMonthOfBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MaritalStatusId] FOREIGN KEY ([MaritalStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberCanReadId] FOREIGN KEY ([MemberCanReadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberCanWriteId] FOREIGN KEY ([MemberCanWriteId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentId] FOREIGN KEY ([MemberConsentId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MemberConsentReasonId] FOREIGN KEY ([MemberConsentReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MonthMainActivityId] FOREIGN KEY ([MonthMainActivityId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_MonthOfBirthId] FOREIGN KEY ([MonthOfBirthId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId] FOREIGN KEY ([NominatedAsAlternateHHHeadId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_RelationshipId] FOREIGN KEY ([RelationshipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_SectorId] FOREIGN KEY ([SectorId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_SexId] FOREIGN KEY ([SexId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId] FOREIGN KEY ([WorkedInOwnHouseholdFarmingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdMembers_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartyHouseholdServices] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [PrimarySchoolNearbyId] int NOT NULL,
    [QuranicSchoolNearById] int NULL,
    [HealthFacilityTravelTimeId] int NULL,
    [HealthFacilityDistance] int NULL,
    [ClinicFrequencyId] int NULL,
    CONSTRAINT [PK_ThirdPartyHouseholdServices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHouseholdServices_SystemCodeDetails_ClinicFrequencyId] FOREIGN KEY ([ClinicFrequencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId] FOREIGN KEY ([HealthFacilityTravelTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId] FOREIGN KEY ([PrimarySchoolNearbyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdServices_SystemCodeDetails_QuranicSchoolNearById] FOREIGN KEY ([QuranicSchoolNearById]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHouseholdServices_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_MemberFingerPrints_ThirdPartyHouseholdMemberId] ON [MemberFingerPrints] ([ThirdPartyHouseholdMemberId]);

CREATE INDEX [IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId] ON [MemberAgricultureActivities] ([ThirdPartyHouseholdMemberId]);

CREATE INDEX [IX_HouseholdMonthsAway_ThirdPartyHouseholdId] ON [HouseholdMonthsAway] ([ThirdPartyHouseholdId]);

CREATE INDEX [IX_HouseholdMembers_ThirdPartyHouseholdId] ON [HouseholdMembers] ([ThirdPartyHouseholdId]);

CREATE INDEX [IX_HouseholdIncomes_ThirdPartyHouseholdId] ON [HouseholdIncomes] ([ThirdPartyHouseholdId]);

CREATE INDEX [IX_HouseholdAssets_ThirdPartyHouseholdId] ON [HouseholdAssets] ([ThirdPartyHouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdAssets_AssetId] ON [ThirdPartyHouseholdAssets] ([AssetId]);

CREATE INDEX [IX_ThirdPartyHouseholdAssets_AssetTypeId] ON [ThirdPartyHouseholdAssets] ([AssetTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdAssets_HouseholdId] ON [ThirdPartyHouseholdAssets] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_AnyMemberFishId] ON [ThirdPartyHouseholdCharacteristic] ([AnyMemberFishId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ChangeLivingArrangementId] ON [ThirdPartyHouseholdCharacteristic] ([ChangeLivingArrangementId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceId] ON [ThirdPartyHouseholdCharacteristic] ([DrySeasonWaterSourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceTimeId] ON [ThirdPartyHouseholdCharacteristic] ([DrySeasonWaterSourceTimeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ElectricitySourceId] ON [ThirdPartyHouseholdCharacteristic] ([ElectricitySourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_EnergySourceId] ON [ThirdPartyHouseholdCharacteristic] ([EnergySourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_FloorMaterialId] ON [ThirdPartyHouseholdCharacteristic] ([FloorMaterialId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HasLandAccessId] ON [ThirdPartyHouseholdCharacteristic] ([HasLandAccessId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HasNonAgriculturalLandId] ON [ThirdPartyHouseholdCharacteristic] ([HasNonAgriculturalLandId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HasRealEstateId] ON [ThirdPartyHouseholdCharacteristic] ([HasRealEstateId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HouseHoldRaiseLivestockId] ON [ThirdPartyHouseholdCharacteristic] ([HouseHoldRaiseLivestockId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HouseOwnershipId] ON [ThirdPartyHouseholdCharacteristic] ([HouseOwnershipId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_HouseTypeId] ON [ThirdPartyHouseholdCharacteristic] ([HouseTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IdpCampId] ON [ThirdPartyHouseholdCharacteristic] ([IdpCampId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsHouseholdReturneeId] ON [ThirdPartyHouseholdCharacteristic] ([IsHouseholdReturneeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsIdpHouseholdId] ON [ThirdPartyHouseholdCharacteristic] ([IsIdpHouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsLivingInIdpCampId] ON [ThirdPartyHouseholdCharacteristic] ([IsLivingInIdpCampId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsNomadHouseholdId] ON [ThirdPartyHouseholdCharacteristic] ([IsNomadHouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsNonIdpLivingAroundCampId] ON [ThirdPartyHouseholdCharacteristic] ([IsNonIdpLivingAroundCampId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsRefugeeId] ON [ThirdPartyHouseholdCharacteristic] ([IsRefugeeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_IsToiletFacilitySharedOtherId] ON [ThirdPartyHouseholdCharacteristic] ([IsToiletFacilitySharedOtherId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_LandOwnershipId] ON [ThirdPartyHouseholdCharacteristic] ([LandOwnershipId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_LightingSourceId] ON [ThirdPartyHouseholdCharacteristic] ([LightingSourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_MainIncomeSourceId] ON [ThirdPartyHouseholdCharacteristic] ([MainIncomeSourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_NonAgriculturalLandUnitOfMeasureId] ON [ThirdPartyHouseholdCharacteristic] ([NonAgriculturalLandUnitOfMeasureId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_OriginDistrictId] ON [ThirdPartyHouseholdCharacteristic] ([OriginDistrictId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_OriginStateId] ON [ThirdPartyHouseholdCharacteristic] ([OriginStateId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_RefugeeCountryId] ON [ThirdPartyHouseholdCharacteristic] ([RefugeeCountryId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ReturneeCountryId] ON [ThirdPartyHouseholdCharacteristic] ([ReturneeCountryId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ReturneeDistrictId] ON [ThirdPartyHouseholdCharacteristic] ([ReturneeDistrictId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ReturneeFromId] ON [ThirdPartyHouseholdCharacteristic] ([ReturneeFromId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ReturneeStateId] ON [ThirdPartyHouseholdCharacteristic] ([ReturneeStateId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_RoofMaterialId] ON [ThirdPartyHouseholdCharacteristic] ([RoofMaterialId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_ToiletId] ON [ThirdPartyHouseholdCharacteristic] ([ToiletId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_UnitOfMeasureId] ON [ThirdPartyHouseholdCharacteristic] ([UnitOfMeasureId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_WallTypeId] ON [ThirdPartyHouseholdCharacteristic] ([WallTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_WaterSourceId] ON [ThirdPartyHouseholdCharacteristic] ([WaterSourceId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_WaterSourceTimeId] ON [ThirdPartyHouseholdCharacteristic] ([WaterSourceTimeId]);

CREATE INDEX [IX_ThirdPartyHouseholdCharacteristic_YearsDisplacedId] ON [ThirdPartyHouseholdCharacteristic] ([YearsDisplacedId]);

CREATE INDEX [IX_ThirdPartyHouseholdIncomes_HouseholdId] ON [ThirdPartyHouseholdIncomes] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdIncomes_IncomeTypeId] ON [ThirdPartyHouseholdIncomes] ([IncomeTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_CurrentSchoolLevelId] ON [ThirdPartyHouseholdMembers] ([CurrentSchoolLevelId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_DisabilityTypeId] ON [ThirdPartyHouseholdMembers] ([DisabilityTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_FatherId] ON [ThirdPartyHouseholdMembers] ([FatherId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasAttendedSchoolId] ON [ThirdPartyHouseholdMembers] ([HasAttendedSchoolId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasChronicIllnessId] ON [ThirdPartyHouseholdMembers] ([HasChronicIllnessId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasDisabilityId] ON [ThirdPartyHouseholdMembers] ([HasDisabilityId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasHealthInsuranceId] ON [ThirdPartyHouseholdMembers] ([HasHealthInsuranceId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasReceivedPreNatalCareId] ON [ThirdPartyHouseholdMembers] ([HasReceivedPreNatalCareId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasReceivedTreatmentId] ON [ThirdPartyHouseholdMembers] ([HasReceivedTreatmentId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasReceivedVaccineId] ON [ThirdPartyHouseholdMembers] ([HasReceivedVaccineId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HasWorkedInMonthId] ON [ThirdPartyHouseholdMembers] ([HasWorkedInMonthId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HighestSchoolLevelId] ON [ThirdPartyHouseholdMembers] ([HighestSchoolLevelId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_HouseholdId] ON [ThirdPartyHouseholdMembers] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IdentityTypeId] ON [ThirdPartyHouseholdMembers] ([IdentityTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsAttendingSchoolId] ON [ThirdPartyHouseholdMembers] ([IsAttendingSchoolId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsFatherResidentId] ON [ThirdPartyHouseholdMembers] ([IsFatherResidentId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsJobSearchingId] ON [ThirdPartyHouseholdMembers] ([IsJobSearchingId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsLactatingId] ON [ThirdPartyHouseholdMembers] ([IsLactatingId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsMalnutritionedId] ON [ThirdPartyHouseholdMembers] ([IsMalnutritionedId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsMotherResidentId] ON [ThirdPartyHouseholdMembers] ([IsMotherResidentId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_IsPregnantId] ON [ThirdPartyHouseholdMembers] ([IsPregnantId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_KnowsDOBId] ON [ThirdPartyHouseholdMembers] ([KnowsDOBId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_KnowsMonthOfBirthId] ON [ThirdPartyHouseholdMembers] ([KnowsMonthOfBirthId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MaritalStatusId] ON [ThirdPartyHouseholdMembers] ([MaritalStatusId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MemberCanReadId] ON [ThirdPartyHouseholdMembers] ([MemberCanReadId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MemberCanWriteId] ON [ThirdPartyHouseholdMembers] ([MemberCanWriteId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MemberConsentId] ON [ThirdPartyHouseholdMembers] ([MemberConsentId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MemberConsentReasonId] ON [ThirdPartyHouseholdMembers] ([MemberConsentReasonId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MonthMainActivityId] ON [ThirdPartyHouseholdMembers] ([MonthMainActivityId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MonthOfBirthId] ON [ThirdPartyHouseholdMembers] ([MonthOfBirthId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_MotherId] ON [ThirdPartyHouseholdMembers] ([MotherId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_NominatedAsAlternateHHHeadId] ON [ThirdPartyHouseholdMembers] ([NominatedAsAlternateHHHeadId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_RelationshipId] ON [ThirdPartyHouseholdMembers] ([RelationshipId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_SectorId] ON [ThirdPartyHouseholdMembers] ([SectorId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_SexId] ON [ThirdPartyHouseholdMembers] ([SexId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_StatusId] ON [ThirdPartyHouseholdMembers] ([StatusId]);

CREATE INDEX [IX_ThirdPartyHouseholdMembers_WorkedInOwnHouseholdFarmingId] ON [ThirdPartyHouseholdMembers] ([WorkedInOwnHouseholdFarmingId]);

CREATE INDEX [IX_ThirdPartyHouseholds_AlternatePhoneOwnershipId] ON [ThirdPartyHouseholds] ([AlternatePhoneOwnershipId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ApplicantConsentId] ON [ThirdPartyHouseholds] ([ApplicantConsentId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ApplicantConsentReasonId] ON [ThirdPartyHouseholds] ([ApplicantConsentReasonId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ApprovedById] ON [ThirdPartyHouseholds] ([ApprovedById]);

CREATE INDEX [IX_ThirdPartyHouseholds_CommunityId] ON [ThirdPartyHouseholds] ([CommunityId]);

CREATE INDEX [IX_ThirdPartyHouseholds_CommunityResidenceDurationId] ON [ThirdPartyHouseholds] ([CommunityResidenceDurationId]);

CREATE INDEX [IX_ThirdPartyHouseholds_CreatedById] ON [ThirdPartyHouseholds] ([CreatedById]);

CREATE INDEX [IX_ThirdPartyHouseholds_DeviceId] ON [ThirdPartyHouseholds] ([DeviceId]);

CREATE INDEX [IX_ThirdPartyHouseholds_DistrictId] ON [ThirdPartyHouseholds] ([DistrictId]);

CREATE INDEX [IX_ThirdPartyHouseholds_DuplicateReasonId] ON [ThirdPartyHouseholds] ([DuplicateReasonId]);

CREATE INDEX [IX_ThirdPartyHouseholds_EnumeratorId] ON [ThirdPartyHouseholds] ([EnumeratorId]);

CREATE INDEX [IX_ThirdPartyHouseholds_HasAlternatePhoneId] ON [ThirdPartyHouseholds] ([HasAlternatePhoneId]);

CREATE INDEX [IX_ThirdPartyHouseholds_HouseholdCharacteristicsHouseholdId] ON [ThirdPartyHouseholds] ([HouseholdCharacteristicsHouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholds_HouseholdId] ON [ThirdPartyHouseholds] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholds_HouseholdServicesId] ON [ThirdPartyHouseholds] ([HouseholdServicesId]);

CREATE INDEX [IX_ThirdPartyHouseholds_IdentityTypeId] ON [ThirdPartyHouseholds] ([IdentityTypeId]);

CREATE INDEX [IX_ThirdPartyHouseholds_IsApplicantHeadId] ON [ThirdPartyHouseholds] ([IsApplicantHeadId]);

CREATE INDEX [IX_ThirdPartyHouseholds_IsApplicantHHMemberId] ON [ThirdPartyHouseholds] ([IsApplicantHHMemberId]);

CREATE INDEX [IX_ThirdPartyHouseholds_LostChildrenUnder5YearsId] ON [ThirdPartyHouseholds] ([LostChildrenUnder5YearsId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ModifiedById] ON [ThirdPartyHouseholds] ([ModifiedById]);

CREATE INDEX [IX_ThirdPartyHouseholds_PhoneOwnershipId] ON [ThirdPartyHouseholds] ([PhoneOwnershipId]);

CREATE INDEX [IX_ThirdPartyHouseholds_RegistrationCentreId] ON [ThirdPartyHouseholds] ([RegistrationCentreId]);

CREATE INDEX [IX_ThirdPartyHouseholds_RegistrationPeriodId] ON [ThirdPartyHouseholds] ([RegistrationPeriodId]);

CREATE INDEX [IX_ThirdPartyHouseholds_RejectionReasonId] ON [ThirdPartyHouseholds] ([RejectionReasonId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ResideInCommunityId] ON [ThirdPartyHouseholds] ([ResideInCommunityId]);

CREATE INDEX [IX_ThirdPartyHouseholds_StatusId] ON [ThirdPartyHouseholds] ([StatusId]);

CREATE INDEX [IX_ThirdPartyHouseholds_SupervisorId] ON [ThirdPartyHouseholds] ([SupervisorId]);

CREATE INDEX [IX_ThirdPartyHouseholds_SurveyConsentedId] ON [ThirdPartyHouseholds] ([SurveyConsentedId]);

CREATE INDEX [IX_ThirdPartyHouseholds_WomanDiedDuringBirthId] ON [ThirdPartyHouseholds] ([WomanDiedDuringBirthId]);

CREATE INDEX [IX_ThirdPartyHouseholdServices_ClinicFrequencyId] ON [ThirdPartyHouseholdServices] ([ClinicFrequencyId]);

CREATE INDEX [IX_ThirdPartyHouseholdServices_HealthFacilityTravelTimeId] ON [ThirdPartyHouseholdServices] ([HealthFacilityTravelTimeId]);

CREATE INDEX [IX_ThirdPartyHouseholdServices_HouseholdId] ON [ThirdPartyHouseholdServices] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholdServices_PrimarySchoolNearbyId] ON [ThirdPartyHouseholdServices] ([PrimarySchoolNearbyId]);

CREATE INDEX [IX_ThirdPartyHouseholdServices_QuranicSchoolNearById] ON [ThirdPartyHouseholdServices] ([QuranicSchoolNearById]);

ALTER TABLE [HouseholdAssets] ADD CONSTRAINT [FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId] FOREIGN KEY ([ThirdPartyHouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdIncomes] ADD CONSTRAINT [FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId] FOREIGN KEY ([ThirdPartyHouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId] FOREIGN KEY ([ThirdPartyHouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMonthsAway] ADD CONSTRAINT [FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId] FOREIGN KEY ([ThirdPartyHouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [MemberAgricultureActivities] ADD CONSTRAINT [FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId] FOREIGN KEY ([ThirdPartyHouseholdMemberId]) REFERENCES [ThirdPartyHouseholdMembers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [MemberFingerPrints] ADD CONSTRAINT [FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId] FOREIGN KEY ([ThirdPartyHouseholdMemberId]) REFERENCES [ThirdPartyHouseholdMembers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241211055543_ThirdPartyMigration', N'9.0.4');

ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [FK_ThirdPartyHouseholds_Households_HouseholdId];

EXEC sp_rename N'[ThirdPartyHouseholds].[HouseholdId]', N'ThirdPartySampleDetailId', 'COLUMN';

EXEC sp_rename N'[ThirdPartyHouseholds].[IX_ThirdPartyHouseholds_HouseholdId]', N'IX_ThirdPartyHouseholds_ThirdPartySampleDetailId', 'INDEX';

CREATE TABLE [ThirdPartySampleHeaders] (
    [Id] int NOT NULL IDENTITY,
    [Description] nvarchar(max) NULL,
    [PartnerId] int NOT NULL,
    [Percentage] decimal(18,2) NOT NULL,
    [StatusId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ThirdPartySampleHeaders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartySampleHeaders_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleHeaders_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleHeaders_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleHeaders_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartySampleDetails] (
    [Id] int NOT NULL IDENTITY,
    [HeaderId] int NOT NULL,
    [HouseholdId] int NOT NULL,
    [StatusId] int NOT NULL,
    CONSTRAINT [PK_ThirdPartySampleDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartySampleDetails_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleDetails_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleDetails_ThirdPartySampleHeaders_HeaderId] FOREIGN KEY ([HeaderId]) REFERENCES [ThirdPartySampleHeaders] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ThirdPartySampleLocations] (
    [Id] int NOT NULL IDENTITY,
    [HeaderId] int NOT NULL,
    [CommunityId] int NULL,
    [DistrictId] int NULL,
    CONSTRAINT [PK_ThirdPartySampleLocations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartySampleLocations_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleLocations_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartySampleLocations_ThirdPartySampleHeaders_HeaderId] FOREIGN KEY ([HeaderId]) REFERENCES [ThirdPartySampleHeaders] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ThirdPartySampleDetails_HeaderId] ON [ThirdPartySampleDetails] ([HeaderId]);

CREATE INDEX [IX_ThirdPartySampleDetails_HouseholdId] ON [ThirdPartySampleDetails] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartySampleDetails_StatusId] ON [ThirdPartySampleDetails] ([StatusId]);

CREATE INDEX [IX_ThirdPartySampleHeaders_CreatedById] ON [ThirdPartySampleHeaders] ([CreatedById]);

CREATE INDEX [IX_ThirdPartySampleHeaders_ModifiedById] ON [ThirdPartySampleHeaders] ([ModifiedById]);

CREATE INDEX [IX_ThirdPartySampleHeaders_PartnerId] ON [ThirdPartySampleHeaders] ([PartnerId]);

CREATE INDEX [IX_ThirdPartySampleHeaders_StatusId] ON [ThirdPartySampleHeaders] ([StatusId]);

CREATE INDEX [IX_ThirdPartySampleLocations_CommunityId] ON [ThirdPartySampleLocations] ([CommunityId]);

CREATE INDEX [IX_ThirdPartySampleLocations_DistrictId] ON [ThirdPartySampleLocations] ([DistrictId]);

CREATE INDEX [IX_ThirdPartySampleLocations_HeaderId] ON [ThirdPartySampleLocations] ([HeaderId]);

ALTER TABLE [ThirdPartyHouseholds] ADD CONSTRAINT [FK_ThirdPartyHouseholds_ThirdPartySampleDetails_ThirdPartySampleDetailId] FOREIGN KEY ([ThirdPartySampleDetailId]) REFERENCES [ThirdPartySampleDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241213075107_ThirdPartySampleGeneration', N'9.0.4');

ALTER TABLE [ThirdPartySampleHeaders] ADD [ApprovedById] nvarchar(450) NULL;

ALTER TABLE [ThirdPartySampleHeaders] ADD [ApprovedOn] datetime2 NULL;

CREATE INDEX [IX_ThirdPartySampleHeaders_ApprovedById] ON [ThirdPartySampleHeaders] ([ApprovedById]);

ALTER TABLE [ThirdPartySampleHeaders] ADD CONSTRAINT [FK_ThirdPartySampleHeaders_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241213080643_ThirdPartySampleGenerationApprovals', N'9.0.4');

ALTER TABLE [ThirdPartySampleHeaders] ADD [ApprovalComments] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241213114511_ApprovalComments', N'9.0.4');

ALTER TABLE [ThirdPartySampleHeaders] ADD [GeneratedById] nvarchar(450) NULL;

ALTER TABLE [ThirdPartySampleHeaders] ADD [GeneratedOn] datetime2 NULL;

CREATE INDEX [IX_ThirdPartySampleHeaders_GeneratedById] ON [ThirdPartySampleHeaders] ([GeneratedById]);

ALTER TABLE [ThirdPartySampleHeaders] ADD CONSTRAINT [FK_ThirdPartySampleHeaders_AspNetUsers_GeneratedById] FOREIGN KEY ([GeneratedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241213134512_SamplesGeneratedBy', N'9.0.4');

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PartnerUsers]') AND [c].[name] = N'UserId');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [PartnerUsers] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [PartnerUsers] ALTER COLUMN [UserId] nvarchar(450) NULL;

CREATE TABLE [AssignedEnumeratorHouseholds] (
    [Id] int NOT NULL IDENTITY,
    [EnumeratorId] int NOT NULL,
    [ThirdPartySampleDetailId] int NOT NULL,
    [StatusId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [AssignedOn] datetime2 NULL,
    [AssignedById] nvarchar(450) NULL,
    CONSTRAINT [PK_AssignedEnumeratorHouseholds] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_AspNetUsers_AssignedById] FOREIGN KEY ([AssignedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_AssignedEnumeratorHouseholds_ThirdPartySampleDetails_ThirdPartySampleDetailId] FOREIGN KEY ([ThirdPartySampleDetailId]) REFERENCES [ThirdPartySampleDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_PartnerUsers_UserId] ON [PartnerUsers] ([UserId]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_AssignedById] ON [AssignedEnumeratorHouseholds] ([AssignedById]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_CreatedById] ON [AssignedEnumeratorHouseholds] ([CreatedById]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_EnumeratorId] ON [AssignedEnumeratorHouseholds] ([EnumeratorId]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_ModifiedById] ON [AssignedEnumeratorHouseholds] ([ModifiedById]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_StatusId] ON [AssignedEnumeratorHouseholds] ([StatusId]);

CREATE INDEX [IX_AssignedEnumeratorHouseholds_ThirdPartySampleDetailId] ON [AssignedEnumeratorHouseholds] ([ThirdPartySampleDetailId]);

ALTER TABLE [PartnerUsers] ADD CONSTRAINT [FK_PartnerUsers_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241218100829_AddAssigndHousehols', N'9.0.4');

ALTER TABLE [Enumerators] ADD [PartnerId] int NULL;

CREATE INDEX [IX_Enumerators_PartnerId] ON [Enumerators] ([PartnerId]);

ALTER TABLE [Enumerators] ADD CONSTRAINT [FK_Enumerators_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241219072105_PartnerDetailsEnumerators', N'9.0.4');

EXEC sp_rename N'[Households].[ApplicantRelationship]', N'ApplicantRelationshipOther', 'COLUMN';

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Partners]') AND [c].[name] = N'Remarks');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Partners] DROP CONSTRAINT [' + @var17 + '];');
UPDATE [Partners] SET [Remarks] = N'' WHERE [Remarks] IS NULL;
ALTER TABLE [Partners] ALTER COLUMN [Remarks] nvarchar(max) NOT NULL;
ALTER TABLE [Partners] ADD DEFAULT N'' FOR [Remarks];

ALTER TABLE [Households] ADD [ApplicantRelationshipId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_Households_ApplicantRelationshipId] ON [Households] ([ApplicantRelationshipId]);

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodes_ApplicantRelationshipId] FOREIGN KEY ([ApplicantRelationshipId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250107065502_ApplicantRelationshipDetails', N'9.0.4');

CREATE TABLE [ThirdPartyFirmDevices] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [DeviceId] int NOT NULL,
    [IssuedOn] datetime2 NOT NULL,
    [ToBeReturnedOn] datetime2 NOT NULL,
    [ReturnedOn] datetime2 NULL,
    [Remarks] nvarchar(max) NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ThirdPartyFirmDevices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyFirmDevices_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyFirmDevices_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyFirmDevices_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyFirmDevices_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyFirmDevices_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ThirdPartyFirmDevices_CreatedById] ON [ThirdPartyFirmDevices] ([CreatedById]);

CREATE INDEX [IX_ThirdPartyFirmDevices_DeviceId] ON [ThirdPartyFirmDevices] ([DeviceId]);

CREATE INDEX [IX_ThirdPartyFirmDevices_ModifiedById] ON [ThirdPartyFirmDevices] ([ModifiedById]);

CREATE INDEX [IX_ThirdPartyFirmDevices_PartnerId] ON [ThirdPartyFirmDevices] ([PartnerId]);

CREATE INDEX [IX_ThirdPartyFirmDevices_StatusId] ON [ThirdPartyFirmDevices] ([StatusId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250109064304_ThirdpartyDevices', N'9.0.4');

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_Districts_OriginDistrictId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_Districts_ReturneeDistrictId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_States_OriginStateId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_States_ReturneeStateId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_AnyMemberFishId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ChangeLivingArrangementId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_DrySeasonWaterSourceTimeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ElectricitySourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_EnergySourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_FloorMaterialId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasLandAccessId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasNonAgriculturalLandId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HasRealEstateId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseHoldRaiseLivestockId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseOwnershipId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_HouseTypeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IdpCampId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsHouseholdReturneeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsIdpHouseholdId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsLivingInIdpCampId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNomadHouseholdId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsNonIdpLivingAroundCampId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsRefugeeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_IsToiletFacilitySharedOtherId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LandOwnershipId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_LightingSourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_MainIncomeSourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RefugeeCountryId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeCountryId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ReturneeFromId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_RoofMaterialId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_ToiletId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_UnitOfMeasureId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WallTypeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_WaterSourceTimeId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_SystemCodeDetails_YearsDisplacedId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [FK_ThirdPartyHouseholdCharacteristic_ThirdPartyHouseholds_HouseholdId];

ALTER TABLE [ThirdPartyHouseholdCharacteristic] DROP CONSTRAINT [PK_ThirdPartyHouseholdCharacteristic];

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristic]', N'ThirdPartyHouseholdCharacteristics', 'OBJECT';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_YearsDisplacedId]', N'IX_ThirdPartyHouseholdCharacteristics_YearsDisplacedId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_WaterSourceTimeId]', N'IX_ThirdPartyHouseholdCharacteristics_WaterSourceTimeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_WaterSourceId]', N'IX_ThirdPartyHouseholdCharacteristics_WaterSourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_WallTypeId]', N'IX_ThirdPartyHouseholdCharacteristics_WallTypeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_UnitOfMeasureId]', N'IX_ThirdPartyHouseholdCharacteristics_UnitOfMeasureId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ToiletId]', N'IX_ThirdPartyHouseholdCharacteristics_ToiletId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_RoofMaterialId]', N'IX_ThirdPartyHouseholdCharacteristics_RoofMaterialId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ReturneeStateId]', N'IX_ThirdPartyHouseholdCharacteristics_ReturneeStateId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ReturneeFromId]', N'IX_ThirdPartyHouseholdCharacteristics_ReturneeFromId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ReturneeDistrictId]', N'IX_ThirdPartyHouseholdCharacteristics_ReturneeDistrictId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ReturneeCountryId]', N'IX_ThirdPartyHouseholdCharacteristics_ReturneeCountryId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_RefugeeCountryId]', N'IX_ThirdPartyHouseholdCharacteristics_RefugeeCountryId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_OriginStateId]', N'IX_ThirdPartyHouseholdCharacteristics_OriginStateId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_OriginDistrictId]', N'IX_ThirdPartyHouseholdCharacteristics_OriginDistrictId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_NonAgriculturalLandUnitOfMeasureId]', N'IX_ThirdPartyHouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_MainIncomeSourceId]', N'IX_ThirdPartyHouseholdCharacteristics_MainIncomeSourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_LightingSourceId]', N'IX_ThirdPartyHouseholdCharacteristics_LightingSourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_LandOwnershipId]', N'IX_ThirdPartyHouseholdCharacteristics_LandOwnershipId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsToiletFacilitySharedOtherId]', N'IX_ThirdPartyHouseholdCharacteristics_IsToiletFacilitySharedOtherId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsRefugeeId]', N'IX_ThirdPartyHouseholdCharacteristics_IsRefugeeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsNonIdpLivingAroundCampId]', N'IX_ThirdPartyHouseholdCharacteristics_IsNonIdpLivingAroundCampId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsNomadHouseholdId]', N'IX_ThirdPartyHouseholdCharacteristics_IsNomadHouseholdId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsLivingInIdpCampId]', N'IX_ThirdPartyHouseholdCharacteristics_IsLivingInIdpCampId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsIdpHouseholdId]', N'IX_ThirdPartyHouseholdCharacteristics_IsIdpHouseholdId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IsHouseholdReturneeId]', N'IX_ThirdPartyHouseholdCharacteristics_IsHouseholdReturneeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_IdpCampId]', N'IX_ThirdPartyHouseholdCharacteristics_IdpCampId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HouseTypeId]', N'IX_ThirdPartyHouseholdCharacteristics_HouseTypeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HouseOwnershipId]', N'IX_ThirdPartyHouseholdCharacteristics_HouseOwnershipId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HouseHoldRaiseLivestockId]', N'IX_ThirdPartyHouseholdCharacteristics_HouseHoldRaiseLivestockId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HasRealEstateId]', N'IX_ThirdPartyHouseholdCharacteristics_HasRealEstateId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HasNonAgriculturalLandId]', N'IX_ThirdPartyHouseholdCharacteristics_HasNonAgriculturalLandId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_HasLandAccessId]', N'IX_ThirdPartyHouseholdCharacteristics_HasLandAccessId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_FloorMaterialId]', N'IX_ThirdPartyHouseholdCharacteristics_FloorMaterialId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_EnergySourceId]', N'IX_ThirdPartyHouseholdCharacteristics_EnergySourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ElectricitySourceId]', N'IX_ThirdPartyHouseholdCharacteristics_ElectricitySourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceTimeId]', N'IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceTimeId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_DrySeasonWaterSourceId]', N'IX_ThirdPartyHouseholdCharacteristics_DrySeasonWaterSourceId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_ChangeLivingArrangementId]', N'IX_ThirdPartyHouseholdCharacteristics_ChangeLivingArrangementId', 'INDEX';

EXEC sp_rename N'[ThirdPartyHouseholdCharacteristics].[IX_ThirdPartyHouseholdCharacteristic_AnyMemberFishId]', N'IX_ThirdPartyHouseholdCharacteristics_AnyMemberFishId', 'INDEX';

ALTER TABLE [Households] ADD [RegistrationEndTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [Households] ADD [RegistrationStartTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [PK_ThirdPartyHouseholdCharacteristics] PRIMARY KEY ([HouseholdId]);

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_Districts_OriginDistrictId] FOREIGN KEY ([OriginDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_Districts_ReturneeDistrictId] FOREIGN KEY ([ReturneeDistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_States_OriginStateId] FOREIGN KEY ([OriginStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_States_ReturneeStateId] FOREIGN KEY ([ReturneeStateId]) REFERENCES [States] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId] FOREIGN KEY ([AnyMemberFishId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId] FOREIGN KEY ([ChangeLivingArrangementId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId] FOREIGN KEY ([DrySeasonWaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId] FOREIGN KEY ([DrySeasonWaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId] FOREIGN KEY ([ElectricitySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_EnergySourceId] FOREIGN KEY ([EnergySourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_FloorMaterialId] FOREIGN KEY ([FloorMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasLandAccessId] FOREIGN KEY ([HasLandAccessId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId] FOREIGN KEY ([HasNonAgriculturalLandId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HasRealEstateId] FOREIGN KEY ([HasRealEstateId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId] FOREIGN KEY ([HouseHoldRaiseLivestockId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId] FOREIGN KEY ([HouseOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_HouseTypeId] FOREIGN KEY ([HouseTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IdpCampId] FOREIGN KEY ([IdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId] FOREIGN KEY ([IsHouseholdReturneeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId] FOREIGN KEY ([IsIdpHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId] FOREIGN KEY ([IsLivingInIdpCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId] FOREIGN KEY ([IsNomadHouseholdId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId] FOREIGN KEY ([IsNonIdpLivingAroundCampId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsRefugeeId] FOREIGN KEY ([IsRefugeeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId] FOREIGN KEY ([IsToiletFacilitySharedOtherId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LandOwnershipId] FOREIGN KEY ([LandOwnershipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_LightingSourceId] FOREIGN KEY ([LightingSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId] FOREIGN KEY ([MainIncomeSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId] FOREIGN KEY ([NonAgriculturalLandUnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId] FOREIGN KEY ([RefugeeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId] FOREIGN KEY ([ReturneeCountryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ReturneeFromId] FOREIGN KEY ([ReturneeFromId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_RoofMaterialId] FOREIGN KEY ([RoofMaterialId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_ToiletId] FOREIGN KEY ([ToiletId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId] FOREIGN KEY ([UnitOfMeasureId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WallTypeId] FOREIGN KEY ([WallTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceId] FOREIGN KEY ([WaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId] FOREIGN KEY ([WaterSourceTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_SystemCodeDetails_YearsDisplacedId] FOREIGN KEY ([YearsDisplacedId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ThirdPartyHouseholdCharacteristics] ADD CONSTRAINT [FK_ThirdPartyHouseholdCharacteristics_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250113072145_ThirdPartyCharacteristics', N'9.0.4');

ALTER TABLE [HouseholdAssets] DROP CONSTRAINT [FK_HouseholdAssets_ThirdPartyHouseholds_ThirdPartyHouseholdId];

ALTER TABLE [HouseholdIncomes] DROP CONSTRAINT [FK_HouseholdIncomes_ThirdPartyHouseholds_ThirdPartyHouseholdId];

ALTER TABLE [HouseholdMembers] DROP CONSTRAINT [FK_HouseholdMembers_ThirdPartyHouseholds_ThirdPartyHouseholdId];

ALTER TABLE [HouseholdMonthsAway] DROP CONSTRAINT [FK_HouseholdMonthsAway_ThirdPartyHouseholds_ThirdPartyHouseholdId];

ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [FK_ThirdPartyHouseholds_HouseholdCharacteristics_HouseholdCharacteristicsHouseholdId];

ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [FK_ThirdPartyHouseholds_HouseholdServices_HouseholdServicesId];

DROP INDEX [IX_ThirdPartyHouseholdServices_HouseholdId] ON [ThirdPartyHouseholdServices];

DROP INDEX [IX_ThirdPartyHouseholds_HouseholdCharacteristicsHouseholdId] ON [ThirdPartyHouseholds];

DROP INDEX [IX_ThirdPartyHouseholds_HouseholdServicesId] ON [ThirdPartyHouseholds];

DROP INDEX [IX_HouseholdMonthsAway_ThirdPartyHouseholdId] ON [HouseholdMonthsAway];

DROP INDEX [IX_HouseholdMembers_ThirdPartyHouseholdId] ON [HouseholdMembers];

DROP INDEX [IX_HouseholdIncomes_ThirdPartyHouseholdId] ON [HouseholdIncomes];

DROP INDEX [IX_HouseholdAssets_ThirdPartyHouseholdId] ON [HouseholdAssets];

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholds]') AND [c].[name] = N'HouseholdCharacteristicsHouseholdId');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [ThirdPartyHouseholds] DROP COLUMN [HouseholdCharacteristicsHouseholdId];

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholds]') AND [c].[name] = N'HouseholdServicesId');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [ThirdPartyHouseholds] DROP COLUMN [HouseholdServicesId];

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdMonthsAway]') AND [c].[name] = N'ThirdPartyHouseholdId');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdMonthsAway] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [HouseholdMonthsAway] DROP COLUMN [ThirdPartyHouseholdId];

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdMembers]') AND [c].[name] = N'ThirdPartyHouseholdId');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdMembers] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [HouseholdMembers] DROP COLUMN [ThirdPartyHouseholdId];

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdIncomes]') AND [c].[name] = N'ThirdPartyHouseholdId');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdIncomes] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [HouseholdIncomes] DROP COLUMN [ThirdPartyHouseholdId];

DECLARE @var23 sysname;
SELECT @var23 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdAssets]') AND [c].[name] = N'ThirdPartyHouseholdId');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdAssets] DROP CONSTRAINT [' + @var23 + '];');
ALTER TABLE [HouseholdAssets] DROP COLUMN [ThirdPartyHouseholdId];

EXEC sp_rename N'[ThirdPartyHouseholds].[ApplicantRelationship]', N'ApplicantRelationshipOther', 'COLUMN';

ALTER TABLE [ThirdPartyHouseholds] ADD [ApplicantRelationshipId] int NOT NULL DEFAULT 0;

CREATE UNIQUE INDEX [IX_ThirdPartyHouseholdServices_HouseholdId] ON [ThirdPartyHouseholdServices] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHouseholds_ApplicantRelationshipId] ON [ThirdPartyHouseholds] ([ApplicantRelationshipId]);

ALTER TABLE [ThirdPartyHouseholds] ADD CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId] FOREIGN KEY ([ApplicantRelationshipId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250113115236_RelationshipOtherThirdParty', N'9.0.4');

ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodes_ApplicantRelationshipId];

DECLARE @var24 sysname;
SELECT @var24 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholds]') AND [c].[name] = N'ApplicantRelationshipId');
IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholds] DROP CONSTRAINT [' + @var24 + '];');
ALTER TABLE [ThirdPartyHouseholds] ALTER COLUMN [ApplicantRelationshipId] int NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD CONSTRAINT [FK_ThirdPartyHouseholds_SystemCodeDetails_ApplicantRelationshipId] FOREIGN KEY ([ApplicantRelationshipId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250114062145_ApplicantTRlationshipIdNullable', N'9.0.4');

ALTER TABLE [MemberAgricultureActivities] DROP CONSTRAINT [FK_MemberAgricultureActivities_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId];

ALTER TABLE [MemberFingerPrints] DROP CONSTRAINT [FK_MemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId];

DROP INDEX [IX_MemberFingerPrints_ThirdPartyHouseholdMemberId] ON [MemberFingerPrints];

DROP INDEX [IX_MemberAgricultureActivities_ThirdPartyHouseholdMemberId] ON [MemberAgricultureActivities];

DECLARE @var25 sysname;
SELECT @var25 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberFingerPrints]') AND [c].[name] = N'ThirdPartyHouseholdMemberId');
IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [MemberFingerPrints] DROP CONSTRAINT [' + @var25 + '];');
ALTER TABLE [MemberFingerPrints] DROP COLUMN [ThirdPartyHouseholdMemberId];

DECLARE @var26 sysname;
SELECT @var26 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MemberAgricultureActivities]') AND [c].[name] = N'ThirdPartyHouseholdMemberId');
IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [MemberAgricultureActivities] DROP CONSTRAINT [' + @var26 + '];');
ALTER TABLE [MemberAgricultureActivities] DROP COLUMN [ThirdPartyHouseholdMemberId];

CREATE TABLE [ThirdPartyMemberFingerPrints] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdMemberId] int NOT NULL,
    [FingerPrintJPEGImage] nvarchar(max) NULL,
    [FingerPrintTemplate] nvarchar(max) NULL,
    [FingerPrintWSQImage] nvarchar(max) NULL,
    [HandTypeId] int NOT NULL,
    [FingerTypeId] int NOT NULL,
    [ThirdPartyHouseholdMemberId] int NULL,
    CONSTRAINT [PK_ThirdPartyMemberFingerPrints] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyMemberFingerPrints_HouseholdMembers_HouseholdMemberId] FOREIGN KEY ([HouseholdMemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_FingerTypeId] FOREIGN KEY ([FingerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyMemberFingerPrints_SystemCodeDetails_HandTypeId] FOREIGN KEY ([HandTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMembers_ThirdPartyHouseholdMemberId] FOREIGN KEY ([ThirdPartyHouseholdMemberId]) REFERENCES [ThirdPartyHouseholdMembers] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ThirdPartyMemberFingerPrints_FingerTypeId] ON [ThirdPartyMemberFingerPrints] ([FingerTypeId]);

CREATE INDEX [IX_ThirdPartyMemberFingerPrints_HandTypeId] ON [ThirdPartyMemberFingerPrints] ([HandTypeId]);

CREATE INDEX [IX_ThirdPartyMemberFingerPrints_HouseholdMemberId] ON [ThirdPartyMemberFingerPrints] ([HouseholdMemberId]);

CREATE INDEX [IX_ThirdPartyMemberFingerPrints_ThirdPartyHouseholdMemberId] ON [ThirdPartyMemberFingerPrints] ([ThirdPartyHouseholdMemberId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250114093820_ThirdPartyFingerPrints', N'9.0.4');

ALTER TABLE [HouseholdMembers] DROP CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId];

DROP INDEX [IX_HouseholdMembers_IsLactatingId] ON [HouseholdMembers];

DECLARE @var27 sysname;
SELECT @var27 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdMembers]') AND [c].[name] = N'IsLactatingId');
IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdMembers] DROP CONSTRAINT [' + @var27 + '];');
ALTER TABLE [HouseholdMembers] DROP COLUMN [IsLactatingId];

ALTER TABLE [ThirdPartySampleDetails] ADD [RegisteredById] int NULL;

ALTER TABLE [ThirdPartySampleDetails] ADD [RegisteredOn] datetime2 NULL;

CREATE INDEX [IX_ThirdPartySampleDetails_RegisteredById] ON [ThirdPartySampleDetails] ([RegisteredById]);

ALTER TABLE [ThirdPartySampleDetails] ADD CONSTRAINT [FK_ThirdPartySampleDetails_Enumerators_RegisteredById] FOREIGN KEY ([RegisteredById]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250116131029_ThirdPartyDetails', N'9.0.4');

ALTER TABLE [ThirdPartyHouseholds] ADD [EndRegistrationGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [EndRegistrationGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [EndRegistrationGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [StartRegistrationGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [StartRegistrationGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [StartRegistrationGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [EndRegistrationGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [EndRegistrationGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [EndRegistrationGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [StartRegistrationGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [StartRegistrationGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [StartRegistrationGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [ThirdPartyVerificationDate] datetime2 NULL;

ALTER TABLE [Households] ADD [ThirdPartyVerificationStatusId] int NULL;

CREATE INDEX [IX_Households_ThirdPartyVerificationStatusId] ON [Households] ([ThirdPartyVerificationStatusId]);

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_SystemCodeDetails_ThirdPartyVerificationStatusId] FOREIGN KEY ([ThirdPartyVerificationStatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250121074232_RegistrationGeoCoordinates', N'9.0.4');

ALTER TABLE [RegistrationPeriods] ADD [MaximumDailyForms] int NOT NULL DEFAULT 0;

ALTER TABLE [RegistrationPeriods] ADD [MinimumDailyForms] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250122144607_EnumeratorPerformance', N'9.0.4');

DROP TABLE [Smses];

CREATE TABLE [SmsTemplates] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [Code] nvarchar(50) NOT NULL,
    [Template] nvarchar(max) NOT NULL,
    [PlaceholderKeys] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SmsTemplates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SmsTemplates_SystemCodeDetails_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SmsTemplates_CategoryId] ON [SmsTemplates] ([CategoryId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250123095529_SmsFix', N'9.0.4');

CREATE TABLE [SmsDeliveryDetails] (
    [Id] int NOT NULL IDENTITY,
    [PhoneNumber] nvarchar(max) NULL,
    [Message] nvarchar(max) NULL,
    [Reponse] nvarchar(max) NULL,
    [DeliveryReport] nvarchar(max) NULL,
    CONSTRAINT [PK_SmsDeliveryDetails] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250124065731_SMSSend', N'9.0.4');

CREATE TABLE [SmsResponseJsonLogs] (
    [Id] int NOT NULL IDENTITY,
    [CreatedOn] datetime2 NOT NULL,
    [Json] nvarchar(max) NULL,
    CONSTRAINT [PK_SmsResponseJsonLogs] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250124083332_SMSRespond', N'9.0.4');

DECLARE @var28 sysname;
SELECT @var28 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'ApplicantRelationshipId');
IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var28 + '];');
ALTER TABLE [Households] ALTER COLUMN [ApplicantRelationshipId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250124101520_ApplicantRelationshipDetailscls', N'9.0.4');

CREATE TABLE [MasterNameImports] (
    [Id] int NOT NULL IDENTITY,
    [Description] nvarchar(max) NULL,
    [StatusId] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_MasterNameImports] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MasterNameImports_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MasterNameImports_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MasterNameImports_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MasterNameImports_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [MasterNames] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NULL,
    [GenderId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [ParentId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    CONSTRAINT [PK_MasterNames] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MasterNames_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MasterNames_MasterNames_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [MasterNames] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MasterNames_SystemCodeDetails_GenderId] FOREIGN KEY ([GenderId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProposedMasterNames] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] int NOT NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_ProposedMasterNames] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProposedMasterNames_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProposedMasterNames_Enumerators_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProposedMasterNames_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_MasterNameImports_ApprovedById] ON [MasterNameImports] ([ApprovedById]);

CREATE INDEX [IX_MasterNameImports_CreatedById] ON [MasterNameImports] ([CreatedById]);

CREATE INDEX [IX_MasterNameImports_ModifiedById] ON [MasterNameImports] ([ModifiedById]);

CREATE INDEX [IX_MasterNameImports_StatusId] ON [MasterNameImports] ([StatusId]);

CREATE INDEX [IX_MasterNames_CreatedById] ON [MasterNames] ([CreatedById]);

CREATE INDEX [IX_MasterNames_GenderId] ON [MasterNames] ([GenderId]);

CREATE INDEX [IX_MasterNames_ParentId] ON [MasterNames] ([ParentId]);

CREATE INDEX [IX_ProposedMasterNames_ApprovedById] ON [ProposedMasterNames] ([ApprovedById]);

CREATE INDEX [IX_ProposedMasterNames_CreatedById] ON [ProposedMasterNames] ([CreatedById]);

CREATE INDEX [IX_ProposedMasterNames_StatusId] ON [ProposedMasterNames] ([StatusId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250124135601_NamesDictionaryTables', N'9.0.4');

CREATE TABLE [VariabilityCheckDetails] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [Variance] decimal(18,2) NOT NULL,
    [ActionId] int NOT NULL,
    CONSTRAINT [PK_VariabilityCheckDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VariabilityCheckDetails_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckDetails_SystemCodeDetails_ActionId] FOREIGN KEY ([ActionId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VariabilityCheckHeaders] (
    [Id] int NOT NULL IDENTITY,
    [DistrictId] int NOT NULL,
    [Variance] decimal(18,2) NOT NULL,
    [StatusId] int NOT NULL,
    [ActionId] int NOT NULL,
    [CreatedById] nvarchar(450) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ApprovedById] nvarchar(450) NULL,
    [ApprovedOn] datetime2 NULL,
    [ActionedById] nvarchar(450) NULL,
    [ActionedOn] datetime2 NULL,
    CONSTRAINT [PK_VariabilityCheckHeaders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VariabilityCheckHeaders_AspNetUsers_ActionedById] FOREIGN KEY ([ActionedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckHeaders_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckHeaders_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckHeaders_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckHeaders_SystemCodeDetails_ActionId] FOREIGN KEY ([ActionId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityCheckHeaders_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VariabilityVariables] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [CreatedById] nvarchar(450) NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ComparisonTypeId] int NOT NULL,
    [TargetTypeId] int NOT NULL,
    [StatusId] int NOT NULL,
    CONSTRAINT [PK_VariabilityVariables] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VariabilityVariables_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityVariables_SystemCodeDetails_ComparisonTypeId] FOREIGN KEY ([ComparisonTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityVariables_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityVariables_SystemCodeDetails_TargetTypeId] FOREIGN KEY ([TargetTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_VariabilityCheckDetails_ActionId] ON [VariabilityCheckDetails] ([ActionId]);

CREATE INDEX [IX_VariabilityCheckDetails_HouseholdId] ON [VariabilityCheckDetails] ([HouseholdId]);

CREATE INDEX [IX_VariabilityCheckHeaders_ActionedById] ON [VariabilityCheckHeaders] ([ActionedById]);

CREATE INDEX [IX_VariabilityCheckHeaders_ActionId] ON [VariabilityCheckHeaders] ([ActionId]);

CREATE INDEX [IX_VariabilityCheckHeaders_ApprovedById] ON [VariabilityCheckHeaders] ([ApprovedById]);

CREATE INDEX [IX_VariabilityCheckHeaders_CreatedById] ON [VariabilityCheckHeaders] ([CreatedById]);

CREATE INDEX [IX_VariabilityCheckHeaders_DistrictId] ON [VariabilityCheckHeaders] ([DistrictId]);

CREATE INDEX [IX_VariabilityCheckHeaders_StatusId] ON [VariabilityCheckHeaders] ([StatusId]);

CREATE INDEX [IX_VariabilityVariables_ComparisonTypeId] ON [VariabilityVariables] ([ComparisonTypeId]);

CREATE INDEX [IX_VariabilityVariables_CreatedById] ON [VariabilityVariables] ([CreatedById]);

CREATE INDEX [IX_VariabilityVariables_StatusId] ON [VariabilityVariables] ([StatusId]);

CREATE INDEX [IX_VariabilityVariables_TargetTypeId] ON [VariabilityVariables] ([TargetTypeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130065448_VariabilityCheckDetails', N'9.0.4');

ALTER TABLE [VariabilityCheckHeaders] ADD [SampledHeaderId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_VariabilityCheckHeaders_SampledHeaderId] ON [VariabilityCheckHeaders] ([SampledHeaderId]);

ALTER TABLE [VariabilityCheckHeaders] ADD CONSTRAINT [FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId] FOREIGN KEY ([SampledHeaderId]) REFERENCES [ThirdPartySampleHeaders] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130071033_VariabilityCheckHeaderDetails', N'9.0.4');

ALTER TABLE [RegistrationPeriods] ADD [AverageTime] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130091253_AverageEnumatorTime', N'9.0.4');

ALTER TABLE [VariabilityCheckHeaders] DROP CONSTRAINT [FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampledHeaderId];

EXEC sp_rename N'[VariabilityCheckHeaders].[SampledHeaderId]', N'SampleHeaderId', 'COLUMN';

EXEC sp_rename N'[VariabilityCheckHeaders].[IX_VariabilityCheckHeaders_SampledHeaderId]', N'IX_VariabilityCheckHeaders_SampleHeaderId', 'INDEX';

ALTER TABLE [VariabilityCheckHeaders] ADD CONSTRAINT [FK_VariabilityCheckHeaders_ThirdPartySampleHeaders_SampleHeaderId] FOREIGN KEY ([SampleHeaderId]) REFERENCES [ThirdPartySampleHeaders] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130095236_SampleHeaderIdModified', N'9.0.4');

ALTER TABLE [VariabilityCheckDetails] ADD [HeaderId] int NOT NULL DEFAULT 0;

DECLARE @var29 sysname;
SELECT @var29 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MasterNames]') AND [c].[name] = N'GenderId');
IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [MasterNames] DROP CONSTRAINT [' + @var29 + '];');
ALTER TABLE [MasterNames] ALTER COLUMN [GenderId] int NULL;

CREATE TABLE [ThirdPartyHWSScores] (
    [Id] int NOT NULL IDENTITY,
    [HouseholdId] int NOT NULL,
    [HWSConstantId] int NOT NULL,
    [Score] real NOT NULL,
    [ModifiedOn] datetime2 NULL,
    [CreatedOn] datetime2 NULL,
    CONSTRAINT [PK_ThirdPartyHWSScores] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ThirdPartyHWSScores_HWSConstants_HWSConstantId] FOREIGN KEY ([HWSConstantId]) REFERENCES [HWSConstants] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ThirdPartyHWSScores_ThirdPartyHouseholds_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [ThirdPartyHouseholds] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [VariabilityVariablesResults] (
    [Id] int NOT NULL IDENTITY,
    [VariabilityCheckDetailId] int NOT NULL,
    [VariableId] int NOT NULL,
    [HouseholdId] int NOT NULL,
    [MismatchResult] int NOT NULL,
    CONSTRAINT [PK_VariabilityVariablesResults] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VariabilityVariablesResults_Households_HouseholdId] FOREIGN KEY ([HouseholdId]) REFERENCES [Households] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityVariablesResults_VariabilityCheckDetails_VariabilityCheckDetailId] FOREIGN KEY ([VariabilityCheckDetailId]) REFERENCES [VariabilityCheckDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VariabilityVariablesResults_VariabilityVariables_VariableId] FOREIGN KEY ([VariableId]) REFERENCES [VariabilityVariables] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_VariabilityCheckDetails_HeaderId] ON [VariabilityCheckDetails] ([HeaderId]);

CREATE INDEX [IX_ThirdPartyHWSScores_HouseholdId] ON [ThirdPartyHWSScores] ([HouseholdId]);

CREATE INDEX [IX_ThirdPartyHWSScores_HWSConstantId] ON [ThirdPartyHWSScores] ([HWSConstantId]);

CREATE INDEX [IX_VariabilityVariablesResults_HouseholdId] ON [VariabilityVariablesResults] ([HouseholdId]);

CREATE INDEX [IX_VariabilityVariablesResults_VariabilityCheckDetailId] ON [VariabilityVariablesResults] ([VariabilityCheckDetailId]);

CREATE INDEX [IX_VariabilityVariablesResults_VariableId] ON [VariabilityVariablesResults] ([VariableId]);

ALTER TABLE [VariabilityCheckDetails] ADD CONSTRAINT [FK_VariabilityCheckDetails_VariabilityCheckHeaders_HeaderId] FOREIGN KEY ([HeaderId]) REFERENCES [VariabilityCheckHeaders] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130122358_VariabilityResultsDetails', N'9.0.4');

DECLARE @var30 sysname;
SELECT @var30 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[VariabilityCheckHeaders]') AND [c].[name] = N'ActionId');
IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [VariabilityCheckHeaders] DROP CONSTRAINT [' + @var30 + '];');
ALTER TABLE [VariabilityCheckHeaders] ALTER COLUMN [ActionId] int NULL;

DECLARE @var31 sysname;
SELECT @var31 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[VariabilityCheckDetails]') AND [c].[name] = N'ActionId');
IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [VariabilityCheckDetails] DROP CONSTRAINT [' + @var31 + '];');
ALTER TABLE [VariabilityCheckDetails] ALTER COLUMN [ActionId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130144239_ActionTypesDetails', N'9.0.4');

ALTER TABLE [VariabilityVariablesResults] DROP CONSTRAINT [FK_VariabilityVariablesResults_VariabilityCheckDetails_VariabilityCheckDetailId];

EXEC sp_rename N'[VariabilityVariablesResults].[VariabilityCheckDetailId]', N'HeaderId', 'COLUMN';

EXEC sp_rename N'[VariabilityVariablesResults].[IX_VariabilityVariablesResults_VariabilityCheckDetailId]', N'IX_VariabilityVariablesResults_HeaderId', 'INDEX';

ALTER TABLE [VariabilityVariablesResults] ADD CONSTRAINT [FK_VariabilityVariablesResults_VariabilityCheckHeaders_HeaderId] FOREIGN KEY ([HeaderId]) REFERENCES [VariabilityCheckHeaders] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250131092636_VariabilityResultsUpdates', N'9.0.4');

ALTER TABLE [MasterNameImports] ADD [Records] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250131152533_ImportRec', N'9.0.4');

ALTER TABLE [VariabilityCheckHeaders] ADD [ActionComments] nvarchar(max) NULL;

ALTER TABLE [VariabilityCheckHeaders] ADD [ApprovalComments] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250131172210_VariabilityComments', N'9.0.4');

ALTER TABLE [RegistrationPeriods] ADD [PartnerId] int NULL;

ALTER TABLE [RegistrationCentres] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [RegistrationCentres] ADD [StartDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

DECLARE @var32 sysname;
SELECT @var32 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[MasterNames]') AND [c].[name] = N'Name');
IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [MasterNames] DROP CONSTRAINT [' + @var32 + '];');
UPDATE [MasterNames] SET [Name] = N'' WHERE [Name] IS NULL;
ALTER TABLE [MasterNames] ALTER COLUMN [Name] nvarchar(max) NOT NULL;
ALTER TABLE [MasterNames] ADD DEFAULT N'' FOR [Name];

CREATE INDEX [IX_RegistrationPeriods_PartnerId] ON [RegistrationPeriods] ([PartnerId]);

ALTER TABLE [RegistrationPeriods] ADD CONSTRAINT [FK_RegistrationPeriods_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250212063826_RegistrationPlanPartners', N'9.0.4');

DECLARE @var33 sysname;
SELECT @var33 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegistrationCentres]') AND [c].[name] = N'EndDate');
IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [RegistrationCentres] DROP CONSTRAINT [' + @var33 + '];');
ALTER TABLE [RegistrationCentres] DROP COLUMN [EndDate];

DECLARE @var34 sysname;
SELECT @var34 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegistrationCentres]') AND [c].[name] = N'StartDate');
IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [RegistrationCentres] DROP CONSTRAINT [' + @var34 + '];');
ALTER TABLE [RegistrationCentres] DROP COLUMN [StartDate];

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorApprovalGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorApprovalGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorApprovalGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorSubmissionGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorSubmissionGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [ThirdPartyHouseholds] ADD [SupervisorSubmissionGpsLongitude] nvarchar(max) NULL;

ALTER TABLE [RegistrationPeriodCentres] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [RegistrationPeriodCentres] ADD [StartDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [RegistrationCentres] ADD [CommunityId] int NULL;

ALTER TABLE [Households] ADD [SuperviserDownloadedOn] datetime2 NULL;

ALTER TABLE [Households] ADD [SuperviserSyncedOn] datetime2 NULL;

CREATE INDEX [IX_RegistrationCentres_CommunityId] ON [RegistrationCentres] ([CommunityId]);

ALTER TABLE [RegistrationCentres] ADD CONSTRAINT [FK_RegistrationCentres_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250212111512_RegistraionCentresUpdates', N'9.0.4');

DROP INDEX [IX_PartnerUsers_UserId] ON [PartnerUsers];

CREATE UNIQUE INDEX [IX_PartnerUsers_UserId_PartnerId] ON [PartnerUsers] ([UserId], [PartnerId]) WHERE [UserId] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250218095207_AddUniqueIndexToPartnerUser', N'9.0.4');

CREATE TABLE [SelfRegisteredEnumerators] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NULL,
    [MiddleName] nvarchar(max) NULL,
    [LastName] nvarchar(max) NULL,
    [OtherName] nvarchar(max) NULL,
    [IdNumber] nvarchar(max) NULL,
    [Username] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(12) NULL,
    [Email] nvarchar(max) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    [SupervisorId] int NULL,
    [RegistrationCentreId] int NULL,
    [DistrictId] int NULL,
    [CommunityId] int NULL,
    [ExpiryDate] datetime2 NULL,
    [UserTypeId] int NULL,
    [PartnerId] int NULL,
    [Document] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    CONSTRAINT [PK_SelfRegisteredEnumerators] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SelfRegisteredEnumerators_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_Communities_CommunityId] FOREIGN KEY ([CommunityId]) REFERENCES [Communities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_Enumerators_SupervisorId] FOREIGN KEY ([SupervisorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_RegistrationCentres_RegistrationCentreId] FOREIGN KEY ([RegistrationCentreId]) REFERENCES [RegistrationCentres] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumerators_SystemCodeDetails_UserTypeId] FOREIGN KEY ([UserTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SelfRegisteredEnumerators_ApprovedById] ON [SelfRegisteredEnumerators] ([ApprovedById]);

CREATE INDEX [IX_SelfRegisteredEnumerators_CommunityId] ON [SelfRegisteredEnumerators] ([CommunityId]);

CREATE INDEX [IX_SelfRegisteredEnumerators_DistrictId] ON [SelfRegisteredEnumerators] ([DistrictId]);

CREATE INDEX [IX_SelfRegisteredEnumerators_PartnerId] ON [SelfRegisteredEnumerators] ([PartnerId]);

CREATE INDEX [IX_SelfRegisteredEnumerators_RegistrationCentreId] ON [SelfRegisteredEnumerators] ([RegistrationCentreId]);

CREATE INDEX [IX_SelfRegisteredEnumerators_SupervisorId] ON [SelfRegisteredEnumerators] ([SupervisorId]);

CREATE INDEX [IX_SelfRegisteredEnumerators_UserTypeId] ON [SelfRegisteredEnumerators] ([UserTypeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250221062359_AddSelfRegUsers', N'9.0.4');

ALTER TABLE [SelfRegisteredEnumerators] ADD [StatusId] int NULL;

CREATE INDEX [IX_SelfRegisteredEnumerators_StatusId] ON [SelfRegisteredEnumerators] ([StatusId]);

ALTER TABLE [SelfRegisteredEnumerators] ADD CONSTRAINT [FK_SelfRegisteredEnumerators_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250221063024_EditSelfRegUsers', N'9.0.4');

ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [FK_SelfRegisteredEnumerators_Enumerators_SupervisorId];

DECLARE @var35 sysname;
SELECT @var35 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'ExpiryDate');
IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var35 + '];');
ALTER TABLE [SelfRegisteredEnumerators] DROP COLUMN [ExpiryDate];

EXEC sp_rename N'[SelfRegisteredEnumerators].[SupervisorId]', N'SexId', 'COLUMN';

EXEC sp_rename N'[SelfRegisteredEnumerators].[IX_SelfRegisteredEnumerators_SupervisorId]', N'IX_SelfRegisteredEnumerators_SexId', 'INDEX';

DROP INDEX [IX_SelfRegisteredEnumerators_UserTypeId] ON [SelfRegisteredEnumerators];
DECLARE @var36 sysname;
SELECT @var36 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'UserTypeId');
IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var36 + '];');
UPDATE [SelfRegisteredEnumerators] SET [UserTypeId] = 0 WHERE [UserTypeId] IS NULL;
ALTER TABLE [SelfRegisteredEnumerators] ALTER COLUMN [UserTypeId] int NOT NULL;
ALTER TABLE [SelfRegisteredEnumerators] ADD DEFAULT 0 FOR [UserTypeId];
CREATE INDEX [IX_SelfRegisteredEnumerators_UserTypeId] ON [SelfRegisteredEnumerators] ([UserTypeId]);

DROP INDEX [IX_SelfRegisteredEnumerators_StatusId] ON [SelfRegisteredEnumerators];
DECLARE @var37 sysname;
SELECT @var37 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'StatusId');
IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var37 + '];');
UPDATE [SelfRegisteredEnumerators] SET [StatusId] = 0 WHERE [StatusId] IS NULL;
ALTER TABLE [SelfRegisteredEnumerators] ALTER COLUMN [StatusId] int NOT NULL;
ALTER TABLE [SelfRegisteredEnumerators] ADD DEFAULT 0 FOR [StatusId];
CREATE INDEX [IX_SelfRegisteredEnumerators_StatusId] ON [SelfRegisteredEnumerators] ([StatusId]);

DROP INDEX [IX_SelfRegisteredEnumerators_PartnerId] ON [SelfRegisteredEnumerators];
DECLARE @var38 sysname;
SELECT @var38 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'PartnerId');
IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var38 + '];');
UPDATE [SelfRegisteredEnumerators] SET [PartnerId] = 0 WHERE [PartnerId] IS NULL;
ALTER TABLE [SelfRegisteredEnumerators] ALTER COLUMN [PartnerId] int NOT NULL;
ALTER TABLE [SelfRegisteredEnumerators] ADD DEFAULT 0 FOR [PartnerId];
CREATE INDEX [IX_SelfRegisteredEnumerators_PartnerId] ON [SelfRegisteredEnumerators] ([PartnerId]);

DROP INDEX [IX_SelfRegisteredEnumerators_DistrictId] ON [SelfRegisteredEnumerators];
DECLARE @var39 sysname;
SELECT @var39 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'DistrictId');
IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var39 + '];');
UPDATE [SelfRegisteredEnumerators] SET [DistrictId] = 0 WHERE [DistrictId] IS NULL;
ALTER TABLE [SelfRegisteredEnumerators] ALTER COLUMN [DistrictId] int NOT NULL;
ALTER TABLE [SelfRegisteredEnumerators] ADD DEFAULT 0 FOR [DistrictId];
CREATE INDEX [IX_SelfRegisteredEnumerators_DistrictId] ON [SelfRegisteredEnumerators] ([DistrictId]);

DROP INDEX [IX_SelfRegisteredEnumerators_CommunityId] ON [SelfRegisteredEnumerators];
DECLARE @var40 sysname;
SELECT @var40 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredEnumerators]') AND [c].[name] = N'CommunityId');
IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredEnumerators] DROP CONSTRAINT [' + @var40 + '];');
UPDATE [SelfRegisteredEnumerators] SET [CommunityId] = 0 WHERE [CommunityId] IS NULL;
ALTER TABLE [SelfRegisteredEnumerators] ALTER COLUMN [CommunityId] int NOT NULL;
ALTER TABLE [SelfRegisteredEnumerators] ADD DEFAULT 0 FOR [CommunityId];
CREATE INDEX [IX_SelfRegisteredEnumerators_CommunityId] ON [SelfRegisteredEnumerators] ([CommunityId]);

ALTER TABLE [SelfRegisteredEnumerators] ADD [CreatedOn] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [SelfRegisteredEnumerators] ADD [DateOfBirth] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [SelfRegisteredEnumerators] ADD CONSTRAINT [FK_SelfRegisteredEnumerators_SystemCodeDetails_SexId] FOREIGN KEY ([SexId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250221082604_EditSelfRegUsers2', N'9.0.4');

DECLARE @var41 sysname;
SELECT @var41 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'StartRegistrationGpsAltitude');
IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var41 + '];');
ALTER TABLE [Households] DROP COLUMN [StartRegistrationGpsAltitude];

DECLARE @var42 sysname;
SELECT @var42 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'StartRegistrationGpsLatitude');
IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var42 + '];');
ALTER TABLE [Households] DROP COLUMN [StartRegistrationGpsLatitude];

DECLARE @var43 sysname;
SELECT @var43 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'StartRegistrationGpsLongitude');
IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var43 + '];');
ALTER TABLE [Households] DROP COLUMN [StartRegistrationGpsLongitude];

DECLARE @var44 sysname;
SELECT @var44 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'IsApplicantHeadId');
IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var44 + '];');
ALTER TABLE [Households] ALTER COLUMN [IsApplicantHeadId] int NULL;

ALTER TABLE [HouseholdMembers] ADD [PassportPhoto] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250221113537_ApplicantRelationshipModified', N'9.0.4');

ALTER TABLE [Households] ADD [SupervisionGpsAltitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [SupervisionGpsLatitude] nvarchar(max) NULL;

ALTER TABLE [Households] ADD [SupervisionGpsLongitude] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250224083432_SupervisorGeoCoordinates', N'9.0.4');

ALTER TABLE [Devices] ADD [APILevel] nvarchar(max) NULL;

ALTER TABLE [Devices] ADD [BrandName] nvarchar(max) NULL;

ALTER TABLE [Devices] ADD [ModelName] nvarchar(max) NULL;

ALTER TABLE [Devices] ADD [OperatingSystemType] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225083148_DeviceUpdates', N'9.0.4');

EXEC sp_rename N'[Devices].[LactActivityDate]', N'LastActivityDate', 'COLUMN';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225090148_DeviceLastDayUsed', N'9.0.4');

ALTER TABLE [Enumerators] ADD [BlackListReasons] nvarchar(max) NULL;

ALTER TABLE [Enumerators] ADD [Blacklisted] bit NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225095835_BlacklistEnumerators', N'9.0.4');

DROP TABLE [ThirdPartyFirmDevices];

CREATE TABLE [DataCollectionFirmDevices] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [DeviceId] int NOT NULL,
    [IssuedOn] datetime2 NOT NULL,
    [ToBeReturnedOn] datetime2 NOT NULL,
    [ReturnedOn] datetime2 NULL,
    [Remarks] nvarchar(max) NULL,
    [StatusId] int NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_DataCollectionFirmDevices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DataCollectionFirmDevices_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataCollectionFirmDevices_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataCollectionFirmDevices_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataCollectionFirmDevices_Partners_PartnerId] FOREIGN KEY ([PartnerId]) REFERENCES [Partners] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DataCollectionFirmDevices_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_DataCollectionFirmDevices_CreatedById] ON [DataCollectionFirmDevices] ([CreatedById]);

CREATE INDEX [IX_DataCollectionFirmDevices_DeviceId] ON [DataCollectionFirmDevices] ([DeviceId]);

CREATE INDEX [IX_DataCollectionFirmDevices_ModifiedById] ON [DataCollectionFirmDevices] ([ModifiedById]);

CREATE INDEX [IX_DataCollectionFirmDevices_PartnerId] ON [DataCollectionFirmDevices] ([PartnerId]);

CREATE INDEX [IX_DataCollectionFirmDevices_StatusId] ON [DataCollectionFirmDevices] ([StatusId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225135325_DataCollectionFirmDevices', N'9.0.4');

ALTER TABLE [AspNetUsers] ADD [FourthName] nvarchar(50) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226070850_UserFourthName', N'9.0.4');

ALTER TABLE [Enumerators] ADD [DateOfBirth] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [AspNetUsers] ADD [DateOfBirh] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

CREATE TABLE [SelfRegisteredPartner] (
    [Id] nvarchar(450) NOT NULL,
    [PartnerName] nvarchar(max) NOT NULL,
    [PartnerTypeId] int NOT NULL,
    [RegistrationReasonId] int NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [DistrictId] int NOT NULL,
    [Telephone] nvarchar(12) NOT NULL,
    [Cellphone] nvarchar(12) NULL,
    [Email] nvarchar(max) NOT NULL,
    [ContactPersonName] nvarchar(max) NOT NULL,
    [ContactPersonDesignation] nvarchar(max) NOT NULL,
    [ContactPersonTelephone] nvarchar(12) NULL,
    [ContactPersonEmail] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(max) NOT NULL,
    [StatusId] int NOT NULL,
    [StatusChangedById] nvarchar(max) NULL,
    [DateStatusChanged] datetime2 NULL,
    [StatusChangeRemarks] nvarchar(max) NULL,
    [DocumentTypeId] int NULL,
    [DocumentTypeOne] int NULL,
    [DocumentTypeTwo] int NULL,
    [Document] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_SelfRegisteredPartner] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SelfRegisteredPartner_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_PartnerTypeId] FOREIGN KEY ([PartnerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY ([RegistrationReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SelfRegisteredPartner_ApprovedById] ON [SelfRegisteredPartner] ([ApprovedById]);

CREATE INDEX [IX_SelfRegisteredPartner_DocumentTypeId] ON [SelfRegisteredPartner] ([DocumentTypeId]);

CREATE INDEX [IX_SelfRegisteredPartner_PartnerTypeId] ON [SelfRegisteredPartner] ([PartnerTypeId]);

CREATE INDEX [IX_SelfRegisteredPartner_RegistrationReasonId] ON [SelfRegisteredPartner] ([RegistrationReasonId]);

CREATE INDEX [IX_SelfRegisteredPartner_StatusId] ON [SelfRegisteredPartner] ([StatusId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226074732_PartnerSelfregistration', N'9.0.4');

ALTER TABLE [RegistrationPeriodCentres] ADD [StatusId] int NULL;

CREATE INDEX [IX_RegistrationPeriodCentres_StatusId] ON [RegistrationPeriodCentres] ([StatusId]);

ALTER TABLE [RegistrationPeriodCentres] ADD CONSTRAINT [FK_RegistrationPeriodCentres_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226094030_RegistrationPointsStatus', N'9.0.4');

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [FK_SelfRegisteredPartner_AspNetUsers_ApprovedById];

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_DocumentTypeId];

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_PartnerTypeId];

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_RegistrationReasonId];

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [FK_SelfRegisteredPartner_SystemCodeDetails_StatusId];

ALTER TABLE [SelfRegisteredPartner] DROP CONSTRAINT [PK_SelfRegisteredPartner];

EXEC sp_rename N'[SelfRegisteredPartner]', N'SelfRegisteredPartners', 'OBJECT';

EXEC sp_rename N'[SelfRegisteredPartners].[IX_SelfRegisteredPartner_StatusId]', N'IX_SelfRegisteredPartners_StatusId', 'INDEX';

EXEC sp_rename N'[SelfRegisteredPartners].[IX_SelfRegisteredPartner_RegistrationReasonId]', N'IX_SelfRegisteredPartners_RegistrationReasonId', 'INDEX';

EXEC sp_rename N'[SelfRegisteredPartners].[IX_SelfRegisteredPartner_PartnerTypeId]', N'IX_SelfRegisteredPartners_PartnerTypeId', 'INDEX';

EXEC sp_rename N'[SelfRegisteredPartners].[IX_SelfRegisteredPartner_DocumentTypeId]', N'IX_SelfRegisteredPartners_DocumentTypeId', 'INDEX';

EXEC sp_rename N'[SelfRegisteredPartners].[IX_SelfRegisteredPartner_ApprovedById]', N'IX_SelfRegisteredPartners_ApprovedById', 'INDEX';

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [PK_SelfRegisteredPartners] PRIMARY KEY ([Id]);

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_PartnerTypeId] FOREIGN KEY ([PartnerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY ([RegistrationReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226123139_RenameSelfReg', N'9.0.4');

DROP TABLE [SelfRegisteredPartners];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226130617_RenameSelfReg2', N'9.0.4');

CREATE TABLE [SelfRegisteredPartners] (
    [Id] int NOT NULL IDENTITY,
    [PartnerName] nvarchar(max) NOT NULL,
    [PartnerTypeId] int NOT NULL,
    [RegistrationReasonId] int NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [DistrictId] int NOT NULL,
    [Telephone] nvarchar(12) NOT NULL,
    [Cellphone] nvarchar(12) NULL,
    [Email] nvarchar(max) NOT NULL,
    [ContactPersonName] nvarchar(max) NOT NULL,
    [ContactPersonDesignation] nvarchar(max) NOT NULL,
    [ContactPersonTelephone] nvarchar(12) NULL,
    [ContactPersonEmail] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(max) NOT NULL,
    [StatusId] int NOT NULL,
    [StatusChangedById] nvarchar(max) NULL,
    [DateStatusChanged] datetime2 NULL,
    [StatusChangeRemarks] nvarchar(max) NULL,
    [DocumentTypeId] int NULL,
    [DocumentTypeOne] int NULL,
    [DocumentTypeTwo] int NULL,
    [Document] nvarchar(max) NULL,
    [ApprovalNotes] nvarchar(max) NULL,
    [CreatedOn] datetime2 NULL,
    [ApprovedOn] datetime2 NULL,
    [ApprovedById] nvarchar(450) NULL,
    CONSTRAINT [PK_SelfRegisteredPartners] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SelfRegisteredPartners_AspNetUsers_ApprovedById] FOREIGN KEY ([ApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_PartnerTypeId] FOREIGN KEY ([PartnerTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY ([RegistrationReasonId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredPartners_SystemCodeDetails_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SelfRegisteredPartners_ApprovedById] ON [SelfRegisteredPartners] ([ApprovedById]);

CREATE INDEX [IX_SelfRegisteredPartners_DocumentTypeId] ON [SelfRegisteredPartners] ([DocumentTypeId]);

CREATE INDEX [IX_SelfRegisteredPartners_PartnerTypeId] ON [SelfRegisteredPartners] ([PartnerTypeId]);

CREATE INDEX [IX_SelfRegisteredPartners_RegistrationReasonId] ON [SelfRegisteredPartners] ([RegistrationReasonId]);

CREATE INDEX [IX_SelfRegisteredPartners_StatusId] ON [SelfRegisteredPartners] ([StatusId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250226130912_RenameSelfReg3', N'9.0.4');

ALTER TABLE [MasterNames] ADD [LanguageId] int NULL;

CREATE INDEX [IX_MasterNames_LanguageId] ON [MasterNames] ([LanguageId]);

ALTER TABLE [MasterNames] ADD CONSTRAINT [FK_MasterNames_SystemCodeDetails_LanguageId] FOREIGN KEY ([LanguageId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250227080337_MasterNames', N'9.0.4');

DECLARE @var45 sysname;
SELECT @var45 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredPartners]') AND [c].[name] = N'StatusChangedById');
IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredPartners] DROP CONSTRAINT [' + @var45 + '];');
ALTER TABLE [SelfRegisteredPartners] ALTER COLUMN [StatusChangedById] nvarchar(450) NULL;

CREATE TABLE [DevicePositions] (
    [Id] int NOT NULL IDENTITY,
    [DeviceId] int NOT NULL,
    [EnumeratorId] int NOT NULL,
    [Longitude] nvarchar(max) NULL,
    [Latitude] nvarchar(max) NULL,
    [Altitude] nvarchar(max) NULL,
    [Accuracy] nvarchar(max) NULL,
    [IsOnline] bit NOT NULL,
    [DeviceTime] datetime2 NOT NULL,
    CONSTRAINT [PK_DevicePositions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DevicePositions_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DevicePositions_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SelfRegisteredPartners_DistrictId] ON [SelfRegisteredPartners] ([DistrictId]);

CREATE INDEX [IX_SelfRegisteredPartners_StatusChangedById] ON [SelfRegisteredPartners] ([StatusChangedById]);

CREATE INDEX [IX_DevicePositions_DeviceId] ON [DevicePositions] ([DeviceId]);

CREATE INDEX [IX_DevicePositions_EnumeratorId] ON [DevicePositions] ([EnumeratorId]);

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_AspNetUsers_StatusChangedById] FOREIGN KEY ([StatusChangedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SelfRegisteredPartners] ADD CONSTRAINT [FK_SelfRegisteredPartners_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250227123028_DevicePositionAdd', N'9.0.4');

ALTER TABLE [EnumeratorDevices] ADD [ReceivedById] nvarchar(450) NULL;

CREATE INDEX [IX_EnumeratorDevices_ReceivedById] ON [EnumeratorDevices] ([ReceivedById]);

ALTER TABLE [EnumeratorDevices] ADD CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_ReceivedById] FOREIGN KEY ([ReceivedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250228115524_AddEnumeratorDeviceReceivedBy', N'9.0.4');

DECLARE @var46 sysname;
SELECT @var46 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholdCharacteristics]') AND [c].[name] = N'HouseOwnershipId');
IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholdCharacteristics] DROP CONSTRAINT [' + @var46 + '];');
ALTER TABLE [ThirdPartyHouseholdCharacteristics] ALTER COLUMN [HouseOwnershipId] int NULL;

DECLARE @var47 sysname;
SELECT @var47 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdCharacteristics]') AND [c].[name] = N'HouseOwnershipId');
IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [' + @var47 + '];');
ALTER TABLE [HouseholdCharacteristics] ALTER COLUMN [HouseOwnershipId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250301083007_LandOWnership', N'9.0.4');

ALTER TABLE [DataCollectionFirmDevices] ADD [ReceivedById] nvarchar(450) NULL;

CREATE INDEX [IX_DataCollectionFirmDevices_ReceivedById] ON [DataCollectionFirmDevices] ([ReceivedById]);

ALTER TABLE [DataCollectionFirmDevices] ADD CONSTRAINT [FK_DataCollectionFirmDevices_AspNetUsers_ReceivedById] FOREIGN KEY ([ReceivedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250303025227_ReceivedByToDataCollectionFirmDevices', N'9.0.4');

CREATE TABLE [DataRequestLogs] (
    [Id] int NOT NULL IDENTITY,
    [DataRequestId] int NOT NULL,
    [HouseholdId] int NOT NULL,
    [UserId] nvarchar(max) NULL,
    [LoggedOn] datetime2 NULL,
    CONSTRAINT [PK_DataRequestLogs] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250303134359_DataRequestLogs', N'9.0.4');

ALTER TABLE [EnumeratorDevices] DROP CONSTRAINT [FK_EnumeratorDevices_Devices_DeviceId];

DROP TABLE [IDPs];

EXEC sp_rename N'[EnumeratorDevices].[DeviceId]', N'DataCollectionFirmDeviceId', 'COLUMN';

EXEC sp_rename N'[EnumeratorDevices].[IX_EnumeratorDevices_DeviceId]', N'IX_EnumeratorDevices_DataCollectionFirmDeviceId', 'INDEX';

CREATE TABLE [IDPCamps] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NULL,
    [Name] nvarchar(max) NULL,
    [DistrictId] int NOT NULL,
    [CreatedOn] datetime2 NULL,
    [CreatedById] nvarchar(450) NULL,
    [ModifiedOn] datetime2 NULL,
    [ModifiedById] nvarchar(450) NULL,
    CONSTRAINT [PK_IDPCamps] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IDPCamps_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_IDPCamps_AspNetUsers_ModifiedById] FOREIGN KEY ([ModifiedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_IDPCamps_Districts_DistrictId] FOREIGN KEY ([DistrictId]) REFERENCES [Districts] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_IDPCamps_CreatedById] ON [IDPCamps] ([CreatedById]);

CREATE INDEX [IX_IDPCamps_DistrictId] ON [IDPCamps] ([DistrictId]);

CREATE INDEX [IX_IDPCamps_ModifiedById] ON [IDPCamps] ([ModifiedById]);

ALTER TABLE [EnumeratorDevices] ADD CONSTRAINT [FK_EnumeratorDevices_DataCollectionFirmDevices_DataCollectionFirmDeviceId] FOREIGN KEY ([DataCollectionFirmDeviceId]) REFERENCES [DataCollectionFirmDevices] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250304124450_IDPCamps', N'9.0.4');

ALTER TABLE [GrievanceCategoryTasks] DROP CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId];

ALTER TABLE [GrievanceCategories] ADD [Code] nvarchar(max) NULL;

ALTER TABLE [GrievanceCategoryTasks] ADD CONSTRAINT [FK_GrievanceCategoryTasks_GrievanceCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [GrievanceCategories] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250305095926_GrivanceCategories', N'9.0.4');

ALTER TABLE [Grievances] DROP CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCategoryId];

DECLARE @var48 sysname;
SELECT @var48 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Grievances]') AND [c].[name] = N'DateReceived');
IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [Grievances] DROP CONSTRAINT [' + @var48 + '];');
UPDATE [Grievances] SET [DateReceived] = '0001-01-01T00:00:00.0000000' WHERE [DateReceived] IS NULL;
ALTER TABLE [Grievances] ALTER COLUMN [DateReceived] datetime2 NOT NULL;
ALTER TABLE [Grievances] ADD DEFAULT '0001-01-01T00:00:00.0000000' FOR [DateReceived];

ALTER TABLE [Grievances] ADD CONSTRAINT [FK_Grievances_GrievanceCategories_GrievanceCategoryId] FOREIGN KEY ([GrievanceCategoryId]) REFERENCES [GrievanceCategories] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250305125259_SLAUpdates', N'9.0.4');

ALTER TABLE [GrievanceCategoryTasks] ADD [UrgencyId] int NULL;

CREATE INDEX [IX_GrievanceCategoryTasks_UrgencyId] ON [GrievanceCategoryTasks] ([UrgencyId]);

ALTER TABLE [GrievanceCategoryTasks] ADD CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_UrgencyId] FOREIGN KEY ([UrgencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250306070530_GrivanceManagement', N'9.0.4');

ALTER TABLE [GrievanceCategoryTasks] DROP CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_UrgencyId];

DROP INDEX [IX_GrievanceCategoryTasks_UrgencyId] ON [GrievanceCategoryTasks];

DECLARE @var49 sysname;
SELECT @var49 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GrievanceCategoryTasks]') AND [c].[name] = N'UrgencyId');
IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [GrievanceCategoryTasks] DROP CONSTRAINT [' + @var49 + '];');
ALTER TABLE [GrievanceCategoryTasks] DROP COLUMN [UrgencyId];

ALTER TABLE [GrievanceCategories] ADD [UrgencyId] int NULL;

CREATE INDEX [IX_GrievanceCategories_UrgencyId] ON [GrievanceCategories] ([UrgencyId]);

ALTER TABLE [GrievanceCategories] ADD CONSTRAINT [FK_GrievanceCategories_SystemCodeDetails_UrgencyId] FOREIGN KEY ([UrgencyId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250306074048_LeveofUrgency', N'9.0.4');

DECLARE @var50 sysname;
SELECT @var50 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'MotherFirstName');
IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var50 + '];');
ALTER TABLE [Households] DROP COLUMN [MotherFirstName];

DECLARE @var51 sysname;
SELECT @var51 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'MotherLastName');
IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var51 + '];');
ALTER TABLE [Households] DROP COLUMN [MotherLastName];

DECLARE @var52 sysname;
SELECT @var52 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'MotherMiddleName');
IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var52 + '];');
ALTER TABLE [Households] DROP COLUMN [MotherMiddleName];

DECLARE @var53 sysname;
SELECT @var53 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Households]') AND [c].[name] = N'MotherOtherNames');
IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [Households] DROP CONSTRAINT [' + @var53 + '];');
ALTER TABLE [Households] DROP COLUMN [MotherOtherNames];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250306083931_RemovedMotherNamesOnHouseholdTable', N'9.0.4');

CREATE TABLE [HouseholdMemberDisabilities] (
    [Id] int NOT NULL IDENTITY,
    [MemberId] int NOT NULL,
    [DisabilityTypeId] int NOT NULL,
    CONSTRAINT [PK_HouseholdMemberDisabilities] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HouseholdMemberDisabilities_HouseholdMembers_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [HouseholdMembers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HouseholdMemberDisabilities_SystemCodeDetails_DisabilityTypeId] FOREIGN KEY ([DisabilityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_HouseholdMemberDisabilities_DisabilityTypeId] ON [HouseholdMemberDisabilities] ([DisabilityTypeId]);

CREATE INDEX [IX_HouseholdMemberDisabilities_MemberId] ON [HouseholdMemberDisabilities] ([MemberId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250306115620_MemberDisabilities', N'9.0.4');

DECLARE @var54 sysname;
SELECT @var54 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdServices]') AND [c].[name] = N'HealthFacilityDistance');
IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdServices] DROP CONSTRAINT [' + @var54 + '];');
ALTER TABLE [HouseholdServices] ALTER COLUMN [HealthFacilityDistance] decimal(18,2) NULL;

ALTER TABLE [HouseholdMembers] ADD [IsLactatingId] int NULL;

DECLARE @var55 sysname;
SELECT @var55 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'CreatedById');
IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var55 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [CreatedById] nvarchar(450) NULL;

CREATE INDEX [IX_HouseholdMembers_IsLactatingId] ON [HouseholdMembers] ([IsLactatingId]);

CREATE INDEX [IX_AspNetUsers_CreatedById] ON [AspNetUsers] ([CreatedById]);

ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId] FOREIGN KEY ([IsLactatingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250311055635_LactatingMotherDetails', N'9.0.4');

DECLARE @var56 sysname;
SELECT @var56 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholdCharacteristics]') AND [c].[name] = N'TotalPlotsArea');
IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholdCharacteristics] DROP CONSTRAINT [' + @var56 + '];');
ALTER TABLE [ThirdPartyHouseholdCharacteristics] ALTER COLUMN [TotalPlotsArea] decimal(18,2) NULL;

DECLARE @var57 sysname;
SELECT @var57 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ThirdPartyHouseholdCharacteristics]') AND [c].[name] = N'NonAgriculturalLandTotalPlotsArea');
IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [ThirdPartyHouseholdCharacteristics] DROP CONSTRAINT [' + @var57 + '];');
ALTER TABLE [ThirdPartyHouseholdCharacteristics] ALTER COLUMN [NonAgriculturalLandTotalPlotsArea] decimal(18,2) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250311063932_PlotAreaSize', N'9.0.4');

ALTER TABLE [Households] ADD [PartnerApprovedById] nvarchar(450) NULL;

ALTER TABLE [Households] ADD [PartnerApprovedOn] datetime2 NULL;

ALTER TABLE [Households] ADD [PartnerApproverComments] nvarchar(max) NULL;

CREATE INDEX [IX_Households_PartnerApprovedById] ON [Households] ([PartnerApprovedById]);

ALTER TABLE [Households] ADD CONSTRAINT [FK_Households_AspNetUsers_PartnerApprovedById] FOREIGN KEY ([PartnerApprovedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250311092208_PartnerApprovalFields', N'9.0.4');

EXEC sp_rename N'[AspNetUsers].[DateOfBirh]', N'DateOfBirth', 'COLUMN';

ALTER TABLE [RegistrationPeriodCentres] ADD [ClosedById] nvarchar(450) NULL;

ALTER TABLE [RegistrationPeriodCentres] ADD [ClosedOn] datetime2 NULL;

DROP INDEX [IX_EnumeratorDevices_StatusId] ON [EnumeratorDevices];
DECLARE @var58 sysname;
SELECT @var58 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EnumeratorDevices]') AND [c].[name] = N'StatusId');
IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [EnumeratorDevices] DROP CONSTRAINT [' + @var58 + '];');
UPDATE [EnumeratorDevices] SET [StatusId] = 0 WHERE [StatusId] IS NULL;
ALTER TABLE [EnumeratorDevices] ALTER COLUMN [StatusId] int NOT NULL;
ALTER TABLE [EnumeratorDevices] ADD DEFAULT 0 FOR [StatusId];
CREATE INDEX [IX_EnumeratorDevices_StatusId] ON [EnumeratorDevices] ([StatusId]);

CREATE INDEX [IX_RegistrationPeriodCentres_ClosedById] ON [RegistrationPeriodCentres] ([ClosedById]);

ALTER TABLE [RegistrationPeriodCentres] ADD CONSTRAINT [FK_RegistrationPeriodCentres_AspNetUsers_ClosedById] FOREIGN KEY ([ClosedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250329102728_ApplicationUserDateOfBirth', N'9.0.4');

DECLARE @var59 sysname;
SELECT @var59 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Devices]') AND [c].[name] = N'APILevel');
IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [Devices] DROP CONSTRAINT [' + @var59 + '];');
ALTER TABLE [Devices] DROP COLUMN [APILevel];

ALTER TABLE [Devices] ADD [APILevelId] int NULL;

ALTER TABLE [Devices] ADD [ReasonForBlackListingId] int NULL;

CREATE INDEX [IX_Devices_APILevelId] ON [Devices] ([APILevelId]);

CREATE INDEX [IX_Devices_ReasonForBlackListingId] ON [Devices] ([ReasonForBlackListingId]);

ALTER TABLE [Devices] ADD CONSTRAINT [FK_Devices_SystemCodeDetails_APILevelId] FOREIGN KEY ([APILevelId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Devices] ADD CONSTRAINT [FK_Devices_SystemCodeDetails_ReasonForBlackListingId] FOREIGN KEY ([ReasonForBlackListingId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250403093002_DeviceBlacklistingAndApiLevels', N'9.0.4');

CREATE TABLE [SelfRegisteredEnumeratorQualificationDocument] (
    [Id] int NOT NULL IDENTITY,
    [PartnerId] int NOT NULL,
    [DocumentTypeId] int NOT NULL,
    [FileName] nvarchar(max) NULL,
    [FilePath] nvarchar(max) NULL,
    [EnumeratorId] int NULL,
    [SelfRegisteredEnumeratorId] int NULL,
    CONSTRAINT [PK_SelfRegisteredEnumeratorQualificationDocument] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SelfRegisteredEnumeratorQualificationDocument_Enumerators_EnumeratorId] FOREIGN KEY ([EnumeratorId]) REFERENCES [Enumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumeratorQualificationDocument_SelfRegisteredEnumerators_SelfRegisteredEnumeratorId] FOREIGN KEY ([SelfRegisteredEnumeratorId]) REFERENCES [SelfRegisteredEnumerators] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SelfRegisteredEnumeratorQualificationDocument_SystemCodeDetails_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SelfRegisteredEnumeratorQualificationDocument_DocumentTypeId] ON [SelfRegisteredEnumeratorQualificationDocument] ([DocumentTypeId]);

CREATE INDEX [IX_SelfRegisteredEnumeratorQualificationDocument_EnumeratorId] ON [SelfRegisteredEnumeratorQualificationDocument] ([EnumeratorId]);

CREATE INDEX [IX_SelfRegisteredEnumeratorQualificationDocument_SelfRegisteredEnumeratorId] ON [SelfRegisteredEnumeratorQualificationDocument] ([SelfRegisteredEnumeratorId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250404061602_EnumeratorQualificationDocs', N'9.0.4');

ALTER TABLE [HouseholdCharacteristics] ADD [DrySeasonSameAsRainySeasonWaterSourceId] int NULL;

CREATE INDEX [IX_HouseholdCharacteristics_DrySeasonSameAsRainySeasonWaterSourceId] ON [HouseholdCharacteristics] ([DrySeasonSameAsRainySeasonWaterSourceId]);

ALTER TABLE [HouseholdCharacteristics] ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonSameAsRainySeasonWaterSourceId] FOREIGN KEY ([DrySeasonSameAsRainySeasonWaterSourceId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250404141158_DrySeasonDetailsUpdates', N'9.0.4');

ALTER TABLE [HouseholdServices] ADD [PrimarySchoolWalkingTimeId] int NULL;

CREATE INDEX [IX_HouseholdServices_PrimarySchoolWalkingTimeId] ON [HouseholdServices] ([PrimarySchoolWalkingTimeId]);

ALTER TABLE [HouseholdServices] ADD CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_PrimarySchoolWalkingTimeId] FOREIGN KEY ([PrimarySchoolWalkingTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250408124306_HouseholdServices', N'9.0.4');

ALTER TABLE [HouseholdMembers] ADD [AgriculturalActivityTypeId] int NULL;

CREATE INDEX [IX_HouseholdMembers_AgriculturalActivityTypeId] ON [HouseholdMembers] ([AgriculturalActivityTypeId]);

ALTER TABLE [HouseholdMembers] ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_AgriculturalActivityTypeId] FOREIGN KEY ([AgriculturalActivityTypeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250409045930_AgriculturalActivity', N'9.0.4');

DECLARE @var60 sysname;
SELECT @var60 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegistrationPeriods]') AND [c].[name] = N'AverageTime');
IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [RegistrationPeriods] DROP CONSTRAINT [' + @var60 + '];');
ALTER TABLE [RegistrationPeriods] DROP COLUMN [AverageTime];

ALTER TABLE [RegistrationPeriods] ADD [AverageTimeId] int NULL;

CREATE INDEX [IX_RegistrationPeriods_AverageTimeId] ON [RegistrationPeriods] ([AverageTimeId]);

ALTER TABLE [RegistrationPeriods] ADD CONSTRAINT [FK_RegistrationPeriods_SystemCodes_AverageTimeId] FOREIGN KEY ([AverageTimeId]) REFERENCES [SystemCodes] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250416061908_AddAverageTimePerHousehold', N'9.0.4');

ALTER TABLE [RegistrationPeriods] DROP CONSTRAINT [FK_RegistrationPeriods_SystemCodes_AverageTimeId];

ALTER TABLE [RegistrationPeriods] ADD CONSTRAINT [FK_RegistrationPeriods_SystemCodeDetails_AverageTimeId] FOREIGN KEY ([AverageTimeId]) REFERENCES [SystemCodeDetails] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250416063649_AddAverageTimePerHouseholdFix', N'9.0.4');

DROP INDEX [IX_RegistrationPeriods_AverageTimeId] ON [RegistrationPeriods];
DECLARE @var61 sysname;
SELECT @var61 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegistrationPeriods]') AND [c].[name] = N'AverageTimeId');
IF @var61 IS NOT NULL EXEC(N'ALTER TABLE [RegistrationPeriods] DROP CONSTRAINT [' + @var61 + '];');
UPDATE [RegistrationPeriods] SET [AverageTimeId] = 0 WHERE [AverageTimeId] IS NULL;
ALTER TABLE [RegistrationPeriods] ALTER COLUMN [AverageTimeId] int NOT NULL;
ALTER TABLE [RegistrationPeriods] ADD DEFAULT 0 FOR [AverageTimeId];
CREATE INDEX [IX_RegistrationPeriods_AverageTimeId] ON [RegistrationPeriods] ([AverageTimeId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250416064907_MakeAverageTimePerHouseholdNotNull', N'9.0.4');

DECLARE @var62 sysname;
SELECT @var62 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HouseholdCharacteristics]') AND [c].[name] = N'TotalPlotsArea');
IF @var62 IS NOT NULL EXEC(N'ALTER TABLE [HouseholdCharacteristics] DROP CONSTRAINT [' + @var62 + '];');
ALTER TABLE [HouseholdCharacteristics] ALTER COLUMN [TotalPlotsArea] decimal(18,2) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250422120426_HouseholdMembersTotalArea', N'9.0.4');

DECLARE @var63 sysname;
SELECT @var63 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredPartners]') AND [c].[name] = N'DocumentTypeOne');
IF @var63 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredPartners] DROP CONSTRAINT [' + @var63 + '];');
ALTER TABLE [SelfRegisteredPartners] DROP COLUMN [DocumentTypeOne];

DECLARE @var64 sysname;
SELECT @var64 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SelfRegisteredPartners]') AND [c].[name] = N'DocumentTypeTwo');
IF @var64 IS NOT NULL EXEC(N'ALTER TABLE [SelfRegisteredPartners] DROP CONSTRAINT [' + @var64 + '];');
ALTER TABLE [SelfRegisteredPartners] DROP COLUMN [DocumentTypeTwo];

ALTER TABLE [SelfRegisteredPartners] ADD [AuthorizedDataRequestForm] nvarchar(max) NULL;

ALTER TABLE [SelfRegisteredPartners] ADD [DataPrivacyDocument] nvarchar(max) NULL;

ALTER TABLE [SelfRegisteredPartners] ADD [DataProtectionPolicy] nvarchar(max) NULL;

ALTER TABLE [SelfRegisteredPartners] ADD [MOUForm] nvarchar(max) NULL;

ALTER TABLE [SelfRegisteredPartners] ADD [RegistrationCertificateForm] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250429063524_DataRequestForms', N'9.0.4');

COMMIT;
GO

