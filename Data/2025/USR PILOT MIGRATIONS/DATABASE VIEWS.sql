USE [USRMISTEST]
GO
/****** Object:  View [dbo].[GEOVIEW]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[GEOVIEW]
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
/****** Object:  View [dbo].[ThirdPartyRegistrationEstimatesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.ThirdPartyRegistrationEstimatesView source

CREATE   OR ALTER   VIEW [dbo].[ThirdPartyRegistrationEstimatesView]
AS

        SELECT
                T3.Name AS RegistrationPlan,
                T2.Name AS EnumerationArea,
                T4.State,
                T4.Region,
                T4.District,
                COALESCE(T2.EstimatedPopulation, 0) AS EstimatedHouseholds,
                COUNT(CASE WHEN T8.Id IS NOT NULL THEN 1 END) AS RegisteredHouseholds,
                COUNT(CASE WHEN T8.Id IS NULL THEN 1 END) AS PendingRegistration,
                COUNT(t1.HouseholdId) AS TotalSampleHouseholds

        FROM
                ThirdPartySampleDetails T1
                INNER JOIN ThirdPartySampleHeaders T9 ON T1.HeaderId = T9.Id
                LEFT JOIN ThirdPartyHouseholds T8 ON T1.Id = T8.ThirdPartySampleDetailId
                INNER JOIN EnumerationAreas T2 ON T9.EnumerationAreaId = T2.Id
                INNER JOIN RegistrationPlanDistricts T10 ON T2.RegistrationPlanDistrictId = T10.Id
                INNER JOIN RegistrationPlanStates T11 ON T10.RegistrationPlanStateId = T11.Id
                INNER JOIN RegistrationPlans T3 ON T11.RegistrationPlanId = T3.Id
                INNER JOIN GEOVIEW T4 ON T8.DistrictId = T4.DistrictId
        GROUP BY
    T3.Name, 
    T2.Name, 
    T4.State, 
    T4.Region, 
    T4.District, 
    T2.EstimatedPopulation;
GO
/****** Object:  View [dbo].[SystemCodeDetailView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[SystemCodeDetailView]
AS
        SELECT t1.Id,
                t1.Code,
                t1.[Description],
                t2.Code AS ParentCode, t1.OrderNo
        FROM SystemCodeDetails t1
                JOIN SystemCodes t2 ON t2.id = t1.SystemCodeId
GO
/****** Object:  View [dbo].[GeoViewCommunity]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.geo_view_community source

CREATE   OR ALTER   VIEW  [dbo].[GeoViewCommunity]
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
/****** Object:  View [dbo].[ThirdPartyHouseholdsProfileByGeolocationView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[ThirdPartyHouseholdsProfileByGeolocationView]
AS
        SELECT
                T2.State,
                T2.Region,
                T2.District,
                T2.Community,
                COUNT(DISTINCT T1.Id) AS RegisteredHouseholds,
                COUNT(T3.Id) AS HouseholdMembers,
                SUM(CASE WHEN T4.Code = 'Male' THEN 1 ELSE 0 END) AS MaleCount,
                SUM(CASE WHEN T4.Code = 'Female' THEN 1 ELSE 0 END) AS FemaleCount
        FROM
                ThirdPartyHouseholds T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId = T2.CommunityId
                INNER JOIN ThirdPartyHouseholdMembers T3 ON T1.Id = T3.HouseholdId
                INNER JOIN SystemCodeDetailView T4 ON T3.SexId = T4.Id
        GROUP BY 
    T2.State, 
    T2.Region, 
    T2.District, 
    T2.Community;
GO
/****** Object:  View [dbo].[EnrolledBeneficiaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[EnrolledBeneficiaryView]
AS
        SELECT T2.Srn, T1.FirstName, T1.LastName, T1.MiddleName, T1.FourthName, T1.BenePhoneNumber, T1.EnrolmentDate,
                T1.BeneficiaryNo, T1.DateofBirth, T3.Description as EnrolmentStatus, T4.District, T5.Code AS Gender
, T6.Description AS Programme, T7.Code AS Status, T1.RegistrationDate, t1.GeographicalLocation, T2.CommunityId
        FROM HouseholdEnrolments T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                INNER JOIN SystemCodeDetailView T3 ON T1.EnrolmentStatusId = T3.Id
                INNER JOIN GEOVIEW T4 ON T1.DistrictId = T4.DistrictId
                INNER JOIN SystemCodeDetailView T5 ON T1.GenderId = T5.Id
                INNER JOIN SystemCodeDetailView T7 ON T1.EnrolmentStatusId = T7.Id
                INNER JOIN SystemCodeDetailView  T6 ON T6.Id = T1.ProgrammeId
        WHERE T7.Code = 'Enrolled' 
GO
/****** Object:  View [dbo].[HouseholdIncomeView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdIncomeView]
AS
        SELECT t1.Householdid, STRING_AGG(t2.description, ',') AS IncomeSources
        FROM HouseholdIncomes t1
                JOIN SystemCodeDetails t2 ON t2.Id = t1.IncomeTypeId
        GROUP BY t1.HouseholdId;
GO
/****** Object:  View [dbo].[HouseholdAssetView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdAssetView]
AS
        SELECT t1.AssetId,
                t1.HouseholdId,
                t2.Description,
                t1.AssetNumber
        FROM HouseholdAssets t1
                JOIN SystemCodeDetails t2 ON t2.Id = t1.AssetId;
GO
/****** Object:  View [dbo].[HouseholdServicesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.household_services_view source

CREATE   OR ALTER   VIEW [dbo].[HouseholdServicesView]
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
/****** Object:  View [dbo].[HouseholdMonthsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdMonthsView]
AS
        SELECT
                T1.HouseholdId,
                STRING_AGG(T2.[Description], ',') AS MovementMonths
        FROM HouseholdMonthsAway T1
                JOIN SystemCodeDetails T2 ON T2.Id = T1.MonthId
        GROUP BY T1.HouseholdId,T2.[Description]
GO
/****** Object:  View [dbo].[HouseholdDataView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  View [dbo].[HouseholdDataView]    Script Date: 4/29/2025 9:55:20 AM ******/
CREATE   OR ALTER   VIEW [dbo].[HouseholdDataView]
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
                t6.Description AS ApplicantRelationship,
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
                INNER JOIN SystemCodeDetails t6 ON t1.ApplicantRelationshipId = t6.Id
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
/****** Object:  View [dbo].[ExitedBeneficiaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ExitedBeneficiaryView]
AS
        SELECT T2.Srn, T1.FirstName, T1.LastName, T1.MiddleName, T1.FourthName, T1.BenePhoneNumber, T1.EnrolmentDate,
                T1.BeneficiaryNo, T1.DateofBirth, T3.Description as EnrolmentStatus, T4.District, T5.Code AS Gender
, T6.Description AS Programme, T7.Code AS Status, T1.RegistrationDate, t1.GeographicalLocation
        FROM HouseholdEnrolments T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                INNER JOIN SystemCodeDetailView T3 ON T1.EnrolmentStatusId = T3.Id
                INNER JOIN GEOVIEW T4 ON T1.DistrictId = T4.DistrictId
                INNER JOIN SystemCodeDetailView T5 ON T1.GenderId = T5.Id
                INNER JOIN SystemCodeDetailView T7 ON T1.EnrolmentStatusId = T7.Id
                INNER JOIN SystemCodeDetailView  T6 ON T6.Id = T1.ProgrammeId
        WHERE T7.Code = 'Exited' 
GO
/****** Object:  View [dbo].[DataRequestSharedHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[DataRequestSharedHouseholdsView]
AS

        SELECT DISTINCT T1.DataRequestId, T1.HouseholdId, t3.Srn, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.IdentityNumber, T3.WelfareScore,
                T4.[state], T4.District, T4.Community, T5.Code AS IdentityType, T3.PhoneNumber, T6.PartnerName
        FROM DataRequestHouseholds t1
                INNER JOIN DataRequests T2 ON T1.DataRequestId = T2.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetails T5 ON T3.IdentityTypeId = T5.Id
                INNER JOIN Partners T6 ON T2.PartnerId = T6.Id


GO
/****** Object:  View [dbo].[HouseholdExitsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdExitsView]
AS
        SELECT T1.Id, T1.HouseholdId, T9.Srn, T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName,
                T1.BenePhoneNumber, T1.BeneficiaryNo, T1.GeographicalLocation, T1.RegistrationDate,
                T3.[Description] AS ProgrammeName, T2.[Description] AS ExitReason, T1.EnrolmentDate,
                T1.DateofBirth, T1.CreatedOn, CONCAT(T1.FirstName,' ',T1.MiddleName,' ',T1.LastName) AS CreatedBy,
                T5.[Description] AS Gender, T6.Code AS Status
                 FROM HouseholdEnrolments T1
                INNER JOIN Households T9 ON T1.HouseholdId = T9.Id
                LEFT JOIN SystemCodeDetailView T2 ON T1.ExitReasonId = T2.Id
                INNER JOIN SystemCodeDetailView T3 ON T1.ProgrammeId = T3.Id
                LEFT JOIN SystemCodeDetailView T5 ON T1.GenderId = T5.Id
                LEFT JOIN SystemCodeDetailView T6 ON T1.EnrolmentStatusId = T6.Id
                LEFT JOIN SystemCodeDetailView T7 ON T1.IsHouseholdHead = T7.Id
                LEFT JOIN SystemCodeDetailView T8 ON T1.IsPersonwDisability = T8.Id
        WHERE T6.Code= 'Exited'
GO
/****** Object:  View [dbo].[HouseholdsPendingSharingView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[HouseholdsPendingSharingView]
AS

        SELECT DISTINCT T1.Id AS HouseholdId, t1.Srn, t1.FirstName, t1.MiddleName, t1.LastName, t1.OtherNames, t1.IdentityNumber, t1.WelfareScore,
                T4.State, T4.District, T4.Community, T5.Code AS IdentityType, t1.PhoneNumber
        FROM Households t1
                LEFT JOIN DataRequestHouseholds T2 ON t1.Id = T2.HouseholdId
                INNER JOIN GeoViewCommunity T4 ON T1.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetails T5 ON t1.IdentityTypeId = T5.Id
        WHERE T2.Id IS NULL

GO
/****** Object:  View [dbo].[HouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdsView]
AS
        SELECT t1.Id AS HouseholdId,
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
                T11.[Description] AS Status,
                T1.ApprovedOn AS ApprovalDate,
                t13.FirstName AS EnumeratorFirstName,
                t13.MiddleName AS EnumeratorSecondName,
                t13.LastName AS EnumeratorThirdname,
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
                INNER JOIN SystemCodeDetails T8 ON T8.id = t1.IdentityTypeId
                INNER JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.id
                INNER JOIN SystemCodeDetails T10 ON T10.id = T1.SurveyConsentedId
                INNER JOIN SystemCodeDetails T11 ON T11.id = T1.StatusId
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
/****** Object:  View [dbo].[EnumeratorShadowingCheckListView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[EnumeratorShadowingCheckListView] AS 
SELECT 
    T1.Id,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.IdNumber,
    T1.UserName,
    T1.PhoneNumber,
    T1.Email,
    T1.PartnerId,
    T6.Code AS PartnerType,
    COUNT(T3.Id) AS TotalShadowing
FROM Enumerators T1
INNER JOIN SystemCodeDetailView T2  ON T1.UserTypeId = T2.Id
LEFT JOIN EnumeratorShadowingCheckLists T3  ON T1.Id = T3.EnumeratorId
LEFT JOIN Partners T5 ON T1.PartnerId = T5.Id
LEFT JOIN SystemCodeDetailView T6 ON T5.PartnerTypeId = T6.Id
WHERE   T2.Code = 'Enumerators' AND T2.ParentCode = 'USERTYPES'
GROUP BY 
    T1.Id,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.IdNumber,
    T1.UserName,
    T1.PhoneNumber,
    T1.Email,
    T1.PartnerId,
	T6.Code
GO
/****** Object:  View [dbo].[SharedHouseholdsPendingFeedBackView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[SharedHouseholdsPendingFeedBackView]
AS

        SELECT DISTINCT T1.DataRequestId, T1.HouseholdId, t3.Srn, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.IdentityNumber, T3.WelfareScore,
                T4.[state], T4.District, T4.Community, T5.Code AS IdentityType, T3.PhoneNumber, T6.PartnerName
        FROM DataRequestHouseholds t1
                INNER JOIN DataRequests T2 ON T1.DataRequestId = T2.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetails T5 ON T3.IdentityTypeId = T5.Id
                INNER JOIN Partners T6 ON T2.PartnerId = T6.Id
                LEFT JOIN HouseholdEnrolments T7 ON T1.HouseholdId = T7.HouseholdId
        WHERE T7.Id IS NULL 

GO
/****** Object:  View [dbo].[SharedHouseholdsWithFeedBackView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[SharedHouseholdsWithFeedBackView]
AS

        SELECT DISTINCT T1.DataRequestId, T1.HouseholdId, t3.Srn, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.IdentityNumber, T3.WelfareScore,
                T4.[state], T4.District, T4.Community, T5.Code AS IdentityType, T3.PhoneNumber, T6.PartnerName
        FROM DataRequestHouseholds t1
                INNER JOIN DataRequests T2 ON T1.DataRequestId = T2.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetails T5 ON T3.IdentityTypeId = T5.Id
                INNER JOIN Partners T6 ON T2.PartnerId = T6.Id
                INNER JOIN HouseholdEnrolments T7 ON T1.HouseholdId = T7.HouseholdId

GO
/****** Object:  View [dbo].[BeneficiaryAnalysisView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[BeneficiaryAnalysisView]
AS

        SELECT T2.Name AS ProgrammeName, t4.state, t4.Region, t4.District, Count(t1.Id) as TotalBeneficiaries, Count(distinct t5.HouseholdId) as TotalDataRequests
        FROM HouseholdEnrolments t1
                INNER JOIN PartnerProgrammes  t2 on t1.ProgrammeId = t2.Id
                INNER JOIN Households t3 ON t1.HouseholdId = t3.Id
                LEFT JOIN DataRequestHouseholds t5 ON t3.Id = t5.HouseholdId
                INNER JOIN GEOVIEW T4 ON T3.DistrictId = T4.DistrictId
        GROUP BY T2.Name,t4.state,t4.Region,t4.District
GO
/****** Object:  View [dbo].[SupervisorMobileHouseholdsStatisticView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[SupervisorMobileHouseholdsStatisticView]
AS
        select t3.Id AS SupervisorId , count(t1.Id) AS TotalHouseholds, t2.Code AS StatusCode, t2.[Description] AS StatusDescription
        from Households t1
                INNER JOIN SystemCodeDetailView t2 on t1.StatusId = t2.Id
                INNER JOIN Enumerators t3 on t1.SupervisorId = t3.Id
        WHERE t2.Code <>'USRH'
        GROUP By t3.Id,t2.Code,t2.[Description]
GO
/****** Object:  View [dbo].[HouseholdMemberAgriculturalActivityView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdMemberAgriculturalActivityView]
AS
        SELECT
                T1.HouseholdMemberId,
                STRING_AGG(T2.[Description], ',') AS AgriculturalActivity
        FROM MemberAgricultureActivities T1
                JOIN SystemCodeDetails T2 ON T2.Id = T1.AgricultureActivityId
        GROUP BY T1.HouseholdMemberId,T2.[Description]
GO
/****** Object:  View [dbo].[HouseholdMembersDataView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




CREATE   OR ALTER   VIEW [dbo].[HouseholdMembersDataView]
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
                LEFT JOIN SystemCodeDetailView t30 ON t30.id = t1.IdentityTypeId
                LEFT JOIN HouseholdMemberAgriculturalActivityView t29 ON t29.HouseholdMemberId = t1.Id;

GO
/****** Object:  View [dbo].[EnumeratorMobileHouseholdsStatisticView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[EnumeratorMobileHouseholdsStatisticView]
AS
        select t3.Id AS EnumeratorId , count(t1.Id) AS TotalHouseholds, t2.Code AS StatusCode, t2.[Description] AS StatusDescription
        from Households t1
                INNER JOIN SystemCodeDetailView t2 on t1.StatusId = t2.Id
                INNER JOIN Enumerators t3 on t1.EnumeratorId = t3.Id
        WHERE t2.Code <>'USRH'
        GROUP By t3.Id,t2.Code,t2.[Description]
GO
/****** Object:  View [dbo].[NationalStatsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[NationalStatsView]
AS
       SELECT
    COUNT(*) AS Registered,
    t4.State AS StateName,
    t4.StateId, 
    SUM(t3.EstimatedPopulation) AS EstimatedPopulation,
    T6.RegistrationPlanId,
    T7.Name AS RegistrationPlanName,
    CAST(COUNT(*) * 100.0 / NULLIF(SUM(t3.EstimatedPopulation), 0) AS DECIMAL(5,2)) AS RegisteredPercent
FROM Households t1
INNER JOIN EnumerationAreas t3  ON t1.EnumerationAreaId = t3.Id
INNER JOIN GeoViewCommunity t4  ON t1.CommunityId = t4.CommunityId  
INNER JOIN RegistrationPlanStates T6 ON t4.StateId = T6.StateId
INNER JOIN RegistrationPlans T7 ON T6.RegistrationPlanId = T7.Id
WHERE t1.TypeId = 1
GROUP BY 
    t4.State,
    t4.StateId,
    T7.Name,
    T6.RegistrationPlanId;


GO
/****** Object:  View [dbo].[RegistrationPeriodCentresView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[RegistrationPeriodCentresView]
AS
        SELECT distinct t1.code,
                t1.Name,
                t2.Id AS PeriodId,
                concat(t3.FirstName, ' ', t3.MiddleName, ' ', t3.LastName) AS Supervisor,
                g.State,
                g.Region,
                g.District,
                t1.Id AS CentreId,
                g.StateId,
                g.RegionId,
                g.DistrictId,
                g.CommunityId,
                g.Community,
                t2.startdate, t2.EndDate,
                t1.IsActive
        FROM RegistrationCentres t1
                INNER JOIN GeoViewCommunity g ON g.CommunityId = t1.CommunityId
                LEFT JOIN RegistrationPeriodCentres t2 ON t2.CentreId = t1.id
                LEFT JOIN SystemCodeDetails t6 ON t2.StatusId = t6.Id
                LEFT JOIN enumerators t3 ON   t1.SupervisorId =T3.Id
        WHERE t1.IsActive = 1 AND (t6.Code= 'Closed' OR t6.Code IS NULL) AND t3.Id IS NOT NULL;
GO
/****** Object:  View [dbo].[ThirdPartySampleDetailHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.ThirdPartySampleDetailHouseholdsView source

CREATE   OR ALTER   VIEW [dbo].[ThirdPartySampleDetailHouseholdsView]
AS
        SELECT T1.HeaderId, T3.EnumerationAreaId, T7.Name AS EnumerationAreaName, T3.Id AS HouseholdId, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.Srn, T3.Address, T3.GpsLongitude,
                T3.GpsLatitude, T3.GpsAltitude, T4.StateId, T4.StateCode, T4.[state], T4.DistrictId, T4.DistrictCode, T4.District, T4.RegionId, T4.RegionCode, T4.Region, T4.Community, T4.CommunityId,
                T3.IdentityNumber, T3.PhoneNumber, T3.WelfareScore, T6.Code AS Status
        FROM ThirdPartySampleDetails T1
                INNER JOIN ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetailView T6 ON T1.StatusId = T6.Id
				INNER JOIN EnumerationAreas T7 ON T3.EnumerationAreaId = T7.Id;
GO
/****** Object:  View [dbo].[GeneratedThirdPartySamplesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[GeneratedThirdPartySamplesView]
AS
        WITH
                SampleCounts
                AS
                (
                        SELECT HeaderId, COUNT(DISTINCT HouseholdId) AS SampleHouseholds
                        FROM ThirdPartySampleDetails
                        GROUP BY HeaderId
                )
        SELECT
                T1.DistrictId,
                T1.HeaderId,
                T5.Id AS PartnerId,
                T5.PartnerName,
                T2.GeneratedOn,
                T2.Percentage,
                T4.State,
                T4.Region,
                T4.District,
                SC.SampleHouseholds,
                CONCAT(T6.FirstName, ' ', T6.LastName, ' ', COALESCE(T6.MiddleName, '')) AS GeneratedBy,
                T7.Description AS Status
        FROM
                ThirdPartySampleLocations T1
                INNER JOIN ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
                INNER JOIN Partners T5 ON T2.PartnerId = T5.Id
                INNER JOIN GeoView T4 ON T1.DistrictId = T4.DistrictId
                INNER JOIN AspNetUsers T6 ON T2.GeneratedById = T6.Id
                INNER JOIN SystemCodeDetailView T7 ON T2.StatusId = T7.Id
                LEFT JOIN SampleCounts SC ON T2.Id = SC.HeaderId
        GROUP BY 
    T1.DistrictId,
    T1.HeaderId,   
    SC.SampleHouseholds,
    T5.Id,
    T5.PartnerName,
    T2.GeneratedOn,
    T2.Percentage,
    T4.State,
    T4.Region,
    T4.District,
    T6.FirstName, 
    T6.LastName, 
    T6.MiddleName,
    T7.Description
GO
/****** Object:  View [dbo].[AssignedThirdPartyEnumeratorHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[AssignedThirdPartyEnumeratorHouseholdsView]
AS
        SELECT T3.Id,T1.Id AS ThirdPartySampleDetailId, T1.HeaderId, T5.Id AS PartnerId, T3.Id AS HouseholdId, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.Srn, T3.Address, T3.GpsLongitude,
                T3.GpsLatitude, T3.GpsAltitude, T4.StateId, T4.StateCode, T4.[state], T4.DistrictId, T4.DistrictCode, T4.District, T4.RegionId, T4.RegionCode, T4.Region, T4.Community, T4.CommunityId,
                T3.IdentityNumber, T3.PhoneNumber, T3.WelfareScore,t3.EnumerationAreaId,t1.EnumerationTeamMemberId
        FROM  ThirdPartySampleDetails T1 
                INNER JOIN ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                LEFT JOIN  ThirdPartyHouseholds t5 on t1.Id = T5.ThirdPartySampleDetailId
                WHERE t5.Id IS NULL

GO
/****** Object:  View [dbo].[UnAssignedThirdPartyEnumeratorHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[UnAssignedThirdPartyEnumeratorHouseholdsView]
AS
        SELECT T1.Id, T1.HeaderId, T5.Id AS PartnerId, T5.PartnerName, T3.Id AS HouseholdId, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.Srn, T3.Address, T3.GpsLongitude,
                T3.GpsLatitude, T3.GpsAltitude, T4.StateId, T4.StateCode, T4.[state], T4.DistrictId, T4.DistrictCode, T4.District, T4.RegionId, T4.RegionCode, T4.Region, T4.Community, T4.CommunityId,
                T3.IdentityNumber, T3.PhoneNumber, T3.WelfareScore,
                T6.Code AS Status
        FROM ThirdPartySampleDetails T1
                INNER JOIN ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
                INNER JOIN Partners T5 ON T2.PartnerId = T5.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetailView T6 ON T1.StatusId = T6.Id
                LEFT JOIN AssignedEnumeratorHouseholds T7 ON T1.Id = T7.ThirdPartySampleDetailId
        WHERE T7.Id IS NULL

GO
/****** Object:  View [dbo].[RegisteredThirdPartyEnumeratorHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[RegisteredThirdPartyEnumeratorHouseholdsView]
AS
        SELECT T7.Id, T1.HeaderId, T5.Id AS PartnerId, T5.PartnerName, T3.Id AS HouseholdId, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.Srn, T3.Address, T3.GpsLongitude,
                T3.GpsLatitude, T3.GpsAltitude, T4.StateId, T4.StateCode, T4.[state], T4.DistrictId, T4.DistrictCode, T4.District, T4.RegionId, T4.RegionCode, T4.Region, T4.Community, T4.CommunityId,
                T3.IdentityNumber, T3.PhoneNumber/*,T3.MotherFirstName,T3.MotherMiddleName,T3.MotherLastName,T3.MotherOtherNames*/, T3.WelfareScore,
                T6.Code AS Status, CONCAT(T8.FirstName,' ',T8.MiddleName,' ',T8.LastName) AS EnumeratorName, T8.Id AS EnumeratorId
        FROM AssignedEnumeratorHouseholds T7
                INNER JOIN ThirdPartySampleDetails T1 ON T7.ThirdPartySampleDetailId=T1.Id
                INNER JOIN ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
                INNER JOIN Enumerators T8 ON T7.EnumeratorId = T8.Id
                INNER JOIN Partners T5 ON T2.PartnerId = T5.Id
                INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetailView T6 ON T7.StatusId = T6.Id
                LEFT JOIN ThirdPartyHouseholds T9 ON T7.ThirdPartySampleDetailId = T9.ThirdPartySampleDetailId
        WHERE T9.Id IS NOT NULL
GO
/****** Object:  View [dbo].[DeclinedRegistrationsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[DeclinedRegistrationsView]
AS
SELECT 
    T4.Name AS EnumerationArea,
    T1.EnumerationAreaId,
    T1.StatusId,
    COUNT(DISTINCT T5.Id) AS RegisteredHouseholds,
    COUNT(DISTINCT T6.Id) AS DeclinedHouseholds,
    T4.EstimatedPopulation,
    COUNT(T7.Id) AS RegisteredPopulation,
    ROUND(CAST(COUNT(T7.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT T5.Id), 0), 2) AS AverageHouseholdSize,
    ROUND(CAST(COUNT(DISTINCT T6.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT T5.Id) + COUNT(DISTINCT T6.Id), 0), 2) AS DeclinedRate,
    ROUND(CAST(COUNT(DISTINCT T5.Id) AS FLOAT) / NULLIF(T4.EstimatedPopulation, 0), 2) AS HouseholdCoverageRate
FROM EnumerationAreaCommunities T1 
INNER JOIN ClusterCommunities T2 ON T1.ClusterCommunityId = T2.Id
INNER JOIN GeoViewCommunity T3 ON T2.CommunityId = T3.CommunityId
INNER JOIN EnumerationAreas T4 ON T1.EnumerationAreaId = T4.Id
LEFT JOIN Households T5 ON T3.CommunityId = T5.CommunityId
LEFT JOIN DeclinedRegistrations T6 ON T3.CommunityId = T6.CommunityId
LEFT JOIN HouseholdMembers T7 ON T5.Id = T7.HouseholdId

GROUP BY 
    T4.Name, 
    T1.EnumerationAreaId, 
    T1.StatusId, 
    T4.EstimatedPopulation;
GO
/****** Object:  View [dbo].[ThirdPartyDeclinedRegistrationsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyDeclinedRegistrationsView]
AS
SELECT 
    ea.Name AS EnumerationArea,
    eac.EnumerationAreaId,
    tsh.Id AS ThirdPartySampleHeaderId,
    eac.StatusId,
    COUNT(DISTINCT tph.Id) AS RegisteredHouseholds,
    COUNT(DISTINCT tpd.Id) AS DeclinedHouseholds,
    COUNT(DISTINCT tsd.Id) AS EstimatedPopulation,
    COUNT(tphm.Id) AS RegisteredPopulation,
    ROUND(CAST(COUNT(tphm.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT tph.Id), 0), 2) AS AverageHouseholdSize,
    ROUND(CAST(COUNT(DISTINCT tpd.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT tph.Id) + COUNT(DISTINCT tpd.Id), 0), 2) AS DeclinedRate,
    ROUND(CAST(COUNT(DISTINCT tph.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT tsd.Id), 0), 2) AS HouseholdCoverageRate
FROM EnumerationAreaCommunities eac
INNER JOIN ClusterCommunities cc ON eac.ClusterCommunityId = cc.Id
INNER JOIN GeoViewCommunity gvc ON cc.CommunityId = gvc.CommunityId
INNER JOIN EnumerationAreas ea ON eac.EnumerationAreaId = ea.Id
LEFT JOIN ThirdPartyHouseholds tph ON gvc.CommunityId = tph.CommunityId
LEFT JOIN ThirdPartyDeclinedRegistrations tpd ON gvc.CommunityId = tpd.CommunityId
LEFT JOIN ThirdPartyHouseholdMembers tphm ON tph.Id = tphm.HouseholdId
LEFT JOIN ThirdPartySampleDetails tsd ON tph.ThirdPartySampleDetailId = tsd.Id
LEFT JOIN ThirdPartySampleHeaders tsh ON tsd.HeaderId = tsh.Id
GROUP BY 
    ea.Name,
    eac.EnumerationAreaId,
    tsh.Id,
    eac.StatusId
GO
/****** Object:  View [dbo].[TrackingNumbersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[TrackingNumbersView]
AS
SELECT t1.Id RecordId, T1.TrackingHeaderId AS Id,TrackingNo,T3.state AS State, T3.Region,T3.District FROM RegistrationTrackingDetails T1
INNER JOIN RegistrationTrackingHeaders T2 ON T1.TrackingHeaderId = T2.Id
INNER JOIN GeoView T3 ON T2.DistrictId = T3.DistrictId
GO
/****** Object:  View [dbo].[QAEnumeratorShadowingCheckListView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[QAEnumeratorShadowingCheckListView] AS 
SELECT 
    T1.Id,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.IdNumber,
    T1.UserName,
    T1.PhoneNumber,
    T1.Email,
    T1.PartnerId,
    COUNT(DISTINCT T3.Id) AS TotalShadowing,
    COUNT(DISTINCT T4.Id) AS TotalHouseholds
FROM Enumerators T1
INNER JOIN SystemCodeDetailView T2 
    ON T1.UserTypeId = T2.Id
LEFT JOIN EnumeratorShadowingCheckLists T3 
    ON T1.Id = T3.EnumeratorId
LEFT JOIN Households T4 
    ON T1.Id = T4.EnumeratorId
LEFT JOIN Partners P ON T1.PartnerId = P.Id
LEFT JOIN SystemCodeDetailView PStatus ON P.StatusId = PStatus.Id
WHERE  
    T2.Code = 'Enumerators' 
    AND T2.ParentCode = 'USERTYPES'
    AND PStatus.Code = 'QUALITYASSURANCE'
GROUP BY 
    T1.Id,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.IdNumber,
    T1.UserName,
    T1.PhoneNumber,
    T1.Email,
    T1.PartnerId
GO
/****** Object:  View [dbo].[ThirdPartyClustersDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClustersDashboardView] AS
SELECT 
    C.ClusterName,
    C.Id AS ClusterId,
    RPS.RegistrationPlanId,
    EA.QAPartnerId AS PartnerId,
    COUNT(DISTINCT TPSDs.Id) AS TotalSampledHouseholds,
    COUNT(DISTINCT TPHs.Id) AS TotalRegisteredHouseholds,
    ISNULL(CAST(COUNT(DISTINCT TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0), 0.00) AS AverageHouseholdSize,
    ISNULL(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0) AS SurveyDays,
    ISNULL(CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0), 0.00) AS AverageHouseholdsPerDay
FROM Clusters C
INNER JOIN ClusterCommunities CC ON C.Id = CC.ClusterId
LEFT JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
LEFT JOIN EnumerationAreas EA ON EAC.EnumerationAreaId = EA.Id
LEFT JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
LEFT JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
LEFT JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
LEFT JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
LEFT JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
LEFT JOIN SystemCodeDetailView SC ON C.StatusId = SC.Id
WHERE ((SC.Code = 'Active' AND ParentCode = 'ClusterStatus') OR (C.Id IN (26, 25)))
GROUP BY C.Id, C.ClusterName, RPS.RegistrationPlanId, EA.QAPartnerId
GO
/****** Object:  View [dbo].[ThirdPartyClusterStatesDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClusterStatesDashboardView] AS
SELECT 
    GVC.State AS StateName,
    GVC.StateId,
    C.Id AS ClusterId,
    EA.QAPartnerId AS PartnerId,
    RPS.RegistrationPlanId,
    COUNT(DISTINCT TPSDs.Id) AS TotalSampledHouseholds,
    COUNT(DISTINCT TPHs.Id) AS TotalRegisteredHouseholds,
    CAST(CAST(COUNT(DISTINCT TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0) AS FLOAT) AS AverageHouseholdSize,
    DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1 AS SurveyDays,
    CAST(CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0) AS FLOAT) AS AverageHouseholdsPerDay
FROM Clusters C
INNER JOIN ClusterCommunities CC ON C.Id = CC.ClusterId
INNER JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
INNER JOIN EnumerationAreas EA ON EAC.EnumerationAreaId = EA.Id
INNER JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
INNER JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
INNER JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
INNER JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
INNER JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
INNER JOIN SystemCodeDetailView SC ON C.StatusId = SC.Id
WHERE TPHs.SurveyDate IS NOT NULL
GROUP BY GVC.StateId, GVC.State, C.Id, EA.QAPartnerId, RPS.RegistrationPlanId
GO
/****** Object:  View [dbo].[ThirdPartyClustersDistrictsDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClustersDistrictsDashboardView] AS
SELECT 
    GVC.District AS DistrictName,
    GVC.DistrictId,
    GVC.StateId,
    EA.QAPartnerId AS PartnerId,
    RPS.RegistrationPlanId,
    ISNULL(COUNT(DISTINCT TPSDs.Id), 0) AS TotalSampledHouseholds,
    ISNULL(COUNT(DISTINCT TPHs.Id), 0) AS TotalRegisteredHouseholds,
    ISNULL(
        CAST(COUNT(DISTINCT TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0), 
        0
    ) AS AverageHouseholdSize,
    ISNULL(
        DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 
        0
    ) AS SurveyDays,
    ISNULL(
        CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / 
        NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0), 
        0
    ) AS AverageHouseholdsPerDay
FROM Clusters C
INNER JOIN ClusterCommunities CC ON C.Id = CC.ClusterId
LEFT JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
LEFT JOIN EnumerationAreas EA ON EAC.EnumerationAreaId = EA.Id
LEFT JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
LEFT JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
LEFT JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
LEFT JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
LEFT JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
GROUP BY 
    GVC.DistrictId,
    GVC.StateId,
    GVC.District,
    EA.QAPartnerId,
    RPS.RegistrationPlanId
GO
/****** Object:  View [dbo].[ThirdPartyClustersEnumerationAreaDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClustersEnumerationAreaDashboardView] AS
SELECT 
    GVC.Community AS EnumerationAreaName,
    GVC.CommunityId,
    GVC.DistrictId,
    EA.Id AS EnumerationAreaId,
    EA.QAPartnerId AS PartnerId,
    RPS.RegistrationPlanId,
    ISNULL(COUNT(DISTINCT TPSDs.Id), 0) AS TotalSampledHouseholds,
    ISNULL(COUNT(DISTINCT TPHs.Id), 0) AS TotalRegisteredHouseholds,
    ISNULL(CAST(COUNT(TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0), 0) AS AverageHouseholdSize,
    ISNULL(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0) AS SurveyDays,
    ISNULL(CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0), 0) AS AverageHouseholdsPerDay
FROM EnumerationAreas EA
INNER JOIN EnumerationAreaCommunities EAC ON EA.Id = EAC.EnumerationAreaId
INNER JOIN ClusterCommunities CC ON EAC.ClusterCommunityId = CC.Id
INNER JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
LEFT JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
LEFT JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
LEFT JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
LEFT JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
GROUP BY GVC.CommunityId, GVC.DistrictId, EA.Id, GVC.Community, EA.QAPartnerId, RPS.RegistrationPlanId
GO
/****** Object:  View [dbo].[VariabilityCheckSampleLocationsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[VariabilityCheckSampleLocationsView]
AS
        SELECT t1.HeaderId AS Id, t2.Description, t2.[Percentage], t3.State, t3.Region, t3.DistrictId, T3.District, t4.PartnerName, t5.Id AS VariabilityId
, CASE WHEN t5.Id IS NULL THEN 'Pending Variability' ELSE t9.Description END AS VariabilityStatus, t5.Variance AS LocationVariance
        FROM ThirdPartySampleLocations  t1
                INNER JOIN ThirdPartySampleHeaders t2 ON  t1.HeaderId = t2.Id
                INNER JOIN ThirdPartySampleDetails t7 ON  t1.HeaderId = t7.HeaderId
                INNER JOIN GEOVIEW t3 ON t1.DistrictId = t3.DistrictId
                INNER JOIN Partners t4 ON t2.PartnerId = t4.Id
                LEFT JOIN ThirdPartyHouseholds t6 ON t7.Id = t6.ThirdPartySampleDetailId
                LEFT JOIN VariabilityCheckHeaders t5 ON t1.HeaderId = t5.SampleHeaderId AND t1.DistrictId = t5.DistrictId
                LEFT JOIN SystemCodeDetailView t9 ON t5.StatusId = t9.Id
        WHERE t6.Id IS NOT NULL
        GROUP BY t5.id,t1.HeaderId,t2.Description,
t2.[Percentage],t3.State,t3.Region,t3.DistrictId,T3.District,t4.PartnerName,
T9.[Description], t5.Variance
GO
/****** Object:  View [dbo].[MembersFingerPrintsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW  [dbo].[MembersFingerPrintsView]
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
                T1.Bmp As FingerPrintImage,
                T6.Code As FingerType
        FROM HouseholdMemberFingerPrints T1
                INNER JOIN HouseholdMembers T2 ON T1.HouseholdMemberId = T2.Id
                INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
                INNER JOIN SystemCodeDetailView  T4 ON T2.SexId = T4.Id
                INNER JOIN SystemCodeDetailView T6 ON T1.FingerTypeId = T6.Id
        WHERE T1.Bmp IS NOT NULL

GO
/****** Object:  View [dbo].[HouseholdEnromentsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdEnromentsView]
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
        WHERE T1.ExitReasonId IS  NULL
GO
/****** Object:  View [dbo].[HouseholdsVariabilityChecksView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[HouseholdsVariabilityChecksView]
AS

        SELECT t1.Id, t3.State, t3.Region, t3.District, t2.SampleHeaderId, t2.Id AS VarianceId, t4.[Description] AS Status,
                CONCAT(t5.FirstName,' ',t5.MiddleName,' ',t5.LastName) AS ApplicantName, t1.Variance AS HouseholdVariance,
                CONCAT(t7.FirstName,' ',t7.MiddleName,' ',t7.LastName) AS ThirdPartyApplicantName,
                t5.WelfareScore AS MainScore, t7.WelfareScore AS ThirdPartyScore, t3.DistrictId
        FROM VariabilityCheckDetails t1
                INNER JOIN VariabilityCheckHeaders t2 on t1.HeaderId = t2.Id
                INNER JOIN GEOVIEW  t3 ON t2.DistrictId = t3.DistrictId
                INNER JOIN SystemCodeDetails t4 ON t2.StatusId = t4.Id
                INNER JOIN Households t5 ON t1.HouseholdId = t5.Id
                INNER JOIN ThirdPartySampleDetails t6 ON t6.HouseholdId = t5.Id
                INNER JOIN ThirdPartyHouseholds t7 ON t6.Id = t7.ThirdPartySampleDetailId
GO
/****** Object:  View [dbo].[VariabilityChecksLocationsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[VariabilityChecksLocationsView]
AS

        SELECT t1.Id, t3.State, t3.Region, t3.District, t1.DistrictId, t1.SampleHeaderId, t4.[Description] AS Status, t1.Variance AS LocationVariance
        FROM VariabilityCheckHeaders t1
                INNER JOIN GEOVIEW  t3 ON t1.DistrictId = t3.DistrictId
                INNER JOIN SystemCodeDetails t4 ON t1.StatusId = t4.Id
GO
/****** Object:  View [dbo].[HouseholdsVariabilityCheckDetailsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.HouseholdsVariabilityCheckDetailsView source

CREATE   OR ALTER   VIEW [dbo].[HouseholdsVariabilityCheckDetailsView]
AS

        SELECT t1.Id, t3.State, t3.Region, t3.District, t3.DistrictId,
                t2.SampleHeaderId, t8.Id AS VarianceId, t4.[Description] AS Status, t9.Code As VariableCode, t9.[Name] AS VariableDescription,
                t5.Id AS HouseholdId,
                CONCAT(t5.FirstName,' ',t5.MiddleName,' ',t5.LastName) AS ApplicantName, t8.Variance AS HouseholdVariance,
                CONCAT(t7.FirstName,' ',t7.MiddleName,' ',t7.LastName) AS ThirdPartyApplicantName,
                t5.WelfareScore AS MainScore, t7.WelfareScore AS ThirdPartyScore,
                CASE WHEN T1.MismatchResult = 1 THEN 'YES' ELSE 'NO' 
END AS IsMatching
        FROM VariabilityVariablesResults t1
                INNER JOIN VariabilityCheckDetails t8 ON t1.HeaderId = t8.HeaderId
                INNER JOIN VariabilityVariables t9 ON t1.VariableId = t9.Id
                INNER JOIN VariabilityCheckHeaders t2 on t8.HeaderId = t2.Id
                INNER JOIN GEOVIEW  t3 ON t2.DistrictId = t3.DistrictId
                INNER JOIN SystemCodeDetails t4 ON t2.StatusId = t4.Id
                INNER JOIN Households t5 ON t1.HouseholdId = t5.Id
                INNER JOIN ThirdPartySampleDetails t6 ON t6.HouseholdId = t5.Id
                INNER JOIN ThirdPartyHouseholds t7 ON t6.Id = t7.ThirdPartySampleDetailId;
GO
/****** Object:  View [dbo].[StateStatsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




-- Create the view
CREATE   OR ALTER   VIEW [dbo].[StateStatsView]
AS
      SELECT
    COUNT(*) AS Registered,
    t4.State AS StateName,
    t4.StateId, 
    SUM(t3.EstimatedPopulation) AS EstimatedPopulation,
    T6.RegistrationPlanId,
    T7.Name AS RegistrationPlanName,
    CAST(COUNT(*) * 100.0 / NULLIF(SUM(t3.EstimatedPopulation), 0) AS DECIMAL(5,2)) AS RegisteredPercent
FROM Households t1
INNER JOIN EnumerationAreas t3  ON t1.EnumerationAreaId = t3.Id
INNER JOIN GeoViewCommunity t4  ON t1.CommunityId = t4.CommunityId  
INNER JOIN RegistrationPlanStates T6 ON t4.StateId = T6.StateId
INNER JOIN RegistrationPlans T7 ON T6.RegistrationPlanId = T7.Id
WHERE t1.TypeId = 1
GROUP BY 
    t4.State,
    t4.StateId,
    T7.Name,
    T6.RegistrationPlanId;



GO
/****** Object:  View [dbo].[MobileEnumerationTeamMembersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[MobileEnumerationTeamMembersView]
AS
SELECT T1.EnumerationAreaId,T2.DistrictId,
T5.EstimatedPopulation, T4.Code AS StatusCode,T4.Description AS StatusDescription,T1.StatusId,T6.TeamName FROM EnumerationTeamAreas T1
INNER JOIN EnumerationAreas T5 ON T1.EnumerationAreaId = T5.Id
INNER JOIN RegistrationPlanDistricts T2 ON T5.RegistrationPlanDistrictId = T2.DistrictId
INNER JOIN SystemCodeDetailView T4 ON T1.StatusId = T4.Id
INNER JOIN EnumerationTeams  T6 ON T1.EnumerationTeamId = T6.Id
GO
/****** Object:  View [dbo].[VariabilityVariablesResultsSummaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[VariabilityVariablesResultsSummaryView]
AS
        SELECT
                t2.Id,
                t2.DistrictId,
                t3.State,
                t3.Region,
                t3.District,
                t9.Code AS VariableCode,
                t9.Name AS VariableDescription,
                COUNT(DISTINCT t5.Id) AS TotalHouseholds,
                COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) AS HouseholdsWithMismatches,
                COUNT(DISTINCT t5.Id) - COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) AS HouseholdsWithoutMismatches,
                ROUND(COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) * 100.0 / COUNT(DISTINCT t5.Id), 2) AS MismatchPercentage
        FROM
                VariabilityVariablesResults t1
                INNER JOIN
                VariabilityCheckDetails t8 ON t1.HeaderId = t8.HeaderId
                INNER JOIN
                VariabilityVariables t9 ON t1.VariableId = t9.Id
                INNER JOIN
                VariabilityCheckHeaders t2 ON t8.HeaderId = t2.Id
                INNER JOIN
                GEOVIEW t3 ON t2.DistrictId = t3.DistrictId
                INNER JOIN
                SystemCodeDetails t4 ON t2.StatusId = t4.Id
                INNER JOIN
                Households t5 ON t1.HouseholdId = t5.Id
                INNER JOIN
                ThirdPartySampleDetails t6 ON t6.HouseholdId = t5.Id
                INNER JOIN
                ThirdPartyHouseholds t7 ON t6.Id = t7.ThirdPartySampleDetailId
        GROUP BY 
    t3.State, 
    t3.Region, 
    t3.District, 
    t9.Code, 
    t9.Name,
    t2.Id,
    t2.DistrictId
GO
/****** Object:  View [dbo].[VariabilityCheckDistrictSummary]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[VariabilityCheckDistrictSummary]
AS
        SELECT
                t3.State,
                t3.Region,
                t3.District,
                t2.DistrictId,
                t8.HeaderId,
                COUNT(DISTINCT t5.Id) AS TotalHouseholds,
                COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) AS HouseholdsWithMismatches,
                COUNT(DISTINCT t5.Id) - COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) AS HouseholdsWithoutMismatches,
                ROUND(COUNT(DISTINCT CASE WHEN t1.MismatchResult = 1 THEN t5.Id END) * 100.0 / COUNT(DISTINCT t5.Id), 2) AS MismatchPercentage
        FROM
                VariabilityVariablesResults t1
                INNER JOIN
                VariabilityCheckDetails t8 ON t1.HeaderId = t8.HeaderId
                INNER JOIN
                VariabilityVariables t9 ON t1.VariableId = t9.Id
                INNER JOIN
                VariabilityCheckHeaders t2 ON t8.HeaderId = t2.Id
                INNER JOIN
                GEOVIEW t3 ON t2.DistrictId = t3.DistrictId
                INNER JOIN
                SystemCodeDetails t4 ON t2.StatusId = t4.Id
                INNER JOIN
                Households t5 ON t1.HouseholdId = t5.Id
                INNER JOIN
                ThirdPartySampleDetails t6 ON t6.HouseholdId = t5.Id
                INNER JOIN
                ThirdPartyHouseholds t7 ON t6.Id = t7.ThirdPartySampleDetailId
        GROUP BY 
    t3.State, 
    t3.Region, 
    t3.District,
    t2.DistrictId,
    t8.HeaderId
GO
/****** Object:  View [dbo].[BeneficiaryEnrolmentView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[BeneficiaryEnrolmentView]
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
/****** Object:  View [dbo].[ClustersDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO







CREATE   OR ALTER   VIEW [dbo].[ClustersDashboardView]
AS
SELECT 
    C.ClusterName,
    C.Id AS ClusterId,
    PLC.RegistrationPlanId,
    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(HHM.Id) AS TotalPopulation,
    ISNULL(CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0), 0.00) AS AverageHouseholdSize,
    ISNULL(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0) AS SurveyDays,
    ISNULL(
        CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / 
        NULLIF(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0),
        0.00
    ) AS AverageHouseholdsPerDay
FROM  Clusters C
INNER JOIN ClusterCommunities CC ON  C.Id =CC.ClusterId 
LEFT JOIN RegistrationPlanClusters PLC ON  C.Id = PLC.ClusterId
LEFT JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
LEFT JOIN EnumerationAreas EA ON EAC.EnumerationAreaId = EA.Id
LEFT JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
LEFT JOIN Households HH ON EA.Id = HH.EnumerationAreaId
LEFT JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId
LEFT JOIN SystemCodeDetailView  SC ON C.StatusId = SC.Id
WHERE  ((SC.Code='Active' AND ParentCode ='ClusterStatus') OR (C.Id IN (26,25)))
GROUP BY C.Id, C.ClusterName, PLC.RegistrationPlanId

GO
/****** Object:  View [dbo].[HouseholdIncomeDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdIncomeDataRequestView]
AS
        SELECT T1.HouseholdId, T2.Code as IncomeType
        FROM HouseholdIncomes t1
                JOIN SystemCodeDetailView t2 ON t2.Id = t1.IncomeTypeId
GO
/****** Object:  View [dbo].[ClustersDistrictsDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO





CREATE   OR ALTER   VIEW [dbo].[ClustersDistrictsDashboardView]
AS
SELECT 
    GVC.District AS DistrictName,
    GVC.DistrictId,
    GVC.StateId,

    ISNULL(COUNT(DISTINCT HH.Id), 0) AS TotalHouseholds,
    ISNULL(COUNT(HHM.Id), 0) AS TotalPopulation,

    ISNULL(CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0), 0) AS AverageHouseholdSize,

    ISNULL(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0) AS SurveyDays,

    ISNULL(
        CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / 
        NULLIF(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0), 
        0
    ) AS AverageHouseholdsPerDay

FROM Clusters C
INNER JOIN ClusterCommunities CC ON C.Id = CC.ClusterId 
LEFT JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
LEFT JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
LEFT JOIN Households HH ON EAC.EnumerationAreaId = HH.EnumerationAreaId
LEFT JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId
GROUP BY 
    GVC.DistrictId,
    GVC.StateId,
    GVC.District;

GO
/****** Object:  View [dbo].[ClustersEnumerationAreaDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[ClustersEnumerationAreaDashboardView]
AS
SELECT 
    GVC.Community AS EnumerationAreaName,
    GVC.CommunityId,
    GVC.DistrictId,
    EA.Id AS EnumerationAreaId,
    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(HHM.Id) AS TotalPopulation,
    CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0) AS AverageHouseholdSize,
    DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1 AS SurveyDays,
    CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0) AS AverageHouseholdsPerDay
FROM  EnumerationAreas EA
INNER JOIN EnumerationAreaCommunities EAC ON EA.Id = EAC.EnumerationAreaId
INNER JOIN ClusterCommunities CC ON  EAC.ClusterCommunityId =CC.Id 
INNER JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
INNER JOIN Households HH ON EA.Id = HH.EnumerationAreaId
INNER JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId
WHERE HH.SurveyDate IS NOT NULL
GROUP BY GVC.CommunityId,GVC.DistrictId, EA.Id, GVC.Community
GO
/****** Object:  View [dbo].[ClusterStatesDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO





CREATE   OR ALTER   VIEW [dbo].[ClusterStatesDashboardView]
AS
SELECT 
    GVC.State AS StateName,
    GVC.StateId,
    C.Id AS ClusterId,
    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(HHM.Id) AS TotalPopulation,
    CAST(CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0) AS float) AS AverageHouseholdSize,
    DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1 AS SurveyDays,
    CAST(CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0) AS float) AS AverageHouseholdsPerDay
FROM  Clusters C
INNER JOIN ClusterCommunities CC ON  C.Id =CC.ClusterId 
INNER JOIN EnumerationAreaCommunities EAC ON CC.Id = EAC.ClusterCommunityId
INNER JOIN EnumerationAreas EA ON EAC.EnumerationAreaId = EA.Id
INNER JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
INNER JOIN Households HH ON EA.Id = HH.EnumerationAreaId
INNER JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId
INNER JOIN SystemCodeDetailView  SC ON C.StatusId = SC.Id
WHERE HH.SurveyDate IS NOT NULL --AND SC.Code='Active' AND ParentCode ='ClusterStatus'
GROUP BY GVC.StateId,C.Id, GVC.State

GO
/****** Object:  View [dbo].[HouseholdMembersDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdMembersDataRequestView]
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
                LEFT JOIN SystemCodeDetailView t26 ON t26.Id = t1.StatusId
                LEFT JOIN HouseholdMembers t27 ON t27.Id = t1.FatherId
                LEFT JOIN HouseholdMembers t28 ON t28.Id = t1.MotherId
                LEFT JOIN SystemCodeDetailView t29 ON t29.Id = t1.MonthOfBirthId
                LEFT JOIN SystemCodeDetailView t30 ON t30.Id = t1.KnowsDOBId
                LEFT JOIN SystemCodeDetailView t32 ON t32.Id = t1.IsPregnantId;
GO
/****** Object:  View [dbo].[HouseholdCharacteristictsDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdCharacteristictsDataRequestView]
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
                LEFT JOIN GeoViewCommunity T8 ON T1.OriginStateId = T8.StateId
                LEFT JOIN GeoViewCommunity T9 ON T1.OriginDistrictId = T9.DistrictId
                LEFT JOIN SystemCodeDetailView T10 ON T1.IdpCampId = T10.Id
                LEFT JOIN SystemCodeDetailView T11 ON T1.ReturneeFromId = T11.Id
                LEFT JOIN SystemCodeDetailView T12 ON T1.IsRefugeeId = T12.Id
                LEFT JOIN GeoViewCommunity T13 ON T1.ReturneeStateId = T13.StateId
                LEFT JOIN GeoViewCommunity T14 ON T1.ReturneeDistrictId = T14.DistrictId
                LEFT JOIN SystemCodeDetailView T15 ON T1.ReturneeCountryId = T15.Id
                LEFT JOIN SystemCodeDetailView T16 ON T1.RefugeeCountryId = T16.Id
                LEFT JOIN SystemCodeDetailView T17 ON T1.ChangeLivingArrangementId = T17.Id
                LEFT JOIN SystemCodeDetailView T18 ON T1.WaterSourceId = T18.Id
                LEFT JOIN SystemCodeDetailView T19 ON T1.WaterSourceTimeId = T19.Id
                LEFT JOIN SystemCodeDetailView T20 ON T1.ElectricitySourceId = T20.Id
                LEFT JOIN SystemCodeDetailView T21 ON T1.EnergySourceId = T21.Id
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
/****** Object:  View [dbo].[ThirdPartyHeaderEnumeratorHouseholdSummaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.ThirdPartyHeaderEnumeratorHouseholdSummaryView source

CREATE   OR ALTER   VIEW [dbo].[ThirdPartyHeaderEnumeratorHouseholdSummaryView]
AS
SELECT
    E.Id AS EnumeratorId,
    E.FirstName,
    E.MiddleName,
    E.LastName,
    T.Id AS TeamId,
    T.TeamName,
    ETA.EnumerationAreaId, -- The Area ID relevant to the team and the header
    EA.Name AS EnumerationAreaName,
    TSH.Id AS HeaderId,    -- The Header ID
    TSD.EnumerationTeamMemberId,
    COUNT(DISTINCT TSD.HouseholdId) AS DistinctHouseholdsCount
FROM
    dbo.Enumerators AS E
INNER JOIN
    dbo.SystemCodeDetailView AS EUT ON E.UserTypeId = EUT.Id
INNER JOIN
    dbo.EnumerationTeamMembers AS ETM ON E.Id = ETM.EnumeratorId
INNER JOIN
    dbo.SystemCodeDetailView AS ETMS ON ETM.StatusId = ETMS.Id
INNER JOIN
    dbo.EnumerationTeams AS T ON ETM.TeamId = T.Id
INNER JOIN
    dbo.EnumerationTeamAreas AS ETA ON T.Id = ETA.EnumerationTeamId
INNER JOIN
	dbo.EnumerationAreas AS EA ON ETA.EnumerationAreaId = EA.Id
INNER JOIN
    dbo.SystemCodeDetailView AS ETAS ON ETA.StatusId = ETAS.Id
INNER JOIN
    dbo.ThirdPartySampleHeaders AS TSH ON ETA.EnumerationAreaId = TSH.EnumerationAreaId
LEFT JOIN
    dbo.ThirdPartySampleDetails AS TSD ON ETM.Id = TSD.EnumerationTeamMemberId
    AND TSD.HeaderId = TSH.Id
WHERE
    EUT.Code = 'Enumerators'
    AND ETMS.Code != 'Removed'
    AND ETAS.Code = 'Assigned'
GROUP BY
    E.Id,
	E.FirstName,
	E.MiddleName,
	E.LastName,
	T.Id,
	T.TeamName,
	ETA.EnumerationAreaId,
	EA.Name,
	TSH.Id,
	TSD.EnumerationTeamMemberId;
GO
/****** Object:  View [dbo].[DataSharingFormatView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[DataSharingFormatView]
AS
        SELECT T2.DataSharingMatrixId, T4.Id, T4.[Description], T1.PartnerTypeId, T3.Code AS DataRequestType
        FROM DataSharingMatrices  T1
                INNER JOIN DataSharingMatrixDetails T2 ON  T1.Id = T2.DataSharingMatrixId
                INNER JOIN SystemCodeDetailView  T3 ON T1.DataRequestTypeId = T3.Id
                INNER JOIN SystemCodeDetailView  T4 ON T2.DataRequestFormatId = T4.Id
GO
/****** Object:  View [dbo].[PartnerDataTypeView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[PartnerDataTypeView]
AS
        SELECT DISTINCT T3.Id, T3.[Description], T1.PartnerTypeId
        FROM DataSharingMatrices  T1
                INNER JOIN DataSharingMatrixDetails T2 ON  T1.Id = T2.DataSharingMatrixId
                INNER JOIN SystemCodeDetailView  T3 ON T1.DataRequestTypeId = T3.Id
        WHERE T3.ParentCode ='DRDT'

GO
/****** Object:  View [dbo].[HouseholdsByDistrictsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdsByDistrictsView]
AS
        SELECT
                t2.[STATE],
                t2.District,
                COUNT(t1.ID) AS TotalHouseholds
        FROM Households t1
                INNER JOIN GEOVIEW t2
                ON t1.DistrictId = t2.DistrictId
        GROUP BY t2.[STATE], t2.District
GO
/****** Object:  View [dbo].[RegistrationPlanStatesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[RegistrationPlanStatesView] AS
SELECT 
    rps.Id AS PlanStateId,
    rps.RegistrationPlanId,
    st.Id AS StateId,
    st.Name as StateName,
    rp.Name AS PlanName,
    rp.StartDate AS PlanStartDate,
    rp.EndDate AS PlanEndDate,
    MIN(ea.QAStartDate) AS QAStartDate,
    DATEADD(DAY, CEILING(DATEDIFF(DAY, rp.StartDate, rp.EndDate) * 0.1), MIN(ea.QAStartDate)) AS QAEndDate,
    p.Id AS PartnerId,
    p.PartnerName,
    qap.Id AS QAPartnerId,
    qap.PartnerName AS QAPartnerName,
    scd.Description AS Status
FROM RegistrationPlanStates rps
INNER JOIN States st 
    ON rps.StateId = st.Id
INNER JOIN RegistrationPlans rp 
    ON rps.RegistrationPlanId = rp.Id
INNER JOIN RegistrationPlanDistricts rpd 
    ON rps.Id = rpd.RegistrationPlanStateId
INNER JOIN EnumerationAreas ea 
    ON rpd.Id = ea.RegistrationPlanDistrictId
LEFT JOIN SystemCodeDetailView scd
	ON scd.Id = rps.StatusId
LEFT JOIN Partners p
	ON p.Id = rps.PartnerId
LEFT JOIN Partners qap
	ON qap.Id = rps.QAPartnerId 
WHERE ea.QAStartDate IS NOT NULL
GROUP BY 
    rps.Id, rps.RegistrationPlanId, st.Id, st.Name, rp.Name, rp.StartDate, rp.EndDate, p.Id, p.PartnerName, qap.Id, qap.PartnerName, scd.Description;
GO
/****** Object:  View [dbo].[HouseholdDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[HouseholdDataRequestView]
AS
        SELECT
                t1.Id AS HouseholdId,
                t1.Srn AS SRN,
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
                INNER JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
                INNER JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
                INNER JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
                INNER JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
                INNER JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
                LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
                INNER JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
                LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
       
GO
/****** Object:  View [dbo].[DataRequestHouseholdsExportView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.DataRequestHouseholdsExportView source

-- dbo.DataRequestHouseholdsExportView source

-- dbo.DataRequestHouseholdsExportView source

-- dbo.DataRequestHouseholdsExportView source

-- dbo.DataRequestHouseholdsExportView source

CREATE   OR ALTER   VIEW [dbo].[DataRequestHouseholdsExportView]
AS
        SELECT  DISTINCT
                T18.DataRequestId,
                t1.Id AS HouseholdId,
                t1.Srn AS SerialNumber,
                t6.Name AS EnumerationArea,
                T7.Name AS RegistrationPlan,
                T8.Description AS IdentityType,
                t1.OtherIdentityType,
                t1.IdentityNumber,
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
                t1.OtherNames AS ApplicantFourthName,
                CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) AS ApplicantFullName,
                T19.SerialNumber AS MemberSerialNumber,
                T19.FirstName AS MemberFirstName,
                T19.MiddleName AS MemberMiddleName,
                T19.LastName AS MemberLastName,
                T19.OtherNames AS MemberFourthName,
                T1.PhoneNumber,
                T19.AgeInYears AS MemberAgeInYears,
                T19.AgeInMonths AS MemberAgeInMonths,
                T20.Code As Sex,
                T19.DateOfBirth,
                T21.Code AS Relationship,
                T19.RelationshipOther,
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
                T28.Code AS HasEverAttendedSchool,
                CASE WHEN T90.MemberDisabilityType IS NOT NULL THEN 'Yes' ELSE 'No' END AS HasDisability,
                T31.Code AS HasChronicIllness,
                T32.Code AS HasHealthInsurance,
                T33.Code AS IsPregnant,
                T35.Code AS HasReceivedVaccine,
                T36.Code AS IsMalnutritioned,
                T37.Code AS IsJobSearching,
                T98.Code AS AvailableToWorkImmediately,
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
                T11.Description AS HouseholdStatus,
                T1.ApprovedOn AS ApprovalDate,
                t14.Code AS HasAlternatePhone,
                T15.Code AS AlternatePhoneOwnership,
                T16.Code AS ResidesInCommunity,
                T17.Code AS CommunityResidenceDuration,
                T105.Code AS AllAdultsLocatedTogether,
                T42.Code AS HouseType,
                T43.Code AS HouseOwnership,
                T44.Code AS IsIdpHousehold,
                T45.Code AS IsLivingInIdpCamp,
                T46.Code AS IsNonIdpLivingAroundCamp,
                T99.Code AS ReturneeFrom,
                T49.Code AS IsNomadicHousehold,
                T49.Code AS ChangeLivingArrangement,
                T50.Code AS IsToiletFacilitySharedOther,
                T41.ToiletFacilitySharedBy,
    			T41.NumberOfRooms,
                T51.Code AS MainWaterSource,
                T52.Code AS MainEnergySource,
                T41.EnergySourceOther,
                T53.Code AS MainElectricitySource,
                T41.ElectricitySourceOther,
                T55.Code AS MainToiletType,
                T41.ToiletOther,
                T56.Code AS HasLandAccess,
                T41.NumberOfPlots,
                T41.TotalPlotsArea,
                T103.Code AS UnitOfMeasure,
                T104.Code AS HasRealEstate,
                T57.Code AS PrimarySchoolNearby,
                T57.Code AS HealthFacilityTravelTime,
                T48.HealthFacilityDistance,
                T59.Code AS QuranicSchoolNearby,
                T62.Code AS ClinicVisitsFrequency,
                T63.Code AS WalkingTimeToNearbyPrimarySchool,
                T64.Code AS WalkingTimeToNearbyHealthFacility,
                T66.Code AS BiometricConsent,
                T67.Code AS BiometricConsentReasons,
                T68.Code AS NominatedAsAlternateHHHead,
                T69.Code AS CurrentSchoolLevel,
                CASE WHEN T60.TotalLiveStock > 1 THEN 'Yes' ELSE 'No' END AS HouseHoldRaiseLivestock,
                T60.AssetTypes AS LivestockOrPoultry,
                T60.TotalLiveStock AS TotalLiveStock,
                T71.Name AS RefugeeStatePreRelocation,
                CASE WHEN T61.TotalDurableGoods > 1 THEN 'Yes' ELSE 'No' END AS HouseHoldHasDurableGoods,
                T61.AssetTypes AS DurableGoods,
                T61.TotalDurableGoods AS TotalDurableGoods,
                T72.IncomeTypes AS SourcesOfIncome,
                T41.OtherIncomeSources,
                T101.Code AS ReceivesHumanitarianAid,
                T41.DigitalPaymentsPhoneNumber,
                T102.Code AS PurchasesUsingMobilePhoneNumber,
                T41.PurchasesPhoneNumber,
                T73.MonthsAway,
                T70.Name AS RefugeeDistrictPreRelocation,
                T74.Code AS WallType,
                T41.WallTypeOther,
                T75.Code AS RoofType,
                T41.RoofOther,
                T76.Code AS FloorType,
                T41.FloorOther,
                T77.Code AS ExperiencedLossOfChild,
                T1.NumberOfChildrenDied,
                T1.NumberOfWomenDied,
                T79.Code AS EngagedInFishing,
                T80.Code AS DrySeasonSameAsRainySeasonWaterSource,
                T81.Code AS DrySeasonWaterSource,
                T82.Code AS  DrySeasonWaterSourceWalkingTime,
                T41.WaterSourceOther,
                T41.YearsDisplaced,
                T84.Code AS ReturneeCountry,
                T100.Code AS ReturneeState,
                T85.Code AS ReturneeDistrict,
                T41.OtherReturneeCountry,
                T86.Code AS IsRefugeeHousehold,
                T88.Code AS WorkedInOwnHouseholdFarming,
                T89.Code AS ApplicantIsHHMember,
                T90.MemberDisabilityType,
                T91.Code AS AgriculturalActivityType,
                T92.Code AS IdpCampName,
                T93.Code AS IsHouseholdReturnee,
                T94.Code AS RefugeeOriginCountry,
                T41.OtherRefugeeCountry,
                T78.Code AS ExperiencedLossOfWomenDuringDelivery,
                T95.Code AS RainySeasonWaterSourceWalkingTime,
                T96.Code AS MainSourceOfIncome,
                T97.Code AS HasNonAgriculturalLand,
                T19.MotherSerialNumber,
                T19.FatherSerialNumber,
                T1.OtherPhoneNumber AS AlternatePhoneNumber
        FROM Households T1
                INNER JOIN DataRequestHouseholds T18 ON T1.Id = T18.HouseholdId
                INNER JOIN HouseholdCharacteristics T41 ON T1.Id = T41.HouseholdId
                INNER JOIN HouseholdServices T48 ON T1.Id = T48.HouseholdId
                INNER JOIN HouseholdMembers T19 ON T1.Id = T19.HouseholdId
                INNER JOIN SystemCodeDetails T20 ON T19.SexId = T20.Id
                INNER JOIN SystemCodeDetails T21 ON T19.RelationshipId = T21.Id
                INNER JOIN GeoViewCommunity T2 ON t2.CommunityId = t1.CommunityId
                INNER JOIN SystemCodeDetails T4 ON t4.Id = t1.IsApplicantHeadId
                LEFT JOIN EnumerationAreas T6 ON t6.Id = t1.EnumerationAreaId
       INNER JOIN RegistrationPlans T7 ON t7.Id = t1.RegistrationPlanId
                LEFT JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
                LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
                LEFT JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
                LEFT JOIN SystemCodeDetails T11 ON T11.Id = T1.StatusId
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
                LEFT JOIN SystemCodeDetails T31 ON T19.HasChronicIllnessId = T31.Id
                LEFT JOIN SystemCodeDetails T32 ON T19.HasHealthInsuranceId = T32.Id
                LEFT JOIN SystemCodeDetails T33 ON T19.IsPregnantId = T33.Id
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
                LEFT JOIN SystemCodeDetails T98 ON T19.AvaillableToWorkImmidiatelyId = T98.Id
                LEFT JOIN SystemCodeDetails T46 ON T41.IsNonIdpLivingAroundCampId = T46.Id
                LEFT JOIN SystemCodeDetails T49 ON T41.ChangeLivingArrangementId = T49.Id
                LEFT JOIN SystemCodeDetails T50 ON T41.IsToiletFacilitySharedOtherId = T50.Id
                LEFT JOIN SystemCodeDetails T51 ON T41.WaterSourceId = T51.Id
                LEFT JOIN SystemCodeDetails T52 ON T41.EnergySourceId = T52.Id
                LEFT JOIN SystemCodeDetails T53 ON T41.ElectricitySourceId = T53.Id
                LEFT JOIN SystemCodeDetails T55 ON T41.ToiletId = T55.Id
                LEFT JOIN SystemCodeDetails T56 ON T41.HasLandAccessId = T56.Id
                LEFT JOIN SystemCodeDetails T57 ON T48.PrimarySchoolNearbyId = T57.Id
                LEFT JOIN SystemCodeDetails T58 ON T48.HealthFacilityTravelTimeId = T58.Id
                LEFT JOIN SystemCodeDetails T59 ON T48.QuranicSchoolNearById = T59.Id
                LEFT JOIN SystemCodeDetails T62 ON T48.ClinicFrequencyId = T62.Id
                LEFT JOIN SystemCodeDetails T63 ON T48.PrimarySchoolWalkingTimeId = T63.Id
                LEFT JOIN SystemCodeDetails T64 ON T48.HealthFacilityTravelTimeId = T64.Id
                LEFT JOIN SystemCodeDetails T66 ON T19.MemberConsentId = T66.Id
                LEFT JOIN SystemCodeDetails T67 ON T19.MemberConsentReasonId = T67.Id
                LEFT JOIN SystemCodeDetails T68 ON T19.NominatedAsAlternateHHHeadId = T68.Id
                LEFT JOIN SystemCodeDetails T69 ON T19.CurrentSchoolLevelId = T69.Id
                LEFT JOIN Districts T70 ON T41.OriginDistrictId = T70.Id
                LEFT JOIN States T71 ON T41.OriginStateId = T71.Id
                LEFT JOIN SystemCodeDetails T74 ON T41.WallTypeId = T74.Id
                LEFT JOIN SystemCodeDetails T75 ON T41.RoofMaterialId = T75.Id
                LEFT JOIN SystemCodeDetails T76 ON T41.FloorMaterialId = T76.Id
                LEFT JOIN SystemCodeDetails T77 ON T1.LostChildrenUnder5YearsId = T77.Id
                LEFT JOIN SystemCodeDetails T78 ON T1.WomanDiedDuringBirthId = T78.Id
                LEFT JOIN SystemCodeDetails T79 ON T41.AnyMemberFishId = T79.Id
                LEFT JOIN SystemCodeDetails T80 ON T41.DrySeasonSameAsRainySeasonWaterSourceId = T80.Id
                LEFT JOIN SystemCodeDetails T81 ON T41.DrySeasonWaterSourceId = T81.Id
                LEFT JOIN SystemCodeDetails T82 ON T41.DrySeasonWaterSourceTimeId = T82.Id
                LEFT JOIN SystemCodeDetails T84 ON T41.ReturneeCountryId = T84.Id
                LEFT JOIN SystemCodeDetails T85 ON T41.ReturneeDistrictId = T85.Id
                LEFT JOIN SystemCodeDetails T86 ON T41.IsRefugeeId = T86.Id
                LEFT JOIN SystemCodeDetails T88 ON T19.WorkedInOwnHouseholdFarmingId = T88.Id
                LEFT JOIN SystemCodeDetails T89 ON T1.IsApplicantHHMemberId = T89.Id
                LEFT JOIN SystemCodeDetails T91 ON T19.AgriculturalActivityTypeId = T91.Id
                LEFT JOIN SystemCodeDetails T92 ON T41.IdpCampId = T92.Id
                LEFT JOIN SystemCodeDetails T93 ON T41.IsHouseholdReturneeId = T93.Id
                LEFT JOIN SystemCodeDetails T94 ON T41.RefugeeCountryId = T94.Id
                LEFT JOIN SystemCodeDetails T95 ON T41.WaterSourceTimeId = T95.Id
                LEFT JOIN SystemCodeDetails T96 ON T41.MainIncomeSourceId = T96.Id
                LEFT JOIN SystemCodeDetails T97 ON T41.HasNonAgriculturalLandId = T97.Id
                LEFT JOIN SystemCodeDetails T99 ON T41.ReturneeFromId = T99.Id
                LEFT JOIN SystemCodeDetails T100 ON T41.ReturneeStateId = T100.Id
                LEFT JOIN SystemCodeDetails T101 ON T41.ReceivesHumanitarianAidId = T101.Id
                LEFT JOIN SystemCodeDetails T102 ON T41.PurchasesUsingMobilePhoneNumberId = T102.Id
                LEFT JOIN SystemCodeDetails T103 ON T41.UnitOfMeasureId = T103.Id
                LEFT JOIN SystemCodeDetails T104 ON T41.HasRealEstateId = T104.Id
                LEFT JOIN SystemCodeDetails T105 ON T1.AllAdultsLocatedTogetherId = T105.Id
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
                        SUM(T1.AssetNumber) AS TotalDurableGoods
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
      ) T72 ON T1.Id = T72.HouseholdId
                LEFT JOIN (
        SELECT T1.HouseholdId, STRING_AGG(T2.Code, '; ') AS MonthsAway
                FROM HouseholdMonthsAway T1
                        INNER JOIN SystemCodeDetailView T2 ON T1.MonthId = T2.Id
                GROUP BY T1.HouseholdId
      ) T73 ON T1.Id = T73.HouseholdId

                LEFT JOIN (
                SELECT T1.MemberId, STRING_AGG(T2.Description, '; ') AS MemberDisabilityType
                FROM HouseholdMemberDisabilities T1
                        INNER JOIN SystemCodeDetailView T2 ON T1.DisabilityTypeId = T2.Id
                WHERE T2.Code='DisabilityTypes'
                GROUP BY T1.MemberId
             ) T90 ON T19.Id = T90.MemberId;
GO
/****** Object:  View [dbo].[DataRequestHouseholdQueryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[DataRequestHouseholdQueryView]
AS
        SELECT DISTINCT
                t1.Id AS HouseholdId,
                t1.Srn AS SRN,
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
                LEFT JOIN SystemCodeDetails T8 ON T8.Id = t1.IdentityTypeId
                LEFT JOIN SystemCodeDetails T9 ON T1.PhoneOwnershipId = T9.Id
                LEFT JOIN SystemCodeDetails T10 ON T10.Id = T1.SurveyConsentedId
                LEFT JOIN SystemCodeDetails T14 on T14.Id = t1.HasAlternatePhoneId
                LEFT JOIN SystemCodeDetails T15 on T15.Id = t1.AlternatePhoneOwnershipId
                LEFT JOIN SystemCodeDetails T16 ON T16.Id = t1.ResideInCommunityId
                LEFT JOIN SystemCodeDetails T17 ON T17.id = t1.CommunityResidenceDurationId
GO
/****** Object:  View [dbo].[EnumeratorHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[EnumeratorHouseholdsView]
AS
        SELECT T5.Id AS PartnerId, T5.PartnerName, T3.Id AS HouseholdId, T3.FirstName, T3.MiddleName, T3.LastName, T3.OtherNames, T3.Srn, T3.Address, T3.GpsLongitude,
                T3.GpsLatitude, T3.GpsAltitude, T4.StateId, T4.StateCode, T4.[state], T4.DistrictId, T4.DistrictCode, T4.District, T4.RegionId, T4.RegionCode, T4.Region, T4.Community, T4.CommunityId,
                T3.IdentityNumber, T3.PhoneNumber/*,T3.MotherFirstName,T3.MotherMiddleName,T3.MotherLastName,T3.MotherOtherNames*/, T3.WelfareScore,
                T6.Code AS Status, CONCAT(T8.FirstName,' ',T8.MiddleName,' ',T8.LastName) AS EnumeratorName, T8.Id AS EnumeratorId
, t3.SupervisorId
        FROM Enumerators T8
                INNER JOIN Partners T5 ON T8.PartnerId = T5.Id
                INNER JOIN Households T3 ON T8.Id = T3.EnumeratorId
                INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
                INNER JOIN SystemCodeDetailView T6 ON T3.StatusId = T6.Id
 
GO
/****** Object:  View [dbo].[MobileAppUsersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
















CREATE   OR ALTER   VIEW [dbo].[MobileAppUsersView]
AS
SELECT DISTINCT
    E.Id,
    E.Id AS EnumeratorId,
    E.PasswordHash,
    ETM.TeamId, 
    ETA.EnumerationAreaId, 
    RPS.RegistrationPlanId,
   GVC.StateId,
   GVC.DistrictId,
   GVC.RegionId,
    ISNULL(EA.ProposedNoOfDataCollectionTeams,0) AS ProposedNoOfTeams,
    CC.ClusterId,
    ISNULL(EA.EstimatedPopulation,0) AS EstimatedPopulation, 
    ETM.StatusId,
    SCD.Code AS StatusCode,
    SCD.Description AS StatusDescription,
    ET.TeamName,
    E.FirstName,
    E.MiddleName,
    E.LastName,
    E.IdNumber,
    E.UserName,
    E.PhoneNumber,
    E.Email,
    E.ExpiryDate,
    E.LastActivityDate,
    E.LastLoginDate,
    E.IsActive,
    GETDATE() AS PasswordChangedOn,
    --E.PasswordChangedOn,
    E.IsApproved,
    E.RoleId,
    E.UserTypeId,
    E.PartnerId,
    R.Name AS RoleName,
    RPStatus.Code AS RegistrationPlanStatusCode,
    EA.Name AS EnumerationAreaName,
   CASE 
    WHEN R.Name != 'Supervisor' THEN (
        SELECT TOP 1 ETM2.EnumeratorId
        FROM EnumerationTeamMembers ETM2
        INNER JOIN Enumerators E2 ON E2.Id = ETM2.EnumeratorId
        INNER JOIN AspNetRoles R2 ON E2.RoleId = R2.Id
        INNER JOIN EnumerationTeamAreas ETA2 ON ETM2.TeamId = ETA2.EnumerationTeamId
        INNER JOIN SystemCodeDetailView SC ON ETM2.StatusId = SC.Id
        WHERE ETM2.TeamId = ETM.TeamId 
          AND ETA2.EnumerationAreaId = ETA.EnumerationAreaId 
          AND E2.IsActive = 1 
          AND E2.IsApproved = 1 
          AND R2.Name = 'Supervisor'
          AND SC.Code='Active' AND SC.ParentCode='EnumerationTeamMemberStatus'
        ORDER BY ETM2.EnumeratorId
    )
    ELSE NULL
END AS SupervisorId,
  ETAStatus.Code
FROM Enumerators E
INNER JOIN EnumerationTeamMembers ETM ON E.Id = ETM.EnumeratorId 
INNER JOIN EnumerationTeamAreas ETA ON ETM.TeamId = ETA.EnumerationTeamId
INNER JOIN EnumerationAreas EA ON ETA.EnumerationAreaId = EA.Id
INNER JOIN EnumerationAreaCommunities EAC ON EA.Id = EAC.EnumerationAreaId
INNER JOIN ClusterCommunities CC ON EAC.ClusterCommunityId = CC.Id
INNER JOIN GeoViewCommunity GVC ON CC.CommunityId = GVC.CommunityId
INNER JOIN RegistrationPlanDistricts RPD ON EA.RegistrationPlanDistrictId = RPD.Id
INNER JOIN RegistrationPlanStates RPS ON RPD.RegistrationPlanStateId = RPS.Id
INNER JOIN RegistrationPlans RP ON RPS.RegistrationPlanId = RP.Id
INNER JOIN Clusters C ON CC.ClusterId = C.Id
INNER JOIN SystemCodeDetailView SCD ON ETM.StatusId = SCD.Id AND  SCD.Code = 'Active'
INNER JOIN EnumerationTeams ET ON ETM.TeamId = ET.Id
INNER JOIN AspNetRoles R ON E.RoleId = R.Id
INNER JOIN SystemCodeDetailView RPStatus ON RP.StatusId = RPStatus.Id
INNER JOIN SystemCodeDetailView ETAStatus ON ETA.StatusId = ETAStatus.Id
WHERE  E.IsActive = 1 AND E.IsApproved = 1 AND  ETAStatus.Code = 'Assigned' 
GO
/****** Object:  View [dbo].[CRFHouseholdExceptionView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_exception_view source

CREATE   OR ALTER   VIEW [dbo].[CRFHouseholdExceptionView]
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
/****** Object:  View [dbo].[CRFHouseholdExceptionSummaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_exception_view source

CREATE   OR ALTER   VIEW [dbo].[CRFHouseholdExceptionSummaryView]
AS

        SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
        FROM CRFHouseholdExceptionView
        GROUP BY ImportId,RuleId,[Exception] 

GO
/****** Object:  View [dbo].[CRFHouseholdMemberExceptionView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_member_exception_view source

CREATE   OR ALTER   VIEW [dbo].[CRFHouseholdMemberExceptionView]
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
/****** Object:  View [dbo].[CrfHouseholdMemberExceptionSummaryView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[CrfHouseholdMemberExceptionSummaryView]
AS

        SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
        FROM CrfHouseholdMemberExceptionView
        GROUP BY ImportId,RuleId,[Exception] 

GO
/****** Object:  View [dbo].[EnumeratorStatisticsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.EnumeratorStatisticsView source

CREATE   OR ALTER   VIEW [dbo].[EnumeratorStatisticsView]
AS
        SELECT
                T2.Id AS EnumeratorId,
                T3.Id AS PartnerId,
                CONCAT(TRIM(T2.FirstName), ' ', TRIM(T2.MiddleName), ' ', TRIM(T2.LastName)) AS FullName,
                T2.Username,
                T2.IdNumber AS NationalIdNo,
                T2.PhoneNumber,
                T2.Email,
                T7.Id AS RegistrationPlanId,
                T4.Id AS EnumerationAreaId,
                T4.Name AS EnumerationArea,
                T2.SupervisorId,
                T6.StateId,
                T6.RegionId,
                T6.DistrictId,
                T6.CommunityId,
                T6.Community AS CommunityName,
                T7.MinimumDailyForms,
                T7.MaximumDailyForms,
                COUNT(T1.Id) AS RegisteredHouseholds
        FROM Households T1
                INNER JOIN Enumerators T2 ON T1.EnumeratorId = T2.Id
                INNER JOIN Partners T3 ON T2.PartnerId = T3.Id
                INNER JOIN EnumerationAreas T4 ON T1.EnumerationAreaId = T4.Id
                INNER JOIN GeoViewCommunity T6 ON T1.CommunityId = T6.CommunityId
                INNER JOIN RegistrationPlanDistricts T8 ON T4.RegistrationPlanDistrictId = T8.Id
                INNER JOIN RegistrationPlanStates T9 ON T8.RegistrationPlanStateId = T9.Id
                INNER JOIN RegistrationPlans T7 ON T7.Id = T9.RegistrationPlanId
        GROUP BY 
    T2.Id,
    T3.Id,
    TRIM(T2.FirstName),
    TRIM(T2.MiddleName),
    TRIM(T2.LastName),
    T2.Username,
    T2.IdNumber,
    T2.PhoneNumber,
    T2.Email,
    T7.Id,
    T4.Id,
    T4.Name,
    T2.SupervisorId,
    T6.StateId,
    T6.RegionId,
    T6.DistrictId,
    T6.CommunityId,
    T6.Community,
    T7.MinimumDailyForms,
    T7.MaximumDailyForms;
GO
/****** Object:  View [dbo].[CVListDetailView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW  [dbo].[CVListDetailView]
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
/****** Object:  View [dbo].[RegistrationEstimatesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[RegistrationEstimatesView]
AS
SELECT
    T3.Name AS RegistrationPlan,
    T2.Name AS EnumerationArea,
    T2.Id   AS EnumerationAreaId,
    T3.Id   AS RegistrationPlanId,
    T3.PartnerId,
    T4.State,
    T4.StateId,
    T4.RegionId,
    T4.DistrictId,
    T4.CommunityId,
    T4.Region,
    T4.District,
    T4.Community,
    SUM(COALESCE(T2.EstimatedPopulation, 0)) AS EstimatedHouseholds,
    COUNT(T1.Id) AS RegisteredHouseholds,
    COUNT(DISTINCT T6.HouseholdId) AS ThirdPartyVerified,
    ROUND(
        CAST(COUNT(T1.Id) AS FLOAT) 
        / NULLIF(CAST(SUM(COALESCE(T2.EstimatedPopulation, 1)) AS FLOAT), 0) * 100,
        1
    ) AS RegistrationPercentage
FROM
    Households T1
    INNER JOIN EnumerationAreas T2 ON T1.EnumerationAreaId = T2.Id
    INNER JOIN RegistrationPlanDistricts T7 ON T2.RegistrationPlanDistrictId = T7.Id
    INNER JOIN RegistrationPlanStates T8 ON T7.RegistrationPlanStateId = T8.Id
    INNER JOIN RegistrationPlans T3 ON T8.RegistrationPlanId = T3.Id
    INNER JOIN GeoViewCommunity T4 ON T1.CommunityId = T4.CommunityId
    LEFT JOIN ThirdPartySampleDetails T6 ON T1.Id = T6.HouseholdId
GROUP BY
    T3.Name,
    T2.Name,
    T3.PartnerId,
    T4.State,
    T4.Region,
    T4.District,
    T4.Community,
    T4.CommunityId,
    T4.StateId,
    T4.RegionId,
    T4.DistrictId,
    T2.Id,
    T3.Id;
GO
/****** Object:  View [dbo].[HouseholdsProfileByGeolocationView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdsProfileByGeolocationView]
AS
        SELECT
                T2.State,
                T2.Region,
                T2.District,
                T2.Community,
                COUNT(DISTINCT T1.Id) AS RegisteredHouseholds,
                COUNT(T3.Id) AS HouseholdMembers,
                SUM(CASE WHEN T4.Code = 'Male' THEN 1 ELSE 0 END) AS MaleCount,
                SUM(CASE WHEN T4.Code = 'Female' THEN 1 ELSE 0 END) AS FemaleCount
        FROM
                Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId = T2.CommunityId
                INNER JOIN HouseholdMembers T3 ON T1.Id = T3.HouseholdId
                INNER JOIN SystemCodeDetailView T4 ON T3.SexId = T4.Id
        GROUP BY 
    T2.State, 
    T2.Region, 
    T2.District, 
    T2.Community;
GO
/****** Object:  View [dbo].[BeneficiaryPaymentsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[BeneficiaryPaymentsView]
AS
        SELECT t1.Id AS EnrolmentId, t3.Id AS HouseholdId, t3.Srn, t2.FirstName, t2.MiddleName, t3.LastName, t2.FourthName, t2.BeneficiaryNo,
                t2.BenePhoneNumber, t2.EnrolmentDate, t2.RegistrationDate, T5.Code AS ProgrammeCode,
                t5.Name AS ProgrammeName, t6.PartnerName, t1.Amount, t1.DateReceived AS PaymentDate, t7.Code AS BenefitType
        from HouseholdEnrolmentDetails t1
                INNER JOIN HouseholdEnrolments t2 ON t1.HouseholdEnrolmentId = t2.Id
                INNER JOIN Households t3 ON t2.HouseholdId = t3.Id
                INNER JOIN SystemCodeDetails t4 on t2.EnrolmentStatusId = t4.Id
                INNER JOIN PartnerProgrammes t5 on t2.ProgrammeId = t5.Id
                INNER JOIN SystemCodeDetails t7 on t1.BenefitTypeId = t7.Id
                INNER JOIN Partners t6 on t5.PartnerId = t6.Id
GO
/****** Object:  View [dbo].[ClusterDistrictsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.ClusterDistrictsView source

-- dbo.ClusterDistrictsView source

CREATE   OR ALTER   VIEW [dbo].[ClusterDistrictsView] AS
SELECT DISTINCT
    c.Id AS ClusterId,
    d.Id AS DistrictId,
    d.Code AS DistrictCode,
    d.Name AS DistrictName,
    d.OtherName AS DistrictOtherName,
    d.RegionId AS RegionId,
    r.Name AS RegionName,
    s.Id AS StateId,
    s.Name AS StateName,
    COUNT(com.Id) AS NumberOfCommunities
FROM
    Clusters AS c
LEFT JOIN
    ClusterCommunities AS cc ON cc.ClusterId = c.Id
LEFT JOIN
    Communities AS com ON com.Id = cc.CommunityId
LEFT JOIN
    Districts AS d ON d.Id = com.DistrictId
LEFT JOIN
	Regions As r ON r.Id = d.RegionId
LEFT JOIN
	States AS s ON s.Id = r.StateId
WHERE
	d.Id IS NOT NULL
GROUP BY
    c.Id,
    d.Id,
    d.Code,
    d.Name,
    d.OtherName,
    d.RegionId,
    r.Name,
    s.Id,
	s.Name;
GO
/****** Object:  View [dbo].[ClustersEnumerationTeamDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[ClustersEnumerationTeamDashboardView]
AS
SELECT 
    TM.TeamName,
    TM.Id AS TeamId,
    EA.Id AS EnumerationAreaId,

    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(DISTINCT ETM.Id) AS TotalTeamMembers,
    COUNT(HHM.Id) AS TotalPopulation,
    ISNULL(
        CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0), 
        0
    ) AS AverageHouseholdSize,

    ISNULL(
        DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 
        0
    ) AS SurveyDays,

    ISNULL(
        CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / NULLIF(
            DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 
        0), 
        0
    ) AS AverageHouseholdsPerDay

FROM EnumerationTeams TM
INNER JOIN EnumerationTeamAreas TMA 
    ON TM.Id = TMA.EnumerationTeamId
INNER JOIN EnumerationAreas EA 
    ON TMA.EnumerationAreaId = EA.Id
LEFT JOIN EnumerationTeamMembers ETM 
    ON TM.Id = ETM.TeamId
LEFT JOIN Households HH 
    ON EA.Id = HH.EnumerationAreaId
LEFT JOIN HouseholdMembers HHM 
    ON HH.Id = HHM.HouseholdId
GROUP BY 
    TM.TeamName, 
    TM.Id, 
    EA.Id;

GO
/****** Object:  View [dbo].[ClustersEnumerationTeamMembersDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   OR ALTER   VIEW [dbo].[ClustersEnumerationTeamMembersDashboardView]
AS
SELECT 
    ETM.EnumeratorId,
    CONCAT(ENM.FirstName, ' ', ENM.MiddleName, ' ', ENM.LastName) AS EnumeratorName,
    TM.Id AS TeamId,

    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(HHM.Id) AS TotalPopulation,

    ISNULL(
        CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0), 
        0
    ) AS AverageHouseholdSize,

    ISNULL(
        DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 
        0
    ) AS SurveyDays,

    ISNULL(
        CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / NULLIF(
            DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 
        0), 
        0
    ) AS AverageHouseholdsPerDay

FROM EnumerationTeamMembers ETM
INNER JOIN EnumerationTeams TM  ON ETM.TeamId = TM.Id
INNER JOIN Enumerators ENM   ON ETM.EnumeratorId = ENM.Id
INNER JOIN EnumerationTeamAreas TMA ON TM.Id = TMA.EnumerationTeamId
INNER JOIN EnumerationAreas EA  ON TMA.EnumerationAreaId = EA.Id
LEFT JOIN Households HH  ON ENM.Id = HH.EnumeratorId
LEFT JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId

GROUP BY 
    ETM.EnumeratorId,
    ENM.FirstName, 
    ENM.MiddleName, 
    ENM.LastName, 
    TM.Id;

GO
/****** Object:  View [dbo].[ClustersEnumeratorsDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ClustersEnumeratorsDashboardView]
AS
SELECT 
    EN.ID AS EnumeratorId,
    CONCAT(EN.FirstName, ' ', EN.MiddleName, ' ', EN.LastName) AS EnumeratorName,
    COUNT(DISTINCT HH.Id) AS TotalHouseholds,
    COUNT(HHM.Id) AS TotalPopulation,
    CAST(COUNT(HHM.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT HH.Id), 0) AS AverageHouseholdSize,
    DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1 AS SurveyDays,
    CAST(COUNT(DISTINCT HH.Id) AS FLOAT) / 
        NULLIF(DATEDIFF(DAY, MIN(HH.SurveyDate), MAX(HH.SurveyDate)) + 1, 0) AS AverageHouseholdsPerDay
FROM EnumerationTeamMembers ETM
INNER JOIN EnumerationTeams ET ON ETM.TeamId = ET.Id
INNER JOIN Enumerators EN ON ETM.EnumeratorId = EN.Id
INNER JOIN EnumerationTeamAreas ETA ON ET.Id = ETA.EnumerationTeamId
INNER JOIN EnumerationAreas EA ON ETA.EnumerationAreaId = EA.Id
INNER JOIN Households HH ON EA.Id = HH.EnumerationAreaId
INNER JOIN HouseholdMembers HHM ON HH.Id = HHM.HouseholdId
WHERE HH.SurveyDate IS NOT NULL
GROUP BY EN.Id, EN.FirstName, EN.MiddleName, EN.LastName
GO
/****** Object:  View [dbo].[ClustersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.ClustersView source

CREATE   OR ALTER   VIEW [dbo].[ClustersView] AS
SELECT
	c.Id,
	c.ClusterName,
	c.StatusId,
	c.CreatedOn,
	c.CreatedById,
	c.ModifiedOn,
	c.ModifiedById,
	COUNT(DISTINCT com.DistrictId) AS NumberOfDistricts,
	COUNT(com.Id) AS NumberOfCommunities
FROM
	Clusters AS c
LEFT JOIN ClusterCommunities AS cc ON cc.ClusterId = c.Id
LEFT JOIN Communities AS com ON com.Id = cc.CommunityId
GROUP BY
	c.Id,
	c.ClusterName,
	c.StatusId,
	c.CreatedOn,
	c.CreatedById,
	c.ModifiedOn,
	c.ModifiedById;
GO
/****** Object:  View [dbo].[CrfHouseholdsMembersWithoutExceptions]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[CrfHouseholdsMembersWithoutExceptions]
AS
        SELECT T2.*
        FROM CrfHouseholds t1
                INNER JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey
                LEFT JOIN DataValidationExceptions T3 ON t3.CrfHouseholdId = t1.id
                LEFT JOIN DataValidationExceptions T4 ON t4.CrfHouseholdMemberId = t2.id
        WHERE t3.CrfHouseholdId IS NULL AND t4.CrfHouseholdMemberId IS NULL;

GO
/****** Object:  View [dbo].[DataRequestDetailsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[DataRequestDetailsView]
AS


        SELECT T1.DataField, T1.DataOperator, T1.DataRequestId, T1.DataValueOne, T1.DataValueTwo
        FROM DataRequestDetails T1
                INNER JOIN DataRequests T2 ON T1.DataRequestID = T2.id
GO
/****** Object:  View [dbo].[EnumerationTeamUsersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[EnumerationTeamUsersView]
AS
SELECT 
     T1.Id, 
    T1.PartnerId,
    T3.PartnerName,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.Username,
    T1.PhoneNumber,
    T1.Email,
    T1.RoleId,
    T1.UserTypeId AS AccessTypeId,
    T1.CreatedOn,
    T1.CreatedById,
    T2.Name AS RoleName,
    T1.ExpiryDate,
    T1.LastActivityDate,
       CAST(CASE WHEN T1.IsActive = 1 THEN 1 ELSE 0 END AS BIT) AS IsActive
FROM Enumerators T1
INNER JOIN AspNetRoles T2 ON T1.RoleId = T2.Id
LEFT JOIN Partners T3 ON T1.PartnerId = T3.Id

UNION ALL

SELECT 
     T3.Id, 
    T3.PartnerId,
    T4.PartnerName,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.Email AS Username,
    T1.PhoneNumber,
    T1.Email,
    T1.RoleId,
    0 AS AccessTypeId,
    T1.CreatedOn,
    T1.CreatedById,
    T2.Name AS RoleName,
    T1.ExpiryDate,
    T1.LastActivityDate,
      CAST(CASE WHEN T1.IsActive = 1 THEN 1 ELSE 0 END AS BIT) AS IsActive
FROM AspNetUsers T1
INNER JOIN AspNetRoles T2 ON T1.RoleId = T2.Id
INNER JOIN PartnerUsers T3 ON T1.Id = T3.UserId
INNER JOIN Partners T4 ON T3.PartnerId = T4.Id
WHERE T2.Name ='Outreach Officer'

GO
/****** Object:  View [dbo].[EnumeratorHouseholdSizeSummary]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW  [dbo].[EnumeratorHouseholdSizeSummary]
AS
        SELECT t2.Id,
                CONCAT(t2.FirstName, ' ', t2.MiddleName, ' ', t2.LastName) AS EnumeratorName,
                t4.Id AS PartnerId,
                t4.PartnerName,
                COUNT(t1.Id) AS TotalHouseholds,
                COUNT(t3.Id) AS TotalHouseholdMembers,
                ROUND(COUNT(t3.Id) / COUNT(t1.Id), 0) AS AverageHouseholdSize
        FROM Households t1
                INNER JOIN Enumerators t2 ON t1.EnumeratorId = t2.Id
                INNER JOIN HouseholdMembers t3 ON t1.Id = t3.HouseholdId
                INNER JOIN Partners t4 ON t2.PartnerId = t4.Id
        GROUP BY t2.Id, t2.FirstName, t2.MiddleName, t2.LastName, t4.Id, t4.PartnerName

GO
/****** Object:  View [dbo].[EnumeratorsHouseholdRegistrationView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[EnumeratorsHouseholdRegistrationView] AS
WITH AggregatedData AS (
    SELECT 
        CONCAT(T2.FirstName, ' ', ISNULL(T2.MiddleName, ''), ' ', T2.LastName) AS EnumeratorName,
        COUNT(T1.Id) AS TotalHouseholds
    FROM Households T1
    INNER JOIN Enumerators T2 ON T1.EnumeratorId = T2.Id
    LEFT JOIN Enumerators T4 ON T1.SupervisorId = T2.Id
    GROUP BY T2.FirstName,T2.MiddleName,T2.LastName, T4.FirstName,T4.MiddleName,T4.LastName
)
SELECT DISTINCT
    EnumeratorName
FROM AggregatedData;

GO
/****** Object:  View [dbo].[EnumeratorStats]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[EnumeratorStats]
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
/****** Object:  View [dbo].[EnumeratorStatsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[EnumeratorStatsView]
AS
 SELECT
    COUNT(t2.Id) AS Count,
    t3.Username,
    t3.FirstName,
    t3.MiddleName,
    t3.LastName,
    CONCAT(t3.FirstName, ' ', t3.MiddleName, ' ', t3.LastName) AS FullName,
    t2.CreatedOn,
   DATEDIFF(MINUTE, MIN(t2.RegistrationStartTime), MAX(t2.RegistrationEndTime)) AS TimeSpan,
    t2.DistrictId,
    t2.EnumerationAreaId,
    t5.Name AS EnumerationAreaName,
    t6.Name AS RoleName,
    t6.Id AS RoleId

FROM EnumerationTeamMembers t1
INNER JOIN Enumerators t3 ON t1.EnumeratorId = t3.Id
INNER JOIN Households t2 ON t2.EnumeratorId = t3.Id
INNER JOIN EnumerationAreas t5 ON t5.Id = t2.EnumerationAreaId
LEFT JOIN AspNetRoles t6 ON t3.RoleId = t6.Id 
WHERE t2.TypeId = 1
GROUP BY
    t3.Username,
    t3.FirstName,
    t3.MiddleName,
    t3.LastName,
    t2.CreatedOn,
    t2.DistrictId,
    t2.EnumerationAreaId,
    t6.Name,
    t5.Name,
    t6.Id
GO
/****** Object:  View [dbo].[HouseholdAssetDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdAssetDataRequestView]
AS
        SELECT T1.Id, T2.Code as AssetCode,
                T1.HouseholdId,
                T1.AssetNumber,
                T3.Code as AssetTypeCode
        FROM HouseholdAssets t1
                INNER JOIN SystemCodeDetails T2 ON T2.Id = T1.AssetId
                INNER JOIN SystemCodes T3 ON T1.AssetTypeId = T3.Id;
GO
/****** Object:  View [dbo].[HouseholdMembersWithAgeView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW [dbo].[HouseholdMembersWithAgeView]
AS
    SELECT T1.*,
        CASE 
    WHEN (MONTH(T2.SurveyDate) > MONTH(T1.DateOfBirth) OR (MONTH(T2.SurveyDate) = MONTH(T1.DateOfBirth)) AND DAY(T2.SurveyDate) >= DAY(T1.DateOfBirth))
    THEN DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate)
    ELSE DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) - 1
    END Age, T2.SurveyDate
    FROM HouseholdMembers T1
        LEFT JOIN Households T2 on T1.HouseholdId = T2.Id
GO
/****** Object:  View [dbo].[HouseholdMonthsAwayView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdMonthsAwayView]
AS
        SELECT
                T1.Id,
                T1.HouseholdId,
                T2.Description AS MonthAway
        FROM HouseholdMonthsAway T1
                JOIN SystemCodeDetails T2 ON T2.Id = T1.MonthId
        GROUP BY T1.Id,T1.HouseholdId,t2.[Description]
GO
/****** Object:  View [dbo].[HouseholdServicesDataRequestView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.household_services_view source

CREATE   OR ALTER   VIEW [dbo].[HouseholdServicesDataRequestView]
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
/****** Object:  View [dbo].[HouseholdTrackingNumbersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   OR ALTER   VIEW  [dbo].[HouseholdTrackingNumbersView]
AS
SELECT 
    COUNT(T1.Id) AS TotalTrackingNo,
    COUNT(CASE WHEN T2.TrackingDetailId IS NOT NULL THEN 1 END) AS UsedTrackingNo,
    COUNT(CASE WHEN T2.TrackingDetailId IS NULL THEN 1 END) AS UnusedTrackingNo
FROM RegistrationTrackingDetails T1
LEFT JOIN Households T2 ON T1.Id = T2.TrackingDetailId;
GO
/****** Object:  View [dbo].[HouseholdWelfareScoreWeightsConstantsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[HouseholdWelfareScoreWeightsConstantsView]
AS
    SELECT T1.Weight, CategoryId, T3.Code ConstantCode
    FROM HWSWeights T1
        INNER JOIN HWSConstants  T2 ON T1.HWSConstantId=T2.Id
        INNER JOIN SystemCodeDetails  T3 ON T2.PMTParameterId=T3.Id
GO
/****** Object:  View [dbo].[LatestDevicePositionsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[LatestDevicePositionsView]
AS

        WITH
                LatestPositions
                AS
                (
                        SELECT
                                T1.Id,
                                T1. DeviceId,
                                T1. EnumeratorId,
                                Longitude,
                                Latitude,
                                Altitude,
                                Accuracy,
                                IsOnline,
                                DeviceTime,
                                ROW_NUMBER() OVER (PARTITION BY EnumeratorId ORDER BY DeviceTime DESC) AS RowNum
                        FROM DevicePositions T1
                )
        SELECT T1.*, T2.SerialNumber, T2.Name DeviceName, T2.IsActive IsActiveDevice, T3.FirstName, T3.MiddleName, T3.LastName, T3.IdNumber, T3.Username, T3.PhoneNumber, T3.Email
        FROM LatestPositions T1
                INNER JOIN Devices T2 ON T1.DeviceId = T2.Id
                INNER JOIN Enumerators T3 ON T1.EnumeratorId = T3.Id
        WHERE RowNum = 1;

GO
/****** Object:  View [dbo].[RegistrationPlanClustersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[RegistrationPlanClustersView] AS
SELECT 
    rpc.Id                AS PlanClusterId,
    c.Id                  AS ClusterId,
    rpc.RegistrationPlanId AS RegistrationPlanId,
    c.ClusterName,
    rpc.StartDate,
    rpc.EndDate,
    s.Description         AS Status,
    qa.QAStartDate,
    DATEADD(DAY, CEILING(DATEDIFF(DAY, rp.StartDate, rp.EndDate) * 0.1), qa.QAStartDate) AS QAEndDate
FROM RegistrationPlanClusters rpc
INNER JOIN RegistrationPlans rp 
    ON rpc.RegistrationPlanId = rp.Id
INNER JOIN Clusters c 
    ON rpc.ClusterId = c.Id
INNER JOIN SystemCodeDetails s 
    ON rpc.StatusId = s.Id
OUTER APPLY (
    SELECT MIN(ea.QAStartDate) AS QAStartDate
    FROM RegistrationPlanStates rps
    INNER JOIN RegistrationPlanDistricts rpd 
        ON rps.Id = rpd.RegistrationPlanStateId
    INNER JOIN EnumerationAreas ea 
        ON rpd.Id = ea.RegistrationPlanDistrictId
    INNER JOIN EnumerationAreaCommunities eac 
        ON ea.Id = eac.EnumerationAreaId
    INNER JOIN ClusterCommunities cc 
        ON eac.ClusterCommunityId = cc.Id
    WHERE rps.RegistrationPlanId = rp.Id
      AND cc.ClusterId = c.Id
      AND ea.QAStartDate IS NOT NULL
) qa;
GO
/****** Object:  View [dbo].[RegistrationPlanDistrictsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- dbo.RegistrationPlanDistrictsView source

CREATE   OR ALTER   VIEW [dbo].[RegistrationPlanDistrictsView] AS

SELECT 
    s.Id AS StateId,
    s.Name AS StateName,
    r.Id AS RegionId,
    r.Name AS RegionName,
    d.Id AS DistrictId,
    d.Name AS DistrictName,
	pd.RegistrationPlanStateId,
    pd.Id AS RegistrationPlanDistrictId,
    ps.RegistrationPlanId,
    ISNULL(pd.StartDate, NULL) AS StartDate,
    ISNULL(pd.EndDate, NULL) AS EndDate,
    MIN(ea.QAStartDate) AS QAStartDate,  -- Add minimum QAStartDate
    MAX(ea.QAEndDate) AS QAEndDate,      -- Add maximum QAEndDate
    CASE
        WHEN GETDATE() BETWEEN pd.StartDate AND pd.EndDate THEN 'Registration'
        WHEN GETDATE() < pd.StartDate THEN 'Planning'
        WHEN GETDATE() > pd.EndDate AND GETDATE() BETWEEN MIN(ea.QAStartDate) AND MAX(ea.QAEndDate) THEN 'QA Ongoing'
        ELSE '' -- Optional: handle unexpected cases
    END AS RegistrationStatus,
    pd.CreatedById,
    CONCAT(
        ISNULL(u.FirstName, ''), ' ',
        ISNULL(u.MiddleName, ''), ' ',
        ISNULL(u.LastName, ''), ' ',
        ISNULL(u.FourthName, '')
    ) AS CreatedByName,
    pd.CreatedOn,
    scd.Code AS Status,
    sca.Code AS Approval,
    ISNULL(SUM(ea.EstimatedPopulation), 0) AS TotalPopulation,
    pd.HouseholdPopulation,
    -- District Plan Changes
    ISNULL(SUM(CASE WHEN scdpc.Code = 'Pending Approval' THEN 1 ELSE 0 END), 0) AS PendingDistrictPlanChanges,
    ISNULL(SUM(CASE WHEN scdpc.Code = 'Approved' THEN 1 ELSE 0 END), 0) AS ApprovedDistrictPlanChanges,

    -- QA District Plan Changes
    ISNULL(SUM(CASE WHEN scqapc.Code = 'Pending Approval' THEN 1 ELSE 0 END), 0) AS PendingQADistrictPlanChanges,
    ISNULL(SUM(CASE WHEN scqapc.Code = 'Approved' THEN 1 ELSE 0 END), 0) AS ApprovedQADistrictPlanChanges
FROM RegistrationPlanDistricts pd
JOIN Districts d ON pd.DistrictId = d.Id
JOIN Regions r ON d.RegionId = r.Id
JOIN States s ON r.StateId = s.Id
JOIN RegistrationPlanStates ps ON ps.StateId = s.Id
LEFT JOIN SystemCodeDetails scd ON pd.StatusId = scd.Id
LEFT JOIN SystemCodeDetails sca ON pd.ApprovalId = sca.Id
LEFT JOIN EnumerationAreas ea ON ea.RegistrationPlanDistrictId = pd.Id
LEFT JOIN AspNetUsers u ON pd.CreatedById = u.Id
-- District Plan Changes (ApprovalId → SystemCodeDetails)
LEFT JOIN DistrictPlanChanges dpc ON dpc.RegistrationPlanDistrictId = pd.Id
LEFT JOIN SystemCodeDetails scdpc ON dpc.ApprovalStatusId = scdpc.Id

-- QA District Plan Changes
LEFT JOIN DistrictPlanQAChanges qadpc ON qadpc.RegistrationPlanDistrictId = pd.Id
LEFT JOIN SystemCodeDetails scqapc ON qadpc.ApprovalStatusId = scqapc.Id
GROUP BY 
    s.Id, s.Name,
    r.Id, r.Name,
    d.Id, d.Name,
	pd.RegistrationPlanStateId,
    pd.Id,
    ps.RegistrationPlanId,
    pd.StartDate, 
    pd.EndDate, 
    pd.CreatedById, 
    pd.CreatedOn,
    CONCAT(
        ISNULL(u.FirstName, ''), ' ',
        ISNULL(u.MiddleName, ''), ' ',
        ISNULL(u.LastName, ''), ' ',
        ISNULL(u.FourthName, '')
    ),
    scd.Code,
    sca.Code,
    pd.HouseholdPopulation;
GO
/****** Object:  View [dbo].[SupervisorStatsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[SupervisorStatsView]
AS
        SELECT
                COUNT(t2.Id) AS Count,
                t1.Username,
                t1.FirstName,
                t1.MiddleName,
                t1.LastName,
                CONCAT(t1.FirstName, ' ', t1.MiddleName, ' ', t1.LastName) AS FullName,
                t2.CreatedOn,
                t2.DistrictId,
                COUNT(T2.Id) AS TotalHouseholds,
                t2.SupervisorId
        FROM
                Enumerators t1
                INNER JOIN Households t2 ON t2.SupervisorId = t1.id
        WHERE
    t2.TypeId = 1
        GROUP BY
    t1.Username,
    t1.FirstName,
    t1.MiddleName,
    t1.LastName,
    t2.CreatedOn,
    t2.DistrictId,
    t2.SupervisorId;

GO
/****** Object:  View [dbo].[ThirdPartyClustersEnumerationTeamDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClustersEnumerationTeamDashboardView] AS
SELECT 
    TM.TeamName,
    TM.Id AS TeamId,
    EA.Id AS EnumerationAreaId,
    EA.QAPartnerId AS PartnerId,
    RPS.RegistrationPlanId,
    ISNULL(COUNT(DISTINCT TPSDs.Id), 0) AS TotalSampledHouseholds,
    ISNULL(COUNT(DISTINCT TPHs.Id), 0) AS TotalRegisteredHouseholds,
    ISNULL(COUNT(DISTINCT ETM.Id), 0) AS TotalTeamMembers,
    ISNULL(COUNT(TPHMs.Id), 0) AS TotalPopulation,
    ISNULL(CAST(COUNT(TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0), 0) AS AverageHouseholdSize,
    ISNULL(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0) AS SurveyDays,
    ISNULL(CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0), 0) AS AverageHouseholdsPerDay
FROM EnumerationTeams TM
INNER JOIN EnumerationTeamAreas TMA ON TM.Id = TMA.EnumerationTeamId
INNER JOIN EnumerationAreas EA ON TMA.EnumerationAreaId = EA.Id
LEFT JOIN EnumerationTeamMembers ETM ON TM.Id = ETM.TeamId
LEFT JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
LEFT JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
LEFT JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
LEFT JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
GROUP BY TM.TeamName, TM.Id, EA.Id, EA.QAPartnerId, RPS.RegistrationPlanId
GO
/****** Object:  View [dbo].[ThirdPartyClustersEnumerationTeamMembersDashboardView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyClustersEnumerationTeamMembersDashboardView] AS
SELECT 
    ETM.EnumeratorId,
    CONCAT(ENM.FirstName, ' ', ENM.MiddleName, ' ', ENM.LastName) AS EnumeratorName,
    TM.Id AS TeamId,
    EA.QAPartnerId AS PartnerId,
    RPS.RegistrationPlanId,
    ISNULL(COUNT(DISTINCT TPSDs.Id), 0) AS TotalSampledHouseholds,
    ISNULL(COUNT(DISTINCT TPHs.Id), 0) AS TotalRegisteredHouseholds,
    ISNULL(COUNT(TPHMs.Id), 0) AS TotalPopulation,
    ISNULL(CAST(COUNT(TPHMs.Id) AS FLOAT) / NULLIF(COUNT(DISTINCT TPHs.Id), 0), 0) AS AverageHouseholdSize,
    ISNULL(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0) AS SurveyDays,
    ISNULL(CAST(COUNT(DISTINCT TPHs.Id) AS FLOAT) / NULLIF(DATEDIFF(DAY, MIN(TPHs.SurveyDate), MAX(TPHs.SurveyDate)) + 1, 0), 0) AS AverageHouseholdsPerDay
FROM EnumerationTeamMembers ETM
INNER JOIN Enumerators ENM ON ETM.EnumeratorId = ENM.Id
INNER JOIN EnumerationTeams TM ON ETM.TeamId = TM.Id
INNER JOIN EnumerationTeamAreas TMA ON TM.Id = TMA.EnumerationTeamId
INNER JOIN EnumerationAreas EA ON TMA.EnumerationAreaId = EA.Id
LEFT JOIN RegistrationPlanDistricts RPDs ON EA.RegistrationPlanDistrictId = RPDs.Id
LEFT JOIN RegistrationPlanStates RPS ON RPDs.RegistrationPlanStateId = RPS.Id
LEFT JOIN ThirdPartySampleHeaders TPSHs ON EA.Id = TPSHs.EnumerationAreaId
LEFT JOIN ThirdPartySampleDetails TPSDs ON TPSDs.HeaderId = TPSHs.Id AND TPSDs.EnumerationTeamMemberId = ETM.Id
LEFT JOIN ThirdPartyHouseholds TPHs ON TPHs.ThirdPartySampleDetailId = TPSDs.Id
LEFT JOIN ThirdPartyHouseholdMembers TPHMs ON TPHs.Id = TPHMs.HouseholdId
GROUP BY ETM.EnumeratorId, ENM.FirstName, ENM.MiddleName, ENM.LastName, TM.Id, EA.QAPartnerId, RPS.RegistrationPlanId
GO
/****** Object:  View [dbo].[ThirdPartyEnumeratorStatisticsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[ThirdPartyEnumeratorStatisticsView]
AS
        SELECT
                T2.Id,
                CONCAT(' ', T2.FirstName,' ', T2.MiddleName,' ',  T2.LastName) AS FullName,
                T2.Username,
                T2.IdNumber AS NationalIdNo,
                T2.PhoneNumber,
                T2.Email,
                COUNT(T1.Id) AS RegisteredHouseholds,
                T3.PartnerName
        FROM
                ThirdPartyHouseholds T1
                INNER JOIN
                Enumerators T2 ON T1.EnumeratorId = T2.Id
                INNER JOIN Partners T3 ON T2.PartnerId = T3.Id
        WHERE 
T2.PartnerId IS NOT NULL
        GROUP BY T2.Id, T2.FirstName, T2.MiddleName, T2.LastName, T2.Username, T2.IdNumber, T2.PhoneNumber, T2.Email, T3.PartnerName
GO
/****** Object:  View [dbo].[ThirdPartyHouseholdMembersWithAgeView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ThirdPartyHouseholdMembersWithAgeView]
AS
    SELECT T1.*,
        CASE 
    WHEN (MONTH(T2.SurveyDate) > MONTH(T1.DateOfBirth) OR (MONTH(T2.SurveyDate) = MONTH(T1.DateOfBirth)) AND DAY(T2.SurveyDate) >= DAY(T1.DateOfBirth))
    THEN DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate)
    ELSE DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) - 1
    END Age, T2.SurveyDate
    FROM ThirdPartyHouseholdMembers T1
        LEFT JOIN ThirdPartyHouseholds T2 on T1.HouseholdId = T2.Id
GO
/****** Object:  View [dbo].[UnAssignedDevicesView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   OR ALTER   VIEW [dbo].[UnAssignedDevicesView]
AS
        SELECT Distinct
                T2.Id,
                T1.Name AS DisplayName,
                T1.SerialNumber,
                T1.IsActive,
                T1.Blacklisted,
                T1.TypeId,
                T4.StatusId,
                T4.[Description] [Status],
                T6.[Description] [Type]
        FROM Devices T1
                INNER JOIN Devices T2 ON T1.Id = T2.Id
                LEFT JOIN (
            SELECT T4.Id, T4.DeviceId, T5.[Description], T4.StatusId
                from EnumeratorDevices T4
               INNER JOIN SystemCodeDetails T5 ON T4.StatusId = T5.Id AND T5.Code = 'Assigned' ) T4 ON T2.Id = T4.DeviceId
                INNER JOIN SystemCodeDetails T6 ON T1.TypeId = T6.Id
        WHERE   T1.Blacklisted = 0 AND T1.IsActive = 1 AND T4.Id IS NULL 
GO
/****** Object:  View [dbo].[UserGroupView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.user_group_view source

CREATE   OR ALTER   VIEW  [dbo].[UserGroupView]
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
/****** Object:  View [dbo].[ValidCrfHouseholdMembersView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ValidCrfHouseholdMembersView]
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
/****** Object:  View [dbo].[ValidCrfHouseholdsView]    Script Date: 9/18/2025 2:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   OR ALTER   VIEW [dbo].[ValidCrfHouseholdsView]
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
