USE [USRMISLIVE]
GO


CREATE TABLE [dbo].[__EFMigrationsHistory]
(
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
	CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetRoleClaims]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
	CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetRoles]
(
	[Id] [nvarchar](450) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NOT NULL,
	[CreatedById] [nvarchar](max) NULL,
	[AccessLevelId] [int] NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](max) NULL,
	[ReviewedOn] [datetime2](7) NULL,
	[ReviewedById] [nvarchar](max) NULL,
	[Name] [nvarchar](256) NULL,
	[NormalizedName] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetUserClaims]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
	CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetUserLogins]
(
	[LoginProvider] [nvarchar](450) NOT NULL,
	[ProviderKey] [nvarchar](450) NOT NULL,
	[ProviderDisplayName] [nvarchar](max) NULL,
	[UserId] [nvarchar](450) NOT NULL,
	CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetUserRoles]
(
	[UserId] [nvarchar](450) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetUsers]
(
	[Id] [nvarchar](450) NOT NULL,
	[FirstName] [nvarchar](50) NOT NULL,
	[MiddleName] [nvarchar](50) NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[LastActivityDate] [datetime2](7) NULL,
	[Avatar] [nvarchar](70) NULL,
	[CreatedById] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NOT NULL,
	[DeactivateDate] [datetime2](7) NULL,
	[LastPasswordChangedDate] [datetime2](7) NULL,
	[Department] [nvarchar](100) NULL,
	[Email] [nvarchar](256) NOT NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[ActivityDate] [datetime2](7) NULL,
	[IsApproved] [bit] NOT NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[IsLocked] [bit] NOT NULL,
	[LoginDate] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](max) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[PasswordChangedOn] [datetime2](7) NULL,
	[PasswordHash] [nvarchar](256) NULL,
	[PhoneNumber] [nvarchar](12) NOT NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[SecurityStamp] [nvarchar](256) NULL,
	[UserName] [nvarchar](256) NOT NULL,
	[StaffNo] [nvarchar](100) NULL,
	[NationalIdNo] [nvarchar](12) NULL,
	[RoleId] [nvarchar](450) NULL,
	[DistrictId] [int] NULL,
	[UserStateId] [int] NULL,
	[UserRegionId] [int] NULL,
	[RegistrationPointId] [int] NULL,
	[ExpiryDate] [datetime2](7) NULL,
	[NormalizedUserName] [nvarchar](256) NULL,
	[NormalizedEmail] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEnd] [datetimeoffset](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
	CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AspNetUserTokens]
(
	[UserId] [nvarchar](450) NOT NULL,
	[LoginProvider] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](450) NOT NULL,
	[Value] [nvarchar](max) NULL,
	CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[LoginProvider] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AuditTrail]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NULL,
	[Date] [datetime2](7) NOT NULL,
	[UserAgent] [nvarchar](max) NULL,
	[RequestIpAddress] [nvarchar](max) NULL,
	[ChangeType] [nvarchar](max) NULL,
	[TableName] [nvarchar](max) NULL,
	[RecordId] [nvarchar](max) NULL,
	[OldValue] [nvarchar](max) NULL,
	[NewValue] [nvarchar](max) NULL,
	[PCName] [nvarchar](max) NULL,
	[Description] [nvarchar](max) NULL,
	CONSTRAINT [PK_AuditTrail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[AuditTrailTables]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Module] [nvarchar](max) NULL,
	[Tables] [nvarchar](max) NULL,
	[Link] [nvarchar](max) NULL,
	CONSTRAINT [PK_AuditTrailTables] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[ChangeDocuments]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChangeId] [int] NOT NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePath] [nvarchar](max) NULL,
	[CategoryId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_ChangeDocuments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[ChangeHistory]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChangeId] [int] NOT NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[CommunityId] [int] NULL,
	[IdentityNumber] [nvarchar](max) NULL,
	[OtherIdentityType] [nvarchar](max) NULL,
	[IdentityTypeId] [int] NULL,
	[DateOfBirth] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_ChangeHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[ChangeNotes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ChangeId] [int] NOT NULL,
	[CreatedById] [nvarchar](450) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[Note] [nvarchar](max) NULL,
	CONSTRAINT [PK_ChangeNotes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Changes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[ChangeTypeId] [int] NOT NULL,
	[ReportedByTypeId] [int] NULL,
	[ReportedByName] [nvarchar](max) NULL,
	[ReportedByIdNo] [nvarchar](max) NULL,
	[ReportedByPhone] [nvarchar](max) NULL,
	[ReportedBySexId] [int] NULL,
	[ReceivedBy] [nvarchar](max) NULL,
	[ReceivedOn] [datetime2](7) NOT NULL,
	[Designation] [nvarchar](max) NULL,
	[RejectedById] [nvarchar](max) NULL,
	[RejectedOn] [datetime2](7) NULL,
	[HouseholdMemberId] [int] NULL,
	[DeceasedMemberId] [int] NULL,
	[UpdatedMemberId] [int] NULL,
	[IdentityNumber] [nvarchar](max) NULL,
	[OtherIdentityType] [nvarchar](max) NULL,
	[IdentityTypeId] [int] NULL,
	[DateOfBirth] [datetime2](7) NULL,
	[ReporterDistrictId] [int] NULL,
	[CommunityId] [int] NULL,
	[Reason] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[StatusId] [int] NOT NULL,
	[UpdatedCommunityId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Changes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[combined_df]
(
	[Column 0] [varchar](500) NULL,
	[Registration date] [varchar](500) NULL,
	[Programme Recipient Type] [varchar](500) NULL,
	[SCOPE ID] [varchar](500) NULL,
	[consent_given] [varchar](500) NULL,
	[declaration_first_name] [varchar](500) NULL,
	[declaration_second_name] [varchar](500) NULL,
	[declaration_third_name] [varchar](500) NULL,
	[declaration_fourth_name] [varchar](500) NULL,
	[applicant_data-unique_id_type] [varchar](500) NULL,
	[applicant_data-unique_id_type_other] [varchar](500) NULL,
	[applicant_data-Unique_ID_No] [varchar](500) NULL,
	[applicant_data-state] [varchar](500) NULL,
	[applicant_data-district] [varchar](500) NULL,
	[applicant_data-village] [varchar](500) NULL,
	[applicant_data-applicant_first_name] [varchar](500) NULL,
	[applicant_data-applicant_second_name] [varchar](500) NULL,
	[applicant_data-applicant_third_name] [varchar](500) NULL,
	[applicant_data-applicant_fourth_name] [varchar](500) NULL,
	[serial_no_in_individuals_sheet] [varchar](500) NULL,
	[applicant_data-applicant_is_household_member] [varchar](500) NULL,
	[applicant_data-relationship_of_applicant] [varchar](500) NULL,
	[applicant_data-applicant_is_hh_head] [varchar](500) NULL,
	[applicant_data-main_phone_no] [varchar](500) NULL,
	[applicant_data-main_phone_no_owner] [varchar](500) NULL,
	[applicant_data-has_alternative_phone_no] [varchar](500) NULL,
	[applicant_data-alternative_phone_no] [varchar](500) NULL,
	[applicant_data-onwer_alternative_phone_no] [varchar](500) NULL,
	[applicant_data-address] [varchar](500) NULL,
	[applicant_data-gps_location-Latitude] [varchar](500) NULL,
	[applicant_data-gps_location-Longitude] [varchar](500) NULL,
	[applicant_data-gps_location-Altitude] [varchar](500) NULL,
	[applicant_data-no_of_members_in_hh] [varchar](500) NULL,
	[applicant_data-is_a_resident] [varchar](500) NULL,
	[applicant_data-resident_period] [varchar](500) NULL,
	[housing-housetype] [varchar](500) NULL,
	[housing-housetype_other] [varchar](500) NULL,
	[housing-living_arrangement] [varchar](500) NULL,
	[housing-living_arrangement_other] [varchar](500) NULL,
	[displacement-hh_an_idp_household] [varchar](500) NULL,
	[displacement-state_IDP] [varchar](500) NULL,
	[displacement-district_IDP] [varchar](500) NULL,
	[displacement-hh_in_idp_camp] [varchar](500) NULL,
	[displacement-IDP_Camp] [varchar](500) NULL,
	[displacement-hh_in_host_community] [varchar](500) NULL,
	[displacement-hh_returnee] [varchar](500) NULL,
	[displacement-returnee from] [varchar](500) NULL,
	[displacement-returnee_state] [varchar](500) NULL,
	[displacement-returnee_district] [varchar](500) NULL,
	[displacement-returnee_country] [varchar](500) NULL,
	[displacement-returnee_country_other] [varchar](500) NULL,
	[displacement-refugee_status] [varchar](500) NULL,
	[displacement-refugees_country] [varchar](500) NULL,
	[displacement-refugees_country_other] [varchar](500) NULL,
	[displacement-members_move] [varchar](500) NULL,
	[displacement-movement_months] [varchar](500) NULL,
	[housing-drinking_water_source] [varchar](500) NULL,
	[housing-drinking_water_source_other] [varchar](500) NULL,
	[housing-time_to_water_source] [varchar](500) NULL,
	[housing-lighting_source] [varchar](500) NULL,
	[housing-lighting_source_other] [varchar](500) NULL,
	[housing-energy_cooking] [varchar](500) NULL,
	[housing-energy_cooking_other] [varchar](500) NULL,
	[housing-toilet_present] [varchar](500) NULL,
	[housing-toilet_type] [varchar](500) NULL,
	[housing-toilet_type_other] [varchar](500) NULL,
	[housing-toilet_shared_with_other_hhs] [varchar](500) NULL,
	[housing-hh_sharing_toilet] [varchar](500) NULL,
	[housing-rooms] [varchar](500) NULL,
	[housing-roof_material] [varchar](500) NULL,
	[housing-roof_material_other] [varchar](500) NULL,
	[housing-floor_material] [varchar](500) NULL,
	[housing-floor_material_other] [varchar](500) NULL,
	[livelihood-income_sources] [varchar](500) NULL,
	[livelihood-income_sources_other] [varchar](500) NULL,
	[livelihood-main_income_source] [varchar](500) NULL,
	[livelihood-months_hh_head_away] [varchar](500) NULL,
	[livelihood-engage_fishing] [varchar](500) NULL,
	[sources_of_income-access_to_agric_land] [varchar](500) NULL,
	[sources_of_income-area_agric_land] [varchar](500) NULL,
	[sources_of_income-unit_of_land_measure] [varchar](500) NULL,
	[sources_of_income-land_tenure] [varchar](500) NULL,
	[sources_of_income-land_tenure_other] [varchar](500) NULL,
	[sources_of_income-hh_members_own_non_agric_land] [varchar](500) NULL,
	[sources_of_income-hh_own_real_estate] [varchar](500) NULL,
	[sources_of_income-raise_livestock] [varchar](500) NULL,
	[sources_of_income-cattle] [varchar](500) NULL,
	[sources_of_income-goats_sheep] [varchar](500) NULL,
	[sources_of_income-chikcen] [varchar](500) NULL,
	[sources_of_income-horses] [varchar](500) NULL,
	[sources_of_income-camels] [varchar](500) NULL,
	[sources_of_income-donkeys] [varchar](500) NULL,
	[sources_of_income-air_conditioner] [varchar](500) NULL,
	[sources_of_income-refrigerator] [varchar](500) NULL,
	[sources_of_income-washing_machine] [varchar](500) NULL,
	[sources_of_income-charcoal_stove] [varchar](500) NULL,
	[sources_of_income-electric_stove] [varchar](500) NULL,
	[sources_of_income-gas_stove] [varchar](500) NULL,
	[sources_of_income-television] [varchar](500) NULL,
	[sources_of_income-computer_equipment] [varchar](500) NULL,
	[sources_of_income-satellite_dish] [varchar](500) NULL,
	[sources_of_income-generator] [varchar](500) NULL,
	[sources_of_income-solar_panel] [varchar](500) NULL,
	[sources_of_income-car] [varchar](500) NULL,
	[sources_of_income-motorcycle] [varchar](500) NULL,
	[sources_of_income-truck] [varchar](500) NULL,
	[sources_of_income-mini_bus] [varchar](500) NULL,
	[sources_of_income-tractor] [varchar](500) NULL,
	[sources_of_income-boat_motorized] [varchar](500) NULL,
	[sources_of_income-boat_non_monitorized] [varchar](500) NULL,
	[access_to_services-primary_school_non_quranic] [varchar](500) NULL,
	[access_to_services-primary_school_quranic] [varchar](500) NULL,
	[access_to_services-time_to_reach_health_facility] [varchar](500) NULL,
	[access_to_services-distance_health_facility] [varchar](500) NULL,
	[access_to_services-freq_mobile_clinic_visits] [varchar](500) NULL,
	[PARENT_KEY] [varchar](500) NULL,
	[source] [varchar](500) NULL,
	[displacement-returnee_from] [varchar](500) NULL,
	[housing-electricity_source_other] [varchar](500) NULL
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[Communities]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[DesignationId] [int] NULL,
	[DistrictId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Communities] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[CommunityValidationListDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[CommunityValidationListId] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[ReasonId] [int] NULL,
	[ActionedOn] [datetime2](7) NULL,
	[ActionedById] [nvarchar](450) NULL,
	[Remarks] [nvarchar](max) NULL,
	CONSTRAINT [PK_CommunityValidationListDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[CommunityValidationLists]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CommunityValidationId] [int] NOT NULL,
	[CommunityId] [int] NOT NULL,
	[Households] [int] NOT NULL,
	[Rejected] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[ApprovalRemarks] [nvarchar](max) NULL,
	[SignedValidationList] [nvarchar](max) NULL,
	CONSTRAINT [PK_CommunityValidationLists] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[CommunityValidations]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RegistrationPoints] [int] NOT NULL,
	[Households] [int] NOT NULL,
	[Rejected] [int] NOT NULL,
	[DistrictId] [int] NULL,
	[CommunityId] [int] NULL,
	[RegionId] [int] NULL,
	[StateId] [int] NULL,
	[Notes] [nvarchar](max) NULL,
	[StatusId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_CommunityValidations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[County]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[StateId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_County] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[CrfHouseholdMembers]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[NationalIdNo] [nvarchar](max) NULL,
	[HoHMother3rdName] [nvarchar](max) NULL,
	[SecondMemberName] [nvarchar](max) NULL,
	[ThirdMemberName] [nvarchar](max) NULL,
	[HoHMother4thName] [nvarchar](max) NULL,
	[OtherIdTypeNumber] [nvarchar](max) NULL,
	[OtherIdTypeOther] [nvarchar](max) NULL,
	[PreNatalCare] [nvarchar](max) NULL,
	[ParentKey] [nvarchar](max) NULL,
	[AgeYears] [nvarchar](max) NULL,
	[AgricultureTypes] [nvarchar](max) NULL,
	[BirthMonth] [nvarchar](max) NULL,
	[CanRead] [nvarchar](max) NULL,
	[Sex] [nvarchar](max) NULL,
	[MainActivityLast7Days] [nvarchar](max) NULL,
	[HoHMother1stName] [nvarchar](max) NULL,
	[FatherResidesInHH] [nvarchar](max) NULL,
	[DateOfBirth] [nvarchar](max) NULL,
	[AgeInMonthsLessThan1Yr] [nvarchar](max) NULL,
	[RelationshipToHoHOther] [nvarchar](max) NULL,
	[RosterKey] [nvarchar](max) NULL,
	[OtherIdType] [nvarchar](max) NULL,
	[SerialNumberMother] [nvarchar](max) NULL,
	[HoHMother2ndName] [nvarchar](max) NULL,
	[SerialNumberFather] [nvarchar](max) NULL,
	[MotherResidesInHH] [nvarchar](max) NULL,
	[Lactating] [nvarchar](max) NULL,
	[Pregnant] [nvarchar](max) NULL,
	[FourthMemberName] [nvarchar](max) NULL,
	[HealthInsurance] [nvarchar](max) NULL,
	[SchoolingCurrently] [nvarchar](max) NULL,
	[MaritalStatus] [nvarchar](max) NULL,
	[SchooledBefore] [nvarchar](max) NULL,
	[LevelOfSchooling] [nvarchar](max) NULL,
	[Malnutrition] [nvarchar](max) NULL,
	[Treatment] [nvarchar](max) NULL,
	[Vaccination] [nvarchar](max) NULL,
	[RelationshipToHoH] [nvarchar](max) NULL,
	[Disability] [nvarchar](max) NULL,
	[HighestEducation] [nvarchar](max) NULL,
	[KnowExactAge] [nvarchar](max) NULL,
	[WorkedLast7Days] [nvarchar](max) NULL,
	[MemberSerialNo] [nvarchar](max) NULL,
	[SectorLast7Days] [nvarchar](max) NULL,
	[SectorLast7DaysOther] [nvarchar](max) NULL,
	[FirstMemberName] [nvarchar](max) NULL,
	[WillingToWorkLast7Days] [nvarchar](max) NULL,
	[CanWrite] [nvarchar](max) NULL,
	[ChronicIllness] [nvarchar](max) NULL,
	[ImportId] [int] NULL,
	CONSTRAINT [PK_CrfHouseholdMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[CrfHouseholds]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RelationshipOfApplicant] [nvarchar](max) NULL,
	[RaiseLivestock] [nvarchar](max) NULL,
	[SecondName] [nvarchar](max) NULL,
	[DeclarationSecondName] [nvarchar](max) NULL,
	[DeclarationThirdName] [nvarchar](max) NULL,
	[ElectricStove] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[DistrictIdp] [nvarchar](max) NULL,
	[UniqueIdType] [nvarchar](max) NULL,
	[UniqueIdTypeOther] [nvarchar](max) NULL,
	[AccessToServicesFreqMobileClinicVisits] [nvarchar](max) NULL,
	[State] [nvarchar](max) NULL,
	[District] [nvarchar](max) NULL,
	[Village] [nvarchar](max) NULL,
	[GoatsSheep] [nvarchar](max) NULL,
	[SerialNoInIndividualsSheet] [nvarchar](max) NULL,
	[UniqueIdNo] [nvarchar](max) NULL,
	[GpsLocationAltitude] [nvarchar](max) NULL,
	[SolarPanel] [nvarchar](max) NULL,
	[LandTenureOther] [nvarchar](max) NULL,
	[ResidentPeriod] [nvarchar](max) NULL,
	[LandTenure] [nvarchar](max) NULL,
	[MembersMove] [nvarchar](max) NULL,
	[MiniBus] [nvarchar](max) NULL,
	[HHMembersOwnNonAgricLand] [nvarchar](max) NULL,
	[BoatNonMonitorized] [nvarchar](max) NULL,
	[ProgrammeRecipientType] [nvarchar](max) NULL,
	[Address] [nvarchar](max) NULL,
	[GpsLocationLatitude] [float] NOT NULL,
	[GpsLocationLongitude] [float] NOT NULL,
	[HHInIdpCamp] [nvarchar](max) NULL,
	[NoOfMembersInHH] [int] NOT NULL,
	[IsHouseholdMember] [nvarchar](max) NULL,
	[ReturneeCountry] [nvarchar](max) NULL,
	[HHOwnRealEstate] [nvarchar](max) NULL,
	[ThirdName] [nvarchar](max) NULL,
	[FourthName] [nvarchar](max) NULL,
	[HasAlternativePhoneNo] [nvarchar](max) NULL,
	[AccessToAgricLand] [nvarchar](max) NULL,
	[HHReturnee] [nvarchar](max) NULL,
	[HousingEnergyCooking] [nvarchar](max) NULL,
	[ReturneeState] [nvarchar](max) NULL,
	[SatelliteDish] [nvarchar](max) NULL,
	[ReturneeFrom] [nvarchar](max) NULL,
	[ReturneeCountryOther] [nvarchar](max) NULL,
	[ReturneeDistrict] [nvarchar](max) NULL,
	[RefugeesCountry] [nvarchar](max) NULL,
	[RefugeesCountryOther] [nvarchar](max) NULL,
	[RegistrationDate] [nvarchar](max) NULL,
	[MovementMonths] [nvarchar](max) NULL,
	[ParentKey] [nvarchar](max) NULL,
	[HousingLightingSourceOther] [nvarchar](max) NULL,
	[HousingLivingArrangement] [nvarchar](max) NULL,
	[HousingRoofMaterialOther] [nvarchar](max) NULL,
	[HousingRooms] [nvarchar](max) NULL,
	[HousingEnergyCookingOther] [nvarchar](max) NULL,
	[HousingFloorMaterial] [nvarchar](max) NULL,
	[HousingToiletType] [nvarchar](max) NULL,
	[HousingLivingArrangementOther] [nvarchar](max) NULL,
	[HousingRoofMaterial] [nvarchar](max) NULL,
	[HousingFloorMaterialOther] [nvarchar](max) NULL,
	[HousingHHSharingToilet] [nvarchar](max) NULL,
	[HousingToiletTypeOther] [nvarchar](max) NULL,
	[IsAResident] [nvarchar](max) NULL,
	[IsHHHead] [nvarchar](max) NULL,
	[IdpCamp] [nvarchar](max) NULL,
	[HousingLightingSource] [nvarchar](max) NULL,
	[HousingToiletSharedWithOtherHhs] [nvarchar](max) NULL,
	[HousingTimeToWaterSource] [nvarchar](max) NULL,
	[HousingToiletPresent] [nvarchar](max) NULL,
	[HousingHousetype] [nvarchar](max) NULL,
	[HousingHousetypeOther] [nvarchar](max) NULL,
	[LivelihoodMainIncomeSource] [nvarchar](max) NULL,
	[LivelihoodMonthsHhHeadAway] [nvarchar](max) NULL,
	[MainPhoneNo] [nvarchar](max) NULL,
	[MainPhoneNoOwner] [nvarchar](max) NULL,
	[LivelihoodIncomeSourcesOther] [nvarchar](max) NULL,
	[AccessToServicesPrimarySchoolNonQuranic] [nvarchar](max) NULL,
	[CharcoalStove] [nvarchar](max) NULL,
	[UnitOfLandMeasure] [nvarchar](max) NULL,
	[LivelihoodEngageFishing] [nvarchar](max) NULL,
	[LivelihoodIncomeSources] [nvarchar](max) NULL,
	[HousingDrinkingWaterSource] [nvarchar](max) NULL,
	[HousingDrinkingWaterSourceOther] [nvarchar](max) NULL,
	[RefugeeStatus] [nvarchar](max) NULL,
	[Cattle] [nvarchar](max) NULL,
	[HHInHostCommunity] [nvarchar](max) NULL,
	[DeclarationFirstName] [nvarchar](max) NULL,
	[Horses] [nvarchar](max) NULL,
	[Camels] [nvarchar](max) NULL,
	[Donkeys] [nvarchar](max) NULL,
	[BoatMotorized] [nvarchar](max) NULL,
	[Refrigerator] [nvarchar](max) NULL,
	[WashingMachine] [nvarchar](max) NULL,
	[ConsentGiven] [nvarchar](max) NULL,
	[GasStove] [nvarchar](max) NULL,
	[HHAnIdpHousehold] [nvarchar](max) NULL,
	[Television] [nvarchar](max) NULL,
	[DeclarationFourthName] [nvarchar](max) NULL,
	[ScopeId] [nvarchar](max) NULL,
	[Generator] [nvarchar](max) NULL,
	[StateIdp] [nvarchar](max) NULL,
	[Car] [nvarchar](max) NULL,
	[Motorcycle] [nvarchar](max) NULL,
	[Truck] [nvarchar](max) NULL,
	[OnwerAlternativePhoneNo] [nvarchar](max) NULL,
	[Tractor] [nvarchar](max) NULL,
	[Chicken] [nvarchar](max) NULL,
	[ComputerEquipment] [nvarchar](max) NULL,
	[AirConditioner] [nvarchar](max) NULL,
	[AlternativePhoneNo] [nvarchar](max) NULL,
	[AreaAgricLand] [nvarchar](max) NULL,
	[AccessToServicesPrimarySchoolQuranic] [nvarchar](max) NULL,
	[AccessToServicesTimeToReachHealthFacility] [nvarchar](max) NULL,
	[AccessToServicesDistanceHealthFacility] [nvarchar](max) NULL,
	[ImportId] [int] NULL,
	[Clean] [bit] NOT NULL,
	[Migrated] [bit] NOT NULL,
	CONSTRAINT [PK_CrfHouseholds] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataBreaches]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Description] [nvarchar](max) NOT NULL,
	[Scope] [nvarchar](max) NOT NULL,
	[Location] [nvarchar](max) NULL,
	[CauseId] [int] NOT NULL,
	[ActionTaken] [nvarchar](max) NULL,
	[NotifiedOn] [datetime2](7) NULL,
	[NotificationMethodId] [int] NULL,
	[StatusId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ClosedOn] [datetime2](7) NULL,
	[ClosedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_DataBreaches] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataRequestDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DataRequestId] [int] NOT NULL,
	[DataField] [nvarchar](max) NULL,
	[DataOperator] [nvarchar](max) NULL,
	[DataValueOne] [nvarchar](max) NULL,
	[DataValueTwo] [nvarchar](max) NULL,
	CONSTRAINT [PK_DataRequestDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataRequestFields]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DataRequestId] [int] NOT NULL,
	[FieldName] [nvarchar](max) NULL,
	[IsAllowed] [bit] NOT NULL,
	CONSTRAINT [PK_DataRequestFields] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataRequestHouseholds]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[DataRequestId] [int] NOT NULL,
	CONSTRAINT [PK_DataRequestHouseholds] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataRequests]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PartnerId] [int] NOT NULL,
	[DataFormatId] [int] NOT NULL,
	[Remarks] [nvarchar](max) NULL,
	[StatusId] [int] NOT NULL,
	[StatusChangedById] [nvarchar](max) NULL,
	[DateStatusChanged] [datetime2](7) NULL,
	[StatusChangeRemarks] [nvarchar](max) NULL,
	[Processed] [bit] NOT NULL,
	[DateProcessed] [datetime2](7) NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePassword] [nvarchar](max) NULL,
	[DataTypeId] [int] NOT NULL,
	[TargetHouseholds] [int] NULL,
	[HouseholdsQueryResults] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[DataRequestCode] [nvarchar](max) NULL,
	[DataUrgencyId] [int] NULL,
	[WelfareScoreExpressionId] [int] NULL,
	[WelfareScore] [float] NULL,
	[WelfareScore2] [float] NULL,
	[ExludePreviousHouseholdsId] [int] NULL,
	[CRFFormatTypeId] [int] NULL,
	CONSTRAINT [PK_DataRequests] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataSharingMatrices]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PartnerTypeId] [int] NOT NULL,
	[DataRequestTypeId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_DataSharingMatrices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataSharingMatrixDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DataSharingMatrixId] [int] NOT NULL,
	[DataRequestFormatId] [int] NOT NULL,
	CONSTRAINT [PK_DataSharingMatrixDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataValidationExceptions]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DataValidationRuleId] [int] NOT NULL,
	[CrfHouseholdId] [int] NULL,
	[CrfHouseholdMemberId] [int] NULL,
	[ExceptionValue] [nvarchar](max) NULL,
	CONSTRAINT [PK_DataValidationExceptions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[DataValidationRules]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[TypeId] [int] NOT NULL,
	CONSTRAINT [PK_DataValidationRules] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Devices]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SerialNumber] [nvarchar](max) NOT NULL,
	[Name] [nvarchar](max) NOT NULL,
	[TypeId] [int] NOT NULL,
	[Number] [nvarchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[BluetoothAddress] [nvarchar](max) NULL,
	[Remarks] [nvarchar](max) NULL,
	[Blacklisted] [bit] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Devices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Districts]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[OtherName] [nvarchar](max) NULL,
	[RegionId] [int] NULL,
	CONSTRAINT [PK_Districts] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[EnumeratorDevices]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EnumeratorId] [int] NOT NULL,
	[DeviceId] [int] NOT NULL,
	[IssuedOn] [datetime2](7) NOT NULL,
	[ToBeReturnedOn] [datetime2](7) NOT NULL,
	[ReturnedOn] [datetime2](7) NULL,
	[Remarks] [nvarchar](max) NULL,
	[StatusId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_EnumeratorDevices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Enumerators]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[IdNumber] [nvarchar](max) NULL,
	[Username] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](12) NULL,
	[Email] [nvarchar](max) NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[IsSupervisor] [bit] NOT NULL,
	[LastLoginDate] [datetime2](7) NULL,
	[LastActivityDate] [datetime2](7) NULL,
	[AccessFailedCount] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[DeactivatedById] [nvarchar](max) NULL,
	[DeactivatedOn] [datetime2](7) NULL,
	[PasswordChangedOn] [datetime2](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[LockoutEndDateUtc] [datetime2](7) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[IsApproved] [bit] NOT NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[SupervisorId] [int] NULL,
	[RoleId] [nvarchar](450) NULL,
	[RegistrationCentreId] [int] NULL,
	[AccessTypeId] [int] NULL,
	[UserId] [nvarchar](450) NULL,
	[ExpiryDate] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Enumerators] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[EnumeratorTestData]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EnumeratorId] [int] NOT NULL,
	[Day] [nvarchar](max) NULL,
	[Number] [int] NOT NULL,
	CONSTRAINT [PK_EnumeratorTestData] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[EnumeratorTestDataDetail]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EnumeratorTestDataId] [int] NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[MemberId] [int] NOT NULL,
	CONSTRAINT [PK_EnumeratorTestDataDetail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[FeedBackBenefits]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[DetailId] [int] NOT NULL,
	[BenefitTypeId] [int] NOT NULL,
	[Amount] [decimal](18, 2) NULL,
	[BenefitName] [nvarchar](max) NULL,
	[DateReceived] [datetime2](7) NOT NULL,
	CONSTRAINT [PK_FeedBackBenefits] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[FeedbackUpdateDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FeedbackUpdateId] [int] NOT NULL,
	[Srn] [nvarchar](max) NULL,
	[EnrolmentDate] [datetime2](7) NOT NULL,
	[BenePhoneNumber] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[FourthName] [nvarchar](max) NULL,
	[MemberSrn] [nvarchar](max) NULL,
	[GeographicalLocation] [nvarchar](max) NULL,
	[RegistrationDate] [datetime2](7) NOT NULL,
	[ProcessResult] [bit] NOT NULL,
	[ErrorMessage] [nvarchar](max) NULL,
	[GenderId] [int] NOT NULL,
	[BeneficiaryNo] [nvarchar](max) NULL,
	[ProgrammeId] [int] NOT NULL,
	[BiometricID] [nvarchar](max) NULL,
	[DateofBirth] [datetime2](7) NOT NULL,
	[DistrictId] [nvarchar](max) NULL,
	[DistrictId1] [int] NULL,
	[EnrolmentStatusId] [int] NOT NULL,
	[IsHouseholdHead] [bit] NOT NULL,
	[IsPersonwDisability] [bit] NOT NULL,
	CONSTRAINT [PK_FeedbackUpdateDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[FeedbackUpdates]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RecordsCount] [int] NOT NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePath] [nvarchar](max) NULL,
	[StatusId] [int] NOT NULL,
	[StatusChangedById] [nvarchar](max) NULL,
	[DateStatusChanged] [datetime2](7) NULL,
	[StatusChangeRemarks] [nvarchar](max) NULL,
	[Processed] [bit] NOT NULL,
	[DateProcessed] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_FeedbackUpdates] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[FloodResponseSharedHouseholds]
(
	[Srn] [nvarchar](4000) NULL,
	[ProgrammeRecipientType] [nvarchar](4000) NULL,
	[ScopeId] [nvarchar](4000) NULL,
	[State] [nvarchar](4000) NULL,
	[Region] [nvarchar](4000) NULL,
	[District] [nvarchar](4000) NULL,
	[Village] [nvarchar](4000) NULL,
	[Address] [nvarchar](4000) NULL,
	[ApplicantFirstName] [nvarchar](4000) NULL,
	[ApplicantSecondName] [nvarchar](4000) NULL,
	[ApplicantThirdName] [nvarchar](4000) NULL,
	[ApplicantLastName] [nvarchar](4000) NULL,
	[PhoneNumber] [nvarchar](20) NULL,
	[WelfareScore] [numeric](28, 6) NULL
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[FloodResponseVillages]
(
	[State] [nvarchar](4000) NULL,
	[District] [nvarchar](4000) NULL,
	[Village] [nvarchar](4000) NULL
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[GrievanceActions]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[GrievanceId] [int] NOT NULL,
	[ActionTypeId] [int] NOT NULL,
	[ResponsibleName] [nvarchar](max) NULL,
	[ExpectedResolutionDate] [datetime2](7) NULL,
	[Comments] [nvarchar](max) NULL,
	[DateClaimantInformed] [datetime2](7) NULL,
	[DocumentTypeId] [int] NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePath] [nvarchar](max) NULL,
	[AllocatedToId] [nvarchar](450) NULL,
	[GrievanceTaskId] [int] NULL,
	[FeedbackOutcomeId] [int] NULL,
	[FeedbackDate] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_GrievanceActions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[GrievanceCategories]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](max) NULL,
	[SLA] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_GrievanceCategories] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[GrievanceCategoryTasks]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CategoryId] [int] NOT NULL,
	[OrderNo] [int] NOT NULL,
	[Name] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_GrievanceCategoryTasks] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[GrievanceDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[GrievanceId] [int] NOT NULL,
	[ClaimantFullName] [nvarchar](max) NULL,
	[ClaimantAddress] [nvarchar](max) NULL,
	[ClaimantTelephone] [nvarchar](max) NULL,
	[ClaimantGenderId] [int] NOT NULL,
	[ClaimantTypeId] [int] NOT NULL,
	[IsAnonymousId] [int] NOT NULL,
	[IsUsrRegisteredId] [int] NOT NULL,
	[HouseholdId] [int] NULL,
	[HouseholdMemberId] [int] NULL,
	CONSTRAINT [PK_GrievanceDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[GrievanceDocuments]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[GrievanceId] [int] NOT NULL,
	[GrievanceActionId] [int] NOT NULL,
	[DocumentTypeId] [int] NOT NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePath] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_GrievanceDocuments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Grievances]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[GrievanceNumber] [nvarchar](max) NULL,
	[ChannelId] [int] NULL,
	[DateReceived] [datetime2](7) NULL,
	[ReceiverName] [nvarchar](max) NULL,
	[ReceiverAddress] [nvarchar](max) NULL,
	[ReceiverTelephone] [nvarchar](max) NULL,
	[VillageId] [int] NULL,
	[GrievanceDescription] [nvarchar](max) NULL,
	[AdmissibilityId] [int] NULL,
	[GrievanceCategoryId] [int] NULL,
	[DateResolved] [datetime2](7) NULL,
	[ResolvedById] [nvarchar](450) NULL,
	[ResolutionDetails] [nvarchar](max) NULL,
	[FeedbackDate] [datetime2](7) NULL,
	[FeedbackDetails] [nvarchar](max) NULL,
	[FeedbackOutcomeId] [int] NULL,
	[DateClosed] [datetime2](7) NULL,
	[ClosedById] [nvarchar](450) NULL,
	[ClosureDetails] [nvarchar](max) NULL,
	[RejectionReasonId] [int] NULL,
	[OtherRejectionReason] [nvarchar](max) NULL,
	[StatusId] [int] NULL,
	[ApprovalNotes] [nvarchar](max) NULL,
	[DocumentName] [nvarchar](max) NULL,
	[SexId] [int] NULL,
	[NationalId] [nvarchar](max) NULL,
	[ClaimantNationalId] [nvarchar](max) NULL,
	[DistrictId] [int] NOT NULL,
	[IsAppeal] [bit] NOT NULL,
	[GrievanceId] [int] NULL,
	[HouseholdId] [int] NULL,
	[DocumentTypeId] [int] NULL,
	[ClaimantFullName] [nvarchar](max) NULL,
	[ClaimantAddress] [nvarchar](max) NULL,
	[ClaimantTelephone] [nvarchar](max) NULL,
	[ClaimantGenderId] [int] NULL,
	[ClaimantTypeId] [int] NULL,
	[IsAnonymousId] [int] NULL,
	[IsUsrRegisteredId] [int] NULL,
	[HouseholdMemberId] [int] NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[GrievanceTaskId] [int] NULL,
	[AllocationNotes] [nvarchar](max) NULL,
	[AllocatedToId] [nvarchar](450) NULL,
	[GrievanceStatusId] [int] NULL,
	[GrievanceCommunicationModeId] [int] NULL,
	[DateIncidentOccurred] [datetime2](7) NULL,
	[ReasonId] [int] NULL,
	[Comments] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Grievances] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdAssets]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[AssetId] [int] NOT NULL,
	[AssetTypeId] [int] NOT NULL,
	[AssetNumber] [int] NOT NULL,
	CONSTRAINT [PK_HouseholdAssets] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdCharacteristics]
(
	[HouseholdId] [int] NOT NULL,
	[HouseTypeId] [int] NOT NULL,
	[HouseTypeOther] [nvarchar](max) NULL,
	[HouseOwnershipId] [int] NOT NULL,
	[HouseOwnershipOther] [nvarchar](max) NULL,
	[IsNomadHouseholdId] [int] NULL,
	[IsIdpHouseholdId] [int] NULL,
	[IsLivingInIdpCampId] [int] NULL,
	[IsNonIdpLivingAroundCampId] [int] NULL,
	[IsHouseholdReturneeId] [int] NULL,
	[OriginStateId] [int] NULL,
	[OriginDistrictId] [int] NULL,
	[IdpCampId] [int] NULL,
	[ReturneeFromId] [int] NULL,
	[ReturneeStateId] [int] NULL,
	[ReturneeDistrictId] [int] NULL,
	[ReturneeCountryId] [int] NULL,
	[OtherReturneeCountry] [nvarchar](max) NULL,
	[IsRefugeeId] [int] NULL,
	[RefugeeCountryId] [int] NULL,
	[OtherRefugeeCountry] [nvarchar](max) NULL,
	[ChangeLivingArrangementId] [int] NULL,
	[WaterSourceId] [int] NOT NULL,
	[WaterSourceOther] [nvarchar](max) NULL,
	[WaterSourceTimeId] [int] NULL,
	[ElectricitySourceId] [int] NOT NULL,
	[ElectricitySourceOther] [nvarchar](max) NULL,
	[EnergySourceId] [int] NOT NULL,
	[EnergySourceOther] [nvarchar](max) NULL,
	[HasToiletFacilityId] [int] NOT NULL,
	[HasToiletFacilityOther] [nvarchar](max) NULL,
	[ToiletId] [int] NULL,
	[ToiletOther] [nvarchar](max) NULL,
	[IsToiletFacilitySharedOtherId] [int] NULL,
	[ToiletFacilitySharedBy] [int] NULL,
	[NumberOfRooms] [int] NOT NULL,
	[RoofMaterialId] [int] NULL,
	[RoofOther] [nvarchar](max) NULL,
	[FloorMaterialId] [int] NULL,
	[FloorOther] [nvarchar](max) NULL,
	[HasLandAccessId] [int] NOT NULL,
	[TotalPlotsArea] [int] NULL,
	[UnitOfMeasureId] [int] NULL,
	[LandOwnershipId] [int] NULL,
	[LandOwnershipOther] [nvarchar](max) NULL,
	[HasNonAgriculturalLandId] [int] NULL,
	[NonAgriculturalLandTotalPlotsArea] [int] NULL,
	[NonAgriculturalLandUnitOfMeasureId] [int] NULL,
	[HasRealEstateId] [int] NULL,
	[HouseHoldRaiseLivestockId] [int] NULL,
	[MainIncomeSourceId] [int] NULL,
	[OtherIncomeSources] [nvarchar](max) NULL,
	[HeadOnLivestockMonthsAway] [int] NULL,
	[AnyMemberFishId] [int] NULL,
	CONSTRAINT [PK_HouseholdCharacteristics] PRIMARY KEY CLUSTERED 
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdDuplicates]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[DuplicateId] [int] NOT NULL,
	[ReasonId] [int] NOT NULL,
	CONSTRAINT [PK_HouseholdDuplicates] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdEnrolmentDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdEnrolmentId] [int] NOT NULL,
	[BenefitName] [nvarchar](max) NULL,
	[DateReceived] [datetime2](7) NOT NULL,
	[Amount] [decimal](18, 2) NULL,
	[BenefitTypeId] [int] NOT NULL,
	CONSTRAINT [PK_HouseholdEnrolmentDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdEnrolments]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[FourthName] [nvarchar](max) NULL,
	[BenePhoneNumber] [nvarchar](max) NULL,
	[GeographicalLocation] [nvarchar](max) NULL,
	[RegistrationDate] [datetime2](7) NOT NULL,
	[ProgrammeId] [int] NOT NULL,
	[EnrolmentDate] [datetime2](7) NOT NULL,
	[FeedbackUpdateDetailId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[GenderId] [int] NOT NULL,
	[BeneficiaryNo] [nvarchar](max) NULL,
	[BiometricID] [nvarchar](max) NULL,
	[DateofBirth] [datetime2](7) NOT NULL,
	[DistrictId] [int] NOT NULL,
	[EnrolmentStatusId] [int] NOT NULL,
	[IsHouseholdHead] [bit] NOT NULL,
	[IsPersonwDisability] [bit] NOT NULL,
	[ExitReasonId] [int] NULL,
	CONSTRAINT [PK_HouseholdEnrolments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdIncomes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[IncomeTypeId] [int] NOT NULL,
	CONSTRAINT [PK_HouseholdIncomes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdMembers]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[SerialNumber] [nvarchar](max) NULL,
	[IdentityNumber] [nvarchar](max) NULL,
	[IdentityTypeId] [int] NULL,
	[OtherIdentityType] [nvarchar](max) NULL,
	[OtherIdentityNumber] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[OtherNames] [nvarchar](max) NULL,
	[MotherFirstName] [nvarchar](max) NULL,
	[MotherMiddleName] [nvarchar](max) NULL,
	[MotherLastName] [nvarchar](max) NULL,
	[MotherOtherNames] [nvarchar](max) NULL,
	[SexId] [int] NULL,
	[DateOfBirth] [datetime2](7) NULL,
	[KnowsDOBId] [int] NULL,
	[AgeInYears] [int] NULL,
	[AgeInMonths] [int] NULL,
	[KnowsMonthOfBirthId] [int] NULL,
	[MonthOfBirthId] [int] NULL,
	[RelationshipId] [int] NULL,
	[RelationshipOther] [nvarchar](max) NULL,
	[IsMotherResidentId] [int] NULL,
	[MotherSerialNumber] [nvarchar](max) NULL,
	[MotherId] [int] NULL,
	[IsFatherResidentId] [int] NULL,
	[FatherSerialNumber] [nvarchar](max) NULL,
	[FatherId] [int] NULL,
	[MaritalStatusId] [int] NULL,
	[StatusId] [int] NULL,
	[IsPregnantId] [int] NULL,
	[IsLactatingId] [int] NULL,
	[MemberCanReadId] [int] NULL,
	[MemberCanWriteId] [int] NULL,
	[IsAttendingSchoolId] [int] NULL,
	[CurrentSchoolLevelId] [int] NULL,
	[HasAttendedSchoolId] [int] NULL,
	[HighestSchoolLevelId] [int] NULL,
	[IsMalnutritionedId] [int] NULL,
	[HasReceivedTreatmentId] [int] NULL,
	[HasReceivedVaccineId] [int] NULL,
	[HasReceivedPreNatalCareId] [int] NULL,
	[HasDisabilityId] [int] NULL,
	[HasChronicIllnessId] [int] NULL,
	[HasHealthInsuranceId] [int] NULL,
	[HasWorkedInMonthId] [int] NULL,
	[MonthMainActivityId] [int] NULL,
	[SectorId] [int] NULL,
	[SectorOther] [nvarchar](max) NULL,
	[IsJobSearchingId] [int] NULL,
	[IdentificationPhoto] [nvarchar](max) NULL,
	[CRFVersion] [nvarchar](max) NULL,
	[Phase] [nvarchar](max) NULL,
	[RefId] [nvarchar](max) NULL,
	CONSTRAINT [PK_HouseholdMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdMonthsAway]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[MonthId] [int] NOT NULL,
	CONSTRAINT [PK_HouseholdMonthsAway] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[Households]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Srn] [nvarchar](max) NULL,
	[RegistrationPeriodId] [int] NOT NULL,
	[RegistrationCentreId] [int] NOT NULL,
	[DistrictId] [int] NOT NULL,
	[CommunityId] [int] NULL,
	[IdentityTypeId] [int] NULL,
	[OtherIdentityType] [nvarchar](max) NULL,
	[ApplicantId] [int] NULL,
	[IdentityNumber] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[OtherNames] [nvarchar](max) NULL,
	[MotherFirstName] [nvarchar](max) NULL,
	[MotherMiddleName] [nvarchar](max) NULL,
	[MotherLastName] [nvarchar](max) NULL,
	[MotherOtherNames] [nvarchar](max) NULL,
	[IsApplicantHeadId] [int] NOT NULL,
	[PhoneNumber] [nvarchar](15) NULL,
	[PhoneOwnershipId] [int] NULL,
	[OtherPhoneNumber] [nvarchar](15) NULL,
	[Address] [nvarchar](max) NULL,
	[GpsLongitude] [nvarchar](max) NULL,
	[GpsLatitude] [nvarchar](max) NULL,
	[SurveyConsentedId] [int] NULL,
	[SurveyLocation] [nvarchar](max) NULL,
	[SurveyDate] [datetime2](7) NULL,
	[IsActive] [bit] NOT NULL,
	[StatusId] [int] NULL,
	[RejectionReasonId] [int] NULL,
	[OtherRejectionReason] [nvarchar](max) NULL,
	[ApprovalNotes] [nvarchar](max) NULL,
	[EnumeratorComments] [nvarchar](max) NULL,
	[SupervisorComments] [nvarchar](max) NULL,
	[EnumeratorId] [int] NULL,
	[TypeId] [int] NULL,
	[MembersCount] [int] NULL,
	[FailedCount] [int] NOT NULL,
	[RegistrationTimeSpan] [time](7) NULL,
	[Consent] [nvarchar](max) NULL,
	[ConsentWithdrawn] [bit] NOT NULL,
	[ConsentWithdrawnOn] [datetime2](7) NULL,
	[IdentificationPhoto] [nvarchar](max) NULL,
	[WelfareScore] [float] NULL,
	[RefId] [nvarchar](max) NULL,
	[ScopeHouseholdId] [nvarchar](max) NULL,
	[DuplicateReasonId] [int] NULL,
	[IsApplicantHHMemberId] [int] NULL,
	[ApplicantRelationship] [nvarchar](max) NULL,
	[HasAlternatePhoneId] [int] NULL,
	[AlternatePhoneOwnershipId] [int] NULL,
	[ResideInCommunityId] [int] NULL,
	[CommunityResidenceDurationId] [int] NULL,
	[ProgrammeRecipientType] [nvarchar](max) NULL,
	[ScopeId] [nvarchar](max) NULL,
	[PmtCategoryId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[AppBuild] [nvarchar](max) NULL,
	[AppVersion] [nvarchar](max) NULL,
	[DeviceId] [int] NULL,
	[SupervisedOn] [datetime2](7) NULL,
	[SupervisorId] [int] NULL,
	[CRFVersion] [nvarchar](max) NULL,
	[Phase] [nvarchar](max) NULL,
	[GpsAltitude] [nvarchar](max) NULL,
	CONSTRAINT [PK_Households] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Households_temp]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Srn] [nvarchar](max) NULL,
	[RegistrationPeriodId] [int] NOT NULL,
	[RegistrationCentreId] [int] NOT NULL,
	[DistrictId] [int] NOT NULL,
	[CommunityId] [int] NULL,
	[IdentityTypeId] [int] NULL,
	[OtherIdentityType] [nvarchar](max) NULL,
	[ApplicantId] [int] NULL,
	[IdentityNumber] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[OtherNames] [nvarchar](max) NULL,
	[MotherFirstName] [nvarchar](max) NULL,
	[MotherMiddleName] [nvarchar](max) NULL,
	[MotherLastName] [nvarchar](max) NULL,
	[MotherOtherNames] [nvarchar](max) NULL,
	[IsApplicantHeadId] [int] NOT NULL,
	[PhoneNumber] [nvarchar](15) NULL,
	[PhoneOwnershipId] [int] NULL,
	[OtherPhoneNumber] [nvarchar](15) NULL,
	[Address] [nvarchar](max) NULL,
	[GpsLongitude] [nvarchar](max) NULL,
	[GpsLatitude] [nvarchar](max) NULL,
	[SurveyConsentedId] [int] NULL,
	[SurveyLocation] [nvarchar](max) NULL,
	[SurveyDate] [datetime2](7) NULL,
	[IsActive] [bit] NOT NULL,
	[StatusId] [int] NULL,
	[RejectionReasonId] [int] NULL,
	[OtherRejectionReason] [nvarchar](max) NULL,
	[ApprovalNotes] [nvarchar](max) NULL,
	[EnumeratorComments] [nvarchar](max) NULL,
	[SupervisorComments] [nvarchar](max) NULL,
	[EnumeratorId] [int] NULL,
	[TypeId] [int] NULL,
	[MembersCount] [int] NULL,
	[FailedCount] [int] NOT NULL,
	[RegistrationTimeSpan] [time](7) NULL,
	[Consent] [nvarchar](max) NULL,
	[ConsentWithdrawn] [bit] NOT NULL,
	[ConsentWithdrawnOn] [datetime2](7) NULL,
	[IdentificationPhoto] [nvarchar](max) NULL,
	[WelfareScore] [float] NULL,
	[RefId] [nvarchar](max) NULL,
	[ScopeHouseholdId] [nvarchar](max) NULL,
	[DuplicateReasonId] [int] NULL,
	[IsApplicantHHMemberId] [int] NULL,
	[ApplicantRelationship] [nvarchar](max) NULL,
	[HasAlternatePhoneId] [int] NULL,
	[AlternatePhoneOwnershipId] [int] NULL,
	[ResideInCommunityId] [int] NULL,
	[CommunityResidenceDurationId] [int] NULL,
	[ProgrammeRecipientType] [nvarchar](max) NULL,
	[ScopeId] [nvarchar](max) NULL,
	[PmtCategoryId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[AppBuild] [nvarchar](max) NULL,
	[AppVersion] [nvarchar](max) NULL,
	[DeviceId] [int] NULL,
	[SupervisedOn] [datetime2](7) NULL,
	[SupervisorId] [int] NULL,
	[CRFVersion] [nvarchar](max) NULL,
	[Phase] [nvarchar](max) NULL,
	[GpsAltitude] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdServices]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[PrimarySchoolNearbyId] [int] NOT NULL,
	[QuranicSchoolNearById] [int] NULL,
	[HealthFacilityTravelTimeId] [int] NULL,
	[HealthFacilityDistance] [int] NULL,
	[ClinicFrequencyId] [int] NULL,
	CONSTRAINT [PK_HouseholdServices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdSynchronizations]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RegistrationPeriodId] [int] NOT NULL,
	[Households] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_HouseholdSynchronizations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HouseholdUpdates]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[UpdateId] [int] NOT NULL,
	[RegistrationCentreId] [int] NULL,
	[StatusId] [int] NULL,
	[RejectionReasonId] [int] NULL,
	[OtherRejectionReason] [nvarchar](max) NULL,
	[ApprovalNotes] [nvarchar](max) NULL,
	[EnumeratorId] [int] NULL,
	[WelfareScore] [float] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_HouseholdUpdates] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HWSConstants]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](max) NULL,
	[PMTParameterId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_HWSConstants] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[HWSScores]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[HWSConstantId] [int] NOT NULL,
	[Score] [decimal](18, 2) NOT NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	CONSTRAINT [PK_HWSScores] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[HWSWeights]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HWSConstantId] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Weight] [decimal](18, 2) NOT NULL,
	CONSTRAINT [PK_HWSWeights] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[IDPs]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[DistrictId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_IDPs] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[JSONLOGS]
(
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[CRFHouseholdJson] [nvarchar](max) NULL,
	PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[LocalizationResources]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ResourceKey] [nvarchar](max) NULL,
	CONSTRAINT [PK_LocalizationResources] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[LocalizationResourceTranslations]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ResourceId] [int] NOT NULL,
	[Language] [nvarchar](max) NULL,
	[Value] [nvarchar](max) NULL,
	CONSTRAINT [PK_LocalizationResourceTranslations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[MemberAgricultureActivities]
(
	[HouseholdMemberId] [int] NOT NULL,
	[AgricultureActivityId] [int] NOT NULL,
	CONSTRAINT [PK_MemberAgricultureActivities] PRIMARY KEY CLUSTERED 
(
	[HouseholdMemberId] ASC,
	[AgricultureActivityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[MemberFingerPrints]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdMemberId] [int] NOT NULL,
	[FingerPrintJPEGImage] [nvarchar](max) NULL,
	[FingerPrintTemplate] [nvarchar](max) NULL,
	[FingerPrintWSQImage] [nvarchar](max) NULL,
	[HandTypeId] [int] NOT NULL,
	[FingerTypeId] [int] NOT NULL,
	CONSTRAINT [PK_MemberFingerPrints] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[MobileTranslations]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[English] [nvarchar](max) NULL,
	[Somali] [nvarchar](max) NULL,
	CONSTRAINT [PK_MobileTranslations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[PartnerDocuments]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PartnerId] [int] NOT NULL,
	[DocumentTypeId] [int] NOT NULL,
	[FileName] [nvarchar](max) NULL,
	[FilePath] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_PartnerDocuments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[PartnerProgrammes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[BeneficiaryTypeId] [int] NOT NULL,
	[BenefitTypeId] [int] NOT NULL,
	[ExitReasonId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[PaymentFrequencyId] [int] NOT NULL,
	[PartnerId] [int] NOT NULL,
	CONSTRAINT [PK_PartnerProgrammes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Partners]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PartnerName] [nvarchar](max) NOT NULL,
	[PartnerTypeId] [int] NOT NULL,
	[RegistrationReasonId] [int] NOT NULL,
	[Address] [nvarchar](max) NOT NULL,
	[DistrictId] [int] NOT NULL,
	[Telephone] [nvarchar](12) NOT NULL,
	[Cellphone] [nvarchar](12) NULL,
	[Email] [nvarchar](max) NOT NULL,
	[ContactPersonName] [nvarchar](max) NOT NULL,
	[ContactPersonDesignation] [nvarchar](max) NOT NULL,
	[ContactPersonTelephone] [nvarchar](12) NULL,
	[ContactPersonEmail] [nvarchar](max) NOT NULL,
	[Remarks] [nvarchar](max) NULL,
	[StatusId] [int] NOT NULL,
	[StatusChangedById] [nvarchar](max) NULL,
	[DateStatusChanged] [datetime2](7) NULL,
	[StatusChangeRemarks] [nvarchar](max) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[Document] [nvarchar](max) NULL,
	CONSTRAINT [PK_Partners] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[PartnerUsers]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PartnerId] [int] NOT NULL,
	[UserId] [nvarchar](max) NULL,
	[IsAdmin] [bit] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[Surname] [nvarchar](max) NOT NULL,
	[Email] [nvarchar](max) NOT NULL,
	[Telephone] [nvarchar](12) NOT NULL,
	CONSTRAINT [PK_PartnerUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Programmes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Programmes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[RawImports]
(
	[ImportId] [int] NOT NULL,
	[HouseholdNumber] [nvarchar](max) NULL,
	[ResidenceStatus] [nvarchar](max) NULL,
	[Region] [nvarchar](max) NULL,
	[District] [nvarchar](max) NULL,
	[Village] [nvarchar](max) NULL,
	[HouseholdSize] [int] NOT NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[Gender] [nvarchar](max) NULL,
	[Dob] [nvarchar](max) NULL,
	[MaritalStatus] [nvarchar](max) NULL,
	[HouseholdRole] [nvarchar](max) NULL,
	[RecipientStatus] [nvarchar](max) NULL,
	[PhysicalDisability] [nvarchar](max) NULL,
	[MentalDisability] [nvarchar](max) NULL,
	[MalnutritionStatus] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Regions]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[OtherName] [nvarchar](max) NULL,
	[StateId] [int] NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Regions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[RegistrationCentres]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[SupervisorId] [int] NULL,
	[StateId] [int] NULL,
	[DistrictId] [int] NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_RegistrationCentres] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[RegistrationPeriodCentres]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PeriodId] [int] NOT NULL,
	[CentreId] [int] NOT NULL,
	[Target] [int] NOT NULL,
	CONSTRAINT [PK_RegistrationPeriodCentres] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[RegistrationPeriods]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](max) NULL,
	[StartDate] [datetime2](7) NOT NULL,
	[EndDate] [datetime2](7) NOT NULL,
	[EffectiveDate] [datetime2](7) NOT NULL,
	[StatusId] [int] NOT NULL,
	[RegistrationPoints] [int] NOT NULL,
	[Target] [int] NOT NULL,
	[Notes] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_RegistrationPeriods] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[RoleProfiles]
(
	[TaskId] [int] NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	CONSTRAINT [PK_RoleProfiles] PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC,
	[TaskId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[ScopeDataImports]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FileTypeId] [int] NULL,
	[Records] [int] NULL,
	[WithExceptions] [int] NULL,
	[StatusId] [int] NULL,
	[EffectiveDate] [datetime2](7) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	[CRFVersion] [nvarchar](max) NULL,
	[Phase] [nvarchar](max) NULL,
	CONSTRAINT [PK_ScopeDataImports] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[ScopeHouseholdMembers]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[HouseholdNumber] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[Gender] [nvarchar](max) NULL,
	[Dob] [nvarchar](max) NULL,
	[MaritalStatus] [nvarchar](max) NULL,
	[HouseholdRole] [nvarchar](max) NULL,
	[RecipientStatus] [nvarchar](max) NULL,
	[PhysicalDisability] [nvarchar](max) NULL,
	[MentalDisability] [nvarchar](max) NULL,
	[MalnutritionStatus] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	CONSTRAINT [PK_ScopeHouseholdMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[ScopeHouseholds]
(
	[HouseholdNumber] [nvarchar](450) NOT NULL,
	[ImportId] [int] NOT NULL,
	[ResidenceStatus] [nvarchar](max) NULL,
	[Region] [nvarchar](max) NULL,
	[District] [nvarchar](max) NULL,
	[Village] [nvarchar](max) NULL,
	[HouseholdSize] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	[ApprovedOn] [datetime2](7) NULL,
	[ApprovedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_ScopeHouseholds] PRIMARY KEY CLUSTERED 
(
	[HouseholdNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[States]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_States] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[SystemCodeDetails]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SystemCodeId] [int] NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Description] [nvarchar](max) NULL,
	[OrderNo] [int] NULL,
	CONSTRAINT [PK_SystemCodeDetails] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[SystemCodes]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Description] [nvarchar](max) NULL,
	CONSTRAINT [PK_SystemCodes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[SystemSettings]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[key] [nvarchar](max) NOT NULL,
	[Value] [nvarchar](max) NOT NULL,
	CONSTRAINT [PK_SystemSettings] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[SystemTasks]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ParentId] [int] NULL,
	[Name] [nvarchar](max) NULL,
	[Order] [int] NULL,
	CONSTRAINT [PK_SystemTasks] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Town]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[CountyId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Town] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[UsrHouseholds]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CommunityValidationListId] [int] NULL,
	[HouseholdId] [int] NOT NULL,
	[WelfareScore] [decimal](18, 2) NULL,
	CONSTRAINT [PK_UsrHouseholds] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[VerificationVisitHouseholds]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[VerificationVisitId] [int] NOT NULL,
	[HouseholdId] [int] NOT NULL,
	[VerifiedHouseholdId] [int] NULL,
	[StatusId] [int] NOT NULL,
	[EnumeratorId] [int] NULL,
	CONSTRAINT [PK_VerificationVisitHouseholds] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[VerificationVisits]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RegistrationPeriodId] [int] NULL,
	[Households] [int] NULL,
	[Captured] [int] NULL,
	[DistrictId] [int] NULL,
	[RegionId] [int] NULL,
	[StateId] [int] NULL,
	[Notes] [nvarchar](max) NULL,
	[StatusId] [int] NULL,
	[VerificationTypeId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_VerificationVisits] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[Villages]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NULL,
	[Name] [nvarchar](max) NULL,
	[TownId] [int] NOT NULL,
	[CreatedOn] [datetime2](7) NULL,
	[CreatedById] [nvarchar](450) NULL,
	[ModifiedOn] [datetime2](7) NULL,
	[ModifiedById] [nvarchar](450) NULL,
	CONSTRAINT [PK_Villages] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[WfpHouseholdMembers]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MemberSerialNo] [int] NOT NULL,
	[NationalIdNo] [nvarchar](max) NULL,
	[FirstMemberName] [nvarchar](max) NULL,
	[SecondMemberName] [nvarchar](max) NULL,
	[ThirdMemberName] [nvarchar](max) NULL,
	[Sex] [nvarchar](max) NULL,
	[Age] [float] NOT NULL,
	[Lactating] [nvarchar](max) NULL,
	[DateOfBirth] [datetime2](7) NOT NULL,
	[Relationship] [nvarchar](max) NULL,
	[MotherAlive] [nvarchar](max) NULL,
	[MotherResidesInHH] [nvarchar](max) NULL,
	[SerialNumberMother] [int] NULL,
	[FatherAlive] [nvarchar](max) NULL,
	[FatherResidesInHH] [nvarchar](max) NULL,
	[SerialNumberFather] [int] NULL,
	[MaritalStatus] [nvarchar](max) NULL,
	[CanRead] [nvarchar](max) NULL,
	[CanWrite] [nvarchar](max) NULL,
	[Schooling] [nvarchar](max) NULL,
	[LevelOfSchooling] [nvarchar](max) NULL,
	[SchooledBefore] [nvarchar](max) NULL,
	[HighestEducation] [nvarchar](max) NULL,
	[Disability] [nvarchar](max) NULL,
	[ChronicIllness] [nvarchar](max) NULL,
	[HealthInsurance] [nvarchar](max) NULL,
	[Malnutrition] [nvarchar](max) NULL,
	[Treatment] [nvarchar](max) NULL,
	[Vaccination] [nvarchar](max) NULL,
	[PreNatalCare] [nvarchar](max) NULL,
	[WorkedLast7Days] [nvarchar](max) NULL,
	[MainActivityLast7Days] [nvarchar](max) NULL,
	[SectorLast7Days] [nvarchar](max) NULL,
	[WillingToWorkLast7Days] [nvarchar](max) NULL,
	[Key] [nvarchar](max) NULL,
	CONSTRAINT [PK_WfpHouseholdMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


CREATE TABLE [dbo].[WfpHouseholds]
(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProgrammeType] [nvarchar](max) NULL,
	[State] [nvarchar](max) NULL,
	[Region] [nvarchar](max) NULL,
	[District] [nvarchar](max) NULL,
	[Village] [nvarchar](max) NULL,
	[RegistrationDate] [nvarchar](max) NULL,
	[MainMobileNo] [nvarchar](max) NULL,
	[MobileNoAlternative] [nvarchar](max) NULL,
	[HouseholdName] [nvarchar](max) NULL,
	[SerialNoInIndividualsSheet] [nvarchar](max) NULL,
	[ApplicantDataFullName] [nvarchar](max) NULL,
	[HouseholdId] [int] NOT NULL,
	[ApplicantIsHead] [nvarchar](max) NULL,
	[GpsLocationLatitude] [float] NOT NULL,
	[GpsLocationLongitude] [nvarchar](max) NULL,
	[GpsLocationAltitude] [float] NOT NULL,
	[ConsentGiven] [nvarchar](max) NULL,
	[NoOfMembersInHH] [int] NOT NULL,
	[HousingHousetype] [nvarchar](max) NULL,
	[HousingLivingArrangement] [nvarchar](max) NULL,
	[HousingHHAnIdpHousehold] [nvarchar](max) NULL,
	[HousingHHInIdpCamp] [nvarchar](max) NULL,
	[HousingHHInHostCommunity] [nvarchar](max) NULL,
	[HousingHHReturnee] [nvarchar](max) NULL,
	[HousingMembersMove] [nvarchar](max) NULL,
	[HousingMovementMonths] [nvarchar](max) NULL,
	[HousingDrinkingWaterSource] [nvarchar](max) NULL,
	[HousingLightingSource] [nvarchar](max) NULL,
	[HousingEnergyCooking] [nvarchar](max) NULL,
	[HousingToiletPresent] [nvarchar](max) NULL,
	[HousingToiletType] [nvarchar](max) NULL,
	[HousingToiletSharedWithOtherHHs] [nvarchar](max) NULL,
	[HousingNoHHSharingToilet] [int] NULL,
	[HousingRooms] [int] NOT NULL,
	[HousingRoofMaterial] [nvarchar](max) NULL,
	[HousingFloorMaterial] [nvarchar](max) NULL,
	[LivelihoodIncomeSources] [nvarchar](max) NULL,
	[LivelihoodNoMonthsHHHeadAway] [int] NOT NULL,
	[LivelihoodEngageFishing] [nvarchar](max) NULL,
	[SourcesOfIncomeAccessToAgricLand] [nvarchar](max) NULL,
	[SourcesOfIncomeAreaAgricLand] [int] NULL,
	[SourcesOfIncomeUnitOfLandMeasure] [nvarchar](max) NULL,
	[SourcesOfIncomeLandTenure] [nvarchar](max) NULL,
	[SourcesOfIncomeHHMembersOwnNonAgricLand] [nvarchar](max) NULL,
	[SourcesOfIncomeHHOwnRealEstate] [nvarchar](max) NULL,
	[SourcesOfIncomeRaiseLivestock] [nvarchar](max) NULL,
	[CountCattle] [int] NULL,
	[CountGoatsSheep] [int] NULL,
	[CountChicken] [int] NOT NULL,
	[CountHorses] [int] NULL,
	[CountCamels] [int] NULL,
	[CountDonkeys] [int] NULL,
	[CountAirConditioner] [int] NOT NULL,
	[CountRefrigerator] [int] NOT NULL,
	[CountWashingMachine] [int] NOT NULL,
	[CountCharcoalStove] [int] NOT NULL,
	[CountElectricStove] [int] NOT NULL,
	[CountGasStove] [int] NOT NULL,
	[CountTelevision] [int] NOT NULL,
	[CountComputerEquipment] [int] NOT NULL,
	[CountSatelliteDish] [int] NOT NULL,
	[CountGenerator] [int] NOT NULL,
	[CountSolarPanel] [int] NOT NULL,
	[CountCar] [int] NOT NULL,
	[CountMotorcycle] [int] NOT NULL,
	[CountTruck] [int] NOT NULL,
	[CountMiniBus] [int] NOT NULL,
	[CountTractor] [int] NOT NULL,
	[CountBoatMotorized] [int] NOT NULL,
	[CountBoatNonMonitorized] [int] NOT NULL,
	[AccessToServicesPrimarySchoolNonQuranic] [nvarchar](max) NULL,
	[AccessToServicesPrimarySchoolQuranic] [nvarchar](max) NULL,
	[AccessToServicesTimeToReachHealthFacility] [nvarchar](max) NULL,
	[AccessToServicesDistanceHealthFacilityKm] [float] NOT NULL,
	[AccessToServicesFreqMobileClinicVisits] [nvarchar](max) NULL,
	[Key] [nvarchar](max) NULL,
	CONSTRAINT [PK_WfpHouseholds] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[CrfHouseholds] ADD  DEFAULT (CONVERT([bit],(0))) FOR [Clean]
GO
ALTER TABLE [dbo].[CrfHouseholds] ADD  DEFAULT (CONVERT([bit],(0))) FOR [Migrated]
GO
ALTER TABLE [dbo].[FeedBackBenefits] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [DateReceived]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT ((0)) FOR [GenderId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT ((0)) FOR [ProgrammeId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [DateofBirth]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT ((0)) FOR [EnrolmentStatusId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsHouseholdHead]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsPersonwDisability]
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails] ADD  DEFAULT ((0)) FOR [BenefitTypeId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT ((0)) FOR [GenderId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [DateofBirth]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT ((0)) FOR [DistrictId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT ((0)) FOR [EnrolmentStatusId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsHouseholdHead]
GO
ALTER TABLE [dbo].[HouseholdEnrolments] ADD  DEFAULT (CONVERT([bit],(0))) FOR [IsPersonwDisability]
GO
ALTER TABLE [dbo].[PartnerProgrammes] ADD  DEFAULT ((0)) FOR [PaymentFrequencyId]
GO
ALTER TABLE [dbo].[PartnerProgrammes] ADD  DEFAULT ((0)) FOR [PartnerId]
GO
ALTER TABLE [dbo].[PartnerUsers] ADD  DEFAULT (N'') FOR [Telephone]
GO
ALTER TABLE [dbo].[AspNetRoleClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetRoleClaims] CHECK CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoles_SystemCodeDetails_AccessLevelId] FOREIGN KEY([AccessLevelId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[AspNetRoles] CHECK CONSTRAINT [FK_AspNetRoles_SystemCodeDetails_AccessLevelId]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUsers]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUsers_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
GO
ALTER TABLE [dbo].[AspNetUsers] CHECK CONSTRAINT [FK_AspNetUsers_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUsers]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUsers_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[AspNetUsers] CHECK CONSTRAINT [FK_AspNetUsers_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[AspNetUsers]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUsers_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[AspNetUsers] CHECK CONSTRAINT [FK_AspNetUsers_Districts_DistrictId]
GO
ALTER TABLE [dbo].[AspNetUserTokens]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AuditTrail]  WITH CHECK ADD  CONSTRAINT [FK_AuditTrail_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[AuditTrail] CHECK CONSTRAINT [FK_AuditTrail_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[ChangeDocuments]  WITH CHECK ADD  CONSTRAINT [FK_ChangeDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ChangeDocuments] CHECK CONSTRAINT [FK_ChangeDocuments_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[ChangeDocuments]  WITH CHECK ADD  CONSTRAINT [FK_ChangeDocuments_Changes_ChangeId] FOREIGN KEY([ChangeId])
REFERENCES [dbo].[Changes] ([Id])
GO
ALTER TABLE [dbo].[ChangeDocuments] CHECK CONSTRAINT [FK_ChangeDocuments_Changes_ChangeId]
GO
ALTER TABLE [dbo].[ChangeDocuments]  WITH CHECK ADD  CONSTRAINT [FK_ChangeDocuments_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[ChangeDocuments] CHECK CONSTRAINT [FK_ChangeDocuments_SystemCodeDetails_CategoryId]
GO
ALTER TABLE [dbo].[ChangeHistory]  WITH CHECK ADD  CONSTRAINT [FK_ChangeHistory_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ChangeHistory] CHECK CONSTRAINT [FK_ChangeHistory_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[ChangeHistory]  WITH CHECK ADD  CONSTRAINT [FK_ChangeHistory_Changes_ChangeId] FOREIGN KEY([ChangeId])
REFERENCES [dbo].[Changes] ([Id])
GO
ALTER TABLE [dbo].[ChangeHistory] CHECK CONSTRAINT [FK_ChangeHistory_Changes_ChangeId]
GO
ALTER TABLE [dbo].[ChangeHistory]  WITH CHECK ADD  CONSTRAINT [FK_ChangeHistory_Communities_CommunityId] FOREIGN KEY([CommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[ChangeHistory] CHECK CONSTRAINT [FK_ChangeHistory_Communities_CommunityId]
GO
ALTER TABLE [dbo].[ChangeHistory]  WITH CHECK ADD  CONSTRAINT [FK_ChangeHistory_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[ChangeHistory] CHECK CONSTRAINT [FK_ChangeHistory_SystemCodeDetails_IdentityTypeId]
GO
ALTER TABLE [dbo].[ChangeNotes]  WITH CHECK ADD  CONSTRAINT [FK_ChangeNotes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ChangeNotes] CHECK CONSTRAINT [FK_ChangeNotes_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[ChangeNotes]  WITH CHECK ADD  CONSTRAINT [FK_ChangeNotes_Changes_ChangeId] FOREIGN KEY([ChangeId])
REFERENCES [dbo].[Changes] ([Id])
GO
ALTER TABLE [dbo].[ChangeNotes] CHECK CONSTRAINT [FK_ChangeNotes_Changes_ChangeId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_Communities_CommunityId] FOREIGN KEY([CommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_Communities_CommunityId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_Communities_UpdatedCommunityId] FOREIGN KEY([UpdatedCommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_Communities_UpdatedCommunityId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_Districts_ReporterDistrictId] FOREIGN KEY([ReporterDistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_Districts_ReporterDistrictId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_HouseholdMembers_DeceasedMemberId] FOREIGN KEY([DeceasedMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_HouseholdMembers_DeceasedMemberId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_HouseholdMembers_HouseholdMemberId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_HouseholdMembers_UpdatedMemberId] FOREIGN KEY([UpdatedMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_HouseholdMembers_UpdatedMemberId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_Households_HouseholdId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_SystemCodeDetails_ChangeTypeId] FOREIGN KEY([ChangeTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_SystemCodeDetails_ChangeTypeId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_SystemCodeDetails_IdentityTypeId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedBySexId] FOREIGN KEY([ReportedBySexId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedBySexId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedByTypeId] FOREIGN KEY([ReportedByTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedByTypeId]
GO
ALTER TABLE [dbo].[Changes]  WITH CHECK ADD  CONSTRAINT [FK_Changes_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Changes] CHECK CONSTRAINT [FK_Changes_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[Communities]  WITH CHECK ADD  CONSTRAINT [FK_Communities_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Communities] CHECK CONSTRAINT [FK_Communities_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Communities]  WITH CHECK ADD  CONSTRAINT [FK_Communities_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Communities] CHECK CONSTRAINT [FK_Communities_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Communities]  WITH CHECK ADD  CONSTRAINT [FK_Communities_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[Communities] CHECK CONSTRAINT [FK_Communities_Districts_DistrictId]
GO
ALTER TABLE [dbo].[Communities]  WITH CHECK ADD  CONSTRAINT [FK_Communities_SystemCodeDetails_DesignationId] FOREIGN KEY([DesignationId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Communities] CHECK CONSTRAINT [FK_Communities_SystemCodeDetails_DesignationId]
GO
ALTER TABLE [dbo].[CommunityValidationListDetails]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationListDetails_AspNetUsers_ActionedById] FOREIGN KEY([ActionedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] CHECK CONSTRAINT [FK_CommunityValidationListDetails_AspNetUsers_ActionedById]
GO
ALTER TABLE [dbo].[CommunityValidationListDetails]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationListDetails_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY([CommunityValidationListId])
REFERENCES [dbo].[CommunityValidationLists] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] CHECK CONSTRAINT [FK_CommunityValidationListDetails_CommunityValidationLists_CommunityValidationListId]
GO
ALTER TABLE [dbo].[CommunityValidationListDetails]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationListDetails_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] CHECK CONSTRAINT [FK_CommunityValidationListDetails_Households_HouseholdId]
GO
ALTER TABLE [dbo].[CommunityValidationListDetails]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_ReasonId] FOREIGN KEY([ReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] CHECK CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_ReasonId]
GO
ALTER TABLE [dbo].[CommunityValidationListDetails]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] CHECK CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[CommunityValidationLists]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationLists_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationLists] CHECK CONSTRAINT [FK_CommunityValidationLists_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[CommunityValidationLists]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationLists_Communities_CommunityId] FOREIGN KEY([CommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationLists] CHECK CONSTRAINT [FK_CommunityValidationLists_Communities_CommunityId]
GO
ALTER TABLE [dbo].[CommunityValidationLists]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationLists_CommunityValidations_CommunityValidationId] FOREIGN KEY([CommunityValidationId])
REFERENCES [dbo].[CommunityValidations] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationLists] CHECK CONSTRAINT [FK_CommunityValidationLists_CommunityValidations_CommunityValidationId]
GO
ALTER TABLE [dbo].[CommunityValidationLists]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidationLists_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidationLists] CHECK CONSTRAINT [FK_CommunityValidationLists_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_Communities_CommunityId] FOREIGN KEY([CommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_Communities_CommunityId]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_Districts_DistrictId]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_Regions_RegionId] FOREIGN KEY([RegionId])
REFERENCES [dbo].[Regions] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_Regions_RegionId]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_States_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_States_StateId]
GO
ALTER TABLE [dbo].[CommunityValidations]  WITH CHECK ADD  CONSTRAINT [FK_CommunityValidations_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[CommunityValidations] CHECK CONSTRAINT [FK_CommunityValidations_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[County]  WITH CHECK ADD  CONSTRAINT [FK_County_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[County] CHECK CONSTRAINT [FK_County_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[County]  WITH CHECK ADD  CONSTRAINT [FK_County_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[County] CHECK CONSTRAINT [FK_County_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[County]  WITH CHECK ADD  CONSTRAINT [FK_County_States_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[County] CHECK CONSTRAINT [FK_County_States_StateId]
GO
ALTER TABLE [dbo].[CrfHouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_CrfHouseholdMembers_ScopeDataImports_ImportId] FOREIGN KEY([ImportId])
REFERENCES [dbo].[ScopeDataImports] ([Id])
GO
ALTER TABLE [dbo].[CrfHouseholdMembers] CHECK CONSTRAINT [FK_CrfHouseholdMembers_ScopeDataImports_ImportId]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_AspNetUsers_ClosedById] FOREIGN KEY([ClosedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_AspNetUsers_ClosedById]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_SystemCodeDetails_CauseId] FOREIGN KEY([CauseId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_SystemCodeDetails_CauseId]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_SystemCodeDetails_NotificationMethodId] FOREIGN KEY([NotificationMethodId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_SystemCodeDetails_NotificationMethodId]
GO
ALTER TABLE [dbo].[DataBreaches]  WITH CHECK ADD  CONSTRAINT [FK_DataBreaches_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataBreaches] CHECK CONSTRAINT [FK_DataBreaches_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[DataRequestDetails]  WITH CHECK ADD  CONSTRAINT [FK_DataRequestDetails_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId])
REFERENCES [dbo].[DataRequests] ([Id])
GO
ALTER TABLE [dbo].[DataRequestDetails] CHECK CONSTRAINT [FK_DataRequestDetails_DataRequests_DataRequestId]
GO
ALTER TABLE [dbo].[DataRequestFields]  WITH CHECK ADD  CONSTRAINT [FK_DataRequestFields_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId])
REFERENCES [dbo].[DataRequests] ([Id])
GO
ALTER TABLE [dbo].[DataRequestFields] CHECK CONSTRAINT [FK_DataRequestFields_DataRequests_DataRequestId]
GO
ALTER TABLE [dbo].[DataRequestHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_DataRequestHouseholds_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId])
REFERENCES [dbo].[DataRequests] ([Id])
GO
ALTER TABLE [dbo].[DataRequestHouseholds] CHECK CONSTRAINT [FK_DataRequestHouseholds_DataRequests_DataRequestId]
GO
ALTER TABLE [dbo].[DataRequestHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_DataRequestHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[DataRequestHouseholds] CHECK CONSTRAINT [FK_DataRequestHouseholds_Households_HouseholdId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_Partners_PartnerId] FOREIGN KEY([PartnerId])
REFERENCES [dbo].[Partners] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_Partners_PartnerId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_CRFFormatTypeId] FOREIGN KEY([CRFFormatTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_CRFFormatTypeId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataFormatId] FOREIGN KEY([DataFormatId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataFormatId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataTypeId] FOREIGN KEY([DataTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataTypeId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataUrgencyId] FOREIGN KEY([DataUrgencyId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataUrgencyId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId] FOREIGN KEY([ExludePreviousHouseholdsId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[DataRequests]  WITH CHECK ADD  CONSTRAINT [FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId] FOREIGN KEY([WelfareScoreExpressionId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataRequests] CHECK CONSTRAINT [FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId]
GO
ALTER TABLE [dbo].[DataSharingMatrices]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrices] CHECK CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[DataSharingMatrices]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrices] CHECK CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[DataSharingMatrices]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_DataRequestTypeId] FOREIGN KEY([DataRequestTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrices] CHECK CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_DataRequestTypeId]
GO
ALTER TABLE [dbo].[DataSharingMatrices]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_PartnerTypeId] FOREIGN KEY([PartnerTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrices] CHECK CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_PartnerTypeId]
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrixDetails_DataSharingMatrices_DataSharingMatrixId] FOREIGN KEY([DataSharingMatrixId])
REFERENCES [dbo].[DataSharingMatrices] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails] CHECK CONSTRAINT [FK_DataSharingMatrixDetails_DataSharingMatrices_DataSharingMatrixId]
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails]  WITH CHECK ADD  CONSTRAINT [FK_DataSharingMatrixDetails_SystemCodeDetails_DataRequestFormatId] FOREIGN KEY([DataRequestFormatId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails] CHECK CONSTRAINT [FK_DataSharingMatrixDetails_SystemCodeDetails_DataRequestFormatId]
GO
ALTER TABLE [dbo].[DataValidationExceptions]  WITH CHECK ADD  CONSTRAINT [FK_DataValidationExceptions_CrfHouseholdMembers_CrfHouseholdMemberId] FOREIGN KEY([CrfHouseholdMemberId])
REFERENCES [dbo].[CrfHouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[DataValidationExceptions] CHECK CONSTRAINT [FK_DataValidationExceptions_CrfHouseholdMembers_CrfHouseholdMemberId]
GO
ALTER TABLE [dbo].[DataValidationExceptions]  WITH CHECK ADD  CONSTRAINT [FK_DataValidationExceptions_CrfHouseholds_CrfHouseholdId] FOREIGN KEY([CrfHouseholdId])
REFERENCES [dbo].[CrfHouseholds] ([Id])
GO
ALTER TABLE [dbo].[DataValidationExceptions] CHECK CONSTRAINT [FK_DataValidationExceptions_CrfHouseholds_CrfHouseholdId]
GO
ALTER TABLE [dbo].[DataValidationExceptions]  WITH CHECK ADD  CONSTRAINT [FK_DataValidationExceptions_DataValidationRules_DataValidationRuleId] FOREIGN KEY([DataValidationRuleId])
REFERENCES [dbo].[DataValidationRules] ([Id])
GO
ALTER TABLE [dbo].[DataValidationExceptions] CHECK CONSTRAINT [FK_DataValidationExceptions_DataValidationRules_DataValidationRuleId]
GO
ALTER TABLE [dbo].[Devices]  WITH CHECK ADD  CONSTRAINT [FK_Devices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Devices] CHECK CONSTRAINT [FK_Devices_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Devices]  WITH CHECK ADD  CONSTRAINT [FK_Devices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Devices] CHECK CONSTRAINT [FK_Devices_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Devices]  WITH CHECK ADD  CONSTRAINT [FK_Devices_SystemCodeDetails_TypeId] FOREIGN KEY([TypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Devices] CHECK CONSTRAINT [FK_Devices_SystemCodeDetails_TypeId]
GO
ALTER TABLE [dbo].[Districts]  WITH CHECK ADD  CONSTRAINT [FK_Districts_Regions_RegionId] FOREIGN KEY([RegionId])
REFERENCES [dbo].[Regions] ([Id])
GO
ALTER TABLE [dbo].[Districts] CHECK CONSTRAINT [FK_Districts_Regions_RegionId]
GO
ALTER TABLE [dbo].[EnumeratorDevices]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorDevices] CHECK CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[EnumeratorDevices]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorDevices] CHECK CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[EnumeratorDevices]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorDevices_Devices_DeviceId] FOREIGN KEY([DeviceId])
REFERENCES [dbo].[Devices] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorDevices] CHECK CONSTRAINT [FK_EnumeratorDevices_Devices_DeviceId]
GO
ALTER TABLE [dbo].[EnumeratorDevices]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorDevices_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorDevices] CHECK CONSTRAINT [FK_EnumeratorDevices_Enumerators_EnumeratorId]
GO
ALTER TABLE [dbo].[EnumeratorDevices]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorDevices_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorDevices] CHECK CONSTRAINT [FK_EnumeratorDevices_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_Enumerators_SupervisorId]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId])
REFERENCES [dbo].[RegistrationCentres] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_RegistrationCentres_RegistrationCentreId]
GO
ALTER TABLE [dbo].[Enumerators]  WITH CHECK ADD  CONSTRAINT [FK_Enumerators_SystemCodeDetails_AccessTypeId] FOREIGN KEY([AccessTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Enumerators] CHECK CONSTRAINT [FK_Enumerators_SystemCodeDetails_AccessTypeId]
GO
ALTER TABLE [dbo].[EnumeratorTestData]  WITH CHECK ADD  CONSTRAINT [FK_EnumeratorTestData_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[EnumeratorTestData] CHECK CONSTRAINT [FK_EnumeratorTestData_Enumerators_EnumeratorId]
GO
ALTER TABLE [dbo].[FeedBackBenefits]  WITH CHECK ADD  CONSTRAINT [FK_FeedBackBenefits_FeedbackUpdateDetails_DetailId] FOREIGN KEY([DetailId])
REFERENCES [dbo].[FeedbackUpdateDetails] ([Id])
GO
ALTER TABLE [dbo].[FeedBackBenefits] CHECK CONSTRAINT [FK_FeedBackBenefits_FeedbackUpdateDetails_DetailId]
GO
ALTER TABLE [dbo].[FeedBackBenefits]  WITH CHECK ADD  CONSTRAINT [FK_FeedBackBenefits_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[FeedBackBenefits] CHECK CONSTRAINT [FK_FeedBackBenefits_SystemCodeDetails_BenefitTypeId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_Districts_DistrictId1] FOREIGN KEY([DistrictId1])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_Districts_DistrictId1]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_FeedbackUpdates_FeedbackUpdateId] FOREIGN KEY([FeedbackUpdateId])
REFERENCES [dbo].[FeedbackUpdates] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_FeedbackUpdates_FeedbackUpdateId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_PartnerProgrammes_ProgrammeId] FOREIGN KEY([ProgrammeId])
REFERENCES [dbo].[PartnerProgrammes] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_PartnerProgrammes_ProgrammeId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_Programmes_ProgrammeId] FOREIGN KEY([ProgrammeId])
REFERENCES [dbo].[Programmes] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_Programmes_ProgrammeId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY([EnrolmentStatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId]
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId] FOREIGN KEY([GenderId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] CHECK CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId]
GO
ALTER TABLE [dbo].[FeedbackUpdates]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdates] CHECK CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[FeedbackUpdates]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdates] CHECK CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[FeedbackUpdates]  WITH CHECK ADD  CONSTRAINT [FK_FeedbackUpdates_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[FeedbackUpdates] CHECK CONSTRAINT [FK_FeedbackUpdates_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_AspNetUsers_AllocatedToId] FOREIGN KEY([AllocatedToId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_AspNetUsers_AllocatedToId]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_Grievances_GrievanceId] FOREIGN KEY([GrievanceId])
REFERENCES [dbo].[Grievances] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_Grievances_GrievanceId]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_ActionTypeId] FOREIGN KEY([ActionTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_ActionTypeId]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_DocumentTypeId]
GO
ALTER TABLE [dbo].[GrievanceActions]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY([GrievanceTaskId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceActions] CHECK CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_GrievanceTaskId]
GO
ALTER TABLE [dbo].[GrievanceCategories]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceCategories_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceCategories] CHECK CONSTRAINT [FK_GrievanceCategories_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[GrievanceCategories]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceCategories_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceCategories] CHECK CONSTRAINT [FK_GrievanceCategories_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] CHECK CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] CHECK CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] CHECK CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_Grievances_GrievanceId] FOREIGN KEY([GrievanceId])
REFERENCES [dbo].[Grievances] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_Grievances_GrievanceId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_HouseholdMembers_HouseholdMemberId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_Households_HouseholdId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY([ClaimantGenderId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantGenderId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY([ClaimantTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantTypeId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsAnonymousId] FOREIGN KEY([IsAnonymousId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsAnonymousId]
GO
ALTER TABLE [dbo].[GrievanceDetails]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY([IsUsrRegisteredId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDetails] CHECK CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsUsrRegisteredId]
GO
ALTER TABLE [dbo].[GrievanceDocuments]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDocuments] CHECK CONSTRAINT [FK_GrievanceDocuments_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[GrievanceDocuments]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDocuments_GrievanceActions_GrievanceActionId] FOREIGN KEY([GrievanceActionId])
REFERENCES [dbo].[GrievanceActions] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDocuments] CHECK CONSTRAINT [FK_GrievanceDocuments_GrievanceActions_GrievanceActionId]
GO
ALTER TABLE [dbo].[GrievanceDocuments]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDocuments_Grievances_GrievanceId] FOREIGN KEY([GrievanceId])
REFERENCES [dbo].[Grievances] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDocuments] CHECK CONSTRAINT [FK_GrievanceDocuments_Grievances_GrievanceId]
GO
ALTER TABLE [dbo].[GrievanceDocuments]  WITH CHECK ADD  CONSTRAINT [FK_GrievanceDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[GrievanceDocuments] CHECK CONSTRAINT [FK_GrievanceDocuments_SystemCodeDetails_DocumentTypeId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_AllocatedToId] FOREIGN KEY([AllocatedToId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_AllocatedToId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_ClosedById] FOREIGN KEY([ClosedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_ClosedById]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_AspNetUsers_ResolvedById] FOREIGN KEY([ResolvedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_AspNetUsers_ResolvedById]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_Communities_VillageId] FOREIGN KEY([VillageId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_Communities_VillageId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_Districts_DistrictId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_HouseholdMembers_HouseholdMemberId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_Households_HouseholdId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_AdmissibilityId] FOREIGN KEY([AdmissibilityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_AdmissibilityId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY([ClaimantGenderId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantGenderId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY([ClaimantTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantTypeId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_DocumentTypeId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_FeedbackOutcomeId] FOREIGN KEY([FeedbackOutcomeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_FeedbackOutcomeId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCategoryId] FOREIGN KEY([GrievanceCategoryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCategoryId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCommunicationModeId] FOREIGN KEY([GrievanceCommunicationModeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCommunicationModeId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceStatusId] FOREIGN KEY([GrievanceStatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceStatusId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY([GrievanceTaskId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceTaskId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_IsAnonymousId] FOREIGN KEY([IsAnonymousId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_IsAnonymousId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY([IsUsrRegisteredId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_IsUsrRegisteredId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_ReasonId] FOREIGN KEY([ReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_ReasonId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_RejectionReasonId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_SexId] FOREIGN KEY([SexId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_SexId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[Grievances]  WITH CHECK ADD  CONSTRAINT [FK_Grievances_SystemCodes_ChannelId] FOREIGN KEY([ChannelId])
REFERENCES [dbo].[SystemCodes] ([Id])
GO
ALTER TABLE [dbo].[Grievances] CHECK CONSTRAINT [FK_Grievances_SystemCodes_ChannelId]
GO
ALTER TABLE [dbo].[HouseholdAssets]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdAssets_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdAssets] CHECK CONSTRAINT [FK_HouseholdAssets_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdAssets]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdAssets_SystemCodeDetails_AssetId] FOREIGN KEY([AssetId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdAssets] CHECK CONSTRAINT [FK_HouseholdAssets_SystemCodeDetails_AssetId]
GO
ALTER TABLE [dbo].[HouseholdAssets]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdAssets_SystemCodes_AssetTypeId] FOREIGN KEY([AssetTypeId])
REFERENCES [dbo].[SystemCodes] ([Id])
GO
ALTER TABLE [dbo].[HouseholdAssets] CHECK CONSTRAINT [FK_HouseholdAssets_SystemCodes_AssetTypeId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_Districts_OriginDistrictId] FOREIGN KEY([OriginDistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_Districts_OriginDistrictId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_Districts_ReturneeDistrictId] FOREIGN KEY([ReturneeDistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_Districts_ReturneeDistrictId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_States_OriginStateId] FOREIGN KEY([OriginStateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_States_OriginStateId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_States_ReturneeStateId] FOREIGN KEY([ReturneeStateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_States_ReturneeStateId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId] FOREIGN KEY([AnyMemberFishId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId] FOREIGN KEY([ChangeLivingArrangementId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId] FOREIGN KEY([ElectricitySourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_EnergySourceId] FOREIGN KEY([EnergySourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_EnergySourceId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_FloorMaterialId] FOREIGN KEY([FloorMaterialId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_FloorMaterialId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasLandAccessId] FOREIGN KEY([HasLandAccessId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasLandAccessId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId] FOREIGN KEY([HasNonAgriculturalLandId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasRealEstateId] FOREIGN KEY([HasRealEstateId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasRealEstateId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId] FOREIGN KEY([HasToiletFacilityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId] FOREIGN KEY([HouseHoldRaiseLivestockId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId] FOREIGN KEY([HouseOwnershipId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseTypeId] FOREIGN KEY([HouseTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseTypeId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IdpCampId] FOREIGN KEY([IdpCampId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IdpCampId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId] FOREIGN KEY([IsHouseholdReturneeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId] FOREIGN KEY([IsIdpHouseholdId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId] FOREIGN KEY([IsLivingInIdpCampId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId] FOREIGN KEY([IsNomadHouseholdId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId] FOREIGN KEY([IsNonIdpLivingAroundCampId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsRefugeeId] FOREIGN KEY([IsRefugeeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsRefugeeId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId] FOREIGN KEY([IsToiletFacilitySharedOtherId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LandOwnershipId] FOREIGN KEY([LandOwnershipId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LandOwnershipId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId] FOREIGN KEY([MainIncomeSourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId] FOREIGN KEY([NonAgriculturalLandUnitOfMeasureId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId] FOREIGN KEY([RefugeeCountryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId] FOREIGN KEY([ReturneeCountryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeFromId] FOREIGN KEY([ReturneeFromId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeFromId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RoofMaterialId] FOREIGN KEY([RoofMaterialId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RoofMaterialId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ToiletId] FOREIGN KEY([ToiletId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ToiletId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId] FOREIGN KEY([UnitOfMeasureId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceId] FOREIGN KEY([WaterSourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId] FOREIGN KEY([WaterSourceTimeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId]
GO
ALTER TABLE [dbo].[HouseholdDuplicates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdDuplicates_Households_DuplicateId] FOREIGN KEY([DuplicateId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdDuplicates] CHECK CONSTRAINT [FK_HouseholdDuplicates_Households_DuplicateId]
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolmentDetails_HouseholdEnrolments_HouseholdEnrolmentId] FOREIGN KEY([HouseholdEnrolmentId])
REFERENCES [dbo].[HouseholdEnrolments] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails] CHECK CONSTRAINT [FK_HouseholdEnrolmentDetails_HouseholdEnrolments_HouseholdEnrolmentId]
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails] CHECK CONSTRAINT [FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_FeedbackUpdateDetails_FeedbackUpdateDetailId] FOREIGN KEY([FeedbackUpdateDetailId])
REFERENCES [dbo].[FeedbackUpdateDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_FeedbackUpdateDetails_FeedbackUpdateDetailId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY([EnrolmentStatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId] FOREIGN KEY([ExitReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_GenderId] FOREIGN KEY([GenderId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_GenderId]
GO
ALTER TABLE [dbo].[HouseholdEnrolments]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ProgrammeId] FOREIGN KEY([ProgrammeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdEnrolments] CHECK CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ProgrammeId]
GO
ALTER TABLE [dbo].[HouseholdIncomes]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdIncomes_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdIncomes] CHECK CONSTRAINT [FK_HouseholdIncomes_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdIncomes]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdIncomes_SystemCodeDetails_IncomeTypeId] FOREIGN KEY([IncomeTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdIncomes] CHECK CONSTRAINT [FK_HouseholdIncomes_SystemCodeDetails_IncomeTypeId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_FatherId] FOREIGN KEY([FatherId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_FatherId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_MotherId] FOREIGN KEY([MotherId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_MotherId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId] FOREIGN KEY([CurrentSchoolLevelId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasAttendedSchoolId] FOREIGN KEY([HasAttendedSchoolId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasAttendedSchoolId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasChronicIllnessId] FOREIGN KEY([HasChronicIllnessId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasChronicIllnessId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId] FOREIGN KEY([HasDisabilityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasHealthInsuranceId] FOREIGN KEY([HasHealthInsuranceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasHealthInsuranceId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId] FOREIGN KEY([HasReceivedPreNatalCareId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId] FOREIGN KEY([HasReceivedTreatmentId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedVaccineId] FOREIGN KEY([HasReceivedVaccineId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedVaccineId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasWorkedInMonthId] FOREIGN KEY([HasWorkedInMonthId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasWorkedInMonthId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HighestSchoolLevelId] FOREIGN KEY([HighestSchoolLevelId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HighestSchoolLevelId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IdentityTypeId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsAttendingSchoolId] FOREIGN KEY([IsAttendingSchoolId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsAttendingSchoolId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsFatherResidentId] FOREIGN KEY([IsFatherResidentId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsFatherResidentId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsJobSearchingId] FOREIGN KEY([IsJobSearchingId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsJobSearchingId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId] FOREIGN KEY([IsLactatingId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMalnutritionedId] FOREIGN KEY([IsMalnutritionedId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMalnutritionedId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMotherResidentId] FOREIGN KEY([IsMotherResidentId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMotherResidentId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsPregnantId] FOREIGN KEY([IsPregnantId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsPregnantId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsDOBId] FOREIGN KEY([KnowsDOBId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsDOBId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId] FOREIGN KEY([KnowsMonthOfBirthId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MaritalStatusId] FOREIGN KEY([MaritalStatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MaritalStatusId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanReadId] FOREIGN KEY([MemberCanReadId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanReadId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanWriteId] FOREIGN KEY([MemberCanWriteId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanWriteId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthMainActivityId] FOREIGN KEY([MonthMainActivityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthMainActivityId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthOfBirthId] FOREIGN KEY([MonthOfBirthId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthOfBirthId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_RelationshipId] FOREIGN KEY([RelationshipId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_RelationshipId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SectorId] FOREIGN KEY([SectorId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SectorId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SexId] FOREIGN KEY([SexId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SexId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[HouseholdMonthsAway]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMonthsAway_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMonthsAway] CHECK CONSTRAINT [FK_HouseholdMonthsAway_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdMonthsAway]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMonthsAway_SystemCodeDetails_MonthId] FOREIGN KEY([MonthId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMonthsAway] CHECK CONSTRAINT [FK_HouseholdMonthsAway_SystemCodeDetails_MonthId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_Communities_CommunityId] FOREIGN KEY([CommunityId])
REFERENCES [dbo].[Communities] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_Communities_CommunityId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_Devices_DeviceId] FOREIGN KEY([DeviceId])
REFERENCES [dbo].[Devices] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_Devices_DeviceId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_Districts_DistrictId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_Enumerators_EnumeratorId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_Enumerators_SupervisorId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId])
REFERENCES [dbo].[RegistrationCentres] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_RegistrationCentres_RegistrationCentreId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId])
REFERENCES [dbo].[RegistrationPeriods] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_RegistrationPeriods_RegistrationPeriodId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_AlternatePhoneOwnershipId] FOREIGN KEY([AlternatePhoneOwnershipId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_AlternatePhoneOwnershipId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_CommunityResidenceDurationId] FOREIGN KEY([CommunityResidenceDurationId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_CommunityResidenceDurationId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_DuplicateReasonId] FOREIGN KEY([DuplicateReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_DuplicateReasonId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_HasAlternatePhoneId] FOREIGN KEY([HasAlternatePhoneId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_HasAlternatePhoneId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_IdentityTypeId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHeadId] FOREIGN KEY([IsApplicantHeadId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHeadId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHHMemberId] FOREIGN KEY([IsApplicantHHMemberId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHHMemberId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_PhoneOwnershipId] FOREIGN KEY([PhoneOwnershipId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_PhoneOwnershipId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_RejectionReasonId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_ResideInCommunityId] FOREIGN KEY([ResideInCommunityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_ResideInCommunityId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_SurveyConsentedId] FOREIGN KEY([SurveyConsentedId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_SurveyConsentedId]
GO
ALTER TABLE [dbo].[HouseholdServices]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdServices_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdServices] CHECK CONSTRAINT [FK_HouseholdServices_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdServices]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_ClinicFrequencyId] FOREIGN KEY([ClinicFrequencyId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdServices] CHECK CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_ClinicFrequencyId]
GO
ALTER TABLE [dbo].[HouseholdServices]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId] FOREIGN KEY([HealthFacilityTravelTimeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdServices] CHECK CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId]
GO
ALTER TABLE [dbo].[HouseholdServices]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId] FOREIGN KEY([PrimarySchoolNearbyId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdServices] CHECK CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId]
GO
ALTER TABLE [dbo].[HouseholdServices]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_QuranicSchoolNearById] FOREIGN KEY([QuranicSchoolNearById])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdServices] CHECK CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_QuranicSchoolNearById]
GO
ALTER TABLE [dbo].[HouseholdSynchronizations]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdSynchronizations_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdSynchronizations] CHECK CONSTRAINT [FK_HouseholdSynchronizations_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[HouseholdSynchronizations]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId])
REFERENCES [dbo].[RegistrationPeriods] ([Id])
GO
ALTER TABLE [dbo].[HouseholdSynchronizations] CHECK CONSTRAINT [FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_Enumerators_EnumeratorId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_Households_UpdateId] FOREIGN KEY([UpdateId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_Households_UpdateId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId])
REFERENCES [dbo].[RegistrationCentres] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_RegistrationCentres_RegistrationCentreId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_RejectionReasonId]
GO
ALTER TABLE [dbo].[HouseholdUpdates]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdUpdates] CHECK CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[HWSConstants]  WITH CHECK ADD  CONSTRAINT [FK_HWSConstants_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HWSConstants] CHECK CONSTRAINT [FK_HWSConstants_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[HWSConstants]  WITH CHECK ADD  CONSTRAINT [FK_HWSConstants_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[HWSConstants] CHECK CONSTRAINT [FK_HWSConstants_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[HWSConstants]  WITH CHECK ADD  CONSTRAINT [FK_HWSConstants_SystemCodeDetails_PMTParameterId] FOREIGN KEY([PMTParameterId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HWSConstants] CHECK CONSTRAINT [FK_HWSConstants_SystemCodeDetails_PMTParameterId]
GO
ALTER TABLE [dbo].[HWSScores]  WITH CHECK ADD  CONSTRAINT [FK_HWSScores_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[HWSScores] CHECK CONSTRAINT [FK_HWSScores_Households_HouseholdId]
GO
ALTER TABLE [dbo].[HWSScores]  WITH CHECK ADD  CONSTRAINT [FK_HWSScores_HWSConstants_HWSConstantId] FOREIGN KEY([HWSConstantId])
REFERENCES [dbo].[HWSConstants] ([Id])
GO
ALTER TABLE [dbo].[HWSScores] CHECK CONSTRAINT [FK_HWSScores_HWSConstants_HWSConstantId]
GO
ALTER TABLE [dbo].[HWSWeights]  WITH CHECK ADD  CONSTRAINT [FK_HWSWeights_HWSConstants_HWSConstantId] FOREIGN KEY([HWSConstantId])
REFERENCES [dbo].[HWSConstants] ([Id])
GO
ALTER TABLE [dbo].[HWSWeights] CHECK CONSTRAINT [FK_HWSWeights_HWSConstants_HWSConstantId]
GO
ALTER TABLE [dbo].[HWSWeights]  WITH CHECK ADD  CONSTRAINT [FK_HWSWeights_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HWSWeights] CHECK CONSTRAINT [FK_HWSWeights_SystemCodeDetails_CategoryId]
GO
ALTER TABLE [dbo].[IDPs]  WITH CHECK ADD  CONSTRAINT [FK_IDPs_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[IDPs] CHECK CONSTRAINT [FK_IDPs_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[IDPs]  WITH CHECK ADD  CONSTRAINT [FK_IDPs_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[IDPs] CHECK CONSTRAINT [FK_IDPs_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[IDPs]  WITH CHECK ADD  CONSTRAINT [FK_IDPs_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[IDPs] CHECK CONSTRAINT [FK_IDPs_Districts_DistrictId]
GO
ALTER TABLE [dbo].[LocalizationResourceTranslations]  WITH CHECK ADD  CONSTRAINT [FK_LocalizationResourceTranslations_LocalizationResources_ResourceId] FOREIGN KEY([ResourceId])
REFERENCES [dbo].[LocalizationResources] ([Id])
GO
ALTER TABLE [dbo].[LocalizationResourceTranslations] CHECK CONSTRAINT [FK_LocalizationResourceTranslations_LocalizationResources_ResourceId]
GO
ALTER TABLE [dbo].[MemberAgricultureActivities]  WITH CHECK ADD  CONSTRAINT [FK_MemberAgricultureActivities_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[MemberAgricultureActivities] CHECK CONSTRAINT [FK_MemberAgricultureActivities_HouseholdMembers_HouseholdMemberId]
GO
ALTER TABLE [dbo].[MemberAgricultureActivities]  WITH CHECK ADD  CONSTRAINT [FK_MemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId] FOREIGN KEY([AgricultureActivityId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[MemberAgricultureActivities] CHECK CONSTRAINT [FK_MemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId]
GO
ALTER TABLE [dbo].[MemberFingerPrints]  WITH CHECK ADD  CONSTRAINT [FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId])
REFERENCES [dbo].[HouseholdMembers] ([Id])
GO
ALTER TABLE [dbo].[MemberFingerPrints] CHECK CONSTRAINT [FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId]
GO
ALTER TABLE [dbo].[MemberFingerPrints]  WITH CHECK ADD  CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId] FOREIGN KEY([FingerTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[MemberFingerPrints] CHECK CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId]
GO
ALTER TABLE [dbo].[MemberFingerPrints]  WITH CHECK ADD  CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_HandTypeId] FOREIGN KEY([HandTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[MemberFingerPrints] CHECK CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_HandTypeId]
GO
ALTER TABLE [dbo].[PartnerDocuments]  WITH CHECK ADD  CONSTRAINT [FK_PartnerDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[PartnerDocuments] CHECK CONSTRAINT [FK_PartnerDocuments_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[PartnerDocuments]  WITH CHECK ADD  CONSTRAINT [FK_PartnerDocuments_Partners_PartnerId] FOREIGN KEY([PartnerId])
REFERENCES [dbo].[Partners] ([Id])
GO
ALTER TABLE [dbo].[PartnerDocuments] CHECK CONSTRAINT [FK_PartnerDocuments_Partners_PartnerId]
GO
ALTER TABLE [dbo].[PartnerDocuments]  WITH CHECK ADD  CONSTRAINT [FK_PartnerDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[PartnerDocuments] CHECK CONSTRAINT [FK_PartnerDocuments_SystemCodeDetails_DocumentTypeId]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_Partners_PartnerId] FOREIGN KEY([PartnerId])
REFERENCES [dbo].[Partners] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_Partners_PartnerId]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BeneficiaryTypeId] FOREIGN KEY([BeneficiaryTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BeneficiaryTypeId]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BenefitTypeId]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_ExitReasonId] FOREIGN KEY([ExitReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_ExitReasonId]
GO
ALTER TABLE [dbo].[PartnerProgrammes]  WITH CHECK ADD  CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId] FOREIGN KEY([PaymentFrequencyId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[PartnerProgrammes] CHECK CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_Districts_DistrictId]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_SystemCodeDetails_PartnerTypeId] FOREIGN KEY([PartnerTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_SystemCodeDetails_PartnerTypeId]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY([RegistrationReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_SystemCodeDetails_RegistrationReasonId]
GO
ALTER TABLE [dbo].[Partners]  WITH CHECK ADD  CONSTRAINT [FK_Partners_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Partners] CHECK CONSTRAINT [FK_Partners_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[PartnerUsers]  WITH CHECK ADD  CONSTRAINT [FK_PartnerUsers_Partners_PartnerId] FOREIGN KEY([PartnerId])
REFERENCES [dbo].[Partners] ([Id])
GO
ALTER TABLE [dbo].[PartnerUsers] CHECK CONSTRAINT [FK_PartnerUsers_Partners_PartnerId]
GO
ALTER TABLE [dbo].[Programmes]  WITH CHECK ADD  CONSTRAINT [FK_Programmes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Programmes] CHECK CONSTRAINT [FK_Programmes_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Programmes]  WITH CHECK ADD  CONSTRAINT [FK_Programmes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Programmes] CHECK CONSTRAINT [FK_Programmes_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Regions]  WITH CHECK ADD  CONSTRAINT [FK_Regions_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Regions] CHECK CONSTRAINT [FK_Regions_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Regions]  WITH CHECK ADD  CONSTRAINT [FK_Regions_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Regions] CHECK CONSTRAINT [FK_Regions_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Regions]  WITH CHECK ADD  CONSTRAINT [FK_Regions_States_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[Regions] CHECK CONSTRAINT [FK_Regions_States_StateId]
GO
ALTER TABLE [dbo].[RegistrationCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationCentres_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[RegistrationCentres] CHECK CONSTRAINT [FK_RegistrationCentres_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[RegistrationCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationCentres_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[RegistrationCentres] CHECK CONSTRAINT [FK_RegistrationCentres_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[RegistrationCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationCentres_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[RegistrationCentres] CHECK CONSTRAINT [FK_RegistrationCentres_Districts_DistrictId]
GO
ALTER TABLE [dbo].[RegistrationCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationCentres_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[RegistrationCentres] CHECK CONSTRAINT [FK_RegistrationCentres_Enumerators_SupervisorId]
GO
ALTER TABLE [dbo].[RegistrationCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationCentres_States_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[RegistrationCentres] CHECK CONSTRAINT [FK_RegistrationCentres_States_StateId]
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationCentres_CentreId] FOREIGN KEY([CentreId])
REFERENCES [dbo].[RegistrationCentres] ([Id])
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres] CHECK CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationCentres_CentreId]
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId] FOREIGN KEY([PeriodId])
REFERENCES [dbo].[RegistrationPeriods] ([Id])
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres] CHECK CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId]
GO
ALTER TABLE [dbo].[RegistrationPeriods]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[RegistrationPeriods] CHECK CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[RegistrationPeriods]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[RegistrationPeriods] CHECK CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[RegistrationPeriods]  WITH CHECK ADD  CONSTRAINT [FK_RegistrationPeriods_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[RegistrationPeriods] CHECK CONSTRAINT [FK_RegistrationPeriods_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[RoleProfiles]  WITH CHECK ADD  CONSTRAINT [FK_RoleProfiles_SystemTasks_TaskId] FOREIGN KEY([TaskId])
REFERENCES [dbo].[SystemTasks] ([Id])
GO
ALTER TABLE [dbo].[RoleProfiles] CHECK CONSTRAINT [FK_RoleProfiles_SystemTasks_TaskId]
GO
ALTER TABLE [dbo].[ScopeDataImports]  WITH CHECK ADD  CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeDataImports] CHECK CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[ScopeDataImports]  WITH CHECK ADD  CONSTRAINT [FK_ScopeDataImports_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeDataImports] CHECK CONSTRAINT [FK_ScopeDataImports_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[ScopeDataImports]  WITH CHECK ADD  CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeDataImports] CHECK CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[ScopeDataImports]  WITH CHECK ADD  CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_FileTypeId] FOREIGN KEY([FileTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[ScopeDataImports] CHECK CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_FileTypeId]
GO
ALTER TABLE [dbo].[ScopeDataImports]  WITH CHECK ADD  CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[ScopeDataImports] CHECK CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[ScopeHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeHouseholds] CHECK CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ApprovedById]
GO
ALTER TABLE [dbo].[ScopeHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeHouseholds] CHECK CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[ScopeHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[ScopeHouseholds] CHECK CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[States]  WITH CHECK ADD  CONSTRAINT [FK_States_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[States] CHECK CONSTRAINT [FK_States_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[States]  WITH CHECK ADD  CONSTRAINT [FK_States_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[States] CHECK CONSTRAINT [FK_States_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[SystemCodeDetails]  WITH CHECK ADD  CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId] FOREIGN KEY([SystemCodeId])
REFERENCES [dbo].[SystemCodes] ([Id])
GO
ALTER TABLE [dbo].[SystemCodeDetails] CHECK CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId]
GO
ALTER TABLE [dbo].[SystemTasks]  WITH CHECK ADD  CONSTRAINT [FK_SystemTasks_SystemTasks_ParentId] FOREIGN KEY([ParentId])
REFERENCES [dbo].[SystemTasks] ([Id])
GO
ALTER TABLE [dbo].[SystemTasks] CHECK CONSTRAINT [FK_SystemTasks_SystemTasks_ParentId]
GO
ALTER TABLE [dbo].[Town]  WITH CHECK ADD  CONSTRAINT [FK_Town_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Town] CHECK CONSTRAINT [FK_Town_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Town]  WITH CHECK ADD  CONSTRAINT [FK_Town_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Town] CHECK CONSTRAINT [FK_Town_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Town]  WITH CHECK ADD  CONSTRAINT [FK_Town_County_CountyId] FOREIGN KEY([CountyId])
REFERENCES [dbo].[County] ([Id])
GO
ALTER TABLE [dbo].[Town] CHECK CONSTRAINT [FK_Town_County_CountyId]
GO
ALTER TABLE [dbo].[UsrHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY([CommunityValidationListId])
REFERENCES [dbo].[CommunityValidationLists] ([Id])
GO
ALTER TABLE [dbo].[UsrHouseholds] CHECK CONSTRAINT [FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId]
GO
ALTER TABLE [dbo].[UsrHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_UsrHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[UsrHouseholds] CHECK CONSTRAINT [FK_UsrHouseholds_Households_HouseholdId]
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisitHouseholds_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId])
REFERENCES [dbo].[Enumerators] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] CHECK CONSTRAINT [FK_VerificationVisitHouseholds_Enumerators_EnumeratorId]
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisitHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] CHECK CONSTRAINT [FK_VerificationVisitHouseholds_Households_HouseholdId]
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisitHouseholds_Households_VerifiedHouseholdId] FOREIGN KEY([VerifiedHouseholdId])
REFERENCES [dbo].[Households] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] CHECK CONSTRAINT [FK_VerificationVisitHouseholds_Households_VerifiedHouseholdId]
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisitHouseholds_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] CHECK CONSTRAINT [FK_VerificationVisitHouseholds_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisitHouseholds_VerificationVisits_VerificationVisitId] FOREIGN KEY([VerificationVisitId])
REFERENCES [dbo].[VerificationVisits] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] CHECK CONSTRAINT [FK_VerificationVisitHouseholds_VerificationVisits_VerificationVisitId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_Districts_DistrictId] FOREIGN KEY([DistrictId])
REFERENCES [dbo].[Districts] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_Districts_DistrictId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_Regions_RegionId] FOREIGN KEY([RegionId])
REFERENCES [dbo].[Regions] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_Regions_RegionId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId])
REFERENCES [dbo].[RegistrationPeriods] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_States_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[States] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_States_StateId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_StatusId]
GO
ALTER TABLE [dbo].[VerificationVisits]  WITH CHECK ADD  CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_VerificationTypeId] FOREIGN KEY([VerificationTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[VerificationVisits] CHECK CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_VerificationTypeId]
GO
ALTER TABLE [dbo].[Villages]  WITH CHECK ADD  CONSTRAINT [FK_Villages_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Villages] CHECK CONSTRAINT [FK_Villages_AspNetUsers_CreatedById]
GO
ALTER TABLE [dbo].[Villages]  WITH CHECK ADD  CONSTRAINT [FK_Villages_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Villages] CHECK CONSTRAINT [FK_Villages_AspNetUsers_ModifiedById]
GO
ALTER TABLE [dbo].[Villages]  WITH CHECK ADD  CONSTRAINT [FK_Villages_Town_TownId] FOREIGN KEY([TownId])
REFERENCES [dbo].[Town] ([Id])
GO
ALTER TABLE [dbo].[Villages] CHECK CONSTRAINT [FK_Villages_Town_TownId]
GO
