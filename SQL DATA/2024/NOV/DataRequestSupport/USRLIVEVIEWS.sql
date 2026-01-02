USE [USRMISLIVE]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   VIEW [dbo].[HouseholdIncomeView]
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

CREATE   VIEW [dbo].[HouseholdAssetView]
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

CREATE   VIEW [dbo].[HouseholdServicesView]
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

CREATE   VIEW [dbo].[SystemCodeDetailView]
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

CREATE   VIEW [dbo].[GEOVIEW]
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




CREATE   VIEW [dbo].[HouseholdDataView]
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
    HouseOwnershipOther,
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
    LandOwnershipOther as OtherLandTenure,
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
    c41.[Description] As WaterSourceTime,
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
  SELECT CONCAT(x.Srn+'/', t1.SerialNumber) AS SerialNumber,
    x.Srn,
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

CREATE   VIEW [dbo].[NationalStatsView]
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

CREATE   VIEW [dbo].[RegistrationPeriodCentresView]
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
-- public.geo_view_community source

CREATE   VIEW  [dbo].[GeoViewCommunity]
AS
  SELECT DISTINCT t4.name AS state,
    t2.name AS Region,
    t2.name AS District,
    t2.id AS DistrictId,
    t4.id AS StateId,
    t3.id AS RegionId,
    t4.code AS StateCode,
    t3.code AS RegionCode,
    t3.code AS DistrictCode,
    t1.name AS Community,
    t1.id AS CommunityId
  FROM Communities t1
    INNER JOIN Districts t2 ON T1.DistrictId = t2.Id
    INNER JOIN Regions t3 ON t2.RegionId = t3.Id
    INNER JOIN States t4 ON t3.StateId = t4.Id;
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
CREATE   view [dbo].[DataRequestHouseholdsView]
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

CREATE   VIEW  [dbo].[MembersFingerPrintsView]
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
CREATE   VIEW [dbo].[BeneficiaryEnrolmentView]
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
CREATE     VIEW [dbo].[HouseholdIncomeDataRequestView]
AS
  SELECT T1.HouseholdId, T2.Code as IncomeType
  FROM HouseholdIncomes t1
    JOIN SystemCodeDetailView t2 ON t2.Id = t1.IncomeTypeId
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE      VIEW [dbo].[HouseholdMembersDataRequestView]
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
CREATE   VIEW [dbo].[DataSharingFormatView]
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
CREATE   VIEW [dbo].[PartnerDataTypeView]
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
-- public.crf_household_exception_view source

CREATE   VIEW [dbo].[CRFHouseholdExceptionView]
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

CREATE         VIEW [dbo].[CRFHouseholdExceptionSummaryView]
AS

  SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
  FROM CRFHouseholdExceptionView
  GROUP BY ImportId,RuleId,[Exception] 

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- public.crf_household_member_exception_view source

CREATE   VIEW [dbo].[CRFHouseholdMemberExceptionView]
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


CREATE       VIEW [dbo].[CrfHouseholdMemberExceptionSummaryView]
AS

  SELECT COUNT(1) as AffectedRecords, ImportId, RuleId, [Exception]
  FROM CrfHouseholdMemberExceptionView
  GROUP BY ImportId,RuleId,[Exception] 

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   VIEW  [dbo].[CVListDetailView]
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
CREATE   VIEW [dbo].[CrfHouseholdsMembersWithoutExceptions]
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

create      VIEW [dbo].[DataRequestDetailsView]
AS


  SELECT T1.DataField, T1.DataOperator, T1.DataRequestId, T1.DataValueOne, T1.DataValueTwo
  FROM DataRequestDetails T1
    INNER JOIN DataRequests T2 ON T1.DataRequestID = T2.id
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[EnumeratorsHouseholdRegistrationView]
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

CREATE   VIEW [dbo].[EnumeratorStats]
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
-- public.enumerator_stats_view source

CREATE   VIEW [dbo].[EnumeratorStatsView]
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

CREATE     VIEW [dbo].[HouseholdAssetDataRequestView]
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

CREATE   VIEW [dbo].[HouseholdMonthsAwayView]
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
-- public.household_services_view source

CREATE     VIEW [dbo].[HouseholdServicesDataRequestView]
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
-- public.user_group_view source

CREATE   VIEW  [dbo].[UserGroupView]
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
create        VIEW [dbo].[ValidCrfHouseholdMembersView]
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
CREATE      VIEW [dbo].[ValidCrfHouseholdsView]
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
