USE [USRMISV4]
GO

/****** Object:  StoredProcedure [dbo].[AddEditImportCRFHouseholds]    Script Date: 24/07/2025 09:56:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




ALTER    PROC [dbo].[AddEditImportCRFHouseholds]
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
SELECT @StatusId =  T1.Id from SystemCodeDetailView T1 WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail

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


    IF NOT EXISTS(SELECT 1 FROM  ScopeDataImports WHERE FileTypeId = @FileTypeId)
    BEGIN
        INSERT INTO ScopeDataImports(FileTypeId,StatusId,CreatedById,CreatedOn,CRFVersion,Phase)
        SELECT @FileTypeId,@StatusId,@UserId,GetDate(),@CRFVersion,@Phase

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
        FROM  ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId

        SELECT @ScopeId = T1.Id from ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId
     END
	 

   SET @SystemCode ='Import Type';
   SET @SystemCodeDetail ='Households'
 IF EXISTS(SELECT 1 from SystemCodeDetailView T1 WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
    BEGIN

        DELETE T1 FROM DataValidationExceptions T1 
        INNER JOIN CrfHouseholds T2 ON T1.CrfHouseholdId = T2.Id
        WHERE T2.ScopeId=@ScopeId
        DELETE FROM CrfHouseholds WHERE ScopeId=@ScopeId
   END

     INSERT INTO CrfHouseholds (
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
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdId)
select 1,t1.Id  from CrfHouseholds t1 where ConsentGiven  is null
UNION
select 2,t1.Id  from CrfHouseholds t1 where UniqueIdType  is NULL
UNION
select 3,t1.Id  from CrfHouseholds t1 where UniqueIdType like '%Other%' and UniqueIdTypeOther  is null
UNION
select 4,t1.Id  from CrfHouseholds t1 where UniqueIdNo  is null
UNION
select 5,t1.Id  from CrfHouseholds t1 where state  is NULL
UNION
select 6,t1.Id  from CrfHouseholds t1 left join states t2 on t2.name =t1.state  where t2.id  is NULL
UNION
select 7,t1.Id  from CrfHouseholds t1 where district  is null
UNION
select 8,t1.Id  from CrfHouseholds t1 left join districts t2 on t2.name =t1.district  where t2.id  is null
UNION
select 9,t1.Id  from CrfHouseholds t1 where village  is null
UNION
select 11,t1.Id  from CrfHouseholds t1 where FirstName  is null
UNION
select 12,t1.Id  from CrfHouseholds t1 where SecondName  is null
UNION
select 13,t1.Id  from CrfHouseholds t1 where ThirdName  is null
UNION
select 14,t1.Id  from CrfHouseholds t1 where FourthName  is null
UNION
select 15,t1.Id  from CrfHouseholds t1 where  IsHouseholdMember  is null
UNION
select 16,t1.Id  from CrfHouseholds t1 where IsHouseholdMember ='No' and RelationshipOfApplicant is null
UNION
select 17,t1.Id  from CrfHouseholds t1 where IsHHHead  is null
UNION
select 18,t1.Id  from CrfHouseholds t1 where LEN(MainPhoneNo)<>12
UNION
select 19,t1.Id  from CrfHouseholds t1 where HasAlternativePhoneNo  is null
UNION
select 20,t1.Id  from CrfHouseholds t1 where HasAlternativePhoneNo='Yes' and LEN(AlternativePhoneNo)<>12
UNION
select 21,t1.Id  from CrfHouseholds t1 where HasAlternativePhoneNo='Yes' AND OnwerAlternativePhoneNo IS NULL
UNION
select 22,t1.Id  from CrfHouseholds t1 where  address is null
UNION
select 23,t1.Id  from CrfHouseholds t1 where GpsLocationLatitude  is null or GpsLocationLongitude  is null
UNION
select 24,t1.Id  from CrfHouseholds t1 where t1.NoOfMembersInHH  is null
UNION
select 25,t1.Id  from CrfHouseholds t1 where IsAResident  is null
UNION
select 26,t1.Id  from CrfHouseholds t1 where   IsAResident='Yes' and ResidentPeriod  is null
UNION
select 27,t1.Id  from CrfHouseholds t1 where  HHAnIdpHousehold  is null
UNION
select 30,t1.Id  from CrfHouseholds t1 where HHAnIdpHousehold='Yes' and HHInIdpCamp  is null
UNION
select 32,t1.Id  from CrfHouseholds t1 where t1.HHAnIdpHousehold='No' and  t1.HHInHostCommunity  is null
UNION
select 33,t1.Id  from CrfHouseholds t1 where t1.HHAnIdpHousehold='No' and  t1.HHReturnee  is null
UNION
select 35,t1.id  from CrfHouseholds t1 where  ReturneeFrom like '%Inside%' and ReturneeState is null
UNION
select 36,t1.Id  from CrfHouseholds t1 where  ReturneeFrom like '%Inside%' and ReturneeDistrict  is null
UNION
select 38,t1.Id  from CrfHouseholds t1 where  ReturneeCountry like '%Other%' and ReturneeCountryOther  is null
UNION
select 39,t1.Id  from CrfHouseholds t1 where HHAnIdpHousehold ='No' and HHReturnee ='No' and  RefugeeStatus  is null
UNION
select 41,t1.Id  from CrfHouseholds t1 where  RefugeesCountry='Other' and RefugeesCountryOther  is null
UNION
select 42,t1.Id  from CrfHouseholds t1 where MembersMove  is null
UNION
select 43,t1.Id  from CrfHouseholds t1 where MembersMove= 'Yes' and MovementMonths  is null
UNION
select 45,t1.Id  from CrfHouseholds t1 where HousingHousetype='Other' and t1.HousingHousetypeOther  is null
UNION
select 47,t1.Id  from CrfHouseholds t1  where HousingLivingArrangement='Other' and t1.HousingLivingArrangementOther  is null
UNION
select 49,t1.Id  from CrfHouseholds t1 where HousingDrinkingWaterSource like '%Other%' and HousingDrinkingWaterSourceOther is null
UNION
select 52,t1.Id  from CrfHouseholds t1  where HousingLightingSource='Other' and t1.HousingLightingSourceOther  is null
UNION
select 54,t1.Id  from CrfHouseholds t1  where HousingEnergyCooking='Other' and t1.HousingEnergyCookingOther  is null
UNION
select 55,t1.Id  from CrfHouseholds t1 where  HousingToiletPresent  is null
UNION
select 57,t1.Id  from CrfHouseholds t1  where HousingToiletType  ='Other' and t1.HousingToiletTypeOther  is null
UNION
select 58,t1.Id  from CrfHouseholds t1  where  HousingToiletPresent='Yes' and t1.HousingToiletSharedWithOtherHhs  is null
UNION
select 60,t1.Id  from CrfHouseholds t1  where HousingRooms is null
UNION
select 62,t1.Id  from CrfHouseholds t1  where t1.HousingRoofMaterial ='Other' and t1.HousingRoofMaterialOther  is null
UNION
select 64,t1.Id  from CrfHouseholds t1  where t1.HousingFloorMaterial ='Other' and t1.HousingFloorMaterialOther  is null
UNION
select 65,t1.Id  from CrfHouseholds t1  where t1.LivelihoodIncomeSources  is null
UNION
select 68,t1.Id from CrfHouseholds t1  where t1.LivelihoodEngageFishing  is null
UNION
select 69,t1.Id from CrfHouseholds t1  where t1.AccessToAgricLand  is null
UNION
select 70,t1.Id from CrfHouseholds t1  where t1.AccessToAgricLand='Yes' and AreaAgricLand is null 
UNION
select 66,t1.Id  from CrfHouseholds t1  where t1.LivelihoodMainIncomeSource ='Other' and t1.LivelihoodIncomeSourcesOther  is null
UNION
select 74,t1.Id  from CrfHouseholds t1  where  HHMembersOwnNonAgricLand  is null
UNION
select 75,t1.Id  from CrfHouseholds t1  where HHOwnRealEstate  is null
UNION
select 76,t1.Id  from CrfHouseholds t1  where RaiseLivestock  is null
UNION
select 77,t1.Id  from CrfHouseholds t1  where AccessToServicesPrimarySchoolNonQuranic  is null
UNION
select 78,t1.Id  from CrfHouseholds t1  where AccessToServicesPrimarySchoolQuranic  is null
UNION
select 79,t1.Id  from CrfHouseholds t1  where AccessToServicesTimeToReachHealthFacility  is null
UNION
select 80,t1.Id  from CrfHouseholds t1  where AccessToServicesDistanceHealthFacility  is null
UNION
select 81,t1.Id  from CrfHouseholds t1  where  TRY_CAST(AccessToServicesDistanceHealthFacility AS INT) >5 and AccessToServicesFreqMobileClinicVisits  is null
UNION
select 73,t1.Id  from CrfHouseholds t1  where t1.LandTenure  ='Other' and t1.LandTenureOther is null;


---INSERT WITH EXCPTION VALUES
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdId,ExceptionValue)
select 10,t1.Id,t1.village  from CrfHouseholds t1 
left join GeoViewCommunity  t2 on t2.community  =t1.village and t2.district =t1.district and t2.state =t1.state 
where t2.community  is null
UNION
select 28,t1.Id,StateIdp  from CrfHouseholds t1 where HHAnIdpHousehold='Yes' and StateIdp  is null
UNION
select 29,t1.Id,DistrictIdp  from CrfHouseholds t1 where HHAnIdpHousehold='Yes' and t1.DistrictIdp  is null
UNION
select 31,t1.Id,t1.IdpCamp  from CrfHouseholds t1
where HHInIdpCamp='Yes' and IdpCamp  is null
UNION
select 183,t1.Id,t1.IdpCamp  from CrfHouseholds t1
left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.IdpCamp))  
where HHInIdpCamp='Yes' and IdpCamp  is not null and t2.id  is null
UNION
select 184,t1.Id,t1.MainPhoneNoOwner  from CrfHouseholds t1
left join SystemCodeDetails t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainPhoneNoOwner))  
where t2.id  is null
UNION
select 34,t1.Id,ReturneeFrom  from CrfHouseholds t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeFrom))  
where HHReturnee='Yes' and t2.id  is null
UNION
select 37,t1.Id,ReturneeCountry  from CrfHouseholds t1
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.ReturneeCountry))  
where  ReturneeFrom like '%Outside%' and t2.id is null
UNION
select 40,t1.Id,RefugeesCountry  from CrfHouseholds t1
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RefugeesCountry))  
where RefugeeStatus= 'Yes' and t2.id is null
UNION
select 44,t1.Id,t1.HousingHousetype  from CrfHouseholds t1
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingHousetype))  where t2.id  is null
UNION
select 46,t1.Id,HousingLivingArrangement  from CrfHouseholds t1  left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLivingArrangement))  where t2.id  is null


---SECOND BATCH OF VALIDATIONS
update CrfHouseholds set HousingDrinkingWaterSource
=LEFT(HousingDrinkingWaterSource, LEN(HousingDrinkingWaterSource) - 1)
 where HousingDrinkingWaterSource like '%,';
 
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdId,ExceptionValue)
select 48,t1.Id,HousingDrinkingWaterSource  from CrfHouseholds t1 left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingDrinkingWaterSource))  where t2.id  is null
UNION
select 50,t1.Id,t1.HousingTimeToWaterSource  from CrfHouseholds t1
inner join SystemCodeDetails  t3 on t3.description =t1.HousingDrinkingWaterSource
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingTimeToWaterSource))  where TRY_CAST(t3.OrderNo AS INT) >2 and t2.id  is null 
UNION
select 51,t1.Id,HousingLightingSource  from CrfHouseholds t1  left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingLightingSource))  where t2.id  is null
UNION
select 53,t1.Id,HousingEnergyCooking  from CrfHouseholds t1  left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingEnergyCooking)) where t2.id  is null
UNION
select 56,t1.Id,HousingToiletType  from CrfHouseholds t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingToiletType)) 
where t2.Id  is null and HousingToiletPresent='Yes'
UNION
select 59,t1.Id,HousingHHSharingToilet  from CrfHouseholds t1  where  HousingToiletSharedWithOtherHhs='Yes' and t1.HousingHHSharingToilet  is null
UNION
select 61,t1.Id,t1.HousingRoofMaterial  from CrfHouseholds t1  left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingRoofMaterial))  where t2.id  is null
UNION
select 63,t1.Id,t1.HousingFloorMaterial  from CrfHouseholds t1  left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HousingFloorMaterial))  where t2.id  is null;



---THIRD BATCH OF VALIDATIONS
update CrfHouseholds set LivelihoodMainIncomeSource
=LEFT(LivelihoodMainIncomeSource, LEN(LivelihoodMainIncomeSource) - 1)
 where LivelihoodMainIncomeSource like '%,';

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdId,ExceptionValue)
select 67,t1.Id,t1.LivelihoodMainIncomeSource  from CrfHouseholds t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LivelihoodMainIncomeSource)) 
where t2.Id  is null
UNION
select 132,t1.Id,t1.LivelihoodMainIncomeSource from CrfHouseholds t1  where (t1.LivelihoodMainIncomeSource not like  '%' OR T1.LivelihoodMainIncomeSource ='%')
UNION
select 71,t1.Id,t1.UnitOfLandMeasure  from CrfHouseholds t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.UnitOfLandMeasure))  where t1.AccessToAgricLand='Yes' and t2.id  is null
UNION
select 72,t1.Id,t1.LandTenure  from CrfHouseholds t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LandTenure))  where t1.AccessToAgricLand='Yes' and t2.id  is null
UNION
select 135,t1.Id,t1.cattle  from CrfHouseholds t1  where RaiseLivestock ='No' and cattle is not null
UNION
select 136,t1.Id,t1.GoatsSheep  from CrfHouseholds t1  where RaiseLivestock ='No' and GoatsSheep is not null
UNION
select 137,t1.Id,t1.Chicken  from CrfHouseholds t1  where RaiseLivestock ='No' and Chicken is not null
UNION
select 138,t1.Id,t1.horses  from CrfHouseholds t1  where RaiseLivestock ='No' and horses is not null
UNION
select 139,t1.Id,t1.camels  from CrfHouseholds t1  where RaiseLivestock ='No' and camels is not null
UNION
select 140,t1.Id,t1.donkeys  from CrfHouseholds t1  where RaiseLivestock ='No' and donkeys is not null
UNION
select 141,t1.Id,HousingLightingSource  from CrfHouseholds t1  where AirConditioner ='1' 
and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
and generator ='0' and SolarPanel ='0'
UNION
select 142,t1.Id,HousingLightingSource  from CrfHouseholds t1  where refrigerator  ='1' 
and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
and generator ='0' and SolarPanel ='0'
UNION
select 143,t1.Id,HousingLightingSource  from CrfHouseholds t1  where WashingMachine  ='1' 
and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
and generator ='0' and SolarPanel ='0'
UNION
select 144,t1.Id,HousingLightingSource  from CrfHouseholds t1  where ElectricStove  ='1' 
and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','åRechargeable Battery (e.g. car battery)')
and generator ='0' and SolarPanel ='0'
UNION
select 145,t1.Id,HousingLightingSource  from CrfHouseholds t1  where t1.television  ='1' 
and HousingLightingSource not in ('Connection to a mini-grid or grid',
'Diesel/petrol generator','Solar Home System','Solar Lantern/Lighting System','Rechargeable Battery (e.g. car battery)')
and generator ='0' and SolarPanel ='0'
UNION
select 146,t1.Id,HousingEnergyCooking  from CrfHouseholds t1  where t1.GasStove   ='1' 
and HousingEnergyCooking  not in ('Gas','Biogas')
UNION
select 86,t1.id,UniqueIdType  from CrfHouseholds t1 where UniqueIdType =UniqueIdTypeOther
UNION
SELECT DISTINCT 176, h1.Id,h1.MainPhoneNo FROM CrfHouseholds h1
JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.MainPhoneNo AND h1.id <> h2.id
UNION
SELECT DISTINCT 177, h1.Id,h1.MainPhoneNo FROM CrfHouseholds h1
JOIN CrfHouseholds h2 ON h1.MainPhoneNo = h2.AlternativePhoneNo AND h1.id <> h2.id
UNION
SELECT DISTINCT 185, h1.Id,h1.ParentKey FROM CrfHouseholds h1
JOIN CrfHouseholds h2 ON h1.ParentKey = h2.ParentKey AND h1.id <> h2.id
UNION
SELECT DISTINCT 186, h1.Id,h1.ParentKey FROM CrfHouseholds h1
JOIN households h2 ON h2.RefId = h1.ParentKey
UNION
SELECT DISTINCT 187, h1.Id,h1.MainPhoneNo FROM CrfHouseholds h1
JOIN households h2 ON h1.MainPhoneNo = h2.PhoneNumber;

UPDATE ScopeDataImports  SET WithExceptions=(select COUNT(DISTINCT CrfHouseholdId) 
from DataValidationExceptions t1 
INNER JOIN  DataValidationRules t2 on t2.Id=t1.DataValidationRuleId
INNER JOIN CrfHouseholds t3 on t3.Id=t1.CrfHouseholdId
WHERE  T2.TypeId=1 AND T3.ScopeId =@ScopeId)  
where Id=@ScopeId;

UPDATE ScopeDataImports  SET Records=(select COUNT(1) from CrfHouseholds WHERE ScopeId=@ScopeId)  WHERE Id=@ScopeId;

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


