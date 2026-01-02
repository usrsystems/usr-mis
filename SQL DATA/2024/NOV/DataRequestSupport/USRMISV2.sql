USE [master]
GO

CREATE DATABASE [USRMISV2]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'USRMISV2', FILENAME = N'D:\DbFiles\USRMISV2.mdf' , SIZE = 10297344KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'USRMISV2_log', FILENAME = N'D:\DbFiles\USRMISV2_log.ldf' , SIZE = 41689088KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [USRMISV2] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
    EXEC [USRMISV2].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [USRMISV2] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [USRMISV2] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [USRMISV2] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [USRMISV2] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [USRMISV2] SET ARITHABORT OFF 
GO
ALTER DATABASE [USRMISV2] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [USRMISV2] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [USRMISV2] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [USRMISV2] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [USRMISV2] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [USRMISV2] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [USRMISV2] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [USRMISV2] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [USRMISV2] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [USRMISV2] SET  DISABLE_BROKER 
GO
ALTER DATABASE [USRMISV2] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [USRMISV2] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [USRMISV2] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [USRMISV2] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [USRMISV2] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [USRMISV2] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [USRMISV2] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [USRMISV2] SET RECOVERY FULL 
GO
ALTER DATABASE [USRMISV2] SET  MULTI_USER 
GO
ALTER DATABASE [USRMISV2] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [USRMISV2] SET DB_CHAINING OFF 
GO
ALTER DATABASE [USRMISV2] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [USRMISV2] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [USRMISV2] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [USRMISV2] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'USRMISV2', N'ON'
GO
ALTER DATABASE [USRMISV2] SET QUERY_STORE = OFF
GO
USE [USRMISV2]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[SystemCodeDetailView]
AS
    SELECT t1.Id,
        t1.Code,
        t1.[Description],
        t2.Code AS ParentCode, t1.OrderNo
    FROM SystemCodeDetails t1
        JOIN SystemCodes t2 ON t2.id = t1.SystemCodeId
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
    [ApplicantConsentId] [int] NULL,
    [ApplicantConsentReasonId] [int] NULL,
    [ApplicantConsentReasonsOther] [nvarchar](max) NULL,
    [LostChildrenUnder5YearsId] [int] NULL,
    [NumberOfChildrenDied] [int] NULL,
    [NumberOfWomenDied] [int] NULL,
    [OtherCountryCode] [nvarchar](max) NULL,
    [WomanDiedDuringBirthId] [int] NULL,
    CONSTRAINT [PK_Households] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
    [ApplicantConsentOther] [nvarchar](max) NULL,
    [DisabilityTypeId] [int] NULL,
    [MemberConsentId] [int] NULL,
    [MemberConsentReasonId] [int] NULL,
    [NominatedAsAlternateHHHeadId] [int] NULL,
    [WorkedInOwnHouseholdFarmingId] [int] NULL,
    CONSTRAINT [PK_HouseholdMembers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE    VIEW  [dbo].[MembersFingerPrintsView]
AS
    SELECT T3.Srn as HouseholdSrn, T2.SerialNumber as MemberSerialNo,
        T3.FirstName AS ApplicantFirstName, T2.DateOfBirth,
        t3.MiddleName as ApplicantMiddleName,
        T3.IdentityNumber as ApplicantIdentityNumber,
        T3.LastName AS ApplicantLastName, T3.OtherNames AS ApplicantOtherNames,
        t3.PhoneNumber as ApplicantPhoneNumber,
        T2.IdentityNumber as MemberIdentityNumber,
        T2.FirstName, T2.MiddleName, T2.LastName, T2.OtherNames, T2.MotherFirstName, T2.MotherLastName,
        T2.MotherMiddleName, T2.MotherSerialNumber, T2.MotherOtherNames, T2.FatherSerialNumber,
        T4.Code As Sex,
        T1.FingerPrintJPEGImage As FingerPrintImage,
        T6.Code As FingerType,
        t5.Code As HandType
    FROM MemberFingerPrints T1
        INNER JOIN HouseholdMembers T2 ON T1.HouseholdMemberId = T2.Id
        INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
        INNER JOIN SystemCodeDetailView  T4 ON T2.SexId = T4.Id
        INNER JOIN SystemCodeDetailView T5 ON T1.HandTypeId = T5.Id
        INNER JOIN SystemCodeDetailView T6 ON T1.FingerTypeId = T6.Id
    WHERE T1.FingerPrintTemplate IS NOT NULL

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[CrfHouseholdsMembersWithoutExceptions]
AS
    SELECT T2.*
    FROM CrfHouseholds t1
        INNER JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey
        LEFT JOIN DataValidationExceptions T3 ON t3.CrfHouseholdId = t1.id
        LEFT JOIN DataValidationExceptions T4 ON t4.CrfHouseholdMemberId = t2.id
    WHERE t3.CrfHouseholdId IS NULL AND t4.CrfHouseholdMemberId IS NULL;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[GEOVIEW]
AS
    SELECT t1.Name AS STATE,
        t2.name AS Region,
        t3.name AS District,
        t3.id AS DistrictId,
        t1.id AS StateId,
        t2.id AS RegionId,
        t1.code AS StateCode,
        t2.code AS RegionCode,
        t3.code AS DistrictCode
    FROM states t1
        JOIN regions t2 ON t2.StateId = t1.id
        JOIN districts t3 ON t3.RegionId = t2.id;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[BeneficiaryEnrolmentView]
AS
    SELECT T1.FirstName, T1.LastName, T1.MiddleName, T1.FourthName, T1.BenePhoneNumber, T1.EnrolmentDate,
        T1.BeneficiaryNo, T1.DateofBirth, T3.Description as EnrolmentStatus, T4.District, T5.Code AS Gender
, T6.Description AS Programme
    FROM HouseholdEnrolments T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN SystemCodeDetailView T3 ON T1.EnrolmentStatusId = T3.Id
        INNER JOIN GEOVIEW T4 ON T1.DistrictId = T4.DistrictId
        INNER JOIN SystemCodeDetailView T5 ON T1.GenderId = T5.Id
        INNER JOIN SystemCodeDetailView  T6 ON T6.Id = T1.ProgrammeId
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[EnumeratorsHouseholdRegistrationView]
AS
    WITH
        AggregatedData
        AS
        (
            SELECT
                T3.Name AS RegistrationCentre,
                CONCAT(T2.FirstName, ' ', ISNULL(T2.MiddleName, ''), ' ', T2.LastName) AS EnumeratorName,
                COUNT(T1.Id) AS TotalHouseholds,
                SUM(DATEDIFF(MINUTE, '00:00:00', T1.RegistrationTimeSpan)) AS TotalMinutes,
                AVG(CAST(DATEDIFF(MINUTE, '00:00:00', T1.RegistrationTimeSpan) AS FLOAT)) AS AverageTimePerHousehold
            FROM Households T1
                INNER JOIN Enumerators T2 ON T1.EnumeratorId = T2.Id
                LEFT JOIN Enumerators T4 ON T1.SupervisorId = T2.Id
                INNER JOIN RegistrationCentres T3 ON T1.RegistrationCentreId = T3.Id
            GROUP BY T3.Name, T2.FirstName,T2.MiddleName,T2.LastName, T4.FirstName,T4.MiddleName,T4.LastName
        )
    SELECT DISTINCT
        RegistrationCentre,
        EnumeratorName,
        TotalHouseholds,
        TotalMinutes / NULLIF(TotalHouseholds, 0) AS AverageMinutesPerHousehold
    FROM AggregatedData;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdAssetDataRequestView]
AS
    SELECT T1.Id, T2.Code as AssetCode,
        T1.HouseholdId,
        T1.AssetNumber,
        T3.Code as AssetTypeCode
    FROM HouseholdAssets t1
        INNER JOIN SystemCodeDetails T2 ON T2.Id = T1.AssetId
        INNER JOIN SystemCodes T3 ON T1.AssetTypeId = T3.Id;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[HouseholdIncomeDataRequestView]
AS
    SELECT T1.HouseholdId, T2.Code as IncomeType
    FROM HouseholdIncomes t1
        JOIN SystemCodeDetailView t2 ON t2.Id = t1.IncomeTypeId
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.household_services_view source

CREATE    VIEW [dbo].[HouseholdServicesDataRequestView]
AS
    SELECT
        s0.Id,
        s0.HouseholdId,
        s1.[Code] AS PrimarySchoolNonQuranic,
        s2.[Code] AS PrimarySchoolQuranic,
        s3.[Code] AS TimeToReachHealthFacility,
        s0.HealthFacilityDistance,
        s4.description AS FreqMobileClinicVisits
    FROM HouseholdServices s0
        LEFT JOIN SystemCodeDetails s1 ON s1.id = s0.PrimarySchoolNearbyId
        LEFT JOIN SystemCodeDetails s2 ON s2.id = s0.QuranicSchoolNearById
        LEFT JOIN SystemCodeDetails s3 ON s3.id = s0.HealthFacilityTravelTimeId
        LEFT JOIN SystemCodeDetails s4 ON s4.id = s0.ClinicFrequencyId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.geo_view_community source

CREATE    VIEW  [dbo].[GeoViewCommunity]
AS
    SELECT t1.name AS state,
        t2.name AS Region,
        t3.name AS District,
        t3.id AS DistrictId,
        t1.id AS StateId,
        t2.id AS RegionId,
        t1.code AS StateCode,
        t2.code AS RegionCode,
        t3.code AS DistrictCode,
        t4.name AS Community,
        t4.id AS CommunityId
    FROM States t1
        JOIN Regions t2 ON t2.StateId = t1.Id
        JOIN Districts t3 ON t3.RegionId = t2.Id
        JOIN Communities t4 ON t4.DistrictId = t3.Id;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdMembersDataRequestView]
AS
    SELECT
        T1.Id,
        T1.HouseholdId,
        t1.SerialNumber,
        t1.FirstName,
        t1.MiddleName,
        t1.LastName,
        t1.OtherNames,
        t1.IdentityNumber,
        t31.[Code] AS IdentityType,
        t1.OtherIdentityType,
        t1.OtherIdentityNumber,
        t2.Code AS Sex,
        t1.DateOfBirth AS DateOfBirth,
        t3.Code AS PregnantLactating,
        t4.Code AS Relationship,
        T1.RelationshipOther,
        t5.Code AS MotherResidesInHH,
        t1.MotherSerialNumber,
        t6.Code AS FatherResidesInHH,
        t1.FatherSerialNumber,
        t7.Code AS MaritalStatus,
        t8.Code AS CanRead,
        t9.Code AS CanWrite,
        t10.Code AS AttendingSchool,
        t11.Code AS CurrentSchoolLevel,
        t12.Code AS HasAttendedSchool,
        t13.Code AS HighestSchoolLevel,
        t14.Code AS HasDisability,
        t15.Code AS HasChronicIllness,
        t16.Code AS HasHealthInsurance,
        t17.Code AS IsMalnutritioned,
        t18.Code AS HasReceivedTreatment,
        t19.Code AS HasReceivedVaccine,
        t20.Code AS HasReceivedPrenatalCare,
        t21.Code AS WorkedLast7days,
        t22.Code AS MainActivityLast7days,
        t23.Code AS SectorLast7days,
        T1.SectorOther,
        t4.Code AS WillingToWork,
        t24.[Code] AS IsJobSearching,
        t25.[Code] AS IsLactating,
        t32.[Code] AS IsPregnant,
        t29.[Code] AS KnowsMonthOfBirth,
        t30.[Code] AS KnowsDateOfBirth,
        t26.[Code] AS MemberStatus,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        x2.State,
        x2.Region,
        x2.District,
        x2.Community
    FROM HouseholdMembers T1
        INNER JOIN households x ON x.id = t1.HouseholdId
        INNER JOIN GeoViewCommunity x2 ON x2.CommunityId = x.CommunityId
        INNER JOIN SystemCodeDetailView t31 ON t1.IdentityTypeId = t31.Id
        INNER JOIN SystemCodeDetailView t2 ON t2.Id = t1.SexId
        LEFT JOIN SystemCodeDetailView t3 ON t3.Id = t1.IsPregnantId
        LEFT JOIN SystemCodeDetailView t4 ON t4.Id = t1.RelationshipId
        LEFT JOIN SystemCodeDetailView t5 ON t5.Id = t1.IsMotherResidentId
        LEFT JOIN SystemCodeDetailView t6 ON t6.Id = t1.IsFatherResidentId
        LEFT JOIN SystemCodeDetailView t7 ON t7.Id = t1.MaritalStatusId
        LEFT JOIN SystemCodeDetailView t8 ON t8.Id = t1.MemberCanReadId
        LEFT JOIN SystemCodeDetailView t9 ON t9.Id = t1.MemberCanWriteId
        LEFT JOIN SystemCodeDetailView t10 ON t10.Id = t1.IsAttendingSchoolId
        LEFT JOIN SystemCodeDetailView t11 ON t11.Id = t1.CurrentSchoolLevelId
        LEFT JOIN SystemCodeDetailView t12 ON t12.Id = t1.HasAttendedSchoolId
        LEFT JOIN SystemCodeDetailView t13 ON t13.Id = t1.HighestSchoolLevelId
        LEFT JOIN SystemCodeDetailView t14 ON t14.Id = t1.HasDisabilityId
        LEFT JOIN SystemCodeDetailView t15 ON t15.Id = t1.HasChronicIllnessId
        LEFT JOIN SystemCodeDetailView t16 ON t16.Id = t1.HasHealthInsuranceId
        LEFT JOIN SystemCodeDetailView t17 ON t17.Id = t1.IsMalnutritionedId
        LEFT JOIN SystemCodeDetailView t18 ON t18.Id = t1.HasReceivedTreatmentId
        LEFT JOIN SystemCodeDetailView t19 ON t19.Id = t1.HasReceivedVaccineId
        LEFT JOIN SystemCodeDetailView t20 ON t20.Id = t1.HasReceivedPreNatalCareId
        LEFT JOIN SystemCodeDetailView t21 ON t21.Id = t1.HasWorkedInMonthId
        LEFT JOIN SystemCodeDetailView t22 ON t22.Id = t1.MonthMainActivityId
        LEFT JOIN SystemCodeDetailView t23 ON t23.Id = t1.SectorId
        LEFT JOIN SystemCodeDetailView t24 ON t24.Id = t1.IsJobSearchingId
        LEFT JOIN SystemCodeDetailView t25 ON t25.Id = t1.IsLactatingId
        LEFT JOIN SystemCodeDetailView t26 ON t26.Id = t1.StatusId
        LEFT JOIN HouseholdMembers t27 ON t27.Id = t1.FatherId
        LEFT JOIN HouseholdMembers t28 ON t28.Id = t1.MotherId
        LEFT JOIN SystemCodeDetailView t29 ON t29.Id = t1.MonthOfBirthId
        LEFT JOIN SystemCodeDetailView t30 ON t30.Id = t1.KnowsDOBId
        LEFT JOIN SystemCodeDetailView t32 ON t32.Id = t1.IsPregnantId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
    [DrySeasonWaterSourceId] [int] NULL,
    [DrySeasonWaterSourceOther] [nvarchar](max) NULL,
    [DrySeasonWaterSourceTimeId] [int] NULL,
    [LightingSourceId] [int] NULL,
    [LightingSourceOther] [nvarchar](max) NULL,
    [WallTypeId] [int] NULL,
    [WallTypeOther] [nvarchar](max) NULL,
    CONSTRAINT [PK_HouseholdCharacteristics] PRIMARY KEY CLUSTERED 
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE      VIEW [dbo].[HouseholdCharacteristictsDataRequestView]
AS

    SELECT DISTINCT T1.HouseholdId, T2.Code AS HouseType,
        T1.HouseTypeOther,
        T3.Code AS HouseOwnership,
        T1.HouseOwnershipOther,
        T4.Code AS IsIdpHousehold,
        T5.Code AS IsLivingInIdpCamp,
        T6.Code AS IsNonIdpLivingAroundCamp,
        T7.Code AS IsHouseholdReturnee,
        T8.StateCode as OriginState,
        T9.DistrictCode AS OriginDistrict,
        T10.Code AS IdpCamp,
        T11.Code AS ReturneeFrom,
        T12.Code AS IsRefugee,
        T13.StateCode as ReturneeState,
        T14.DistrictCode AS ReturneeDistrict,
        T15.Code AS ReturneeCountry,
        T16.Code  as RefugeeCountry,
        T1.OtherRefugeeCountry,
        T1.OtherReturneeCountry,
        T17.Code as ChangeLivingArrangement,
        T18.Code as WaterSource,
        T1.WaterSourceOther,
        T19.Code AS WaterSourceTime,
        T20.Code AS ElectricitySource,
        T1.ElectricitySourceOther,
        T21.Code AS EnergySource,
        T1.EnergySourceOther,
        T22.Code AS HasToiletFacility,
        T1.HasToiletFacilityOther,
        T23.Code AS Toilet,
        T1.ToiletOther,
        T24.Code AS IsToiletFacilitySharedOther,
        T1.ToiletFacilitySharedBy,
        T25.Code AS RoofMaterial,
        T1.RoofOther,
        T26.Code As FloorMaterial,
        T1.FloorOther,
        T27.Code AS HasLandAccess,
        T1.TotalPlotsArea,
        T28.Code AS UnitOfMeasure,
        T29.Code AS LandOwnership,
        T1.LandOwnershipOther,
        T30.Code AS HasNonAgriculturalLand,
        T31.Code AS NonAgriculturalLandUnitOfMeasure,
        T32.Code AS HasRealEstate,
        T33.Code AS HouseHoldRaiseLivestock,
        T34.Code AS  MainIncomeSource,
        T1.OtherIncomeSources,
        T35.Code AS HasMemberFishing,
        T36.Code AS IsNomadHousehold,
        T1.NumberOfRooms
    from HouseholdCharacteristics T1
        INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId = T2.Id
        INNER JOIN SystemCodeDetailView T3 ON T1.HouseOwnershipId = T3.Id
        INNER JOIN SystemCodeDetailView T4 ON T1.IsIdpHouseholdId = T4.Id
        LEFT JOIN SystemCodeDetailView T5 ON T1.IsLivingInIdpCampId = T5.Id
        LEFT JOIN SystemCodeDetailView T6 ON T1.IsNonIdpLivingAroundCampId = T6.Id
        LEFT JOIN SystemCodeDetailView T7 ON T1.IsHouseholdReturneeId = T7.Id
        LEFT JOIN GEOVIEW T8 ON T1.OriginStateId = T8.StateId
        LEFT JOIN GEOVIEW T9 ON T1.OriginDistrictId = T9.DistrictId
        LEFT JOIN SystemCodeDetailView T10 ON T1.IdpCampId = T10.Id
        LEFT JOIN SystemCodeDetailView T11 ON T1.ReturneeFromId = T11.Id
        LEFT JOIN SystemCodeDetailView T12 ON T1.IsRefugeeId = T12.Id
        LEFT JOIN GEOVIEW T13 ON T1.ReturneeStateId = T13.StateId
        LEFT JOIN GEOVIEW T14 ON T1.ReturneeDistrictId = T14.DistrictId
        LEFT JOIN SystemCodeDetailView T15 ON T1.ReturneeCountryId = T15.Id
        LEFT JOIN SystemCodeDetailView T16 ON T1.RefugeeCountryId = T16.Id
        LEFT JOIN SystemCodeDetailView T17 ON T1.ChangeLivingArrangementId = T17.Id
        LEFT JOIN SystemCodeDetailView T18 ON T1.WaterSourceId = T18.Id
        LEFT JOIN SystemCodeDetailView T19 ON T1.WaterSourceTimeId = T19.Id
        LEFT JOIN SystemCodeDetailView T20 ON T1.ElectricitySourceId = T20.Id
        LEFT JOIN SystemCodeDetailView T21 ON T1.EnergySourceId = T21.Id
        LEFT JOIN SystemCodeDetailView T22 ON T1.HasToiletFacilityId = T22.Id
        LEFT JOIN SystemCodeDetailView T23 ON T1.ToiletId = T23.Id
        LEFT JOIN SystemCodeDetailView T24 ON T1.IsToiletFacilitySharedOtherId = T24.Id
        LEFT JOIN SystemCodeDetailView T25 ON T1.RoofMaterialId = T25.Id
        LEFT JOIN SystemCodeDetailView T26 ON T1.FloorMaterialId = T26.Id
        LEFT JOIN SystemCodeDetailView T27 ON T1.HasLandAccessId = T27.Id
        LEFT JOIN SystemCodeDetailView T28 ON T1.UnitOfMeasureId = T28.Id
        LEFT JOIN SystemCodeDetailView T29 ON T1.LandOwnershipId = T29.Id
        LEFT JOIN SystemCodeDetailView T30 ON T1.HasNonAgriculturalLandId = T30.Id
        LEFT JOIN SystemCodeDetailView T31 ON T1.NonAgriculturalLandUnitOfMeasureId = T31.Id
        LEFT JOIN SystemCodeDetailView T32 ON T1.HasRealEstateId = T32.Id
        LEFT JOIN SystemCodeDetailView T33 ON T1.HouseHoldRaiseLivestockId = T33.Id
        LEFT JOIN SystemCodeDetailView T34 ON T1.MainIncomeSourceId = T34.Id
        LEFT JOIN SystemCodeDetailView T35 ON T1.AnyMemberFishId = T35.Id
        LEFT JOIN SystemCodeDetailView T36 ON T1.IsNomadHouseholdId = T36.Id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[DataSharingFormatView]
AS
    SELECT T2.DataSharingMatrixId, T4.Id, T4.[Description], T1.PartnerTypeId, T3.Code AS DataRequestType
    FROM DataSharingMatrices  T1
        INNER JOIN DataSharingMatrixDetails T2 ON  T1.Id = T2.DataSharingMatrixId
        INNER JOIN SystemCodeDetailView  T3 ON T1.DataRequestTypeId = T3.Id
        INNER JOIN SystemCodeDetailView  T4 ON T2.DataRequestFormatId = T4.Id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[PartnerDataTypeView]
AS
    SELECT DISTINCT T3.Id, T3.[Description], T1.PartnerTypeId
    FROM DataSharingMatrices  T1
        INNER JOIN DataSharingMatrixDetails T2 ON  T1.Id = T2.DataSharingMatrixId
        INNER JOIN SystemCodeDetailView  T3 ON T1.DataRequestTypeId = T3.Id
    WHERE T3.ParentCode ='DRDT'

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create   view [dbo].[DataRequestHouseholdsView]
as
    SELECT DISTINCT
        t1.Id AS HouseholdId,
        t1.Srn AS SRN,
        t6.Name AS RegistrationCentre,
        T7.Name AS RegistrationPeriod,
        T8.Code AS IdentityType,
        T1.OtherIdentityType,
        T1.IdentityNumber,
        t2.State,
        t2.Region,
        t2.District,
        t2.Community AS CommunityName,
        t2.CommunityId ,
        TRY_CONVERT(DATETIME,t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME,t1.CreatedOn, 103) AS RegisteredOn,
        t1.FirstName AS ApplicantFirstName,
        t1.MiddleName AS ApplicantMiddleName,
        t1.LastName AS ApplicantLastName,
        t1.OtherNames AS ApplicantOtherName,
        CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) AS ApplicantFullName,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        t1.PhoneNumber,
        t1.OtherPhoneNumber,
        T9.Code AS PhoneOwnership,
        t4.Code AS IsApplicantHead,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.Address,
        t1.MembersCount AS NoOfMembers,
        t1.WelfareScore,
        t1.CRFVersion,
        T10.Code AS SurveyConsented,
        T1.SurveyLocation,
        T11.[Code] AS HouseholdStatus,
        T1.ApprovedOn AS ApprovalDate,
        t14.Code AS HasAlternatePhone,
        T15.Code AS AlternatePhoneOwnership,
        T16.Code AS ResideInCommunity,
        T17.Code AS CommunityResidenceDuration,
        T1.ScopeId,
        T19.Id AS DataRequestId,
        T19.DataRequestCode,
        T19.PartnerId
    FROM DataRequestHouseholds T18
        INNER JOIN DataRequests T19 ON T18.DataRequestId =T19.Id
        INNER JOIN Households t1 ON T1.Id = T18.HouseholdId
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId = t1.CommunityId
        INNER JOIN RegistrationCentres t6 ON t6.Id = t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.Id = t1.RegistrationPeriodId
        INNER JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
        INNER JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
        LEFT JOIN SystemCodeDetails t4 ON t4.Id = t1.IsApplicantHeadId
        LEFT JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
        LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
        LEFT JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
        LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
        LEFT JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId

                
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE    VIEW [dbo].[HouseholdDataRequestView]
AS
    SELECT DISTINCT
        t1.Id AS HouseholdId,
        t1.Srn AS SRN,
        t6.Name AS RegistrationCentre,
        T7.Name AS RegistrationPeriod,
        T8.Code AS IdentityType,
        T1.OtherIdentityType,
        T1.IdentityNumber,
        t2.State,
        t2.Region,
        t2.District,
        t2.Community AS CommunityName,
        t2.CommunityId ,
        TRY_CONVERT(DATETIME,t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME,t1.CreatedOn, 103) AS RegisteredOn,
        t1.FirstName AS ApplicantFirstName,
        t1.MiddleName AS ApplicantMiddleName,
        t1.LastName AS ApplicantLastName,
        t1.OtherNames AS ApplicantOtherName,
        CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) AS ApplicantFullName,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        t1.PhoneNumber,
        t1.OtherPhoneNumber,
        T9.Code AS PhoneOwnership,
        t4.Code AS IsApplicantHead,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.Address,
        t1.MembersCount AS NoOfMembers,
        t1.WelfareScore,
        t1.CRFVersion,
        T10.Code AS SurveyConsented,
        T1.SurveyLocation,
        T11.[Code] AS HouseholdStatus,
        T1.ApprovedOn AS ApprovalDate,
        t14.Code AS HasAlternatePhone,
        T15.Code AS AlternatePhoneOwnership,
        T16.Code AS ResideInCommunity,
        T17.Code AS CommunityResidenceDuration,
        T1.ScopeId,
        T19.Id AS DataRequestId,
        T19.DataRequestCode,
        T19.PartnerId
    FROM Households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId = t1.CommunityId
        INNER JOIN RegistrationCentres t6 ON t6.Id = t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.Id = t1.RegistrationPeriodId
        INNER JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
        INNER JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
        LEFT JOIN SystemCodeDetails t4 ON t4.Id = t1.IsApplicantHeadId
        LEFT JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
        LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
        LEFT JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
        LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
        LEFT JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
        LEFT JOIN DataRequestHouseholds T18 ON T1.Id = T18.HouseholdId
        LEFT JOIN DataRequests T19 ON T18.DataRequestId =T19.Id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_member_exception_view source

CREATE    VIEW [dbo].[CRFHouseholdMemberExceptionView]
AS
    SELECT
        t3.Id AS RuleId,
        t3.description AS Exception,
        t2.ParentKey AS HHParentKey,
        T1.ExceptionValue,
        T2.Id,
        T2.MemberSerialNo,
        T2.FirstMemberName,
        T2.SecondMemberName,
        T2.ThirdMemberName,
        T2.FourthMemberName,
        T2.NationalIdNo,
        T2.OtherIdType,
        T2.OtherIdTypeOther,
        T2.OtherIdTypeNumber,
        T2.HoHMother1stName,
        T2.HoHMother2ndName,
        T2.HoHMother3rdName,
        T2.HoHMother4thName,
        T2.Sex,
        T2.KnowExactAge,
        T2.DateOfBirth,
        T2.AgeYears,
        T2.AgeInMonthsLessThan1Yr,
        T2.BirthMonth,
        T2.RelationshipToHoH,
        T2.RelationshipToHoHOther,
        T2.MotherResidesInHh,
        T2.SerialNumberMother,
        T2.FatherResidesInHh,
        T2.SerialNumberFather,
        T2.MaritalStatus,
        T2.Lactating,
        T2.Pregnant,
        T2.CanRead,
        T2.CanWrite,
        T2.SchoolingCurrently,
        T2.LevelOfSchooling,
        T2.SchooledBefore,
        T2.HighestEducation,
        T2.Malnutrition,
        T2.Treatment,
        T2.Vaccination,
        T2.PreNatalCare,
        T2.Disability,
        T2.ChronicIllness,
        T2.HealthInsurance,
        T2.WorkedLast7Days,
        T2.MainActivityLast7Days,
        T2.SectorLast7Days,
        T2.SectorLast7DaysOther,
        T2.AgricultureTypes,
        T2.WillingToWorkLast7Days,
        T2.ParentKey,
        T2.RosterKey,
        T2.ImportId
    FROM DataValidationExceptions t1
        JOIN CrfHouseholdMembers t2 ON t2.id = t1.CrfHouseholdMemberId
        JOIN DataValidationRules t3 ON t3.id = t1.DataValidationRuleId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_exception_view source

CREATE    VIEW [dbo].[CrfHouseholdMemberExceptionSummaryView]
AS

    SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
    FROM CrfHouseholdMemberExceptionView
    GROUP BY ImportId,RuleId,[Exception] 

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_exception_view source

CREATE    VIEW [dbo].[CRFHouseholdExceptionView]
AS
    SELECT
        t3.Id AS RuleId,
        t3.description AS Exception,
        T1.ExceptionValue,
        T2.Id,
        T2.RegistrationDate,
        T2.ConsentGiven,
        T2.DeclarationFirstName,
        T2.DeclarationSecondName,
        T2.DeclarationThirdName,
        T2.DeclarationFourthName,
        T2.UniqueIdType,
        T2.UniqueIdTypeOther,
        T2.UniqueIdNo,
        T2.State,
        T2.District,
        T2.Village,
        T2.FirstName,
        T2.SecondName,
        T2.ThirdName,
        T2.FourthName,
        T2.IsHouseholdMember,
        T2.RelationshipOfApplicant,
        T2.IsHhHead,
        T2.MainPhoneNo,
        T2.MainPhoneNoOwner,
        T2.HasAlternativePhoneNo,
        T2.AlternativePhoneNo,
        T2.OnwerAlternativePhoneNo,
        T2.Address,
        T2.GpsLocationLatitude,
        T2.GpsLocationLongitude,
        T2.GpsLocationAltitude,
        T2.NoOfMembersInHh,
        T2.IsAResident,
        T2.ResidentPeriod,
        T2.HhAnIdpHousehold,
        T2.StateIdp,
        T2.DistrictIdp,
        T2.HhInIdpCamp,
        T2.IdpCamp,
        T2.HhInHostCommunity,
        T2.HhReturnee,
        T2.ReturneeFrom,
        T2.ReturneeState,
        T2.ReturneeDistrict,
        T2.ReturneeCountry,
        T2.ReturneeCountryOther,
        T2.RefugeeStatus,
        T2.RefugeesCountry,
        T2.RefugeesCountryOther,
        T2.MembersMove,
        T2.MovementMonths,
        T2.HousingHousetype,
        T2.HousingHousetypeOther,
        T2.HousingLivingArrangement,
        T2.HousingLivingArrangementOther,
        T2.HousingDrinkingWaterSource,
        T2.HousingDrinkingWaterSourceOther,
        T2.HousingTimeToWaterSource,
        T2.HousingLightingSource,
        T2.HousingLightingSourceOther,
        T2.HousingEnergyCooking,
        T2.HousingEnergyCookingOther,
        T2.HousingToiletPresent,
        T2.HousingToiletType,
        T2.HousingToiletTypeOther,
        T2.HousingToiletSharedWithOtherHhs,
        T2.HousingHhSharingToilet,
        T2.HousingRooms,
        T2.HousingRoofMaterial,
        T2.HousingRoofMaterialOther,
        T2.HousingFloorMaterial,
        T2.HousingFloorMaterialOther,
        T2.LivelihoodIncomeSources,
        T2.LivelihoodIncomeSourcesOther,
        T2.LivelihoodMainIncomeSource,
        T2.LivelihoodMonthsHhHeadAway,
        T2.LivelihoodEngageFishing,
        T2.AccessToAgricLand,
        T2.AreaAgricLand,
        T2.UnitOfLandMeasure,
        T2.LandTenure,
        T2.LandTenureOther,
        T2.HhMembersOwnNonAgricLand,
        T2.HhOwnRealEstate,
        T2.RaiseLivestock,
        T2.Cattle,
        T2.GoatsSheep,
        T2.Chicken,
        T2.Horses,
        T2.Camels,
        T2.Donkeys,
        T2.AirConditioner,
        T2.Refrigerator,
        T2.WashingMachine,
        T2.CharcoalStove,
        T2.ElectricStove,
        T2.GasStove,
        T2.Television,
        T2.ComputerEquipment,
        T2.SatelliteDish,
        T2.Generator,
        T2.SolarPanel,
        T2.Car,
        T2.Motorcycle,
        T2.Truck,
        T2.MiniBus,
        T2.Tractor,
        T2.BoatMotorized,
        T2.BoatNonMonitorized,
        T2.AccessToServicesPrimarySchoolNonQuranic,
        T2.AccessToServicesPrimarySchoolQuranic,
        T2.AccessToServicesTimeToReachHealthFacility,
        T2.AccessToServicesDistanceHealthFacility,
        T2.AccessToServicesFreqMobileClinicVisits,
        T2.ParentKey,
        T2.SerialNoInIndividualsSheet,
        T2.ImportId,
        T2.Migrated
    FROM DataValidationExceptions t1
        JOIN CrfHouseholds t2 ON t2.id = t1.CrfHouseholdId
        JOIN DataValidationRules t3 ON t3.id = t1.DataValidationRuleId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_exception_view source

CREATE    VIEW [dbo].[CRFHouseholdExceptionSummaryView]
AS

    SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
    FROM CRFHouseholdExceptionView
    GROUP BY ImportId,RuleId,[Exception] 

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE    VIEW [dbo].[DataRequestHouseholdQueryView]
AS
    SELECT DISTINCT
        t1.Id AS HouseholdId,
        t1.Srn AS SRN,
        t6.Name AS RegistrationCentre,
        T7.Name AS RegistrationPeriod,
        T8.Code AS IdentityType,
        T1.OtherIdentityType,
        T1.IdentityNumber,
        t2.State,
        t2.Region,
        t2.District,
        t2.Community AS CommunityName,
        t2.CommunityId ,
        TRY_CONVERT(DATETIME,t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME,t1.CreatedOn, 103) AS RegisteredOn,
        t1.FirstName AS ApplicantFirstName,
        t1.MiddleName AS ApplicantMiddleName,
        t1.LastName AS ApplicantLastName,
        t1.OtherNames AS ApplicantOtherName,
        CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) AS ApplicantFullName,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        t1.PhoneNumber,
        t1.OtherPhoneNumber,
        T9.Code AS PhoneOwnership,
        t4.Code AS IsApplicantHead,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.Address,
        t1.MembersCount AS NoOfMembers,
        t1.WelfareScore,
        t1.CRFVersion,
        T10.Code AS SurveyConsented,
        T1.SurveyLocation,
        T11.[Code] AS HouseholdStatus,
        T1.ApprovedOn AS ApprovalDate,
        t14.Code AS HasAlternatePhone,
        T15.Code AS AlternatePhoneOwnership,
        T16.Code AS ResideInCommunity,
        T17.Code AS CommunityResidenceDuration,
        T1.ScopeId
    FROM Households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId = t1.CommunityId
        INNER JOIN SystemCodeDetails t4 ON t4.Id = t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
        LEFT JOIN RegistrationCentres t6 ON t6.Id = t1.RegistrationCentreId
        LEFT JOIN RegistrationPeriods t7 ON t7.Id = t1.RegistrationPeriodId
        LEFT JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
        LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
        LEFT JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
        LEFT JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
        LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
        LEFT JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE           VIEW [dbo].[DataRequestHouseholdsExportView]
AS
    SELECT DISTINCT
        T18.DataRequestId,
        t1.Id AS HouseholdId,
        t1.Srn AS SerialNumber,
        t6.Name AS RegistrationCentre,
        T7.Name AS RegistrationPeriod,
        T8.Code AS IdentityType,
        T1.OtherIdentityType,
        T1.IdentityNumber,
        t2.State,
        t2.Region,
        t2.District,
        t2.Community AS CommunityName,
        t2.CommunityId ,
        TRY_CONVERT(DATETIME,t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME,t1.CreatedOn, 103) AS RegisteredOn,
        t1.FirstName AS ApplicantFirstName,
        t1.MiddleName AS ApplicantMiddleName,
        t1.LastName AS ApplicantLastName,
        t1.OtherNames AS ApplicantOtherName,
        CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) AS ApplicantFullName,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        T1.PhoneNumber,
        T20.Code As Sex,
        T19.DateOfBirth,
        T21.Code AS Relationship,
        T22.Code AS MotherResidesInHH,
        T23.Code AS FatherResidesInHH,
        T24.Code AS MaritalStatus,
        T25.Code AS MemberCanRead,
        T26.Code AS MemberCanWrite,
        T27.Code AS IsAttendingSchool,
        T29.Code AS HighestSchoolLevel,
        t1.OtherPhoneNumber,
        T9.Code AS PhoneOwnership,
        t4.Code AS IsApplicantHead,
        T28.Code AS HasAttendedSchool,
        T30.Code AS HasDisability,
        T31.Code AS HasChronicIllness,
        T32.Code AS HasHealthInsurance,
        T33.Code AS IsPregnant,
        T34.Code AS IsLactating,
        T35.Code AS HasReceivedVaccine,
        T36.Code AS IsMalnutritioned,
        T37.Code AS IsJobSearching,
        T38.Code AS HasWorkedInMonth,
        T39.Code AS MonthMainActivity,
        T40.Code AS Sector,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.Address,
        t1.MembersCount AS NoOfMembers,
        t1.WelfareScore,
        t1.CRFVersion,
        T10.Code AS SurveyConsented,
        T1.SurveyLocation,
        T11.[Description] AS HouseholdStatus,
        T1.ApprovedOn AS ApprovalDate,
        t14.Code AS HasAlternatePhone,
        T15.Code AS AlternatePhoneOwnership,
        T16.Code AS ResideInCommunity,
        T17.Code AS CommunityResidenceDuration,
        T42.Code AS HouseType,
        T43.Code AS HouseOwnership,
        T44.Code AS IsIdpHousehold,
        T45.Code AS IsLivingInIdpCamp,
        T46.Code AS IsNonIdpLivingAroundCamp,
        T49.Code AS ChangeLivingArrangement,
        T50.Code AS IsToiletFacilitySharedOther,
        T41.NumberOfRooms,
        T51.Code AS WaterSource,
        T52.Code AS EnergySource,
        T53.Code AS ElectricitySource,
        T54.Code AS HasToiletFacility,
        T55.Code AS ToiletType,
        T56.Code AS HasLandAccess,
        T57.Code AS PrimarySchoolNearby,
        T57.Code AS HealthFacilityTravelTime,
        T48.HealthFacilityDistance,
        T59.Code AS QuranicSchoolNearby,
        CASE WHEN T60.TotalLiveStock > 1 THEN 'Yes' ELSE 'No' END AS HouseHoldRaiseLivestock,
        T60.AssetTypes AS LivestockOrPoultry,
        T60.TotalLiveStock AS TotalLiveStock,
        CASE WHEN T61.TotalLiveStock > 1 THEN 'Yes' ELSE 'No' END AS HouseHoldHasDurableGoods,
        T61.AssetTypes AS DurableGoods,
        T61.TotalLiveStock AS TotalDurableGoods,
        T62.IncomeTypes AS SourceOfIncome,
        T68.MonthsAway,
        T1.ProgrammeRecipientType,
        T1.ScopeId
    FROM Households T1
        INNER JOIN DataRequestHouseholds T18 ON T1.Id = T18.HouseholdId
        INNER JOIN HouseholdCharacteristics T41 ON T1.Id = T41.HouseholdId
        INNER JOIN HouseholdServices T48 ON T1.Id = T48.HouseholdId
        INNER JOIN HouseholdMembers T19 ON T1.Id = T19.HouseholdId
        INNER JOIN SystemCodeDetails T20 ON T19.SexId = T20.Id
        INNER JOIN SystemCodeDetails T21 ON T19.RelationshipId = T21.Id
        INNER JOIN GeoViewCommunity T2 ON t2.CommunityId = t1.CommunityId
        INNER JOIN SystemCodeDetails T4 ON t4.Id = t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
        INNER JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
        LEFT JOIN RegistrationCentres T6 ON t6.Id = t1.RegistrationCentreId
        LEFT JOIN RegistrationPeriods T7 ON t7.Id = t1.RegistrationPeriodId
        LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
        LEFT JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
        LEFT JOIN SystemCodeDetails T22 ON T19.IsMotherResidentId = T22.Id
        LEFT JOIN SystemCodeDetails T23 ON T19.IsFatherResidentId = T23.Id
        LEFT JOIN SystemCodeDetails T24 ON T19.MaritalStatusId = T24.Id
        LEFT JOIN SystemCodeDetails T25 ON T19.MemberCanReadId = T25.Id
        LEFT JOIN SystemCodeDetails T26 ON T19.MemberCanWriteId = T26.Id
        LEFT JOIN SystemCodeDetails T27 ON T19.IsAttendingSchoolId = T27.Id
        LEFT JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
        LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
        LEFT JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
        LEFT JOIN SystemCodeDetails T28 ON T19.HasAttendedSchoolId = T28.Id
        LEFT JOIN SystemCodeDetails T29 ON T19.HighestSchoolLevelId = T29.Id
        LEFT JOIN SystemCodeDetails T30 ON T19.HasDisabilityId = t30.Id
        LEFT JOIN SystemCodeDetails T31 ON T19.HasChronicIllnessId = T31.Id
        LEFT JOIN SystemCodeDetails T32 ON T19.HasHealthInsuranceId = T32.Id
        LEFT JOIN SystemCodeDetails T33 ON T19.IsPregnantId = T33.Id
        LEFT JOIN SystemCodeDetails T34 ON T19.IsLactatingId = T34.Id
        LEFT JOIN SystemCodeDetails T35 ON T19.HasReceivedVaccineId = T35.Id
        LEFT JOIN SystemCodeDetails T36 ON T19.IsMalnutritionedId = T36.Id
        LEFT JOIN SystemCodeDetails T37 ON T19.IsJobSearchingId = T37.Id
        LEFT JOIN SystemCodeDetails T38 ON T19.HasWorkedInMonthId = T38.Id
        LEFT JOIN SystemCodeDetails T39 ON T19.MonthMainActivityId = T39.Id
        LEFT JOIN SystemCodeDetails T40 ON T19.SectorId = T40.Id
        LEFT JOIN SystemCodeDetails T42 ON T41.HouseTypeId = T42.Id
        LEFT JOIN SystemCodeDetails T43 ON T41.HouseOwnershipId = T43.Id
        LEFT JOIN SystemCodeDetails T44 ON T41.IsIdpHouseholdId = T44.Id
        LEFT JOIN SystemCodeDetails T45 ON T41.IsLivingInIdpCampId = T45.Id
        LEFT JOIN SystemCodeDetails T46 ON T41.IsNonIdpLivingAroundCampId = T46.Id
        LEFT JOIN SystemCodeDetails T49 ON T41.ChangeLivingArrangementId = T49.Id
        LEFT JOIN SystemCodeDetails T50 ON T41.IsToiletFacilitySharedOtherId = T50.Id
        LEFT JOIN SystemCodeDetails T51 ON T41.WaterSourceId = T51.Id
        LEFT JOIN SystemCodeDetails T52 ON T41.EnergySourceId = T52.Id
        LEFT JOIN SystemCodeDetails T53 ON T41.ElectricitySourceId = T53.Id
        LEFT JOIN SystemCodeDetails T54 ON T41.HasToiletFacilityId = T54.Id
        LEFT JOIN SystemCodeDetails T55 ON T41.ToiletId = T55.Id
        LEFT JOIN SystemCodeDetails T56 ON T41.HasLandAccessId = T56.Id
        LEFT JOIN SystemCodeDetails T57 ON T48.PrimarySchoolNearbyId = T57.Id
        LEFT JOIN SystemCodeDetails T58 ON T48.HealthFacilityTravelTimeId = T58.Id
        LEFT JOIN SystemCodeDetails T59 ON T48.QuranicSchoolNearById = T59.Id
        LEFT JOIN (
        SELECT T1.HouseholdId, STRING_AGG(T3.Code, '; ') AS AssetTypes,
            SUM(T1.AssetNumber) AS TotalLiveStock
        FROM HouseholdAssets T1
            INNER JOIN SystemCodeDetailView T2 ON T1.AssetTypeId = T2.Id
            INNER JOIN SystemCodeDetailView T3 ON T1.AssetId = T3.Id
        WHERE T2.Code='Livestock'
        GROUP BY T1.HouseholdId
      ) T60 ON T1.Id = T60.HouseholdId
        LEFT JOIN (
        SELECT T1.HouseholdId, STRING_AGG(T3.Code, '; ') AS AssetTypes,
            SUM(T1.AssetNumber) AS TotalLiveStock
        FROM HouseholdAssets T1
            INNER JOIN SystemCodeDetailView T2 ON T1.AssetTypeId = T2.Id
            INNER JOIN SystemCodeDetailView T3 ON T1.AssetId = T3.Id
        WHERE T2.Code='Durable'
        GROUP BY T1.HouseholdId
      ) T61 ON T1.Id = T61.HouseholdId

        LEFT JOIN (
        SELECT T1.HouseholdId, STRING_AGG(T2.Code, '; ') AS IncomeTypes
        FROM HouseholdIncomes T1
            INNER JOIN SystemCodeDetailView T2 ON T1.IncomeTypeId = T2.Id
        GROUP BY T1.HouseholdId
      ) T62 ON T1.Id = T62.HouseholdId
        LEFT JOIN (
        SELECT T1.HouseholdId, STRING_AGG(T2.Code, '; ') AS MonthsAway
        FROM HouseholdMonthsAway T1
            INNER JOIN SystemCodeDetailView T2 ON T1.MonthId = T2.Id
        GROUP BY T1.HouseholdId
      ) T68 ON T1.Id = T68.HouseholdId 
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.user_group_view source

CREATE    VIEW  [dbo].[UserGroupView]
AS
    SELECT t1.id,
        t1.Name,
        t1.Description,
        t0.Description AS AccessLevel,
        concat(t2.FirstName, ' ', t2.MiddleName, ' ', t2.LastName) AS CreatedBy,
        t1.CreatedOn,
        concat(t3.FirstName, ' ', t3.MiddleName, ' ', t3.LastName) AS ModifiedBy,
        t1.ModifiedOn,
        concat(t5.FirstName, ' ', t5.MiddleName, ' ', t5.LastName) AS ReviewedBy,
        COALESCE(t1.ReviewedOn, t1.CreatedOn) AS ReviewedOn,
        0 AS RemainingDays
    FROM AspNetRoles t1
        INNER JOIN SystemCodeDetails t0 ON t0.id = t1.AccessLevelId
        LEFT JOIN AspNetUsers t2 ON t2.id = t1.CreatedById
        LEFT JOIN AspNetUsers t3 ON t3.id = t1.ModifiedById
        LEFT JOIN AspNetUsers t5 ON t5.id = t1.ReviewedById
    CROSS JOIN SystemSettings t4
    WHERE t4.[KEY] = 'USER.RIGTS.REVIEW.DAYS'
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW  [dbo].[CVListDetailView]
AS
    SELECT t1.Id,
        t1.CommunityValidationListId,
        t2.SRN,
        concat(t2.FirstName, ' ', t2.MiddleName, ' ', t2.LastName, ' ', t2.OtherNames) AS ApplicantName,
        t3.name AS Community,
        t4.State,
        t4.Region,
        t4.District,
        count(t5.id) AS Members,
        t2.Address,
        t6.description AS Status,
        t1.Remarks,
        t7.description AS Reason
    FROM CommunityValidationListDetails t1
        JOIN Households t2 ON t2.id = t1.HouseholdId
        JOIN Communities t3 ON t3.id = t2.CommunityId
        JOIN GEOVIEW t4 ON t4.DistrictId = t2.DistrictId
        JOIN HouseholdMembers t5 ON t5.HouseholdId = t2.id
        JOIN SystemCodeDetails t6 ON t6.id = t1.StatusId
        LEFT JOIN SystemCodeDetails t7 ON t7.id = t1.ReasonId
    GROUP BY t1.id, t1.CommunityValidationListId, t2.srn, t2.FirstName, t2.MiddleName, t2.LastName, t2.OtherNames, t3.name, t4.state, t4.region, t1.remarks, t4.district, t2.address, t6.description, t7.description
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[EnumeratorStats]
AS
    SELECT count(*) AS COUNT,
        T1.IdNumber AS IDNo,
        t1.FirstName,
        T1.MiddleName,
        T1.LastName,
        T1.Createdon
    FROM Enumerators T1
        JOIN Households T2 ON T2.EnumeratorId = t1.Id
    GROUP BY T1.IdNumber,T1.FirstName,T1.MiddleName,T1.LastName,T1.CreatedOn
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    VIEW [dbo].[HouseholdIncomeView]
AS
    SELECT t1.Householdid, STRING_AGG(t2.description, ',') AS IncomeSources
    FROM HouseholdIncomes t1
        JOIN SystemCodeDetails t2 ON t2.Id = t1.IncomeTypeId
    GROUP BY t1.HouseholdId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdMonthsAwayView]
AS
    SELECT
        T1.Id,
        T1.HouseholdId,
        T2.Description AS MonthAway
    FROM HouseholdMonthsAway T1
        JOIN SystemCodeDetails T2 ON T2.Id = T1.MonthId
    GROUP BY T1.Id,T1.HouseholdId,t2.[Description]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdAssetView]
AS
    SELECT t1.AssetId,
        t1.HouseholdId,
        t2.Description,
        t1.AssetNumber
    FROM HouseholdAssets t1
        JOIN SystemCodeDetails t2 ON t2.Id = t1.AssetId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.household_services_view source

CREATE    VIEW [dbo].[HouseholdServicesView]
AS
    SELECT s0.HouseholdId,
        s1.[Description] AS PrimarySchoolNonQuranic,
        s2.[Description] AS PrimarySchoolQuranic,
        s3.[Description] AS TimeToReachHealthFacility,
        s0.HealthFacilityDistance,
        s4.description AS FreqMobileClinicVisits
    FROM HouseholdServices s0
        LEFT JOIN SystemCodeDetails s1 ON s1.id = s0.PrimarySchoolNearbyId
        LEFT JOIN SystemCodeDetails s2 ON s2.id = s0.QuranicSchoolNearById
        LEFT JOIN SystemCodeDetails s3 ON s3.id = s0.HealthFacilityTravelTimeId
        LEFT JOIN SystemCodeDetails s4 ON s4.id = s0.ClinicFrequencyId;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     VIEW [dbo].[HouseholdMonthsView]
AS
    SELECT
        T1.HouseholdId,
        STRING_AGG(T2.[Description], ',') AS MovementMonths
    FROM HouseholdMonthsAway T1
        JOIN SystemCodeDetails T2 ON T2.Id = T1.MonthId
    GROUP BY T1.HouseholdId,T2.[Description]

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




CREATE     VIEW [dbo].[HouseholdDataView]
AS
    SELECT
        t1.Srn,
        t1.ProgrammeRecipientType,
        t1.ScopeId,
        t2.State,
        t2.Region,
        t2.District,
        t3.name AS Village,
        TRY_CONVERT(DATETIME, t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME, t1.CreatedOn, 103) AS CreatedOn,
        t5.[Description] AS SurveyConsented,
        t1.FirstName AS ApplicantFirstName,
        t1.MiddleName AS ApplicantSecondName,
        t1.LastName AS ApplicantThirdName,
        t1.OtherNames AS ApplicantLastName,
        t1.PhoneNumber,
        t1.OtherPhoneNumber,
        t4.Description AS IsApplicantHead,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.Address,
        t1.MembersCount AS NoOfMembersInHh,
        c2.Description AS HouseType,
        c3.Description AS HouseOwnership,
        c4.Description AS IsIdpHousehold,
        c5.Description AS IsLivingInIdpCamp,
        c25.Description AS HhInHostCommunity,
        c6.Description AS IsHouseholdReturnee,
        c23.Description AS MembersMove,
        c7.Description AS WaterSource,
        c8.Description AS ElectricitySource,
        c9.Description AS EnergySourceId,
        c10.Description AS HasToiletFacility,
        c11.Description AS HousingToiletType,
        c12.Description AS HousingToiletSharedWithOtherHhs,
        c1.toiletfacilitysharedby AS NoHhSharingToilet,
        c13.Description AS RoofMaterial,
        c14.Description AS FloorMaterial,
        i.IncomeSources,
        c1.OtherIncomeSources,
        c16.Description AS HasLandAccess,
        c1.totalplotsarea AS TotalPlotsArea,
        c17.Description AS UnitOfMeasure,
        c18.Description AS LandTenure,
        c19.Description AS HasNonAgriculturalLand,
        c20.Description AS HasRealEstate,
        c1.headonlivestockmonthsaway AS HeadOnLivestockMonthsAway,
        c21.Description AS AnyMemberFish,
        c22.Description AS HouseholdRaiseLivestock,
        v0.assetnumber AS Cattle,
        v1.assetnumber AS GoatsSheep,
        v2.assetnumber AS Chicken,
        v3.assetnumber AS Horses,
        v4.assetnumber AS Camels,
        v6.assetnumber AS Donkeys,
        v6.assetnumber AS AirConditioner,
        v7.assetnumber AS Refrigerator,
        v8.assetnumber AS WashingMachine,
        v9.assetnumber AS CharcoalStove,
        v10.assetnumber AS ElectricStove,
        v11.assetnumber AS GasStove,
        v12.assetnumber AS Television,
        v13.assetnumber AS ComputerEquipment,
        v14.assetnumber AS SatelliteDish,
        v15.assetnumber AS Generator,
        v16.assetnumber AS SolarPanel,
        v17.assetnumber AS Car,
        v18.assetnumber AS Motorcycle,
        v19.assetnumber AS Truck,
        v20.assetnumber AS MiniBus,
        v21.assetnumber AS Tractor,
        v22.assetnumber AS BoatMotorized,
        v23.assetnumber AS BoatNonMotorized,
        s0.primaryschoolnonquranic AS PrimarySchoolNonQuranic,
        s0.primaryschoolquranic AS PrimarySchoolQuranic,
        s0.timetoreachhealthfacility AS TimeToReachHealthFacility,
        s0.healthfacilitydistance AS HealthFacilityDistance,
        s0.freqmobileclinicvisits AS FreqMobileClinicVisits,
        t1.id AS Household,
        t1.welfarescore AS WelfareScore,
        t1.refid AS ParentKey,
        t1.crfversion AS CrfVersion,
        c24.[Description] As UniqueIDType,
        t1.OtherIdentityType As OtherIDType,
        t1.IdentityNumber As IdentityNumber,
        c26.[Description] As IsApplicantHHMember,
        t1.ApplicantRelationship,
        c27.[Description] As PhoneOwnership,
        c28.[Description] As HasAlternatePhone,
        t1.OtherPhoneNumber As AlternatePhoneNumber,
        c29.[Description] As AlternatePhoneOwnership,
        c30.[Description] As ResideInCommunity,
        c31.[Description] As CommunityResidenceDuration,
        c33.[state] As OriginState,
        c33.District As OriginDistrict,
        c34.[Description] As IdpCamp,
        c35.[Description] As ReturneeFrom,
        c36.[Description] As ReturneeState,
        c37.[Description] As ReturneeDistrict,
        c38.[Description] As ReturneeCountry,
        c1.OtherReturneeCountry,
        c39.[Description] As IsRefugee,
        c40.[Description] As RefugeeCountry,
        c1.OtherRefugeeCountry,
        c1.HouseTypeOther,
        c1.WaterSourceOther,
        c41.[Description] As WaterSourceTimeTaken,
        c1.ElectricitySourceOther,
        c1.EnergySourceOther,
        c1.ToiletOther,
        c1.NumberOfRooms,
        c1.RoofOther AS RoofMaterialOther,
        c1.FloorOther AS FloorMaterialOther,
        m.MovementMonths,
        c42.[Description] As MainIncomeSource
    FROM Households t1
        INNER JOIN GeoView t2 ON t2.DistrictId = t1.DistrictId
        INNER JOIN Communities t3 ON t3.id = t1.CommunityId
        INNER JOIN SystemCodeDetails t4 ON t4.id = t1.isapplicantheadid
        INNER JOIN SystemCodeDetails t5 ON t5.id = t1.surveyconsentedid
        INNER JOIN HouseholdCharacteristics c1 ON c1.HouseholdId = t1.id
        LEFT JOIN SystemCodeDetails c2 ON c2.id = c1.housetypeid
        INNER JOIN SystemCodeDetails c3 ON c3.id = c1.houseownershipid
        INNER JOIN SystemCodeDetails c4 ON c4.id = c1.IsIdpHouseholdId
        LEFT JOIN SystemCodeDetails c5 ON c5.id = c1.islivinginidpcampid
        LEFT JOIN SystemCodeDetails c25 ON c25.id = c1.isnonidplivingaroundcampid
        LEFT JOIN SystemCodeDetails c6 ON c6.id = c1.ishouseholdreturneeid
        INNER JOIN SystemCodeDetails c23 ON c23.id = c1.IsNomadHouseholdId
        LEFT JOIN SystemCodeDetails c7 ON c7.id = c1.watersourceid
        LEFT JOIN SystemCodeDetails c8 ON c8.id = c1.electricitysourceid
        LEFT JOIN SystemCodeDetails c9 ON c9.id = c1.energysourceid
        INNER JOIN SystemCodeDetails c10 ON c10.id = c1.hastoiletfacilityid
        LEFT JOIN SystemCodeDetails c11 ON c11.id = c1.toiletid
        LEFT JOIN SystemCodeDetails c12 ON c12.id = c1.istoiletfacilitysharedotherid
        LEFT JOIN SystemCodeDetailView c13 ON c13.id = c1.roofmaterialid
        LEFT JOIN SystemCodeDetailView c14 ON c14.id = c1.floormaterialid
        INNER JOIN SystemCodeDetails c16 ON c16.id = c1.haslandaccessid
        LEFT JOIN SystemCodeDetails c17 ON c17.id = c1.unitofmeasureid
        LEFT JOIN SystemCodeDetails c18 ON c18.id = c1.landownershipid
        INNER JOIN SystemCodeDetails c19 ON c19.id = c1.hasnonagriculturallandid
        INNER JOIN SystemCodeDetails c20 ON c20.id = c1.hasrealestateid
        INNER JOIN SystemCodeDetails c21 ON c21.id = c1.anymemberfishid
        INNER JOIN SystemCodeDetails c22 ON c22.id = c1.householdraiselivestockid
        LEFT JOIN SystemCodeDetails c24 ON c24.id = t1.IdentityTypeId
        LEFT JOIN SystemCodeDetails c26 ON c26.id = t1.IsApplicantHHMemberId
        LEFT JOIN SystemCodeDetails c27 ON c27.id = t1.PhoneOwnershipId
        LEFT JOIN SystemCodeDetails c28 ON c28.id = t1.HasAlternatePhoneId
        LEFT JOIN SystemCodeDetails c29 ON c29.id = t1.AlternatePhoneOwnershipId
        LEFT JOIN SystemCodeDetails c30 ON c30.id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails c31 ON c31.id = t1.CommunityResidenceDurationId
        LEFT JOIN SystemCodeDetails c34 ON c34.id = c1.IdpCampId
        LEFT JOIN SystemCodeDetails c35 ON c35.id = c1.ReturneeFromId
        LEFT JOIN SystemCodeDetails c36 ON c36.id = c1.ReturneeStateId
        LEFT JOIN SystemCodeDetails c37 ON c37.id = c1.ReturneeDistrictId
        LEFT JOIN SystemCodeDetails c38 ON c38.id = c1.ReturneeCountryId
        LEFT JOIN SystemCodeDetails c39 ON c39.id = c1.IsRefugeeId
        LEFT JOIN SystemCodeDetails c40 ON c40.id = c1.RefugeeCountryId
        LEFT JOIN SystemCodeDetails c41 ON c41.id = c1.WaterSourceTimeId
        LEFT JOIN SystemCodeDetails c42 ON c42.id = c1.MainIncomeSourceId
        LEFT JOIN GEOVIEW c33 ON c33.DistrictId = c1.OriginDistrictId
        LEFT JOIN HouseholdAssetView v0 ON (v0.HouseholdId = t1.id) AND (v0.Description = 'Cattle')
        LEFT JOIN HouseholdAssetView v1 ON (v1.HouseholdId = t1.id) AND (v1.Description = 'Goats or sheep')
        LEFT JOIN HouseholdAssetView v2 ON (v2.HouseholdId = t1.id) AND (v2.Description = 'Chickens')
        LEFT JOIN HouseholdAssetView v3 ON (v3.HouseholdId = t1.id) AND (v3.Description = 'Horses')
        LEFT JOIN HouseholdAssetView v4 ON (v4.HouseholdId = t1.id) AND (v4.Description = 'Camels')
        LEFT JOIN HouseholdAssetView v5 ON (v5.HouseholdId = t1.id) AND (v5.Description = 'Donkeys')
        LEFT JOIN HouseholdAssetView v6 ON (v6.HouseholdId = t1.id) AND (v6.Description = 'Air conditioner')
        LEFT JOIN HouseholdAssetView v7 ON (v7.HouseholdId = t1.id) AND (v7.Description = 'Refrigerator')
        LEFT JOIN HouseholdAssetView v8 ON (v8.HouseholdId = t1.id) AND (v8.Description = 'Washing machine')
        LEFT JOIN HouseholdAssetView v9 ON (v9.HouseholdId = t1.id) AND (v9.Description = 'Charcoal stove')
        LEFT JOIN HouseholdAssetView v10 ON (v10.HouseholdId = t1.id) AND (v10.Description = 'Electric stove or hot plate')
        LEFT JOIN HouseholdAssetView v11 ON (v11.HouseholdId = t1.id) AND (v11.Description = 'Gas stove')
        LEFT JOIN HouseholdAssetView v12 ON (v12.HouseholdId = t1.id) AND (v12.Description = 'TV')
        LEFT JOIN HouseholdAssetView v13 ON (v13.HouseholdId = t1.id) AND (v13.Description = 'Computer equipment and accessories')
        LEFT JOIN HouseholdAssetView v14 ON (v14.HouseholdId = t1.id) AND (v14.Description = 'Satellite dish')
        LEFT JOIN HouseholdAssetView v15 ON (v15.HouseholdId = t1.id) AND (v15.Description = 'Generator')
        LEFT JOIN HouseholdAssetView v16 ON (v16.HouseholdId = t1.id) AND (v16.Description = 'Solar panel')
        LEFT JOIN HouseholdAssetView v17 ON (v17.HouseholdId = t1.id) AND (v17.Description = 'Car')
        LEFT JOIN HouseholdAssetView v18 ON (v18.HouseholdId = t1.id) AND (v18.Description = 'Motorcycle or scooter')
        LEFT JOIN HouseholdAssetView v19 ON (v19.HouseholdId = t1.id) AND (v19.Description = 'Truck')
        LEFT JOIN HouseholdAssetView v20 ON (v20.HouseholdId = t1.id) AND (v20.Description = 'Mini-bus')
        LEFT JOIN HouseholdAssetView v21 ON (v21.HouseholdId = t1.id) AND (v21.Description = 'Tractor, other motorized agricultural equipment')
        LEFT JOIN HouseholdAssetView v22 ON (v22.HouseholdId = t1.id) AND (v22.Description = 'Boat with a motor')
        LEFT JOIN HouseholdAssetView v23 ON (v23.HouseholdId = t1.id) AND (v23.Description = 'Non-motorized boat')
        LEFT JOIN HouseholdServicesView s0 ON (s0.HouseholdId = t1.id)
        LEFT JOIN HouseholdIncomeView i ON (i.HouseholdId = t1.Id)
        LEFT JOIN HouseholdMonthsView m ON (m.HouseholdId = t1.Id);
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[ValidCrfHouseholdMembersView]
AS
    WITH
        ValidHouseholds
        AS
        (
            SELECT t1.ParentKey
            FROM CrfHouseholds t1
                LEFT JOIN DataValidationExceptions t2 ON t2.CrfHouseholdId = t1.id
            WHERE t2.CrfHouseholdId IS NULL
        )
    SELECT t2.*
    FROM CrfHouseholdMembers t2
        INNER JOIN ValidHouseholds ON ValidHouseholds.ParentKey = t2.ParentKey
        LEFT JOIN DataValidationExceptions t3 ON t3.CRFHouseholdMemberId = t2.Id
    WHERE t3.CrfHouseholdId IS NULL
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[ValidCrfHouseholdsView]
AS
    WITH
        x
        AS
        (
            SELECT t2.ParentKey
            FROM DataValidationExceptions t1
                INNER JOIN CrfHouseholdMembers t2 ON t2.id = t1.CrfHouseholdMemberId
            WHERE t1.CrfHouseholdMemberId IS NOT NULL
        )
    SELECT t1.*
    FROM CrfHouseholds t1
        LEFT JOIN DataValidationExceptions t2 ON t2.CrfHouseholdId = t1.id
        LEFT JOIN x ON x.ParentKey = t1.ParentKey
    WHERE t2.CrfHouseholdId IS NULL AND x.ParentKey IS NULL
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.enumerator_stats_view source

CREATE    VIEW [dbo].[EnumeratorStatsView]
AS
    SELECT
        COUNT(t2.Id) AS Count,
        t1.Username,
        t1.FirstName,
        t1.MiddleName,
        t1.LastName,
        CONCAT(t1.FirstName, ' ', t1.MiddleName, ' ', t1.LastName) AS FullName,
        FORMAT(t2.CreatedOn, 'dd/MM/yy') AS CreatedOn,
        SUM(t2.FailedCount) AS Failed,
        t2.RegistrationTimeSpan AS TimeSpan,
        t2.DistrictId,
        t2.RegistrationCentreId,
        t2.RegistrationPeriodId,
        t5.SupervisorId
    FROM
        Enumerators t1
        JOIN Households t2 ON t2.EnumeratorId = t1.id
        JOIN RegistrationCentres t5 ON t5.id = t2.RegistrationCentreId
        JOIN RegistrationPeriods t4 ON t4.id = t2.RegistrationPeriodId
        JOIN Enumerators t3 ON t3.id = t5.SupervisorId
        JOIN RegistrationPeriodCentres t6 ON t6.CentreId = t2.RegistrationCentreId AND t6.PeriodId = t2.RegistrationPeriodId
    WHERE
    t2.TypeId = 1
    GROUP BY
    t1.Username,
    t1.FirstName,
    t1.MiddleName,
    t1.LastName,
    FORMAT(t2.CreatedOn, 'dd/MM/yy'),
    t2.RegistrationTimeSpan,
    t2.DistrictId,
    t2.RegistrationCentreId,
    t2.RegistrationPeriodId,
    t5.SupervisorId;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdsView]
AS
    SELECT t1.Id AS HouseholdId,
        t6.Name AS RegistrationCentre,
        T7.Name AS RegistrationPeriod,
        T8.Code AS IdentityType,
        T1.OtherIdentityType,
        T1.IdentityNumber,
        t2.State,
        t2.Region,
        t2.District,
        t3.Name AS Village,
        TRY_CONVERT(DATETIME,t1.SurveyDate, 103) AS SurveyDate,
        TRY_CONVERT(DATETIME,t1.CreatedOn, 103) AS CreatedOn,
        CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) as ApplicantFullName,
        T1.MotherFirstName,
        T1.MotherMiddleName,
        T1.MotherLastName,
        T1.MotherOtherNames,
        t1.PhoneNumber,
        T9.Code AS PhoneOwnership,
        t4.Code AS IsApplicantHead,
        t1.GpsLongitude,
        t1.GpsLatitude,
        t1.GpsAltitude,
        t1.Address,
        t1.MembersCount AS NoOfMembers,
        t1.WelfareScore,
        t1.refid AS ParentKey,
        t1.CRFVersion,
        T10.CODE AS SurveyConsented,
        T1.SurveyLocation,
        T11.[Description] AS Status,
        T12.Code AS RejectionReason,
        T1.OtherRejectionReason,
        T1.ApprovalNotes,
        T1.EnumeratorComments,
        T1.ApprovedOn AS ApprovalDate,
        T1.SupervisorComments,
        t13.FirstName AS EnumeratorFirstName,
        t13.MiddleName AS EnumeratorSecondName,
        t13.LastName AS EnumeratorThirdname,
        T1.RegistrationTimeSpan,
        t14.[Description] AS HasAlternatePhone,
        T15.[Description] AS AlternatePhoneOwnership,
        T1.OtherPhoneNumber,
        T16.Code AS ResideInCommunity,
        T17.Code AS CommunityResidenceDuration,
        T18.District AS OriginDistrict,
        t18.STATE AS OriginState,
        t20.[Description] as IDPName,
        t21.[Description] as ReturneeFrom,
        t22.STATE as ReturneeState,
        t22.District as ReturneeDistrict,
        t23.[Description] AS  ReturneeCountry,
        T19.OtherReturneeCountry,
        t24.[Description] AS IsRefugee,
        T25.[Description] AS RefugeeCountry,
        t19.OtherRefugeeCountry,
        T1.AppBuild,
        T1.AppVersion,
        T1.SupervisedOn
    FROM Households t1
        INNER JOIN HouseholdCharacteristics t19 ON t1.Id = t19.HouseholdId
        INNER JOIN GeoView t2 ON t2.DistrictId = t1.DistrictId
        INNER JOIN Communities t3 ON t3.id = t1.CommunityId
        INNER JOIN SystemCodeDetails t4 ON t4.id = t1.isapplicantheadid
        INNER JOIN SystemCodeDetails t5 ON t5.id = t1.surveyconsentedid
        INNER JOIN RegistrationCentres t6 ON t6.id = t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id = t1.RegistrationPeriodId
        INNER JOIN SystemCodeDetails T8 ON T8.id = t1.IdentityTypeId
        INNER JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.id
        INNER JOIN SystemCodeDetails T10 ON T10.id = T1.SurveyConsentedId
        INNER JOIN SystemCodeDetails T11 ON T11.id = T1.StatusId
        LEFT JOIN SystemCodeDetails T12 ON T12.id = T1.RejectionReasonId
        INNER JOIN Enumerators t13 ON t13.id = t1.EnumeratorId
        INNER JOIN SystemCodeDetails T14 on T14.id = t1.HasAlternatePhoneId
        INNER join SystemCodeDetails T15 on T15.id = t1.AlternatePhoneOwnershipId
        INNER JOIN SystemCodeDetails T16 ON T16.id = t1.ResideInCommunityId
        LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
        LEFT JOIN GeoView t18 ON t18.DistrictId = t19.OriginDistrictId
        LEFT JOIN SystemCodeDetails t20 ON t20.Id = t19.IdpCampId
        LEFT JOIN SystemCodeDetails t21 ON t21.Id = t19.ReturneeFromId
        LEFT JOIN GeoView t22 ON t22.DistrictId = t19.ReturneeDistrictId
        LEFT JOIN SystemCodeDetails t23 ON t23.Id = t19.ReturneeCountryId
        LEFT JOIN SystemCodeDetails T24 ON T24.Id = t19.IsRefugeeId
        LEFT JOIN SystemCodeDetails T25 ON T25.Id = t19.RefugeeCountryId 

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[DataRequestDetailsView]
AS


    SELECT T1.DataField, T1.DataOperator, T1.DataRequestId, T1.DataValueOne, T1.DataValueTwo
    FROM DataRequestDetails T1
        INNER JOIN DataRequests T2 ON T1.DataRequestID = T2.id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    VIEW [dbo].[HouseholdMemberAgriculturalActivityView]
AS
    SELECT
        T1.HouseholdMemberId,
        STRING_AGG(T2.[Description], ',') AS AgriculturalActivity
    FROM MemberAgricultureActivities T1
        JOIN SystemCodeDetails T2 ON T2.Id = T1.AgricultureActivityId
    GROUP BY T1.HouseholdMemberId,T2.[Description]

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




CREATE    VIEW [dbo].[HouseholdMembersDataView]
AS
    SELECT t1.SerialNumber,
        t30.[Description] as IdentityType,
        t1.IdentityNumber AS NationalIdNo,
        t1.OtherIdentityNumber AS OtherIDTypeOther ,
        t1.OtherIdentityType AS OtherIDType,
        t1.FirstName,
        t1.MiddleName,
        t1.LastName,
        t1.OtherNames,
        t2.Description AS Sex,
        t1.DateOfBirth AS DateOfBirth,
        t3.Description AS PregnantLactating,
        t4.Description AS Relationship,
        t5.Description AS MotherResidesInHH,
        t1.MotherFirstName,
        t1.MotherMiddleName,
        t1.MotherLastName,
        t1.MotherOtherNames,
        t1.MotherSerialNumber,
        t6.Description AS FatherResidesInHH,
        t1.FatherSerialNumber,
        t7.Description AS MaritalStatus,
        t8.Description AS CanRead,
        t9.Description AS CanWrite,
        t10.Description AS AttendingSchool,
        t11.Description AS CurrentSchoolLevel,
        t12.Description AS HasAttendedSchool,
        t13.Description AS HighestSchoolLevel,
        t14.Description AS HasDisability,
        t15.Description AS HasChronicIllness,
        t16.Description AS HasHealthInsurance,
        t17.Description AS IsMalnutritioned,
        t18.Description AS HasReceivedTreatment,
        t19.Description AS HasReceivedVaccine,
        t20.Description AS HasReceivedPrenatalCare,
        t21.Description AS WorkedLast7days,
        t22.Description AS MainActivityLast7days,
        t23.Description AS SectorLast7days,
        t1.SectorOther as SectorLast7daysOther,
        t24.description AS WillingToWork,
        t25.Description AS KnowsDateOfBirth,
        t1.AgeInYears,
        T1.AgeInMonths,
        T26.[Description] AS MonthOfBirth,
        T1.RelationshipOther,
        T27.[Description] AS IsPregnant,
        t28.[Description] AS IsLactating,
        t29.AgriculturalActivity,
        t1.HouseholdId,
        t1.Id,
        x2.State,
        x2.Region,
        x2.District,
        x3.Name AS Village
    FROM HouseholdMembers T1
        JOIN households x ON x.id = t1.HouseholdId
        JOIN GEOVIEW x2 ON x2.DistrictId = x.DistrictId
        JOIN communities x3 ON x3.id = x.CommunityId
        JOIN SystemCodeDetailView t2 ON t2.id = t1.SexId
        LEFT JOIN SystemCodeDetailView t3 ON t3.Id = t1.IsPregnantId
        LEFT JOIN SystemCodeDetailView t4 ON t4.id = t1.RelationshipId
        LEFT JOIN SystemCodeDetailView t5 ON t5.id = t1.IsMotherResidentId
        LEFT JOIN SystemCodeDetailView t6 ON t6.id = t1.IsFatherResidentId
        LEFT JOIN SystemCodeDetailView t7 ON t7.id = t1.MaritalStatusId
        LEFT JOIN SystemCodeDetailView t8 ON t8.id = t1.MemberCanReadId
        LEFT JOIN SystemCodeDetailView t9 ON t9.id = t1.MemberCanWriteId
        LEFT JOIN SystemCodeDetailView t10 ON t10.id = t1.IsAttendingSchoolId
        LEFT JOIN SystemCodeDetailView t11 ON t11.id = t1.CurrentSchoolLevelId
        LEFT JOIN SystemCodeDetailView t12 ON t12.id = t1.HasAttendedSchoolId
        LEFT JOIN SystemCodeDetailView t13 ON t13.id = t1.HighestSchoolLevelId
        LEFT JOIN SystemCodeDetailView t14 ON t14.id = t1.HasDisabilityId
        LEFT JOIN SystemCodeDetailView t15 ON t15.id = t1.HasChronicIllnessId
        LEFT JOIN SystemCodeDetailView t16 ON t16.id = t1.HasHealthInsuranceId
        LEFT JOIN SystemCodeDetailView t17 ON t17.id = t1.IsMalnutritionedId
        LEFT JOIN SystemCodeDetailView t18 ON t18.id = t1.HasReceivedTreatmentId
        LEFT JOIN SystemCodeDetailView t19 ON t19.id = t1.HasReceivedVaccineId
        LEFT JOIN SystemCodeDetailView t20 ON t20.id = t1.HasReceivedPreNatalCareId
        LEFT JOIN SystemCodeDetailView t21 ON t21.id = t1.HasWorkedInMonthId
        LEFT JOIN SystemCodeDetailView t22 ON t22.id = t1.MonthMainActivityId
        LEFT JOIN SystemCodeDetailView t23 ON t23.id = t1.SectorId
        LEFT JOIN SystemCodeDetailView t24 ON t24.id = t1.IsJobSearchingId
        LEFT JOIN SystemCodeDetailView t25 ON t25.id = t1.KnowsDOBId
        LEFT JOIN SystemCodeDetailView t26 ON t26.id = t1.MonthOfBirthId
        LEFT JOIN SystemCodeDetailView t27 ON t27.id = t1.IsPregnantId
        LEFT JOIN SystemCodeDetailView t28 ON t28.id = t1.IsLactatingId
        LEFT JOIN SystemCodeDetailView t30 ON t30.id = t1.IdentityTypeId
        LEFT JOIN HouseholdMemberAgriculturalActivityView t29 ON t29.HouseholdMemberId = t1.Id;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.national_stats_view source

CREATE    VIEW [dbo].[NationalStatsView]
AS
    SELECT count(*) AS Registered,
        t2.CreatedOn AS [Date],
        sum(t2.FailedCount) AS Failed,
        sum(t6.Target) AS Estimated,
        t7.State AS Name
    FROM Enumerators t1
        JOIN Households t2 ON t2.EnumeratorId = t1.id
        JOIN RegistrationPeriods t4 ON t4.id = t2.RegistrationPeriodId
        JOIN RegistrationCentres t5 ON t5.id = t2.RegistrationCentreId
        JOIN Enumerators t3 ON t3.id = t5.SupervisorId
        JOIN RegistrationPeriodCentres t6 ON t6.CentreId = t2.RegistrationCentreId AND t6.PeriodId = t2.RegistrationPeriodId
        JOIN GeoView t7 ON t7.DistrictId = t5.DistrictId
    WHERE t2.TypeId = 1
    GROUP BY t2.CreatedOn, t7.State
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.registration_period_centres_view source

CREATE    VIEW [dbo].[RegistrationPeriodCentresView]
AS
    SELECT t1.code,
        t1.name,
        t2.id AS PeriodId,
        concat(t3.FirstName, ' ', t3.MiddleName, ' ', t3.LastName) AS Supervisor,
        g.state,
        g.region,
        g.district,
        t1.id AS CentreId,
        g.StateId,
        g.RegionId,
        g.DistrictId
    FROM RegistrationCentres t1
        JOIN GeoView g ON g.DistrictId = t1.DistrictId
        LEFT JOIN RegistrationPeriodCentres t2 ON t2.CentreId = t1.id
        LEFT JOIN enumerators t3 ON t3.id = t1.SupervisorId
    WHERE t1.IsActive = 1;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     VIEW [dbo].[HouseholdExitsView]
AS
    SELECT T1.Id, T1.HouseholdId, T9.Srn, T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName,
        T1.BenePhoneNumber, T1.BeneficiaryNo, T1.GeographicalLocation, T1.RegistrationDate,
        T3.[Description] AS ProgrammeName, T2.[Description] AS ExitReason, T1.EnrolmentDate,
        T1.DateofBirth, T1.CreatedOn, CONCAT(T1.FirstName,' ',T1.MiddleName,' ',T1.LastName) AS CreatedBy,
        T5.[Description] AS Gender
    FROM HouseholdEnrolments T1
        INNER JOIN Households T9 ON T1.HouseholdId = T9.Id
        LEFT JOIN SystemCodeDetailView T2 ON T1.ExitReasonId = T2.Id
        INNER JOIN SystemCodeDetailView T3 ON T1.ProgrammeId = T3.Id
        INNER JOIN AspNetUsers T4 ON T1.CreatedById = T4.Id
        INNER JOIN SystemCodeDetailView T5 ON T1.GenderId = T5.Id
        INNER JOIN SystemCodeDetailView T6 ON T1.EnrolmentStatusId = T6.Id
        INNER JOIN SystemCodeDetailView T7 ON T1.IsHouseholdHead = T7.Id
        INNER JOIN SystemCodeDetailView T8 ON T1.IsPersonwDisability = T8.Id
    WHERE T1.ExitReasonId IS NOT NULL

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HouseholdsTemplatesTemp]
(
    [HouseholdMemberId] [int] NOT NULL,
    [HouseholdId] [int] NOT NULL,
    [WelfareScore] [float] NULL,
    [Id] [int] IDENTITY(1,1) NOT NULL
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_AspNetRoles_AccessLevelId] ON [dbo].[AspNetRoles]
(
	[AccessLevelId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] ON [dbo].[AspNetRoles]
(
	[NormalizedName] ASC
)
WHERE ([NormalizedName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [EmailIndex] ON [dbo].[AspNetUsers]
(
	[NormalizedEmail] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUsers_ApprovedById] ON [dbo].[AspNetUsers]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUsers_DistrictId] ON [dbo].[AspNetUsers]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AspNetUsers_RoleId] ON [dbo].[AspNetUsers]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [dbo].[AspNetUsers]
(
	[NormalizedUserName] ASC
)
WHERE ([NormalizedUserName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_AuditTrail_UserId] ON [dbo].[AuditTrail]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeDocuments_CategoryId] ON [dbo].[ChangeDocuments]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeDocuments_ChangeId] ON [dbo].[ChangeDocuments]
(
	[ChangeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ChangeDocuments_CreatedById] ON [dbo].[ChangeDocuments]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeHistory_ChangeId] ON [dbo].[ChangeHistory]
(
	[ChangeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeHistory_CommunityId] ON [dbo].[ChangeHistory]
(
	[CommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ChangeHistory_CreatedById] ON [dbo].[ChangeHistory]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeHistory_IdentityTypeId] ON [dbo].[ChangeHistory]
(
	[IdentityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ChangeNotes_ChangeId] ON [dbo].[ChangeNotes]
(
	[ChangeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ChangeNotes_CreatedById] ON [dbo].[ChangeNotes]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ApprovedById] ON [dbo].[Changes]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ChangeTypeId] ON [dbo].[Changes]
(
	[ChangeTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_CommunityId] ON [dbo].[Changes]
(
	[CommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Changes_CreatedById] ON [dbo].[Changes]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_DeceasedMemberId] ON [dbo].[Changes]
(
	[DeceasedMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_HouseholdId] ON [dbo].[Changes]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_HouseholdMemberId] ON [dbo].[Changes]
(
	[HouseholdMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_IdentityTypeId] ON [dbo].[Changes]
(
	[IdentityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ModifiedById] ON [dbo].[Changes]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ReportedBySexId] ON [dbo].[Changes]
(
	[ReportedBySexId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ReportedByTypeId] ON [dbo].[Changes]
(
	[ReportedByTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_ReporterDistrictId] ON [dbo].[Changes]
(
	[ReporterDistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_StatusId] ON [dbo].[Changes]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_UpdatedCommunityId] ON [dbo].[Changes]
(
	[UpdatedCommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Changes_UpdatedMemberId] ON [dbo].[Changes]
(
	[UpdatedMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Communities_CreatedById] ON [dbo].[Communities]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Communities_DesignationId] ON [dbo].[Communities]
(
	[DesignationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Communities_DistrictId] ON [dbo].[Communities]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Communities_ModifiedById] ON [dbo].[Communities]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationListDetails_ActionedById] ON [dbo].[CommunityValidationListDetails]
(
	[ActionedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationListDetails_CommunityValidationListId] ON [dbo].[CommunityValidationListDetails]
(
	[CommunityValidationListId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationListDetails_HouseholdId] ON [dbo].[CommunityValidationListDetails]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationListDetails_ReasonId] ON [dbo].[CommunityValidationListDetails]
(
	[ReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationListDetails_StatusId] ON [dbo].[CommunityValidationListDetails]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationLists_ApprovedById] ON [dbo].[CommunityValidationLists]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationLists_CommunityId] ON [dbo].[CommunityValidationLists]
(
	[CommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationLists_CommunityValidationId] ON [dbo].[CommunityValidationLists]
(
	[CommunityValidationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidationLists_StatusId] ON [dbo].[CommunityValidationLists]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_ApprovedById] ON [dbo].[CommunityValidations]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_CommunityId] ON [dbo].[CommunityValidations]
(
	[CommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_CreatedById] ON [dbo].[CommunityValidations]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_DistrictId] ON [dbo].[CommunityValidations]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_RegionId] ON [dbo].[CommunityValidations]
(
	[RegionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_StateId] ON [dbo].[CommunityValidations]
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CommunityValidations_StatusId] ON [dbo].[CommunityValidations]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_County_CreatedById] ON [dbo].[County]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_County_ModifiedById] ON [dbo].[County]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_County_StateId] ON [dbo].[County]
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CrfHouseholdMembers_ImportId] ON [dbo].[CrfHouseholdMembers]
(
	[ImportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_CrfHouseholds_ImportId] ON [dbo].[CrfHouseholds]
(
	[ImportId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_CauseId] ON [dbo].[DataBreaches]
(
	[CauseId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_ClosedById] ON [dbo].[DataBreaches]
(
	[ClosedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_CreatedById] ON [dbo].[DataBreaches]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_ModifiedById] ON [dbo].[DataBreaches]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_NotificationMethodId] ON [dbo].[DataBreaches]
(
	[NotificationMethodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataBreaches_StatusId] ON [dbo].[DataBreaches]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequestDetails_DataRequestId] ON [dbo].[DataRequestDetails]
(
	[DataRequestId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequestFields_DataRequestId] ON [dbo].[DataRequestFields]
(
	[DataRequestId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequestHouseholds_DataRequestId] ON [dbo].[DataRequestHouseholds]
(
	[DataRequestId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequestHouseholds_DataRequestId_HouseholdId] ON [dbo].[DataRequestHouseholds]
(
	[DataRequestId] ASC
)
INCLUDE([HouseholdId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequestHouseholds_HouseholdId] ON [dbo].[DataRequestHouseholds]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_CreatedById] ON [dbo].[DataRequests]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_CRFFormatTypeId] ON [dbo].[DataRequests]
(
	[CRFFormatTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_DataFormatId] ON [dbo].[DataRequests]
(
	[DataFormatId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_DataTypeId] ON [dbo].[DataRequests]
(
	[DataTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_DataUrgencyId] ON [dbo].[DataRequests]
(
	[DataUrgencyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_ExludePreviousHouseholdsId] ON [dbo].[DataRequests]
(
	[ExludePreviousHouseholdsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_PartnerId] ON [dbo].[DataRequests]
(
	[PartnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_StatusId] ON [dbo].[DataRequests]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataRequests_WelfareScoreExpressionId] ON [dbo].[DataRequests]
(
	[WelfareScoreExpressionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrices_CreatedById] ON [dbo].[DataSharingMatrices]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrices_DataRequestTypeId] ON [dbo].[DataSharingMatrices]
(
	[DataRequestTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrices_ModifiedById] ON [dbo].[DataSharingMatrices]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrices_PartnerTypeId] ON [dbo].[DataSharingMatrices]
(
	[PartnerTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrixDetails_DataRequestFormatId] ON [dbo].[DataSharingMatrixDetails]
(
	[DataRequestFormatId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataSharingMatrixDetails_DataSharingMatrixId] ON [dbo].[DataSharingMatrixDetails]
(
	[DataSharingMatrixId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataValidationExceptions_CrfHouseholdId] ON [dbo].[DataValidationExceptions]
(
	[CrfHouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataValidationExceptions_CrfHouseholdMemberId] ON [dbo].[DataValidationExceptions]
(
	[CrfHouseholdMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataValidationExceptions_CrfHouseholdMemberId_DataValidationRuleId] ON [dbo].[DataValidationExceptions]
(
	[CrfHouseholdMemberId] ASC
)
INCLUDE([DataValidationRuleId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdMemberId] ON [dbo].[DataValidationExceptions]
(
	[DataValidationRuleId] ASC
)
INCLUDE([CrfHouseholdMemberId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Devices_CreatedById] ON [dbo].[Devices]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Devices_ModifiedById] ON [dbo].[Devices]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Devices_TypeId] ON [dbo].[Devices]
(
	[TypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Districts_RegionId] ON [dbo].[Districts]
(
	[RegionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorDevices_CreatedById] ON [dbo].[EnumeratorDevices]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorDevices_DeviceId] ON [dbo].[EnumeratorDevices]
(
	[DeviceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorDevices_EnumeratorId] ON [dbo].[EnumeratorDevices]
(
	[EnumeratorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorDevices_ModifiedById] ON [dbo].[EnumeratorDevices]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorDevices_StatusId] ON [dbo].[EnumeratorDevices]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_AccessTypeId] ON [dbo].[Enumerators]
(
	[AccessTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_ApprovedById] ON [dbo].[Enumerators]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_CreatedById] ON [dbo].[Enumerators]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_ModifiedById] ON [dbo].[Enumerators]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_RegistrationCentreId] ON [dbo].[Enumerators]
(
	[RegistrationCentreId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_RoleId] ON [dbo].[Enumerators]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_SupervisorId] ON [dbo].[Enumerators]
(
	[SupervisorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Enumerators_UserId] ON [dbo].[Enumerators]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_EnumeratorTestData_EnumeratorId] ON [dbo].[EnumeratorTestData]
(
	[EnumeratorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedBackBenefits_BenefitTypeId] ON [dbo].[FeedBackBenefits]
(
	[BenefitTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedBackBenefits_DetailId] ON [dbo].[FeedBackBenefits]
(
	[DetailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdateDetails_DistrictId1] ON [dbo].[FeedbackUpdateDetails]
(
	[DistrictId1] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdateDetails_EnrolmentStatusId] ON [dbo].[FeedbackUpdateDetails]
(
	[EnrolmentStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdateDetails_FeedbackUpdateId] ON [dbo].[FeedbackUpdateDetails]
(
	[FeedbackUpdateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdateDetails_GenderId] ON [dbo].[FeedbackUpdateDetails]
(
	[GenderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdateDetails_ProgrammeId] ON [dbo].[FeedbackUpdateDetails]
(
	[ProgrammeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdates_CreatedById] ON [dbo].[FeedbackUpdates]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdates_ModifiedById] ON [dbo].[FeedbackUpdates]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_FeedbackUpdates_StatusId] ON [dbo].[FeedbackUpdates]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_ActionTypeId] ON [dbo].[GrievanceActions]
(
	[ActionTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_AllocatedToId] ON [dbo].[GrievanceActions]
(
	[AllocatedToId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_CreatedById] ON [dbo].[GrievanceActions]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_DocumentTypeId] ON [dbo].[GrievanceActions]
(
	[DocumentTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_GrievanceId] ON [dbo].[GrievanceActions]
(
	[GrievanceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceActions_GrievanceTaskId] ON [dbo].[GrievanceActions]
(
	[GrievanceTaskId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceCategories_CreatedById] ON [dbo].[GrievanceCategories]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceCategories_ModifiedById] ON [dbo].[GrievanceCategories]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceCategoryTasks_CategoryId] ON [dbo].[GrievanceCategoryTasks]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceCategoryTasks_CreatedById] ON [dbo].[GrievanceCategoryTasks]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceCategoryTasks_ModifiedById] ON [dbo].[GrievanceCategoryTasks]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_ClaimantGenderId] ON [dbo].[GrievanceDetails]
(
	[ClaimantGenderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_ClaimantTypeId] ON [dbo].[GrievanceDetails]
(
	[ClaimantTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_GrievanceId] ON [dbo].[GrievanceDetails]
(
	[GrievanceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_HouseholdId] ON [dbo].[GrievanceDetails]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_HouseholdMemberId] ON [dbo].[GrievanceDetails]
(
	[HouseholdMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_IsAnonymousId] ON [dbo].[GrievanceDetails]
(
	[IsAnonymousId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDetails_IsUsrRegisteredId] ON [dbo].[GrievanceDetails]
(
	[IsUsrRegisteredId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDocuments_CreatedById] ON [dbo].[GrievanceDocuments]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDocuments_DocumentTypeId] ON [dbo].[GrievanceDocuments]
(
	[DocumentTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDocuments_GrievanceActionId] ON [dbo].[GrievanceDocuments]
(
	[GrievanceActionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_GrievanceDocuments_GrievanceId] ON [dbo].[GrievanceDocuments]
(
	[GrievanceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_AdmissibilityId] ON [dbo].[Grievances]
(
	[AdmissibilityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_AllocatedToId] ON [dbo].[Grievances]
(
	[AllocatedToId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ApprovedById] ON [dbo].[Grievances]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ChannelId] ON [dbo].[Grievances]
(
	[ChannelId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ClaimantGenderId] ON [dbo].[Grievances]
(
	[ClaimantGenderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ClaimantTypeId] ON [dbo].[Grievances]
(
	[ClaimantTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ClosedById] ON [dbo].[Grievances]
(
	[ClosedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_CreatedById] ON [dbo].[Grievances]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_DistrictId] ON [dbo].[Grievances]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_DocumentTypeId] ON [dbo].[Grievances]
(
	[DocumentTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_FeedbackOutcomeId] ON [dbo].[Grievances]
(
	[FeedbackOutcomeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_GrievanceCategoryId] ON [dbo].[Grievances]
(
	[GrievanceCategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_GrievanceCommunicationModeId] ON [dbo].[Grievances]
(
	[GrievanceCommunicationModeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_GrievanceStatusId] ON [dbo].[Grievances]
(
	[GrievanceStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_GrievanceTaskId] ON [dbo].[Grievances]
(
	[GrievanceTaskId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_HouseholdId] ON [dbo].[Grievances]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_HouseholdMemberId] ON [dbo].[Grievances]
(
	[HouseholdMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_IsAnonymousId] ON [dbo].[Grievances]
(
	[IsAnonymousId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_IsUsrRegisteredId] ON [dbo].[Grievances]
(
	[IsUsrRegisteredId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ModifiedById] ON [dbo].[Grievances]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ReasonId] ON [dbo].[Grievances]
(
	[ReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_RejectionReasonId] ON [dbo].[Grievances]
(
	[RejectionReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_ResolvedById] ON [dbo].[Grievances]
(
	[ResolvedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_SexId] ON [dbo].[Grievances]
(
	[SexId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_StatusId] ON [dbo].[Grievances]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Grievances_VillageId] ON [dbo].[Grievances]
(
	[VillageId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdAssets_AssetId] ON [dbo].[HouseholdAssets]
(
	[AssetId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdAssets_AssetTypeId_AssetId_AssetNumber] ON [dbo].[HouseholdAssets]
(
	[AssetTypeId] ASC,
	[HouseholdId] ASC
)
INCLUDE([AssetId],[AssetNumber]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdAssets_HouseholdId] ON [dbo].[HouseholdAssets]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_AnyMemberFishId] ON [dbo].[HouseholdCharacteristics]
(
	[AnyMemberFishId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ChangeLivingArrangementId] ON [dbo].[HouseholdCharacteristics]
(
	[ChangeLivingArrangementId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_DrySeasonWaterSourceId] ON [dbo].[HouseholdCharacteristics]
(
	[DrySeasonWaterSourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_DrySeasonWaterSourceTimeId] ON [dbo].[HouseholdCharacteristics]
(
	[DrySeasonWaterSourceTimeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ElectricitySourceId] ON [dbo].[HouseholdCharacteristics]
(
	[ElectricitySourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_EnergySourceId] ON [dbo].[HouseholdCharacteristics]
(
	[EnergySourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_FloorMaterialId] ON [dbo].[HouseholdCharacteristics]
(
	[FloorMaterialId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HasLandAccessId] ON [dbo].[HouseholdCharacteristics]
(
	[HasLandAccessId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HasNonAgriculturalLandId] ON [dbo].[HouseholdCharacteristics]
(
	[HasNonAgriculturalLandId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HasRealEstateId] ON [dbo].[HouseholdCharacteristics]
(
	[HasRealEstateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HasToiletFacilityId] ON [dbo].[HouseholdCharacteristics]
(
	[HasToiletFacilityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HouseHoldRaiseLivestockId] ON [dbo].[HouseholdCharacteristics]
(
	[HouseHoldRaiseLivestockId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HouseOwnershipId] ON [dbo].[HouseholdCharacteristics]
(
	[HouseOwnershipId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_HouseTypeId] ON [dbo].[HouseholdCharacteristics]
(
	[HouseTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IdpCampId] ON [dbo].[HouseholdCharacteristics]
(
	[IdpCampId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsHouseholdReturneeId] ON [dbo].[HouseholdCharacteristics]
(
	[IsHouseholdReturneeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsIdpHouseholdId] ON [dbo].[HouseholdCharacteristics]
(
	[IsIdpHouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsLivingInIdpCampId] ON [dbo].[HouseholdCharacteristics]
(
	[IsLivingInIdpCampId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsNomadHouseholdId] ON [dbo].[HouseholdCharacteristics]
(
	[IsNomadHouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsNonIdpLivingAroundCampId] ON [dbo].[HouseholdCharacteristics]
(
	[IsNonIdpLivingAroundCampId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsRefugeeId] ON [dbo].[HouseholdCharacteristics]
(
	[IsRefugeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_IsToiletFacilitySharedOtherId] ON [dbo].[HouseholdCharacteristics]
(
	[IsToiletFacilitySharedOtherId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_LandOwnershipId] ON [dbo].[HouseholdCharacteristics]
(
	[LandOwnershipId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_LightingSourceId] ON [dbo].[HouseholdCharacteristics]
(
	[LightingSourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_MainIncomeSourceId] ON [dbo].[HouseholdCharacteristics]
(
	[MainIncomeSourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_NonAgriculturalLandUnitOfMeasureId] ON [dbo].[HouseholdCharacteristics]
(
	[NonAgriculturalLandUnitOfMeasureId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_OriginDistrictId] ON [dbo].[HouseholdCharacteristics]
(
	[OriginDistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_OriginStateId] ON [dbo].[HouseholdCharacteristics]
(
	[OriginStateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_RefugeeCountryId] ON [dbo].[HouseholdCharacteristics]
(
	[RefugeeCountryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ReturneeCountryId] ON [dbo].[HouseholdCharacteristics]
(
	[ReturneeCountryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ReturneeDistrictId] ON [dbo].[HouseholdCharacteristics]
(
	[ReturneeDistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ReturneeFromId] ON [dbo].[HouseholdCharacteristics]
(
	[ReturneeFromId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ReturneeStateId] ON [dbo].[HouseholdCharacteristics]
(
	[ReturneeStateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_RoofMaterialId] ON [dbo].[HouseholdCharacteristics]
(
	[RoofMaterialId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_ToiletId] ON [dbo].[HouseholdCharacteristics]
(
	[ToiletId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_UnitOfMeasureId] ON [dbo].[HouseholdCharacteristics]
(
	[UnitOfMeasureId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_WallTypeId] ON [dbo].[HouseholdCharacteristics]
(
	[WallTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_WaterSourceId] ON [dbo].[HouseholdCharacteristics]
(
	[WaterSourceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdCharacteristics_WaterSourceTimeId] ON [dbo].[HouseholdCharacteristics]
(
	[WaterSourceTimeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdDuplicates_DuplicateId] ON [dbo].[HouseholdDuplicates]
(
	[DuplicateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolmentDetails_BenefitTypeId] ON [dbo].[HouseholdEnrolmentDetails]
(
	[BenefitTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolmentDetails_HouseholdEnrolmentId] ON [dbo].[HouseholdEnrolmentDetails]
(
	[HouseholdEnrolmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_CreatedById] ON [dbo].[HouseholdEnrolments]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_DistrictId] ON [dbo].[HouseholdEnrolments]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_EnrolmentStatusId] ON [dbo].[HouseholdEnrolments]
(
	[EnrolmentStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_ExitReasonId] ON [dbo].[HouseholdEnrolments]
(
	[ExitReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_FeedbackUpdateDetailId] ON [dbo].[HouseholdEnrolments]
(
	[FeedbackUpdateDetailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_GenderId] ON [dbo].[HouseholdEnrolments]
(
	[GenderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_HouseholdId] ON [dbo].[HouseholdEnrolments]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_ModifiedById] ON [dbo].[HouseholdEnrolments]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdEnrolments_ProgrammeId] ON [dbo].[HouseholdEnrolments]
(
	[ProgrammeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdIncomes_HouseholdId] ON [dbo].[HouseholdIncomes]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdIncomes_IncomeTypeId] ON [dbo].[HouseholdIncomes]
(
	[IncomeTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_CurrentSchoolLevelId] ON [dbo].[HouseholdMembers]
(
	[CurrentSchoolLevelId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_DisabilityTypeId] ON [dbo].[HouseholdMembers]
(
	[DisabilityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_FatherId] ON [dbo].[HouseholdMembers]
(
	[FatherId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasAttendedSchoolId] ON [dbo].[HouseholdMembers]
(
	[HasAttendedSchoolId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasChronicIllnessId] ON [dbo].[HouseholdMembers]
(
	[HasChronicIllnessId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasDisabilityId] ON [dbo].[HouseholdMembers]
(
	[HasDisabilityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasHealthInsuranceId] ON [dbo].[HouseholdMembers]
(
	[HasHealthInsuranceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasReceivedPreNatalCareId] ON [dbo].[HouseholdMembers]
(
	[HasReceivedPreNatalCareId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasReceivedTreatmentId] ON [dbo].[HouseholdMembers]
(
	[HasReceivedTreatmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasReceivedVaccineId] ON [dbo].[HouseholdMembers]
(
	[HasReceivedVaccineId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HasWorkedInMonthId] ON [dbo].[HouseholdMembers]
(
	[HasWorkedInMonthId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HighestSchoolLevelId] ON [dbo].[HouseholdMembers]
(
	[HighestSchoolLevelId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_HouseholdId] ON [dbo].[HouseholdMembers]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IdentityTypeId] ON [dbo].[HouseholdMembers]
(
	[IdentityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsAttendingSchoolId] ON [dbo].[HouseholdMembers]
(
	[IsAttendingSchoolId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsFatherResidentId] ON [dbo].[HouseholdMembers]
(
	[IsFatherResidentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsJobSearchingId] ON [dbo].[HouseholdMembers]
(
	[IsJobSearchingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsLactatingId] ON [dbo].[HouseholdMembers]
(
	[IsLactatingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsMalnutritionedId] ON [dbo].[HouseholdMembers]
(
	[IsMalnutritionedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsMotherResidentId] ON [dbo].[HouseholdMembers]
(
	[IsMotherResidentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_IsPregnantId] ON [dbo].[HouseholdMembers]
(
	[IsPregnantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_KnowsDOBId] ON [dbo].[HouseholdMembers]
(
	[KnowsDOBId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_KnowsMonthOfBirthId] ON [dbo].[HouseholdMembers]
(
	[KnowsMonthOfBirthId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MaritalStatusId] ON [dbo].[HouseholdMembers]
(
	[MaritalStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MemberCanReadId] ON [dbo].[HouseholdMembers]
(
	[MemberCanReadId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MemberCanWriteId] ON [dbo].[HouseholdMembers]
(
	[MemberCanWriteId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MemberConsentId] ON [dbo].[HouseholdMembers]
(
	[MemberConsentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MemberConsentReasonId] ON [dbo].[HouseholdMembers]
(
	[MemberConsentReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MonthMainActivityId] ON [dbo].[HouseholdMembers]
(
	[MonthMainActivityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MonthOfBirthId] ON [dbo].[HouseholdMembers]
(
	[MonthOfBirthId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_MotherId] ON [dbo].[HouseholdMembers]
(
	[MotherId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_NominatedAsAlternateHHHeadId] ON [dbo].[HouseholdMembers]
(
	[NominatedAsAlternateHHHeadId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_RelationshipId] ON [dbo].[HouseholdMembers]
(
	[RelationshipId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_SectorId] ON [dbo].[HouseholdMembers]
(
	[SectorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_SexId] ON [dbo].[HouseholdMembers]
(
	[SexId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_StatusId] ON [dbo].[HouseholdMembers]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMembers_WorkedInOwnHouseholdFarmingId] ON [dbo].[HouseholdMembers]
(
	[WorkedInOwnHouseholdFarmingId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMonthsAway_HouseholdId] ON [dbo].[HouseholdMonthsAway]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdMonthsAway_MonthId] ON [dbo].[HouseholdMonthsAway]
(
	[MonthId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_AlternatePhoneOwnershipId] ON [dbo].[Households]
(
	[AlternatePhoneOwnershipId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_ApplicantConsentId] ON [dbo].[Households]
(
	[ApplicantConsentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_ApplicantConsentReasonId] ON [dbo].[Households]
(
	[ApplicantConsentReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Households_ApprovedById] ON [dbo].[Households]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_CommunityId] ON [dbo].[Households]
(
	[CommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_CommunityResidenceDurationId] ON [dbo].[Households]
(
	[CommunityResidenceDurationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Households_CreatedById] ON [dbo].[Households]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_DeviceId] ON [dbo].[Households]
(
	[DeviceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_DistrictId] ON [dbo].[Households]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_DuplicateReasonId] ON [dbo].[Households]
(
	[DuplicateReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_EnumeratorId] ON [dbo].[Households]
(
	[EnumeratorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_HasAlternatePhoneId] ON [dbo].[Households]
(
	[HasAlternatePhoneId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_IdentityTypeId] ON [dbo].[Households]
(
	[IdentityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_IsApplicantHeadId] ON [dbo].[Households]
(
	[IsApplicantHeadId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_IsApplicantHHMemberId] ON [dbo].[Households]
(
	[IsApplicantHHMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_LostChildrenUnder5YearsId] ON [dbo].[Households]
(
	[LostChildrenUnder5YearsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Households_ModifiedById] ON [dbo].[Households]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_PhoneOwnershipId] ON [dbo].[Households]
(
	[PhoneOwnershipId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_RegistrationCentreId] ON [dbo].[Households]
(
	[RegistrationCentreId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_RegistrationPeriodId] ON [dbo].[Households]
(
	[RegistrationPeriodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_RejectionReasonId] ON [dbo].[Households]
(
	[RejectionReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_ResideInCommunityId] ON [dbo].[Households]
(
	[ResideInCommunityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_StatusId_CommunityId] ON [dbo].[Households]
(
	[StatusId] ASC
)
INCLUDE([CommunityId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_SupervisorId] ON [dbo].[Households]
(
	[SupervisorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_SurveyConsentedId] ON [dbo].[Households]
(
	[SurveyConsentedId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_TypeId] ON [dbo].[Households]
(
	[TypeId] ASC
)
INCLUDE([StatusId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_TypeId_RegistrationCentreId_CommunityId_SurveyDate] ON [dbo].[Households]
(
	[TypeId] ASC
)
INCLUDE([RegistrationCentreId],[CommunityId],[SurveyDate],[StatusId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_WelfareScore] ON [dbo].[Households]
(
	[WelfareScore] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Households_WomanDiedDuringBirthId] ON [dbo].[Households]
(
	[WomanDiedDuringBirthId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdServices_ClinicFrequencyId] ON [dbo].[HouseholdServices]
(
	[ClinicFrequencyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdServices_HealthFacilityTravelTimeId] ON [dbo].[HouseholdServices]
(
	[HealthFacilityTravelTimeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_HouseholdServices_HouseholdId] ON [dbo].[HouseholdServices]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdServices_PrimarySchoolNearbyId] ON [dbo].[HouseholdServices]
(
	[PrimarySchoolNearbyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdServices_QuranicSchoolNearById] ON [dbo].[HouseholdServices]
(
	[QuranicSchoolNearById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdSynchronizations_CreatedById] ON [dbo].[HouseholdSynchronizations]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdSynchronizations_RegistrationPeriodId] ON [dbo].[HouseholdSynchronizations]
(
	[RegistrationPeriodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_ApprovedById] ON [dbo].[HouseholdUpdates]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_CreatedById] ON [dbo].[HouseholdUpdates]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_EnumeratorId] ON [dbo].[HouseholdUpdates]
(
	[EnumeratorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_HouseholdId] ON [dbo].[HouseholdUpdates]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_ModifiedById] ON [dbo].[HouseholdUpdates]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_RegistrationCentreId] ON [dbo].[HouseholdUpdates]
(
	[RegistrationCentreId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_RejectionReasonId] ON [dbo].[HouseholdUpdates]
(
	[RejectionReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_StatusId] ON [dbo].[HouseholdUpdates]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HouseholdUpdates_UpdateId] ON [dbo].[HouseholdUpdates]
(
	[UpdateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HWSConstants_CreatedById] ON [dbo].[HWSConstants]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_HWSConstants_ModifiedById] ON [dbo].[HWSConstants]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HWSConstants_PMTParameterId] ON [dbo].[HWSConstants]
(
	[PMTParameterId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HWSScores_HouseholdId] ON [dbo].[HWSScores]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HWSScores_HWSConstantId] ON [dbo].[HWSScores]
(
	[HWSConstantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HWSWeights_CategoryId] ON [dbo].[HWSWeights]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_HWSWeights_HWSConstantId] ON [dbo].[HWSWeights]
(
	[HWSConstantId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_IDPs_CreatedById] ON [dbo].[IDPs]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_IDPs_DistrictId] ON [dbo].[IDPs]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_IDPs_ModifiedById] ON [dbo].[IDPs]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MemberAgricultureActivities_AgricultureActivityId] ON [dbo].[MemberAgricultureActivities]
(
	[AgricultureActivityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MemberFingerPrints_FingerTypeId] ON [dbo].[MemberFingerPrints]
(
	[FingerTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MemberFingerPrints_HandTypeId] ON [dbo].[MemberFingerPrints]
(
	[HandTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MemberFingerPrints_HouseholdMemberId] ON [dbo].[MemberFingerPrints]
(
	[HouseholdMemberId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_PartnerDocuments_CreatedById] ON [dbo].[PartnerDocuments]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerDocuments_DocumentTypeId] ON [dbo].[PartnerDocuments]
(
	[DocumentTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerDocuments_PartnerId] ON [dbo].[PartnerDocuments]
(
	[PartnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_BeneficiaryTypeId] ON [dbo].[PartnerProgrammes]
(
	[BeneficiaryTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_BenefitTypeId] ON [dbo].[PartnerProgrammes]
(
	[BenefitTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_CreatedById] ON [dbo].[PartnerProgrammes]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_ExitReasonId] ON [dbo].[PartnerProgrammes]
(
	[ExitReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_ModifiedById] ON [dbo].[PartnerProgrammes]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_PartnerId] ON [dbo].[PartnerProgrammes]
(
	[PartnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerProgrammes_PaymentFrequencyId] ON [dbo].[PartnerProgrammes]
(
	[PaymentFrequencyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Partners_CreatedById] ON [dbo].[Partners]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Partners_DistrictId] ON [dbo].[Partners]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Partners_ModifiedById] ON [dbo].[Partners]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Partners_PartnerTypeId] ON [dbo].[Partners]
(
	[PartnerTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Partners_RegistrationReasonId] ON [dbo].[Partners]
(
	[RegistrationReasonId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Partners_StatusId] ON [dbo].[Partners]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_PartnerUsers_PartnerId] ON [dbo].[PartnerUsers]
(
	[PartnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Programmes_CreatedById] ON [dbo].[Programmes]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Programmes_ModifiedById] ON [dbo].[Programmes]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Regions_CreatedById] ON [dbo].[Regions]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Regions_ModifiedById] ON [dbo].[Regions]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Regions_StateId] ON [dbo].[Regions]
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationCentres_CreatedById] ON [dbo].[RegistrationCentres]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationCentres_DistrictId] ON [dbo].[RegistrationCentres]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationCentres_ModifiedById] ON [dbo].[RegistrationCentres]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationCentres_StateId] ON [dbo].[RegistrationCentres]
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationCentres_SupervisorId] ON [dbo].[RegistrationCentres]
(
	[SupervisorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationPeriodCentres_CentreId] ON [dbo].[RegistrationPeriodCentres]
(
	[CentreId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationPeriodCentres_PeriodId] ON [dbo].[RegistrationPeriodCentres]
(
	[PeriodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationPeriods_CreatedById] ON [dbo].[RegistrationPeriods]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationPeriods_ModifiedById] ON [dbo].[RegistrationPeriods]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RegistrationPeriods_StatusId] ON [dbo].[RegistrationPeriods]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_RoleProfiles_TaskId] ON [dbo].[RoleProfiles]
(
	[TaskId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeDataImports_ApprovedById] ON [dbo].[ScopeDataImports]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeDataImports_CreatedById] ON [dbo].[ScopeDataImports]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ScopeDataImports_FileTypeId] ON [dbo].[ScopeDataImports]
(
	[FileTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeDataImports_ModifiedById] ON [dbo].[ScopeDataImports]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_ScopeDataImports_StatusId] ON [dbo].[ScopeDataImports]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeHouseholds_ApprovedById] ON [dbo].[ScopeHouseholds]
(
	[ApprovedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeHouseholds_CreatedById] ON [dbo].[ScopeHouseholds]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_ScopeHouseholds_ModifiedById] ON [dbo].[ScopeHouseholds]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_States_CreatedById] ON [dbo].[States]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_States_ModifiedById] ON [dbo].[States]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_SystemCodeDetails_SystemCodeId] ON [dbo].[SystemCodeDetails]
(
	[SystemCodeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_SystemTasks_ParentId] ON [dbo].[SystemTasks]
(
	[ParentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Town_CountyId] ON [dbo].[Town]
(
	[CountyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Town_CreatedById] ON [dbo].[Town]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Town_ModifiedById] ON [dbo].[Town]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_UsrHouseholds_CommunityValidationListId] ON [dbo].[UsrHouseholds]
(
	[CommunityValidationListId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_UsrHouseholds_HouseholdId] ON [dbo].[UsrHouseholds]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisitHouseholds_EnumeratorId] ON [dbo].[VerificationVisitHouseholds]
(
	[EnumeratorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisitHouseholds_HouseholdId] ON [dbo].[VerificationVisitHouseholds]
(
	[HouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisitHouseholds_StatusId] ON [dbo].[VerificationVisitHouseholds]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisitHouseholds_VerificationVisitId] ON [dbo].[VerificationVisitHouseholds]
(
	[VerificationVisitId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisitHouseholds_VerifiedHouseholdId] ON [dbo].[VerificationVisitHouseholds]
(
	[VerifiedHouseholdId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_CreatedById] ON [dbo].[VerificationVisits]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_DistrictId] ON [dbo].[VerificationVisits]
(
	[DistrictId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_RegionId] ON [dbo].[VerificationVisits]
(
	[RegionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_RegistrationPeriodId] ON [dbo].[VerificationVisits]
(
	[RegistrationPeriodId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_StateId] ON [dbo].[VerificationVisits]
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_StatusId] ON [dbo].[VerificationVisits]
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_VerificationVisits_VerificationTypeId] ON [dbo].[VerificationVisits]
(
	[VerificationTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Villages_CreatedById] ON [dbo].[Villages]
(
	[CreatedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX [IX_Villages_ModifiedById] ON [dbo].[Villages]
(
	[ModifiedById] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Villages_TownId] ON [dbo].[Villages]
(
	[TownId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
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
ALTER TABLE [dbo].[HouseholdCharacteristics] ADD  DEFAULT ((0)) FOR [DrySeasonWaterSourceTimeId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] ADD  DEFAULT ((0)) FOR [LightingSourceId]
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
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId] FOREIGN KEY([DrySeasonWaterSourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceId]
GO
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId] FOREIGN KEY([DrySeasonWaterSourceTimeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_DrySeasonWaterSourceTimeId]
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
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LightingSourceId] FOREIGN KEY([LightingSourceId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LightingSourceId]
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
ALTER TABLE [dbo].[HouseholdCharacteristics]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WallTypeId] FOREIGN KEY([WallTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] CHECK CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WallTypeId]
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
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId] FOREIGN KEY([DisabilityTypeId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_DisabilityTypeId]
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
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentId] FOREIGN KEY([MemberConsentId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentId]
GO
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentReasonId] FOREIGN KEY([MemberConsentReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberConsentReasonId]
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
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId] FOREIGN KEY([NominatedAsAlternateHHHeadId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_NominatedAsAlternateHHHeadId]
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
ALTER TABLE [dbo].[HouseholdMembers]  WITH CHECK ADD  CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId] FOREIGN KEY([WorkedInOwnHouseholdFarmingId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[HouseholdMembers] CHECK CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_WorkedInOwnHouseholdFarmingId]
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
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentId] FOREIGN KEY([ApplicantConsentId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentId]
GO
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentReasonId] FOREIGN KEY([ApplicantConsentReasonId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_ApplicantConsentReasonId]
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
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_LostChildrenUnder5YearsId] FOREIGN KEY([LostChildrenUnder5YearsId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_LostChildrenUnder5YearsId]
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
ALTER TABLE [dbo].[Households]  WITH CHECK ADD  CONSTRAINT [FK_Households_SystemCodeDetails_WomanDiedDuringBirthId] FOREIGN KEY([WomanDiedDuringBirthId])
REFERENCES [dbo].[SystemCodeDetails] ([Id])
GO
ALTER TABLE [dbo].[Households] CHECK CONSTRAINT [FK_Households_SystemCodeDetails_WomanDiedDuringBirthId]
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

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE      PROC [dbo].[AddEditBeneEnrolmentSatusUpdate]
    @UserId VARCHAR(50) ,
    @Records INT,
    @BeneficiariesStatusJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @BeneficiaryNo VARCHAR(50)
    DECLARE @ExitReasonCode VARCHAR(50)
    DECLARE @ExitReasonId VARCHAR(50)
    DECLARE @Id INT


    DECLARE @FeedbackResponse TABLE
    (
        HouseholdSrn VARCHAR(50),
        BeneficiaryNo VARCHAR(50),
        [Description] VARCHAR(1000),
        ProgrammeCode VARCHAR(50)
    );

    INSERT INTO @FeedbackResponse
        (HouseholdSrn,BeneficiaryNo,[Description])
    SELECT '', T1.BeneficiaryNo, '' AS [Description]
    FROM OPENJSON(@BeneficiariesStatusJson)  
           WITH (
              BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode') T1



    SET @SysCode='FeedbackUpdatesStatus'
    SET @SysDetailCode='Pending'


    IF (ISNULL(@BeneficiariesStatusJson,'')='')
	 SET @ErrorMsg='Invalid Beneficiairies Update details, Please Provide valid Beneficiairies Update details in the JSON format'

    SELECT @ProgrammeCode = ProgrammeCode, @BeneficiaryNo= BeneficiaryNo, @ExitReasonCode = ExitReasonCode
    FROM OPENJSON(@BeneficiariesStatusJson)  
           WITH (
		       BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
               ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
               ExitReasonCode  VARCHAR(50) '$.ExitReasonCode'
			)



    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Beneficiary Number,provided Beneficiary Number does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT BeneficiaryNo, ProgrammeCode, ExitReasonCode
        FROM OPENJSON(@BeneficiariesStatusJson)  WITH
            (
               BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
               ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
               ExitReasonCode  VARCHAR(50) '$.ExitReasonCode'
            )
           )T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo AND T1.ProgrammeCode = T2.ProgrammeCode
        LEFT JOIN HouseholdEnroments T3 ON T2.BeneficiaryNo = T3.BeneficiaryNo
           WHERE T3.Id IS NULL



    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Exit Reason Code,provided exit reason code does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT BeneficiaryNo, ProgrammeCode, ExitReasonCode
        FROM OPENJSON(@BeneficiariesStatusJson)  WITH
            (
               BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
               ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
               ExitReasonCode  VARCHAR(50) '$.ExitReasonCode'
            )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.ExitReasonCode = T2.Code AND T2.ParentCode ='ExitReasons'
        WHERE T2.Code IS NULL
           )T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo AND T1.ProgrammeCode = T2.ProgrammeCode



    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Programme Name,provided programme name does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.BeneficiaryNo, T1.ProgrammeCode, T1.ExitReasonCode
        FROM OPENJSON(@BeneficiariesStatusJson)  WITH
            (
               BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
               ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
               ExitReasonCode  VARCHAR(50) '$.ExitReasonCode'
            ) T1 LEFT JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
        WHERE T2.Code IS NULL
           )T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo AND T1.ProgrammeCode = T2.ProgrammeCode


    IF EXISTS(SELECT 1
    FROM @FeedbackResponse
    WHERE [Description]<>'')
    BEGIN
        SELECT *
        FROM @FeedbackResponse
        WHERE [Description]<>''
        RETURN
    END


    SELECT @ProgrammeId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Programmes' AND Code = @ProgrammeCode

    SELECT @ExitReasonId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='ExitReasons' AND Code = @ExitReasonCode


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    UPDATE T1 SET T1.ProgrammeId = T3.Id,T1.ExitReasonId = T4.Id
       FROM HouseholdEnrolments T1
        INNER JOIN (SELECT BeneficiaryNo, ProgrammeCode, ExitReasonCode
        FROM OPENJSON(@BeneficiariesStatusJson)  WITH
            (
               BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNumber',
               ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
               ExitReasonCode  VARCHAR(50) '$.ExitReasonCode'
            ))T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo
        INNER JOIN SystemCodeDetailView T3 ON T2.ProgrammeCode = T3.Code AND T3.ParentCode ='Programmes'
        INNER JOIN SystemCodeDetailView T4 ON T2.ExitReasonCode = T4.Code AND T4.ParentCode ='ExitReasons'

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT 1  as FeedbackId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE        PROC [dbo].[AddEditDatarequest]
    @UserId VARCHAR(50) ,
    @DataRequestJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @DataRequectCode VARCHAR(50)
    DECLARE @Id INT

    SET @SysCode='DataRequestStatus'
    SET @SysDetailCode='Pending'

    SELECT @SystemCodeDetailId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode =@SysCode AND Code = @SysDetailCode

    IF (ISNULL(@DataRequestJson,'')='')
	 SET @ErrorMsg='Invalid Data Request details, Please Provide valid Data Reqest  details in the correct JSON format'

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN



    --Insert Data Request
    INSERT INTO DataRequests
        (PartnerId,DataFormatId,Processed,Remarks,StatusId,DataTypeId,TargetHouseholds,HouseholdsQueryResults,CreatedOn,CreatedById)
    SELECT T1.PartnerId, T1.DataFormatId, 0, T1.Remarks, @SystemCodeDetailId, T1.DataTypeId, T1.TargetHouseholds, T1.HouseholdsQueryResults, GETDATE(), @UserId
    FROM
        (SELECT *
        FROM OPENJSON(@DataRequestJson)
            WITH (
                PartnerId INT '$.PartnerId',
                DataFormatId INT '$.DataFormatId',
                DataTypeId INT '$.DataTypeId',
                Remarks VARCHAR(100) '$.Remarks',
                StatusId INT '$.StatusId',
                TargetHouseholds INT '$.TargetHouseholds',
                CreatedById VARCHAR(50) '$.CreatedById',
                HouseholdsQueryResults INT '$.HouseholdsQueryResults'
            )
        )T1

    SELECT @Id =SCOPE_IDENTITY();

    --Insert Requested Query
    INSERT INTO DataRequestDetails
        (DataRequestId,DataField,DataOperator,DataValueOne)
    SELECT @Id, T1.DataField, T1.DataOperator, T1.DataValueOne
    FROM
        OPENJSON(@DataRequestJson, '$.DataRequestDetails')
            WITH (
                DataField VARCHAR(50) '$.DataField',
                DataOperator VARCHAR(50) '$.DataOperator',
                DataValueOne VARCHAR(50) '$.DataValueOne'
            )T1

    --Insert Requested Fields
    INSERT INTO DataRequestFields
        (DataRequestId, FieldName, IsAllowed)
    SELECT
        @Id AS DataRequestId,
        value AS FieldName,
        0 AS IsAllowed
    FROM
        OPENJSON(@DataRequestJson, '$.SelectedColumns')
        WITH (
            value VARCHAR(MAX) '$'
        );

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @Id  as DataRequestId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE          PROC [dbo].[AddEditHHBeneficiariesEnrolmentFeedback]
    @UserId VARCHAR(50) ,
    @Records INT,
    @HouseholdBeneficiariesJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @TargetPlanId int
    DECLARE @FeedBackStatusId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @GenderCode VARCHAR(40)
    DECLARE @GenderId INT
    DECLARE @Id INT
    DECLARE @FeedbackId INT
    DECLARE @FeedbackDetailId INT
    DECLARE @BenefityTypeCode VARCHAR(40)
    DECLARE @BenefityTypeId INT
    DECLARE @HouseholdSRN  VARCHAR(50)
    DECLARE @HouseholdId  VARCHAR(50)
    DECLARE @EnrolmentStatusCode  VARCHAR(50)
    DECLARE @EnrolmentStatusId  INT
    DECLARE @DistrictCode  VARCHAR(50)
    DECLARE @DistrictId INT,@PartnerId INT

    DECLARE @FeedbackResponse TABLE
    (
        HouseholdSrn VARCHAR(50),
        DistrictCode VARCHAR(50),
        ProgrammeCode VARCHAR(50),
        [Description] VARCHAR(1000),
        FeedbackId INT NULL,
        BeneficiaryNo VARCHAR(50)
    );

    INSERT INTO @FeedbackResponse
        (HouseholdSrn,BeneficiaryNo,[Description])
    SELECT T1.HouseholdSrn, T1.ProgrammeCode, '' AS [Description]
    FROM OPENJSON(@HouseholdBeneficiariesJson)  
           WITH (
              HouseholdSrn  VARCHAR(50) '$.HouseholdSrn',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode') T1



    SET @SysCode='FeedbackUpdatesStatus'
    SET @SysDetailCode='Pending'

    SELECT @FeedBackStatusId = T1.Id
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    IF (ISNULL(@HouseholdBeneficiariesJson,'')='')
	 SET @ErrorMsg='Invalid Beneficiairies Update details, Please Provide valid Beneficiairies Update details in the JSON format'

    SELECT @ProgrammeCode = ProgrammeCode, @HouseholdSRN = Srn,
        @EnrolmentStatusCode = EnrolmentStatusCode, @DistrictCode = DistrictCode
    FROM OPENJSON(@HouseholdBeneficiariesJson)  
           WITH (
		      ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              Srn  VARCHAR(50) '$.HouseholdSrn',
              EnrolmentStatusCode  VARCHAR(50) '$.EnrolmentStatusCode',
              DistrictCode  VARCHAR(50) '$.DistrictCode'
	
        		)


    SELECT @PartnerId = T1.PartnerId
    FROM PartnerUsers T1
    WHERE UserId = @UserId


    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'



    IF NOT  EXISTS(SELECT 1
    FROM PartnerProgrammes
    WHERE  Code = @ProgrammeCode AND PartnerId = @PartnerId)
        SET @ErrorMsg='Invalid Programme Code, Please ensure that the Programme Code Provided has been registered in the USR system'


    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Household SRN,Household with the give SRN does not Exist')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, ProgrammeCode
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                ProgrammeCode  VARCHAR(50)  '$.ProgrammeCode'
            )
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.ProgrammeCode = T2.ProgrammeCode
        LEFT JOIN Households T3 ON T2.Srn = T3.Srn
           WHERE T3.Id IS NULL


    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Enrolment Status,provided enrolment status does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, ProgrammeCode, EnrolmentStatus
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                ProgrammeCode  VARCHAR(50)  '$.ProgrammeCode',
                EnrolmentStatus  VARCHAR(50)  '$.EnrolmentStatus'
            )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatus = T2.Code AND T2.ParentCode ='EnrolmentStatus'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.ProgrammeCode = T2.ProgrammeCode


    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid District Code ,Provided District Code does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.ProgrammeCode, T1.DistrictCode
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)    '$.HouseholdSrn',
                ProgrammeCode  VARCHAR(50)  '$.ProgrammeCode',
                DistrictCode  VARCHAR(50)  '$.DistrictCode'
            )T1
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.ProgrammeCode = T2.ProgrammeCode
        LEFT JOIN GEOVIEW T3 ON T1.DistrictCode = T3.DistrictCode WHERE T3.DistrictId IS NULL



    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Programme Name,provided programme name does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.ProgrammeCode
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                ProgrammeCode  VARCHAR(50) '$.ProgrammeCode'
            ) T1 LEFT JOIN PartnerProgrammes T2 ON T1.ProgrammeCode = T2.Code AND T2.PartnerId =@PartnerId
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn



    UPDATE T1 SET T1.HouseholdSrn =T2.Srn, T1.BeneficiaryNo =T2.BeneficiaryNo, T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Gender Code,provided gender code does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo, GenderCode
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
                (
                 Srn  VARCHAR(50)  '$.HouseholdSrn',
                 ProgrammeCode  VARCHAR(50)  '$.ProgrammeCode',
                 HouseholdMembers nvarchar(max) '$.HouseholdMembers' as JSON
                )
                OUTER APPLY OPENJSON(HouseholdMembers) 
                WITH 
                (
                    BeneficiaryNo VARCHAR(50) '$.BeneficiaryNo',
                    GenderCode VARCHAR(50) '$.Gender'
                )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.GenderCode = T2.Code AND T2.ParentCode ='Sex'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo


    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already enrolled in the Programme')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T2.Id as ProgrammeId
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN PartnerProgrammes T2 ON T1.ProgrammeCode = T2.Code AND T2.PartnerId =@PartnerId
           )T2 ON T1.HouseholdSrn = T2.Srn
        INNER JOIN Households T3 ON T2.Srn = T3.Srn
        LEFT JOIN HouseholdEnrolments T4 ON T3.Id = T4.HouseholdId AND T2.ProgrammeId = T4.ProgrammeId
           WHERE T4.Id IS NOT NULL


    UPDATE T1 SET T1.HouseholdSrn =T2.Srn,T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already submitted pending approval')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T2.Id as ProgrammeId
        FROM OPENJSON(@HouseholdBeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN PartnerProgrammes T2 ON T1.ProgrammeCode = T2.Code AND T2.PartnerId =@PartnerId
           )T2 ON T1.HouseholdSrn = T2.Srn
        LEFT JOIN FeedbackUpdateDetails T3 ON T2.Srn = T3.Srn AND T2.ProgrammeId = T3.ProgrammeId
          WHERE T3.Id IS NOT NULL


    IF EXISTS(SELECT 1
    FROM @FeedbackResponse
    WHERE [Description]<>'')
    BEGIN
        SELECT *
        FROM @FeedbackResponse
        WHERE [Description]<>''
        RETURN
    END

    SELECT @ProgrammeId = Id
    FROM PartnerProgrammes
    WHERE  Code = @ProgrammeCode AND PartnerId = @PartnerId

    SELECT @HouseholdId = Id
    FROM Households
    WHERE Srn = @HouseholdSRN

    SELECT @EnrolmentStatusId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='EnrolmentStatus' AND Code = @EnrolmentStatusCode

    SELECT @DistrictId = DistrictId
    FROM GEOVIEW
    WHERE DistrictCode = @DistrictCode

    SELECT @GenderId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Sex' AND Code = @GenderCode


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN

    INSERT INTO FeedbackUpdates
        (CreatedById,CreatedOn,RecordsCount,StatusId,[FileName],FilePath,Processed)
    SELECT @UserId, GETDATE(), @Records, @FeedBackStatusId, 'IBR_HOUSEHOLD_BENEFICIAIRIES_API_DATA_FEEDBACK_'+CONVERT(VARCHAR,FORMAT(GETDATE(),'yyyyMMddHHmmss')), '', 0 as Processed
    ;

    SET @FeedbackId=SCOPE_IDENTITY();


    INSERT INTO FeedbackUpdateDetails
        (FeedbackUpdateId, ProgrammeId, MemberSrn, Srn,
        FirstName, MiddleName, LastName, FourthName, GeographicalLocation, BenePhoneNumber,
        BeneficiaryNo, RegistrationDate, EnrolmentDate, GenderId,EnrolmentStatusId,DistrictId,
        DateofBirth, IsPersonwDisability, IsHouseholdHead, BiometricID,ProcessResult)
    SELECT
        @FeedbackId,
        @ProgrammeId,
        T1.MemberSrn,
        T1.HouseholdSrn,
        T1.FirstName,
        T1.MiddleName,
        T1.LastName,
        T1.FourthName,
        T1.GeographicalLocation,
        T1.BenePhoneNumber,
        T1.BeneficiaryNo,
        TRY_CONVERT(date, T1.RegistrationDate, 103) as RegistrationDate,
        TRY_CONVERT(date, T1.EnrolmentDate, 103) as EnrolmentDate,
        T3.Id as GenderId,
        T2.Id as EnrolmentStatusId,
        @DistrictId,
        T1.DateofBirth,
        T1.IsPersonwDisability,
        T1.IsHouseholdHead,
        T1.BiometricID,
        0 as ProcessResult
    FROM
        (
    SELECT *
        FROM OPENJSON(@HouseholdBeneficiariesJson) 
    WITH (
        HouseholdSrn VARCHAR(50) '$.HouseholdSrn',
        RegistrationDate DATETIME '$.RegistrationDate',
        GeographicalLocation VARCHAR(50) '$.GeographicalLocation',
        EnrolmentDate DATETIME '$.EnrolmentDate',
        EnrolmentStatusCode  VARCHAR(50) '$.EnrolmentStatus',
        HouseholdMembers nvarchar(max) '$.HouseholdMembers' as JSON
        )
        OUTER APPLY OPENJSON(HouseholdMembers) 
        WITH 
        (
            MemberSrn VARCHAR(50) '$.MemberSrn',
            FirstName VARCHAR(50) '$.FirstName',
            MiddleName VARCHAR(50) '$.MiddleName',
            LastName VARCHAR(50) '$.LastName',
            FourthName VARCHAR(50) '$.FourthName',
            ProgrammeCode VARCHAR(50) '$.ProgrammeCode',
            BenePhoneNumber VARCHAR(50) '$.BenePhoneNumber',
            BeneficiaryNo VARCHAR(50) '$.BeneficiaryNo',
            DateofBirth DATETIME '$.DateofBirth',
            IsPersonwDisability BIT '$.IsPersonwDisability',
            IsHouseholdHead BIT '$.IsHouseholdHead',
            BiometricID  VARCHAR(50) '$.BiometricID',
            GenderCode  VARCHAR(50) '$.Gender'
        )
) T1
        INNER JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatusCode = T2.Code AND T2.ParentCode ='EnrolmentStatus'
        INNER JOIN SystemCodeDetailView T3 ON T1.GenderCode = T3.Code AND T3.ParentCode ='Sex'

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @FeedbackId  as FeedbackId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROC [dbo].[AddEditHouseholdDataRequest]
    @UserId VARCHAR(50) ,
    @DataRequestJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @DataRequectCode VARCHAR(50)
    DECLARE @Id INT

    SET @SysCode='DataRequestStatus'
    SET @SysDetailCode='Pending'

    SELECT @SystemCodeDetailId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode =@SysCode AND Code = @SysDetailCode

    IF (ISNULL(@DataRequestJson,'')='')
	 SET @ErrorMsg='Invalid Data Request details, Please Provide valid Data Reqest  details in the correct JSON format'

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    --Insert Data Request
    INSERT INTO DataRequests
        (PartnerId,DataFormatId,Processed,Remarks,StatusId,DataTypeId,TargetHouseholds,HouseholdsQueryResults,WelfareScore,WelfareScore2,DataUrgencyId,WelfareScoreExpressionId,ExludePreviousHouseholdsId,CRFFormatTypeId,CreatedOn,CreatedById)
    SELECT T1.PartnerId, T1.DataFormatId, 0, T1.Remarks, @SystemCodeDetailId, T1.DataTypeId, T1.TargetHouseholds, T1.HouseholdsQueryResults, WelfareScore, WelfareScore2, DataUrgencyId, WelfareScoreExpressionId, ExludePreviousHouseholdsId, CRFFormatTypeId, GETDATE(), @UserId
    FROM
        (
           SELECT *
        FROM OPENJSON(@DataRequestJson)
            WITH (
                PartnerId INT '$.PartnerId',
                DataFormatId INT '$.DataFormatId',
                DataTypeId INT '$.DataTypeId',
                Remarks VARCHAR(100) '$.Remarks',
                StatusId INT '$.StatusId',
                TargetHouseholds INT '$.TargetHouseholds',
                WelfareScore  FLOAT '$.WelfareScore',
                WelfareScore2 FLOAT '$.WelfareScore2',
                DataUrgencyId INT '$.DataUrgencyId',
                WelfareScoreExpressionId INT '$.WelfareScoreExpressionId',
                CreatedById VARCHAR(50) '$.CreatedById',
                HouseholdsQueryResults INT '$.HouseholdsQueryResults',
                ExludePreviousHouseholdsId INT  '$.ExludePreviousHouseholdsId',
                CRFFormatTypeId INT '$.CRFFormatTypeId'
            )
        )T1

    SELECT @Id =SCOPE_IDENTITY();

    --Insert Requested Query
    INSERT INTO DataRequestDetails
        (DataRequestId,DataField,DataOperator,DataValueOne)
    SELECT @Id, T1.DataField, T1.DataOperator, T1.DataValueOne
    FROM
        OPENJSON(@DataRequestJson, '$.DataRequestDetails')
            WITH (
                DataField VARCHAR(100) '$.DataField',
                DataOperator VARCHAR(100) '$.DataOperator',
                DataValueOne VARCHAR(MAX) '$.DataValueOne'
            )T1



    --Insert Requested Fields
    INSERT INTO DataRequestFields
        (DataRequestId, FieldName, IsAllowed)
    SELECT
        @Id AS DataRequestId,
        value AS FieldName,
        0 AS IsAllowed
    FROM
        OPENJSON(@DataRequestJson, '$.SelectedColumns')
        WITH (
              value VARCHAR(MAX) '$'
             );

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @Id  as DataRequestId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE       PROC [dbo].[AddEditIBRFeedback]
    @UserId VARCHAR(50) ,
    @Records INT,
    @FeedbackJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @TargetPlanId int
    DECLARE @FeedBackStatusId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @GenderCode VARCHAR(40)
    DECLARE @GenderId INT
    DECLARE @Id INT
    DECLARE @FeedbackId INT
    DECLARE @FeedbackDetailId INT
    DECLARE @BenefityTypeCode VARCHAR(40)
    DECLARE @BenefityTypeId INT
    DECLARE @HouseholdSRN  VARCHAR(50)
    DECLARE @HouseholdId  VARCHAR(50)
    DECLARE @EnrolmentStatusCode  VARCHAR(50)
    DECLARE @EnrolmentStatusId  INT
    DECLARE @DistrictCode  VARCHAR(50)
    DECLARE @DistrictId INT,@PartnerId INT


    DECLARE @FeedbackResponse TABLE
    (
        HouseholdSrn VARCHAR(50),
        BeneficiaryNo VARCHAR(50),
        [Description] VARCHAR(1000),
        FeedbackId INT NULL,
        DistrictCode VARCHAR(50)
    );

    INSERT INTO @FeedbackResponse
        (HouseholdSrn,BeneficiaryNo,[Description])
    SELECT T1.HouseholdSrn, T1.BeneficiaryNo, '' AS [Description]
    FROM OPENJSON(@FeedbackJson)  
           WITH (
              HouseholdSrn  VARCHAR(50) '$.HouseholdSrn',
              BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNo') T1

    SET @SysCode='FeedbackUpdatesStatus'
    SET @SysDetailCode='Pending'

    SELECT @FeedBackStatusId = T1.Id
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    IF (ISNULL(@FeedbackJson,'')='')
	 SET @ErrorMsg='Invalid Feedback Update details, Please Provide valid Feedback Update details in the JSON format'

    SELECT @ProgrammeCode = ProgrammeCode, @HouseholdSRN = Srn, @GenderCode = GenderCode,
        @EnrolmentStatusCode = EnrolmentStatusCode, @DistrictCode = DistrictCode
    FROM OPENJSON(@FeedbackJson)  
           WITH (
	     ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              Srn  VARCHAR(50) '$.HouseholdSrn',
              GenderCode  VARCHAR(50) '$.Gender',
              EnrolmentStatusCode  VARCHAR(50) '$.EnrolmentStatusCode',
              DistrictCode  VARCHAR(50) '$.DistrictCode'
			)




    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'


    SELECT @PartnerId = T1.PartnerId
    FROM PartnerUsers T1
    WHERE UserId = @UserId


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Benefit Type,provided benefit type does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT BenefitType, Srn, BeneficiaryNo
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                Benefits  nvarchar(max)  '$.Benefits' as JSON
            )
            OUTER APPLY OPENJSON (Benefits) WITH 
			 (
                BenefitType VARCHAR(50) '$.BenefitType'        
		     )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.BenefitType = T2.Code AND T2.ParentCode ='BenefitTypes'
        WHERE T2.Code IS NULL

         )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo



    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Household SRN,Household with the give SRN does not Exist')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo'
            )
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN Households T3 ON T2.Srn = T3.Srn
           WHERE T3.Id IS NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Enrolment Status,provided enrolment status does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo, EnrolmentStatus
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                EnrolmentStatus  VARCHAR(50)  '$.EnrolmentStatus'
            )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatus = T2.Code AND T2.ParentCode ='EnrolmentStatus'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid District Code ,Provided District Code does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo, DistrictCode
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                DistrictCode  VARCHAR(50)  '$.DistrictCode'
            )
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN GEOVIEW T3 ON T2.DistrictCode = T3.DistrictCode WHERE T3.DistrictId IS NULL

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Programme Name,provided programme name does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T1.ProgrammeCode
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode  VARCHAR(50) '$.ProgrammeCode'
            ) T1 LEFT JOIN PartnerProgrammes T2 ON T1.ProgrammeCode = T2.Code AND T2.PartnerId =@PartnerId
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo



    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Gender Code,provided gender code does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T1.GenderCode
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                GenderCode VARCHAR(50)  '$.Gender'
            ) T1 LEFT JOIN SystemCodeDetailView T2 ON T1.GenderCode = T2.Code AND T2.ParentCode ='Sex'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already enrolled in the Programme')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN PartnerProgrammes T2 ON T1.ProgrammeCode = T2.Code AND T2.PartnerId =@PartnerId
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        INNER JOIN Households T3 ON T2.Srn = T3.Srn
        LEFT JOIN HouseholdEnrolments T4 ON T3.Id = T4.HouseholdId AND T2.ProgrammeId = T4.ProgrammeId
           WHERE T4.Id IS NOT NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already submitted pending approval')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@FeedbackJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN FeedbackUpdateDetails T3 ON T2.Srn = T3.Srn AND T2.ProgrammeId = T3.ProgrammeId
          WHERE T3.Id IS NOT NULL


    IF EXISTS(SELECT 1
    FROM @FeedbackResponse
    WHERE [Description]<>'')
    BEGIN
        SELECT *
        FROM @FeedbackResponse
        WHERE [Description]<>''
        RETURN
    END

    DECLARE @ProgName VARCHAR(30)
    SELECT @ProgName = [Name], @ProgrammeId = Id
    FROM PartnerProgrammes
    WHERE  Code = @ProgrammeCode AND PartnerId = @PartnerId


    SELECT @HouseholdId = Id
    FROM Households
    WHERE Srn = @HouseholdSRN

    SELECT @EnrolmentStatusId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='EnrolmentStatus' AND Code = @EnrolmentStatusCode

    SELECT @DistrictId = DistrictId
    FROM GEOVIEW
    WHERE DistrictCode = @DistrictCode

    SELECT @GenderId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Sex' AND Code = @GenderCode


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    INSERT INTO FeedbackUpdates
        (CreatedById,CreatedOn,RecordsCount,StatusId,[FileName],FilePath,Processed)
    SELECT @UserId, GETDATE(), @Records, @FeedBackStatusId, 'IBR_API_DATA_FEEDBACK_'+CONVERT(VARCHAR,FORMAT(GETDATE(),'yyyyMMddHHmmss')), '', 0 as Processed
    ;

    SET @FeedbackId=SCOPE_IDENTITY();


    INSERT INTO FeedbackUpdateDetails
        (FeedbackUpdateId, ProgrammeId, MemberSrn, Srn,
        FirstName, MiddleName, LastName, FourthName, GeographicalLocation, BenePhoneNumber,
        BeneficiaryNo, RegistrationDate, EnrolmentDate, GenderId,EnrolmentStatusId,DistrictId,
        DateofBirth, IsPersonwDisability, IsHouseholdHead, BiometricID,ProcessResult)
    SELECT
        @FeedbackId,
        @ProgrammeId,
        T1.MemberSrn,
        T1.HouseholdSrn,
        T1.FirstName,
        T1.MiddleName,
        T1.LastName,
        T1.FourthName,
        T1.GeographicalLocation,
        T1.BenePhoneNumber,
        T1.BeneficiaryNo,
        TRY_CONVERT(date, T1.RegistrationDate, 103) as RegistrationDate,
        TRY_CONVERT(date, T1.EnrolmentDate, 103) as EnrolmentDate,
        @GenderId,
        T2.Id as EnrolmentStatusId,
        @DistrictId,
        T1.DateofBirth,
        T1.IsPersonwDisability,
        T1.IsHouseholdHead,
        T1.BiometricID,
        0 as ProcessResult
    FROM
        (
    SELECT *
        FROM OPENJSON(@FeedbackJson) 
    WITH (
        HouseholdSrn VARCHAR(50) '$.HouseholdSrn',
        MemberSrn VARCHAR(50) '$.MemberSrn',
        FirstName VARCHAR(50) '$.FirstName',
        MiddleName VARCHAR(50) '$.MiddleName',
        LastName VARCHAR(50) '$.LastName',
        FourthName VARCHAR(50) '$.FourthName',
        GeographicalLocation VARCHAR(50) '$.GeographicalLocation',
        ProgrammeCode VARCHAR(50) '$.ProgrammeCode',
        BenePhoneNumber VARCHAR(50) '$.BenePhoneNumber',
        BeneficiaryNo VARCHAR(50) '$.BeneficiaryNo',
        RegistrationDate DATETIME '$.RegistrationDate',
        EnrolmentDate DATETIME '$.EnrolmentDate',
        EnrolmentStatusCode VARCHAR(50) '$.EnrolmentStatus',
        DateofBirth DATETIME '$.DateofBirth',
        IsPersonwDisability BIT '$.IsPersonwDisability',
        IsHouseholdHead BIT '$.IsHouseholdHead',
        BiometricID  VARCHAR(50) '$.BiometricID'
    )
) T1 INNER JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatusCode = T2.Code AND T2.ParentCode ='EnrolmentStatus'

    INSERT INTO FeedBackBenefits
        (DetailId, BenefitTypeId, Amount, BenefitName, DateReceived)
    SELECT
        T2.Id,
        T1.BenefitTypeId,
        T1.Amount,
        T1.BenefitName,
        TRY_CONVERT(date, T1.DateReceived, 103) as DateReceived
    FROM
        (
    SELECT *, T2.Id AS BenefitTypeId
        FROM OPENJSON(@FeedbackJson) 
    WITH (
        Srn  VARCHAR(50) '$.HouseholdSrn',
        BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNo',
        Benefits nvarchar(max) '$.Benefits' as JSON
    )
    OUTER APPLY OPENJSON(Benefits) 
    WITH 
    (
        BenefitName VARCHAR(50) '$.BenefitName',
        BenefitType VARCHAR(50) '$.BenefitType',
        Amount DECIMAL '$.Amount',
        DateReceived DATETIME '$.DateReceived'
    )T1 INNER JOIN SystemCodeDetailView T2 ON T1.BenefitType = T2.Code AND T2.ParentCode ='BenefitTypes'
        WHERE T2.Code IS NOT NULL
) T1 INNER JOIN FeedbackUpdateDetails T2 ON T1.Srn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
    WHERE  T2.FeedbackUpdateId = @FeedbackId

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @FeedbackId  as FeedbackId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE      PROC [dbo].[AddEditImportCRFHouseholdMembers]
    @FileTypeId INT,
    @CRFVersion VARCHAR(100),
    @Phase VARCHAR(100),
    @UserId VARCHAR(100) ,
    @CRFHouseholdMemberJson NVARCHAR(MAX),
    @EffectiveDate DATETIME NULL
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SystemCode VARCHAR(100)
    DECLARE @SystemCodeDetail VARCHAR(100)
    DECLARE @StatusId INT
    DECLARE @ScopeId INT

    SET @SystemCode ='FeedbackUpdatesStatus';
    SET @SystemCodeDetail ='Pending'
    SELECT @StatusId =  T1.Id
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    IF (ISNULL(@CRFHouseholdMemberJson,'')='')
	 SET @ErrorMsg='Invalid CRF Household Members, Please ensure that the CRF Household Members Provided is not empty'

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN


    IF NOT EXISTS(SELECT 1
    FROM ScopeDataImports
    WHERE FileTypeId = @FileTypeId)
    BEGIN
        INSERT INTO ScopeDataImports
            (FileTypeId,StatusId,CreatedById,CreatedOn,CRFVersion,Phase)
        SELECT @FileTypeId, @StatusId, @UserId, GetDate(), @CRFVersion, @Phase

        SELECT @ScopeId = SCOPE_IDENTITY()
    END
    ELSE
    BEGIN
        UPDATE T1 SET
        T1.FileTypeId =@FileTypeId,
        T1.ModifiedById=@UserId,
        T1.ModifiedOn=GETDATE(),
        T1.StatusId=@StatusId,
        T1.CRFVersion=@CRFVersion,
        T1.Records=0, 
        T1.WithExceptions=0,
        T1.Phase =@Phase
        FROM ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId

        SELECT @ScopeId = T1.Id
        from ScopeDataImports T1
        WHERE T1.FileTypeId =@FileTypeId
    END

    SET @SystemCode ='Import Type';
    SET @SystemCodeDetail ='Household Members'
    IF EXISTS(SELECT 1
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
    BEGIN

        DELETE T1 FROM DataValidationExceptions T1
            INNER JOIN CrfHouseholdMembers T2 ON T1.CrfHouseholdMemberId = T2.Id
        WHERE T2.ImportId =@ScopeId

        DELETE FROM CrfHouseholdMembers  WHERE ImportId = @ScopeId
    END


    INSERT INTO  CrfHouseholdMembers
        (
        ImportId,
        NationalIdNo,
        HoHMother3rdName,
        SecondMemberName,
        ThirdMemberName,
        HoHMother4thName,
        OtherIdTypeNumber,
        OtherIdTypeOther,
        PreNatalCare,
        ParentKey,
        AgeYears,
        AgricultureTypes,
        BirthMonth,
        CanRead,
        Sex,
        MainActivityLast7Days,
        HoHMother1stName,
        FatherResidesInHH,
        DateOfBirth,
        AgeInMonthsLessThan1Yr,
        RelationshipToHoHOther,
        RosterKey,
        OtherIdType,
        SerialNumberMother,
        HoHMother2ndName,
        SerialNumberFather,
        MotherResidesInHH,
        Lactating,Pregnant,
        FourthMemberName,
        HealthInsurance,
        SchoolingCurrently,
        MaritalStatus,
        SchooledBefore,
        LevelOfSchooling ,
        Malnutrition,
        Treatment,
        Vaccination,
        RelationshipToHoH,
        Disability,
        HighestEducation,
        KnowExactAge,
        WorkedLast7Days,
        MemberSerialNo,
        SectorLast7Days,
        SectorLast7DaysOther,
        FirstMemberName,
        WillingToWorkLast7Days,
        CanWrite,
        ChronicIllness
        )
    SELECT
        @ScopeId,
        T1.NationalIdNo,
        T1.HoHMother3rdName,
        T1.SecondMemberName,
        T1.ThirdMemberName,
        T1.HoHMother4thName,
        T1.OtherIdTypeNumber,
        T1.OtherIdTypeOther,
        T1.PreNatalCare,
        T1.ParentKey,
        TRY_CAST(t1.AgeYears AS DECIMAL(10,2)) AS AgeYears,
        T1.AgricultureTypes,
        T1.BirthMonth,
        T1.CanRead,
        T1.Sex,
        T1.MainActivityLast7Days,
        T1.HoHMother1stName,
        T1.FatherResidesInHH,
        T1.DateOfBirth,
        T1.AgeInMonthsLessThan1Yr,
        T1.RelationshipToHoHOther,
        T1.RosterKey,
        T1.OtherIdType,
        T1.SerialNumberMother,
        T1.HoHMother2ndName,
        T1.SerialNumberFather,
        T1.MotherResidesInHH,
        T1.Lactating,
        T1.Pregnant,
        T1.FourthMemberName,
        T1.HealthInsurance,
        T1.SchoolingCurrently,
        T1.MaritalStatus,
        T1.SchooledBefore,
        T1.LevelOfSchooling,
        T1.Malnutrition,
        T1.Treatment,
        T1.Vaccination,
        T1.RelationshipToHoH,
        T1.Disability,
        T1.HighestEducation,
        T1.KnowExactAge,
        T1.WorkedLast7Days,
        T1.MemberSerialNo,
        T1.SectorLast7Days,
        T1.SectorLast7DaysOther,
        T1.FirstMemberName,
        T1.WillingToWorkLast7Days,
        T1.CanWrite,
        T1.ChronicIllness

    FROM
        (
    SELECT *
        FROM OPENJSON(@CRFHouseholdMemberJson) 
    WITH (
NationalIdNo VARCHAR(100) '$.NationalIdNo',
HoHMother3rdName VARCHAR(100) '$.HoHMother3rdName',
SecondMemberName VARCHAR(100) '$.SecondMemberName',
ThirdMemberName VARCHAR(100) '$.ThirdMemberName',
HoHMother4thName VARCHAR(100) '$.HoHMother4thName',
OtherIdTypeNumber VARCHAR(100) '$.OtherIdTypeNumber',
OtherIdTypeOther VARCHAR(100) '$.OtherIdTypeOther',
PreNatalCare VARCHAR(100) '$.PreNatalCare',
ParentKey VARCHAR(100) '$.ParentKey',
AgeYears VARCHAR(100) '$.AgeYears',
AgricultureTypes VARCHAR(100) '$.AgricultureTypes',
BirthMonth VARCHAR(100) '$.BirthMonth',
CanRead VARCHAR(100) '$.CanRead',
Sex VARCHAR(100) '$.Sex',
MainActivityLast7Days VARCHAR(100) '$.MainActivityLast7Days',
HoHMother1stName VARCHAR(100) '$.HoHMother1stName',
FatherResidesInHH VARCHAR(100) '$.FatherResidesInHH',
DateOfBirth VARCHAR(100) '$.DateOfBirth',
AgeInMonthsLessThan1Yr VARCHAR(100) '$.AgeInMonthsLessThan1Yr',
RelationshipToHoHOther VARCHAR(100) '$.RelationshipToHoHOther',
RosterKey VARCHAR(100) '$.RosterKey',
OtherIdType VARCHAR(100) '$.OtherIdType',
SerialNumberMother VARCHAR(100) '$.SerialNumberMother',
HoHMother2ndName VARCHAR(100) '$.HoHMother2ndName',
SerialNumberFather VARCHAR(100) '$.SerialNumberFather',
MotherResidesInHH VARCHAR(100) '$.MotherResidesInHH',
Lactating VARCHAR(100) '$.Lactating',
Pregnant VARCHAR(100) '$.Pregnant',
FourthMemberName VARCHAR(100) '$.FourthMemberName',
HealthInsurance VARCHAR(100) '$.HealthInsurance',
SchoolingCurrently VARCHAR(100) '$.SchoolingCurrently',
MaritalStatus VARCHAR(100) '$.MaritalStatus',
SchooledBefore VARCHAR(100) '$.SchooledBefore',
LevelOfSchooling VARCHAR(100) '$.LevelOfSchooling',
Malnutrition VARCHAR(100) '$.Malnutrition',
Treatment VARCHAR(100) '$.Treatment',
Vaccination VARCHAR(100) '$.Vaccination',
RelationshipToHoH VARCHAR(100) '$.RelationshipToHoH',
Disability VARCHAR(100) '$.Disability',
HighestEducation VARCHAR(100) '$.HighestEducation',
KnowExactAge VARCHAR(100) '$.KnowExactAge',
WorkedLast7Days VARCHAR(100) '$.WorkedLast7Days',
MemberSerialNo VARCHAR(100) '$.MemberSerialNo',
SectorLast7Days VARCHAR(100) '$.SectorLast7Days',
SectorLast7DaysOther VARCHAR(100) '$.SectorLast7DaysOther',
FirstMemberName VARCHAR(100) '$.FirstMemberName',
WillingToWorkLast7Days VARCHAR(100) '$.WillingToWorkLast7Days',
CanWrite VARCHAR(100) '$.CanWrite',
ChronicIllness VARCHAR(100) '$.ChronicIllness'
)
) T1

    ---Inserting the CRF Household Members Data Validations Exceptions
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
    SELECT
        82,
        t2.Id,
        t1.NoOfMembersInHH
    FROM
        CrfHouseholds t1
        INNER JOIN
        CrfHouseholdMembers t2
        ON t2.ParentKey = t1.ParentKey
    GROUP BY
    t1.NoOfMembersInHH,
    t2.Id
    HAVING
    t1.NoOfMembersInHH <> COUNT(t2.Id);


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
                                                                                                                                        SELECT 84, t1.Id
        from CrfHouseholdMembers t1
        where FirstMemberName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 85, t1.Id
        from CrfHouseholdMembers t1
        where SecondMemberName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 87, t1.Id
        from CrfHouseholdMembers t1
        where ThirdMemberName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 88, t1.Id
        from CrfHouseholdMembers t1
        where FourthMemberName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 89, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother1stName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 90, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother2ndName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 91, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother3rdName  is null
    UNION
        SELECT 92, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother4thName  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 93, t1.Id
        from CrfHouseholdMembers t1
        where  sex  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 94, t1.Id
        from CrfHouseholdMembers t1
        where KnowExactAge ='Yes' and LEN(DateOfBirth)=0 AND t1.ImportId =@ScopeId
    UNION
        SELECT 95, t1.Id
        from CrfHouseholdMembers t1
        where KnowExactAge ='No'
            and (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) is null or TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) =0) and AgeInMonthsLessThan1Yr IS null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 96, t1.id
        from CrfHouseholdMembers t1
        where  KnowExactAge ='No' and BirthMonth is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 97, t1.Id
        from CrfHouseholdMembers t1
        where  AgeYears='0.0' and LEN(AgeInMonthsLessThan1Yr)=0
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 99, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH='Other'
            and RelationshipToHoHOther  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 101, t1.Id
        from CrfHouseholdMembers t1
        where MotherResidesInHH='Yes' and SerialNumberMother is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 103, t1.Id
        from CrfHouseholdMembers t1
        where  FatherResidesInHH='Yes' and SerialNumberFather  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 101, t1.Id
        from CrfHouseholdMembers t1
        where MotherResidesInHH='Yes' and SerialNumberMother is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 103, t1.Id
        from CrfHouseholdMembers t1
        where  FatherResidesInHH='Yes' and SerialNumberFather  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 116, t1.Id
        from CrfHouseholdMembers t1
        where SchoolingCurrently='No' and SchooledBefore  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 118, t1.id
        from CrfHouseholdMembers t1
        where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) or t1.pregnant='Yes' or t1.lactating ='Yes')
            and t1.malnutrition  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 119, t1.id
        from CrfHouseholdMembers t1
        where malnutrition='Yes' and treatment  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 120, t1.id
        from CrfHouseholdMembers t1
        where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) or t1.pregnant='Yes')
            and t1.vaccination  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 133, t1.id
        from CrfHouseholdMembers t1
        where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) AND t1.pregnant<>'NO'
            and t1.vaccination  is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 121, t1.Id
        from CrfHouseholdMembers t1
        where 
 (t1.pregnant='Yes' or T1.lactating ='Yes')
            and t1.PreNatalCare  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 134, t1.Id
        from CrfHouseholdMembers t1
        where 
 (t1.pregnant='No' and T1.lactating='No')
            and t1.PreNatalCare  is NOT null AND t1.ImportId =@ScopeId
    UNION
        SELECT 122, t1.Id
        from CrfHouseholdMembers t1
        where  disability  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 123, t1.Id
        from CrfHouseholdMembers t1
        where ChronicIllness  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 124, t1.id
        from CrfHouseholdMembers t1
        where HealthInsurance  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 129, t1.Id
        from CrfHouseholdMembers t1
        where SectorLast7Days like '%Other%' and SectorLast7DaysOther  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 130, t1.Id
        from CrfHouseholdMembers t1
        where SectorLast7Days like '%Agriculture%' and AgricultureTypes  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 131, t1.Id
        from CrfHouseholdMembers t1
        where WorkedLast7Days ='No' and WillingToWorkLast7Days  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 153, t1.id
        from CrfHouseholdMembers t1
        where t1.MotherResidesInHH  ='Yes' and t1.SerialNumberMother  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 154, t1.id
        from CrfHouseholdMembers t1
        where t1.FatherResidesInHH  ='Yes' and t1.SerialNumberFather  is null
            AND t1.ImportId =@ScopeId

    ----CRF Household Members Data Validations Exceptions STEP 2
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
                                                                                            SELECT 86, t1.Id, OtherIdTypeOther
        from CrfHouseholdMembers t1
            inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.OtherIdTypeOther))
        WHERE t1.ImportId =@ScopeId
    UNION
        SELECT 98, t1.Id, t1.RelationshipToHoH
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.[Description])) = TRIM(LOWER(t1.RelationshipToHoH))
        where t2.id  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 100, t1.Id, MotherResidesInHH
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.MotherResidesInHH))
        where t2.id  is null or MotherResidesInHH  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 102, t1.Id, FatherResidesInHH
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))
        where t2.Id  is null or FatherResidesInHH  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 102, t1.Id, FatherResidesInHH
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))
        where t2.Id  is null or FatherResidesInHH  is null AND t1.ImportId =@ScopeId

    UNION
        SELECT 104, t1.Id, t1.MaritalStatus
        from CrfHouseholdMembers t1
        where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=12) and t1.MaritalStatus  is null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 182, t1.Id, t1.MaritalStatus
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MaritalStatus))
        where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=12) and t1.MaritalStatus is not null
            and t2.id  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 105, t1.Id, t1.AgeYears
        from CrfHouseholdMembers t1
        where sex ='Female'
            and (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) between 12 and 49)
            and pregnant  is null AND t1.ImportId =@ScopeId

    UNION
        SELECT 106, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
(TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 12 and 49)
            and pregnant is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 107, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where sex ='Female'
            and ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) between 12 and 49)
            and lactating  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 108, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 12 and 49)
            and lactating is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 109, t1.Id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=5)
            and t1.CanRead  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 110, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
(TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5)
            and LEN(t1.CanRead)>1 AND t1.ImportId =@ScopeId
    UNION
        SELECT 111, t1.Id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) >=5)
            and t1.CanWrite  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 112, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5)
            and LEN(t1.CanWrite)>1 AND t1.ImportId =@ScopeId
    UNION
        SELECT 113, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=3)
            and t1.SchoolingCurrently  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 114, t1.id, AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <3)
            and t1.SchoolingCurrently is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 115, t1.id, LevelOfSchooling
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.LevelOfSchooling))
        where t1.SchoolingCurrently='Yes' and t2.id  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 117, t1.id, HighestEducation
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HighestEducation))
        where SchooledBefore ='Yes' and t2.id  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 125, t1.Id, AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=10)
            and t1.WorkedLast7Days  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 126, t1.id, t1.AgeYears
        from CrfHouseholdMembers t1
        where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <10)
            and t1.WorkedLast7Days  is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 127, t1.id, MainActivityLast7Days
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainActivityLast7Days))
        where WorkedLast7Days ='Yes' and t2.id  is null AND t1.ImportId =@ScopeId;


    WITH
        x
        AS
        (
            SELECT
                t1.id,
                value AS AgricultureType
            FROM
                CrfHouseholdMembers t1
    CROSS APPLY 
        STRING_SPLIT(t1.AgricultureTypes, ';')
        )
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
                                                            SELECT
            158,
            x.id,
            x.AgricultureType
        FROM
            x
            LEFT JOIN
            SystemCodeDetailView t2
            ON t2.ParentCode = 'AgricultureActivities'
                AND trim(t2.description) = trim(x.AgricultureType)
        WHERE 
     LTRIM(RTRIM(x.AgricultureType)) IS NOT NULL
            AND t2.id IS NULL

    UNION
        SELECT 128, t1.id, SectorLast7Days
        from CrfHouseholdMembers t1
            left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.SectorLast7Days))
        where WorkedLast7Days ='Yes' and t2.id  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 147, t1.Id, RelationshipToHoH
        from CrfHouseholdMembers t1
            inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
        where MemberSerialNo  ='1' and t2.[Description] not like '%Self%' AND t1.ImportId =@ScopeId
    UNION
        SELECT 149, t1.Id,
            COALESCE(t1.HoHMother1stName,'') +' '+ COALESCE(t1.HoHMother2ndName,'') +' '+ COALESCE(t1.HoHMother3rdName,'') +' '+ COALESCE(t1.HoHMother4thName,'')
        from CrfHouseholdMembers t1
            inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
        where t2.[Description] not like '%Self%' and (HoHMother1stName is not null or HoHMother2ndName is not null
            or HoHMother3rdName is not null or HoHMother4thName is not null) AND t1.ImportId =@ScopeId
    UNION
        SELECT 150, t1.Id, RelationshipToHoH
        from CrfHouseholdMembers t1
            inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
            inner join CrfHouseholds t3 on t3.ParentKey  =t1.ParentKey and t3.SerialNoInIndividualsSheet=t1.MemberSerialNo
        where t3.IsHHHead  ='No' and t2.description like 'Self%' AND t1.ImportId =@ScopeId
    UNION
        SELECT 151, T1.Id, t1.AgeYears
        from CrfHouseholdMembers t1
            inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.Description)) = TRIM(LOWER(t1.RelationshipToHoH))
        where  t2.Description like '%Self%' and (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <16)
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 152, t1.Id, 'Father but Age: || '+t1.AgeYears +' ' + ' Marital Status: ||'+ COALESCE(t1.MaritalStatus,'')
        from CrfHouseholdMembers t1
            inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo  =t2.SerialNumberFather
        where  (TRY_CONVERT(int,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))<12) OR t1.MaritalStatus is null
            AND t1.ImportId =@ScopeId

    UNION
        SELECT 159, t1.Id, 'Mother but Age: ||'+ t1.AgeYears + ' '+ ' Marital Status: ||' +COALESCE(t1.MaritalStatus,'')
        from CrfHouseholdMembers t1
            inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo=t2.SerialNumberMother
        where  (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))<12) or t1.MaritalStatus is null
            AND t1.ImportId =@ScopeId

    UNION
        SELECT 155, t1.id, t1.MemberSerialNo
        from CrfHouseholdMembers t1
        where  t1.MotherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberMother AND t1.ImportId =@ScopeId
    UNION
        SELECT 156, t1.id, SerialNumberFather
        from CrfHouseholdMembers t1
        where  t1.FatherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberFather AND t1.ImportId =@ScopeId
    UNION
        SELECT 160, t1.id, SerialNumberMother
        from CrfHouseholdMembers t1
        where  t1.MotherResidesInHH  <>'Yes' AND t1.SerialNumberMother is not null AND t1.ImportId =@ScopeId
    UNION
        SELECT 161, t1.id, SerialNumberFather
        from CrfHouseholdMembers t1
        where  t1.FatherResidesInHH  <>'Yes' AND t1.SerialNumberFather is not null
            AND t1.ImportId =@ScopeId
    UNION
        SELECT 162, p.id, c.sex
        from CrfHouseholdMembers p
            INNER JOIN CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberFather
        where  TRIM(LOWER(p.sex)) ='female' AND c.ImportId =@ScopeId
    UNION
        SELECT 163, p.Id, c.sex
        from CrfHouseholdMembers p
            inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberMother
        where  TRIM(LOWER(p.sex)) ='male' AND c.ImportId =@ScopeId







    /*	Child is older or equal to than the Mother */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 164, p.Id, 'Child Age: ||'+ c.AgeYears +' '+ ' Mother Age:||'+ p.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
    where TRY_CAST(c.AgeYears AS DECIMAL(10,2)) >= TRY_CAST(p.AgeYears AS DECIMAL(10,2))
        AND c.ImportId =@ScopeId
    order by c.AgeYears


    /*	Child is older or equal to than the Father */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 165, p.Id, 'Child Age: || '+ c.AgeYears +' '+ ' Father Age: ||' +p.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
    where  (TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2)))) >= TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2)))
        AND c.ImportId =@ScopeId
    order by c.AgeYears


    /* Member assigned as Mother but the age gap between her and the child is less than 12 years */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 166, p.Id, ' Mother Age: ||' + p.AgeYears +' '+ ' Child Age: ||' + c.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
    where  c.AgeYears <= p.AgeYears
        and (TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2))))  - (TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2)))) <= 12
        AND c.ImportId =@ScopeId

    /* Member assigned as Father but the age gap between her and the child is less than 12 years */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 167, p.Id, ' Father Age :|| '+ p.AgeYears  +' '+' Child Age: ||' + c.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
    where  TRY_CAST(c.AgeYears AS DECIMAL(10,2))  <= TRY_CAST(p.AgeYears AS DECIMAL(10,2))
        and TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2))) - TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2))) <= 12
        AND c.ImportId =@ScopeId

    /*Added on 6th June*/
    --Know Exact Age not specified
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 168, t1.Id
    from CrfHouseholdMembers t1
    where KnowExactAge is null AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 169, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 1 and AgeInMonthsLessThan1Yr is null
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 170, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%pre%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 3 and 7
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 171, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%lower%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 5
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 172, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%upper%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 10
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 173, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%class 9%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 13
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 174, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%post secondary technical education%' and TRY_CAST(t1.AgeYears AS DECIMAL(10,2)) < 16
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 175, t1.id, TRY_CAST(t1.AgeYears AS DECIMAL(10,2))
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%other post secondary%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))  < 16
        AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 178, t1.id
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoHOther))
    where  t2.id is not null AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 179, t1.id, t1.SerialNumberMother
    FROM CrfHouseholdMembers t1
        LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberMother = t2.MemberSerialNo
    WHERE t1.MotherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 180, t1.id, t1.SerialNumberFather
    FROM CrfHouseholdMembers t1
        LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberFather = t2.MemberSerialNo
    WHERE t1.FatherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL AND t1.ImportId =@ScopeId

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 181, t1.id, t1.MaritalStatus
    from CrfHouseholdMembers t1
    where MaritalStatus is not null and ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) < 12)
        AND t1.ImportId =@ScopeId


    UPDATE ScopeDataImports  SET WithExceptions=(select COUNT(t1.id)
    from DataValidationExceptions t1
        INNER JOIN DataValidationRules t2 on t2.Id=t1.DataValidationRuleId
        INNER JOIN CrfHouseholdMembers t3 on t3.Id=t1.CrfHouseholdMemberId
    WHERE  T2.TypeId=1 AND T3.ImportId =@ScopeId)  
   where Id=@ScopeId

    UPDATE ScopeDataImports  SET Records=(select COUNT(DISTINCT Id)
    from CrfHouseholdMembers
    WHERE ImportId=@ScopeId)  WHERE Id=@ScopeId

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @ScopeId  as ScopeId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[AddEditImportCRFHouseholds]
    @FileTypeId INT,
    @CRFVersion VARCHAR(100),
    @Phase VARCHAR(100),
    @UserId VARCHAR(100) ,
    @CRFHouseholdJson NVARCHAR(MAX)
AS

BEGIN TRAN

DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SystemCode VARCHAR(100)
DECLARE @SystemCodeDetail VARCHAR(100)
DECLARE @StatusId INT
DECLARE @ScopeId INT

SET @SystemCode ='FeedbackUpdatesStatus';
SET @SystemCodeDetail ='Pending'
SELECT @StatusId =  T1.Id
from SystemCodeDetailView T1
WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail

IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

IF (ISNULL(@CRFHouseholdJson,'')='')
	 SET @ErrorMsg='Invalid CRFHouseholdJson, Please ensure that the CRFHouseholdJson Provided is not empty'

IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END


IF NOT EXISTS(SELECT 1
FROM ScopeDataImports
WHERE FileTypeId = @FileTypeId)
    BEGIN
    INSERT INTO ScopeDataImports
        (FileTypeId,StatusId,CreatedById,CreatedOn,CRFVersion,Phase)
    SELECT @FileTypeId, @StatusId, @UserId, GetDate(), @CRFVersion, @Phase

    SELECT @ScopeId = SCOPE_IDENTITY()
END
    ELSE
    BEGIN
    UPDATE T1 SET
        T1.FileTypeId =@FileTypeId,
        T1.ModifiedById=@UserId,
        T1.ModifiedOn=GETDATE(),
        T1.StatusId=@StatusId,
        T1.CRFVersion=@CRFVersion,
        T1.Records=0, 
        T1.WithExceptions=0,
        T1.Phase =@Phase
        FROM ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId

    SELECT @ScopeId = T1.Id
    from ScopeDataImports T1
    WHERE T1.FileTypeId =@FileTypeId
END


SET @SystemCode ='Import Type';
SET @SystemCodeDetail ='Households'
IF EXISTS(SELECT 1
from SystemCodeDetailView T1
WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
    BEGIN

    DELETE T1 FROM DataValidationExceptions T1
        INNER JOIN CrfHouseholds T2 ON T1.CrfHouseholdId = T2.Id
        WHERE T2.ScopeId=@ScopeId
    DELETE FROM CrfHouseholds WHERE ScopeId=@ScopeId
END

INSERT INTO CrfHouseholds
    (
    ScopeId,
    RegistrationDate,
    ProgrammeRecipientType,
    ConsentGiven,
    DeclarationFirstName,
    DeclarationSecondName,
    DeclarationThirdName,
    DeclarationFourthName,
    UniqueIdType,
    UniqueIdNo,
    State,
    District,
    Village,
    FirstName,
    SecondName,
    ThirdName,
    FourthName,
    SerialNoInIndividualsSheet,
    RelationshipOfApplicant,
    IsHHHead,
    MainPhoneNo,
    MainPhoneNoOwner,
    HasAlternativePhoneNo,
    AlternativePhoneNo,
    OnwerAlternativePhoneNo,
    Address,
    GpsLocationLatitude,
    GpsLocationLongitude,
    GpsLocationAltitude,
    NoOfMembersInHH,
    IsAResident,
    ResidentPeriod,
    HHAnIdpHousehold,
    StateIdp,
    DistrictIdp,
    HHInIdpCamp,
    IdpCamp,
    HHInHostCommunity,
    HHReturnee,
    ReturneeFrom,
    ReturneeState,
    ReturneeDistrict,
    ReturneeCountry,
    ReturneeCountryOther,
    MembersMove,
    MovementMonths,
    HousingHousetype,
    HousingHousetypeOther,
    HousingLivingArrangement,
    HousingLivingArrangementOther,
    HousingDrinkingWaterSource,
    HousingDrinkingWaterSourceOther,
    HousingTimeToWaterSource,
    HousingLightingSource,
    HousingLightingSourceOther,
    HousingEnergyCooking,
    HousingEnergyCookingOther,
    HousingToiletPresent,
    HousingToiletType,
    HousingToiletTypeOther,
    HousingToiletSharedWithOtherHhs,
    HousingHHSharingToilet,
    HousingRooms,
    HousingRoofMaterial,
    HousingRoofMaterialOther,
    HousingFloorMaterial,
    HousingFloorMaterialOther,
    LivelihoodIncomeSources,
    LivelihoodIncomeSourcesOther,
    LivelihoodMainIncomeSource,
    LivelihoodMonthsHhHeadAway,
    LivelihoodEngageFishing,
    AccessToAgricLand,
    AreaAgricLand,
    UnitOfLandMeasure,
    LandTenure,
    LandTenureOther,
    HHMembersOwnNonAgricLand,
    HHOwnRealEstate,
    Cattle,
    GoatsSheep,
    Chicken,
    Horses,
    Camels,
    Donkeys,
    AirConditioner,
    Refrigerator,
    WashingMachine,
    CharcoalStove,
    ElectricStove,
    GasStove,
    Television,
    ComputerEquipment,
    SatelliteDish,
    Generator,
    SolarPanel,
    Car,
    Motorcycle,
    Truck,
    MiniBus,
    Tractor,
    BoatMotorized,
    AccessToServicesPrimarySchoolNonQuranic,
    AccessToServicesTimeToReachHealthFacility,
    AccessToServicesFreqMobileClinicVisits,
    ParentKey,
    ImportId,
    Clean,
    RefugeesCountry,
    RefugeesCountryOther,
    AccessToServicesPrimarySchoolQuranic,
    AccessToServicesDistanceHealthFacility,
    BoatNonMonitorized,
    RaiseLivestock
    )
SELECT
    @ScopeId,
    T1.RegistrationDate,
    T1.ProgrammeRecipientType,
    T1.ConsentGiven,
    T1.DeclarationFirstName,
    T1.DeclarationSecondName,
    T1.DeclarationThirdName,
    T1.DeclarationFourthName,
    T1.UniqueIdType,
    T1.UniqueIdNo,
    UPPER(T1.State) AS State,
    UPPER(T1.District) AS District,
    UPPER(T1.Village) AS Village,
    T1.FirstName,
    T1.SecondName,
    T1.ThirdName,
    T1.FourthName,
    T1.SerialNoInIndividualsSheet,
    T1.RelationshipOfApplicant,
    T1.IsHHHead,
    T1.MainPhoneNo,
    T1.MainPhoneNoOwner,
    T1.HasAlternativePhoneNo,
    T1.AlternativePhoneNo,
    T1.OnwerAlternativePhoneNo,
    T1.Address,
    ISNULL(T1.GpsLocationLatitude,''),
    ISNULL(T1.GpsLocationLongitude,''),
    ISNULL(T1.GpsLocationAltitude,''),
    ISNULL(T1.NoOfMembersInHH,''),
    T1.IsAResident,
    T1.ResidentPeriod,
    T1.HHAnIdpHousehold,
    T1.StateIdp,
    T1.DistrictIdp,
    T1.HHInIdpCamp,
    T1.IdpCamp,
    T1.HHInHostCommunity,
    T1.HHReturnee,
    T1.ReturneeFrom,
    T1.ReturneeState,
    T1.ReturneeDistrict,
    T1.ReturneeCountry,
    T1.ReturneeCountryOther,
    T1.MembersMove,
    T1.MovementMonths,
    T1.HousingHousetype,
    T1.HousingHousetypeOther,
    T1.HousingLivingArrangement,
    T1.HousingLivingArrangementOther,
    T1.HousingDrinkingWaterSource,
    T1.HousingDrinkingWaterSourceOther,
    T1.HousingTimeToWaterSource,
    T1.HousingLightingSource,
    T1.HousingLightingSourceOther,
    T1.HousingEnergyCooking,
    T1.HousingEnergyCookingOther,
    T1.HousingToiletPresent,
    T1.HousingToiletType,
    T1.HousingToiletTypeOther,
    T1.HousingToiletSharedWithOtherHhs,
    T1.HousingHHSharingToilet,
    T1.HousingRooms,
    T1.HousingRoofMaterial,
    T1.HousingRoofMaterialOther,
    T1.HousingFloorMaterial,
    T1.HousingFloorMaterialOther,
    T1.LivelihoodIncomeSources,
    T1.LivelihoodIncomeSourcesOther,
    T1.LivelihoodMainIncomeSource,
    T1.LivelihoodMonthsHhHeadAway,
    T1.LivelihoodEngageFishing,
    T1.AccessToAgricLand,
    T1.AreaAgricLand,
    T1.UnitOfLandMeasure,
    T1.LandTenure,
    T1.LandTenureOther,
    T1.HHMembersOwnNonAgricLand,
    T1.HHOwnRealEstate,
    T1.Cattle,
    T1.GoatsSheep,
    T1.Chicken,
    T1.Horses,
    T1.Camels,
    T1.Donkeys,
    T1.AirConditioner,
    T1.Refrigerator,
    T1.WashingMachine,
    T1.CharcoalStove,
    T1.ElectricStove,
    T1.GasStove,
    T1.Television,
    T1.ComputerEquipment,
    T1.SatelliteDish,
    T1.Generator,
    T1.SolarPanel,
    T1.Car,
    T1.Motorcycle,
    T1.Truck,
    T1.MiniBus,
    T1.Tractor,
    T1.BoatMotorized,
    T1.AccessToServicesPrimarySchoolNonQuranic,
    T1.AccessToServicesTimeToReachHealthFacility,
    T1.AccessToServicesFreqMobileClinicVisits,
    T1.ParentKey,
    @ScopeId,
    ISNULL(t1.Clean,''),
    T1.RefugeesCountry,
    T1.RefugeesCountryOther,
    T1.AccessToServicesPrimarySchoolQuranic,
    T1.AccessToServicesDistanceHealthFacility,
    T1.BoatNonMonitorized,
    T1.RaiseLivestock

FROM
    (
    SELECT *
    FROM OPENJSON(@CRFHouseholdJson) 
    WITH (
    RegistrationDate VARCHAR(100) '$.registrationdate',
    ProgrammeRecipientType VARCHAR(100) '$.programmerecipienttype',
    ScopeId VARCHAR(100) '$.scopeid',
    ConsentGiven VARCHAR(100) '$.consentgiven',
    DeclarationFirstName VARCHAR(100) '$.declarationfirstname',
    DeclarationSecondName VARCHAR(100) '$.declarationsecondname',
    DeclarationThirdName VARCHAR(100) '$.declarationthirdname',
    DeclarationFourthName VARCHAR(100) '$.declarationfourthname',
    UniqueIdType VARCHAR(100) '$.uniqueidtype',
    UniqueIdNo VARCHAR(100) '$.uniqueidno',
    State VARCHAR(100) '$.state',
    District VARCHAR(100) '$.district',
    Village VARCHAR(100) '$.village',
    FirstName VARCHAR(100) '$.firstname',
    SecondName VARCHAR(100) '$.secondname',
    ThirdName VARCHAR(100) '$.thirdname',
    FourthName VARCHAR(100) '$.fourthname',
    SerialNoInIndividualsSheet VARCHAR(100) '$.serialnoinindividualssheet',
    RelationshipOfApplicant VARCHAR(100) '$.relationshipofapplicant',
    IsHHHead VARCHAR(100) '$.ishhhead',
    MainPhoneNo VARCHAR(100) '$.mainphoneno',
    MainPhoneNoOwner VARCHAR(100) '$.mainphonenoowner',
    HasAlternativePhoneNo VARCHAR(100) '$.hasalternativephoneno',
    AlternativePhoneNo VARCHAR(100) '$.alternativephoneno',
    OnwerAlternativePhoneNo VARCHAR(100) '$.onweralternativephoneno',
    Address VARCHAR(100) '$.address',
    GpsLocationLatitude VARCHAR(100) '$.gpslocationlatitude',
    GpsLocationLongitude VARCHAR(100) '$.gpslocationlongitude',
    GpsLocationAltitude VARCHAR(100) '$.gpslocationaltitude',
    NoOfMembersInHH INT '$.noofmembersinhh',
    IsAResident VARCHAR(100) '$.isaresident',
    ResidentPeriod VARCHAR(100) '$.residentperiod',
    HHAnIdpHousehold VARCHAR(100) '$.hhanidphousehold',
    StateIdp VARCHAR(100) '$.stateidp',
    DistrictIdp VARCHAR(100) '$.districtidp',
    HHInIdpCamp VARCHAR(100) '$.hhinidpcamp',
    IdpCamp VARCHAR(100) '$.idpcamp',
    HHInHostCommunity VARCHAR(100) '$.hhinhostcommunity',
    HHReturnee VARCHAR(100) '$.hhreturnee',
    ReturneeFrom VARCHAR(100) '$.returneefrom',
    ReturneeState VARCHAR(100) '$.returneestate',
    ReturneeDistrict VARCHAR(100) '$.returneedistrict',
    ReturneeCountry VARCHAR(100) '$.returneecountry',
    ReturneeCountryOther VARCHAR(100) '$.returneecountryother',
    MembersMove VARCHAR(100) '$.membersmove',
    MovementMonths VARCHAR(100) '$.movementmonths',
    HousingHousetype VARCHAR(100) '$.housinghousetype',
    HousingHousetypeOther VARCHAR(100) '$.housinghousetypeother',
    HousingLivingArrangement VARCHAR(100) '$.housinglivingarrangement',
    HousingLivingArrangementOther VARCHAR(100) '$.housinglivingarrangementother',
    HousingDrinkingWaterSource VARCHAR(100) '$.housingdrinkingwatersource',
    HousingDrinkingWaterSourceOther VARCHAR(100) '$.housingdrinkingwatersourceother',
    HousingTimeToWaterSource VARCHAR(100) '$.housingtimetowatersource',
    HousingLightingSource VARCHAR(100) '$.housinglightingsource',
    HousingLightingSourceOther VARCHAR(100) '$.housinglightingsourceother',
    HousingEnergyCooking VARCHAR(100) '$.housingenergycooking',
    HousingEnergyCookingOther VARCHAR(100) '$.housingenergycookingother',
    HousingToiletPresent VARCHAR(100) '$.housingtoiletpresent',
    HousingToiletType VARCHAR(100) '$.housingtoilettype',
    HousingToiletTypeOther VARCHAR(100) '$.housingtoilettypeother',
    HousingToiletSharedWithOtherHhs VARCHAR(100) '$.housingtoiletsharedwithotherhhs',
    HousingHHSharingToilet VARCHAR(100) '$.housinghhsharingtoilet',
    HousingRooms VARCHAR(100) '$.housingrooms',
    HousingRoofMaterial VARCHAR(100) '$.housingroofmaterial',
    HousingRoofMaterialOther VARCHAR(100) '$.housingroofmaterialother',
    HousingFloorMaterial VARCHAR(100) '$.housingfloormaterial',
    HousingFloorMaterialOther VARCHAR(100) '$.housingfloormaterialother',
    LivelihoodIncomeSources VARCHAR(100) '$.livelihoodincomesources',
    LivelihoodIncomeSourcesOther VARCHAR(100) '$.livelihoodincomesourcesother',
    LivelihoodMainIncomeSource VARCHAR(100) '$.livelihoodmainincomesource',
    LivelihoodMonthsHhHeadAway VARCHAR(100) '$.livelihoodmonthshhheadaway',
    LivelihoodEngageFishing VARCHAR(100) '$.livelihoodengagefishing',
    AccessToAgricLand VARCHAR(100) '$.accesstoagricland',
    AreaAgricLand VARCHAR(100) '$.areaagricland',
    UnitOfLandMeasure VARCHAR(100) '$.unitoflandmeasure',
    LandTenure VARCHAR(100) '$.landtenure',
    LandTenureOther VARCHAR(100) '$.landtenureother',
    HHMembersOwnNonAgricLand VARCHAR(100) '$.hhmembersownnonagricland',
    HHOwnRealEstate VARCHAR(100) '$.hhownrealestate',
    Cattle VARCHAR(100) '$.cattle',
    GoatsSheep VARCHAR(100) '$.goatssheep',
    Chicken VARCHAR(100) '$.chicken',
    Horses VARCHAR(100) '$.horses',
    Camels VARCHAR(100) '$.camels',
    Donkeys VARCHAR(100) '$.horses',
    AirConditioner VARCHAR(100) '$.airconditioner',
    Refrigerator VARCHAR(100) '$.refrigerator',
    WashingMachine VARCHAR(100) '$.washingmachine',
    CharcoalStove VARCHAR(100) '$.charcoalstove',
    ElectricStove VARCHAR(100) '$.electricstove',
    GasStove VARCHAR(100) '$.gasstove',
    Television VARCHAR(100) '$.television',
    ComputerEquipment VARCHAR(100) '$.computerequipment',
    SatelliteDish VARCHAR(100) '$.satellitedish',
    Generator VARCHAR(100) '$.generator',
    SolarPanel VARCHAR(100) '$.solarpanel',
    Car VARCHAR(100) '$.car',
    Motorcycle VARCHAR(100) '$.motorcycle',
    Truck VARCHAR(100) '$.truck',
    MiniBus VARCHAR(100) '$.minibus',
    Tractor VARCHAR(100) '$.tractor',
    BoatMotorized VARCHAR(100) '$.car',
    AccessToServicesPrimarySchoolNonQuranic VARCHAR(100) '$.accesstoservicesprimaryschoolnonquranic',
    AccessToServicesTimeToReachHealthFacility VARCHAR(100) '$.accesstoservicestimetoreachhealthfacility',
    AccessToServicesFreqMobileClinicVisits VARCHAR(100) '$.accesstoservicesfreqmobileclinicvisits',
    ParentKey VARCHAR(100) '$.parentkey',
    Clean VARCHAR(100) '$.clean',
    RefugeesCountry VARCHAR(100) '$.refugeescountry',
    RefugeesCountryOther VARCHAR(100) '$.refugeescountryother',
    AccessToServicesPrimarySchoolQuranic VARCHAR(100) '$.accesstoservicesprimaryschoolquranic',
    AccessToServicesDistanceHealthFacility VARCHAR(100) '$.accesstoservicesdistancehealthfacility',
    BoatNonMonitorized VARCHAR(100) '$.boatnonmonitorized',
    RaiseLivestock VARCHAR(100) '$.raiselivestock'
        )
) T1

--PROCESS THE VALIDATIONS/ INSERT EXCEPTIONS
INSERT INTO DataValidationExceptions
    (DataValidationRuleId, CrfHouseholdId)
    select 1, t1.Id
    from CrfHouseholds t1
    where ConsentGiven  is null
UNION
    select 2, t1.Id
    from CrfHouseholds t1
    where UniqueIdType  is NULL
UNION
    select 3, t1.Id
    from CrfHouseholds t1
    where UniqueIdType like '%Other%' and UniqueIdTypeOther  is null
UNION
    select 4, t1.Id
    from CrfHouseholds t1
    where UniqueIdNo  is null
UNION
    select 5, t1.Id
    from CrfHouseholds t1
    where state  is NULL
UNION
    select 6, t1.Id
    from CrfHouseholds t1 left join states t2 on t2.name =t1.state
    where t2.id  is NULL
UNION
    select 7, t1.Id
    from CrfHouseholds t1
    where district  is null
UNION
    select 8, t1.Id
    from CrfHouseholds t1 left join districts t2 on t2.name =t1.district
    where t2.id  is null
UNION
    select 9, t1.Id
    from CrfHouseholds t1
    where village  is null
UNION
    select 11, t1.Id
    from CrfHouseholds t1
    where FirstName  is null
UNION
    select 12, t1.Id
    from CrfHouseholds t1
    where SecondName  is null
UNION
    select 13, t1.Id
    from CrfHouseholds t1
    where ThirdName  is null
UNION
    select 14, t1.Id
    from CrfHouseholds t1
    where FourthName  is null
UNION
    select 15, t1.Id
    from CrfHouseholds t1
    where  IsHouseholdMember  is null
UNION
    select 16, t1.Id
    from CrfHouseholds t1
    where IsHouseholdMember ='No' and RelationshipOfApplicant is null
UNION
    select 17, t1.Id
    from CrfHouseholds t1
    where IsHHHead  is null
UNION
    select 18, t1.Id
    from CrfHouseholds t1
    where LEN(MainPhoneNo)<>12
UNION
    select 19, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo  is null
UNION
    select 20, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo='Yes' and LEN(AlternativePhoneNo)<>12
UNION
    select 21, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo='Yes' AND OnwerAlternativePhoneNo IS NULL
UNION
    select 22, t1.Id
    from CrfHouseholds t1
    where  address is null
UNION
    select 23, t1.Id
    from CrfHouseholds t1
    where GpsLocationLatitude  is null or GpsLocationLongitude  is null
UNION
    select 24, t1.Id
    from CrfHouseholds t1
    where t1.NoOfMembersInHH  is null
UNION
    select 25, t1.Id
    from CrfHouseholds t1
    where IsAResident  is null
UNION
    select 26, t1.Id
    from CrfHouseholds t1
    where   IsAResident='Yes' and ResidentPeriod  is null
UNION
    select 27, t1.Id
    from CrfHouseholds t1
    where  HHAnIdpHousehold  is null
UNION
    select 30, t1.Id
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and HHInIdpCamp  is null
UNION
    select 32, t1.Id
    from CrfHouseholds t1
    where t1.HHAnIdpHousehold='No' and t1.HHInHostCommunity  is null
UNION
    select 33, t1.Id
    from CrfHouseholds t1
    where t1.HHAnIdpHousehold='No' and t1.HHReturnee  is null
UNION
    select 35, t1.id
    from CrfHouseholds t1
    where  ReturneeFrom like '%Inside%' and ReturneeState is null
UNION
    select 36, t1.Id
    from CrfHouseholds t1
    where  ReturneeFrom like '%Inside%' and ReturneeDistrict  is null
UNION
    select 38, t1.Id
    from CrfHouseholds t1
    where  ReturneeCountry like '%Other%' and ReturneeCountryOther  is null
UNION
    select 39, t1.Id
    from CrfHouseholds t1
    where HHAnIdpHousehold ='No' and HHReturnee ='No' and RefugeeStatus  is null
UNION
    select 41, t1.Id
    from CrfHouseholds t1
    where  RefugeesCountry='Other' and RefugeesCountryOther  is null
UNION
    select 42, t1.Id
    from CrfHouseholds t1
    where MembersMove  is null
UNION
    select 43, t1.Id
    from CrfHouseholds t1
    where MembersMove= 'Yes' and MovementMonths  is null
UNION
    select 45, t1.Id
    from CrfHouseholds t1
    where HousingHousetype='Other' and t1.HousingHousetypeOther  is null
UNION
    select 47, t1.Id
    from CrfHouseholds t1
    where HousingLivingArrangement='Other' and t1.HousingLivingArrangementOther  is null
UNION
    select 49, t1.Id
    from CrfHouseholds t1
    where HousingDrinkingWaterSource like '%Other%' and HousingDrinkingWaterSourceOther is null
UNION
    select 52, t1.Id
    from CrfHouseholds t1
    where HousingLightingSource='Other' and t1.HousingLightingSourceOther  is null
UNION
    select 54, t1.Id
    from CrfHouseholds t1
    where HousingEnergyCooking='Other' and t1.HousingEnergyCookingOther  is null
UNION
    select 55, t1.Id
    from CrfHouseholds t1
    where  HousingToiletPresent  is null
UNION
    select 57, t1.Id
    from CrfHouseholds t1
    where HousingToiletType  ='Other' and t1.HousingToiletTypeOther  is null
UNION
    select 58, t1.Id
    from CrfHouseholds t1
    where  HousingToiletPresent='Yes' and t1.HousingToiletSharedWithOtherHhs  is null
UNION
    select 60, t1.Id
    from CrfHouseholds t1
    where HousingRooms is null
UNION
    select 62, t1.Id
    from CrfHouseholds t1
    where t1.HousingRoofMaterial ='Other' and t1.HousingRoofMaterialOther  is null
UNION
    select 64, t1.Id
    from CrfHouseholds t1
    where t1.HousingFloorMaterial ='Other' and t1.HousingFloorMaterialOther  is null
UNION
    select 65, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodIncomeSources  is null
UNION
    select 68, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodEngageFishing  is null
UNION
    select 69, t1.Id
    from CrfHouseholds t1
    where t1.AccessToAgricLand  is null
UNION
    select 70, t1.Id
    from CrfHouseholds t1
    where t1.AccessToAgricLand='Yes' and AreaAgricLand is null
UNION
    select 66, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodMainIncomeSource ='Other' and t1.LivelihoodIncomeSourcesOther  is null
UNION
    select 74, t1.Id
    from CrfHouseholds t1
    where  HHMembersOwnNonAgricLand  is null
UNION
    select 75, t1.Id
    from CrfHouseholds t1
    where HHOwnRealEstate  is null
UNION
    select 76, t1.Id
    from CrfHouseholds t1
    where RaiseLivestock  is null
UNION
    select 77, t1.Id
    from CrfHouseholds t1
    where AccessToServicesPrimarySchoolNonQuranic  is null
UNION
    select 78, t1.Id
    from CrfHouseholds t1
    where AccessToServicesPrimarySchoolQuranic  is null
UNION
    select 79, t1.Id
    from CrfHouseholds t1
    where AccessToServicesTimeToReachHealthFacility  is null
UNION
    select 80, t1.Id
    from CrfHouseholds t1
    where AccessToServicesDistanceHealthFacility  is null
UNION
    select 81, t1.Id
    from CrfHouseholds t1
    where  TRY_CAST(AccessToServicesDistanceHealthFacility AS INT) >5 and AccessToServicesFreqMobileClinicVisits  is null
UNION
    select 73, t1.Id
    from CrfHouseholds t1
    where t1.LandTenure  ='Other' and t1.LandTenureOther is null;


---INSERT WITH EXCPTION VALUES
INSERT INTO DataValidationExceptions
    (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 10, t1.Id, t1.village
    from CrfHouseholds t1
        left join GeoViewCommunity  t2 on t2.community  =t1.village and t2.district =t1.district and t2.state =t1.state
    where t2.community  is null
UNION
    select 28, t1.Id, StateIdp
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and StateIdp  is null
UNION
    select 29, t1.Id, DistrictIdp
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and t1.DistrictIdp  is null
UNION
    select 31, t1.Id, t1.IdpCamp
    from CrfHouseholds t1
    where HHInIdpCamp='Yes' and IdpCamp  is null
UNION
    select 183, t1.Id, t1.IdpCamp
    from CrfHouseholds t1
        left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.IdpCamp))
    where HHInIdpCamp='Yes' and IdpCamp  is not null and t2.id  is null
UNION
    select 184, t1.Id, t1.MainPhoneNoOwner
    from CrfHouseholds t1
        left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainPhoneNoOwner))
    where t2.id  is null
UNION
    select 34, t1.Id, ReturneeFrom
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeFrom))
    where HHReturnee='Yes' and t2.id  is null
UNION
    select 37, t1.Id, ReturneeCountry
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeCountry))
    where  ReturneeFrom like '%Outside%' and t2.id is null
UNION
    select 40, t1.Id, RefugeesCountry
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RefugeesCountry))
    where RefugeeStatus= 'Yes' and t2.id is null
UNION
    select 44, t1.Id, t1.HousingHousetype
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingHousetype))
    where t2.id  is null
UNION
    select 46, t1.Id, HousingLivingArrangement
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLivingArrangement))
    where t2.id  is null


---SECOND BATCH OF VALIDATIONS
update CrfHouseholds set HousingDrinkingWaterSource
=LEFT(HousingDrinkingWaterSource, LEN(HousingDrinkingWaterSource) - 1)
 where HousingDrinkingWaterSource like '%,';

INSERT INTO DataValidationExceptions
    (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 48, t1.Id, HousingDrinkingWaterSource
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingDrinkingWaterSource))
    where t2.id  is null
UNION
    select 50, t1.Id, t1.HousingTimeToWaterSource
    from CrfHouseholds t1
        inner join SystemCodeDetails  t3 on t3.description =t1.HousingDrinkingWaterSource
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingTimeToWaterSource))
    where TRY_CAST(t3.OrderNo AS INT) >2 and t2.id  is null
UNION
    select 51, t1.Id, HousingLightingSource
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLightingSource))
    where t2.id  is null
UNION
    select 53, t1.Id, HousingEnergyCooking
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingEnergyCooking))
    where t2.id  is null
UNION
    select 56, t1.Id, HousingToiletType
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingToiletType))
    where t2.Id  is null and HousingToiletPresent='Yes'
UNION
    select 59, t1.Id, HousingHHSharingToilet
    from CrfHouseholds t1
    where  HousingToiletSharedWithOtherHhs='Yes' and t1.HousingHHSharingToilet  is null
UNION
    select 61, t1.Id, t1.HousingRoofMaterial
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingRoofMaterial))
    where t2.id  is null
UNION
    select 63, t1.Id, t1.HousingFloorMaterial
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingFloorMaterial))
    where t2.id  is null;



---THIRD BATCH OF VALIDATIONS
update CrfHouseholds set LivelihoodMainIncomeSource
=LEFT(LivelihoodMainIncomeSource, LEN(LivelihoodMainIncomeSource) - 1)
 where LivelihoodMainIncomeSource like '%,';

INSERT INTO DataValidationExceptions
    (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 67, t1.Id, t1.LivelihoodMainIncomeSource
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LivelihoodMainIncomeSource))
    where t2.Id  is null
UNION
    select 132, t1.Id, t1.LivelihoodMainIncomeSource
    from CrfHouseholds t1
    where (t1.LivelihoodMainIncomeSource not like  '%' OR T1.LivelihoodMainIncomeSource ='%')
UNION
    select 71, t1.Id, t1.UnitOfLandMeasure
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.UnitOfLandMeasure))
    where t1.AccessToAgricLand='Yes' and t2.id  is null
UNION
    select 72, t1.Id, t1.LandTenure
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LandTenure))
    where t1.AccessToAgricLand='Yes' and t2.id  is null
UNION
    select 135, t1.Id, t1.cattle
    from CrfHouseholds t1
    where RaiseLivestock ='No' and cattle is not null
UNION
    select 136, t1.Id, t1.GoatsSheep
    from CrfHouseholds t1
    where RaiseLivestock ='No' and GoatsSheep is not null
UNION
    select 137, t1.Id, t1.Chicken
    from CrfHouseholds t1
    where RaiseLivestock ='No' and Chicken is not null
UNION
    select 138, t1.Id, t1.horses
    from CrfHouseholds t1
    where RaiseLivestock ='No' and horses is not null
UNION
    select 139, t1.Id, t1.camels
    from CrfHouseholds t1
    where RaiseLivestock ='No' and camels is not null
UNION
    select 140, t1.Id, t1.donkeys
    from CrfHouseholds t1
    where RaiseLivestock ='No' and donkeys is not null
UNION
    select 141, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where AirConditioner ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0'
UNION
    select 142, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where refrigerator  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0'
UNION
    select 143, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where WashingMachine  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0'
UNION
    select 144, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where ElectricStove  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','åRechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0'
UNION
    select 145, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where t1.television  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0'
UNION
    select 146, t1.Id, HousingEnergyCooking
    from CrfHouseholds t1
    where t1.GasStove   ='1'
        and HousingEnergyCooking  not in ('Gas','Biogas')
UNION
    select 86, t1.id, UniqueIdType
    from CrfHouseholds t1
    where UniqueIdType =UniqueIdTypeOther
UNION
    SELECT DISTINCT 176, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.MainPhoneNo AND h1.id <> h2.id
UNION
    SELECT DISTINCT 177, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.AlternativePhoneNo AND h1.id <> h2.id
UNION
    SELECT DISTINCT 185, h1.Id, h1.ParentKey
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.ParentKey = h2.ParentKey AND h1.id <> h2.id
UNION
    SELECT DISTINCT 186, h1.Id, h1.ParentKey
    FROM CrfHouseholds h1
        JOIN households h2 ON h2.RefId = h1.ParentKey
UNION
    SELECT DISTINCT 187, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN households h2 ON h1.MainPhoneNo = h2.PhoneNumber;

UPDATE ScopeDataImports  SET WithExceptions=(select COUNT(DISTINCT CrfHouseholdId)
from DataValidationExceptions t1
    INNER JOIN DataValidationRules t2 on t2.Id=t1.DataValidationRuleId
    INNER JOIN CrfHouseholds t3 on t3.Id=t1.CrfHouseholdId
WHERE  T2.TypeId=1 AND T3.ScopeId =@ScopeId)  
where Id=@ScopeId;

UPDATE ScopeDataImports  SET Records=(select COUNT(1)
from CrfHouseholds
WHERE ScopeId=@ScopeId)  WHERE Id=@ScopeId;

IF @@ERROR>0
		BEGIN
    ROLLBACK TRAN
END
		ELSE
		BEGIN
    COMMIT TRAN
    SELECT @ScopeId  as ScopeId
END

SELECT 1 AS Id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE         PROC [dbo].[AddEditIndividualBeneEnrolmentFeedback]
    @UserId VARCHAR(50) ,
    @Records INT,
    @BeneficiariesJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @TargetPlanId int
    DECLARE @FeedBackStatusId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @GenderCode VARCHAR(40)
    DECLARE @GenderId INT
    DECLARE @Id INT
    DECLARE @FeedbackId INT
    DECLARE @FeedbackDetailId INT
    DECLARE @BenefityTypeCode VARCHAR(40)
    DECLARE @BenefityTypeId INT
    DECLARE @HouseholdSRN  VARCHAR(50)
    DECLARE @HouseholdId  VARCHAR(50)
    DECLARE @EnrolmentStatusCode  VARCHAR(50)
    DECLARE @EnrolmentStatusId  INT
    DECLARE @DistrictCode  VARCHAR(50)
    DECLARE @DistrictId INT


    DECLARE @FeedbackResponse TABLE
    (
        HouseholdSrn VARCHAR(50),
        BeneficiaryNo VARCHAR(50),
        [Description] VARCHAR(1000),
        FeedbackId INT NULL,
        DistrictCode VARCHAR(50)
    );

    INSERT INTO @FeedbackResponse
        (HouseholdSrn,BeneficiaryNo,[Description])
    SELECT T1.HouseholdSrn, T1.BeneficiaryNo, '' AS [Description]
    FROM OPENJSON(@BeneficiariesJson)  
           WITH (
              HouseholdSrn  VARCHAR(50) '$.HouseholdSrn',
              BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNo',
              DistrictCode  VARCHAR(50) '$.DistrictCode') T1



    SET @SysCode='FeedbackUpdatesStatus'
    SET @SysDetailCode='Pending'

    SELECT @FeedBackStatusId = T1.Id
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    IF (ISNULL(@BeneficiariesJson,'')='')
	 SET @ErrorMsg='Invalid Beneficiairies Update details, Please Provide valid Beneficiairies Update details in the JSON format'

    SELECT @ProgrammeCode = ProgrammeCode, @HouseholdSRN = Srn, @GenderCode = GenderCode,
        @EnrolmentStatusCode = EnrolmentStatusCode, @DistrictCode = DistrictCode
    FROM OPENJSON(@BeneficiariesJson)  
           WITH (
		      ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              Srn  VARCHAR(50) '$.HouseholdSrn',
              GenderCode  VARCHAR(50) '$.Gender',
              EnrolmentStatusCode  VARCHAR(50) '$.EnrolmentStatusCode',
              DistrictCode  VARCHAR(50) '$.DistrictCode'
			)



    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Household SRN,Household with the give SRN does not Exist')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo'
            )
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN Households T3 ON T2.Srn = T3.Srn
           WHERE T3.Id IS NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Enrolment Status,provided enrolment status does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo, EnrolmentStatus
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                EnrolmentStatus  VARCHAR(50)  '$.EnrolmentStatus'
            )T1 LEFT JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatus = T2.Code AND T2.ParentCode ='EnrolmentStatus'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid District Code ,Provided District Code does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT Srn, BeneficiaryNo, DistrictCode
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                DistrictCode  VARCHAR(50)  '$.DistrictCode'
            )
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN GEOVIEW T3 ON T2.DistrictCode = T3.DistrictCode WHERE T3.DistrictId IS NULL

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Programme Name,provided programme name does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T1.ProgrammeCode
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode  VARCHAR(50) '$.ProgrammeCode'
            ) T1 LEFT JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo



    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Gender Code,provided gender code does not exist in USR')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T1.GenderCode
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                GenderCode VARCHAR(50)  '$.Gender'
            ) T1 LEFT JOIN SystemCodeDetailView T2 ON T1.GenderCode = T2.Code AND T2.ParentCode ='Sex'
        WHERE T2.Code IS NULL
           )T2 ON T1.HouseholdSrn = T2.Srn AND T1.BeneficiaryNo = T2.BeneficiaryNo


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already enrolled in the Programme')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
           )T2 ON T1.HouseholdSrn = T2.Srn
        INNER JOIN Households T3 ON T2.Srn = T3.Srn
        LEFT JOIN HouseholdEnrolments T4 ON T3.Id = T4.HouseholdId AND T2.ProgrammeId = T4.ProgrammeId
           WHERE T4.Id IS NOT NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given SRN Number is already submitted pending approval')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
           )T2 ON T1.HouseholdSrn = T2.Srn
        LEFT JOIN FeedbackUpdateDetails T3 ON T2.Srn = T3.Srn AND T2.ProgrammeId = T3.ProgrammeId
          WHERE T3.Id IS NOT NULL

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given Enrolment Number is already submitted pending approval')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
           )T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN FeedbackUpdateDetails T3 ON T2.BeneficiaryNo = T3.BeneficiaryNo AND T2.ProgrammeId = T3.ProgrammeId
          WHERE T3.Id IS NOT NULL

    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Household with the given Enrollment Number is already submitted as enrolled in the Programme')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.Srn, T1.BeneficiaryNo, T2.Id as ProgrammeId
        FROM OPENJSON(@BeneficiariesJson)  WITH
            (
                Srn  VARCHAR(50)  '$.HouseholdSrn',
                BeneficiaryNo  VARCHAR(50)  '$.BeneficiaryNo',
                ProgrammeCode VARCHAR(50)  '$.ProgrammeCode'
            ) T1 INNER JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
           )T2 ON T1.BeneficiaryNo = T2.BeneficiaryNo
        LEFT JOIN HouseholdEnrolments T4 ON T2.BeneficiaryNo = T4.BeneficiaryNo AND T2.ProgrammeId = T4.ProgrammeId
           WHERE T4.Id IS NOT NULL


    IF EXISTS(SELECT 1
    FROM @FeedbackResponse
    WHERE [Description]<>'')
    BEGIN
        SELECT *
        FROM @FeedbackResponse
        WHERE [Description]<>''
        RETURN
    END


    SELECT @ProgrammeId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Programmes' AND Code = @ProgrammeCode

    SELECT @HouseholdId = Id
    FROM Households
    WHERE Srn = @HouseholdSRN

    SELECT @EnrolmentStatusId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='EnrolmentStatus' AND Code = @EnrolmentStatusCode

    SELECT @DistrictId = DistrictId
    FROM GEOVIEW
    WHERE DistrictCode = @DistrictCode

    SELECT @GenderId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Sex' AND Code = @GenderCode


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    INSERT INTO FeedbackUpdates
        (CreatedById,CreatedOn,RecordsCount,StatusId,[FileName],FilePath,Processed)
    SELECT @UserId, GETDATE(), @Records, @FeedBackStatusId, 'IBR_INDIVIDUAL BENEFICIAIRIES_API_DATA_FEEDBACK_'+CONVERT(VARCHAR,FORMAT(GETDATE(),'yyyyMMddHHmmss')), '', 0 as Processed
    ;

    SET @FeedbackId=SCOPE_IDENTITY();


    INSERT INTO FeedbackUpdateDetails
        (FeedbackUpdateId, ProgrammeId, MemberSrn, Srn,
        FirstName, MiddleName, LastName, FourthName, GeographicalLocation, BenePhoneNumber,
        BeneficiaryNo, RegistrationDate, EnrolmentDate, GenderId,EnrolmentStatusId,DistrictId,
        DateofBirth, IsPersonwDisability, IsHouseholdHead, BiometricID,ProcessResult)
    SELECT
        @FeedbackId,
        @ProgrammeId,
        T1.MemberSrn,
        T1.HouseholdSrn,
        T1.FirstName,
        T1.MiddleName,
        T1.LastName,
        T1.FourthName,
        T1.GeographicalLocation,
        T1.BenePhoneNumber,
        T1.BeneficiaryNo,
        TRY_CONVERT(date, T1.RegistrationDate, 103) as RegistrationDate,
        TRY_CONVERT(date, T1.EnrolmentDate, 103) as EnrolmentDate,
        @GenderId,
        T1.EnrolmentStatusId,
        @DistrictId,
        T1.DateofBirth,
        T1.IsPersonwDisability,
        T1.IsHouseholdHead,
        T1.BiometricID,
        0 as ProcessResult
    FROM
        (
    SELECT T1.*, T2.Id as EnrolmentStatusId
        FROM OPENJSON(@BeneficiariesJson) 
    WITH (
        HouseholdSrn VARCHAR(50) '$.HouseholdSrn',
        MemberSrn VARCHAR(50) '$.MemberSrn',
        FirstName VARCHAR(50) '$.FirstName',
        MiddleName VARCHAR(50) '$.MiddleName',
        LastName VARCHAR(50) '$.LastName',
        FourthName VARCHAR(50) '$.FourthName',
        GeographicalLocation VARCHAR(50) '$.GeographicalLocation',
        ProgrammeCode VARCHAR(50) '$.ProgrammeCode',
        BenePhoneNumber VARCHAR(50) '$.BenePhoneNumber',
        BeneficiaryNo VARCHAR(50) '$.BeneficiaryNo',
        RegistrationDate DATETIME '$.RegistrationDate',
        EnrolmentDate DATETIME '$.EnrolmentDate',
        DateofBirth DATETIME '$.DateofBirth',
        IsPersonwDisability BIT '$.IsPersonwDisability',
        IsHouseholdHead BIT '$.IsHouseholdHead',
        BiometricID  VARCHAR(50) '$.BiometricID',
        EnrolmentStatusCode  VARCHAR(50) '$.EnrolmentStatus'
    ) T1
            INNER JOIN SystemCodeDetailView T2 ON T1.EnrolmentStatusCode = T2.Code AND T2.ParentCode ='EnrolmentStatus'
    
) T1

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @FeedbackId  as FeedbackId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE       PROC  [dbo].[AddEditScopeDataImports]
    @UserId VARCHAR(150),
    @FileTypeId INT,
    @CRFVersion VARCHAR(50),
    @Phase VARCHAR(50)
AS

DECLARE @StatusId INT;
DECLARE @ErrorMsg varchar(128);
DECLARE @SystemCode VARCHAR(50), @SystemCodeDetail VARCHAR(50);
DECLARE @HouseholdsImport VARCHAR(50), @MembersImport VARCHAR(50);
BEGIN

    SET @SystemCode ='FeedbackUpdatesStatus';
    SET @SystemCodeDetail ='Pending'
    SELECT @StatusId =  T1.Id
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail

    IF NOT EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE Id= @UserId)    
 SET @ErrorMsg = 'The user performing this function is invalid, does not exist or is disabled in system'


    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    IF NOT EXISTS(SELECT 1
    FROM ScopeDataImports
    WHERE FileTypeId = @FileTypeId)
BEGIN
        INSERT INTO ScopeDataImports
            (FileTypeId,StatusId,CreatedById,CreatedOn,CRFVersion,Phase)
        SELECT @FileTypeId, @StatusId, @UserId, GetDate(), @CRFVersion, @Phase
    END
ELSE
BEGIN
        UPDATE T1 SET
  T1.FileTypeId =@FileTypeId,
  T1.ModifiedById=@UserId,
  T1.ModifiedOn=GETDATE(),
  T1.StatusId=@StatusId,
  T1.CRFVersion=@CRFVersion,
  T1.Phase =@Phase
   FROM ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId
    END


    SET @SystemCode ='Import Type';
    SET @SystemCodeDetail ='Households'
    IF EXISTS(SELECT 1
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
BEGIN
        DELETE T1 FROM DataValidationExceptions T1
            INNER JOIN DataValidationRules T2 ON T1.DataValidationRuleId = T2.Id
  WHERE T2.TypeId = 1;
        DELETE T1 FROM CrfHouseholds  T1
    END

    SET @SystemCode ='Import Type';
    SET @SystemCodeDetail ='Household Members'
    IF EXISTS(SELECT 1
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
BEGIN
        DELETE T1 FROM DataValidationExceptions T1
            INNER JOIN DataValidationRules T2 ON T1.DataValidationRuleId = T2.Id
  WHERE T2.TypeId = 2;
        DELETE T1 FROM CrfHouseholdMembers  T1
    END


    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        RETURN 1;
    END

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create     PROC [dbo].[ApproveCommunityValidation]
    @UserId VARCHAR(100),
    @Id INT

AS
DECLARE
@StatusId INT,
@PendingStatusId INT,
@ApprovedStatusId INT,
@CStatusId INT;
BEGIN
    SET @StatusId =(select Id
    from SystemCodeDetailView
    where ParentCode='HRS' AND code='USRH');
    SET @PendingStatusId =(select Id
    from SystemCodeDetailView
    where ParentCode='CVS' AND code='Pending');
    SET @ApprovedStatusId =(select Id
    from SystemCodeDetailView
    where ParentCode='CVS' AND code='Approved');

    UPDATE CommunityValidationListDetails 
set StatusId=@ApprovedStatusId
,ActionedOn=GETDATE()
,ActionedById=@UserId
where CommunityValidationListId=@Id and StatusId=@PendingStatusId;

    UPDATE households
SET StatusId=@StatusId
FROM CommunityValidationListDetails t2
WHERE t2.CommunityValidationListId=@Id and households.Id=t2.HouseholdId

    INSERT INTO UsrHouseholds
        (CommunityValidationListId, HouseholdId, WelfareScore)
    SELECT @Id, t1.HouseholdId, t2.WelfareScore
    FROM CommunityValidationListDetails t1
        INNER JOIN households t2 on t2.id=t1.HouseholdId
    where t1.CommunityValidationListId=@Id and t1.StatusId=@ApprovedStatusId;

    RETURN @Id;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ApproveDataRequest]
    @Id INT,
    @StatusId INT,
    @WelfareScoreExpressionId INT,
    @WelfareScore VARCHAR(50),
    @WelfareScore2 VARCHAR(50),
    @TargetHouseholds VARCHAR(50),
    @ApprovalNotes VARCHAR(250),
    @StatusChangedById VARCHAR(50),
    @CRFFormatTypeId VARCHAR (50),
    @SelectedColumns NVARCHAR(MAX)
AS

DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @WelfareScoreExpressionCode VARCHAR(50)
DECLARE @UserId VARCHAR(50)
DECLARE @StatusCode VARCHAR(50) ='USRH'
DECLARE @PartnerId INT
DECLARE @ExcludeHouseholds VARCHAR(50)

IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @StatusChangedById) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'
  
  ELSE IF NOT  EXISTS(SELECT 1
FROM DataRequests
WHERE  Id = @Id) 
	SET @ErrorMsg='Invalid Data Request ,The Data Request does not exist in the system'
  
  ELSE IF NOT  EXISTS(SELECT 1
FROM SystemCodeDetailView
WHERE  Id = @StatusId) 
	SET @ErrorMsg='Invalid Data Request  Status,The Request Status does not exist in the system'


IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END

BEGIN TRAN

UPDATE DataRequests
SET 
    WelfareScore = CASE WHEN @WelfareScore IS NOT NULL THEN @WelfareScore ELSE WelfareScore END,
    WelfareScore2 = CASE WHEN @WelfareScore2 IS NOT NULL THEN @WelfareScore2 ELSE WelfareScore2 END,
    CRFFormatTypeId = CASE WHEN @CRFFormatTypeId IS NOT NULL THEN @CRFFormatTypeId ELSE @CRFFormatTypeId END,
    WelfareScoreExpressionId = CASE WHEN @WelfareScoreExpressionId IS NOT NULL THEN @WelfareScoreExpressionId ELSE WelfareScoreExpressionId END,
    TargetHouseholds = CASE WHEN @TargetHouseholds IS NOT NULL THEN @TargetHouseholds ELSE TargetHouseholds END
WHERE 
    Id = @Id
    AND (@WelfareScore IS NOT NULL OR @WelfareScore2 IS NOT NULL OR @WelfareScoreExpressionId IS NOT NULL OR @CRFFormatTypeId
IS NOT NULL OR @TargetHouseholds IS NOT NULL);



--Pre-Populate the Data
DECLARE @SQL NVARCHAR(MAX) = '
    WITH FilteredHouseholds AS (
    SELECT DISTINCT T1.*
    FROM DataRequestHouseholdQueryView T1
    INNER JOIN HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
    INNER JOIN HouseholdServices T13 ON T1.HouseholdId = T13.HouseholdId
    INNER JOIN GeoViewCommunity T3 ON T1.CommunityId = T3.CommunityId
    LEFT JOIN HouseholdMembers T6 ON T1.HouseholdId = T6.HouseholdId
    LEFT JOIN SystemCodeDetailView T7 ON T6.RelationshipId = T7.Id
    LEFT JOIN SystemCodeDetailView T8 ON T6.SexId = T8.Id
    LEFT JOIN SystemCodeDetailView T9 ON T6.IdentityTypeId = T9.Id
    LEFT JOIN
        (SELECT T1.HouseholdId, SUM(DISTINCT T1.AssetNumber) AS AssetNumber
        FROM HouseholdAssets T1
                INNER JOIN SystemCodeDetailView T2 ON T1.AssetTypeId = T2.Id
        WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Livestock''  GROUP BY T1.HouseholdId) T11 ON T1.HouseholdId = T11.HouseholdId
    LEFT JOIN
        (SELECT T1.HouseholdId, T1.AssetId, SUM(DISTINCT T1.AssetNumber) AS AssetNumber
        FROM HouseholdAssets T1
                INNER JOIN SystemCodeDetailView T2 ON T1.AssetId = T2.Id
        WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Durable''  GROUP BY T1.HouseholdId,T1.AssetId) T12 ON T1.HouseholdId = T12.HouseholdId
        LEFT JOIN HouseholdIncomes T14 ON T1.HouseholdId = T14.HouseholdId
    WHERE 1=1 AND T1.HouseholdStatus=''' + @StatusCode + ''' AND ';

DECLARE @StatesIdList VARCHAR(MAX),@DistrictsIdList  VARCHAR(MAX),@RegionsIdList VARCHAR(MAX),@CommunitiesList VARCHAR(MAX);

--States
SELECT @StatesIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'StatesId' AND DataRequestId = @Id;

SET @StatesIdList = REPLACE(REPLACE(REPLACE(@StatesIdList, '[', ''), ']', ''), '''', '');

---Districts
SELECT @DistrictsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'DistrictsId' AND DataRequestId = @Id;

SET @DistrictsIdList = REPLACE(REPLACE(REPLACE(@DistrictsIdList, '[', ''), ']', ''), '''', '');


--Regions
SELECT @RegionsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'RegionsId' AND DataRequestId = @Id;

SET @RegionsIdList = REPLACE(REPLACE(REPLACE(@RegionsIdList, '[', ''), ']', ''), '''', '');

--Communities
SELECT @CommunitiesList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'CommunitiesId' AND DataRequestId = @Id;

SET @CommunitiesList = REPLACE(REPLACE(REPLACE(@CommunitiesList, '[', ''), ']', ''), '''', '');

--Add dynamic filters based on DataRequestDetails table
SET @SQL = @SQL + STUFF((
    SELECT ' AND ' +
        CASE
            WHEN DataField = 'StatesId' THEN 'T3.StateId IN(' + @StatesIdList + ')'
            WHEN DataField = 'RegionsId' THEN 'T3.RegionId IN(' + @RegionsIdList + ')'
            WHEN DataField = 'DistrictsId' THEN 'T3.DistrictId IN(' + @DistrictsIdList + ')'
            WHEN DataField= 'CommunitiesId' THEN 'T3.CommunityId IN(' + @CommunitiesList + ')'
            WHEN DataField = 'IdentityTypeId' THEN 'T6.IdentityTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SexId' THEN 'T6.SexId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'RelationshipId' THEN 'T6.RelationshipId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsMotherResidentId' THEN 'T6.IsMotherResidentId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsFatherResidentId' THEN 'T6.IsFatherResidentId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsAttendingSchoolId' THEN 'T6.IsAttendingSchoolId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsPregnantId' THEN 'T6.IsPregnantId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasDisabilityId' THEN 'T6.HasDisabilityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MaritalStatusId' THEN 'T6.MaritalStatusId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MemberCanWriteId' THEN 'T6.MemberCanWriteId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasWorkedInMonthId' THEN 'T6.HasWorkedInMonthId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MonthMainActivityId' THEN 'T6.MonthMainActivityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasChronicIllnessId' THEN 'T6.HasChronicIllnessId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsMalnutritionedId' THEN 'T6.IsMalnutritionedId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasHealthInsuranceId' THEN 'T6.HasHealthInsuranceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'CurrentSchoolLevelId' THEN 'T6.CurrentSchoolLevelId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsJobSearchingId' THEN 'T6.IsJobSearchingId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SectorId' THEN 'T6.SectorId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HouseTypeId' THEN 'T2.HouseTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'NumberOfRooms' THEN 'T2.NumberOfRooms = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsIdpHouseholdId' THEN 'T2.IsIdpHouseholdId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsNonIdpLivingAroundCampId' THEN 'T2.IsNonIdpLivingAroundCampId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ChangeLivingArrangementId' THEN 'T2.ChangeLivingArrangementId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ToiletFacilitySharedBy' THEN 'T2.ToiletFacilitySharedBy = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'WaterSourceId' THEN 'T2.WaterSourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ElectricitySourceId' THEN 'T2.ElectricitySourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'EnergySourceId' THEN 'T2.EnergySourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasToiletFacilityId' THEN 'T2.HasToiletFacilityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ToiletId' THEN 'T2.ToiletId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasLandAccessId' THEN 'T2.HasLandAccessId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasLivestockId' THEN 'T11.Id IS NOT NULL AND T11.AssetNumber > 0'
            WHEN DataField = 'DurableGoodId' THEN 'T12.Id IS NOT NULL AND T12.AssetNumber > 0'
            WHEN DataField = 'TypeOfDurableGood' THEN ' T12.Id IS NOT AND T12.AssetId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SourceOfIncomeId' THEN ' T14.Id IS NOT NULL AND T14.AssetId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HealthFacilityTravelTimeId' THEN ' T13.HealthFacilityTravelTimeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'PrimarySchoolNearbyId' THEN ' T13.PrimarySchoolNearbyId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'QuranicSchoolNearById' THEN ' T13.QuranicSchoolNearById = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HealthFacilityDistance' THEN ' T13.HealthFacilityDistance = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ClinicFrequencyId' THEN ' T13.ClinicFrequencyId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'Age' THEN 'EXISTS (
                SELECT 1 
                FROM HouseholdMembers HM
                WHERE HM.HouseholdId = T1.HouseholdId 
                AND HM.Age <= ' + QUOTENAME(DataValueOne, '''') + '
            )'
            -- Add additional cases as needed
            ELSE '1 = 1' -- default case to handle unexpected DataField values
        END

FROM DataRequestDetails
WHERE DataRequestId = @Id
FOR XML PATH(''), TYPE
).value('.', 'NVARCHAR(MAX)'), 1, 5, '')
-- Remove the leading ' AND '

--Check for 'TotalHouseholds' and set the limit
DECLARE @TotalHouseholds INT;
SET @TotalHouseholds = (
SELECT TOP 1
    CAST(DataValueOne AS INT)
FROM DataRequestDetails
WHERE DataField = 'TargetHouseholds' AND DataRequestId = @Id);

--Check the Expression Code
SELECT @WelfareScoreExpressionCode = T2.Code
FROM DataRequests T1
    INNER JOIN SystemCodeDetailView T2 ON T1.WelfareScoreExpressionId = T2.Id
WHERE T1.Id = @Id

SELECT @WelfareScore = T1.WelfareScore, @WelfareScore2 =T1.WelfareScore2, @PartnerId = T1.PartnerId
FROM DataRequests T1
WHERE T1.Id=@Id

IF @WelfareScoreExpressionCode IS NOT NULL AND @WelfareScoreExpressionCode ='BETWEEN'
BEGIN
    SET @SQL = @SQL + ' AND T1.WelfareScore' + @WelfareScoreExpressionCode +' '+@WelfareScore +' AND '+@WelfareScore2 +'';
END
ELSE 
BEGIN
    IF @WelfareScore IS NOT NULL
   SET @SQL = @SQL + ' AND T1.WelfareScore ' + @WelfareScoreExpressionCode+''+@WelfareScore+'';
END

-- Exclude the households that have already been shared
select @ExcludeHouseholds = T2.Code
from DataRequests T1
    INNER JOIN SystemCodeDetailView T2 ON T1.ExludePreviousHouseholdsId = T2.Id
WHERE T2.ParentCode='BA' AND T1.Id = @Id

IF @ExcludeHouseholds IS NOT NULL AND @ExcludeHouseholds ='Yes'
SET @SQL = @SQL + ' AND T1.HouseholdId NOT IN (
    SELECT HouseholdId
    FROM DataRequestHouseholds T1
    INNER JOIN  DataRequests T2 ON T1.DataRequestId = T2.Id  
    WHERE T2.PartnerId = ' + CAST(@PartnerId AS NVARCHAR) + '
)';


-- Apply the limit if specified
IF @TotalHouseholds IS NOT NULL
BEGIN
    SET @SQL = @SQL + ') 
    INSERT INTO DataRequestHouseholds (HouseholdId,DataRequestId)
    SELECT TOP ' + CAST(@TotalHouseholds AS NVARCHAR) + ' HouseholdId, '+CAST(@Id AS NVARCHAR)+ ' AS DataRequestId 
    FROM FilteredHouseholds ORDER BY WelfareScore';
END
ELSE
BEGIN
    SET @SQL = @SQL + ') 
INSERT INTO DataRequestHouseholds (HouseholdId,DataRequestId)
SELECT HouseholdId,'+ CAST(@Id AS NVARCHAR) +' FROM FilteredHouseholds ORDER BY WelfareScore';
END

EXEC sp_executesql @SQL;

UPDATE DataRequests
    SET 
        StatusId=@StatusId,
        DateStatusChanged = GETDATE(),
        StatusChangeRemarks = @ApprovalNotes,
        StatusChangedById =@StatusChangedById,
        Processed=1,
        DateProcessed = GETDATE(),
        DataRequestCode = RIGHT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''), 8)
    WHERE Id = @Id;


-- Update DataRequestFields 
IF @SelectedColumns IS NOT NULL AND LEN(@SelectedColumns) > 0
    BEGIN
    UPDATE DataRequestFields SET IsAllowed = 1 
        WHERE DataRequestId = @Id AND Id IN (SELECT value
        FROM STRING_SPLIT(@SelectedColumns, ','))

END

IF @@ERROR>0
BEGIN
    ROLLBACK TRAN
END
ELSE
BEGIN
    COMMIT TRAN
    SELECT @Id AS DataRequestId, 'Success' AS [Description]
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[ApproveEnumerator]
    @UserId VARCHAR(50),
    @ApprovedById VARCHAR(50)
AS
BEGIN
    UPDATE AspNetUsers
    SET IsApproved = 1,
        ApprovedById = @ApprovedById,
        ApprovedOn = GETDATE()
    WHERE Id = @UserId;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROCEDURE [dbo].[ApproveFeedBackUpdates]
    @Id INT,
    @StatusId INT,
    @ApprovalNotes VARCHAR(250),
    @ApprovedById VARCHAR(50)
AS
DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @UserId VARCHAR(50)


IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @ApprovedById) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'
  
  ELSE IF NOT  EXISTS(SELECT 1
FROM FeedbackUpdates
WHERE  Id = @Id) 
	SET @ErrorMsg='Invalid Feedback Update,The Feedback Update does not exist in the system'
  
  ELSE IF NOT  EXISTS(SELECT 1
FROM SystemCodeDetailView
WHERE  Id = @StatusId) 
	SET @ErrorMsg='Invalid Feedback Update Status,The Feedback Update Status does not exist in the system'


IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END

BEGIN TRAN
UPDATE FeedbackUpdates
    SET 
        StatusId = @StatusId,
        DateStatusChanged = GETDATE(),
        StatusChangeRemarks = @ApprovalNotes,
        StatusChangedById = @ApprovedById
    WHERE Id = @Id;



IF EXISTS(SELECT 1
FROM HouseholdEnrolments T1
    INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
    INNER JOIN FeedbackUpdateDetails T3 ON T2.Srn = T3.Srn AND T1.ProgrammeId = T3.ProgrammeId
        AND T1.BeneficiaryNo = T3.BeneficiaryNo)
BEGIN
    UPDATE T4
SET 
    EnrolmentDate = T2.EnrolmentDate,
    FirstName = T1.FirstName,
    LastName = T1.LastName,
    MiddleName = T1.MiddleName,
    FourthName = T1.OtherNames,
    BenePhoneNumber = T2.BenePhoneNumber,
    GeographicalLocation = T2.GeographicalLocation,
    RegistrationDate = GETDATE(), 
    ProgrammeId = T2.ProgrammeId,
    FeedbackUpdateDetailId = T2.Id,
    GenderId = T2.GenderId,
    BeneficiaryNo = T2.BeneficiaryNo,
    DateofBirth = T2.DateofBirth,
    IsHouseholdHead = T1.IsApplicantHeadId,
    IsPersonwDisability = T2.IsPersonwDisability,
    EnrolmentStatusId = T2.EnrolmentStatusId,
    DistrictId = T2.DistrictId,
    BiometricID = T2.BiometricID,
    ModifiedOn = GETDATE(),
    ModifiedById = @ApprovedById
FROM HouseholdEnrolments T4
        INNER JOIN Households T1 ON T4.HouseholdId = T1.Id
        INNER JOIN FeedbackUpdateDetails T2 ON T2.Srn = T1.Srn
        INNER JOIN FeedbackUpdates T3 ON T3.Id = T2.FeedbackUpdateId
WHERE T4.ProgrammeId = T2.ProgrammeId AND T4.BeneficiaryNo = T2.BeneficiaryNo AND T1.Srn= T2.Srn

    UPDATE T5
SET 
    BenefitName = T1.BenefitName,
    DateReceived = T1.DateReceived,
    Amount = T1.Amount,
    BenefitTypeId = T1.BenefitTypeId
FROM HouseholdEnrolmentDetails T5
        INNER JOIN HouseholdEnrolments T4 ON T5.HouseholdEnrolmentId = T4.Id
        INNER JOIN FeedbackUpdateDetails T2 ON T4.FeedbackUpdateDetailId = T2.Id
        INNER JOIN FeedbackUpdates T3 ON T3.Id = T2.FeedbackUpdateId
        INNER JOIN FeedBackBenefits T1 ON T1.DetailId = T2.Id
        WHERE T4.ProgrammeId = T2.ProgrammeId AND T4.BeneficiaryNo = T2.BeneficiaryNo

END



BEGIN
    --Insert to Enrollment Table
    INSERT INTO HouseholdEnrolments
        (HouseholdId,EnrolmentDate,FirstName,LastName,MiddleName,FourthName,BenePhoneNumber,GeographicalLocation,RegistrationDate,ProgrammeId,FeedbackUpdateDetailId,CreatedOn,CreatedById,GenderId,BeneficiaryNo
        ,DateofBirth,IsHouseholdHead,IsPersonwDisability,EnrolmentStatusId,DistrictId,BiometricID)
    SELECT T1.Id, T2.EnrolmentDate, T1.FirstName, T1.LastName, T1.MiddleName, T1.OtherNames, T2.BenePhoneNumber, t2.GeographicalLocation, T1.CreatedOn, T2.ProgrammeId, T2.Id, GETDATE(), @ApprovedById, T2.GenderId, T2.BeneficiaryNo,
        T2.DateofBirth, t1.IsApplicantHeadId, T2.IsPersonwDisability, T2.EnrolmentStatusId, T2.DistrictId, T2.BiometricID
    FROM Households T1
        INNER JOIN FeedbackUpdateDetails T2 ON T2.Srn = T1.Srn
        INNER JOIN FeedbackUpdates T3 ON T3.Id = T2.FeedbackUpdateId
        LEFT JOIN HouseholdEnrolments T4 ON T4.HouseholdId = T1.Id AND T4.ProgrammeId = T2.ProgrammeId AND T4.BeneficiaryNo = T2.BeneficiaryNo
    WHERE T3.Id = @Id AND T3.Processed = 0 AND T4.Id IS NULL


    INSERT HouseholdEnrolmentDetails
        (HouseholdEnrolmentId,BenefitName,DateReceived,Amount,BenefitTypeId)
    SELECT T4.Id, T1.BenefitName, T1.DateReceived, T1.Amount, T1.BenefitTypeId
    FROM FeedBackBenefits T1
        INNER JOIN FeedbackUpdateDetails T2 ON T1.DetailId = T2.Id
        INNER JOIN FeedbackUpdates T3 ON T3.Id = T2.FeedbackUpdateId
        INNER JOIN HouseholdEnrolments T4 ON T4.FeedbackUpdateDetailId = T2.Id
        LEFT JOIN HouseholdEnrolmentDetails T5 ON T4.Id = T5.HouseholdEnrolmentId
    WHERE T3.Id = @Id AND T3.Processed = 0 AND T5.Id IS NULL


END
UPDATE FeedbackUpdates
    SET 
        Processed=1,
        DateProcessed = GETDATE(),
        ModifiedById =@UserId,
        ModifiedOn = GETDATE()
    WHERE Id = @Id;

IF @@ERROR>0
		BEGIN
    ROLLBACK TRAN
END
		ELSE
		BEGIN
    COMMIT TRAN
    SELECT @Id AS FeedbackId, 'Success' AS [Description]
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[ApproveHousehold]
    @Id INT,
    @StatusId INT,
    @RejectionReasonId INT =NULL,
    @OtherRejectionReason VARCHAR(250),
    @ApprovalNotes VARCHAR(250),
    @ApprovedById VARCHAR(50)
AS
BEGIN
    UPDATE Households
    SET 
        StatusId = @StatusId,
        RejectionReasonId = @RejectionReasonId,
        OtherRejectionReason = @OtherRejectionReason,
        ApprovalNotes = @ApprovalNotes,
        ApprovedOn = GETDATE(),
        ApprovedById = @ApprovedById
    WHERE 
        Id = @Id;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROCEDURE [dbo].[CheckCRFHouseholdMembers]
    @UserId VARCHAR(150),
    @Id INT,
    @EffectiveDate DATETIME = NULL
AS
DECLARE @StatusId INT,@ReasonId INT
BEGIN

    UPDATE ScopeDataImports  set Records=0, WithExceptions=0  where Id=@Id;



    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
    SELECT
        82,
        t2.Id,
        t1.NoOfMembersInHH
    FROM
        CrfHouseholds t1
        INNER JOIN
        CrfHouseholdMembers t2
        ON t2.ParentKey = t1.ParentKey
    GROUP BY
    t1.NoOfMembersInHH,
    t2.Id
    HAVING
    t1.NoOfMembersInHH <> COUNT(t2.Id);



    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 84, t1.Id
    from CrfHouseholdMembers t1
    where FirstMemberName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 85, t1.Id
    from CrfHouseholdMembers t1
    where SecondMemberName  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 87, t1.Id
    from CrfHouseholdMembers t1
    where ThirdMemberName  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 88, t1.Id
    from CrfHouseholdMembers t1
    where FourthMemberName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 89, t1.Id
    from CrfHouseholdMembers t1
    where RelationshipToHoH like '%Self%' and HoHMother1stName  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 90, t1.Id
    from CrfHouseholdMembers t1
    where RelationshipToHoH like '%Self%' and HoHMother2ndName  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 86, t1.Id, OtherIdTypeOther
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.OtherIdTypeOther));

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 91, t1.Id
    from CrfHouseholdMembers t1
    where RelationshipToHoH like '%Self%' and HoHMother3rdName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 92, t1.Id
    from CrfHouseholdMembers t1
    where RelationshipToHoH like '%Self%' and HoHMother4thName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 93, t1.Id
    from CrfHouseholdMembers t1
    where  sex  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 94, t1.Id
    from CrfHouseholdMembers t1
    where KnowExactAge ='Yes' and LEN(DateOfBirth)=0;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 95, t1.Id
    from CrfHouseholdMembers t1
    where KnowExactAge ='No'
        and (TRY_CAST(t1.AgeYears AS INT) is null or TRY_CAST(t1.AgeYears AS INT) =0) and AgeInMonthsLessThan1Yr IS null;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 96, t1.id
    from CrfHouseholdMembers t1
    where  KnowExactAge ='No' and BirthMonth is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 97, t1.Id
    from CrfHouseholdMembers t1
    where  AgeYears='0.0' and LEN(AgeInMonthsLessThan1Yr)=0;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 98, t1.Id, t1.RelationshipToHoH
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.[Description])) = TRIM(LOWER(t1.RelationshipToHoH))
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 99, t1.Id
    from CrfHouseholdMembers t1
    where RelationshipToHoH='Other'
        and RelationshipToHoHOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 100, t1.Id, MotherResidesInHH
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.MotherResidesInHH))
    where t2.id  is null or MotherResidesInHH  is null;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 101, t1.Id
    from CrfHouseholdMembers t1
    where MotherResidesInHH='Yes' and SerialNumberMother is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 102, t1.Id, FatherResidesInHH
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))
    where t2.Id  is null or FatherResidesInHH  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 103, t1.Id
    from CrfHouseholdMembers t1
    where  FatherResidesInHH='Yes' and SerialNumberFather  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 101, t1.Id
    from CrfHouseholdMembers t1
    where MotherResidesInHH='Yes' and SerialNumberMother is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 102, t1.Id, FatherResidesInHH
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))
    where t2.Id  is null or FatherResidesInHH  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 103, t1.Id
    from CrfHouseholdMembers t1
    where  FatherResidesInHH='Yes' and SerialNumberFather  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 104, t1.Id, t1.MaritalStatus
    from CrfHouseholdMembers t1
    where (( t1.AgeYears >=12)) and t1.MaritalStatus  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 182, t1.Id, t1.MaritalStatus
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MaritalStatus))
    where ((t1.AgeYears >=12)) and t1.MaritalStatus is not null and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 105, t1.Id, t1.AgeYears
    from CrfHouseholdMembers t1
    where sex ='Female'
        and ((t1.AgeYears between 12 and 49))
        and pregnant  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 106, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
((t1.AgeYears not between 12 and 49)  )
        and pregnant is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 107, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where sex ='Female'
        and ((t1.AgeYears between 12 and 49) )
        and lactating  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 108, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears not between 12 and 49) )
        and lactating is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 109, t1.Id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears >=5) )
        and t1.CanRead  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 110, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
((t1.AgeYears <5) )
        and LEN(t1.CanRead)>1;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 111, t1.Id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears >=5)  )
        and t1.CanWrite  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 112, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears <5) )
        and LEN(t1.CanWrite)>1;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 113, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears >=3)  )
        and t1.SchoolingCurrently  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 114, t1.id, AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears <3) )
        and t1.SchoolingCurrently is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 115, t1.id, LevelOfSchooling
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.LevelOfSchooling))
    where t1.SchoolingCurrently='Yes' and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 116, t1.Id
    from CrfHouseholdMembers t1
    where SchoolingCurrently='No' and SchooledBefore  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 117, t1.id, HighestEducation
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HighestEducation))
    where SchooledBefore ='Yes' and t2.id  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 118, t1.id
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears <5) or t1.pregnant='Yes' or t1.lactating ='Yes')
        and t1.malnutrition  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 119, t1.id
    from CrfHouseholdMembers t1
    where malnutrition='Yes' and treatment  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 120, t1.id
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears <5) or t1.pregnant='Yes')
        and t1.vaccination  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 133, t1.id
    from CrfHouseholdMembers t1
    where ((TRY_CAST(t1.AgeYears AS INT) <5) AND t1.pregnant<>'NO')
        and t1.vaccination  is not null;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 121, t1.Id
    from CrfHouseholdMembers t1
    where 
 (t1.pregnant='Yes' or T1.lactating ='Yes')
        and t1.PreNatalCare  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 134, t1.Id
    from CrfHouseholdMembers t1
    where 
 (t1.pregnant='No' and T1.lactating='No')
        and t1.PreNatalCare  is NOT null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 122, t1.Id
    from CrfHouseholdMembers t1
    where  disability  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 123, t1.Id
    from CrfHouseholdMembers t1
    where ChronicIllness  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 124, t1.id
    from CrfHouseholdMembers t1
    where HealthInsurance  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 125, t1.Id, AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears >=10)  )
        and t1.WorkedLast7Days  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 126, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where 
 ((t1.AgeYears <10)  )
        and t1.WorkedLast7Days  is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 127, t1.id, MainActivityLast7Days
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainActivityLast7Days))
    where WorkedLast7Days ='Yes' and t2.id  is null;


    WITH
        x
        AS
        (
            SELECT
                t1.id,
                value AS AgricultureType
            FROM
                CrfHouseholdMembers t1
    CROSS APPLY 
        STRING_SPLIT(t1.AgricultureTypes, ';')
        )


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
    SELECT
        158,
        x.id,
        x.AgricultureType
    FROM
        x
        LEFT JOIN
        SystemCodeDetailView t2
        ON t2.ParentCode = 'AgricultureActivities'
            AND trim(t2.description) = trim(x.AgricultureType)
    WHERE 
     LTRIM(RTRIM(x.AgricultureType)) IS NOT NULL
        AND t2.id IS NULL;



    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 128, t1.id, SectorLast7Days
    from CrfHouseholdMembers t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.SectorLast7Days))
    where WorkedLast7Days ='Yes' and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 129, t1.Id
    from CrfHouseholdMembers t1
    where SectorLast7Days like '%Other%' and SectorLast7DaysOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 130, t1.Id
    from CrfHouseholdMembers t1
    where SectorLast7Days like '%Agriculture%' and AgricultureTypes  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 131, t1.Id
    from CrfHouseholdMembers t1
    where WorkedLast7Days ='No' and WillingToWorkLast7Days  is null;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 147, t1.Id, RelationshipToHoH
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
    where MemberSerialNo  ='1' and t2.[Description] not like '%Self%';

    /*
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdId)
SELECT 148,t2.Id  from CrfHouseholdMembers t1 
inner join CrfHouseholds t2 on t2.ParentKey =t1.ParentKey 
group by MemberSerialNo,t2.id 
having count(*) >1;
*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 149, t1.Id,
        COALESCE(t1.HoHMother1stName,'') +' '+ COALESCE(t1.HoHMother2ndName,'') +' '+ COALESCE(t1.HoHMother3rdName,'') +' '+ COALESCE(t1.HoHMother4thName,'')
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
    where t2.[Description] not like '%Self%' and (HoHMother1stName is not null or HoHMother2ndName is not null or HoHMother3rdName is not null or HoHMother4thName is not null);


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 150, t1.Id, RelationshipToHoH
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))
        inner join CrfHouseholds t3 on t3.ParentKey  =t1.ParentKey and t3.SerialNoInIndividualsSheet=t1.MemberSerialNo
    where t3.IsHHHead  ='No' and t2.description like 'Self%';


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 151, T1.Id, T1.AgeYears
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.Description)) = TRIM(LOWER(t1.RelationshipToHoH))
    where  t2.Description like '%Self%' and (TRY_CAST(t1.AgeYears AS INT) <16)
    ;


    /* Members assigned the status of 'Father' and who are under 12 years old have their marital status correctly listed as null or blank*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 152, t1.Id, 'Father but Age: || '+t1.AgeYears +' ' + ' Marital Status: ||'+ COALESCE(t1.MaritalStatus,'')
    from CrfHouseholdMembers t1
        inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo  =t2.SerialNumberFather
    where  (TRY_CAST(T1.AgeYears AS INT)<12) OR t1.MaritalStatus is null;


    /* Members assigned the status of 'Mother' and who are under 12 years old have their marital status correctly listed as null or blank*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 159, t1.Id, 'Mother but Age: ||'+ t1.AgeYears+ ' '+ ' Marital Status: ||' +COALESCE(t1.MaritalStatus,'')
    from CrfHouseholdMembers t1
        inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo=t2.SerialNumberMother
    where  (TRY_CAST(t1.AgeYears AS INT)<12) or t1.MaritalStatus is null;

    /*Mother resides in the household but missing Mother's Serial No*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 153, t1.id
    from CrfHouseholdMembers t1
    where t1.MotherResidesInHH  ='Yes' and t1.SerialNumberMother  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 154, t1.id
    from CrfHouseholdMembers t1
    where t1.FatherResidesInHH  ='Yes' and t1.SerialNumberFather  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 155, t1.id, t1.MemberSerialNo
    from CrfHouseholdMembers t1
    where  t1.MotherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberMother
    ;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 156, t1.id, SerialNumberFather
    from CrfHouseholdMembers t1
    where  t1.FatherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberFather
    ;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 160, t1.id, SerialNumberMother
    from CrfHouseholdMembers t1
    where  t1.MotherResidesInHH  <>'Yes' AND t1.SerialNumberMother is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 161, t1.id, SerialNumberFather
    from CrfHouseholdMembers t1
    where  t1.FatherResidesInHH  <>'Yes' AND t1.SerialNumberFather is not null;

    /*	Members assigned the status of 'Father' but is Female */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 162, p.id, c.sex
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberFather
    where  TRIM(LOWER(p.sex)) ='female';

    /*	Members assigned the status of 'Mother' but is Male*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 163, p.Id, c.sex
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberMother
    where  TRIM(LOWER(p.sex)) ='male';

    /*	Child is older or equal to than the Mother */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 164, p.Id, 'Child Age: ||'+ c.AgeYears +' '+ ' Mother Age:||'+ p.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
    where  c.AgeYears >= p.AgeYears
    order by c.AgeYears;

    /*	Child is older or equal to than the Father */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 165, p.Id, 'Child Age: || '+ c.AgeYears +' '+ ' Father Age: ||' +p.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
    where  (TRY_CAST(c.AgeYears as INT)) >= TRY_CAST(p.AgeYears AS INT)
    order by c.AgeYears
    ;

    /* Member assigned as Mother but the age gap between her and the child is less than 12 years */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 166, p.Id, ' Mother Age: ||' + p.AgeYears +' '+ ' Child Age: ||' + c.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
    where  c.AgeYears <= p.AgeYears
        and ((TRY_CAST(p.AgeYears AS INT))  -(TRY_CAST(c.AgeYears AS INT))) <= 12;

    /* Member assigned as Father but the age gap between her and the child is less than 12 years */
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 167, p.Id, ' Father Age :|| '+ p.AgeYears  +' '+' Child Age: ||' + c.AgeYears
    from CrfHouseholdMembers p
        inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
    where  c.AgeYears <= p.AgeYears
        and TRY_CAST(p.AgeYears AS INT) - TRY_CAST(c.AgeYears AS INT) <= 12;

    /*Added on 6th June*/
    --Know Exact Age not specified
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 168, t1.Id
    from CrfHouseholdMembers t1
    where KnowExactAge is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 169, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where TRY_CAST(t1.AgeYears AS INT) < 1 and AgeInMonthsLessThan1Yr is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 170, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%pre%' and TRY_CAST(t1.AgeYears AS INT) not between 3 and 7;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 171, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%lower%' and TRY_CAST(t1.AgeYears AS INT) < 5;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 172, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%upper%' and TRY_CAST(t1.AgeYears AS INT) < 10;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 173, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%class 9%' and TRY_CAST(t1.AgeYears AS INT) < 13;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 174, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%post secondary technical education%' and t1.AgeYears < 16;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 175, t1.id, t1.AgeYears
    from CrfHouseholdMembers t1
    where LevelOfSchooling like '%other post secondary%' and TRY_CAST(t1.AgeYears AS INT)  < 16;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
    SELECT 178, t1.id
    from CrfHouseholdMembers t1
        inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoHOther))
    where  t2.id is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 179, t1.id, t1.SerialNumberMother
    FROM CrfHouseholdMembers t1
        LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberMother = t2.MemberSerialNo
    WHERE t1.MotherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 180, t1.id, t1.SerialNumberFather
    FROM CrfHouseholdMembers t1
        LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberFather = t2.MemberSerialNo
    WHERE t1.FatherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
    SELECT 181, t1.id, t1.MaritalStatus
    from CrfHouseholdMembers t1
    where MaritalStatus is not null and (( TRY_CAST(t1.AgeYears AS INT) < 12));

    update ScopeDataImports  set WithExceptions=(SELECT COUNT(DISTINCT CrfHouseholdMemberId)
    from DataValidationExceptions t1 inner join DataValidationRules t2 on t2.id=t1.DataValidationRuleId
    where t2.TypeId=2) where Id=@Id;

    update ScopeDataImports  set records=(SELECT COUNT(*)
    from CrfHouseholdMembers)  where Id=@Id;

    RETURN 1;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     PROC  [dbo].[CheckCRFHouseholds]
    @UserId VARCHAR(150),
    @Id INT,
    @EffectiveDate DATETIME = NULL
AS
DECLARE @StatusId INT,@ReasonId INT
BEGIN


    update CrfHouseholds set state=upper(state),district=upper(district),village=upper(village);
    update states set name=upper(name);
    update districts set name=upper(name);
    update communities set name=upper(name);

    update ScopeDataImports  set records=0, WithExceptions=0  where id=@Id;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 1, t1.Id
    from CrfHouseholds t1
    where ConsentGiven  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 2, t1.Id
    from CrfHouseholds t1
    where UniqueIdType  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 3, t1.Id
    from CrfHouseholds t1
    where UniqueIdType like '%Other%' and UniqueIdTypeOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 4, t1.Id
    from CrfHouseholds t1
    where UniqueIdNo  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 5, t1.Id
    from CrfHouseholds t1
    where state  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 6, t1.Id
    from CrfHouseholds t1 left join states t2 on t2.name =t1.state
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 7, t1.Id
    from CrfHouseholds t1
    where district  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 8, t1.Id
    from CrfHouseholds t1 left join districts t2 on t2.name =t1.district
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 9, t1.Id
    from CrfHouseholds t1
    where village  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 10, t1.Id, t1.village
    from CrfHouseholds t1
        left join GeoViewCommunity  t2 on t2.community  =t1.village and t2.district =t1.district and t2.state =t1.state
    where t2.community  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 11, t1.Id
    from CrfHouseholds t1
    where FirstName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 12, t1.Id
    from CrfHouseholds t1
    where SecondName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 13, t1.Id
    from CrfHouseholds t1
    where ThirdName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 14, t1.Id
    from CrfHouseholds t1
    where FourthName  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 15, t1.Id
    from CrfHouseholds t1
    where  IsHouseholdMember  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 16, t1.Id
    from CrfHouseholds t1
    where IsHouseholdMember ='No' and RelationshipOfApplicant is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 17, t1.Id
    from CrfHouseholds t1
    where IsHHHead  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 18, t1.Id
    from CrfHouseholds t1
    where LEN(MainPhoneNo)<>12;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 19, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 20, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo='Yes' and LEN(AlternativePhoneNo)<>12;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 21, t1.Id
    from CrfHouseholds t1
    where HasAlternativePhoneNo='Yes' AND OnwerAlternativePhoneNo IS NULL;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 22, t1.Id
    from CrfHouseholds t1
    where  address is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 23, t1.Id
    from CrfHouseholds t1
    where GpsLocationLatitude  is null or GpsLocationLongitude  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 24, t1.Id
    from CrfHouseholds t1
    where t1.NoOfMembersInHH  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 25, t1.Id
    from CrfHouseholds t1
    where IsAResident  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 26, t1.Id
    from CrfHouseholds t1
    where   IsAResident='Yes' and ResidentPeriod  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 27, t1.Id
    from CrfHouseholds t1
    where  HHAnIdpHousehold  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 28, t1.Id, StateIdp
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and StateIdp  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 29, t1.Id, DistrictIdp
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and t1.DistrictIdp  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 30, t1.Id
    from CrfHouseholds t1
    where HHAnIdpHousehold='Yes' and HHInIdpCamp  is null;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 31, t1.Id, t1.IdpCamp
    from CrfHouseholds t1
    where HHInIdpCamp='Yes' and IdpCamp  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 183, t1.Id, t1.IdpCamp
    from CrfHouseholds t1
        left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.IdpCamp))
    where HHInIdpCamp='Yes' and IdpCamp  is not null and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 184, t1.Id, t1.MainPhoneNoOwner
    from CrfHouseholds t1
        left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainPhoneNoOwner))
    where t2.id  is null;


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 32, t1.Id
    from CrfHouseholds t1
    where t1.HHAnIdpHousehold='No' and t1.HHInHostCommunity  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 33, t1.Id
    from CrfHouseholds t1
    where t1.HHAnIdpHousehold='No' and t1.HHReturnee  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 34, t1.Id, ReturneeFrom
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeFrom))
    where HHReturnee='Yes' and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 35, t1.id
    from CrfHouseholds t1
    where  ReturneeFrom like '%Inside%' and ReturneeState is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 36, t1.Id
    from CrfHouseholds t1
    where  ReturneeFrom like '%Inside%' and ReturneeDistrict  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 37, t1.Id, ReturneeCountry
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeCountry))
    where  ReturneeFrom like '%Outside%' and t2.id is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 38, t1.Id
    from CrfHouseholds t1
    where  ReturneeCountry like '%Other%' and ReturneeCountryOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 39, t1.Id
    from CrfHouseholds t1
    where HHAnIdpHousehold ='No' and HHReturnee ='No' and RefugeeStatus  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 40, t1.Id, RefugeesCountry
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RefugeesCountry))
    where RefugeeStatus= 'Yes' and t2.id is null;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 41, t1.Id
    from CrfHouseholds t1
    where  RefugeesCountry='Other' and RefugeesCountryOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 42, t1.Id
    from CrfHouseholds t1
    where MembersMove  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 43, t1.Id
    from CrfHouseholds t1
    where MembersMove= 'Yes' and MovementMonths  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 44, t1.Id, t1.HousingHousetype
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingHousetype))
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 45, t1.Id
    from CrfHouseholds t1
    where HousingHousetype='Other' and t1.HousingHousetypeOther  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 46, t1.Id, HousingLivingArrangement
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLivingArrangement))
    where t2.id  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 47, t1.Id
    from CrfHouseholds t1
    where HousingLivingArrangement='Other' and t1.HousingLivingArrangementOther  is null;

    update CrfHouseholds set HousingDrinkingWaterSource
=LEFT(HousingDrinkingWaterSource, LEN(HousingDrinkingWaterSource) - 1)
 where HousingDrinkingWaterSource like '%,';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 48, t1.Id, HousingDrinkingWaterSource
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingDrinkingWaterSource))
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 49, t1.Id
    from CrfHouseholds t1
    where HousingDrinkingWaterSource like '%Other%' and HousingDrinkingWaterSourceOther is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 50, t1.Id, t1.HousingTimeToWaterSource
    from CrfHouseholds t1
        inner join SystemCodeDetails  t3 on t3.description =t1.HousingDrinkingWaterSource
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingTimeToWaterSource))
    where t3.OrderNo >2 and t2.id  is null
    ;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 51, t1.Id, HousingLightingSource
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLightingSource))
    where t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 52, t1.Id
    from CrfHouseholds t1
    where HousingLightingSource='Other' and t1.HousingLightingSourceOther  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 53, t1.Id, HousingEnergyCooking
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingEnergyCooking))
    where t2.id  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 54, t1.Id
    from CrfHouseholds t1
    where HousingEnergyCooking='Other' and t1.HousingEnergyCookingOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 55, t1.Id
    from CrfHouseholds t1
    where  HousingToiletPresent  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 56, t1.Id, HousingToiletType
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingToiletType))
    where t2.Id  is null and HousingToiletPresent='Yes';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 57, t1.Id
    from CrfHouseholds t1
    where HousingToiletType  ='Other' and t1.HousingToiletTypeOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 58, t1.Id
    from CrfHouseholds t1
    where  HousingToiletPresent='Yes' and t1.HousingToiletSharedWithOtherHhs  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 59, t1.Id, HousingHHSharingToilet
    from CrfHouseholds t1
    where  HousingToiletSharedWithOtherHhs='Yes' and t1.HousingHHSharingToilet  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 60, t1.Id
    from CrfHouseholds t1
    where HousingRooms is null;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 61, t1.Id, t1.HousingRoofMaterial
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingRoofMaterial))
    where t2.id  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 62, t1.Id
    from CrfHouseholds t1
    where t1.HousingRoofMaterial ='Other' and t1.HousingRoofMaterialOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 63, t1.Id, t1.HousingFloorMaterial
    from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingFloorMaterial))
    where t2.id  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 64, t1.Id
    from CrfHouseholds t1
    where t1.HousingFloorMaterial ='Other' and t1.HousingFloorMaterialOther  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 65, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodIncomeSources  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 66, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodMainIncomeSource ='Other' and t1.LivelihoodIncomeSourcesOther  is null;

    update CrfHouseholds set LivelihoodMainIncomeSource
=LEFT(LivelihoodMainIncomeSource, LEN(LivelihoodMainIncomeSource) - 1)
 where LivelihoodMainIncomeSource like '%,';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 67, t1.Id, t1.LivelihoodMainIncomeSource
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LivelihoodMainIncomeSource))
    where t2.Id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 132, t1.Id, t1.LivelihoodMainIncomeSource
    from CrfHouseholds t1
    where (t1.LivelihoodMainIncomeSource not like  '%' OR T1.LivelihoodMainIncomeSource ='%');

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 68, t1.Id
    from CrfHouseholds t1
    where t1.LivelihoodEngageFishing  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 69, t1.Id
    from CrfHouseholds t1
    where t1.AccessToAgricLand  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 70, t1.Id
    from CrfHouseholds t1
    where t1.AccessToAgricLand='Yes' and AreaAgricLand is null
    ;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 71, t1.Id, t1.UnitOfLandMeasure
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.UnitOfLandMeasure))
    where t1.AccessToAgricLand='Yes' and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 72, t1.Id, t1.LandTenure
    from CrfHouseholds t1
        left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LandTenure))
    where t1.AccessToAgricLand='Yes' and t2.id  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 73, t1.Id
    from CrfHouseholds t1
    where t1.LandTenure  ='Other' and t1.LandTenureOther is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 74, t1.Id
    from CrfHouseholds t1
    where  HHMembersOwnNonAgricLand  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 75, t1.Id
    from CrfHouseholds t1
    where HHOwnRealEstate  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 76, t1.Id
    from CrfHouseholds t1
    where RaiseLivestock  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 77, t1.Id
    from CrfHouseholds t1
    where AccessToServicesPrimarySchoolNonQuranic  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 78, t1.Id
    from CrfHouseholds t1
    where AccessToServicesPrimarySchoolQuranic  is null;
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 79, t1.Id
    from CrfHouseholds t1
    where AccessToServicesTimeToReachHealthFacility  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 80, t1.Id
    from CrfHouseholds t1
    where AccessToServicesDistanceHealthFacility  is null;

    /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId)
    select 81, t1.Id
    from CrfHouseholds t1
    where  AccessToServicesDistanceHealthFacility >5 and AccessToServicesFreqMobileClinicVisits  is null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 135, t1.Id, t1.cattle
    from CrfHouseholds t1
    where RaiseLivestock ='No' and cattle is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 136, t1.Id, t1.GoatsSheep
    from CrfHouseholds t1
    where RaiseLivestock ='No' and GoatsSheep is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 137, t1.Id, t1.Chicken
    from CrfHouseholds t1
    where RaiseLivestock ='No' and Chicken is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 138, t1.Id, t1.horses
    from CrfHouseholds t1
    where RaiseLivestock ='No' and horses is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 139, t1.Id, t1.camels
    from CrfHouseholds t1
    where RaiseLivestock ='No' and camels is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 140, t1.Id, t1.donkeys
    from CrfHouseholds t1
    where RaiseLivestock ='No' and donkeys is not null;

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 141, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where AirConditioner ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 142, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where refrigerator  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 143, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where WashingMachine  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 144, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where ElectricStove  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','åRechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 145, t1.Id, HousingLightingSource
    from CrfHouseholds t1
    where t1.television  ='1'
        and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
        and generator ='0' and SolarPanel ='0';

    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 146, t1.Id, HousingEnergyCooking
    from CrfHouseholds t1
    where t1.GasStove   ='1'
        and HousingEnergyCooking  not in ('Gas','Biogas');

    /*Added on 6th June*/
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    select 86, t1.id, UniqueIdType
    from CrfHouseholds t1
    where UniqueIdType =UniqueIdTypeOther;

    --Duplicate Main phone number
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    SELECT DISTINCT 176, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.MainPhoneNo AND h1.id <> h2.id;

    --Main phone number duplicated in Alternative Phone numbers
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    SELECT DISTINCT 177, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.AlternativePhoneNo AND h1.id <> h2.id;

    --Duplicate Parent Key
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    SELECT DISTINCT 185, h1.Id, h1.ParentKey
    FROM CrfHouseholds h1
        JOIN CrfHouseholds h2 ON h1.ParentKey = h2.ParentKey AND h1.id <> h2.id;

    -- 186 	PARENT KEY already exists in USR Database
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    SELECT DISTINCT 186, h1.Id, h1.ParentKey
    FROM CrfHouseholds h1
        JOIN households h2 ON h2.RefId = h1.ParentKey;

    -- 187 Main Phone Number already exists in USR Database
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdId,ExceptionValue)
    SELECT DISTINCT 187, h1.Id, h1.MainPhoneNo
    FROM CrfHouseholds h1
        JOIN households h2 ON h1.MainPhoneNo = h2.PhoneNumber;



    update ScopeDataImports  set WithExceptions=(select COUNT(DISTINCT CrfHouseholdId)
    from DataValidationExceptions t1 inner join DataValidationRules t2 on t2.id=t1.DataValidationRuleId
    where t2.TypeId=1)  where id=@Id;

    update ScopeDataImports  set records=(select COUNT(*)
    from CrfHouseholds)  where id=@Id;

    RETURN 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE       PROC  [dbo].[CRFDataImportHouseholdsSet]
    @UserId VARCHAR(150),
    @FileId INT
AS
DECLARE @CRFVersion VARCHAR(150),@Phase VARCHAR(150)
BEGIN

    SELECT @CRFVersion = t1.CRFVersion
    FROM ScopeDataImports t1
        INNER JOIN SystemCodeDetails t2 ON t2.id = t1.FileTypeId
    WHERE t2.code = 'Households';

    SELECT @Phase = t1.phase
    FROM ScopeDataImports t1
        INNER JOIN SystemCodeDetails t2 ON t2.id = t1.FileTypeId
    WHERE t2.code = 'Households';



    INSERT INTO Households
        (RefId,ProgrammeRecipientType,ScopeId,
        RegistrationPeriodId, DistrictId,CommunityId,MembersCount,SurveyDate
        ,IsApplicantHeadId,IsApplicantHHMemberId,ApplicantRelationship
        ,PhoneNumber,PhoneOwnershipId,HasAlternatePhoneId,otherphoneNumber,AlternatePhoneOwnershipId,address
        ,ResideInCommunityId,CommunityResidenceDurationId,GpsLongitude, GpsLatitude, RegistrationCentreId,StatusId, EnumeratorId,
        SurveyConsentedId, IsActive, CreatedOn, CreatedById,TypeId,CRFVersion,Phase)

    SELECT ParentKey, t1.ProgrammeRecipientType, t1.ScopeId, 1 RegistrationPeriodId, t2.DistrictId, t5.CommunityId AS community_id, t1.NoOfMembersInHH,
        TRY_CONVERT(date, T1.RegistrationDate, 103)
, t3.id applicant_is_head, t6.id is_applicant_hh_memberid, t1.RelationshipOfApplicant as Applicant_Relationship
, t1.MainPhoneNo phone_number, t7.Id as Phone_OwnershipId, t8.Id as Has_Alternate_Phone_Id, t1.AlternativePhoneNo as other_phone_number, t9.Id as Alternate_Phone_Ownership_Id, t1.address
, t10.id as Reside_In_Community_Id, t11.Id as CommunityResidenceDuration_Id
, t1.GpsLocationLongitude, t1.GpsLocationLatitude, 1 AS registrationcentre_d, 117 statusid, 1 enumeratorid
 , t4.id consent_given, h1.IsActive, GETDATE(), @UserId createdbyid
 , 1 TypeId, h.CrfVersion, h.Phase
    FROM CrfHouseholds t1
        INNER JOIN GEOVIEW t2 ON t1.state=t2.State AND t2.district=t1.district
        inner JOIN SystemCodeDetails t3 ON  TRIM(LOWER(t3.description))=TRIM(LOWER(t1.IsHHHead)) and t3.SystemCodeId=3 --Boolean Answers
        left JOIN SystemCodeDetails t4 ON  TRIM(LOWER(t4.description))=  TRIM(LOWER(t1.ConsentGiven)) and t4.SystemCodeId=3 --Boolean Answers
        inner join GeoViewCommunity t5 ON t1.state=t5.state AND t5.district=t1.district
            and t5.community=t1.village
        left JOIN SystemCodeDetails t6 ON  TRIM(LOWER(t6.description))=TRIM(LOWER(t1.IsHouseholdMember)) and t6.SystemCodeId=3 --Boolean Answers
        left JOIN SystemCodeDetailView t7 ON  TRIM(LOWER(t7.description))=TRIM(LOWER(t1.MainPhoneNoOwner)) and t7.ParentCode='PhoneOwnership'
        left JOIN SystemCodeDetails t8 ON  TRIM(LOWER(t8.description))=TRIM(LOWER(t1.HasAlternativePhoneNo)) and t8.SystemCodeId=3 --Boolean Answers
        left JOIN SystemCodeDetailView t9 ON  TRIM(LOWER(t9.description))=TRIM(LOWER(t1.OnwerAlternativePhoneNo)) and t9.ParentCode='PhoneOwnership'
        left JOIN SystemCodeDetails t10 ON  TRIM(LOWER(t10.description))=TRIM(LOWER(t1.IsAResident)) and t10.SystemCodeId=3 --Boolean Answers
        left JOIN SystemCodeDetailView t11 ON  TRIM(LOWER(t11.description))=TRIM(LOWER(t1.ResidentPeriod)) and t11.ParentCode='CommunityResidenceDuration'
        left join households h on h.PhoneNumber=t1.MainPhoneNo
        left join households h1 on h.RefId=t1.ParentKey
    where h.Id is null and h1.id is null;


    INSERT INTO HouseholdCharacteristics
        (
        HouseholdId,
        IsIdpHouseholdId,
        OriginStateId,
        IsLivingInIdpCampId,
        IdpCampId,
        IsNonIdpLivingAroundCampId,
        IsHouseholdReturneeId,
        ReturneeFromId,
        ReturneeStateId,
        ReturneeCountryId,
        OtherRefugeeCountry,
        IsRefugeeId,
        RefugeeCountryId,
        HouseTypeId,
        HouseTypeOther,
        HouseOwnershipId,
        HouseOwnershipOther,
        WaterSourceId,
        WaterSourceOther,
        WaterSourceTimeId,
        ElectricitySourceId,
        ElectricitySourceOther,
        EnergySourceId,
        EnergySourceOther,
        HasToiletFacilityId,
        ToiletId,
        ToiletOther,
        NumberOfRooms,
        IsToiletFacilitySharedOtherId,
        ToiletFacilitySharedBy,
        RoofMaterialId,
        RoofOther,
        FloorMaterialId,
        FloorOther,
        ChangeLivingArrangementId,
        HasLandAccessId,
        TotalPlotsArea,
        UnitOfMeasureId,
        LandOwnershipId,
        HasNonAgriculturalLandId,
        HasRealEstateId,
        HeadOnLivestockMonthsAway,
        AnyMemberFishId,
        HouseHoldRaiseLivestockId ,
        IsNomadHouseholdId

        )

    SELECT distinct
        h.id as HouseholdId,
        t4.id AS is_idp_HouseholdId,
        v1.id as Origin_State_Id,
        t5.id is_living_in_idp_camp_id,
        v3.id as idp_camp_id,
        t25.id as is_non_idp_living_around_camp_id,
        t6.id is_household_returnee_id,
        v4.id as returnee_from_id,
        v5.id as returnee_state_id,
        v7.id as returnee_country_id,
        ReturneeCountryOther,
        v8.id as is_refugee_id,
        v9.id as refugee_country_id,
        COALESCE(t2.id,44) house_type_id,
        t1.HousingHousetypeOther,
        t3.id AS house_ownership_id,
        t1.HousingLivingArrangementOther,
        COALESCE(t7.id,64) water_source_id,
        HousingDrinkingWaterSourceOther
, v10.id as water_source_time_id,
        COALESCE(t8.id,71) electricity_source_id,
        HousingLightingSourceOther,
        COALESCE(t9.id,128) energy_source_id,
        HousingEnergyCookingOther,
        t10.id has_toilet_facility_id,
        t11.id toilet_id,
        HousingToiletTypeOther,
        HousingRooms,
        t12.id is_toilet_facility_shared_other_id,
        NULLIF(t1.HousingHHSharingToilet,''),
        t13.id roof_material_id,
        HousingRoofMaterialOther,
        t14.id floor_material_id,
        HousingFloorMaterialOther,
        t23.id change_living_arrangment_id,
        t16.id has_land_access_id,
        NULLIF(t1.AreaAgricLand,'') AS total_plots_area,
        t17.id unit_of_measure_id,
        t18.id land_ownership_id,
        t19.id has_non_agricultural_land_id,
        t20.id AS has_real_estate_id,
        NULLIF(t1.LivelihoodMonthsHhHeadAway,''),
        t21.id as any_member_fish_id,
        t22.id AS house_hold_raise_livestock_id,
        t23.id AS is_nomad_HouseholdId

    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        LEFT JOIN SystemCodeDetailView t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.HousingHousetype))
        LEFT JOIN SystemCodeDetailView t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.HousingLivingArrangement))
        LEFT JOIN SystemCodeDetails t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.HHAnIdpHousehold)) and t4.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetails t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.HHInIdpCamp)) and t5.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetails t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.HHReturnee)) and t6.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetails t7 ON TRIM(LOWER(t7.description))=TRIM(LOWER(t1.HousingDrinkingWaterSource))
        LEFT JOIN SystemCodeDetails t8 ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.HousingLightingSource))
        LEFT JOIN SystemCodeDetails t9 ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.HousingEnergyCooking)) and t9.SystemCodeId=24 --Cooking enegry source
        LEFT JOIN SystemCodeDetails t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.HousingToiletPresent)) and t10.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetails t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.HousingToiletType))
        LEFT JOIN SystemCodeDetails t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.HousingToiletSharedWithOtherHhs)) and t12.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetailView t13 ON t13.ParentCode='RoofMaterial' and TRIM(LOWER(t13.description))=TRIM(LOWER(t1.HousingFloorMaterial))
        LEFT JOIN SystemCodeDetailView t14 ON  t14.ParentCode='FloorMaterial' AND TRIM(LOWER(t14.description))=TRIM(LOWER(t1.HousingFloorMaterial))

        LEFT JOIN SystemCodeDetails t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.AccessToAgricLand)) and t16.SystemCodeID=3
        LEFT JOIN SystemCodeDetails t17 ON TRIM(LOWER( t17.description))=TRIM(LOWER(t1.UnitOfLandMeasure))
        LEFT JOIN SystemCodeDetails t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.LandTenure))
        LEFT JOIN SystemCodeDetails t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.HousingDrinkingWaterSource)) and t19.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.HHOwnRealEstate)) and t20.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.LivelihoodEngageFishing)) and t21.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.RaiseLivestock)) and t22.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.MembersMove)) and t23.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.HHInHostCommunity)) and t25.SystemCodeId=3
        LEFT JOIN states v1 ON TRIM(LOWER(v1.name))=TRIM(LOWER(t1.StateIdp))
        LEFT JOIN SystemCodeDetails v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.IdpCamp))
        LEFT JOIN SystemCodeDetails v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.ReturneeFrom))
        LEFT JOIN states v5 ON TRIM(LOWER(v5.name))=TRIM(LOWER(t1.ReturneeState))
        LEFT JOIN SystemCodeDetailView v7 ON TRIM(LOWER(v7.description))=TRIM(LOWER(t1.ReturneeCountry)) and v7.ParentCode='ReturneeCountry'
        LEFT JOIN SystemCodeDetails v8 ON TRIM(LOWER(v8.description))=TRIM(LOWER(t1.RefugeeStatus)) and v8.SystemCodeId=3
        LEFT JOIN SystemCodeDetailView v9 ON TRIM(LOWER(v9.description))=TRIM(LOWER(t1.ReturneeCountry)) and v9.ParentCode='RefugeeCountry'
        LEFT JOIN SystemCodeDetailView v10 ON TRIM(LOWER(v10.description))=TRIM(LOWER(t1.HousingTimeToWaterSource)) and v10.ParentCode='WaterSourceTime'
    where h.CreatedOn=GetDate();

    update HouseholdCharacteristics
set OriginDistrictId=v2.Id
FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN Districts v2 ON TRIM(LOWER(v2.Name))=TRIM(LOWER(t1.DistrictIDP))
where HouseholdId= h.id AND h.CreatedOn=GETDATE();

    update HouseholdCharacteristics
set ReturneeDistrictId=v6.id
FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN districts v6 ON TRIM(LOWER(v6.name))=TRIM(LOWER(t1.ReturneeDistrict))
where HouseholdId= h.id AND h.CreatedOn=GETDATE();



    INSERT INTO HouseholdServices
        (HouseholdId, PrimarySchoolNearbyId,QuranicSchoolNearById,HealthFacilityTravelTimeId, ClinicFrequencyId, HealthFacilityDistance)
    SELECT h.id as HouseholdId, t2.id AS primary_school_nearby_id, t3.id AS quranic_school_near_by_id, t4.id AS health_facility_travel_time_id,
        t5.id AS clinic_frequency_id, t1.AccessToServicesDistanceHealthFacility AS health_facility_distance
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.AccessToServicesPrimarySchoolNonQuranic)) and t2.SystemCodeId=3
        INNER JOIN SystemCodeDetails t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.AccessToServicesPrimarySchoolQuranic)) and t3.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.AccessToServicesTimeToReachHealthFacility))
        LEFT JOIN SystemCodeDetails t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.AccessToServicesFreqMobileClinicVisits)) and t5.SystemCodeId=21;


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.cattle,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Cattle'
    where LEN(t1.cattle)<>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.GoatsSheep,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Goats or sheep'
    where LEN(t1.GoatsSheep)<>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.Chicken,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Chickens'
    where LEN(t1.Chicken)<>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.horses,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Horses'
    where len(t1.horses)<>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.camels,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Camels'
    where LEN(t1.camels)<>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 19 AssetTypeId, NULLIF(t1.donkeys,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Donkeys'
    where LEN(t1.donkeys)<>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.AirConditioner,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Air conditioner'
    where len(t1.AirConditioner)<>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.refrigerator,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Refrigerator'
    where len(t1.refrigerator) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.WashingMachine,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Washing machine'
    where len(t1.cattle) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.CharcoalStove,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Charcoal stove'
    where len(t1.CharcoalStove) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.ElectricStove,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Electric stove or hot plate'
    where len(t1.ElectricStove) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.GasStove,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Gas stove'
    where len(t1.GasStove) <>0 AND h.CreatedOn=GetDate();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.television,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='TV'
    where len(t1.television) <>0 AND h.CreatedOn=GetDate();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.ComputerEquipment,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Computer equipment and accessories'
    where len(t1.ComputerEquipment) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.SatelliteDish,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Satellite dish'
    where len(t1.SatelliteDish) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.Generator,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Generator'
    where len(t1.Generator) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.SolarPanel,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Solar panel'
    where len(t1.SolarPanel) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.car,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Car'
    where LEN(t1.car) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.motorcycle,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Motorcycle or scooter'
    where LEN(t1.motorcycle) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.truck,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Truck'
    where LEN(t1.truck) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.MiniBus,'')
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Mini-bus'
    where LEN(t1.MiniBus) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.tractor,'') integer
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Tractor, other motorized agricultural equipment'
    where LEN(t1.tractor) <>0 AND h.CreatedOn=GETDATE();


    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.BoatMotorized,'') integer
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Boat with a motor'
    where LEN(t1.BoatMotorized) <>0 AND h.CreatedOn=GETDATE();

    INSERT INTO HouseholdAssets
        (HouseholdId, AssetId, AssetTypeId, AssetNumber)
    SELECT h.id as HouseholdId, t2.id AS AssetId, 20 AssetTypeId, NULLIF(t1.BoatNonMonitorized,'') integer
    FROM CrfHouseholds t1
        INNER JOIN households h on h.RefId=t1.ParentKey
        INNER JOIN SystemCodeDetails t2 ON t2.description='Non-motorized boat'
    where LEN(t1.BoatNonMonitorized) <>0 AND h.CreatedOn=GETDATE();


    WITH
        x
        AS
        (
            SELECT t1.id, value AS livelihoodincomesource
            FROM households t1
                INNER JOIN CrfHouseholds t2 ON t2.ParentKey = t1.RefId
    CROSS APPLY STRING_SPLIT(LivelihoodIncomeSources, ';')
            WHERE CAST(CreatedOn AS DATE) = CAST(GETDATE() AS DATE)
        )

    INSERT INTO HouseholdIncomes
        (HouseholdId, IncomeTypeId)
    select x.id, t2.id
    from x
        inner join SystemCodeDetailView t2 on t2.ParentCode='Sources of income' and TRIM(t2.DESCRIPTION)=TRIM(x.livelihoodincomesource);


    WITH
        x
        AS
        (
            SELECT t1.id, value AS Months
            FROM households t1
                INNER JOIN CrfHouseholds t2 ON t2.ParentKey = t1.RefId
    CROSS APPLY STRING_SPLIT(MovementMonths, ' ')
            WHERE CAST(CreatedOn AS DATE) = CAST(GETDATE() AS DATE)
        )


    INSERT INTO householdmonthsAway
        (HouseholdId, MonthId)
    select x.id, t2.id
    from x
        inner join SystemCodeDetailView t2 on t2.ParentCode='Months' AND TRIM(T2.DESCRIPTION) LIKE '%' OR TRIM(T2.DESCRIPTION) = TRIM(x.Months)
    group by x.id,t2.id
    ;

    UPDATE ScopeDataImports SET StatusId=290 where Id=1;

    return 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[CRFDataImportMembersSet]
    @UserId VARCHAR(150),
    @FileId INT
AS
Declare @CRFVersion varchar(50),@Phase varchar(50);
BEGIN


    SELECT @CRFVersion =t1.CRFVersion
    from ScopeDataImports t1 inner join SystemCodeDetails t2 on t2.id=t1.FileTypeId
    where t2.code='Household Members';

    SELECT @Phase =t1.phase
    from ScopeDataImports t1 inner join SystemCodeDetails t2 on t2.id=t1.FileTypeId
    where t2.code='Household Members';

    INSERT INTO HouseholdMembers
        (householdid, refid, SerialNumber,
        identitynumber,identitytypeid,OtherIdentityNumber,firstname,middlename, lastname,othernames,sexid
        ,KnowsDOBId,dateofbirth,AgeInYears,AgeInMonths,MonthOfBirthId
        ,relationshipid,relationshipother,ismotherresidentid, motherserialnumber, isfatherresidentid, fatherserialnumber,maritalstatusid, ispregnantid,islactatingid, membercanreadid, membercanwriteid, isattendingschoolid, currentschoollevelid, hasattendedschoolid, highestschoollevelid,
        ismalnutritionedid, hasreceivedtreatmentid, hasreceivedvaccineid, hasdisabilityid, haschronicillnessid, hashealthinsuranceid, hasworkedinmonthid, monthmainactivityid,
        sectorid,sectorother, isjobsearchingid, hasreceivedprenatalcareid,crfversion,phase)

    SELECT
        h.id as householdid, t1.RosterKey, t1.MemberSerialNo,
        NationalIdNo, v1.id as identitytypeid, otheridtypenumber, firstmembername, secondmembername, thirdmembername, fourthmembername, t3.id sexid
, v2.id as KnowsDOBId
, TRY_CONVERT(DATE,t1.DateOfBirth,103)
, NULLIF(ageyears,'')
, NULLIF(ageinmonthslessthan1yr,'')
, v3.id as MonthOfBirthId
, t4.id relationshipid, RelationshipToHoHOther as relationshipother
, t6.id AS ismotherresidentid, serialnumbermother, t8.id AS isfatherresidentid, serialnumberfather, t9.id AS maritalstatusid
, v4.id as ispregnantid, t10.id AS islactatingid,
        t11.id AS membercanreadid, t12.id AS membercanwriteid, t13.id AS is_attendingschoolid, t14.id AS currentschoollevelid, t15.id AS hasattended_schoolid, t16.id AS highestschoollevelid,
        t17.id as ismalnutritionedid, t18.id AS hasreceivedtreatmentid, t19.id AS hasreceivedvaccineid, t20.id AS hasdisabilityid, t21.id AS haschronicillnessid, t22.Id AS hashealthinsuranceid,
        t23.id AS hasworkedinmonthid, t24.Id AS monthmainactivityid, t25.id AS sectorid, sectorlast7daysother, t26.id AS isjobsearchingid, t27.id AS hasreceivedprenatalcareid, crfversion, phase
    FROM CrfHouseholdMembers t1
        INNER JOIN households h on h.RefId=t1.PARENTKEY
        INNER JOIN SystemCodeDetails t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.sex))
        INNER JOIN SystemCodeDetailView t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.RelationshipToHoH)) and t4.ParentCode='Relationship'
        LEFT JOIN SystemCodeDetails t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.MotherResidesInHH)) and t6.SystemCodeId=3 --Boolean Answers
        LEFT JOIN SystemCodeDetails t8 ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.FatherResidesInHH)) and t8.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t9 ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.MaritalStatus))
        LEFT JOIN SystemCodeDetails t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.Lactating)) and t10.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.CanRead)) and t11.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.CanWrite)) and t12.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t13 ON TRIM(LOWER(t13.description))=TRIM(LOWER(t1.SchoolingCurrently)) and t13.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t14 ON TRIM(LOWER(t14.description))=TRIM(LOWER(t1.LevelOfSchooling))
        LEFT JOIN SystemCodeDetails t15 ON TRIM(LOWER(t15.description))=TRIM(LOWER(t1.SchooledBefore)) and t15.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.HighestEducation))
        LEFT JOIN SystemCodeDetails t17 ON TRIM(LOWER(t17.description))=TRIM(LOWER(t1.Malnutrition)) and t17.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.Treatment)) and t18.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.Vaccination)) and t19.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.Disability)) and t20.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.ChronicIllness)) and t21.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.HealthInsurance)) and t22.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.WorkedLast7days)) and t23.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t24 ON TRIM(LOWER(t24.description))=TRIM(LOWER(t1.MainActivityLast7days))
        LEFT JOIN SystemCodeDetailView t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.SectorLast7days)) and t25.ParentCode='Sector'
        LEFT JOIN SystemCodeDetails t26 ON TRIM(LOWER(t26.description))=TRIM(LOWER(t1.WillingToWorkLast7Days)) and t26.SystemCodeId=3
        LEFT JOIN SystemCodeDetails t27 ON TRIM(LOWER(t27.description))=TRIM(LOWER(t1.PreNatalCare)) and t27.SystemCodeId=3
        LEFT JOIN SystemCodeDetailView v1 ON TRIM(LOWER(v1.description))=TRIM(LOWER(t1.OtherIdType)) and v1.ParentCode='IDType'
        LEFT JOIN SystemCodeDetails v2 ON TRIM(LOWER(v2.description))=TRIM(LOWER(t1.KnowExactAge)) and v2.SystemCodeId=3
        LEFT JOIN SystemCodeDetails v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.BirthMonth))
        LEFT JOIN SystemCodeDetails v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.Pregnant)) and v4.SystemCodeId=3
    where h.CreatedOn=GETDATE();

    UPDATE t3
SET ApplicantId=t1.id,firstname=t1.FirstName,
MiddleName=t1.MiddleName,
LastName=t1.LastName,
OtherNames=t1.OtherNames,
IdentityTypeid=t1.IdentityTypeId,
IdentityNumber=t1.IdentityNumber
FROM HouseholdMembers t1
        inner join households t3 on t3.id=t1.householdid
        INNER JOIN CrfHouseholds t2 ON t2.ParentKey=t3.RefId
WHERE t3.id=t1.HouseholdId and t1.SerialNumber=t2.SerialNoInIndividualsSheet and t3.CreatedOn=GETDATE();

    /*agriculture_types*/
    WITH
        x
        AS
        (
            SELECT
                t1.id,
                splitData.value AS AgricultureType
            FROM
                HouseholdMembers t1
                INNER JOIN households t0 ON t0.id = t1.householdid
                INNER JOIN CrfHouseholdMembers t2
                ON t2.MemberSerialNo = t1.SerialNumber
                    AND t2.ParentKey = t0.RefId
        CROSS APPLY STRING_SPLIT(t2.AgricultureTypes, ';') AS splitData
            WHERE 
        t2.AgricultureTypes IS NOT NULL
                AND CAST(t0.CreatedOn AS DATE) = CAST(GETDATE() AS DATE)
        )


    INSERT INTO MemberAgricultureActivities
        (HouseholdMemberId, AgricultureActivityId)
    select x.id, t2.id
    from x
        inner join SystemCodeDetailView t2 on t2.ParentCode='AgricultureActivities' and trim(t2.description)=trim(x.AgricultureType);

    update ScopeDataImports set StatusId=290 where id=2;
    return 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[CRFDataImportRelaxmembersRuleSet]
    @UserId VARCHAR(50),
    @Id INT,
    @RuleId INT,
    @StatusId  INT,
    @FiletypeId INT
AS
BEGIN

    DELETE  FROM DataValidationExceptions WHERE DataValidationRuleId =@RuleId;

    UPDATE ScopeDataImports SET WithExceptions =(SELECT COUNT(DISTINCT CrfHouseholdMemberId)
    FROM DataValidationExceptions T1 INNER JOIN DataValidationRules T2 on T2.Id=t1.DataValidationRuleId
    WHERE T2.TypeId=2)
WHERE Id=@RuleId AND FileTypeId  =@FiletypeId;

    UPDATE ScopeDataImports SET Records=(SELECT COUNT(*)
    FROM CRFHouseholdMembers)
WHERE Id=@Id AND FileTypeId  =@FiletypeId;

    RETURN 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[CRFDataImportRelaxRuleSet]
    @UserId VARCHAR(50),
    @Id INT,
    @RuleId INT,
    @StatusId  INT,
    @FiletypeId INT
AS
BEGIN

    delete  from DataValidationExceptions   
where DataValidationRuleId =@RuleId;

    --Households Updates
    update ScopeDataImports  set WithExceptions=(select COUNT(DISTINCT CrfHouseholdId)
    from DataValidationExceptions t1
        inner join DataValidationRules t2 on t2.id=t1.DataValidationRuleId
    where t2.TypeId=1)  where id=@Id;

    Update ScopeDataImports  set Records=(select COUNT(*)
    from CrfHouseholds) where id=@Id;

    return 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE      PROC [dbo].[DashboardPartnerSummaryData]
    @UserId varchar(100)
AS
BEGIN

    DECLARE @SLA VARCHAR(100),
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    DECLARE @ErrorMsg varchar(128)

    IF NOT EXISTS(SELECT 1
    FROM [AspnetUsers]
    WHERE Id=@UserId)
	SET @ErrorMsg='Please specify valid UserId parameter'

    IF ISNULL(@ErrorMsg,'')<>''
		BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END


    SELECT T1.Approved, T2.Pending, T3.Rejected, T4.TotalRequests, T5.TotalHouseholdRequested
    FROM
        (SELECT COUNT(T1.Id) AS Approved
        FROM DataRequests T1
            INNER JOIN SystemCodeDetailView T2 ON T1.StatusId = T2.Id
        WHERE  T2.Code='Approved' AND T1.CreatedById =@UserId) t1
CROSS JOIN
    (SELECT COUNT(T1.Id) AS Pending
        FROM DataRequests T1
            INNER JOIN SystemCodeDetailView T2 ON T1.StatusId = T2.Id
        WHERE  T2.Code='Pending' AND T1.CreatedById =@UserId) t2
CROSS JOIN
(SELECT COUNT(T1.Id) AS Rejected
        FROM DataRequests T1
            INNER JOIN SystemCodeDetailView T2 ON T1.StatusId = T2.Id
        WHERE  T2.Code='Rejected' AND T1.CreatedById =@UserId) t3
 CROSS JOIN
(SELECT COUNT(T1.Id) AS TotalRequests
        FROM DataRequests T1
        WHERE T1.CreatedById =@UserId) T4
 CROSS JOIN
(SELECT SUM(T1.TargetHouseholds) AS TotalHouseholdRequested
        FROM DataRequests T1
        WHERE  T1.CreatedById =@UserId) T5
END  

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistration]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    SELECT COUNT(DISTINCT T1.Id) AS Households,
        SUM(CASE WHEN T3.SexId=28  THEN 1 ELSE 0 END) AS Male,
        SUM(CASE  WHEN T3.SexId=30 THEN 1 ELSE 0 END) AS Female,
        T2.State AS State, T2.StateCode AS StateCode
    FROM GeoView T2
        LEFT JOIN Households T1 ON T1.DistrictId= T2.DistrictId AND T1.TypeId=1
        LEFT JOIN HouseholdMembers T3 ON T3.HouseholdId = T1.Id
        LEFT JOIN SystemCodeDetailView T4 ON T4.Id = T1.StatusId
    WHERE T4.Code='Rejected' AND (T2.StateId =@StateId OR @StateId IS NULL)
        AND (T2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (T2.DistrictId = @DistrictId OR @DistrictId IS NULL)
    GROUP BY T2.State,T2.StateCode
    ORDER BY T2.State


END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationAssets]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    select
        Sum(case when t1.AssetId =104 then 1 else 0 end) as Car,
        Sum(case when t1.AssetId =105 then 1 else 0 end) as Motorcycle,
        Sum(case when t1.AssetId =106 then 1 else 0 end) as Truck,
        Sum(case when t1.AssetId =107 then 1 else 0 end) as Tractor,
        Sum(case when t1.AssetId =108 then 1 else 0 end) as MotorBoat,
        Sum(case when t1.AssetId =109 then 1 else 0 end) as NonMotorBoat,
        Sum(case when t1.AssetId =97 then 1 else 0 end) as Cattle,
        Sum(case when t1.AssetId =98 then 1 else 0 end) as Goats,
        Sum(case when t1.AssetId =99 then 1 else 0 end) as Chickens,
        Sum(case when t1.AssetId =100 then 1 else 0 end) as Horses,
        Sum(case when t1.AssetId =101 then 1 else 0 end) as Camels,
        Sum(case when t1.AssetId =102 then 1 else 0 end) as Donkeys,
        Sum(case when t1.AssetId =103 then 1 else 0 end) as Poultry
    from HouseholdAssets t1
        inner join households t3 on t3.id=t1.HouseholdId
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t1.AssetNumber>0 and t4.code<>'Rejected' and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;
END



GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationByDistricts]
    @StatusId INT= NULL
AS
BEGIN

    DECLARE 
@SLA  INT,
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)


    SELECT COUNT(distinct t1.id) as households,
        Sum(case when t3.SexId =28 then 1 else 0 end) as male,
        Sum(case when t3.SexId =30 then 1 else 0 end) as female,
        t2.District as name, t2.DistrictCode  as code
    FROM GeoView t2
        left JOIN Households t1 ON t1.DistrictId=t2.DistrictId and t1.TypeId=1
        left join HouseholdMembers t3 on t3.HouseholdId=t1.id
    where t1.StatusId=@StatusId or @StatusId is null
    Group by t2.district,t2.DistrictCode
    order by t2.District;
END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationByRegion]
    @StatusId INT = NULL
AS
BEGIN

    DECLARE 
@SLA  INT,
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)


    SELECT COUNT(distinct t1.Id) as households,
        Sum(case when t3.SexId =28 then 1 else 0 end) as Male,
        Sum(case when t3.SexId =30 then 1 else 0 end) as Female,
        t2.region as name, t2.RegionCode  as code
    FROM GeoView t2
        left JOIN Households t1 ON t1.DistrictId=t2.DistrictId and t1.TypeId=1
        left join HouseholdMembers t3 on t3.HouseholdId=t1.id
    where t1.StatusId=@StatusId or @StatusId is null
    Group by t2.region,t2.RegionCode
    order by t2.region;
END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationEducation]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    select
        Sum(case when t1.MemberCanReadId =5 then 1 else 0 end) as ReadYes,
        Sum(case when t1.MemberCanReadId =6 then 1 else 0 end) as ReadNo,
        Sum(case when t1.MemberCanWriteId =5 then 1 else 0 end) as WriteYes,
        Sum(case when t1.MemberCanWriteId =6 then 1 else 0 end) as WriteNo,
        Sum(case when t1.HasAttendedSchoolId =5 and t1.SexId =28 then 1 else 0 end) as AttendedSchoolMale,
        Sum(case when t1.HasAttendedSchoolId =5 and t1.SexId =30 then 1 else 0 end) as AttendedSchoolFemale,
        Sum(case when t1.HasAttendedSchoolId =6 and t1.SexId =28 then 1 else 0 end) as NeverAttendedSchoolMale,
        Sum(case when t1.HasAttendedSchoolId =6 and t1.SexId =30 then 1 else 0 end) as NeverAttendedSchoolFemale,
        Sum(case when t1.IsAttendingSchoolId =5 and t1.SexId =28 then 1 else 0 end) as AttendingSchoolMale,
        Sum(case when t1.IsAttendingSchoolId =5 and t1.SexId =30 then 1 else 0 end) as AttendingSchoolFemale,
        Sum(case when t1.HighestSchoolLevelId =24 then 1 else 0 end) as PreSchool,
        Sum(case when t1.HighestSchoolLevelId =25 then 1 else 0 end) as LowerPrimary,
        Sum(case when t1.HighestSchoolLevelId =26 then 1 else 0 end) as UpperPrimary,
        Sum(case when t1.HighestSchoolLevelId =27 then 1 else 0 end) as Secondary,
        Sum(case when t1.HighestSchoolLevelId =29 then 1 else 0 end) as PostSecondary
    from HouseholdMembers t1
        inner join households t3 on t3.id=t1.id
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t4.code<>'Rejected' and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null);




END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationEmployment]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int




    select
        Sum(case when t1.HasWorkedInMonthId =5 then 1 else 0 end) as WorkedInMonthYes,
        Sum(case when t1.HasWorkedInMonthId =6 then 1 else 0 end) as WorkedInMonthNo,
        Sum(case when t1.IsJobSearchingId =5 then 1 else 0 end) as JobSearchingYes,
        Sum(case when t1.IsJobSearchingId =6 then 1 else 0 end) as JobSearchingNo,
        Sum(case when t1.SectorId =34 then 1 else 0 end) as Tourism,
        Sum(case when t1.SectorId =35 then 1 else 0 end) as Mining,
        Sum(case when t1.SectorId =36 then 1 else 0 end) as Fishing,
        Sum(case when t1.SectorId =37 then 1 else 0 end) as Agriculture,
        Sum(case when t1.SectorId =301 then 1 else 0 end) as Telecom,
        Sum(case when t1.SectorId =302 then 1 else 0 end) as Other

    from HouseholdMembers t1
        inner join households t3 on t3.id=t1.HouseholdId
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
    where (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;

END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationHealth]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int


    select
        Sum(case when t1.HasReceivedVaccineId =5 then 1 else 0 end) as VaccinationYes,
        Sum(case when t1.HasReceivedVaccineId =6 then 1 else 0 end) as VaccinationNo,
        Sum(case when t1.HasDisabilityId =5 then 1 else 0 end) as DisabilityYes,
        Sum(case when t1.HasDisabilityId =6 then 1 else 0 end) as DisabilityNo,
        Sum(case when t1.HasChronicIllnessId =5 then 1 else 0 end) as ChronicIllnessYes,
        Sum(case when t1.HasChronicIllnessId =6 then 1 else 0 end) as ChronicIllnessNo,
        Sum(case when t1.HasHealthInsuranceId =5 then 1 else 0 end) as InsuranceYes,
        Sum(case when t1.HasHealthInsuranceId =6 then 1 else 0 end) as InsuranceNo
    from HouseholdMembers t1
        inner join Households t3 on t3.id=t1.id
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t4.code<>'Rejected'
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;


END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationHousing]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int


    select
        Sum(case when t1.HouseTypeId =38 then 1 else 0 end) as Apartment,
        Sum(case when t1.HouseTypeId =39 then 1 else 0 end) as SeparatedHouse,
        Sum(case when t1.HouseTypeId =40 then 1 else 0 end) as Buus,
        Sum(case when t1.HouseTypeId =41 then 1 else 0 end) as Cariish,
        Sum(case when t1.HouseTypeId =42 then 1 else 0 end) as Jingaad,
        Sum(case when t1.HouseTypeId =43 then 1 else 0 end) as Tent,
        Sum(case when t1.HouseTypeId =44 then 1 else 0 end) as Other,
        Sum(case when t1.HouseOwnershipId =45 then 1 else 0 end) as Own,
        Sum(case when t1.HouseOwnershipId =46 then 1 else 0 end) as Rent,
        Sum(case when t1.HouseOwnershipId =47 then 1 else 0 end) as Work,
        Sum(case when t1.HouseOwnershipId =48 then 1 else 0 end) as RelativeFriend,
        Sum(case when t1.HouseOwnershipId =49 then 1 else 0 end) as Temporary,
        Sum(case when t1.IsLivingInIdpCampId =5 then 1 else 0 end) as IsIdpHouseholdYes,
        Sum(case when t1.IsLivingInIdpCampId =6 then 1 else 0 end) as IsIdpHouseholdNo,
        Sum(case when t1.HasToiletFacilityId =5 then 1 else 0 end) as HasToiletYes,
        Sum(case when t1.HasToiletFacilityId =6 then 1 else 0 end) as HasToiletNo,
        Sum(case when t1.ToiletId =72 then 1 else 0 end) as Flush,
        Sum(case when t1.ToiletId =73 then 1 else 0 end) as NonFlush,
        Sum(case when t1.ToiletId =74 then 1 else 0 end) as PitLatrine,
        Sum(case when t1.ToiletId =75 then 1 else 0 end) as ToiletOther,
        Sum(case when t1.WaterSourceId =50 then 1 else 0 end) as HomePiped,
        Sum(case when t1.WaterSourceId =51 then 1 else 0 end) as CompoundPiped,
        Sum(case when t1.WaterSourceId =52 then 1 else 0 end) as PublicTap,
        Sum(case when t1.WaterSourceId =53 then 1 else 0 end) as TubeWell,
        Sum(case when t1.WaterSourceId =54 then 1 else 0 end) as Well,
        Sum(case when t1.WaterSourceId =56 then 1 else 0 end) as Spring,
        Sum(case when t1.WaterSourceId =57 then 1 else 0 end) as WaterCatchment,
        Sum(case when t1.WaterSourceId =58 then 1 else 0 end) as Rainwater,
        Sum(case when t1.WaterSourceId =59 then 1 else 0 end) as DonkeyCarts,
        Sum(case when t1.WaterSourceId =60 then 1 else 0 end) as Tanker,
        Sum(case when t1.WaterSourceId =61 then 1 else 0 end) as SurfaceWater,
        Sum(case when t1.WaterSourceId =62 then 1 else 0 end) as WaterOther,
        Sum(case when t1.EnergySourceId =122 then 1 else 0 end) as Wood,
        Sum(case when t1.EnergySourceId =123 then 1 else 0 end) as Gas,
        Sum(case when t1.EnergySourceId =124 then 1 else 0 end) as Electricity,
        Sum(case when t1.EnergySourceId =125 then 1 else 0 end) as Biogas,
        Sum(case when t1.EnergySourceId =126 then 1 else 0 end) as Solar,
        Sum(case when t1.EnergySourceId =127 then 1 else 0 end) as Dung,
        Sum(case when t1.EnergySourceId =128 then 1 else 0 end) as EnergyOther
    from HouseholdCharacteristics t1
        inner join households t3 on t3.id=t1.HouseholdId
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t4.code<>'Rejected' and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;
END






GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationLand]
    @TypeId INT= NULL,
    @StateId INT= NULL,
    @RegionId INT= NULL,
    @DistrictId INT = NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int


    select
        Sum(case when t1.HasLandAccessId =5 then 1 else 0 end) as LandAccessYes,
        Sum(case when t1.HasLandAccessId =6 then 1 else 0 end) as LandAccessNo,
        Sum(case when t1.LandOwnershipId =89 then 1 else 0 end) as Owned,
        Sum(case when t1.LandOwnershipId =90 then 1 else 0 end) as Rented,
        Sum(case when t1.LandOwnershipId =91 then 1 else 0 end) as Free,
        Sum(case when t1.LandOwnershipId =92 then 1 else 0 end) as Community,
        Sum(case when t1.LandOwnershipId =93 then 1 else 0 end) as NGOs,
        Sum(case when t1.LandOwnershipId =94 then 1 else 0 end) as Other
    from HouseholdCharacteristics t1
        inner join households t3 on t3.Id=t1.HouseholdId
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t4.code<>'Rejected' and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;

END

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationServices]
    @TypeId INT= NULL,
    @StateId INT= NULL,
    @RegionId INT= NULL,
    @DistrictId INT= NULL
AS
BEGIN

    DECLARE 
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    select
        Sum(case when t1.PrimarySchoolNearbyId =5 then 1 else 0 end) as PrimarySchoolYes,
        Sum(case when t1.PrimarySchoolNearbyId =6 then 1 else 0 end) as PrimarySchoolNo,
        Sum(case when t1.QuranicSchoolNearbyId =5 then 1 else 0 end) as QuranicSchoolNearByYes,
        Sum(case when t1.QuranicSchoolNearbyId =6 then 1 else 0 end) as QuranicSchoolNearByNo,
        Sum(case when t1.ClinicFrequencyId =110 then 1 else 0 end) as Monthly,
        Sum(case when t1.ClinicFrequencyId =111 then 1 else 0 end) as Once24,
        Sum(case when t1.ClinicFrequencyId =112 then 1 else 0 end) as Twice,
        Sum(case when t1.ClinicFrequencyId =113 then 1 else 0 end) as Yearly,
        Sum(case when t1.ClinicFrequencyId =114 then 1 else 0 end) as YearLess,
        Sum(case when t1.ClinicFrequencyId =115 then 1 else 0 end) as Never
    from HouseholdServices t1
        inner join households t3 on t3.id=t1.HouseholdId
        inner join GeoView t2 on t2.DistrictId=t3.DistrictId
        left join SystemCodeDetails t4 on t4.id=t3.StatusId
    where t4.code<>'Rejected' and (t2.StateId=@StateId or @StateId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
;
END






GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardRegistrationState]
    @StatusId INT = NULL
AS
BEGIN

    DECLARE 
@SLA  INT,
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)

    SELECT COUNT(distinct t1.id) as households,
        Sum(case when t3.SexId =28 then 1 else 0 end) as Male,
        Sum(case when t3.SexId =30 then 1 else 0 end) as Female,
        t2.State as name, t2.StateCode as code
    FROM GeoView t2
        left JOIN Households t1 ON t1.DistrictId=t2.DistrictId and t1.TypeId=1
        left join HouseholdMembers t3 on t3.HouseholdId=t1.Id
    where t1.StatusId=@StatusId or @StatusId is null
    Group by t2.State,t2.StateCode
    order by t2.state;
END



GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[DashboardSummaryData]
AS
BEGIN
    DECLARE @SLA VARCHAR(100),
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int


    SET @SysCode='GF'
    SET @SysDetailCode='SLA_DAYS'
    SELECT @SLA = T1.Description
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    SELECT t1.Households, t2.Districts, t3.Grievances, t4.Closed
    FROM
        (SELECT count(*) Households
        from Households ) t1
CROSS JOIN
    (select count(distinct DistrictId) Districts
        from Households) t2
CROSS JOIN
(select count(*) Grievances
        from Grievances) t3
CROSS JOIN
(select count(*) Closed
        from Grievances
        where ClosedById is not null) t4
;



END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[DataSharingDetails]
    @PartnerId INT = NULL,
    @StatusId INT = NULL
AS
BEGIN
    SELECT
        t1.PartnerName AS partner,
        CONVERT(VARCHAR(10), t1.CreatedOn, 120) AS CreatedOn,
        t2.description AS [Status],
        t3.description AS DataFormat
    FROM
        DataRequests t0
        INNER JOIN
        partners t1 ON t1.id = t0.PartnerId
        INNER JOIN
        SystemCodeDetails t2 ON t2.id = t0.StatusId
        INNER JOIN
        SystemCodeDetails t3 ON t3.id = t0.DataFormatId
    WHERE  
        (t0.StatusId = @StatusId OR @StatusId IS NULL)
        AND (t0.PartnerId = @PartnerId OR @PartnerId IS NULL);
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[DataSharingSummary]
    @PartnerId INT = NULL,
    @StatusId INT = NULL


AS
BEGIN

    SELECT
        SUM(CASE WHEN t2.Code = 'Pending' THEN 1 ELSE 0 END) AS Pending,
        SUM(CASE WHEN t2.Code = 'Approved' THEN 1 ELSE 0 END) AS Approved,
        SUM(CASE WHEN t2.Code = 'Rejected' THEN 1 ELSE 0 END) AS Rejected,
        COUNT(*) AS total,
        t1.PartnerName AS partner
    FROM
        DataRequests t0
        INNER JOIN
        partners t1 ON t1.id = t0.PartnerId
        INNER JOIN
        SystemCodeDetails t2 ON t2.id = t0.StatusId
    WHERE  
            (t0.StatusId = @StatusId OR @StatusId IS NULL)
        AND (t0.PartnerId = @PartnerId OR @PartnerId IS NULL)
    GROUP BY 
            t1.PartnerName

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[DeleteHousehold]
    @Id INT

AS

BEGIN

    delete from HouseholdCharacteristics where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdServices where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdIncomes where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdAssets where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdEnrolments where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from VerificationVisitHouseholds where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdMembers where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

    delete from HouseholdMonthsAwayView where HouseholdId in 
(select id
    from households t1
    where t1.id=@Id);

--delete from Households t1 WHERE t1.Id=@Id;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC  [dbo].[DuplicateCheck]
    @Id INT,
    @Phone VARCHAR(150),
    @Name VARCHAR(150),
    @IdNumber VARCHAR(150)

AS
DECLARE @StatusId INT,
@ReasonId INT
BEGIN


    SET @StatusId =(select Id
    from SystemCodeDetailView
    where ParentCode='HRS' AND code='D');

    /*Duplicate by Name*/
    IF @Name IS NOT NULL AND EXISTS (
	SELECT 1
        FROM households t1
        WHERE CONCAT(t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames)=@Name and t1.id<>@Id
)
SET @ReasonId =(select id
    from SystemCodeDetailView
    where ParentCode='DR' AND code='Names');
    update households set StatusId=@StatusId, DuplicateReasonId=@ReasonId where id=@Id;

    INSERT INTO HouseholdDuplicates
        (HouseholdId,DuplicateId, ReasonId)
    SELECT @Id, t1.id, @ReasonId
    FROM households t1
    WHERE CONCAT(t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames)=@Name and t1.id<>@Id;


    /*Duplicate by Phone*/
    IF @Phone IS NOT NULL AND EXISTS (
	SELECT 1
        FROM households t1
        WHERE PhoneNumber=@Phone and t1.id<>@Id
)

SET @ReasonId =(select id
    from SystemCodeDetailView
    where ParentCode='DR' AND code='Phone');
    update households set StatusId=@StatusId, DuplicateReasonId=@ReasonId where id=@Id;

    INSERT INTO HouseholdDuplicates
        (HouseholdId,DuplicateId, ReasonId)
    SELECT @Id, t1.id, @ReasonId
    FROM households t1
    WHERE PhoneNumber=@Phone and t1.id<>@Id;


    /*Duplicate by Id Number*/
    IF @IdNumber IS NOT NULL AND EXISTS (
	SELECT 1
        FROM households t1
        WHERE IdentityNumber is not null and IdentityNumber=@IdNumber and t1.id<>@Id
)
SET @ReasonId =(select id
    from SystemCodeDetailView
    where ParentCode='DR' AND code='ID');
    update households set StatusId=@StatusId, DuplicateReasonId=@ReasonId where id=@Id;

    INSERT INTO HouseholdDuplicates
        (HouseholdId,DuplicateId, ReasonId)
    SELECT @Id, t1.id, @ReasonId
    FROM households t1
    WHERE  IdentityNumber is not null and IdentityNumber=@IdNumber and t1.id<>@Id;


END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROC [dbo].[FnGrievancesDetails]
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @StatusId int=null,
    @SexId int=null,
    @AdmissibilityId int=null
AS

begin
    SELECT t1.GrievanceNumber
	, TRY_CONVERT(DATE,t1.DateReceived,103) as DateReceived
	, t1.ReceiverName
	, t1.ReceiverAddress
	, t1.ReceiverTelephone
	, t3.description as sex
	, t1.NationalId
	, t4.description as admissibility
	, t1.ClaimantFullName
	, t1.ClaimantAddress
	, t1.ClaimantTelephone
	, t5.description as claimant_gender
	, t6.description as grievance_category
	, t1.GrievanceDescription as grievance_description
	, t7.description as status
	, t8.description as grievance_status
	, t2.district, t2.region, t2.state
    FROM grievances t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.SexId
        LEFT JOIN SystemCodeDetails t4 ON t4.id=t1.AdmissibilityId
        LEFT JOIN SystemCodeDetails t5 ON t5.id=t1.ClaimantGenderId
        LEFT JOIN SystemCodeDetails t6 ON t6.id=t1.GrievanceCategoryId
        LEFT JOIN SystemCodeDetails t7 ON t7.id=t1.StatusId
        LEFT JOIN SystemCodeDetails t8 ON t8.id=t1.GrievanceStatusId

    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.ClaimantGenderId=@SexId or @SexId is null)
        and (t1.AdmissibilityId=@AdmissibilityId or @AdmissibilityId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROC [dbo].[FnGrievancesSummary]
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @StatusId int=null,
    @SexId int=null,
    @AdmissibilityId int=null
AS
BEGIN
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM grievances t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.ClaimantGenderId=@SexId or @SexId is null)
        and (t1.AdmissibilityId=@AdmissibilityId or @AdmissibilityId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[GenerateApprovedDataRequest]
    @Id INT,
    @UserId VARCHAR(50)

AS

DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @FileName varchar(128)
DECLARE @NoOfHouseholds INT
DECLARE @RequiredFields VARCHAR(MAX)
DECLARE @SQL NVARCHAR(MAX)

BEGIN TRAN

-- Fetch allowed fields
SET @RequiredFields = (
        SELECT STRING_AGG(QUOTENAME(FieldName), ', ')
FROM DataRequestFields
WHERE DataRequestId = @Id AND IsAllowed = 1)

IF @RequiredFields IS NULL
	SET @ErrorMsg='No allowed fields found for the specified Data Request'

IF ISNULL(@ErrorMsg,'')<>''
BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END


IF EXISTS(SELECT 1
FROM DataRequestHouseholds
WHERE DataRequestId=@Id)

  BEGIN
    SELECT @NoOfHouseholds = COALESCE(T1.TargetHouseholds, (SELECT COUNT(*) FROM DataRequestHouseholds WHERE DataRequestId = @Id))
    FROM DataRequests T1
    WHERE T1.Id = @Id;

    -- Ensure @NoOfHouseholds is set to a default value (e.g., 0) if still NULL
    SET @NoOfHouseholds = COALESCE(@NoOfHouseholds, 0);

    -- Build and execute 
    SET @SQL = N'SELECT DISTINCT TOP ' + CAST(@NoOfHouseholds AS NVARCHAR) + ' ' + @RequiredFields + 
           ' FROM DataRequestHouseholdsExportView WHERE DataRequestId = @Id';

    EXEC sp_executesql @SQL, N'@Id INT', @Id;



    IF @@ERROR>0
BEGIN
        ROLLBACK TRAN
    END
 ELSE
   BEGIN
        COMMIT TRAN
        SELECT @Id  as DataRequestId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROC [dbo].[GenerateCommunityValidationHouseholds]
    @UserId VARCHAR(50),
    @StateId INT,
    @RegionId INT = NULL,
    @DistrictId INT = NULL,
    @CommunityId INT = NULL

AS
BEGIN
    DECLARE @StatusId INT;
    DECLARE @pendingstatusid INT;
    DECLARE @lastid INT;
    DECLARE @totalRecords INT;
    DECLARE @approvedstatusid INT;
    DECLARE @cvstatusid INT;
    DECLARE @ErrorMsg VARCHAR(256)

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    IF NOT  EXISTS(SELECT 1
    FROM Households T1
        INNER JOIN GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
    WHERE T1.TypeId = 1
        AND T1.StatusId = @approvedstatusid AND T2.StateId = @StateId) 
	SET @ErrorMsg='Missing households, Please ensure that the households for the selected geographical location have been approved in the system'


    --Raise error
    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END


    SELECT StatusId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'CVS' AND code = 'Pending';

    SELECT @pendingstatusid = Id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'Pending';

    SELECT @cvstatusid = Id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'CV';

    SELECT @approvedstatusid = id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'A';

    INSERT INTO CommunityValidations
        (
        CommunityId,
        DistrictId,
        RegionId,
        StateId,
        CreatedOn,
        CreatedById,
        StatusId,
        RegistrationPoints,
        households,
        rejected
        )
    VALUES
        (
            @CommunityId,
            @DistrictId,
            @RegionId,
            @StateId,
            GETDATE(),
            @UserId,
            @StatusId,
            0,
            0,
            0
    )


    SET @lastid = SCOPE_IDENTITY();

    INSERT INTO CommunityValidationLists
        (
        CommunityValidationId,
        households,
        CommunityId,
        StatusId,
        rejected
        )
    SELECT
        @lastid,
        COUNT(*) AS households,
        CommunityId,
        StatusId,
        0
    FROM
        households t1
        INNER JOIN
        GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
    WHERE 
        t1.CommunityId IS NOT NULL
        AND (t1.CommunityId = @CommunityId OR @CommunityId IS NULL)
        AND t1.TypeId = 1
        AND t1.StatusId = @approvedstatusid
        AND (t1.DistrictId = @DistrictId OR @DistrictId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t2.StateId = @StateId OR @StateId IS NULL)
    GROUP BY 
        CommunityId,StatusId;

    UPDATE CommunityValidations 
    SET RegistrationPoints = (
        SELECT COUNT(*)
    FROM CommunityValidationLists
    WHERE CommunityValidationId = @lastid
    )
    WHERE Id = @lastid;


    -- Insert new records into CommunityValidationListDetails
    INSERT INTO CommunityValidationListDetails
        (
        CommunityValidationListId,
        HouseholdId,
        StatusId
        )
    SELECT
        x.CommunityValidationListId,
        t1.id,
        @StatusId
    FROM
        households t1
        INNER JOIN
        GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
        INNER JOIN
        (SELECT CommunityId, id AS CommunityValidationListId
        FROM CommunityValidationLists
        WHERE CommunityValidationId = @lastid) x ON x.CommunityId = t1.CommunityId
    WHERE 
    t1.CommunityId IS NOT NULL
        AND (t1.CommunityId = @CommunityId OR @CommunityId IS NULL)
        AND t1.TypeId = 1
        AND t1.StatusId = @approvedstatusid
        AND (t1.DistrictId = @DistrictId OR @DistrictId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t2.StateId = @StateId OR @StateId IS NULL);

    -- Update StatusId in households table
    UPDATE t1
SET t1.StatusId = @cvstatusid
FROM households AS t1
        INNER JOIN CommunityValidationListDetails AS t2 ON t1.id = t2.HouseholdId
        INNER JOIN CommunityValidationLists AS t3 ON t3.id = t2.CommunityValidationListId
WHERE t3.CommunityValidationId = @lastid;

    -- Return the count of CommunityValidationLists for the given CommunityValidationId
    SELECT COUNT(*)
    FROM CommunityValidationLists
    WHERE CommunityValidationId = @lastid;


END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE      PROCEDURE [dbo].[GenerateDataRequestFile]
    @Id INT,
    @UserId VARCHAR(50),
    @FilePath VARCHAR(128),
    @DBServer varchar(30),
    @DBName varchar(30),
    @DBUser varchar(30),
    @DBPassword nvarchar(30)

AS
DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @FileName varchar(128)
DECLARE @NoOfHouseholds varchar(50)
DECLARE @FileExtension varchar(5)
DECLARE @FileCompression varchar(5)
DECLARE @FilePathName varchar(128)
DECLARE @SQLStmt varchar(8000)
DECLARE @FileExists bit
DECLARE @FileIsDirectory bit
DECLARE @FileParentDirExists bit
DECLARE @DatePart_Day char(2)
DECLARE @DatePart_Month char(2)
DECLARE @DatePart_Year char(4)
DECLARE @DatePart_Time char(4)
DECLARE @FilePassword nvarchar(64)
DECLARE @RequiredFields NVARCHAR(MAX)
DECLARE @SQL NVARCHAR(MAX)

BEGIN TRAN
-- Fetch allowed fields
SET @RequiredFields = (
        SELECT STRING_AGG(QUOTENAME(FieldName), ', ')
FROM DataRequestFields
WHERE DataRequestId = @Id AND IsAllowed = 1
    )

IF @RequiredFields IS NULL
	SET @ErrorMsg='No allowed fields found for the specified DataRequest'


IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END


IF EXISTS(SELECT 1
FROM DataRequestHouseholds
WHERE DataRequestId=@Id)
	BEGIN


    SELECT @NoOfHouseholds = T1.TargetHouseholds
    FROM DataRequests T1
    WHERE T1.Id = @Id

    IF @NoOfHouseholds IS NULL
      SELECT @NoOfHouseholds = COUNT(*)
    FROM DataRequestHouseholds
    WHERE DataRequestId=@Id

    -- Generate password
    EXEC UTILITY_SP_PWDGEN @Output=@FilePassword OUTPUT;

    SELECT @FileName='DATA_REQUEST_FILE'+CONVERT(VARCHAR,@Id)

    SET @DatePart_Day=CASE WHEN(DATEPART(D,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(D,GETDATE())) ELSE CONVERT(char(2),DATEPART(D,GETDATE())) END
    SET @DatePart_Month=CASE WHEN(DATEPART(M,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(M,GETDATE())) ELSE CONVERT(char(2),DATEPART(M,GETDATE())) END
    SET @DatePart_Year=CONVERT(char(4),DATEPART(YY,GETDATE()))
    SET @DatePart_Time=CASE WHEN(DATEPART(hour,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(hour,GETDATE()))+CASE WHEN(DATEPART(minute,GETDATE()))<10 THEN '0'+CONVERT(char(1),DATEPART(minute,GETDATE())) ELSE CONVERT(char(2),DATEPART(minute,GETDATE())) END ELSE CONVERT(char(2),DATEPART(hour,GETDATE()))+CASE WHEN(DATEPART(minute,GETDATE()))<10 THEN '0'+CONVERT(char(1),DATEPART(minute,GETDATE())) ELSE CONVERT(char(2),DATEPART(minute,GETDATE())) END END
    SET @FileName=@FileName+'_'+@DatePart_Day+@DatePart_Month+@DatePart_Year+'_'+@DatePart_Time
    SET @FilePathName=@FilePath+@FileName
    SET @FileExtension='.csv'
    SET @FileCompression='.rar'
    SET @FileName = @FileName + @FileCompression



    SET @SQLStmt='SQLCMD -S '+@DBServer +' -d ' + @DBName + ' -U ' + @DBUser + ' -P ' + @DBPassword  + ' -s , -W -Q ' + '"SET NOCOUNT ON;  WITH FilteredHouseholds AS (SELECT DISTINCT TOP '+@NoOfHouseholds+' '+ @RequiredFields +' FROM DataRequestHouseholdsExportView    WHERE DataRequestId = ' + CAST(@Id AS NVARCHAR) + ' ) SELECT * FROM FilteredHouseholds" | findstr /V /C:"-" /B> "'+ @FilePathName + @FileExtension +'"'

    --SELECT @SQLStmt
    EXEC xp_cmdshell @SQLStmt, NO_OUTPUT;
    SET @SQLStmt='"C:\\Program Files\\WinRAR\\rar.exe" a -m5 -hp' + @FilePassword + ' -ep -df ' + @FilePathName + @FileCompression + ' ' + @FilePathName + @FileExtension
    PRINT @SQLStmt
    EXEC xp_cmdshell @SQLStmt, NO_OUTPUT;


    UPDATE T1
        SET T1.FileName =@FileName,
            T1.FilePassword=@FilePassword,
            DateProcessed=GETDATE(),
           Processed=1
        FROM DataRequests T1
		WHERE T1.Id = @Id
    IF @@ERROR>0
BEGIN
        ROLLBACK TRAN
    END
 ELSE
   BEGIN
        COMMIT TRAN
        SELECT @Id  as DataRequestId
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- FUNCTION: public.get_clean_records(character varying)

-- DROP FUNCTION IF EXISTS public.get_clean_records(character varying);

CREATE     PROC  [dbo].[GetCleanRecords]
    @UserId VARCHAR(150)
AS
DECLARE @Id INT
BEGIN


    with
        x
        as
        (
            select t2.ParentKey
            from DataValidationExceptions t1 inner join CrfHouseholdMembers t2 on t2.Id=t1.CrfHouseholdMemberId
            where t1.CrfHouseholdMemberId is not null
        )
    select count(*) as clean
    from CrfHouseholds t1
        left join DataValidationExceptions t2 on t2.CrfHouseholdId =t1.id
        left join x on x.ParentKey=t1.ParentKey
    where t2.CrfHouseholdId is null and x.ParentKey is null;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROCEDURE [dbo].[GetDataRequestGeolocations]
    @Id INT,
    @UserId VARCHAR(50)
AS


DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @WelfareScoreExpressionCode VARCHAR(50)
DECLARE @StatusCode VARCHAR(50) ='USRH'
DECLARE @ExcludeHouseholds VARCHAR(50)
DECLARE @PartnerId INT



IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'


IF NOT  EXISTS(SELECT 1
FROM DataRequests
WHERE  Id = @Id) 
	SET @ErrorMsg='Invalid Data Request ,The Data Request does not exist in the system'



IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END

BEGIN

    --Pre-Populate the Data

    DECLARE @SQL NVARCHAR(MAX) = 'SELECT DISTINCT T1.* FROM GeoViewCommunity T1 WHERE 1 = 1 AND  ';


    DECLARE @StatesIdList NVARCHAR(MAX),@DistrictsIdList  NVARCHAR(MAX),@RegionsIdList NVARCHAR(MAX),@CommunitiesList NVARCHAR(MAX);

    --States
    SELECT @StatesIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
    FROM DataRequestDetails
    WHERE DataField = 'StatesId' AND DataRequestId = @Id;

    SET @StatesIdList = REPLACE(REPLACE(REPLACE(@StatesIdList, '[', ''), ']', ''), '''', '');


    ---Districts
    SELECT @DistrictsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
    FROM DataRequestDetails
    WHERE DataField = 'DistrictsId' AND DataRequestId = @Id;

    SET @DistrictsIdList = REPLACE(REPLACE(REPLACE(@DistrictsIdList, '[', ''), ']', ''), '''', '');


    --Regions
    SELECT @RegionsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
    FROM DataRequestDetails
    WHERE DataField = 'RegionsId' AND DataRequestId = @Id;

    SET @RegionsIdList = REPLACE(REPLACE(REPLACE(@RegionsIdList, '[', ''), ']', ''), '''', '');


    --Communities
    SELECT @CommunitiesList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
    FROM DataRequestDetails
    WHERE DataField = 'CommunitiesId' AND DataRequestId = @Id;

    SET @CommunitiesList = REPLACE(REPLACE(REPLACE(@CommunitiesList, '[', ''), ']', ''), '''', '');


    -- Add dynamic filters based on DataRequestDetails table
    SET @SQL = @SQL + STUFF((
        SELECT ' AND ' + 
            CASE
                WHEN DataField = 'StatesId' THEN 'T1.StateId IN (' + @StatesIdList + ')'
                WHEN DataField = 'RegionsId' THEN 'T1.RegionId IN (' + @RegionsIdList + ')'
                WHEN DataField = 'DistrictsId' THEN 'T1.DistrictId IN (' + @DistrictsIdList + ')'
                WHEN DataField = 'CommunitiesId' THEN 'T1.CommunityId IN (' + @CommunitiesList + ')'
            END
    FROM DataRequestDetails
    WHERE DataRequestId = @Id
    FOR XML PATH(''), TYPE
).value('.', 'NVARCHAR(MAX)'), 1, 5, '');
    -- Remove the leading ' AND '


    --PRINT  @SQL;
    EXEC sp_executesql @SQL;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROCEDURE [dbo].[GetDataRequestHouseholds]
    @UserId VARCHAR(50),
    @DataRequestCode VARCHAR(50)
AS
DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @SystemCodeDetailId INT
DECLARE @DataRequestStatusId INT
DECLARE @PartnerId INT

SET @SysCode='DataRequestStatus'
SET @SysDetailCode='Approved'

SELECT @DataRequestStatusId = T1.Id
FROM SystemCodeDetailView T1
WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode


SELECT @PartnerId = T1.PartnerId
FROM PartnerUsers T1
WHERE T1.UserId=@UserId AND T1.IsActive=1

IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

ELSE IF NOT  EXISTS(SELECT 1
FROM DataRequests T1
WHERE  T1.DataRequestCode = @DataRequestCode)
    SET @ErrorMsg='Invalid Data Request, Please ensure that the Data Request Id Provided is valid and has been approved'

ELSE IF NOT  EXISTS(SELECT 1
FROM PartnerUsers T1
WHERE  T1.UserId = @UserId)
    SET @ErrorMsg='Invalid Partner Account, Please ensure that the User account Provided is associated with a Partner Account'


ELSE IF NOT  EXISTS(SELECT 1
FROM DataRequests T1
    INNER JOIN SystemCodeDetailView T2 ON T1.DataFormatId = T2.Id
WHERE  T1.DataRequestCode = @DataRequestCode AND T2.Code ='API' AND T1.PartnerId =@PartnerId)
    SET @ErrorMsg='Invalid Data Request,please ensure that the Data Request Batch Code Provided is an API request'

IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END


RETURN 1 
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE     PROC [dbo].[GetEnrolledBeneficiaryProgrammes]
    @UserId VARCHAR(50) ,
    @BeneficiariesEnrollmentJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @BeneficiaryNo VARCHAR(50)
    DECLARE @ExitReasonCode VARCHAR(50)
    DECLARE @ExitReasonId VARCHAR(50)
    DECLARE @Id INT


    DECLARE @FeedbackResponse TABLE
    (
        HouseholdSrn VARCHAR(50),
        MemberSerialNumber VARCHAR(50),
        [Description] VARCHAR(1000),
        ProgrammeCode VARCHAR(50),
        IDNumber VARCHAR(50),
        BiometricID VARCHAR(50)
    );

    INSERT INTO @FeedbackResponse
        (HouseholdSrn,MemberSerialNumber,IDNumber,BiometricID,[Description])
    SELECT T1.HouseholdSrn, T1.MemberSerialNumber, T1.IDNumber, T1.BiometricID, '' AS [Description]
    FROM OPENJSON(@BeneficiariesEnrollmentJson)  
           WITH (
              MemberSerialNumber  VARCHAR(50) '$.MemberSerialNumber',
              HouseholdSrn  VARCHAR(50) '$.HouseholdSerialNumber',
              IDNumber  VARCHAR(50) '$.IDNumber',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              BiometricID  VARCHAR(50) '$.BiometricID') T1


    IF (ISNULL(@BeneficiariesEnrollmentJson,'')='')
	 SET @ErrorMsg='Invalid Beneficiairies Update details, Please Provide valid Beneficiairies Update details in the JSON format'


    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Beneficiary Number,provided Beneficiary Number does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT HouseholdSrn, MemberSerialNumber, ProgrammeCode, IDNumber
        FROM OPENJSON(@BeneficiariesEnrollmentJson)  WITH
            (
              MemberSerialNumber  VARCHAR(50) '$.MemberSerialNumber',
              HouseholdSrn  VARCHAR(50) '$.HouseholdSerialNumber',
              IDNumber  VARCHAR(50) '$.IDNumber',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              BiometricID  VARCHAR(50) '$.BiometricID'
            )
           )T2 ON T1.HouseholdSrn = T2.HouseholdSrn AND T2.MemberSerialNumber=T1.MemberSerialNumber AND T2.MemberSerialNumber IS NOT NULL
        LEFT JOIN HouseholdMembers T3 ON T3.SerialNumber = T2.MemberSerialNumber AND T2.MemberSerialNumber IS NOT NULL
           WHERE T3.Id IS NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,', Invalid Identity Number,provided Identity Number does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT BeneficiaryNo, ProgrammeCode, IDNumber
        FROM OPENJSON(@BeneficiariesEnrollmentJson)  WITH
            (
              BeneficiaryNo  VARCHAR(50) '$.MemberSerialNumber',
              HouseholdSrn  VARCHAR(50) '$.HouseholdSerialNumber',
              IDNumber  VARCHAR(50) '$.IDNumber',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              BiometricID  VARCHAR(50) '$.BiometricID'
            )
           )T2 ON T1.IDNumber = T2.IDNumber
        LEFT JOIN Households T3 ON T2.IDNumber = T3.IdentityNumber AND T2.IDNumber IS NOT NULL
           WHERE T3.Id IS NULL


    UPDATE T1 SET T1.DESCRIPTION = CONCAT(T1.DESCRIPTION,' , Invalid Programme Name,provided Programme Name does not exist in USR System')
     FROM @FeedbackResponse T1
        INNER JOIN ( SELECT T1.BeneficiaryNo, T1.ProgrammeCode, T1.IDNumber
        FROM OPENJSON(@BeneficiariesEnrollmentJson)  WITH
            (
              BeneficiaryNo  VARCHAR(50) '$.MemberSerialNumber',
              HouseholdSrn  VARCHAR(50) '$.HouseholdSerialNumber',
              IDNumber  VARCHAR(50) '$.IDNumber',
              ProgrammeCode  VARCHAR(50) '$.ProgrammeCode',
              BiometricID  VARCHAR(50) '$.BiometricID'
            ) T1 LEFT JOIN SystemCodeDetailView T2 ON T1.ProgrammeCode = T2.Code AND T2.ParentCode ='Programmes'
        WHERE T2.Code IS NULL
           )T2 ON T1.ProgrammeCode = T2.ProgrammeCode AND T1.ProgrammeCode IS NOT NULL


    IF EXISTS(SELECT 1
    FROM @FeedbackResponse
    WHERE [Description]<>'')
    BEGIN
        SELECT *
        FROM @FeedbackResponse
        WHERE [Description]<>''
        RETURN
    END

    SELECT DISTINCT
        T2.Code AS ProgrammeCode,
        T2.[Description] AS ProgrammeName,
        T4.Srn AS HouseholdSrn,
        T1.BeneficiaryNo
    FROM
        HouseholdEnrolments T1
        INNER JOIN
        Households T4 ON T1.HouseholdId = T4.Id
        INNER JOIN HouseholdMembers T5 ON T5.HouseholdId = T4.Id
        INNER JOIN
        SystemCodeDetailView T2
        ON T1.ProgrammeId = T2.Id
        INNER JOIN
        (
        SELECT
            T1.HouseholdSrn,
            T1.MemberSerialNumber,
            T2.Id AS ProgrammeId,
            T1.IDNumber
        FROM
            OPENJSON(@BeneficiariesEnrollmentJson)  
            WITH
            (
                MemberSerialNumber  VARCHAR(50) '$.MemberSerialNumber',
                HouseholdSrn        VARCHAR(50) '$.HouseholdSerialNumber',
                IDNumber            VARCHAR(50) '$.IDNumber',
                ProgrammeCode       VARCHAR(50) '$.ProgrammeCode'
            ) T1
            LEFT JOIN
            SystemCodeDetailView T2
            ON T1.ProgrammeCode = T2.Code
                AND T2.ParentCode = 'Programmes'
    ) T3
        ON T4.Srn = T3.HouseholdSrn
    WHERE 
    (T5.SerialNumber = T3.MemberSerialNumber OR T3.MemberSerialNumber IS NULL)
        OR (T4.IdentityNumber = T3.IDNumber OR T3.IDNumber IS NULL)
        OR (T1.ProgrammeId = T3.ProgrammeId OR T3.ProgrammeId IS NULL);

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     PROC [dbo].[GetGrievancesDetails]
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @StatusId int=null,
    @SexId int=null,
    @AdmissibilityId int=null
AS

begin
    SELECT t1.GrievanceNumber
	, TRY_CONVERT(DATE,t1.DateReceived,103) as DateReceived
	, t1.ReceiverName
	, t1.ReceiverAddress
	, t1.ReceiverTelephone
	, t3.description as sex
	, t1.NationalId
	, t4.description as admissibility
	, t1.ClaimantFullName
	, t1.ClaimantAddress
	, t1.ClaimantTelephone
	, t5.description as claimant_gender
	, t6.description as grievance_category
	, t1.GrievanceDescription as grievance_description
	, t7.description as status
	, t8.description as grievance_status
	, t2.district, t2.region, t2.state
    FROM grievances t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.SexId
        LEFT JOIN SystemCodeDetails t4 ON t4.id=t1.AdmissibilityId
        LEFT JOIN SystemCodeDetails t5 ON t5.id=t1.ClaimantGenderId
        LEFT JOIN SystemCodeDetails t6 ON t6.id=t1.GrievanceCategoryId
        LEFT JOIN SystemCodeDetails t7 ON t7.id=t1.StatusId
        LEFT JOIN SystemCodeDetails t8 ON t8.id=t1.GrievanceStatusId

    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.ClaimantGenderId=@SexId or @SexId is null)
        and (t1.AdmissibilityId=@AdmissibilityId or @AdmissibilityId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE     PROC [dbo].[GetGrievancesSummary]
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @StatusId int=null,
    @SexId int=null,
    @AdmissibilityId int=null
AS
BEGIN
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM grievances t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.ClaimantGenderId=@SexId or @SexId is null)
        and (t1.AdmissibilityId=@AdmissibilityId or @AdmissibilityId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[GetHHWithExceptionRecords]
    @UserId VARCHAR(50)
AS
DECLARE @Id INT

BEGIN

    with
        x
        as
        (
            select t2.ParentKey
            from datavalidationexceptions t1
                inner join crfhouseholdmembers t2 on t2.id=t1.CRFHouseholdMemberId
            where t1.CRFHouseholdMemberId is not null
        )
    select count(distinct t1.id) as exceptions
    from crfhouseholds t1
        left join DataValidationExceptions t2 on t2.CrfHouseholdId =t1.id
        left join x on x.ParentKey=t1.ParentKey
    where t2.CrfHouseholdId is not null or x.ParentKey is not null;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE  [dbo].[GetHouseholdEnrolmentDetails]
    @StateId INt NULL,
    @RegionId INT NULL,
    @DistrictId INT NULL,
    @CentreId INT NULL,
    @StatusId INT NULL,
    @ProgrammeId INT NULL
AS
BEGIN
    SELECT
        t1.srn
	, t1.identitynumber
	, t3.description as identitytype
	, CONCAT (t1.firstname,' ',t1.lastname,t1.othernames) as applicantname
	, t4.description as isapplicanthead
	, t1.phonenumber
	, t1.address	
	, t2.district, t2.region, t2.state 
    , t0.enrolmentdate
	, t5.description as programme
    FROM HouseholdEnrolments t0
        INNER JOIN households t1 on t1.id=t0.householdid
        INNER JOIN GeoView t2 ON t2.districtid=t1.districtid
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.identitytypeid
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.isapplicantheadid
        INNER JOIN SystemCodeDetails t5 ON t5.id=t0.programmeid
        INNER JOIN FeedbackUpdateDetails t6 ON t6.id=t0.feedbackupdatedetailid
        INNER JOIN FeedbackUpdates t7 ON t7.id=t6.feedbackupdateid
    WHERE t7.statusid=290
        and (t2.stateid=@StateId or @StateId is null)
        and (t2.districtid=@DistrictId or @DistrictId is null)
        and (t2.regionid=@RegionId or @RegionId is null)
        and (t1.statusid=@StatusId or @StatusId is null)
        and (t0.programmeid=@ProgrammeId or @ProgrammeId is null);
end;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE     PROC [dbo].[GetHouseholdEnrolmentSummary]
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @CentreId int=null,
    @StatusId int=null,
    @ProgrammeId int=null
AS
BEGIN
    RETURN
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM HouseholdEnrolments t0
        INNER JOIN households t1 on t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        INNER JOIN FeedbackUpdateDetails t6 ON t6.id=t0.FeedbackUpdateDetailId
        INNER JOIN FeedbackUpdates t7 ON t7.id=t6.FeedbackUpdateId
    WHERE t7.StatusId=290
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t0.ProgrammeId=@ProgrammeId or @ProgrammeId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[GetHouseholdStatusSummary]
AS
SELECT
    T2.[Description] AS Status,
    COUNT(T1.Id) AS HouseholdCount
FROM
    Households T1
    INNER JOIN
    SystemCodeDetailView T2 ON T1.StatusId = T2.Id
GROUP BY 
    T2.[Description]
ORDER BY 
    HouseholdCount DESC;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC [dbo].[GetLandingDashboardReport]
AS
BEGIN
    -- Declare variables to store the counts
    DECLARE @Registered INT;
    DECLARE @Updates INT;
    DECLARE @Complaints INT;

    -- Get the count of records in UsrHouseholds
    SELECT @Registered = COUNT(*)
    FROM UsrHouseholds;

    -- Get the count of records in Households where TypeId = 3
    SELECT @Updates = COUNT(*)
    FROM Households
    WHERE TypeId = 3;

    -- Get the count of records in Grievances where Status.Code = 'Closed'
    SELECT @Complaints = COUNT(*)
    FROM Grievances g
        INNER JOIN SystemCodeDetailView s ON g.StatusId = s.Id
    WHERE s.Code = 'Closed';

    -- Return the results
    SELECT
        @Registered AS Registered,
        @Updates AS Updates,
        @Complaints AS Complaints;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE        PROCEDURE [dbo].[GetPartnerApprovedDataRequest]
    @Id INT,
    @UserId VARCHAR(50)

AS

DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @FileName varchar(128)
DECLARE @PartnerId INT
DECLARE @RequiredFields VARCHAR(MAX)
DECLARE @SQL NVARCHAR(MAX)


SELECT @PartnerId=PartnerId
FROM PartnerUsers
WHERE UserId=@UserId

IF EXISTS(SELECT 1
FROM DataRequests
WHERE Id=@Id)

  BEGIN

    SELECT *
    FROM DataRequestHouseholdsView
    WHERE DataRequestId=@Id AND PartnerId=@PartnerId

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROCEDURE [dbo].[GetPartnerGeomaster]
AS

SELECT
    T1.State AS StateName,
    T1.StateCode AS StateCode,
    T1.Region AS RegionName,
    T1.RegionCode AS RegionCode,
    T1.District AS DistrictName,
    T1.DistrictCode AS DistrictCode
FROM GEOVIEW T1
order by  DistrictCode
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROCEDURE [dbo].[GetPartnerSystemCodeOptions]
AS
DECLARE @json NVARCHAR(MAX)
SET @json = (SELECT Value
from SystemSettings
where [key] = 'DownloadableSystemCodeOptions')

SELECT T1.Code AS SystemCode,
    T1.Description AS SystemCodeDescription,
    T2.[Description] AS SystemCodeOption
FROM SystemCodeDetails T1
    INNER JOIN SystemCodes T2 ON T1.SystemCodeId =T2.Id
WHERE T2.Code IN(
    SELECT value
FROM OPENJSON(
   @json)   
)
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[GetPreviewDataRequestHouseholds]
    @Id INT,
    @UserId VARCHAR(50)
AS

DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @WelfareScoreExpressionCode VARCHAR(50)
DECLARE @StatusCode VARCHAR(50) ='USRH'
DECLARE @ExcludeHouseholds VARCHAR(50)
DECLARE @PartnerId INT

IF NOT  EXISTS(SELECT 1
FROM AspNetUsers
WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'
  
  ELSE IF NOT  EXISTS(SELECT 1
FROM DataRequests
WHERE  Id = @Id) 
	SET @ErrorMsg='Invalid Data Request ,The Data Request does not exist in the system'



IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
    RAISERROR(@ErrorMsg,16,1)
    RETURN
END

BEGIN TRAN




--Pre-Populate the Data
DECLARE @SQL NVARCHAR(MAX) = '
    WITH FilteredHouseholds AS (
    SELECT DISTINCT T1.*
    FROM DataRequestHouseholdQueryView T1
    INNER JOIN HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
    INNER JOIN HouseholdServices T13 ON T1.HouseholdId = T13.HouseholdId
    INNER JOIN GeoViewCommunity T3 ON T1.CommunityId = T3.CommunityId
    LEFT JOIN HouseholdMembers T6 ON T1.HouseholdId = T6.HouseholdId
    LEFT JOIN SystemCodeDetailView T7 ON T6.RelationshipId = T7.Id
    LEFT JOIN SystemCodeDetailView T8 ON T6.SexId = T8.Id
    LEFT JOIN SystemCodeDetailView T9 ON T6.IdentityTypeId = T9.Id
    LEFT JOIN
        (SELECT T1.HouseholdId, SUM(DISTINCT T1.AssetNumber) AS AssetNumber
        FROM HouseholdAssets T1
                INNER JOIN SystemCodeDetailView T2 ON T1.AssetTypeId = T2.Id
        WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Livestock''  GROUP BY T1.HouseholdId) T11 ON T1.HouseholdId = T11.HouseholdId
    LEFT JOIN
        (SELECT T1.HouseholdId, T1.AssetId, SUM(DISTINCT T1.AssetNumber) AS AssetNumber
        FROM HouseholdAssets T1
                INNER JOIN SystemCodeDetailView T2 ON T1.AssetId = T2.Id
        WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Durable''  GROUP BY T1.HouseholdId,T1.AssetId) T12 ON T1.HouseholdId = T12.HouseholdId
        LEFT JOIN HouseholdIncomes T14 ON T1.HouseholdId = T14.HouseholdId
    WHERE 1=1 AND T1.HouseholdStatus=''' + @StatusCode + ''' AND ';


DECLARE @StatesIdList VARCHAR(MAX),@DistrictsIdList  VARCHAR(MAX),@RegionsIdList VARCHAR(MAX),@CommunitiesList VARCHAR(MAX);

--States
SELECT @StatesIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'StatesId' AND DataRequestId = @Id;

SET @StatesIdList = REPLACE(REPLACE(REPLACE(@StatesIdList, '[', ''), ']', ''), '''', '');


---Districts
SELECT @DistrictsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'DistrictsId' AND DataRequestId = @Id;

SET @DistrictsIdList = REPLACE(REPLACE(REPLACE(@DistrictsIdList, '[', ''), ']', ''), '''', '');


--Regions
SELECT @RegionsIdList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'RegionsId' AND DataRequestId = @Id;

SET @RegionsIdList = REPLACE(REPLACE(REPLACE(@RegionsIdList, '[', ''), ']', ''), '''', '');


--Communities
SELECT @CommunitiesList = STRING_AGG(QUOTENAME(DataValueOne, ''''), ', ')
FROM DataRequestDetails
WHERE DataField = 'CommunitiesId' AND DataRequestId = @Id;

SET @CommunitiesList = REPLACE(REPLACE(REPLACE(@CommunitiesList, '[', ''), ']', ''), '''', '');


-- Add dynamic filters based on DataRequestDetails table
SET @SQL = @SQL + STUFF((
    SELECT ' AND ' +
        CASE
            WHEN DataField = 'StatesId' THEN 'T3.StateId IN(' + @StatesIdList + ')'
            WHEN DataField = 'RegionsId' THEN 'T3.RegionId IN(' + @RegionsIdList + ')'
            WHEN DataField = 'DistrictsId' THEN 'T3.DistrictId IN(' + @DistrictsIdList + ')'
            WHEN DataField = 'CommunitiesId' THEN 'T3.CommunityId IN(' + @CommunitiesList + ')'
            WHEN DataField = 'IdentityTypeId' THEN 'T6.IdentityTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SexId' THEN 'T6.SexId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'RelationshipId' THEN 'T6.RelationshipId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsMotherResidentId' THEN 'T6.IsMotherResidentId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsFatherResidentId' THEN 'T6.IsFatherResidentId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsAttendingSchoolId' THEN 'T6.IsAttendingSchoolId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsPregnantId' THEN 'T6.IsPregnantId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasDisabilityId' THEN 'T6.HasDisabilityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MaritalStatusId' THEN 'T6.MaritalStatusId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MemberCanWriteId' THEN 'T6.MemberCanWriteId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasWorkedInMonthId' THEN 'T6.HasWorkedInMonthId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'MonthMainActivityId' THEN 'T6.MonthMainActivityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasChronicIllnessId' THEN 'T6.HasChronicIllnessId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsMalnutritionedId' THEN 'T6.IsMalnutritionedId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasHealthInsuranceId' THEN 'T6.HasHealthInsuranceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'CurrentSchoolLevelId' THEN 'T6.CurrentSchoolLevelId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsJobSearchingId' THEN 'T6.IsJobSearchingId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SectorId' THEN 'T6.SectorId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HouseTypeId' THEN 'T2.HouseTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'NumberOfRooms' THEN 'T2.HouseTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsIdpHouseholdId' THEN 'T2.IsIdpHouseholdId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'IsNonIdpLivingAroundCampId' THEN 'T2.IsNonIdpLivingAroundCampId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ChangeLivingArrangementId' THEN 'T2.ChangeLivingArrangementId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ToiletFacilitySharedBy' THEN 'T2.ToiletFacilitySharedBy = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'WaterSourceId' THEN 'T2.WaterSourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ElectricitySourceId' THEN 'T2.ElectricitySourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'EnergySourceId' THEN 'T2.EnergySourceId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasToiletFacilityId' THEN 'T2.HasToiletFacilityId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ToiletId' THEN 'T2.ToiletId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasLandAccessId' THEN 'T2.HasLandAccessId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HasLivestockId' THEN 'T10.Id IS NOT NULL AND T10.AssetNumber > 0'
            WHEN DataField = 'DurableGoodId' THEN 'T11.Id IS NOT NULL AND T11.AssetNumber > 0'
            WHEN DataField = 'TypeOfDurableGood' THEN ' T11.Id IS NOT AND T11.AssetId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'SourceOfIncomeId' THEN ' T14.Id IS NOT NULL AND T14.IncomeTypeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HealthFacilityTravelTimeId' THEN ' T13.HealthFacilityTravelTimeId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'PrimarySchoolNearbyId' THEN ' T13.PrimarySchoolNearbyId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'QuranicSchoolNearById' THEN ' T13.QuranicSchoolNearById = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'HealthFacilityDistance' THEN ' T13.HealthFacilityDistance = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'ClinicFrequencyId' THEN ' T13.ClinicFrequencyId = ' + QUOTENAME(DataValueOne, '''')
            WHEN DataField = 'Age' THEN 'EXISTS (
                SELECT 1 
                FROM HouseholdMembers HM
                WHERE HM.HouseholdId = T1.HouseholdId 
                AND HM.Age <= ' + QUOTENAME(DataValueOne, '''') + '
            )'
            -- Add additional cases as needed
            ELSE '1 = 1' -- default case to handle unexpected DataField values
        END

FROM DataRequestDetails
WHERE DataRequestId = @Id
FOR XML PATH(''), TYPE
).value('.', 'NVARCHAR(MAX)'), 1, 5, '')
-- Remove the leading ' AND '

--Check for 'TotalHouseholds' and set the limit
DECLARE @TotalHouseholds INT;
SET @TotalHouseholds = (
    SELECT TOP 1
    CAST(DataValueOne AS INT)
FROM DataRequestDetails
WHERE DataField = 'TargetHouseholds' AND DataRequestId = @Id);


--Check the Expression Code
DECLARE @WelfareScore VARCHAR(50), @WelfareScore2 VARCHAR(50);
SELECT @WelfareScoreExpressionCode = T2.Code
FROM DataRequests T1
    INNER JOIN SystemCodeDetailView T2 ON T1.WelfareScoreExpressionId = T2.Id
WHERE T1.Id = @Id

SELECT @WelfareScore = T1.WelfareScore, @PartnerId= T1.PartnerId
FROM DataRequests T1
WHERE T1.Id=@Id

IF @WelfareScoreExpressionCode IS NOT NULL AND @WelfareScoreExpressionCode ='BETWEEN'
BEGIN
    SELECT @WelfareScore =T1.WelfareScore2
    FROM DataRequests T1
    WHERE T1.Id=@Id

    SET @SQL = @SQL + ' AND T1.WelfareScore' + @WelfareScoreExpressionCode +' '+@WelfareScore +' AND '+@WelfareScore2 +'';
END
ELSE 
BEGIN
    IF @WelfareScore IS NOT NULL
   SET @SQL = @SQL + ' AND T1.WelfareScore ' + @WelfareScoreExpressionCode+''+@WelfareScore+'';
END

-- Exclude the households that have already been shared
select @ExcludeHouseholds = T2.Code
from DataRequests T1
    INNER JOIN SystemCodeDetailView T2 ON T1.ExludePreviousHouseholdsId = T2.Id
WHERE T2.ParentCode='BA' AND T1.Id = @Id

IF @ExcludeHouseholds IS NOT NULL AND @ExcludeHouseholds ='Yes'
SET @SQL = @SQL + ' AND T1.HouseholdId NOT IN (
    SELECT HouseholdId
    FROM DataRequestHouseholds T1
    INNER JOIN  DataRequests T2 ON T1.DataRequestId = T2.Id  
    WHERE T2.PartnerId = ' + CAST(@PartnerId AS NVARCHAR) + '
)';


-- Apply the limit if specified
IF @TotalHouseholds IS NOT NULL
BEGIN
    SET @SQL = @SQL + ') 
    SELECT TOP ' + CAST(@TotalHouseholds AS NVARCHAR) + '* FROM FilteredHouseholds ORDER BY WelfareScore';
END
ELSE
BEGIN
    SET @SQL = @SQL + ') 
    SELECT * FROM FilteredHouseholds ORDER BY WelfareScore';
END

EXEC sp_executesql @SQL;

IF @@ERROR>0
BEGIN
    ROLLBACK TRAN
END
		ELSE
		BEGIN
    COMMIT TRAN
    SELECT @Id AS DataRequestId, 'Success' AS [Description]
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROC [dbo].[GetProposedIndices]
AS
BEGIN
    SELECT
        CONCAT('CREATE   NONCLUSTERED INDEX IX_',REPLACE(REPLACE(OBJECT_NAME(d.[object_id]),']',''),'[]',''),'_', ISNULL(d.equality_columns,inequality_columns), '   ON  ' 
 ,OBJECT_NAME(d.[object_id]), '( ',  d.equality_columns,  d.inequality_columns , ') INCLUDE ( ',  d.included_columns,  ') ;' )
    FROM sys.dm_db_missing_index_details AS d
        INNER JOIN sys.dm_db_missing_index_groups AS g
        ON d.index_handle = g.index_handle
        INNER JOIN sys.dm_db_missing_index_group_stats AS s
        ON g.index_group_handle = s.group_handle
    WHERE d.database_id = DB_ID()
        AND OBJECTPROPERTY(d.[object_id], 'IsMsShipped') = 0;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     PROC [dbo].[GetRecertificationDetails]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @CentreId int = NULL,
    @StatusId int = NULL,
    @SurveyDate date = NULL
AS
BEGIN
    SELECT t1.srn
	, t1.IdentityNumber
	, t3.description as identitytype
	, CONCAT (t1.FirstName,' ',t1.LastName,t1.OtherNames) as applicantname
	, t4.description as is_applicant_head
	, t1.PhoneNumber
	, t1.address	
	, t2.district, t2.region, t2.state 
	, t6.name as registrationpoint
	, t7.name as registrationplan
	, TRY_CONVERT(DATE,t1.SurveyDate, 103)
	, t5.description as Status
    FROM HouseholdUpdates t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
        INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     PROC [dbo].[GetRecertificationSummary]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @CentreId int = NULL,
    @StatusId int = NULL
AS
BEGIN

    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM HouseholdUpdates t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROC [dbo].[GetUpdatesDetails]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @StatusId int = NULL,
    @ChangeTypeId int = NULL
AS
BEGIN
    SELECT t1.srn
	
	, CONCAT (t1.FirstName,' ',t1.LastName,t1.OtherNames) as applicantname
	, t1.PhoneNumber
	, t2.district, t2.region, t2.state 
	, t6.description as update_type
	, TRY_CONVERT(DATE,t1.CreatedOn, 103) as CreatedOn
	, TRY_CONVERT(DATE,t1.ApprovedOn, 103) as ApprovedOn
	, t5.description as Status
    FROM changes t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t0.StatusId
        INNER JOIN SystemCodeDetails t6 ON t6.id=t0.ChangeTypeId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.ChangeTypeId=@ChangeTypeId or @ChangeTypeId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.StatusId=@StatusId or @StatusId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE     PROC [dbo].[GetUpdatesSummary]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @StatusId int = NULL,
    @ChangeTypeId int = NULL
AS

begin
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM changes t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.StatusId=@StatusId or @StatusId is null)
        and (t0.ChangeTypeId=@ChangeTypeId or @ChangeTypeId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROC [dbo].[GrievanceSLASummary]
    @CategoryId INT,
    @UserId varchar(100)
AS
BEGIN

    DECLARE 
@SLA  INT,
@SysCode  VARCHAR(50),
@SysDetailCode  VARCHAR(50)
    DECLARE @StatusId int

    DECLARE @ErrorMsg varchar(128)
    IF NOT EXISTS(SELECT 1
    FROM [AspnetUsers]
    WHERE Id=@UserId)
	SET @ErrorMsg='Please specify valid UserId parameter'

    IF ISNULL(@ErrorMsg,'')<>''
		BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    SET @SysCode='GF'
    SET @SysDetailCode='SLA_DAYS'
    SELECT @SLA = T1.Description
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    SELECT
        SUM (CASE WHEN t1.ClosedById IS NULL AND DATEDIFF(DAY,GETDATE(),t1.CreatedOn)<=@SLA then 1 else 0 END) OpenWith,
        SUM (CASE WHEN t1.ClosedById IS NULL AND DATEDIFF(DAY,GETDATE(),t1.CreatedOn)> @SLA then 1 else 0 END) OpenOutside,
        SUM (CASE WHEN t1.ClosedById IS NOT null AND DATEDIFF(DAY,GETDATE(),t1.DateClosed)<=@SLA then 1 else 0 END) ClosedWithin,
        SUM (CASE WHEN t1.ClosedById IS NOT null AND DATEDIFF(DAY,GETDATE(),t1.DateClosed)>@SLA then 1 else 0 END) ClosedOutside
    FROM Grievances t1
    WHERE t1.GrievanceCategoryId=@CategoryId or @CategoryId is null;
END





GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[HouseholdDetails]
    @TypeId int,
    @StateId int,
    @RegionId int,
    @DistrictId int,
    @CentreId int,
    @StatusId int,
    @StartDate datetime =NULL,
    @EndDate datetime = NULL
AS

BEGIN
    SELECT t1.srn
	, t1.IdentityNumber
	, t3.description as identitytype
	, CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) as applicantname
	, t4.description as isapplicanthead
	, t1.PhoneNumber
	, t1.address	
	, t2.community as village, t2.district, t2.region, t2.state 
	, t6.name as registrationpoint
	, t7.name as registrationplan
	, TRY_CONVERT(DATE,t1.SurveyDate,103) AS SurveyDate
	, t5.description as Status
    FROM households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
        INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
    WHERE t1.TypeId=@TypeId
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.SurveyDate >=@StartDate or @StartDate is null)
        and (t1.SurveyDate <=@EndDate or @EndDate is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROC [dbo].[HouseholdEnrolmentSummary]
    @TypeId int=null,
    @StateId int=null,
    @RegionId int=null,
    @DistrictId int=null,
    @CentreId int=null,
    @StatusId int=null,
    @ProgrammeId int=null
AS
BEGIN
    RETURN
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM HouseholdEnrolments t0
        INNER JOIN households t1 on t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        INNER JOIN FeedbackUpdateDetails t6 ON t6.id=t0.FeedbackUpdateDetailId
        INNER JOIN FeedbackUpdates t7 ON t7.id=t6.FeedbackUpdateId
    WHERE t7.StatusId=290
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t0.ProgrammeId=@ProgrammeId or @ProgrammeId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE     PROC [dbo].[HouseholdsSummary]
    @TypeId INT = NULL,
    @StateId INT = NULL ,
    @RegionId INT = NULL,
    @DistrictId INT = NULL,
    @CentreId INT = NULL,
    @StatusId INT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SELECT COUNT(*) as Count, t2.community village, t2.district, t2.region, t2.state
    FROM households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
    WHERE t1.TypeId=@TypeId OR @TypeId IS NULL
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.SurveyDate>=@StartDate or @StartDate is null)
        and (t1.SurveyDate<=@EndDate or @EndDate is null)
    GROUP BY t2.community,t2.district,t2.region,t2.state;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[HouseholdSummaryRegions]
    @TypeId INT,
    @StateId INT,
    @RegionId INT,
    @DistrictId INT,
    @CentreId INT,
    @StatusId INT,
    @StartDate DATETIME,
    @EndDate DATETIME

AS
BEGIN
    SELECT COUNT(*) as Count, t2.region, t2.state
    FROM households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
    WHERE t1.TypeId=@TypeId
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.SurveyDate>=@StartDate or @StartDate is null)
        and (t1.SurveyDate<=@EndDate or @EndDate is null)
    GROUP BY t2.region,t2.state;
end;

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[HouseholdSummaryStates]
    @TypeId INT,
    @StateId INT,
    @RegionId INT,
    @DistrictId INT,
    @CentreId INT,
    @StatusId INT,
    @StartDate DATETIME,
    @EndDate DATETIME

AS
BEGIN

    SELECT COUNT(*) as Count, t2.state
    FROM households t1
        INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
    WHERE t1.TypeId=@TypeId
        and (t2.StateId=@StateId or @StatusId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t1.SurveyDate>=@StartDate or @StartDate is null)
        and (t1.SurveyDate<=@EndDate or @EndDate is null)
    GROUP BY t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[HouseholdSummaryVillages]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL,
    @CentreId INT = NULL,
    @StatusId INT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SELECT
        COUNT(*) AS [count],
        t2.community AS village,
        t2.district,
        t2.region,
        t2.state
    FROM
        households t1
        INNER JOIN
        GeoViewCommunity t2 ON t2.CommunityId = t1.CommunityId
    WHERE
        t1.TypeId = @TypeId
        AND (t2.StateId = @StateId OR @StateId IS NULL)
        AND (t2.DistrictId = @DistrictId OR @DistrictId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t1.RegistrationCentreId = @CentreId OR @CentreId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t1.StatusId = @StatusId OR @StatusId IS NULL)
        AND (t1.SurveyDate >= @StartDate OR @StartDate IS NULL)
        AND (t1.SurveyDate <= @EndDate OR @EndDate IS NULL)
    GROUP BY
        t2.community,
        t2.district,
        t2.region,
        t2.state;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROC [dbo].[PreviewHouseholdDataRequest]
    @UserId VARCHAR(100) ,
    @HouseholdQueryJson NVARCHAR(MAX)
AS
BEGIN



    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SystemCode VARCHAR(100)
    DECLARE @SystemCodeDetail VARCHAR(100)
    DECLARE @StatusId INT
    DECLARE @ScopeId INT
    DECLARE @DynamicSQL NVARCHAR(MAX);
    DECLARE @StatusCode VARCHAR(10) = 'USRH';
    DECLARE @StatesIdList VARCHAR(MAX);
    DECLARE @RegionsIdList VARCHAR(MAX);
    DECLARE @DistrictsIdList VARCHAR(MAX);
    DECLARE @CommunitiesIdList VARCHAR(MAX);
    DECLARE @WelfareScore FLOAT,@ExludePreviousHouseholdsId INT, @WelfareScore2 FLOAT,@ExcludeHouseholds VARCHAR(50),@WelfareScoreExpressionId INT, @WelfareScoreExpressionCode VARCHAR(50), @PartnerId INT;


    -- Check for valid User
    IF NOT EXISTS (SELECT 1
    FROM AspNetUsers
    WHERE Id = @UserId)
    BEGIN
        SET @ErrorMsg = 'Invalid User, Please ensure that the User account Provided has been registered in the USR system';
        RAISERROR(@ErrorMsg, 16, 1);
        RETURN;
    END

    -- Check for valid Household Query JSON
    IF ISNULL(@HouseholdQueryJson, '') = ''
    BEGIN
        SET @ErrorMsg = 'Invalid Household Data Request, the provided household query is invalid';
        RAISERROR(@ErrorMsg, 16, 1);
        RETURN;
    END


    -- Initialize Dynamic SQL
    SET @DynamicSQL = N'
    SELECT COUNT(DISTINCT T1.Id) AS TotalCount
    FROM Households T1
    INNER JOIN HouseholdCharacteristics T5 ON T1.Id = T5.HouseholdId
    INNER JOIN HouseholdMembers T2 ON T1.Id = T2.HouseholdId
    INNER JOIN GeoViewCommunity T3 ON T3.CommunityId = T1.CommunityId
    INNER JOIN HouseholdServices T14 ON T1.Id = T14.HouseholdId
    LEFT JOIN SystemCodeDetailView T4 ON T1.IdentityTypeId = T4.Id
    LEFT JOIN SystemCodeDetailView T6 ON T1.StatusId = T6.Id
    LEFT JOIN SystemCodeDetailView T7 ON T2.SexId = T7.Id
    LEFT JOIN SystemCodeDetailView T8 ON T2.RelationshipId = T8.Id
    LEFT JOIN SystemCodeDetailView T9 ON T2.MaritalStatusId = T9.Id
    LEFT JOIN SystemCodeDetailView T10 ON T2.IdentityTypeId = T10.Id
    LEFT JOIN (SELECT  T1.HouseholdId,SUM(DISTINCT T1.AssetNumber) AS AssetNumber
               FROM HouseholdAssets T1
               INNER JOIN SystemCodeDetailView T2 ON T1.AssetTypeId = T2.Id
               WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Livestock''  GROUP BY T1.HouseholdId) T11 ON T1.Id = T11.HouseholdId
    LEFT JOIN (SELECT  T1.HouseholdId,T1.AssetId,SUM(DISTINCT T1.AssetNumber) AS AssetNumber
               FROM HouseholdAssets T1
               INNER JOIN SystemCodeDetailView T2 ON T1.AssetId = T2.Id
               WHERE T2.ParentCode = ''Asset Type'' AND T2.Code = ''Durable''  GROUP BY T1.HouseholdId,T1.AssetId) T12 ON T1.Id = T12.HouseholdId
    LEFT JOIN HouseholdIncomes T13 ON T1.Id = T13.HouseholdId
   WHERE T6.Code=''' + @StatusCode + '''';

    --WHERE T6.Code IN (''AR'', ''A'', ''R'', ''V'', ''SPR'', ''AER'', ''RPS'', ''RPE'', ''AER'')';

    -- Append dynamic WHERE clauses based on JSON filters
    -- List of all Selected States
    SELECT @StatesIdList = STRING_AGG(CAST(value AS NVARCHAR(MAX)), ', ')
    FROM OPENJSON(
        JSON_QUERY(REPLACE(JSON_VALUE(@HouseholdQueryJson, '$.StatesId'), '"', ''))
    )
    WITH (value NVARCHAR(MAX) '$');


    -- List of all Selected Regions
    SELECT @RegionsIdList = STRING_AGG(CAST(value AS NVARCHAR(MAX)), ', ')
    FROM OPENJSON(
        JSON_QUERY(REPLACE(JSON_VALUE(@HouseholdQueryJson, '$.RegionsId'), '"', ''))
    )
    WITH (value NVARCHAR(MAX) '$');


    -- List of all Selected Districts
    SELECT @DistrictsIdList = STRING_AGG(CAST(value AS NVARCHAR(MAX)), ', ')
    FROM OPENJSON(
        JSON_QUERY(REPLACE(JSON_VALUE(@HouseholdQueryJson, '$.DistrictsId'), '"', ''))
    )
    WITH (value NVARCHAR(MAX) '$');


    -- List of all Selected Districts
    SELECT @CommunitiesIdList = STRING_AGG(CAST(value AS NVARCHAR(MAX)), ', ')
    FROM OPENJSON(
        JSON_QUERY(REPLACE(JSON_VALUE(@HouseholdQueryJson, '$.CommunitiesId'), '"', ''))
        )
        WITH (value NVARCHAR(MAX) '$');



    SELECT @WelfareScore =T1.WelfareScore, @WelfareScore2 = T1.WelfareScore2, @WelfareScoreExpressionId = T1.WelfareScoreExpressionId, @ExludePreviousHouseholdsId = T1.ExludePreviousHouseholdsId
    FROM (
        SELECT *
        FROM OPENJSON(@HouseholdQueryJson)
                WITH (
                        WelfareScore  FLOAT '$.WelfareScore',
                        WelfareScore2 FLOAT '$.WelfareScore2',
                        WelfareScoreExpressionId INT '$.WelfareScoreExpressionId',
                        ExludePreviousHouseholdsId INT  '$.ExludePreviousHouseholdsId'
                )
         )T1


    --- Pass the Filters to the Dynamic SQL
    IF @StatesIdList IS NOT NULL AND LEN(@StatesIdList) > 0
         SET @DynamicSQL += N' AND T3.StateId IN (' + @StatesIdList + ')';

    IF @RegionsIdList IS NOT NULL AND LEN(@RegionsIdList) > 0
         SET @DynamicSQL += N' AND T3.RegionId IN (' + @RegionsIdList + ')';

    IF @DistrictsIdList IS NOT NULL AND LEN(@DistrictsIdList) > 0
         SET @DynamicSQL += N' AND T3.DistrictId IN (' + @DistrictsIdList + ')';

    IF @CommunitiesIdList IS NOT NULL AND LEN(@CommunitiesIdList) > 0
         SET @DynamicSQL += N' AND T3.CommunityId IN (' + @CommunitiesIdList + ')';

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IdentityTypeId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IdentityTypeId = ' + QUOTENAME( CAST(JSON_VALUE(@HouseholdQueryJson, '$.IdentityTypeId') AS INT ), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.SexId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.SexId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.SexId') AS INT ), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.RelationshipId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.RelationshipId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.RelationshipId') AS INT ), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsMotherResidentId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsMotherResidentId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsMotherResidentId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsFatherResidentId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsFatherResidentId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsFatherResidentId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsAttendingSchoolId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsAttendingSchoolId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsAttendingSchoolId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsPregnantId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsPregnantId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsPregnantId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasDisabilityId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.HasDisabilityId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasDisabilityId') AS INT ), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.MaritalStatusId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.MaritalStatusId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.MaritalStatusId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.MemberCanWriteId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.MemberCanWriteId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.MemberCanWriteId')AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasWorkedInMonthId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.HasWorkedInMonthId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasWorkedInMonthId')AS INT), '''');


    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.MonthMainActivityId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.MonthMainActivityId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.MonthMainActivityId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.SectorId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.SectorId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.SectorId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasChronicIllnessId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.HasChronicIllnessId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasChronicIllnessId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasReceivedVaccineId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.HasReceivedVaccineId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasReceivedVaccineId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasHealthInsuranceId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.HasHealthInsuranceId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasHealthInsuranceId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsMalnutritionedId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsMalnutritionedId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsMalnutritionedId') AS INT), '''');


    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.CurrentSchoolLevelId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.CurrentSchoolLevelId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.CurrentSchoolLevelId')AS INT), '''');


    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsJobSearchingId') AS INT ) > 0
        SET @DynamicSQL += N' AND T2.IsJobSearchingId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsJobSearchingId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HouseTypeId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.HouseTypeId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HouseTypeId') AS INT), '''');


    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.NumberOfRooms') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.NumberOfRooms = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.NumberOfRooms') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HouseOwnershipId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.HouseOwnershipId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HouseOwnershipId')AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsIdpHouseholdId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.IsIdpHouseholdId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsIdpHouseholdId')AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsNonIdpLivingAroundCampId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.IsNonIdpLivingAroundCampId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.IsNonIdpLivingAroundCampId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.ChangeLivingArrangementId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.ChangeLivingArrangementId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.ChangeLivingArrangementId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.ToiletFacilitySharedBy') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.ToiletFacilitySharedBy = ' + QUOTENAME(JSON_VALUE(@HouseholdQueryJson, '$.ToiletFacilitySharedBy'), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.WaterSourceId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.WaterSourceId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.WaterSourceId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.ElectricitySourceId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.ElectricitySourceId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.ElectricitySourceId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.EnergySourceId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.EnergySourceId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.EnergySourceId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasToiletFacilityId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.HasToiletFacilityId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasToiletFacilityId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.ToiletId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.ToiletId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.ToiletId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasLandAccessId') AS INT ) > 0
        SET @DynamicSQL += N' AND T5.HasLandAccessId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HasLandAccessId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.LivestockId') AS INT ) > 0
        SET @DynamicSQL += N' AND T11.Id IS NOT NULL AND T11.AssetNumber > 0';

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.DurableGoodId') AS INT ) > 0
        SET @DynamicSQL += N' AND T12.Id IS NOT NULL AND T12.AssetNumber > 0';

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.TypeOfDurableGood') AS INT ) > 0
        SET @DynamicSQL += N' AND T12.Id IS NOT NULL AND T12.AssetId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.TypeOfDurableGood') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.SourceOfIncomeId') AS INT ) > 0
        SET @DynamicSQL += N' AND T13.Id IS NOT NULL AND T13.IncomeTypeId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.SourceOfIncomeId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HealthFacilityTravelTimeId') AS INT ) > 0
        SET @DynamicSQL += N' AND T14.HealthFacilityTravelTimeId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HealthFacilityTravelTimeId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.PrimarySchoolNearbyId') AS INT ) > 0
        SET @DynamicSQL += N' AND T14.PrimarySchoolNearbyId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.PrimarySchoolNearbyId') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.QuranicSchoolNearById') AS INT ) > 0
        SET @DynamicSQL += N' AND  T14.QuranicSchoolNearById = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.QuranicSchoolNearById') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.HealthFacilityDistance') AS INT ) > 0
        SET @DynamicSQL += N'  AND T14.HealthFacilityDistance = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.HealthFacilityDistance') AS INT), '''');

    IF CAST(JSON_VALUE(@HouseholdQueryJson, '$.ClinicFrequencyId') AS INT ) > 0
        SET @DynamicSQL += N'  AND  T14.ClinicFrequencyId = ' + QUOTENAME(CAST(JSON_VALUE(@HouseholdQueryJson, '$.ClinicFrequencyId') AS INT), '''');

    -- Continue appending other filters similarly IF THEY EXIST...

    SELECT @WelfareScoreExpressionCode = T1.Code
    FROM SystemCodeDetailView T1
    WHERE T1.Id =@WelfareScoreExpressionId



    IF @WelfareScoreExpressionCode IS NOT NULL AND @WelfareScoreExpressionCode ='BETWEEN'
        BEGIN
        SET @DynamicSQL += N'  AND T1.WelfareScore' + @WelfareScoreExpressionCode +' '+@WelfareScore +' AND '+@WelfareScore2 +'';
    END
        ELSE 
        BEGIN
        IF @WelfareScore IS NOT NULL
                 SET @DynamicSQL += N'  AND T1.WelfareScore ' + @WelfareScoreExpressionCode+' '+CAST(@WelfareScore AS VARCHAR)+'';
    END

    -- Exclude the households that have already been shared
    SELECT @ExcludeHouseholds = T1.Code
    from SystemCodeDetailView T1
    where T1.Id = @ExludePreviousHouseholdsId AND T1.ParentCode='BA'

    SELECT @PartnerId= T1.PartnerId
    FROM PartnerUsers T1
    WHERE T1.UserId=@UserId

    IF @ExcludeHouseholds IS NOT NULL AND @ExcludeHouseholds ='Yes'
        SET @DynamicSQL += N' AND T1.Id NOT IN (
        SELECT HouseholdId
        FROM DataRequestHouseholds T1
        INNER JOIN  DataRequests T2 ON T1.DataRequestId = T2.Id  
        WHERE T2.PartnerId = ' + CAST(@PartnerId AS NVARCHAR) + '
        )';

    -- Execute the dynamic SQL
    EXEC sp_executesql @DynamicSQL, N'@StatusCode NVARCHAR(10)', @StatusCode;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE       PROC [dbo].[ProcessedUploadIBRFeedback]
    @UserId VARCHAR(50),
    @Records INT,
    @FileName VARCHAR(100),
    @FilePath VARCHAR(100),
    @FeedbackJson NVARCHAR(MAX)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId int
    DECLARE @TargetPlanId int
    DECLARE @FeedBackStatusId int
    DECLARE @ProgrammeId int
    DECLARE @ProgrammeCode VARCHAR(50)
    DECLARE @GenderCode VARCHAR(40)
    DECLARE @GenderId INT
    DECLARE @Id INT
    DECLARE @FeedbackId INT
    DECLARE @FeedbackDetailId INT
    DECLARE @BenefityTypeCode VARCHAR(40)
    DECLARE @BenefityTypeId INT
    DECLARE @HouseholdSRN  VARCHAR(50)
    DECLARE @HouseholdId  VARCHAR(50)

    DECLARE @InsertedFeedbackDetails TABLE
    (
        FeedbackId INT,
        HouseholdSrn VARCHAR(50),
        FeedbackDetailId INT,
        BeneficiaryNo VARCHAR(50)
    );

    SET @SysCode='FeedbackUpdatesStatus'
    SET @SysDetailCode='Pending'


    SELECT @FeedBackStatusId = T1.Id
    FROM SystemCodeDetailView T1
    WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

    IF (ISNULL(@FeedbackJson,'')='')
	 SET @ErrorMsg='Invalid Feedback Update details, Please Provide valid Feedback Update details in the JSON format'

    SELECT @ProgrammeCode = ProgrammeCode
    FROM OPENJSON(@FeedbackJson)  
           WITH (
		      ProgrammeCode  VARCHAR(50) '$.ProgrammeCode'
			)

    SELECT @HouseholdSRN = Srn
    FROM OPENJSON(@FeedbackJson)  
           WITH (
		      Srn  VARCHAR(50) '$.HouseholdSrn'
			)

    SELECT @GenderCode = GenderCode
    FROM OPENJSON(@FeedbackJson)  
           WITH (
		      GenderCode  VARCHAR(50) '$.Gender'
			)

    SELECT @BenefityTypeCode = BenefitType
    FROM OPENJSON(@FeedbackJson)  WITH
            (
			   Benefits  nvarchar(max)  '$.Benefits' as JSON
			 )
			 OUTER APPLY OPENJSON (Benefits) WITH 
			 (
                BenefitType VARCHAR(50) '$.BenefitType'        
		 )

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    IF NOT  EXISTS(SELECT 1
    FROM SystemCodeDetailView
    WHERE ParentCode ='BenefitTypes' AND Code = @BenefityTypeCode)
	SET @ErrorMsg='Invalid Benefit Type, Please ensure that the Benefit Type Provided has been registered in the USR system'

   ELSE IF  NOT  EXISTS(SELECT 1
    FROM Households
    WHERE Srn = @HouseholdSRN)
	SET @ErrorMsg='Invalid Household SRN, Please ensure the Household SRN Provided has been registered in the USR system'
  

   ELSE IF  NOT  EXISTS(SELECT 1
    FROM SystemCodeDetailView
    WHERE ParentCode ='Programmes' AND Code = @ProgrammeCode)
	SET @ErrorMsg='Invalid Programme Name, Please ensure the Programme Name Provided has been registered in the USR system'
  
  ELSE IF NOT  EXISTS(SELECT 1
    FROM SystemCodeDetailView
    WHERE ParentCode='Sex' AND Code = @GenderCode) 
	SET @ErrorMsg='Invalid Gender, Please Provide valid Gender Options that have been registered in the USR system'

    DECLARE @ProgName VARCHAR(30)
    SELECT @ProgName = [Description]
    FROM SystemCodeDetailView
    WHERE ParentCode ='Programmes' AND Code = @ProgrammeCode

    SELECT @ProgrammeId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Programmes' AND Code = @ProgrammeCode

    SELECT @HouseholdId = Id
    FROM Households
    WHERE Srn = @HouseholdSRN


    IF  EXISTS(SELECT 1
    FROM HouseholdEnrolments
    WHERE HouseholdId = @HouseholdId AND ProgrammeId = @ProgrammeId)
	SET @ErrorMsg='Household with the given SRN Number is already enrolled in the Programme, Please Provide a valid Household SRN Number that has not been enrolled in the Programme'

    SELECT @GenderId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='Sex' AND Code = @GenderCode

    SELECT @BenefityTypeId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode ='BenefitTypes' AND Code = @BenefityTypeCode

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN
    INSERT INTO FeedbackUpdates
        (CreatedById,CreatedOn,RecordsCount,StatusId,[FileName],FilePath,Processed)
    SELECT @UserId, GETDATE(), @Records, @FeedBackStatusId, @FileName, @FilePath, 0 as Processed
    ;

    SET @FeedbackId=SCOPE_IDENTITY();

    INSERT INTO FeedbackUpdateDetails
        (FeedbackUpdateId, ProgrammeId, MemberSrn, Srn, FirstName, MiddleName, LastName, FourthName, GeographicalLocation, BenePhoneNumber, BeneficiaryNo, RegistrationDate, EnrolmentDate, GenderId, ProcessResult)
    OUTPUT INSERTED.FeedbackUpdateId, INSERTED.Srn,INSERTED.Id,INSERTED.BeneficiaryNo INTO @InsertedFeedbackDetails (FeedbackId, HouseholdSrn, FeedbackDetailId,BeneficiaryNo)
    SELECT
        @FeedbackId,
        @ProgrammeId,
        T1.MemberSrn,
        T1.HouseholdSrn,
        T1.FirstName,
        T1.MiddleName,
        T1.LastName,
        T1.FourthName,
        T1.GeographicalLocation,
        T1.BenePhoneNumber,
        T1.BeneficiaryNo,
        TRY_CONVERT(date, T1.RegistrationDate, 103) as RegistrationDate,
        TRY_CONVERT(date, T1.EnrolmentDate, 103) as EnrolmentDate,
        @GenderId,
        0 as ProcessResult
    FROM
        (
    SELECT *
        FROM OPENJSON(@FeedbackJson) 
    WITH (
        HouseholdSrn VARCHAR(50) '$.HouseholdSrn',
        MemberSrn VARCHAR(50) '$.MemberSrn',
        FirstName VARCHAR(50) '$.FirstName',
        MiddleName VARCHAR(50) '$.MiddleName',
        LastName VARCHAR(50) '$.LastName',
        FourthName VARCHAR(50) '$.FourthName',
        GeographicalLocation VARCHAR(50) '$.GeographicalLocation',
        ProgrammeCode VARCHAR(50) '$.ProgrammeCode',
        BenePhoneNumber VARCHAR(50) '$.BenePhoneNumber',
        BeneficiaryNo VARCHAR(50) '$.BeneficiaryNo',
        RegistrationDate VARCHAR(50) '$.RegistrationDate',
        EnrolmentDate VARCHAR(50) '$.EnrolmentDate'
    )
) T1



    INSERT INTO FeedBackBenefits
        (DetailId, BenefitTypeId, Amount, BenefitName, DateReceived)
    SELECT
        ID.FeedbackDetailId,
        @BenefityTypeId,
        T1.Amount,
        T1.BenefitName,
        TRY_CONVERT(date, T1.DateReceived, 103) as DateReceived
    FROM
        (
    SELECT *
        FROM OPENJSON(@FeedbackJson) 
    WITH (
        Srn  VARCHAR(50) '$.HouseholdSrn',
        BeneficiaryNo  VARCHAR(50) '$.BeneficiaryNo',
        Benefits nvarchar(max) '$.Benefits' as JSON
    )
    OUTER APPLY OPENJSON(Benefits) 
    WITH 
    (
        BenefitName VARCHAR(50) '$.BenefitName',
        BenefitType VARCHAR(50) '$.BenefitType',
        Amount DECIMAL '$.Amount',
        DateReceived VARCHAR(50) '$.DateReceived'
    )
) T1
        INNER JOIN @InsertedFeedbackDetails ID
        ON ID.HouseholdSrn = T1.Srn
            AND ID.BeneficiaryNo = T1.BeneficiaryNo;

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @FeedbackId AS FeedbackId, 'Success' AS [Description]
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[RecertificationDetails]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @CentreId int = NULL,
    @StatusId int = NULL,
    @SurveyDate date = NULL
AS
BEGIN
    SELECT t1.srn
	, t1.IdentityNumber
	, t3.description as identitytype
	, CONCAT (t1.FirstName,' ',t1.LastName,t1.OtherNames) as applicantname
	, t4.description as is_applicant_head
	, t1.PhoneNumber
	, t1.address	
	, t2.district, t2.region, t2.state 
	, t6.name as registrationpoint
	, t7.name as registrationplan
	, TRY_CONVERT(DATE,t1.SurveyDate, 103)
	, t5.description as Status
    FROM HouseholdUpdates t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
        INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[RecertificationSummary]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @CentreId int = NULL,
    @StatusId int = NULL
AS
BEGIN

    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM HouseholdUpdates t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE [dbo].[RegistrationSampleSet]
    @UserId VARCHAR(MAX) = NULL,
    @Registration_period_id INT = NULL,
    @sample_size INT = NULL,
    @state_id INT = NULL,
    @region_id INT = NULL,
    @district_id INT = NULL,
    @notes VARCHAR(MAX) = NULL,
    @verification_type_id INT = NULL
AS
BEGIN
    DECLARE @code_id INT, @lastid INT, @totalRecords INT, @open_status_id INT, @approved_status_id INT, @recommended_status_id INT;
    DECLARE @visit_type VARCHAR(MAX);

    SET @code_id = (SELECT id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'Pending');
    SET @open_status_id = (SELECT id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'RCS' AND code = 'Open');
    SET @visit_type = (SELECT code
    FROM SystemCodeDetailView
    WHERE id = @verification_type_id);
    SET @recommended_status_id = (SELECT id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'V');
    SET @approved_status_id = (SELECT id
    FROM SystemCodeDetailView
    WHERE ParentCode = 'HRS' AND code = 'USRH');

    IF @visit_type = 'Random'
    BEGIN
        SET @totalRecords = (SELECT COUNT(*)
        FROM households t1
            INNER JOIN GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
        WHERE t1.StatusId = @approved_status_id
            AND (t1.DistrictId = @district_id OR @district_id IS NULL)
            AND (t2.RegionId = @region_id OR @region_id IS NULL)
            AND (t2.StateId = @state_id OR @state_id IS NULL)
            AND (t1.RegistrationPeriodId = @registration_period_id OR @registration_period_id IS NULL)
                            );
    /*
        IF @totalRecords < @sample_size
        BEGIN
            THROW 50000, 'Requested sample size of ' + CAST(@sample_size AS VARCHAR(10)) + ' is greater than the available ' + CAST(@totalRecords AS VARCHAR(10)) + ' approved record(s)', 1;
            RETURN -1;
        END;

        INSERT INTO VerificationVisits (RegistrationPeriodId, households, captured, VerificationTypeId, DistrictId, RegionId, StateId, notes, StatusId, CreatedById, CreatedOn)
        VALUES (@registration_period_id, @sample_size, 0, @verification_type_id, @district_id, @region_id, @state_id, @notes, @open_status_id, @UserId, GETDATE())
        
        
        OUTPUT inserted.id INTO @lastid;

        INSERT INTO VerificationVisitHouseholds (VerificationVisitId, StatusId, HouseholdId)
        SELECT @lastid, @code_id, t1.id
        FROM households t1 
        INNER JOIN GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
        WHERE t1.StatusId = @approved_status_id 
        AND (t1.DistrictId = @district_id OR @district_id IS NULL)
        AND (t2.RegionId = @region_id OR @region_id IS NULL)
        AND (t2.StateId = @state_id OR @state_id IS NULL)
        AND (t1.RegistrationPeriodId = @registration_period_id OR @registration_period_id IS NULL)
        ORDER BY NEWID()
        OFFSET 0 ROWS
        FETCH NEXT @sample_size ROWS ONLY;
    END
    ELSE
    BEGIN
        SET @totalRecords = (SELECT COUNT(*) 
                             FROM households t1 
                             INNER JOIN GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
                             WHERE t1.StatusId = @recommended_status_id 
                             AND (t1.DistrictId = @district_id OR @district_id IS NULL)
                             AND (t2.RegionId = @region_id OR @region_id IS NULL)
                             AND (t2.StateId = @state_id OR @state_id IS NULL)
                             AND (t1.RegistrationPeriodId = @registration_period_id OR @registration_period_id IS NULL)
                            );

        IF @totalRecords <= 0
        BEGIN
            THROW 50000, 'Sorry, there are no households recommended for verification', 1;
            RETURN -1;
        END;

        INSERT INTO VerificationVisits (RegistrationPeriodId, households, captured, VerificationTypeId, DistrictId, RegionId, StateId, notes, StatusId, CreatedById, CreatedOn)
        VALUES (@registration_period_id, 0, 0, @verification_type_id, @district_id, @region_id, @state_id, @notes, @open_status_id, @user_id, GETDATE())
        OUTPUT inserted.id INTO @lastid;

        INSERT INTO VerificationVisitHouseholds (VerificationVisitId, StatusId, HouseholdId)
        SELECT @lastid, @code_id, t1.id
        FROM households t1 
        INNER JOIN GEOVIEW t2 ON t1.DistrictId = t2.DistrictId
        WHERE t1.StatusId = @recommended_status_id 
        AND (t1.DistrictId = @district_id OR @district_id IS NULL)
        AND (t2.RegionId = @region_id OR @region_id IS NULL)
        AND (t2.StateId = @state_id OR @state_id IS NULL);

        UPDATE VerificationVisits
        SET households = (SELECT COUNT(*) FROM VerificationVisitHouseholds WHERE VerificationVisitId = @lastid)
        WHERE id = @lastid;
    END;

    SET @code_id = (SELECT id FROM SystemCodeDetailView WHERE ParentCode = 'HRS' AND code = 'InVerification');

    UPDATE t1
    SET t1.StatusId = @code_id
    FROM households AS t1 
    INNER JOIN VerificationVisitHouseholds AS t2 ON t2.HouseholdId = t1.id
    WHERE t2.VerificationVisitId = @lastid;

    RETURN @lastid;
    */
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE    PROCEDURE [dbo].[sp_ReturnFields]
    (
    @TableName	varchar(100),
    @OneLine	bit=0
)
WITH
    EXECUTE AS CALLER
AS
SET DEADLOCK_PRIORITY LOW
Declare @FieldStr	varchar(4000),
		@FieldName	Varchar(100)
IF not Exists (select Name
from syscolumns
Where ID = object_Id(@TableName))
	BEGIN
    Print 'Invalid Object Name'
    Return
END
	ELse
	BEGIN
    Declare Fields Cursor For select Name
    from syscolumns
    Where ID = object_Id(@TableName)
    ORDER BY colid
    set  @FieldStr = ''
    Open Fields
    Fetch Next From Fields INTO @FieldName
    while @@Fetch_Status = 0
		Begin
        Set @FieldStr = @FieldStr + ',' + Case @OneLine When 0 Then '' Else Char(10) End + @FieldName
        Fetch Next From Fields INTO @FieldName
    End
    Close Fields
    Deallocate Fields
END

Set @FieldStr = right(@FieldStr,len(@FieldStr)-1)
Print @FieldStr



GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- FUNCTION: public.get_clean_records(character varying)

-- DROP FUNCTION IF EXISTS public.get_clean_records(character varying);

CREATE     PROC  [dbo].[SynchUsrDatabase]
    @UserId VARCHAR(50)
AS
DECLARE @ApprovedStatusId INT
BEGIN

    SET @ApprovedStatusId =(select Id
    from SystemCodeDetailView
    where ParentCode='HRS' AND code='USRH');

    update households set StatusId=@ApprovedStatusId;

    INSERT INTO UsrHouseholds
        (HouseholdId, WelfareScore)
    SELECT t1.id, t1.WelfareScore
    FROM households t1
        left join UsrHouseholds t2 on t2.HouseholdId=t1.id
    where t1.WelfareScore is not null and t2.id is null;

    return 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE       PROC  [dbo].[UpdateScopeDataImports]
    @UserId VARCHAR(150),
    @Id INT
AS
BEGIN

    update ScopeDataImports  set records=0,WithExceptions=0  where Id=@Id;

    RETURN 1;
END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROC [dbo].[UpdatesDetails]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @StatusId int = NULL,
    @ChangeTypeId int = NULL
AS
BEGIN
    SELECT t1.srn
	
	, CONCAT (t1.FirstName,' ',t1.LastName,t1.OtherNames) as applicantname
	, t1.PhoneNumber
	, t2.district, t2.region, t2.state 
	, t6.description as update_type
	, TRY_CONVERT(DATE,t1.CreatedOn, 103) as CreatedOn
	, TRY_CONVERT(DATE,t1.ApprovedOn, 103) as ApprovedOn
	, t5.description as Status
    FROM changes t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t0.StatusId
        INNER JOIN SystemCodeDetails t6 ON t6.id=t0.ChangeTypeId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.ChangeTypeId=@ChangeTypeId or @ChangeTypeId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.StatusId=@StatusId or @StatusId is null);

end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[UpdatesSummary]
    @TypeId int = NULL,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @StatusId int = NULL,
    @ChangeTypeId int = NULL
AS

begin
    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM changes t0
        INNER JOIN households t1 ON t1.id=t0.HouseholdId
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
    WHERE (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t0.StatusId=@StatusId or @StatusId is null)
        and (t0.ChangeTypeId=@ChangeTypeId or @ChangeTypeId is null)
    GROUP BY t2.district,t2.region,t2.state;
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[USRHouseholdDetails]
    @TypeId int = 1,
    @StateId int = NULL,
    @RegionId int = NULL,
    @DistrictId int = NULL,
    @CentreId int = NULL,
    @StatusId int = NULL,
    @DesignationId int = NULL,
    @OrderBy varchar(10) = 'Asc'
AS
BEGIN
    IF @OrderBy='Asc' 
     BEGIN
        SELECT t1.srn
		, t1.IdentityNumber
		, t3.description as identity_type
		, CONCAT (t1.FirstName,' ',t1.MiddleName,t1.OtherNames) as applicantname
		, t4.description as isapplicanthead
		, t1.PhoneNumber
		, t1.address	
		, t2.district,
            t2.region,
            t2.state 
		, t6.name as registrationpoint
		, t7.name as registrationplan
		, TRY_CONVERT(DATE,t1.SurveyDate,103) AS SurveyDate
		, ROUND(t8.WelfareScore,4) as WelfareScore
		, t10.description as designation
		, t5.description as Status
        FROM households t1
            INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
            LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
            INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
            INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
            INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
            INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
            INNER JOIN USRHouseholds t8 ON t8.HouseholdId=t1.id
            INNER JOIN communities t9 ON t9.id = t1.CommunityId
            INNER JOIN SystemCodeDetails t10 ON t10.id=t9.DesignationId
        WHERE t1.TypeId=@TypeId
            and (t2.StateId=@StateId or @StateId is null)
            and (t2.DistrictId=@DistrictId or @DistrictId is null)
            and (t2.RegionId=@RegionId or @RegionId is null)
            and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
            and (t2.RegionId=@RegionId or @RegionId is null)
            and (t1.StatusId=@StatusId or @StatusId is null)
            and (t9.DesignationId=@DesignationId or @DesignationId is null)
        ORDER by t8.WelfareScore ASC;
    END
 	ELSE
		BEGIN
        SELECT t1.srn
		, t1.IdentityNumber
		, t3.description as identity_type
		, CONCAT (t1.FirstName,' ',t1.MiddleName,t1.OtherNames) as applicantname
		, t4.description as isapplicanthead
		, t1.PhoneNumber
		, t1.address	
		, t2.district,
            t2.region,
            t2.state 
		, t6.name as registrationpoint
		, t7.name as registrationplan
		, TRY_CONVERT(DATE,t1.SurveyDate,103) AS SurveyDate
		, ROUND(t8.WelfareScore,4) as WelfareScore
		, t10.description as designation
		, t5.description as Status
        FROM households t1
            INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
            LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
            INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
            INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
            INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
            INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
            INNER JOIN USRHouseholds t8 ON t8.HouseholdId=t1.id
            INNER JOIN communities t9 ON t9.id = t1.CommunityId
            INNER JOIN SystemCodeDetails t10 ON t10.id=t9.DesignationId
        WHERE t1.TypeId=@TypeId
            and (t2.StateId=@StateId or @StateId is null)
            and (t2.DistrictId=@DistrictId or @DistrictId is null)
            and (t2.RegionId=@RegionId or @RegionId is null)
            and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
            and (t2.RegionId=@RegionId or @RegionId is null)
            and (t1.StatusId=@StatusId or @StatusId is null)
            and (t9.DesignationId=@DesignationId or @DesignationId is null)
        ORDER by t8.WelfareScore DESC;
    END
end;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC  [dbo].[USRHouseholDetails]
    @TypeId INT,
    @StateId INT,
    @RegionId INT,
    @DistrictId INT,
    @CentreId INT,
    @StatusId INT,
    @DesignationId INT

AS
BEGIN

    SELECT t1.srn
		, t1.IdentityNumber
		, t3.description as identity_type
		, CONCAT (t1.FirstName,' ',t1.LastName,t1.OtherNames) as applicant_name
		, t4.description as is_applicant_head
		, t1.PhoneNumber
		, t1.address	
		, t2.district, t2.region, t2.state 
		, t6.name as registration_point
		, t7.name as registration_plan
		, t1.SurveyDate
		, ROUND(t8.WelfareScore,4) as welfare_score
		, t10.description as designation
		, t5.description as Status
    FROM households t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
        INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
        INNER JOIN UsrHouseholds t8 ON t8.HouseholdId=t1.id
        INNER JOIN communities t9 ON t9.id = t1.CommunityId
        INNER JOIN SystemCodeDetails t10 ON t10.id=t9.DesignationId
    WHERE t1.TypeId=@TypeId
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t9.DesignationId=@DesignationId or @DesignationId is null)

    ORDER by t8.WelfareScore ASC;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROC [dbo].[UsrHouseholdSummary]
    @TypeId  INT,
    @StateId INT,
    @RegionId INT,
    @DistrictId INT,
    @CentreId INT,
    @StatusId INT,
    @DesignationId INT

AS
BEGIN



    SELECT COUNT(*) as Count, t2.district, t2.region, t2.state
    FROM households t1
        INNER JOIN GEOVIEW t2 ON t2.DistrictId=t1.DistrictId
        LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
        INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId
        INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId
        INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId
        INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId
        INNER JOIN UsrHouseholds t8 ON t8.HouseholdId=t1.id
        INNER JOIN communities t9 ON t9.id = t1.CommunityId
        INNER JOIN SystemCodeDetails t10 ON t10.id=t9.DesignationId
    WHERE t1.TypeId=@TypeId
        and (t2.StateId=@StateId or @StateId is null)
        and (t2.DistrictId=@DistrictId or @DistrictId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
        and (t2.RegionId=@RegionId or @RegionId is null)
        and (t1.StatusId=@StatusId or @StatusId is null)
        and (t9.DesignationId=@DesignationId or @DesignationId is null)

    GROUP BY t2.district,t2.region,t2.state;

END;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROCEDURE  [dbo].[UTILITY_SP_PWDGEN]
    @len int = 8,
    @Charset nvarchar(256) = '23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz',
    @output nvarchar(64) OUTPUT
AS
SET NOCOUNT ON;
SET @output = '';
SELECT @output += SUBSTRING(@Charset, FLOOR(ABS(CAST(CRYPT_GEN_RANDOM(8) AS BIGINT) / 9223372036854775808.5) * LEN(@Charset)) + 1, 1)
FROM master.dbo.spt_values
WHERE type = 'P' AND number < @len;


GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[WelfareScoreRun]
    @Household INT,
    @Category VARCHAR(50)
AS
DECLARE @Id INT
BEGIN
    DECLARE @model_id INT;
    DECLARE @household_size_constant INT =1;
    DECLARE @household_size INT;
    DECLARE @household_size_weight DECIMAL;

    DECLARE @squared_household_constant INT =2;
    DECLARE @squared_household_size_weight DECIMAL;

    DECLARE @dependency_ratio_constant INT =3;
    DECLARE @dependency_ratio_computed DECIMAL;
    DECLARE @dependency_ratio_weight DECIMAL;

    DECLARE @members_15plusyears_constant INT =4;
    DECLARE @members_15plusyears INT;
    DECLARE @members_15plusyears_weight DECIMAL;

    DECLARE @members_readers_constant INT =5;
    DECLARE @members_readers DECIMAL;
    DECLARE @members_readers_weight DECIMAL;

    DECLARE @member_educator_constant INT =6;
    DECLARE @member_educator INT;
    DECLARE @member_educator_weight DECIMAL;

    DECLARE @is_non_idp_household_constant INT =7;
    DECLARE @is_non_idp_household INT;
    DECLARE @is_non_idp_household_weight DECIMAL;

    DECLARE @resident_host_community_constant INT =8;
    DECLARE @resident_host_community INT;
    DECLARE @resident_host_community_weight DECIMAL;

    DECLARE @members_workedLastWeek_constant INT =9;
    DECLARE @members_workedLastWeek INT;
    DECLARE @members_workedLastWeek_weight DECIMAL;

    DECLARE @members_worked_construction_constant INT =10;
    DECLARE @members_worked_construction INT;
    DECLARE @members_worked_construction_weight DECIMAL;

    DECLARE @members_worked_transportation_constant INT =11;
    DECLARE @members_worked_transportation INT;
    DECLARE @members_worked_transportation_weight DECIMAL;

    DECLARE @members_worked_professional_constant INT =12;
    DECLARE @members_worked_professional INT;
    DECLARE @members_worked_professional_weight DECIMAL;

    DECLARE @members_worked_health_constant INT =13;
    DECLARE @members_worked_health INT;
    DECLARE @members_worked_health_weight DECIMAL;

    DECLARE @household_head_widow_constant INT =14;
    DECLARE @household_head_widow INT;
    DECLARE @household_head_widow_weight DECIMAL;

    DECLARE @household_head_65plus_constant INT =15;
    DECLARE @household_head_65plus INT;
    DECLARE @household_head_65plus_weight DECIMAL;

    DECLARE @household_head_pastoral_constant INT =16;
    DECLARE @household_head_pastoral INT;
    DECLARE @household_head_pastoral_weight DECIMAL;

    DECLARE @household_fishes_constant INT =17;
    DECLARE @household_fishes INT;
    DECLARE @household_fishes_weight DECIMAL;

    DECLARE @household_head_age_constant INT =18;
    DECLARE @household_head_age INT;
    DECLARE @household_head_age_weight DECIMAL;

    DECLARE @household_head_squared_age_constant INT =19;
    DECLARE @household_head_squared_age INT;
    DECLARE @household_head_squared_age_weight DECIMAL;

    DECLARE @member_own_nonfarm_count_constant INT =20;
    DECLARE @member_own_nonfarm_count INT;
    DECLARE @member_own_nonfarm_count_weight DECIMAL;

    DECLARE @member_works_household_owned_nonfarm_count_constant INT =21;
    DECLARE @member_works_household_owned_nonfarm_count INT;
    DECLARE @member_works_household_owned_nonfarm_count_weight DECIMAL;

    DECLARE @HouseholdMembers_educated_aged15plus_constant INT =22;
    DECLARE @HouseholdMembers_educated_aged15plus INT;
    DECLARE @HouseholdMembers_educated_aged15plus_weight DECIMAL;

    DECLARE @household_head_works_agriculture_constant INT =23;
    DECLARE @household_head_works_agriculture INT;
    DECLARE @household_head_works_agriculture_weight DECIMAL;

    DECLARE @household_head_works_nonfarm_count_constant INT =24;
    DECLARE @household_head_works_nonfarm_count INT;
    DECLARE @household_head_works_nonfarm_count_weight DECIMAL;

    DECLARE @household_conditioner_count_constant INT =25;
    DECLARE @household_conditioner_count INT;
    DECLARE @household_conditioner_count_weight DECIMAL;

    DECLARE @household_washer_count_constant INT =26;
    DECLARE @household_washer_count INT;
    DECLARE @household_washer_count_weight DECIMAL;

    DECLARE @household_charcoal_count_constant INT =27;
    DECLARE @household_charcoal_count INT;
    DECLARE @household_charcoal_count_weight DECIMAL;

    DECLARE @household_electric_count_constant INT =28;
    DECLARE @household_electric_count INT;
    DECLARE @household_electric_count_weight DECIMAL;

    DECLARE @household_gas_count_constant INT =29;
    DECLARE @household_gas_count INT;
    DECLARE @household_gas_count_weight DECIMAL;

    DECLARE @household_tv_count_constant INT =30;
    DECLARE @household_tv_count INT;
    DECLARE @household_tv_count_weight DECIMAL;

    DECLARE @household_computer_count_constant INT =31;
    DECLARE @household_computer_count INT;
    DECLARE @household_computer_count_weight DECIMAL;

    DECLARE @household_satellitedish_count_constant INT =32;
    DECLARE @household_satellitedish_count INT;
    DECLARE @household_satellitedish_count_weight DECIMAL;

    DECLARE @household_generator_count_constant INT =33;
    DECLARE @household_generator_count INT;
    DECLARE @household_generator_count_weight DECIMAL;

    DECLARE @household_car_count_constant INT =34;
    DECLARE @household_car_count INT;
    DECLARE @household_car_count_weight DECIMAL;

    DECLARE @household_fishingboat_count_constant INT =35;
    DECLARE @household_fishingboat_count INT;
    DECLARE @household_fishingboat_count_weight DECIMAL;

    DECLARE @household_durablesA_count_constant INT =36;
    DECLARE @household_durablesA_count INT;
    DECLARE @household_durablesA_count_weight DECIMAL;

    DECLARE @household_vehicle_count_constant INT =37;
    DECLARE @household_vehicle_count INT;
    DECLARE @household_vehicle_count_weight DECIMAL;

    DECLARE @household_owns_major_durable_constant INT =38;
    DECLARE @household_owns_major_durable INT;
    DECLARE @household_owns_major_durable_weight DECIMAL;

    DECLARE @household_major_durable_count_constant INT =39;
    DECLARE @household_major_durable_count INT;
    DECLARE @household_major_durable_count_weight DECIMAL;

    DECLARE @household_own_livestock_constant INT =40;
    DECLARE @household_own_livestock INT;
    DECLARE @household_own_livestock_weight DECIMAL;

    DECLARE @household_sheep_goat_count_constant INT =41;
    DECLARE @household_sheep_goat_count INT;
    DECLARE @household_sheep_goat_count_weight DECIMAL;

    DECLARE @household_owns_20plus_chicken_constant INT =42;
    DECLARE @household_owns_20plus_chicken INT;
    DECLARE @household_owns_20plus_chicken_weight DECIMAL;

    DECLARE @household_owns_30plus_sheep_constant INT =43;
    DECLARE @household_owns_30plus_sheep INT;
    DECLARE @household_owns_30plus_sheep_weight DECIMAL;

    DECLARE @household_owns_5plus_cattle_constant INT =44;
    DECLARE @household_owns_5plus_cattle INT;
    DECLARE @household_owns_5plus_cattle_weight DECIMAL;

    DECLARE @household_owns_4plus_camels_horses_constant INT =45;
    DECLARE @household_owns_4plus_camels_horses INT;
    DECLARE @household_owns_4plus_camels_horses_weight DECIMAL;

    DECLARE @household_owns_2plus_donkeys_constant INT =46;
    DECLARE @household_owns_2plus_donkeys INT;
    DECLARE @household_owns_2plus_donkeys_weight DECIMAL;

    DECLARE @household_livestock_count_constant INT = 47;
    DECLARE @household_livestock_count INT;
    DECLARE @household_livestock_count_weight DECIMAL;

    DECLARE @household_land_access_constant INT =48;
    DECLARE @household_land_access INT;
    DECLARE @household_land_access_weight DECIMAL;

    DECLARE @household_resides_separate_apartment_constant INT =50;
    DECLARE @household_resides_separate_apartment INT;
    DECLARE @household_resides_separate_apartment_weight DECIMAL;

    DECLARE @household_resides_stickhouse_constant INT =51;
    DECLARE @household_resides_stickhouse INT;
    DECLARE @household_resides_stickhouse_weight DECIMAL;

    DECLARE @household_resides_tent_constant INT =52;
    DECLARE @household_resides_tent INT;
    DECLARE @household_resides_tent_weight DECIMAL;

    DECLARE @household_resides_separate_house_constant INT =49;
    DECLARE @household_resides_separate_house INT;
    DECLARE @household_resides_separate_house_weight DECIMAL;

    DECLARE @household_resides_jingaad_house_constant INT =53;
    DECLARE @household_resides_jingaad_house INT;
    DECLARE @household_resides_jingaad_house_weight DECIMAL;

    DECLARE @household_owns_dwelling_constant INT =54;
    DECLARE @household_owns_dwelling INT;
    DECLARE @household_owns_dwelling_weight DECIMAL;

    DECLARE @lighting_grid_constant INT =55;
    DECLARE @lighting_grid INT;
    DECLARE @lighting_grid_weight DECIMAL;

    DECLARE @lighting_solar_gas_constant INT =56;
    DECLARE @lighting_solar_gas INT;
    DECLARE @lighting_solar_gas_weight DECIMAL;

    DECLARE @lighting_none_constant INT =57;
    DECLARE @lighting_none INT;
    DECLARE @lighting_none_weight DECIMAL;

    DECLARE @lighting_multiple_constant INT =58;
    DECLARE @lighting_multiple INT;
    DECLARE @lighting_multiple_weight DECIMAL;

    DECLARE @water_piped_home_constant INT =59;
    DECLARE @water_piped_home INT;
    DECLARE @water_piped_home_weight DECIMAL;

    DECLARE @water_piped_compound_constant INT =60;
    DECLARE @water_piped_compound INT;
    DECLARE @water_piped_compound_weight DECIMAL;

    DECLARE @water_public_tap_constant INT =61;
    DECLARE @water_public_tap INT;
    DECLARE @water_public_tap_weight DECIMAL;

    DECLARE @water_tubewell_constant INT =62;
    DECLARE @water_tubewell INT;
    DECLARE @water_tubewell_weight DECIMAL;

    DECLARE @water_protected_dugwell_constant INT =63;
    DECLARE @water_protected_dugwell INT;
    DECLARE @water_protected_dugwell_weight DECIMAL;

    DECLARE @water_unprotected_dugwell_constant INT =64;
    DECLARE @water_unprotected_dugwell INT;
    DECLARE @water_unprotected_dugwell_weight DECIMAL;

    DECLARE @water_protected_spring_constant INT =65;
    DECLARE @water_protected_spring INT;
    DECLARE @water_protected_spring_weight INT =65;

    DECLARE @water_catchment_constant INT =66;
    DECLARE @water_catchment INT;
    DECLARE @water_catchment_weight DECIMAL;

    DECLARE @water_rain_constant INT =67;
    DECLARE @water_rain INT;
    DECLARE @water_rain_weight DECIMAL;

    DECLARE @water_bottled_constant INT =68;
    DECLARE @water_bottled INT;
    DECLARE @water_bottled_weight DECIMAL;

    DECLARE @water_donkey_cart_constant INT =69;
    DECLARE @water_donkey_cart INT;
    DECLARE @water_donkey_cart_weight DECIMAL;

    DECLARE @water_tanker_truck_constant INT =70;
    DECLARE @water_tanker_truck INT;
    DECLARE @water_tanker_truck_weight DECIMAL;

    DECLARE @water_on_surface_constant INT =71;
    DECLARE @water_on_surface INT;
    DECLARE @water_on_surface_weight DECIMAL;

    DECLARE @water_other_constant INT =72;
    DECLARE @water_other INT;
    DECLARE @water_other_weight DECIMAL;

    DECLARE @no_toilet_facility_constant INT =73;
    DECLARE @no_toilet_facility INT;
    DECLARE @no_toilet_facility_weight DECIMAL;

    DECLARE @toilet_flushes_constant INT =74;
    DECLARE @toilet_flushes INT;
    DECLARE @toilet_flushes_weight DECIMAL;

    DECLARE @toilet_noflush_constant INT =75;
    DECLARE @toilet_noflush INT;
    DECLARE @toilet_noflush_weight DECIMAL;

    DECLARE @toilet_pit_constant INT =76;
    DECLARE @toilet_pit INT;
    DECLARE @toilet_pit_weight DECIMAL;

    DECLARE @toilet_shared_constant INT =77;
    DECLARE @toilet_shared INT;
    DECLARE @toilet_shared_weight DECIMAL;

    DECLARE @toilet_other_constant INT =78;
    DECLARE @toilet_other INT;
    DECLARE @toilet_other_weight DECIMAL;

    DECLARE @toilet_shared_4plus_households_constant INT =79;
    DECLARE @toilet_shared_4plus_households INT;
    DECLARE @toilet_shared_4plus_households_weight DECIMAL;

    DECLARE @roof_metal_constant INT =80;
    DECLARE @roof_metal INT;
    DECLARE @roof_metal_weight DECIMAL;

    DECLARE @roof_tile_constant INT =81;
    DECLARE @roof_tile INT;
    DECLARE @roof_tile_weight DECIMAL;

    DECLARE @roof_haraar_constant INT =82;
    DECLARE @roof_haraar INT;
    DECLARE @roof_haraar_weight DECIMAL;

    DECLARE @roof_raar_constant INT =83;
    DECLARE @roof_raar INT;
    DECLARE @roof_raar_weight DECIMAL;

    DECLARE @roof_wood_constant INT =84;
    DECLARE @roof_wood INT;
    DECLARE @roof_wood_weight DECIMAL;

    DECLARE @roof_plastic_constant INT =85;
    DECLARE @roof_plastic INT;
    DECLARE @roof_plastic_weight DECIMAL;

    DECLARE @roof_concrete_constant INT =86;
    DECLARE @roof_concrete INT;
    DECLARE @roof_concrete_weight DECIMAL;

    DECLARE @roof_other_constant INT =87;
    DECLARE @roof_other INT;
    DECLARE @roof_other_weight DECIMAL;

    DECLARE @floor_ceramic_constant INT =88;
    DECLARE @floor_ceramic INT;
    DECLARE @floor_ceramic_weight DECIMAL;

    DECLARE @floor_mud_constant INT =89;
    DECLARE @floor_mud INT;
    DECLARE @floor_mud_weight DECIMAL;

    DECLARE @floor_wood_constant INT =90;
    DECLARE @floor_wood INT;
    DECLARE @floor_wood_weight DECIMAL;

    DECLARE @floor_other_constant INT =91;
    DECLARE @floor_other INT;
    DECLARE @floor_other_weight DECIMAL;

    DECLARE @floor_cement_constant INT =92;
    DECLARE @floor_cement INT;
    DECLARE @floor_cement_weight DECIMAL;

    DECLARE @health_facility_time_constant INT =93;
    DECLARE @health_facility_time INT;
    DECLARE @health_facility_time_weight DECIMAL;

    DECLARE @pmt_actual_constant INT =94;
    DECLARE @pmt_actual INT =1;
    DECLARE @pmt_actual_weight DECIMAL;

    DECLARE @household_region_constant INT;
    DECLARE @household_region_code VARCHAR(MAX);
    DECLARE @household_region INT;
    DECLARE @household_region_weight DECIMAL;

    DECLARE @age_14_and_below DATETIME;
    SET @age_14_and_below = DATEADD(YEAR, -14, GETDATE());

    DECLARE @age_15_and_below DATETIME;
    SET @age_15_and_below = DATEADD(YEAR, -15, GETDATE())

    DECLARE @age_65_and_above DATETIME
    SET @age_65_and_above = DATEADD(YEAR, -65, GETDATE())

    --DECLARE @category int =461;
    DECLARE @record_timestamp DATETIME;

    DECLARE @msg VARCHAR(150);
    DECLARE @status_code int;
    --DECLARE @created_by text;
    BEGIN

        SET @record_timestamp = GETDATE();

        IF NOT EXISTS (SELECT id
        FROM households
        WHERE id=@Household) 
---RAIS AN ERROR

DELETE FROM HWSScores WHERE HouseholdId=@Household

        SET @household_region_code = (	SELECT regions.code as statecode
        FROM households
            Left JOIN districts on households.DistrictId=districts.id
            Left JOIN regions on regions.id=districts.RegionId
        WHERE households.id=@Household);


        SET @household_region_constant = (SELECT id
        from HWSConstants
        WHERE name=@household_region_code);

        SET @household_region_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_region_constant AND CategoryId=@category);

        IF NOT EXISTS (SELECT id
        from HWSConstants
        WHERE name=@household_region_code) 
--RAISE AND ERROR

SET @household_size_constant = (SELECT id
        from HWSConstants
        WHERE name='Household size');

        SET @household_size =(SELECT count(*)
        From HouseholdMembers
        WHERE HouseholdId=@household);

        SET @household_size_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_size_constant AND CategoryId=@category);

        SET @squared_household_constant = (SELECT id
        from HWSConstants
        WHERE name='Squared household size');
        SET @squared_household_size_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@squared_household_constant AND CategoryId=@category);

        SET @dependency_ratio_constant = (SELECT id
        from HWSConstants
        WHERE name='Dependency ratio (Members 0-14 and 65 plus years old / Members age 15-65)');
        SET @dependency_ratio_computed = (SELECT COALESCE(
        (
            -- Sum of counts of members below 15 and above 65
            (
                SELECT COUNT(id) 
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth > @age_15_and_below
            ) +
            (
                SELECT COUNT(id) 
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth < @age_65_and_above
            )
        ) * 1.0 /  -- Ensure floating-point division
        NULLIF(
            (
                SELECT CAST(COUNT(id) AS DECIMAL(10, 2))
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth > @age_65_and_above 
                  AND DateOfBirth < @age_15_and_below
            ), 0
        ), 0
    ) AS ratio
);




        SET @dependency_ratio_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@dependency_ratio_constant AND CategoryId=@category);


        SET @members_15plusyears_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members 15 and older');
        SET @members_15plusyears =(SELECT count(id)
        From HouseholdMembers
        WHERE HouseholdId=@household AND DateOfBirth< @age_15_and_below);
        SET @members_15plusyears_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_15plusyears_constant AND CategoryId=@category);


        SET @members_readers_constant = (SELECT id
        from HWSConstants
        WHERE name='Share of members who can read (but not necessarily write) among all members age 15 or more');

        SET @members_readers =  (SELECT COALESCE(((SELECT count(id) FROM HouseholdMembers WHERE HouseholdId=@household AND MemberCanReadId=5 AND DateOfBirth<@age_15_and_below) /
  NULLIF((SELECT cast(count(id) as DECIMAL(7,4)) FROM HouseholdMembers WHERE HouseholdId=@household  AND DateOfBirth<@age_15_and_below),0)),0) as reader_share);



        SET @members_readers_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_readers_constant AND CategoryId=@category);

        SET @member_educator_constant = (SELECT id
        from HWSConstants
        WHERE name='At least one person working in education');
        SET @member_educator= (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=413);
        SET @member_educator_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_educator_constant AND CategoryId=@category);

        SET @is_non_idp_household_constant = (SELECT id
        from HWSConstants
        WHERE name='Non-camp IDP household');
        SET @is_non_idp_household = (SELECT (CASE WHEN IsIdpHouseholdId=5 THEN 1 ELSE 0 END) as is_non_idp
        FROM
            HouseholdCharacteristics
        WHERE HouseholdId=@household );
        SET @is_non_idp_household_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@is_non_idp_household_constant AND CategoryId=@category);

        SET @resident_host_community_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a host community (in which significant numbers of IDPs are concentrated)');
        SET @resident_host_community =(SELECT (CASE WHEN IsNonIdpLivingAroundCampId=5 THEN 1 ELSE 0 END)
        FROM HouseholdCharacteristics
        WHERE 
                           HouseholdId=@household );
        SET @resident_host_community_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@resident_host_community_constant AND CategoryId=@category);

        SET @members_workedLastWeek_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members who are working (in last 7 days)');
        SET @members_workedLastWeek = (SELECT count(id)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND hasworkedinmonthid=5 );
        SET @members_workedLastWeek_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_workedLastWeek_constant AND CategoryId=@category);

        SET @members_worked_construction_constant = (SELECT id
        from HWSConstants
        WHERE name='At least one person working in construction');
        SET @members_worked_construction = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=302 );
        SET @members_worked_construction_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_construction_constant AND CategoryId=@category);

        SET @members_worked_transportation_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in transportation');
        SET @members_worked_transportation =(SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=405 );
        SET @members_worked_transportation_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_transportation_constant AND CategoryId=@category);

        SET @members_worked_professional_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in professional services');
        SET @members_worked_professional = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=410 );
        SET @members_worked_professional_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_professional_constant AND CategoryId=@category);

        SET @members_worked_health_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in health');
        SET @members_worked_health = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=414 );
        SET @members_worked_health_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_health_constant AND CategoryId=@category);

        SET @household_head_widow_constant =(SELECT id
        from HWSConstants
        WHERE name='Household head is a widow');
        SET @household_head_widow = (SELECT (CASE WHEN maritalstatusid=247 THEN 1 ELSE 0 END)as is_widow
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9  );
        SET @household_head_widow_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_widow_constant AND CategoryId=@category);

        SET @household_head_65plus_constant = (SELECT id
        from HWSConstants
        WHERE name='Head is 65+ years old');
        SET @household_head_65plus = (SELECT (CASE WHEN (DateOfBirth < @age_65_and_above) THEN 1 ELSE 0 END) as is_65plus
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9 );
        SET @household_head_65plus_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_65plus_constant AND CategoryId=@category);

        SET @household_head_pastoral_constant =(SELECT id
        from HWSConstants
        WHERE name='Head is pastoral (away for extended period of time with livestock)');
        SET @household_head_pastoral =  (SELECT (CASE WHEN Headonlivestockmonthsaway>=1 THEN 1 ELSE 0 END) as months_away
        FROM
            HouseholdCharacteristics
        WHERE HouseholdId=@household );
        SET @household_head_pastoral_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_pastoral_constant AND CategoryId=@category);

        SET @household_fishes_constant =(SELECT id
        from HWSConstants
        WHERE name='Household engages in fishing');
        SET @household_fishes = (SELECT (CASE WHEN AnyMemberFishId=5 THEN 1 ELSE 0 END)
        FROM HouseholdCharacteristics
        WHERE HouseholdId=@household);
        SET @household_fishes_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_fishes_constant AND CategoryId=@category);

        SET @household_head_age_constant = (SELECT id
        from HWSConstants
        WHERE name='Age of household head');
        SET @household_head_age =( SELECT CAST(DATEDIFF(YEAR, DateOfBirth, GETDATE()) AS VARCHAR(2)) AS AGE
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9);
        SET @household_head_age_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_age_constant AND CategoryId=@category);

        SET @household_head_squared_age_constant = (SELECT id
        from HWSConstants
        WHERE name='Squared age of household head');
        SET @household_head_squared_age =@household_head_age * @household_head_age;
        SET @household_head_squared_age_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_squared_age_constant AND CategoryId=@category);

        SET @member_own_nonfarm_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Main employment: At least one member is a non-farm own account work (e.g. business owner)');
        SET @member_own_nonfarm_count = (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId!=9 AND MonthMainActivityId = 134 );
        SET @member_own_nonfarm_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_own_nonfarm_count_constant AND CategoryId=@category);

        SET @member_works_household_owned_nonfarm_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Main employment: At least one member help in non-farm business owned by the household');
        SET @member_works_household_owned_nonfarm_count = (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId!=9 AND MonthMainActivityId = 324 );
        SET @member_works_household_owned_nonfarm_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_works_household_owned_nonfarm_count_constant AND CategoryId=@category);

        SET @HouseholdMembers_educated_aged15plus_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members 15 and older with any education');
        SET @HouseholdMembers_educated_aged15plus =(SELECT count(id)
                                                as educated_members
        FROM HouseholdMembers
        WHERE
                                                HouseholdId=@household
            AND DateOfBirth < @age_14_and_below
            AND HasAttendedSchoolId =5);

        SET @HouseholdMembers_educated_aged15plus_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@householdMembers_educated_aged15plus_constant AND CategoryId=@category);

        SET @household_head_works_agriculture_constant = (SELECT id
        from HWSConstants
        WHERE name='Household head is working in agriculture');
        SET @household_head_works_agriculture = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9 AND SectorId=34);
        SET @household_head_works_agriculture_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_works_agriculture_constant AND CategoryId=@category);

        SET @household_head_works_nonfarm_count_constant = (SELECT id
        from HWSConstants
        WHERE name='Household head is working in non-farm own account work');
        SET @household_head_works_nonfarm_count = (SELECT count(id)
        FROM HouseholdMembers
        WHERE HouseholdId=@household
            AND RelationshipId=9 AND MonthMainActivityId=134 );
        SET @household_head_works_nonfarm_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_works_nonfarm_count_constant AND CategoryId=@category);

        SET @household_conditioner_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own an air conditioner');
        SET @household_conditioner_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=382);
        SET @household_conditioner_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_conditioner_count_constant AND CategoryId=@category);

        SET @household_washer_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a washer');
        SET @household_washer_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=384);
        SET @household_washer_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_washer_count_constant AND CategoryId=@category);

        SET @household_charcoal_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a charcoal stove');
        SET @household_charcoal_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=385);
        SET @household_charcoal_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_charcoal_count_constant AND CategoryId=@category);

        SET @household_electric_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own an electric stove');
        SET @household_electric_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=386);
        SET @household_electric_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_electric_count_constant AND CategoryId=@category);

        SET @household_gas_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a gas stove');
        SET @household_gas_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=387);
        SET @household_gas_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_gas_count_constant AND CategoryId=@category);

        SET @household_tv_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a TV');
        SET @household_tv_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=388);
        SET @household_tv_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_tv_count_constant AND CategoryId=@category);

        SET @household_computer_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a computer');
        SET @household_computer_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=389);
        SET @household_computer_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_computer_count_constant AND CategoryId=@category);

        SET @household_satellitedish_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a satellite dish');
        SET @household_satellitedish_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=390);
        SET @household_satellitedish_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_satellitedish_count_constant AND CategoryId=@category);

        SET @household_generator_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a generator');
        SET @household_generator_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=391);
        SET @household_generator_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_generator_count_constant AND CategoryId=@category);

        SET @household_car_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a car');
        SET @household_car_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=104);
        SET @household_car_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_car_count_constant AND CategoryId=@category);

        SET @household_fishingboat_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns a fishing boat');
        SET @household_fishingboat_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND (AssetId=108 OR AssetId=109) );
        SET @household_fishingboat_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_fishingboat_count_constant AND CategoryId=@category);

        SET @household_durablesA_count_constant =(SELECT Id
        from HWSConstants
        WHERE name='Number of household durables (type A)');


        SET @household_durablesA_count = (SELECT count(*) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1 AND
            (AssetId=382 OR AssetId=383 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=390 OR AssetId=391 OR AssetId=105 
                               ));
        SET @household_durablesA_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_durablesA_count_constant AND CategoryId=@category);

        SET @household_vehicle_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number of cars, trucks, boats');
        SET @household_vehicle_count= (SELECT count(*)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1
            AND (AssetId=104 OR AssetId=106 OR AssetId=108 OR AssetId=109) );

        SET @household_vehicle_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_vehicle_count_constant AND CategoryId=@category);

        SET @household_owns_major_durable_constant =(SELECT id
        from HWSConstants
        WHERE name='Household ows a major durable item (AC, refrigerator, washer, charcoal/elect/gas stove, motorcycle, car, satellite dish, TV, generator, fishing boat)');
        SET @household_owns_major_durable = (SELECT ( CASE WHEN sum(AssetNumber) >= 1 THEN  1 ELSE 0 END  ) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND
            (AssetId=382 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=389 OR AssetId=390 OR AssetId=391 OR AssetId=104
            OR AssetId=108 OR AssetId=109 OR AssetId=105 OR AssetId=383
                               ));
        SET @household_owns_major_durable_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_major_durable_constant AND CategoryId=@category);

        SET @household_major_durable_count_constant =(SELECT Id
        from HWSConstants
        WHERE name='Number of major durables');

        SET @household_major_durable_count=(SELECT COALESCE(sum(AssetNumber),0) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1 AND
            (AssetId=382 OR AssetId=383 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=390 OR AssetId=391 OR AssetId=104 OR AssetId=105
            OR (AssetId=108 OR AssetId=109)  
                               ));

        SET @household_major_durable_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_major_durable_count_constant AND CategoryId=@category);

        SET @household_own_livestock_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own livestock');
        SET @household_own_livestock =(SELECT ( CASE WHEN sum(AssetNumber) >= 1 THEN  1 ELSE 0 END  ) as owns_livestock
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=97 OR AssetId=98 OR AssetId=100 OR AssetId=101 OR AssetId=102
                               ));
        SET @household_own_livestock_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_own_livestock_constant AND CategoryId=@category);

        SET @household_sheep_goat_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number sheep or goats owned by household');
        SET @household_sheep_goat_count =(SELECT sum(AssetNumber) as livestock_count
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=98);
        SET @household_sheep_goat_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_sheep_goat_count_constant AND CategoryId=@category);

        SET @household_owns_20plus_chicken_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 20 chickens');
        SET @household_owns_20plus_chicken =(SELECT ( CASE WHEN sum(AssetNumber) >= 20 THEN  1 ELSE 0 END  ) as owns_chickens
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND AssetId=465
                               		);
        SET @household_owns_20plus_chicken_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_20plus_chicken_constant AND CategoryId=@category);

        SET @household_owns_30plus_sheep_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 30+ sheep');
        SET @household_owns_30plus_sheep =(SELECT ( CASE WHEN sum(AssetNumber) >= 30 THEN  1 ELSE 0 END  ) as own_30plus_sheep
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=98);
        SET @household_owns_30plus_sheep_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_30plus_sheep_constant AND CategoryId=@category);

        SET @household_owns_5plus_cattle_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 5 or more cattle');
        SET @household_owns_5plus_cattle =(SELECT ( CASE WHEN sum(AssetNumber) >= 5 THEN  1 ELSE 0 END  ) as own_5plus_cattle
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=97);
        SET @household_owns_5plus_cattle_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_5plus_cattle_constant AND CategoryId=@category);

        SET @household_owns_4plus_camels_horses_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 4 or more camels or horses');
        SET @household_owns_4plus_camels_horses =(SELECT ( CASE WHEN sum(AssetNumber) >= 4 THEN  1 ELSE 0 END  ) as owns_4pluscamels_horses
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=100 OR AssetId=101 ));
        SET @household_owns_4plus_camels_horses_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_4plus_camels_horses_constant AND CategoryId=@category);

        SET @household_owns_2plus_donkeys_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 2 or more donkeys');
        SET @household_owns_2plus_donkeys =(SELECT ( CASE WHEN sum(AssetNumber) >= 2 THEN  1 ELSE 0 END  ) as own_2plus_donkeys
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=102);
        SET @household_owns_2plus_donkeys_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_2plus_donkeys_constant AND CategoryId=@category);

        SET @household_livestock_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number of sheep, goats, camels, and horses');
        SET @household_livestock_count =(SELECT sum(AssetNumber) as livestock_count
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=98 OR AssetId=100 OR AssetId=101));
        SET @household_livestock_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_livestock_count_constant AND CategoryId=@category);

        SET @household_land_access_constant =(SELECT id
        from HWSConstants
        WHERE name='Household has access to access to any plot of land used for agriculture');
        SET @household_land_access =(SELECT ( CASE WHEN  HasLandAccessId =5 THEN  1 ELSE 0 END  ) as land_access
        FROM HouseholdCharacteristics
        WHERE
                                     HouseholdId=@household );
        SET @household_land_access_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_land_access_constant AND CategoryId=@category);

        SET @household_resides_separate_apartment_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a separate appartment');
        SET @household_resides_separate_apartment = (SELECT ( CASE 
                                                     WHEN  HouseTypeId =38 THEN  1 
                                                     ELSE 0 END  )
                                                as residence_in_apartment
        FROM HouseholdCharacteristics
        WHERE
                                                HouseholdId=@household );
        SET @household_resides_separate_apartment_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_separate_apartment_constant AND CategoryId=@category);

        SET @household_resides_stickhouse_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in Stick house (Kamar/Dhis/Buul)');
        SET @household_resides_stickhouse = (SELECT (CASE 
                                         WHEN  HouseTypeId =372 THEN  1 
                                         ELSE 0 END  )
                                         as residence_in_stickhouse
        FROM HouseholdCharacteristics
        WHERE
                                        HouseholdId=@household );

        SET @household_resides_stickhouse_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_stickhouse_constant AND CategoryId=@category);

        SET @household_resides_tent_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in Tent (including tarpaulin and canvas tents)');
        SET @household_resides_tent = (SELECT (CASE 
                                    WHEN  HouseTypeId =43 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_tent
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_tent_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_tent_constant AND CategoryId=@category);

        SET @household_resides_separate_house_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a separate house');
        SET @household_resides_separate_house = (SELECT (CASE 
                                    WHEN  HouseTypeId =39 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_house
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_separate_house_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_separate_house_constant AND CategoryId=@category);
        SET @household_resides_jingaad_house_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a jingaad house');
        SET @household_resides_jingaad_house = (SELECT (CASE 
                                    WHEN  HouseTypeId =42 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_jingaad
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_jingaad_house_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_jingaad_house_constant AND CategoryId=@category);

        SET @household_owns_dwelling_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns its dwelling');
        SET @household_owns_dwelling = (SELECT (CASE 
                                    WHEN  HouseOwnershipId =45 THEN  1 
                                    ELSE 0 END  )
                                    as home_owner
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_owns_dwelling_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_dwelling_constant AND CategoryId=@category);

        SET @lighting_grid_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: grid');
        SET @lighting_grid = (SELECT (CASE 
                        WHEN  ElectricitySourceId =65 THEN  1 
                        ELSE 0 END  )
                        as grid_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_grid_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_grid_constant AND CategoryId=@category);

        SET @lighting_solar_gas_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: solar or gas');
        SET @lighting_solar_gas = (SELECT (CASE 
                        WHEN  ElectricitySourceId =68 THEN  1
                        WHEN  ElectricitySourceId =67 THEN  1 
                        WHEN  ElectricitySourceId =369 THEN  1  
                        ELSE 0 END  )
                        as solar_gas_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @lighting_solar_gas_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_solar_gas_constant AND CategoryId=@category);
        SET @lighting_none_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: None');
        SET @lighting_none = (SELECT (CASE 
                        WHEN  ElectricitySourceId =370 THEN  1 
                        ELSE 0 END  )
                        as no_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_none_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_none_constant AND CategoryId=@category);

        SET @lighting_multiple_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: Candle, Open wick lamp, Hurricane lamp with glass cover, Pressurized mantle lamp, Firewood, Other');
        SET @lighting_multiple =(SELECT (CASE 
                        WHEN  ElectricitySourceId =71 THEN  1
                        WHEN  ElectricitySourceId =345 THEN  1
                        WHEN  ElectricitySourceId =365 THEN  1 
                        WHEN  ElectricitySourceId =366 THEN  1  
                        WHEN  ElectricitySourceId =367 THEN  1  
                        WHEN  ElectricitySourceId =368 THEN  1  
                        ELSE 0 END  )
                        as multiple_sources
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_multiple_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_multiple_constant AND CategoryId=@category);

        SET @water_piped_home_constant =(SELECT id
        from HWSConstants
        WHERE name='Piped water into the home');
        SET @water_piped_home =(SELECT (CASE 
                        WHEN  WaterSourceId =50 THEN  1 
                        ELSE 0 END  )
                        as water_piped_home
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_piped_home_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_piped_home_constant AND CategoryId=@category);

        SET @water_piped_compound_constant =(SELECT id
        from HWSConstants
        WHERE name='Piped water into compound');
        SET @water_piped_compound =(SELECT (CASE 
                        WHEN  WaterSourceId =51 THEN  1 
                        ELSE 0 END  )
                        as water_piped_compound
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_piped_compound_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_piped_compound_constant AND CategoryId=@category);

        SET @water_public_tap_constant =(SELECT id
        from HWSConstants
        WHERE name='Public tap');
        SET @water_public_tap =(SELECT (CASE 
                        WHEN  WaterSourceId =52 THEN  1 
                        ELSE 0 END  )
                        as water_public_tap
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_public_tap_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_public_tap_constant AND CategoryId=@category);

        SET @water_tubewell_constant  =(SELECT id
        from HWSConstants
        WHERE name='Tubewell / borehole');
        SET @water_tubewell =(SELECT (CASE 
                        WHEN  WaterSourceId =53 THEN  1 
                        ELSE 0 END  )
                        as water_tubewell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_tubewell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tubewell_constant AND CategoryId=@category);



        SET @water_protected_dugwell_constant  =(SELECT id
        from HWSConstants
        WHERE name='Protected dug well');
        SET @water_protected_dugwell =(SELECT (CASE 
                        WHEN  WaterSourceId =54 THEN  1 
                        ELSE 0 END  )
                        as tubewell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_protected_dugwell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tubewell_constant AND CategoryId=@category);


        SET @water_unprotected_dugwell_constant = (SELECT id
        from HWSConstants
        WHERE name='Unprotected dug well');
        SET @water_unprotected_dugwell =(SELECT (CASE 
                        WHEN  WaterSourceId =56 THEN  1 
                        ELSE 0 END  )
                        as unprotected_dugwell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_unprotected_dugwell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_unprotected_dugwell_constant AND CategoryId=@category);

        SET @water_protected_spring_constant =(SELECT id
        from HWSConstants
        WHERE name='Protectedspring');
        SET @water_protected_spring =(SELECT (CASE 
                        WHEN  WaterSourceId =377 THEN  1 
                        ELSE 0 END  )
                        as water_protected_spring
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_protected_spring_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_protected_spring_constant AND CategoryId=@category);

        SET @water_catchment_constant =(SELECT id
        from HWSConstants
        WHERE name='Water catchment');
        SET @water_catchment =(SELECT (CASE 
                        WHEN  WaterSourceId =57 THEN  1 
                        ELSE 0 END  )
                        as water_catchment
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_catchment_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_catchment_constant AND CategoryId=@category);

        SET @water_rain_constant =(SELECT id
        from HWSConstants
        WHERE name='Rainwater collection');
        SET @water_rain =(SELECT (CASE 
                        WHEN  WaterSourceId =58 THEN  1 
                        ELSE 0 END  )
                        as rain_water
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_rain_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_rain_constant AND CategoryId=@category);

        SET @water_bottled_constant =(SELECT id
        from HWSConstants
        WHERE name='Bottled water');
        SET @water_bottled =(SELECT (CASE 
                        WHEN  WaterSourceId =378 THEN  1 
                        ELSE 0 END  )
                        as rain_water
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_bottled_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_bottled_constant AND CategoryId=@category);

        SET @water_donkey_cart_constant =(SELECT id
        from HWSConstants
        WHERE name='Donkey carts / carts with small tank or drum');
        SET @water_donkey_cart = (SELECT (CASE 
                        WHEN  WaterSourceId =59 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_donkey_cart_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_donkey_cart_constant AND CategoryId=@category);

        SET @water_tanker_truck_constant =(SELECT id
        from HWSConstants
        WHERE name='Tanker-truck');
        SET @water_tanker_truck = (SELECT (CASE 
                        WHEN  WaterSourceId =60 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_tanker_truck_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tanker_truck_constant AND CategoryId=@category);

        SET @water_on_surface_constant =(SELECT id
        from HWSConstants
        WHERE name='Surface water (river, dam, lake, pond, stream, canal, irrigation channels)');

        SET @water_on_surface = (SELECT (CASE 
                        WHEN  WaterSourceId =61 THEN  1 
                        ELSE 0 END  )
                        as water_on_surface
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_on_surface_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_on_surface_constant AND CategoryId=@category);

        SET @water_other_constant =(SELECT id
        from HWSConstants
        WHERE name='Other');
        SET @water_other = (SELECT (CASE 
                        WHEN  WaterSourceId =64 THEN  1 
                        ELSE 0 END  )
                        as unprotected_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_other_constant AND CategoryId=@category);


        SET @no_toilet_facility_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: No facilities');
        SET @no_toilet_facility = (SELECT (CASE 
                        WHEN  HasToiletFacilityId =6 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @no_toilet_facility_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@no_toilet_facility_constant AND CategoryId=@category);

        SET @toilet_flushes_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: Any flush /pour toilet');
        SET @toilet_flushes = (SELECT (CASE 
                        WHEN  ToiletId =72 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_flushes_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_flushes_constant AND CategoryId=@category);

        SET @toilet_noflush_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: non-flush/pour toilet latrine (VIP or slab)');
        SET @toilet_noflush = (SELECT (CASE 
                        WHEN  ToiletId =73 THEN  1 
                        ELSE 0 END  )
                        as non_flush
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_noflush_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_noflush_constant AND CategoryId=@category);

        SET @toilet_pit_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type:  pit latrine');
        SET @toilet_pit = (SELECT (CASE 
                        WHEN  ToiletId =74 THEN  1 
                        ELSE 0 END  )
                        as pit_latrine
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @toilet_pit_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_pit_constant AND CategoryId=@category);

        SET @toilet_shared_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: shared toilet');
        SET @toilet_shared = (SELECT (CASE 
                        WHEN  ToiletId =348 THEN  1 
                        ELSE 0 END  )
                        as toilet_shared
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_shared_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_shared_constant AND CategoryId=@category);

        SET @toilet_other_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: other');
        SET @toilet_other = (SELECT (CASE 
                        WHEN  ToiletId =75 THEN  1 
                        ELSE 0 END  )
                        as other_toilet_type
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_other_constant AND CategoryId=@category);

        SET @toilet_shared_4plus_households_constant =(SELECT id
        from HWSConstants
        WHERE name='Toilet facility (regardless of type) is shared by 4 or more households');
        SET @toilet_shared_4plus_households = (SELECT (CASE 
                        WHEN  ToiletFacilitySharedBy >=4 THEN  1 
                        ELSE 0 END  )
                         ToiletFacilitySharedBy
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_shared_4plus_households_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_shared_4plus_households_constant AND CategoryId=@category);

        SET @roof_metal_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: metal');
        SET @roof_metal = (SELECT (CASE 
                        WHEN  RoofMaterialId =352 THEN  1 
                        ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_metal_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_metal_constant AND CategoryId=@category);

        SET @roof_tile_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Tile');
        SET @roof_tile =(SELECT (CASE 
                        WHEN  RoofMaterialId =353 THEN  1 
                        ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_tile_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_tile_constant AND CategoryId=@category);

        SET @roof_haraar_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Harar');
        SET @roof_haraar = (SELECT (CASE WHEN  RoofMaterialId =354 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_haraar_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_haraar_constant AND CategoryId=@category);

        SET @roof_raar_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Raar');
        SET @roof_raar = (SELECT (CASE WHEN  RoofMaterialId =355 THEN  1  ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_raar_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_raar_constant AND CategoryId=@category);

        SET @roof_wood_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Wood');
        SET @roof_wood = (SELECT (CASE WHEN  RoofMaterialId =356 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_wood_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_wood_constant AND CategoryId=@category);

        SET @roof_plastic_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Plastic');
        SET @roof_plastic = (SELECT (CASE WHEN  RoofMaterialId =357 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_plastic_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_plastic_constant AND CategoryId=@category);

        SET @roof_concrete_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Concrete');
        SET @roof_concrete = (SELECT (CASE WHEN  RoofMaterialId =358 THEN  1  ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_concrete_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_concrete_constant AND CategoryId=@category);


        SET @roof_other_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Other');
        SET @roof_other = (SELECT (CASE WHEN  RoofMaterialId =359 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household);
        SET @roof_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_other_constant AND CategoryId=@category);

        SET @floor_ceramic_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Ceramic tile');
        SET @floor_ceramic = (SELECT (CASE 
                        WHEN  FloorMaterialId =361 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_ceramic_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_ceramic_constant AND CategoryId=@category);

        SET @floor_mud_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Mud');
        SET @floor_mud = (SELECT (CASE 
                        WHEN  FloorMaterialId =362 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_mud_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_mud_constant AND CategoryId=@category);

        SET @floor_wood_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Wood');
        SET @floor_wood = (SELECT (CASE 
                        WHEN  FloorMaterialId =363 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_wood_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_wood_constant AND CategoryId=@category);

        SET @floor_other_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Other');
        SET @floor_other = (SELECT (CASE 
                        WHEN  FloorMaterialId =364 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_other_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_other_constant AND CategoryId=@category);

        SET @floor_cement_constant =(SELECT id
        from HWSConstants
        WHERE name='Flooring material: Cement');
        SET @floor_cement = (SELECT (CASE 
                        WHEN  FloorMaterialId =360 THEN  1 
                        ELSE 0 END  )
         FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
        HouseholdId=@household );
        SET @floor_cement_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_cement_constant AND CategoryId=@category);

        SET @health_facility_time_constant = (SELECT id
        from HWSConstants
        WHERE name='Time to reach a health center: over 2 hours');
        SET @health_facility_time = (SELECT (CASE 
        WHEN  health_facility_travel_time_id =396 THEN  1 
        WHEN  health_facility_travel_time_id =397 THEN  1 
        ELSE 0 END  )
         health_facility_travel_time_id
        FROM household_services
        WHERE
        HouseholdId=@household );
        SET @health_facility_time_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@health_facility_time_constant AND CategoryId=@category);

        SET @pmt_actual_constant =(SELECT id
        from HWSConstants
        WHERE name='PMT Constant');
        SET @pmt_actual_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@pmt_actual_constant AND CategoryId=@category );

        INSERT INTO HWSScores
            (HouseholdId,HWSConstantId,Score,CreatedOn)
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            SELECT @household , @household_size_constant , ( @household_size_weight * @household_size), @record_timestamp
        union
            SELECT @household , @squared_household_constant , (@squared_household_size_weight*(@household_size * @household_size)), @record_timestamp
        union
            SELECT @household , @dependency_ratio_constant , cast(@dependency_ratio_weight * @dependency_ratio_computed as DECIMAL(7,4)), @record_timestamp
        union
            SELECT @household , @members_15plusyears_constant , ( @members_15plusyears_weight * @members_15plusyears), @record_timestamp
        union
            SELECT @household , @members_readers_constant , ( @members_readers_weight * @members_readers), @record_timestamp
        union
            SELECT @household , @member_educator_constant , ( @member_educator_weight * @member_educator), @record_timestamp
        union
            SELECT @household , @is_non_idp_household_constant , ( @is_non_idp_household_weight * @is_non_idp_household), @record_timestamp
        union
            SELECT @household , @resident_host_community_constant , ( @resident_host_community_weight * @resident_host_community), @record_timestamp
        union
            SELECT @household , @members_workedLastWeek_constant , ( @members_workedLastWeek_weight * @members_workedLastWeek), @record_timestamp
        union
            SELECT @household , @members_worked_construction_constant , ( @members_worked_construction_weight * @members_worked_construction), @record_timestamp
        union
            SELECT @household , @members_worked_transportation_constant , ( @members_worked_transportation_weight * @members_worked_transportation), @record_timestamp
        union
            SELECT @household , @members_worked_professional_constant , ( @members_worked_professional_weight * @members_worked_professional), @record_timestamp
        union
            SELECT @household , @members_worked_health_constant , ( @members_worked_health_weight * @members_worked_health), @record_timestamp
        union
            SELECT @household , @household_head_widow_constant , ( @household_head_widow_weight * @household_head_widow), @record_timestamp
        union
            SELECT @household , @household_head_65plus_constant , (@household_head_65plus_weight * @household_head_65plus), @record_timestamp
        union
            SELECT @household , @household_head_pastoral_constant , ( @household_head_pastoral_weight * @household_head_pastoral), @record_timestamp
        union
            SELECT @household , @household_fishes_constant , (@household_fishes_weight * @household_fishes), @record_timestamp
        union
            SELECT @household , @household_head_age_constant , ( @household_head_age_weight * @household_head_age), @record_timestamp
        union
            SELECT @household , @household_head_squared_age_constant , ( @household_head_squared_age_weight * @household_head_squared_age), @record_timestamp
        union
            SELECT @household , @member_own_nonfarm_count_constant , ( @member_own_nonfarm_count_weight * @member_own_nonfarm_count), @record_timestamp
        union
            SELECT @household , @member_works_household_owned_nonfarm_count_constant , ( @member_works_household_owned_nonfarm_count_weight * @member_works_household_owned_nonfarm_count), @record_timestamp
        union
            SELECT @household , @HouseholdMembers_educated_aged15plus_constant , ( @HouseholdMembers_educated_aged15plus_weight * @HouseholdMembers_educated_aged15plus), @record_timestamp
        union
            SELECT @household , @household_head_works_agriculture_constant , ( @household_head_works_agriculture_weight * @household_head_works_agriculture), @record_timestamp
        union
            SELECT @household , @household_head_works_nonfarm_count_constant , ( @household_head_works_nonfarm_count_weight * @household_head_works_nonfarm_count), @record_timestamp
        union
            SELECT @household , @household_conditioner_count_constant , (@household_conditioner_count_weight * @household_conditioner_count), @record_timestamp
        union
            SELECT @household , @household_washer_count_constant , (@household_washer_count_weight * @household_washer_count), @record_timestamp
        union
            SELECT @household , @household_charcoal_count_constant , (@household_charcoal_count_weight * @household_charcoal_count), @record_timestamp
        union
            SELECT @household , @household_electric_count_constant , (@household_electric_count_weight * @household_electric_count), @record_timestamp
        union
            SELECT @household , @household_gas_count_constant , (@household_gas_count_weight * @household_gas_count), @record_timestamp
        union
            SELECT @household , @household_tv_count_constant , (@household_tv_count_weight * @household_tv_count), @record_timestamp
        union
            SELECT @household , @household_computer_count_constant , (@household_computer_count_weight * @household_computer_count), @record_timestamp
        union
            SELECT @household , @household_satellitedish_count_constant , (@household_satellitedish_count_weight * @household_satellitedish_count), @record_timestamp
        union
            SELECT @household , @household_generator_count_constant , (@household_generator_count_weight * @household_generator_count), @record_timestamp
        union
            SELECT @household , @household_car_count_constant , (@household_car_count_weight * @household_car_count), @record_timestamp
        union
            SELECT @household , @household_fishingboat_count_constant , (@household_fishingboat_count_weight * @household_fishingboat_count), @record_timestamp
        union
            SELECT @household , @household_durablesA_count_constant , (@household_durablesA_count_weight * @household_durablesA_count), @record_timestamp
        union
            SELECT @household , @household_vehicle_count_constant , (@household_vehicle_count_weight * @household_vehicle_count), @record_timestamp
        union
            SELECT @household , @household_owns_major_durable_constant , (@household_owns_major_durable_weight * @household_owns_major_durable), @record_timestamp
        union
            SELECT @household , @household_major_durable_count_constant , (@household_major_durable_count_weight * @household_major_durable_count), @record_timestamp
        union
            SELECT @household , @household_own_livestock_constant , (@household_own_livestock_weight * @household_own_livestock), @record_timestamp
        union
            SELECT @household , @household_sheep_goat_count_constant , (@household_sheep_goat_count_weight * @household_sheep_goat_count), @record_timestamp
        union
            SELECT @household , @household_owns_20plus_chicken_constant , (@household_owns_20plus_chicken_weight * @household_owns_20plus_chicken), @record_timestamp
        union
            SELECT @household , @household_owns_30plus_sheep_constant , (@household_owns_30plus_sheep_weight * @household_owns_30plus_sheep), @record_timestamp
        union
            SELECT @household , @household_owns_5plus_cattle_constant , (@household_owns_5plus_cattle_weight * @household_owns_5plus_cattle), @record_timestamp
        union
            SELECT @household , @household_owns_4plus_camels_horses_constant , (@household_owns_4plus_camels_horses_weight * @household_owns_4plus_camels_horses), @record_timestamp
        union
            SELECT @household , @household_owns_2plus_donkeys_constant , (@household_owns_2plus_donkeys_weight * @household_owns_2plus_donkeys), @record_timestamp
        union
            SELECT @household , @household_livestock_count_constant , (@household_livestock_count_weight * @household_livestock_count), @record_timestamp
        union
            SELECT @household , @household_land_access_constant , (@household_land_access_weight * @household_land_access), @record_timestamp
        union
            SELECT @household , @household_resides_separate_apartment_constant , (@household_resides_separate_apartment_weight * @household_resides_separate_apartment), @record_timestamp
        union
            SELECT @household , @household_resides_stickhouse_constant , (@household_resides_stickhouse_weight * @household_resides_stickhouse), @record_timestamp
        union
            SELECT @household , @household_resides_tent_constant , (@household_resides_tent_weight * @household_resides_tent), @record_timestamp
        union
            SELECT @household , @household_resides_separate_house_constant , (@household_resides_separate_house_weight * @household_resides_separate_house), @record_timestamp
        union
            SELECT @household , @household_resides_jingaad_house_constant , (@household_resides_jingaad_house_weight * @household_resides_jingaad_house), @record_timestamp
        union
            SELECT @household , @household_owns_dwelling_constant , (@household_owns_dwelling_weight * @household_owns_dwelling), @record_timestamp
        union
            SELECT @household , @lighting_grid_constant , (@lighting_grid_weight * @lighting_grid), @record_timestamp
        union
            SELECT @household , @lighting_solar_gas_constant , (@lighting_solar_gas_weight * @lighting_solar_gas), @record_timestamp
        union
            SELECT @household , @lighting_none_constant , (@lighting_none_weight * @lighting_none), @record_timestamp
        union
            SELECT @household , @lighting_multiple_constant , (@lighting_multiple_weight * @lighting_multiple), @record_timestamp
        union
            SELECT @household , @water_piped_home_constant , (@water_piped_home_weight * @water_piped_home), @record_timestamp
        union
            SELECT @household , @water_piped_compound_constant , (@water_piped_compound_weight * @water_piped_compound), @record_timestamp
        union
            SELECT @household , @water_public_tap_constant , (@water_public_tap_weight * @water_public_tap), @record_timestamp
        union
            SELECT @household , @water_tubewell_constant , (@water_tubewell_weight * @water_tubewell), @record_timestamp
        union
            SELECT @household , @water_protected_dugwell_constant , (@water_protected_dugwell_weight * @water_protected_dugwell), @record_timestamp
        union
            SELECT @household , @water_unprotected_dugwell_constant , (@water_unprotected_dugwell_weight * @water_unprotected_dugwell), @record_timestamp
        union
            SELECT @household , @water_protected_spring_constant , (@water_protected_spring_weight * @water_protected_spring), @record_timestamp
        union
            SELECT @household , @water_catchment_constant , (@water_catchment_weight * @water_catchment), @record_timestamp
        union
            SELECT @household , @water_rain_constant , (@water_rain_weight * @water_rain), @record_timestamp
        union
            SELECT @household , @water_bottled_constant , (@water_bottled_weight * @water_bottled), @record_timestamp
        union
            SELECT @household , @water_donkey_cart_constant , (@water_donkey_cart_weight * @water_donkey_cart), @record_timestamp
        union
            SELECT @household , @water_tanker_truck_constant , (@water_tanker_truck_weight * @water_tanker_truck), @record_timestamp
        union
            SELECT @household , @water_on_surface_constant , (@water_on_surface_weight * @water_on_surface), @record_timestamp
        union
            SELECT @household , @water_other_constant , (@water_other_weight * @water_other), @record_timestamp
        union
            SELECT @household , @no_toilet_facility_constant , (@no_toilet_facility_weight * @no_toilet_facility), @record_timestamp
        union
            SELECT @household , @toilet_flushes_constant , (@toilet_flushes_weight * @toilet_flushes), @record_timestamp
        union
            SELECT @household , @toilet_noflush_constant , (@toilet_noflush_weight * @toilet_noflush), @record_timestamp
        union
            SELECT @household , @toilet_pit_constant , (@toilet_pit_weight * @toilet_pit), @record_timestamp
        union
            SELECT @household , @toilet_shared_constant , (@toilet_shared_weight * @toilet_shared), @record_timestamp
        union
            SELECT @household , @toilet_other_constant , (@toilet_other_weight * @toilet_other), @record_timestamp
        union
            SELECT @household , @toilet_shared_4plus_households_constant , (@toilet_shared_4plus_households_weight * @toilet_shared_4plus_households), @record_timestamp
        union
            SELECT @household , @roof_metal_constant , (@roof_metal_weight * @roof_metal), @record_timestamp
        union
            SELECT @household , @roof_tile_constant , (@roof_tile_weight * @roof_tile), @record_timestamp
        union
            SELECT @household , @roof_haraar_constant , (@roof_haraar_weight * @roof_haraar), @record_timestamp
        union
            SELECT @household , @roof_raar_constant , (@roof_raar_weight * @roof_raar), @record_timestamp
        union
            SELECT @household , @roof_wood_constant , (@roof_wood_weight * @roof_wood), @record_timestamp
        union
            SELECT @household , @roof_plastic_constant , (@roof_plastic_weight * @roof_plastic), @record_timestamp
        union
            SELECT @household , @roof_concrete_constant , (@roof_concrete_weight * @roof_concrete), @record_timestamp
        union
            SELECT @household , @roof_other_constant , (@roof_other_weight * @roof_other), @record_timestamp
        union
            SELECT @household , @floor_ceramic_constant , (@floor_ceramic_weight * @floor_ceramic), @record_timestamp
        union
            SELECT @household , @floor_mud_constant , (@floor_mud_weight * @floor_mud), @record_timestamp
        union
            SELECT @household , @floor_wood_constant , (@floor_wood_weight * @floor_wood), @record_timestamp
        union
            SELECT @household , @floor_cement_constant , (@floor_cement_weight * @floor_cement), @record_timestamp
        union
            SELECT @household , @floor_other_constant , (@floor_other_weight * @floor_other), @record_timestamp
        union
            SELECT @household , @health_facility_time_constant , (@health_facility_time_weight * @health_facility_time), @record_timestamp
        union
            SELECT @household , @pmt_actual_constant, @pmt_actual_weight, @record_timestamp
        union
            SELECT @household , @household_region_constant, @household_region_weight, @record_timestamp;

        RETURN
        SELECT cast(sum(score) as DECIMAL) as totalscore
        from HWSScores
        WHERE HouseholdId=@household;
    --RETURN ref;  
    END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE    PROC  [dbo].[WelfareScoreRunCRF12]
    @Household INT,
    @Category VARCHAR(50)
AS
DECLARE @Id INT
BEGIN
    DECLARE @model_id INT;
    DECLARE @household_size_constant INT =1;
    DECLARE @household_size INT;
    DECLARE @household_size_weight DECIMAL;

    DECLARE @squared_household_constant INT =2;
    DECLARE @squared_household_size_weight DECIMAL;

    DECLARE @dependency_ratio_constant INT =3;
    DECLARE @dependency_ratio_computed DECIMAL;
    DECLARE @dependency_ratio_weight DECIMAL;

    DECLARE @members_15plusyears_constant INT =4;
    DECLARE @members_15plusyears INT;
    DECLARE @members_15plusyears_weight DECIMAL;

    DECLARE @members_readers_constant INT =5;
    DECLARE @members_readers DECIMAL;
    DECLARE @members_readers_weight DECIMAL;

    DECLARE @member_educator_constant INT =6;
    DECLARE @member_educator INT;
    DECLARE @member_educator_weight DECIMAL;

    DECLARE @is_non_idp_household_constant INT =7;
    DECLARE @is_non_idp_household INT;
    DECLARE @is_non_idp_household_weight DECIMAL;

    DECLARE @resident_host_community_constant INT =8;
    DECLARE @resident_host_community INT;
    DECLARE @resident_host_community_weight DECIMAL;

    DECLARE @members_workedLastWeek_constant INT =9;
    DECLARE @members_workedLastWeek INT;
    DECLARE @members_workedLastWeek_weight DECIMAL;

    DECLARE @members_worked_construction_constant INT =10;
    DECLARE @members_worked_construction INT;
    DECLARE @members_worked_construction_weight DECIMAL;

    DECLARE @members_worked_transportation_constant INT =11;
    DECLARE @members_worked_transportation INT;
    DECLARE @members_worked_transportation_weight DECIMAL;

    DECLARE @members_worked_professional_constant INT =12;
    DECLARE @members_worked_professional INT;
    DECLARE @members_worked_professional_weight DECIMAL;

    DECLARE @members_worked_health_constant INT =13;
    DECLARE @members_worked_health INT;
    DECLARE @members_worked_health_weight DECIMAL;

    DECLARE @household_head_widow_constant INT =14;
    DECLARE @household_head_widow INT;
    DECLARE @household_head_widow_weight DECIMAL;

    DECLARE @household_head_65plus_constant INT =15;
    DECLARE @household_head_65plus INT;
    DECLARE @household_head_65plus_weight DECIMAL;

    DECLARE @household_head_pastoral_constant INT =16;
    DECLARE @household_head_pastoral INT;
    DECLARE @household_head_pastoral_weight DECIMAL;

    DECLARE @household_fishes_constant INT =17;
    DECLARE @household_fishes INT;
    DECLARE @household_fishes_weight DECIMAL;

    DECLARE @household_head_age_constant INT =18;
    DECLARE @household_head_age INT;
    DECLARE @household_head_age_weight DECIMAL;

    DECLARE @household_head_squared_age_constant INT =19;
    DECLARE @household_head_squared_age INT;
    DECLARE @household_head_squared_age_weight DECIMAL;

    DECLARE @member_own_nonfarm_count_constant INT =20;
    DECLARE @member_own_nonfarm_count INT;
    DECLARE @member_own_nonfarm_count_weight DECIMAL;

    DECLARE @member_works_household_owned_nonfarm_count_constant INT =21;
    DECLARE @member_works_household_owned_nonfarm_count INT;
    DECLARE @member_works_household_owned_nonfarm_count_weight DECIMAL;

    DECLARE @HouseholdMembers_educated_aged15plus_constant INT =22;
    DECLARE @HouseholdMembers_educated_aged15plus INT;
    DECLARE @HouseholdMembers_educated_aged15plus_weight DECIMAL;

    DECLARE @household_head_works_agriculture_constant INT =23;
    DECLARE @household_head_works_agriculture INT;
    DECLARE @household_head_works_agriculture_weight DECIMAL;

    DECLARE @household_head_works_nonfarm_count_constant INT =24;
    DECLARE @household_head_works_nonfarm_count INT;
    DECLARE @household_head_works_nonfarm_count_weight DECIMAL;

    DECLARE @household_conditioner_count_constant INT =25;
    DECLARE @household_conditioner_count INT;
    DECLARE @household_conditioner_count_weight DECIMAL;

    DECLARE @household_washer_count_constant INT =26;
    DECLARE @household_washer_count INT;
    DECLARE @household_washer_count_weight DECIMAL;

    DECLARE @household_charcoal_count_constant INT =27;
    DECLARE @household_charcoal_count INT;
    DECLARE @household_charcoal_count_weight DECIMAL;

    DECLARE @household_electric_count_constant INT =28;
    DECLARE @household_electric_count INT;
    DECLARE @household_electric_count_weight DECIMAL;

    DECLARE @household_gas_count_constant INT =29;
    DECLARE @household_gas_count INT;
    DECLARE @household_gas_count_weight DECIMAL;

    DECLARE @household_tv_count_constant INT =30;
    DECLARE @household_tv_count INT;
    DECLARE @household_tv_count_weight DECIMAL;

    DECLARE @household_computer_count_constant INT =31;
    DECLARE @household_computer_count INT;
    DECLARE @household_computer_count_weight DECIMAL;

    DECLARE @household_satellitedish_count_constant INT =32;
    DECLARE @household_satellitedish_count INT;
    DECLARE @household_satellitedish_count_weight DECIMAL;

    DECLARE @household_generator_count_constant INT =33;
    DECLARE @household_generator_count INT;
    DECLARE @household_generator_count_weight DECIMAL;

    DECLARE @household_car_count_constant INT =34;
    DECLARE @household_car_count INT;
    DECLARE @household_car_count_weight DECIMAL;

    DECLARE @household_fishingboat_count_constant INT =35;
    DECLARE @household_fishingboat_count INT;
    DECLARE @household_fishingboat_count_weight DECIMAL;

    DECLARE @household_durablesA_count_constant INT =36;
    DECLARE @household_durablesA_count INT;
    DECLARE @household_durablesA_count_weight DECIMAL;

    DECLARE @household_vehicle_count_constant INT =37;
    DECLARE @household_vehicle_count INT;
    DECLARE @household_vehicle_count_weight DECIMAL;

    DECLARE @household_owns_major_durable_constant INT =38;
    DECLARE @household_owns_major_durable INT;
    DECLARE @household_owns_major_durable_weight DECIMAL;

    DECLARE @household_major_durable_count_constant INT =39;
    DECLARE @household_major_durable_count INT;
    DECLARE @household_major_durable_count_weight DECIMAL;

    DECLARE @household_own_livestock_constant INT =40;
    DECLARE @household_own_livestock INT;
    DECLARE @household_own_livestock_weight DECIMAL;

    DECLARE @household_sheep_goat_count_constant INT =41;
    DECLARE @household_sheep_goat_count INT;
    DECLARE @household_sheep_goat_count_weight DECIMAL;

    DECLARE @household_owns_20plus_chicken_constant INT =42;
    DECLARE @household_owns_20plus_chicken INT;
    DECLARE @household_owns_20plus_chicken_weight DECIMAL;

    DECLARE @household_owns_30plus_sheep_constant INT =43;
    DECLARE @household_owns_30plus_sheep INT;
    DECLARE @household_owns_30plus_sheep_weight DECIMAL;

    DECLARE @household_owns_5plus_cattle_constant INT =44;
    DECLARE @household_owns_5plus_cattle INT;
    DECLARE @household_owns_5plus_cattle_weight DECIMAL;

    DECLARE @household_owns_4plus_camels_horses_constant INT =45;
    DECLARE @household_owns_4plus_camels_horses INT;
    DECLARE @household_owns_4plus_camels_horses_weight DECIMAL;

    DECLARE @household_owns_2plus_donkeys_constant INT =46;
    DECLARE @household_owns_2plus_donkeys INT;
    DECLARE @household_owns_2plus_donkeys_weight DECIMAL;

    DECLARE @household_livestock_count_constant INT = 47;
    DECLARE @household_livestock_count INT;
    DECLARE @household_livestock_count_weight DECIMAL;

    DECLARE @household_land_access_constant INT =48;
    DECLARE @household_land_access INT;
    DECLARE @household_land_access_weight DECIMAL;

    DECLARE @household_resides_separate_apartment_constant INT =50;
    DECLARE @household_resides_separate_apartment INT;
    DECLARE @household_resides_separate_apartment_weight DECIMAL;

    DECLARE @household_resides_stickhouse_constant INT =51;
    DECLARE @household_resides_stickhouse INT;
    DECLARE @household_resides_stickhouse_weight DECIMAL;

    DECLARE @household_resides_tent_constant INT =52;
    DECLARE @household_resides_tent INT;
    DECLARE @household_resides_tent_weight DECIMAL;

    DECLARE @household_resides_separate_house_constant INT =49;
    DECLARE @household_resides_separate_house INT;
    DECLARE @household_resides_separate_house_weight DECIMAL;

    DECLARE @household_resides_jingaad_house_constant INT =53;
    DECLARE @household_resides_jingaad_house INT;
    DECLARE @household_resides_jingaad_house_weight DECIMAL;

    DECLARE @household_owns_dwelling_constant INT =54;
    DECLARE @household_owns_dwelling INT;
    DECLARE @household_owns_dwelling_weight DECIMAL;

    DECLARE @lighting_grid_constant INT =55;
    DECLARE @lighting_grid INT;
    DECLARE @lighting_grid_weight DECIMAL;

    DECLARE @lighting_solar_gas_constant INT =56;
    DECLARE @lighting_solar_gas INT;
    DECLARE @lighting_solar_gas_weight DECIMAL;

    DECLARE @lighting_none_constant INT =57;
    DECLARE @lighting_none INT;
    DECLARE @lighting_none_weight DECIMAL;

    DECLARE @lighting_multiple_constant INT =58;
    DECLARE @lighting_multiple INT;
    DECLARE @lighting_multiple_weight DECIMAL;

    DECLARE @water_piped_home_constant INT =59;
    DECLARE @water_piped_home INT;
    DECLARE @water_piped_home_weight DECIMAL;

    DECLARE @water_piped_compound_constant INT =60;
    DECLARE @water_piped_compound INT;
    DECLARE @water_piped_compound_weight DECIMAL;

    DECLARE @water_public_tap_constant INT =61;
    DECLARE @water_public_tap INT;
    DECLARE @water_public_tap_weight DECIMAL;

    DECLARE @water_tubewell_constant INT =62;
    DECLARE @water_tubewell INT;
    DECLARE @water_tubewell_weight DECIMAL;

    DECLARE @water_protected_dugwell_constant INT =63;
    DECLARE @water_protected_dugwell INT;
    DECLARE @water_protected_dugwell_weight DECIMAL;

    DECLARE @water_unprotected_dugwell_constant INT =64;
    DECLARE @water_unprotected_dugwell INT;
    DECLARE @water_unprotected_dugwell_weight DECIMAL;

    DECLARE @water_protected_spring_constant INT =65;
    DECLARE @water_protected_spring INT;
    DECLARE @water_protected_spring_weight INT =65;

    DECLARE @water_catchment_constant INT =66;
    DECLARE @water_catchment INT;
    DECLARE @water_catchment_weight DECIMAL;

    DECLARE @water_rain_constant INT =67;
    DECLARE @water_rain INT;
    DECLARE @water_rain_weight DECIMAL;

    DECLARE @water_bottled_constant INT =68;
    DECLARE @water_bottled INT;
    DECLARE @water_bottled_weight DECIMAL;

    DECLARE @water_donkey_cart_constant INT =69;
    DECLARE @water_donkey_cart INT;
    DECLARE @water_donkey_cart_weight DECIMAL;

    DECLARE @water_tanker_truck_constant INT =70;
    DECLARE @water_tanker_truck INT;
    DECLARE @water_tanker_truck_weight DECIMAL;

    DECLARE @water_on_surface_constant INT =71;
    DECLARE @water_on_surface INT;
    DECLARE @water_on_surface_weight DECIMAL;

    DECLARE @water_other_constant INT =72;
    DECLARE @water_other INT;
    DECLARE @water_other_weight DECIMAL;

    DECLARE @no_toilet_facility_constant INT =73;
    DECLARE @no_toilet_facility INT;
    DECLARE @no_toilet_facility_weight DECIMAL;

    DECLARE @toilet_flushes_constant INT =74;
    DECLARE @toilet_flushes INT;
    DECLARE @toilet_flushes_weight DECIMAL;

    DECLARE @toilet_noflush_constant INT =75;
    DECLARE @toilet_noflush INT;
    DECLARE @toilet_noflush_weight DECIMAL;

    DECLARE @toilet_pit_constant INT =76;
    DECLARE @toilet_pit INT;
    DECLARE @toilet_pit_weight DECIMAL;

    DECLARE @toilet_shared_constant INT =77;
    DECLARE @toilet_shared INT;
    DECLARE @toilet_shared_weight DECIMAL;

    DECLARE @toilet_other_constant INT =78;
    DECLARE @toilet_other INT;
    DECLARE @toilet_other_weight DECIMAL;

    DECLARE @toilet_shared_4plus_households_constant INT =79;
    DECLARE @toilet_shared_4plus_households INT;
    DECLARE @toilet_shared_4plus_households_weight DECIMAL;

    DECLARE @roof_metal_constant INT =80;
    DECLARE @roof_metal INT;
    DECLARE @roof_metal_weight DECIMAL;

    DECLARE @roof_tile_constant INT =81;
    DECLARE @roof_tile INT;
    DECLARE @roof_tile_weight DECIMAL;

    DECLARE @roof_haraar_constant INT =82;
    DECLARE @roof_haraar INT;
    DECLARE @roof_haraar_weight DECIMAL;

    DECLARE @roof_raar_constant INT =83;
    DECLARE @roof_raar INT;
    DECLARE @roof_raar_weight DECIMAL;

    DECLARE @roof_wood_constant INT =84;
    DECLARE @roof_wood INT;
    DECLARE @roof_wood_weight DECIMAL;

    DECLARE @roof_plastic_constant INT =85;
    DECLARE @roof_plastic INT;
    DECLARE @roof_plastic_weight DECIMAL;

    DECLARE @roof_concrete_constant INT =86;
    DECLARE @roof_concrete INT;
    DECLARE @roof_concrete_weight DECIMAL;

    DECLARE @roof_other_constant INT =87;
    DECLARE @roof_other INT;
    DECLARE @roof_other_weight DECIMAL;

    DECLARE @floor_ceramic_constant INT =88;
    DECLARE @floor_ceramic INT;
    DECLARE @floor_ceramic_weight DECIMAL;

    DECLARE @floor_mud_constant INT =89;
    DECLARE @floor_mud INT;
    DECLARE @floor_mud_weight DECIMAL;

    DECLARE @floor_wood_constant INT =90;
    DECLARE @floor_wood INT;
    DECLARE @floor_wood_weight DECIMAL;

    DECLARE @floor_other_constant INT =91;
    DECLARE @floor_other INT;
    DECLARE @floor_other_weight DECIMAL;

    DECLARE @floor_cement_constant INT =92;
    DECLARE @floor_cement INT;
    DECLARE @floor_cement_weight DECIMAL;

    DECLARE @health_facility_time_constant INT =93;
    DECLARE @health_facility_time INT;
    DECLARE @health_facility_time_weight DECIMAL;

    DECLARE @pmt_actual_constant INT =94;
    DECLARE @pmt_actual INT =1;
    DECLARE @pmt_actual_weight DECIMAL;

    DECLARE @household_region_constant INT;
    DECLARE @household_region_code VARCHAR(MAX);
    DECLARE @household_region INT;
    DECLARE @household_region_weight DECIMAL;

    DECLARE @age_14_and_below DATETIME;
    SET @age_14_and_below = DATEADD(YEAR, -14, GETDATE());

    DECLARE @age_15_and_below DATETIME;
    SET @age_15_and_below = DATEADD(YEAR, -15, GETDATE())

    DECLARE @age_65_and_above DATETIME
    SET @age_65_and_above = DATEADD(YEAR, -65, GETDATE())

    --DECLARE @category int =461;
    DECLARE @record_timestamp DATETIME;

    DECLARE @msg VARCHAR(150);
    DECLARE @status_code int;
    --DECLARE @created_by text;
    BEGIN

        SET @record_timestamp = GETDATE();

        IF NOT EXISTS (SELECT id
        FROM households
        WHERE id=@Household) 
---RAIS AN ERROR

DELETE FROM HWSScores WHERE HouseholdId=@Household

        SET @household_region_code = (	SELECT regions.code as statecode
        FROM households
            Left JOIN districts on households.DistrictId=districts.id
            Left JOIN regions on regions.id=districts.RegionId
        WHERE households.id=@Household);


        SET @household_region_constant = (SELECT id
        from HWSConstants
        WHERE name=@household_region_code);

        SET @household_region_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_region_constant AND CategoryId=@category);

        IF NOT EXISTS (SELECT id
        from HWSConstants
        WHERE name=@household_region_code) 
--RAISE AND ERROR

SET @household_size_constant = (SELECT id
        from HWSConstants
        WHERE name='Household size');

        SET @household_size =(SELECT count(*)
        From HouseholdMembers
        WHERE HouseholdId=@household);

        SET @household_size_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_size_constant AND CategoryId=@category);

        SET @squared_household_constant = (SELECT id
        from HWSConstants
        WHERE name='Squared household size');
        SET @squared_household_size_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@squared_household_constant AND CategoryId=@category);

        SET @dependency_ratio_constant = (SELECT id
        from HWSConstants
        WHERE name='Dependency ratio (Members 0-14 and 65 plus years old / Members age 15-65)');
        SET @dependency_ratio_computed = (SELECT COALESCE(
        (
            -- Sum of counts of members below 15 and above 65
            (
                SELECT COUNT(id) 
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth > @age_15_and_below
            ) +
            (
                SELECT COUNT(id) 
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth < @age_65_and_above
            )
        ) * 1.0 /  -- Ensure floating-point division
        NULLIF(
            (
                SELECT CAST(COUNT(id) AS DECIMAL(10, 2))
                FROM HouseholdMembers 
                WHERE HouseholdId = @household 
                  AND DateOfBirth > @age_65_and_above 
                  AND DateOfBirth < @age_15_and_below
            ), 0
        ), 0
    ) AS ratio
);




        SET @dependency_ratio_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@dependency_ratio_constant AND CategoryId=@category);


        SET @members_15plusyears_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members 15 and older');
        SET @members_15plusyears =(SELECT count(id)
        From HouseholdMembers
        WHERE HouseholdId=@household AND DateOfBirth< @age_15_and_below);
        SET @members_15plusyears_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_15plusyears_constant AND CategoryId=@category);


        SET @members_readers_constant = (SELECT id
        from HWSConstants
        WHERE name='Share of members who can read (but not necessarily write) among all members age 15 or more');

        SET @members_readers =  (SELECT COALESCE(((SELECT count(id) FROM HouseholdMembers WHERE HouseholdId=@household AND MemberCanReadId=5 AND DateOfBirth<@age_15_and_below) /
  NULLIF((SELECT cast(count(id) as DECIMAL(7,4)) FROM HouseholdMembers WHERE HouseholdId=@household  AND DateOfBirth<@age_15_and_below),0)),0) as reader_share);



        SET @members_readers_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_readers_constant AND CategoryId=@category);

        SET @member_educator_constant = (SELECT id
        from HWSConstants
        WHERE name='At least one person working in education');
        SET @member_educator= (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=413);
        SET @member_educator_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_educator_constant AND CategoryId=@category);

        SET @is_non_idp_household_constant = (SELECT id
        from HWSConstants
        WHERE name='Non-camp IDP household');
        SET @is_non_idp_household = (SELECT (CASE WHEN IsIdpHouseholdId=5 THEN 1 ELSE 0 END) as is_non_idp
        FROM
            HouseholdCharacteristics
        WHERE HouseholdId=@household );
        SET @is_non_idp_household_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@is_non_idp_household_constant AND CategoryId=@category);

        SET @resident_host_community_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a host community (in which significant numbers of IDPs are concentrated)');
        SET @resident_host_community =(SELECT (CASE WHEN IsNonIdpLivingAroundCampId=5 THEN 1 ELSE 0 END)
        FROM HouseholdCharacteristics
        WHERE 
                           HouseholdId=@household );
        SET @resident_host_community_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@resident_host_community_constant AND CategoryId=@category);

        SET @members_workedLastWeek_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members who are working (in last 7 days)');
        SET @members_workedLastWeek = (SELECT count(id)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND hasworkedinmonthid=5 );
        SET @members_workedLastWeek_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_workedLastWeek_constant AND CategoryId=@category);

        SET @members_worked_construction_constant = (SELECT id
        from HWSConstants
        WHERE name='At least one person working in construction');
        SET @members_worked_construction = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=302 );
        SET @members_worked_construction_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_construction_constant AND CategoryId=@category);

        SET @members_worked_transportation_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in transportation');
        SET @members_worked_transportation =(SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=405 );
        SET @members_worked_transportation_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_transportation_constant AND CategoryId=@category);

        SET @members_worked_professional_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in professional services');
        SET @members_worked_professional = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=410 );
        SET @members_worked_professional_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_professional_constant AND CategoryId=@category);

        SET @members_worked_health_constant =(SELECT id
        from HWSConstants
        WHERE name='At least one person working in health');
        SET @members_worked_health = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND SectorId=414 );
        SET @members_worked_health_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@members_worked_health_constant AND CategoryId=@category);

        SET @household_head_widow_constant =(SELECT id
        from HWSConstants
        WHERE name='Household head is a widow');
        SET @household_head_widow = (SELECT (CASE WHEN maritalstatusid=247 THEN 1 ELSE 0 END)as is_widow
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9  );
        SET @household_head_widow_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_widow_constant AND CategoryId=@category);

        SET @household_head_65plus_constant = (SELECT id
        from HWSConstants
        WHERE name='Head is 65+ years old');
        SET @household_head_65plus = (SELECT (CASE WHEN (DateOfBirth < @age_65_and_above) THEN 1 ELSE 0 END) as is_65plus
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9 );
        SET @household_head_65plus_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_65plus_constant AND CategoryId=@category);

        SET @household_head_pastoral_constant =(SELECT id
        from HWSConstants
        WHERE name='Head is pastoral (away for extended period of time with livestock)');
        SET @household_head_pastoral =  (SELECT (CASE WHEN Headonlivestockmonthsaway>=1 THEN 1 ELSE 0 END) as months_away
        FROM
            HouseholdCharacteristics
        WHERE HouseholdId=@household );
        SET @household_head_pastoral_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_pastoral_constant AND CategoryId=@category);

        SET @household_fishes_constant =(SELECT id
        from HWSConstants
        WHERE name='Household engages in fishing');
        SET @household_fishes = (SELECT (CASE WHEN AnyMemberFishId=5 THEN 1 ELSE 0 END)
        FROM HouseholdCharacteristics
        WHERE HouseholdId=@household);
        SET @household_fishes_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_fishes_constant AND CategoryId=@category);

        SET @household_head_age_constant = (SELECT id
        from HWSConstants
        WHERE name='Age of household head');
        SET @household_head_age =( SELECT CAST(DATEDIFF(YEAR, DateOfBirth, GETDATE()) AS VARCHAR(2)) AS AGE
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9);
        SET @household_head_age_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_age_constant AND CategoryId=@category);

        SET @household_head_squared_age_constant = (SELECT id
        from HWSConstants
        WHERE name='Squared age of household head');
        SET @household_head_squared_age =@household_head_age * @household_head_age;
        SET @household_head_squared_age_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_squared_age_constant AND CategoryId=@category);

        SET @member_own_nonfarm_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Main employment: At least one member is a non-farm own account work (e.g. business owner)');
        SET @member_own_nonfarm_count = (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId!=9 AND MonthMainActivityId = 134 );
        SET @member_own_nonfarm_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_own_nonfarm_count_constant AND CategoryId=@category);

        SET @member_works_household_owned_nonfarm_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Main employment: At least one member help in non-farm business owned by the household');
        SET @member_works_household_owned_nonfarm_count = (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId!=9 AND MonthMainActivityId = 324 );
        SET @member_works_household_owned_nonfarm_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@member_works_household_owned_nonfarm_count_constant AND CategoryId=@category);

        SET @HouseholdMembers_educated_aged15plus_constant = (SELECT id
        from HWSConstants
        WHERE name='Number of household members 15 and older with any education');
        SET @HouseholdMembers_educated_aged15plus =(SELECT count(id)
                                                as educated_members
        FROM HouseholdMembers
        WHERE
                                                HouseholdId=@household
            AND DateOfBirth < @age_14_and_below
            AND HasAttendedSchoolId =5);

        SET @HouseholdMembers_educated_aged15plus_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@householdMembers_educated_aged15plus_constant AND CategoryId=@category);

        SET @household_head_works_agriculture_constant = (SELECT id
        from HWSConstants
        WHERE name='Household head is working in agriculture');
        SET @household_head_works_agriculture = (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdMembers
        WHERE HouseholdId=@household AND RelationshipId=9 AND SectorId=34);
        SET @household_head_works_agriculture_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_works_agriculture_constant AND CategoryId=@category);

        SET @household_head_works_nonfarm_count_constant = (SELECT id
        from HWSConstants
        WHERE name='Household head is working in non-farm own account work');
        SET @household_head_works_nonfarm_count = (SELECT count(id)
        FROM HouseholdMembers
        WHERE HouseholdId=@household
            AND RelationshipId=9 AND MonthMainActivityId=134 );
        SET @household_head_works_nonfarm_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_head_works_nonfarm_count_constant AND CategoryId=@category);

        SET @household_conditioner_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own an air conditioner');
        SET @household_conditioner_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=382);
        SET @household_conditioner_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_conditioner_count_constant AND CategoryId=@category);

        SET @household_washer_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a washer');
        SET @household_washer_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=384);
        SET @household_washer_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_washer_count_constant AND CategoryId=@category);

        SET @household_charcoal_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a charcoal stove');
        SET @household_charcoal_count = (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=385);
        SET @household_charcoal_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_charcoal_count_constant AND CategoryId=@category);

        SET @household_electric_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own an electric stove');
        SET @household_electric_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=386);
        SET @household_electric_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_electric_count_constant AND CategoryId=@category);

        SET @household_gas_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a gas stove');
        SET @household_gas_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=387);
        SET @household_gas_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_gas_count_constant AND CategoryId=@category);

        SET @household_tv_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a TV');
        SET @household_tv_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=388);
        SET @household_tv_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_tv_count_constant AND CategoryId=@category);

        SET @household_computer_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a computer');
        SET @household_computer_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=389);
        SET @household_computer_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_computer_count_constant AND CategoryId=@category);

        SET @household_satellitedish_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a satellite dish');
        SET @household_satellitedish_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=390);
        SET @household_satellitedish_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_satellitedish_count_constant AND CategoryId=@category);

        SET @household_generator_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a generator');
        SET @household_generator_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=391);
        SET @household_generator_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_generator_count_constant AND CategoryId=@category);

        SET @household_car_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own a car');
        SET @household_car_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetId=104);
        SET @household_car_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_car_count_constant AND CategoryId=@category);

        SET @household_fishingboat_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns a fishing boat');
        SET @household_fishingboat_count= (SELECT (CASE WHEN sum(AssetNumber)>=1 THEN 1 ELSE 0 END)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND (AssetId=108 OR AssetId=109) );
        SET @household_fishingboat_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_fishingboat_count_constant AND CategoryId=@category);

        SET @household_durablesA_count_constant =(SELECT Id
        from HWSConstants
        WHERE name='Number of household durables (type A)');


        SET @household_durablesA_count = (SELECT count(*) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1 AND
            (AssetId=382 OR AssetId=383 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=390 OR AssetId=391 OR AssetId=105 
                               ));
        SET @household_durablesA_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_durablesA_count_constant AND CategoryId=@category);

        SET @household_vehicle_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number of cars, trucks, boats');
        SET @household_vehicle_count= (SELECT count(*)
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1
            AND (AssetId=104 OR AssetId=106 OR AssetId=108 OR AssetId=109) );

        SET @household_vehicle_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_vehicle_count_constant AND CategoryId=@category);

        SET @household_owns_major_durable_constant =(SELECT id
        from HWSConstants
        WHERE name='Household ows a major durable item (AC, refrigerator, washer, charcoal/elect/gas stove, motorcycle, car, satellite dish, TV, generator, fishing boat)');
        SET @household_owns_major_durable = (SELECT ( CASE WHEN sum(AssetNumber) >= 1 THEN  1 ELSE 0 END  ) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND
            (AssetId=382 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=389 OR AssetId=390 OR AssetId=391 OR AssetId=104
            OR AssetId=108 OR AssetId=109 OR AssetId=105 OR AssetId=383
                               ));
        SET @household_owns_major_durable_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_major_durable_constant AND CategoryId=@category);

        SET @household_major_durable_count_constant =(SELECT Id
        from HWSConstants
        WHERE name='Number of major durables');

        SET @household_major_durable_count=(SELECT COALESCE(sum(AssetNumber),0) as major_durables
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=20 AND AssetNumber>=1 AND
            (AssetId=382 OR AssetId=383 OR AssetId=384 OR AssetId=385 OR AssetId=386 OR AssetId=387
            OR AssetId=388 OR AssetId=390 OR AssetId=391 OR AssetId=104 OR AssetId=105
            OR (AssetId=108 OR AssetId=109)  
                               ));

        SET @household_major_durable_count_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_major_durable_count_constant AND CategoryId=@category);

        SET @household_own_livestock_constant =(SELECT id
        from HWSConstants
        WHERE name='Household own livestock');
        SET @household_own_livestock =(SELECT ( CASE WHEN sum(AssetNumber) >= 1 THEN  1 ELSE 0 END  ) as owns_livestock
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=97 OR AssetId=98 OR AssetId=100 OR AssetId=101 OR AssetId=102
                               ));
        SET @household_own_livestock_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_own_livestock_constant AND CategoryId=@category);

        SET @household_sheep_goat_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number sheep or goats owned by household');
        SET @household_sheep_goat_count =(SELECT sum(AssetNumber) as livestock_count
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=98);
        SET @household_sheep_goat_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_sheep_goat_count_constant AND CategoryId=@category);

        SET @household_owns_20plus_chicken_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 20 chickens');
        SET @household_owns_20plus_chicken =(SELECT ( CASE WHEN sum(AssetNumber) >= 20 THEN  1 ELSE 0 END  ) as owns_chickens
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND AssetId=465
                               		);
        SET @household_owns_20plus_chicken_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_20plus_chicken_constant AND CategoryId=@category);

        SET @household_owns_30plus_sheep_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 30+ sheep');
        SET @household_owns_30plus_sheep =(SELECT ( CASE WHEN sum(AssetNumber) >= 30 THEN  1 ELSE 0 END  ) as own_30plus_sheep
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=98);
        SET @household_owns_30plus_sheep_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_30plus_sheep_constant AND CategoryId=@category);

        SET @household_owns_5plus_cattle_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 5 or more cattle');
        SET @household_owns_5plus_cattle =(SELECT ( CASE WHEN sum(AssetNumber) >= 5 THEN  1 ELSE 0 END  ) as own_5plus_cattle
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=97);
        SET @household_owns_5plus_cattle_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_5plus_cattle_constant AND CategoryId=@category);

        SET @household_owns_4plus_camels_horses_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 4 or more camels or horses');
        SET @household_owns_4plus_camels_horses =(SELECT ( CASE WHEN sum(AssetNumber) >= 4 THEN  1 ELSE 0 END  ) as owns_4pluscamels_horses
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=100 OR AssetId=101 ));
        SET @household_owns_4plus_camels_horses_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_4plus_camels_horses_constant AND CategoryId=@category);

        SET @household_owns_2plus_donkeys_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns over 2 or more donkeys');
        SET @household_owns_2plus_donkeys =(SELECT ( CASE WHEN sum(AssetNumber) >= 2 THEN  1 ELSE 0 END  ) as own_2plus_donkeys
        FROM HouseholdAssets
        WHERE
                                     HouseholdId=@household AND AssetTypeId=19 AND AssetId=102);
        SET @household_owns_2plus_donkeys_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_2plus_donkeys_constant AND CategoryId=@category);

        SET @household_livestock_count_constant =(SELECT id
        from HWSConstants
        WHERE name='Number of sheep, goats, camels, and horses');
        SET @household_livestock_count =(SELECT sum(AssetNumber) as livestock_count
        FROM HouseholdAssets
        WHERE HouseholdId=@household AND AssetTypeId=19 AND
            (AssetId=98 OR AssetId=100 OR AssetId=101));
        SET @household_livestock_count_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_livestock_count_constant AND CategoryId=@category);

        SET @household_land_access_constant =(SELECT id
        from HWSConstants
        WHERE name='Household has access to access to any plot of land used for agriculture');
        SET @household_land_access =(SELECT ( CASE WHEN  HasLandAccessId =5 THEN  1 ELSE 0 END  ) as land_access
        FROM HouseholdCharacteristics
        WHERE
                                     HouseholdId=@household );
        SET @household_land_access_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_land_access_constant AND CategoryId=@category);

        SET @household_resides_separate_apartment_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a separate appartment');
        SET @household_resides_separate_apartment = (SELECT ( CASE 
                                                     WHEN  HouseTypeId =38 THEN  1 
                                                     ELSE 0 END  )
                                                as residence_in_apartment
        FROM HouseholdCharacteristics
        WHERE
                                                HouseholdId=@household );
        SET @household_resides_separate_apartment_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_separate_apartment_constant AND CategoryId=@category);

        SET @household_resides_stickhouse_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in Stick house (Kamar/Dhis/Buul)');
        SET @household_resides_stickhouse = (SELECT (CASE 
                                         WHEN  HouseTypeId =372 THEN  1 
                                         ELSE 0 END  )
                                         as residence_in_stickhouse
        FROM HouseholdCharacteristics
        WHERE
                                        HouseholdId=@household );

        SET @household_resides_stickhouse_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_stickhouse_constant AND CategoryId=@category);

        SET @household_resides_tent_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in Tent (including tarpaulin and canvas tents)');
        SET @household_resides_tent = (SELECT (CASE 
                                    WHEN  HouseTypeId =43 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_tent
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_tent_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_tent_constant AND CategoryId=@category);

        SET @household_resides_separate_house_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a separate house');
        SET @household_resides_separate_house = (SELECT (CASE 
                                    WHEN  HouseTypeId =39 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_house
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_separate_house_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_separate_house_constant AND CategoryId=@category);
        SET @household_resides_jingaad_house_constant =(SELECT id
        from HWSConstants
        WHERE name='Household resides in a jingaad house');
        SET @household_resides_jingaad_house = (SELECT (CASE 
                                    WHEN  HouseTypeId =42 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_jingaad
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_resides_jingaad_house_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_resides_jingaad_house_constant AND CategoryId=@category);

        SET @household_owns_dwelling_constant =(SELECT id
        from HWSConstants
        WHERE name='Household owns its dwelling');
        SET @household_owns_dwelling = (SELECT (CASE 
                                    WHEN  HouseOwnershipId =45 THEN  1 
                                    ELSE 0 END  )
                                    as home_owner
        FROM HouseholdCharacteristics
        WHERE
                                HouseholdId=@household );

        SET @household_owns_dwelling_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@household_owns_dwelling_constant AND CategoryId=@category);

        SET @lighting_grid_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: grid');
        SET @lighting_grid = (SELECT (CASE 
                        WHEN  ElectricitySourceId =65 THEN  1 
                        ELSE 0 END  )
                        as grid_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_grid_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_grid_constant AND CategoryId=@category);

        SET @lighting_solar_gas_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: solar or gas');
        SET @lighting_solar_gas = (SELECT (CASE 
                        WHEN  ElectricitySourceId =68 THEN  1
                        WHEN  ElectricitySourceId =67 THEN  1 
                        WHEN  ElectricitySourceId =369 THEN  1  
                        ELSE 0 END  )
                        as solar_gas_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @lighting_solar_gas_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_solar_gas_constant AND CategoryId=@category);
        SET @lighting_none_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: None');
        SET @lighting_none = (SELECT (CASE 
                        WHEN  ElectricitySourceId =370 THEN  1 
                        ELSE 0 END  )
                        as no_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_none_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_none_constant AND CategoryId=@category);

        SET @lighting_multiple_constant =(SELECT id
        from HWSConstants
        WHERE name='Source of lighting: Candle, Open wick lamp, Hurricane lamp with glass cover, Pressurized mantle lamp, Firewood, Other');
        SET @lighting_multiple =(SELECT (CASE 
                        WHEN  ElectricitySourceId =71 THEN  1
                        WHEN  ElectricitySourceId =345 THEN  1
                        WHEN  ElectricitySourceId =365 THEN  1 
                        WHEN  ElectricitySourceId =366 THEN  1  
                        WHEN  ElectricitySourceId =367 THEN  1  
                        WHEN  ElectricitySourceId =368 THEN  1  
                        ELSE 0 END  )
                        as multiple_sources
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @lighting_multiple_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@lighting_multiple_constant AND CategoryId=@category);

        SET @water_piped_home_constant =(SELECT id
        from HWSConstants
        WHERE name='Piped water into the home');
        SET @water_piped_home =(SELECT (CASE 
                        WHEN  WaterSourceId =50 THEN  1 
                        ELSE 0 END  )
                        as water_piped_home
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_piped_home_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_piped_home_constant AND CategoryId=@category);

        SET @water_piped_compound_constant =(SELECT id
        from HWSConstants
        WHERE name='Piped water into compound');
        SET @water_piped_compound =(SELECT (CASE 
                        WHEN  WaterSourceId =51 THEN  1 
                        ELSE 0 END  )
                        as water_piped_compound
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_piped_compound_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_piped_compound_constant AND CategoryId=@category);

        SET @water_public_tap_constant =(SELECT id
        from HWSConstants
        WHERE name='Public tap');
        SET @water_public_tap =(SELECT (CASE 
                        WHEN  WaterSourceId =52 THEN  1 
                        ELSE 0 END  )
                        as water_public_tap
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_public_tap_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_public_tap_constant AND CategoryId=@category);

        SET @water_tubewell_constant  =(SELECT id
        from HWSConstants
        WHERE name='Tubewell / borehole');
        SET @water_tubewell =(SELECT (CASE 
                        WHEN  WaterSourceId =53 THEN  1 
                        ELSE 0 END  )
                        as water_tubewell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_tubewell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tubewell_constant AND CategoryId=@category);



        SET @water_protected_dugwell_constant  =(SELECT id
        from HWSConstants
        WHERE name='Protected dug well');
        SET @water_protected_dugwell =(SELECT (CASE 
                        WHEN  WaterSourceId =54 THEN  1 
                        ELSE 0 END  )
                        as tubewell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_protected_dugwell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tubewell_constant AND CategoryId=@category);


        SET @water_unprotected_dugwell_constant = (SELECT id
        from HWSConstants
        WHERE name='Unprotected dug well');
        SET @water_unprotected_dugwell =(SELECT (CASE 
                        WHEN  WaterSourceId =56 THEN  1 
                        ELSE 0 END  )
                        as unprotected_dugwell
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_unprotected_dugwell_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_unprotected_dugwell_constant AND CategoryId=@category);

        SET @water_protected_spring_constant =(SELECT id
        from HWSConstants
        WHERE name='Protectedspring');
        SET @water_protected_spring =(SELECT (CASE 
                        WHEN  WaterSourceId =377 THEN  1 
                        ELSE 0 END  )
                        as water_protected_spring
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_protected_spring_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_protected_spring_constant AND CategoryId=@category);

        SET @water_catchment_constant =(SELECT id
        from HWSConstants
        WHERE name='Water catchment');
        SET @water_catchment =(SELECT (CASE 
                        WHEN  WaterSourceId =57 THEN  1 
                        ELSE 0 END  )
                        as water_catchment
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_catchment_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_catchment_constant AND CategoryId=@category);

        SET @water_rain_constant =(SELECT id
        from HWSConstants
        WHERE name='Rainwater collection');
        SET @water_rain =(SELECT (CASE 
                        WHEN  WaterSourceId =58 THEN  1 
                        ELSE 0 END  )
                        as rain_water
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_rain_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_rain_constant AND CategoryId=@category);

        SET @water_bottled_constant =(SELECT id
        from HWSConstants
        WHERE name='Bottled water');
        SET @water_bottled =(SELECT (CASE 
                        WHEN  WaterSourceId =378 THEN  1 
                        ELSE 0 END  )
                        as rain_water
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @water_bottled_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_bottled_constant AND CategoryId=@category);

        SET @water_donkey_cart_constant =(SELECT id
        from HWSConstants
        WHERE name='Donkey carts / carts with small tank or drum');
        SET @water_donkey_cart = (SELECT (CASE 
                        WHEN  WaterSourceId =59 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_donkey_cart_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_donkey_cart_constant AND CategoryId=@category);

        SET @water_tanker_truck_constant =(SELECT id
        from HWSConstants
        WHERE name='Tanker-truck');
        SET @water_tanker_truck = (SELECT (CASE 
                        WHEN  WaterSourceId =60 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_tanker_truck_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_tanker_truck_constant AND CategoryId=@category);

        SET @water_on_surface_constant =(SELECT id
        from HWSConstants
        WHERE name='Surface water (river, dam, lake, pond, stream, canal, irrigation channels)');

        SET @water_on_surface = (SELECT (CASE 
                        WHEN  WaterSourceId =61 THEN  1 
                        ELSE 0 END  )
                        as water_on_surface
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_on_surface_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_on_surface_constant AND CategoryId=@category);

        SET @water_other_constant =(SELECT id
        from HWSConstants
        WHERE name='Other');
        SET @water_other = (SELECT (CASE 
                        WHEN  WaterSourceId =64 THEN  1 
                        ELSE 0 END  )
                        as unprotected_source
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @water_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@water_other_constant AND CategoryId=@category);


        SET @no_toilet_facility_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: No facilities');
        SET @no_toilet_facility = (SELECT (CASE 
                        WHEN  HasToiletFacilityId =6 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @no_toilet_facility_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@no_toilet_facility_constant AND CategoryId=@category);

        SET @toilet_flushes_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: Any flush /pour toilet');
        SET @toilet_flushes = (SELECT (CASE 
                        WHEN  ToiletId =72 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_flushes_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_flushes_constant AND CategoryId=@category);

        SET @toilet_noflush_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: non-flush/pour toilet latrine (VIP or slab)');
        SET @toilet_noflush = (SELECT (CASE 
                        WHEN  ToiletId =73 THEN  1 
                        ELSE 0 END  )
                        as non_flush
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_noflush_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_noflush_constant AND CategoryId=@category);

        SET @toilet_pit_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type:  pit latrine');
        SET @toilet_pit = (SELECT (CASE 
                        WHEN  ToiletId =74 THEN  1 
                        ELSE 0 END  )
                        as pit_latrine
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );

        SET @toilet_pit_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_pit_constant AND CategoryId=@category);

        SET @toilet_shared_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: shared toilet');
        SET @toilet_shared = (SELECT (CASE 
                        WHEN  ToiletId =348 THEN  1 
                        ELSE 0 END  )
                        as toilet_shared
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_shared_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_shared_constant AND CategoryId=@category);

        SET @toilet_other_constant = (SELECT id
        from HWSConstants
        WHERE name='Toilet type: other');
        SET @toilet_other = (SELECT (CASE 
                        WHEN  ToiletId =75 THEN  1 
                        ELSE 0 END  )
                        as other_toilet_type
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_other_constant AND CategoryId=@category);

        SET @toilet_shared_4plus_households_constant =(SELECT id
        from HWSConstants
        WHERE name='Toilet facility (regardless of type) is shared by 4 or more households');
        SET @toilet_shared_4plus_households = (SELECT (CASE 
                        WHEN  ToiletFacilitySharedBy >=4 THEN  1 
                        ELSE 0 END  )
                         ToiletFacilitySharedBy
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @toilet_shared_4plus_households_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@toilet_shared_4plus_households_constant AND CategoryId=@category);

        SET @roof_metal_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: metal');
        SET @roof_metal = (SELECT (CASE 
                        WHEN  RoofMaterialId =352 THEN  1 
                        ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_metal_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_metal_constant AND CategoryId=@category);

        SET @roof_tile_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Tile');
        SET @roof_tile =(SELECT (CASE 
                        WHEN  RoofMaterialId =353 THEN  1 
                        ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_tile_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_tile_constant AND CategoryId=@category);

        SET @roof_haraar_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Harar');
        SET @roof_haraar = (SELECT (CASE WHEN  RoofMaterialId =354 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_haraar_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_haraar_constant AND CategoryId=@category);

        SET @roof_raar_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Raar');
        SET @roof_raar = (SELECT (CASE WHEN  RoofMaterialId =355 THEN  1  ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_raar_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_raar_constant AND CategoryId=@category);

        SET @roof_wood_constant =(SELECT id
        from HWSConstants
        WHERE name='Material of roof: Wood');
        SET @roof_wood = (SELECT (CASE WHEN  RoofMaterialId =356 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_wood_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_wood_constant AND CategoryId=@category);

        SET @roof_plastic_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Plastic');
        SET @roof_plastic = (SELECT (CASE WHEN  RoofMaterialId =357 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_plastic_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_plastic_constant AND CategoryId=@category);

        SET @roof_concrete_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Concrete');
        SET @roof_concrete = (SELECT (CASE WHEN  RoofMaterialId =358 THEN  1  ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @roof_concrete_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_concrete_constant AND CategoryId=@category);


        SET @roof_other_constant = (SELECT id
        from HWSConstants
        WHERE name='Material of roof: Other');
        SET @roof_other = (SELECT (CASE WHEN  RoofMaterialId =359 THEN  1 ELSE 0 END  )
                        as RoofMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household);
        SET @roof_other_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@roof_other_constant AND CategoryId=@category);

        SET @floor_ceramic_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Ceramic tile');
        SET @floor_ceramic = (SELECT (CASE 
                        WHEN  FloorMaterialId =361 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_ceramic_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_ceramic_constant AND CategoryId=@category);

        SET @floor_mud_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Mud');
        SET @floor_mud = (SELECT (CASE 
                        WHEN  FloorMaterialId =362 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_mud_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_mud_constant AND CategoryId=@category);

        SET @floor_wood_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Wood');
        SET @floor_wood = (SELECT (CASE 
                        WHEN  FloorMaterialId =363 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_wood_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_wood_constant AND CategoryId=@category);

        SET @floor_other_constant =(SELECT id
        from HWSConstants
        WHERE name='Floor material: Other');
        SET @floor_other = (SELECT (CASE 
                        WHEN  FloorMaterialId =364 THEN  1 
                        ELSE 0 END  )
                        as FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
                        HouseholdId=@household );
        SET @floor_other_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_other_constant AND CategoryId=@category);

        SET @floor_cement_constant =(SELECT id
        from HWSConstants
        WHERE name='Flooring material: Cement');
        SET @floor_cement = (SELECT (CASE 
                        WHEN  FloorMaterialId =360 THEN  1 
                        ELSE 0 END  )
         FloorMaterialId
        FROM HouseholdCharacteristics
        WHERE
        HouseholdId=@household );
        SET @floor_cement_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@floor_cement_constant AND CategoryId=@category);

        SET @health_facility_time_constant = (SELECT id
        from HWSConstants
        WHERE name='Time to reach a health center: over 2 hours');
        SET @health_facility_time = (SELECT (CASE 
        WHEN  health_facility_travel_time_id =396 THEN  1 
        WHEN  health_facility_travel_time_id =397 THEN  1 
        ELSE 0 END  )
         health_facility_travel_time_id
        FROM household_services
        WHERE
        HouseholdId=@household );
        SET @health_facility_time_weight = (SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@health_facility_time_constant AND CategoryId=@category);

        SET @pmt_actual_constant =(SELECT id
        from HWSConstants
        WHERE name='PMT Constant');
        SET @pmt_actual_weight =(SELECT weight
        FROM HWSWeights
        WHERE HWSConstantId=@pmt_actual_constant AND CategoryId=@category );

        INSERT INTO HWSScores
            (HouseholdId,HWSConstantId,Score,CreatedOn)
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            SELECT @household , @household_size_constant , ( @household_size_weight * @household_size), @record_timestamp
        union
            SELECT @household , @squared_household_constant , (@squared_household_size_weight*(@household_size * @household_size)), @record_timestamp
        union
            SELECT @household , @dependency_ratio_constant , cast(@dependency_ratio_weight * @dependency_ratio_computed as DECIMAL(7,4)), @record_timestamp
        union
            SELECT @household , @members_15plusyears_constant , ( @members_15plusyears_weight * @members_15plusyears), @record_timestamp
        union
            SELECT @household , @members_readers_constant , ( @members_readers_weight * @members_readers), @record_timestamp
        union
            SELECT @household , @member_educator_constant , ( @member_educator_weight * @member_educator), @record_timestamp
        union
            SELECT @household , @is_non_idp_household_constant , ( @is_non_idp_household_weight * @is_non_idp_household), @record_timestamp
        union
            SELECT @household , @resident_host_community_constant , ( @resident_host_community_weight * @resident_host_community), @record_timestamp
        union
            SELECT @household , @members_workedLastWeek_constant , ( @members_workedLastWeek_weight * @members_workedLastWeek), @record_timestamp
        union
            SELECT @household , @members_worked_construction_constant , ( @members_worked_construction_weight * @members_worked_construction), @record_timestamp
        union
            SELECT @household , @members_worked_transportation_constant , ( @members_worked_transportation_weight * @members_worked_transportation), @record_timestamp
        union
            SELECT @household , @members_worked_professional_constant , ( @members_worked_professional_weight * @members_worked_professional), @record_timestamp
        union
            SELECT @household , @members_worked_health_constant , ( @members_worked_health_weight * @members_worked_health), @record_timestamp
        union
            SELECT @household , @household_head_widow_constant , ( @household_head_widow_weight * @household_head_widow), @record_timestamp
        union
            SELECT @household , @household_head_65plus_constant , (@household_head_65plus_weight * @household_head_65plus), @record_timestamp
        union
            SELECT @household , @household_head_pastoral_constant , ( @household_head_pastoral_weight * @household_head_pastoral), @record_timestamp
        union
            SELECT @household , @household_fishes_constant , (@household_fishes_weight * @household_fishes), @record_timestamp
        union
            SELECT @household , @household_head_age_constant , ( @household_head_age_weight * @household_head_age), @record_timestamp
        union
            SELECT @household , @household_head_squared_age_constant , ( @household_head_squared_age_weight * @household_head_squared_age), @record_timestamp
        union
            SELECT @household , @member_own_nonfarm_count_constant , ( @member_own_nonfarm_count_weight * @member_own_nonfarm_count), @record_timestamp
        union
            SELECT @household , @member_works_household_owned_nonfarm_count_constant , ( @member_works_household_owned_nonfarm_count_weight * @member_works_household_owned_nonfarm_count), @record_timestamp
        union
            SELECT @household , @HouseholdMembers_educated_aged15plus_constant , ( @HouseholdMembers_educated_aged15plus_weight * @HouseholdMembers_educated_aged15plus), @record_timestamp
        union
            SELECT @household , @household_head_works_agriculture_constant , ( @household_head_works_agriculture_weight * @household_head_works_agriculture), @record_timestamp
        union
            SELECT @household , @household_head_works_nonfarm_count_constant , ( @household_head_works_nonfarm_count_weight * @household_head_works_nonfarm_count), @record_timestamp
        union
            SELECT @household , @household_conditioner_count_constant , (@household_conditioner_count_weight * @household_conditioner_count), @record_timestamp
        union
            SELECT @household , @household_washer_count_constant , (@household_washer_count_weight * @household_washer_count), @record_timestamp
        union
            SELECT @household , @household_charcoal_count_constant , (@household_charcoal_count_weight * @household_charcoal_count), @record_timestamp
        union
            SELECT @household , @household_electric_count_constant , (@household_electric_count_weight * @household_electric_count), @record_timestamp
        union
            SELECT @household , @household_gas_count_constant , (@household_gas_count_weight * @household_gas_count), @record_timestamp
        union
            SELECT @household , @household_tv_count_constant , (@household_tv_count_weight * @household_tv_count), @record_timestamp
        union
            SELECT @household , @household_computer_count_constant , (@household_computer_count_weight * @household_computer_count), @record_timestamp
        union
            SELECT @household , @household_satellitedish_count_constant , (@household_satellitedish_count_weight * @household_satellitedish_count), @record_timestamp
        union
            SELECT @household , @household_generator_count_constant , (@household_generator_count_weight * @household_generator_count), @record_timestamp
        union
            SELECT @household , @household_car_count_constant , (@household_car_count_weight * @household_car_count), @record_timestamp
        union
            SELECT @household , @household_fishingboat_count_constant , (@household_fishingboat_count_weight * @household_fishingboat_count), @record_timestamp
        union
            SELECT @household , @household_durablesA_count_constant , (@household_durablesA_count_weight * @household_durablesA_count), @record_timestamp
        union
            SELECT @household , @household_vehicle_count_constant , (@household_vehicle_count_weight * @household_vehicle_count), @record_timestamp
        union
            SELECT @household , @household_owns_major_durable_constant , (@household_owns_major_durable_weight * @household_owns_major_durable), @record_timestamp
        union
            SELECT @household , @household_major_durable_count_constant , (@household_major_durable_count_weight * @household_major_durable_count), @record_timestamp
        union
            SELECT @household , @household_own_livestock_constant , (@household_own_livestock_weight * @household_own_livestock), @record_timestamp
        union
            SELECT @household , @household_sheep_goat_count_constant , (@household_sheep_goat_count_weight * @household_sheep_goat_count), @record_timestamp
        union
            SELECT @household , @household_owns_20plus_chicken_constant , (@household_owns_20plus_chicken_weight * @household_owns_20plus_chicken), @record_timestamp
        union
            SELECT @household , @household_owns_30plus_sheep_constant , (@household_owns_30plus_sheep_weight * @household_owns_30plus_sheep), @record_timestamp
        union
            SELECT @household , @household_owns_5plus_cattle_constant , (@household_owns_5plus_cattle_weight * @household_owns_5plus_cattle), @record_timestamp
        union
            SELECT @household , @household_owns_4plus_camels_horses_constant , (@household_owns_4plus_camels_horses_weight * @household_owns_4plus_camels_horses), @record_timestamp
        union
            SELECT @household , @household_owns_2plus_donkeys_constant , (@household_owns_2plus_donkeys_weight * @household_owns_2plus_donkeys), @record_timestamp
        union
            SELECT @household , @household_livestock_count_constant , (@household_livestock_count_weight * @household_livestock_count), @record_timestamp
        union
            SELECT @household , @household_land_access_constant , (@household_land_access_weight * @household_land_access), @record_timestamp
        union
            SELECT @household , @household_resides_separate_apartment_constant , (@household_resides_separate_apartment_weight * @household_resides_separate_apartment), @record_timestamp
        union
            SELECT @household , @household_resides_stickhouse_constant , (@household_resides_stickhouse_weight * @household_resides_stickhouse), @record_timestamp
        union
            SELECT @household , @household_resides_tent_constant , (@household_resides_tent_weight * @household_resides_tent), @record_timestamp
        union
            SELECT @household , @household_resides_separate_house_constant , (@household_resides_separate_house_weight * @household_resides_separate_house), @record_timestamp
        union
            SELECT @household , @household_resides_jingaad_house_constant , (@household_resides_jingaad_house_weight * @household_resides_jingaad_house), @record_timestamp
        union
            SELECT @household , @household_owns_dwelling_constant , (@household_owns_dwelling_weight * @household_owns_dwelling), @record_timestamp
        union
            SELECT @household , @lighting_grid_constant , (@lighting_grid_weight * @lighting_grid), @record_timestamp
        union
            SELECT @household , @lighting_solar_gas_constant , (@lighting_solar_gas_weight * @lighting_solar_gas), @record_timestamp
        union
            SELECT @household , @lighting_none_constant , (@lighting_none_weight * @lighting_none), @record_timestamp
        union
            SELECT @household , @lighting_multiple_constant , (@lighting_multiple_weight * @lighting_multiple), @record_timestamp
        union
            SELECT @household , @water_piped_home_constant , (@water_piped_home_weight * @water_piped_home), @record_timestamp
        union
            SELECT @household , @water_piped_compound_constant , (@water_piped_compound_weight * @water_piped_compound), @record_timestamp
        union
            SELECT @household , @water_public_tap_constant , (@water_public_tap_weight * @water_public_tap), @record_timestamp
        union
            SELECT @household , @water_tubewell_constant , (@water_tubewell_weight * @water_tubewell), @record_timestamp
        union
            SELECT @household , @water_protected_dugwell_constant , (@water_protected_dugwell_weight * @water_protected_dugwell), @record_timestamp
        union
            SELECT @household , @water_unprotected_dugwell_constant , (@water_unprotected_dugwell_weight * @water_unprotected_dugwell), @record_timestamp
        union
            SELECT @household , @water_protected_spring_constant , (@water_protected_spring_weight * @water_protected_spring), @record_timestamp
        union
            SELECT @household , @water_catchment_constant , (@water_catchment_weight * @water_catchment), @record_timestamp
        union
            SELECT @household , @water_rain_constant , (@water_rain_weight * @water_rain), @record_timestamp
        union
            SELECT @household , @water_bottled_constant , (@water_bottled_weight * @water_bottled), @record_timestamp
        union
            SELECT @household , @water_donkey_cart_constant , (@water_donkey_cart_weight * @water_donkey_cart), @record_timestamp
        union
            SELECT @household , @water_tanker_truck_constant , (@water_tanker_truck_weight * @water_tanker_truck), @record_timestamp
        union
            SELECT @household , @water_on_surface_constant , (@water_on_surface_weight * @water_on_surface), @record_timestamp
        union
            SELECT @household , @water_other_constant , (@water_other_weight * @water_other), @record_timestamp
        union
            SELECT @household , @no_toilet_facility_constant , (@no_toilet_facility_weight * @no_toilet_facility), @record_timestamp
        union
            SELECT @household , @toilet_flushes_constant , (@toilet_flushes_weight * @toilet_flushes), @record_timestamp
        union
            SELECT @household , @toilet_noflush_constant , (@toilet_noflush_weight * @toilet_noflush), @record_timestamp
        union
            SELECT @household , @toilet_pit_constant , (@toilet_pit_weight * @toilet_pit), @record_timestamp
        union
            SELECT @household , @toilet_shared_constant , (@toilet_shared_weight * @toilet_shared), @record_timestamp
        union
            SELECT @household , @toilet_other_constant , (@toilet_other_weight * @toilet_other), @record_timestamp
        union
            SELECT @household , @toilet_shared_4plus_households_constant , (@toilet_shared_4plus_households_weight * @toilet_shared_4plus_households), @record_timestamp
        union
            SELECT @household , @roof_metal_constant , (@roof_metal_weight * @roof_metal), @record_timestamp
        union
            SELECT @household , @roof_tile_constant , (@roof_tile_weight * @roof_tile), @record_timestamp
        union
            SELECT @household , @roof_haraar_constant , (@roof_haraar_weight * @roof_haraar), @record_timestamp
        union
            SELECT @household , @roof_raar_constant , (@roof_raar_weight * @roof_raar), @record_timestamp
        union
            SELECT @household , @roof_wood_constant , (@roof_wood_weight * @roof_wood), @record_timestamp
        union
            SELECT @household , @roof_plastic_constant , (@roof_plastic_weight * @roof_plastic), @record_timestamp
        union
            SELECT @household , @roof_concrete_constant , (@roof_concrete_weight * @roof_concrete), @record_timestamp
        union
            SELECT @household , @roof_other_constant , (@roof_other_weight * @roof_other), @record_timestamp
        union
            SELECT @household , @floor_ceramic_constant , (@floor_ceramic_weight * @floor_ceramic), @record_timestamp
        union
            SELECT @household , @floor_mud_constant , (@floor_mud_weight * @floor_mud), @record_timestamp
        union
            SELECT @household , @floor_wood_constant , (@floor_wood_weight * @floor_wood), @record_timestamp
        union
            SELECT @household , @floor_cement_constant , (@floor_cement_weight * @floor_cement), @record_timestamp
        union
            SELECT @household , @floor_other_constant , (@floor_other_weight * @floor_other), @record_timestamp
        union
            SELECT @household , @health_facility_time_constant , (@health_facility_time_weight * @health_facility_time), @record_timestamp
        union
            SELECT @household , @pmt_actual_constant, @pmt_actual_weight, @record_timestamp
        union
            SELECT @household , @household_region_constant, @household_region_weight, @record_timestamp;

        RETURN
        SELECT cast(sum(score) as DECIMAL) as totalscore
        from HWSScores
        WHERE HouseholdId=@household;
    --RETURN ref;  
    END
END
GO
USE [master]
GO
ALTER DATABASE [USRMISV2] SET  READ_WRITE 
GO
