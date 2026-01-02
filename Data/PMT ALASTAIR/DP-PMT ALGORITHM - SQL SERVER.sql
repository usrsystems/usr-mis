


ALTER       PROC  [dbo].[WelfareScoreRun]
@HouseholdId INT
AS 
BEGIN
DECLARE @YesSystemCodeDetailId INT;
DECLARE @NoSystemCodeDetailId INT;
DECLARE @CategoryId INT;
DECLARE @IsHouseholdHeadWidowed VARCHAR(50)
DECLARE @TotalScore FLOAT;

SELECT @CategoryId =  Id
FROM SystemCodeDetailView
WHERE ParentCode = 'PMTRegionModel' AND Code = 'National'


SELECT @IsHouseholdHeadWidowed =  Id
FROM SystemCodeDetailView
WHERE ParentCode = 'MAS' AND Code = 'Widowed'

SELECT @YesSystemCodeDetailId = Id
FROM SystemCodeDetailView
WHERE  ParentCode = 'BA' AND Code='Yes';

SELECT @NoSystemCodeDetailId =  Id
FROM SystemCodeDetailView
WHERE  ParentCode = 'BA' AND Code='No';

DECLARE @CurrentTimeStamp DATETIME = GETDATE();
DECLARE @HouseholdRegionCode VARCHAR(50)


DECLARE @HouseHoldSize_Constant VARCHAR(100) ='HouseHoldSize';
DECLARE @HouseHoldSize_Size INT;
DECLARE @HouseHoldSizeConstantValue INT;
DECLARE @HouseHoldSize_Weight FLOAT;

DECLARE @SquaredHouseHoldSize_Constant VARCHAR(100) ='SquaredHouseHoldSize';
DECLARE @SquaredHouseHoldSizeConstantValue INT;
DECLARE @SquaredHouseHoldSize INT;
DECLARE @SquaredHouseHoldSize_Weight FLOAT;


DECLARE @HeadWidowedFemale_Constant VARCHAR(100) ='HeadWidowedFemale';
DECLARE @HeadWidowedFemaleContantValue INT;
DECLARE @HeadWidowedFemale_Weight FLOAT;
DECLARE @IsHeadWidowedFemale INT;

DECLARE @EducationHHheadSecodaryHigher_Constant VARCHAR(100) ='EducationHHheadSecodaryHigher';
DECLARE @EducationHHheadSecodaryHigherConstantValue INT;
DECLARE @EducationHHheadSecodaryHigher_Weight FLOAT;
DECLARE @IsEducationHHheadSecodaryHigher INT;

DECLARE @HHHasChildren04YearsOld_Constant VARCHAR(100) ='HHHasChildren0-4YearsOld';
DECLARE @HHHasChildren04YearsOldConstantValue INT;
DECLARE @HHHasChildren04YearsOld_Weight FLOAT;
DECLARE @HHHasChildren04YearsOld INT;

DECLARE @NumberOfWorkingAgeMembersNotWorking_Constant VARCHAR(100) ='NumberOfWorkingAgeMembersNotWorking';
DECLARE @NumberOfWorkingAgeMembersNotWorkingConstantValue INT;
DECLARE @NumberOfWorkingAgeMembersNotWorking_Weight FLOAT;
DECLARE @HasNumberOfWorkingAgeMembersNotWorking INT;

DECLARE @AtLeastOneMemberOwnsBusiness_Constant VARCHAR(100) ='AtLeastOneMemberOwnsBusiness';
DECLARE @AtLeastOneMemberOwnsBusinessConstantValue INT;
DECLARE @AtLeastOneMemberOwnsBusiness_Weight FLOAT;
DECLARE @AtLeastOneMemberOwnsBusiness INT;


DECLARE @AtLeastOneMemberWorksForHHBusiness_Constant VARCHAR(100) ='AtLeastOneMemberWorksForHHBusiness';
DECLARE @AtLeastOneMemberWorksForHHBusinessConstantvalue INT;
DECLARE @AtLeastOneMemberWorksForHHBusiness_Weight FLOAT;
DECLARE @AtLeastOneMemberWorksForHHBusiness INT;

DECLARE @AtLeastOneMemberEmployedInServices_Constant VARCHAR(100) ='AtLeastOneMemberEmployedInServices';
DECLARE @AtLeastOneMemberEmployedInServicesConstantValue INT;
DECLARE @AtLeastOneMemberEmployedInServices_Weight FLOAT;
DECLARE @AtLeastOneMemberEmployedInServices INT;

DECLARE @UrbanArea_Constant VARCHAR(100) ='UrbanArea';
DECLARE @UrbanAreaConstantValue INT;
DECLARE @UrbanArea_Weight FLOAT;
DECLARE @LivesUrbanArea INT;

DECLARE @HHHasMembersAbove65_Constant VARCHAR(100) ='HHHasMembers65+';
DECLARE @HHHasMembersAbove65ConstantValue INT;
DECLARE @HHHasMembersAbove65_Weight FLOAT;
DECLARE @HHHasMembersAbove65 INT;

DECLARE @NomadicHousehold_Constant VARCHAR(100) ='NomadicHousehold';
DECLARE @NomadicHouseholdConstantValue INT;
DECLARE @NomadicHousehold_Weight FLOAT;
DECLARE @IsNomadicHousehold INT;

DECLARE @IDPHouseholdFor5Years_Constant VARCHAR(100) ='IDPHouseholdFor5Years';
DECLARE @IDPHouseholdFor5YearsConstantValue INT;
DECLARE @IDPHouseholdFor5Years_Weight FLOAT;
DECLARE @IsIDPHouseholdFor5Years INT;


DECLARE @HHLivesSeprateApartment_Constant VARCHAR(100) ='HHLivesSeprateApartment';
DECLARE @HHLivesSeprateApartmentConstantValue INT;
DECLARE @HHLivesSeprateApartment_Weight FLOAT;
DECLARE @IsHHLivesSeprateApartment INT;


DECLARE @HHLivesInVilla_Constant VARCHAR(100) ='HHLivesInVilla';
DECLARE @HHLivesInVillaConstantValue INT;
DECLARE @HHLivesInVilla_Weight FLOAT;
DECLARE @IsHHLivesInVilla INT;


DECLARE @MembersWhoReadWrite15_Constant VARCHAR(100) ='MembersWhoRead';
DECLARE @MembersWhoReadWrite15ConstantValue INT;
DECLARE @MembersWhoReadWrite15_Weight FLOAT;
DECLARE @NumberMembersWhoReadWrite15 INT;
DECLARE @MembersWhoReadWriteAbove15 INT;
DECLARE @HasMembersWhoReadWrite15 FLOAT;

DECLARE @HHLivesInTent_Constant VARCHAR(100) ='HHLivesInTent';
DECLARE @HHLivesInTentConstantValue INT;
DECLARE @HHLivesInTent_Weight FLOAT;
DECLARE @HHLivesInTent INT;

DECLARE @WaterPipedDwelling_Constant VARCHAR(100) ='WaterPipedDwelling';
DECLARE @WaterPipedDwellingConstantValue INT;
DECLARE @WaterPipedDwelling_Weight FLOAT;
DECLARE @WaterPipedDwelling INT;


DECLARE @WaterPipedYard_Constant VARCHAR(100) ='WaterPipedYard';
DECLARE @WaterPipedYardConstantValue INT;
DECLARE @WaterPipedYard_Weight FLOAT;
DECLARE @WaterPipedYard INT;


DECLARE @WaterBroughtInTanker_Constant VARCHAR(100) ='WaterBroughtInTanker';
DECLARE @WaterBroughtInTankerConstantValue INT;
DECLARE @WaterBroughtInTanker_Weight FLOAT;
DECLARE @WaterBroughtInTanker INT;

DECLARE @LightingSourceElectricity_Constant VARCHAR(100) ='LightingSourceElectricity';
DECLARE @LightingSourceElectricityConstantValue INT;
DECLARE @LightingSourceElectricity_Weight FLOAT;
DECLARE @LightingSourceElectricity INT;

DECLARE @CookingFuelWood_Constant VARCHAR(100) ='CookingFuelWood';
DECLARE @CookingFuelWoodConstantValue INT;
DECLARE @CookingFuelWood_Weight FLOAT;
DECLARE @CookingFuelWood INT;

DECLARE @CookingFuelWaste_Constant VARCHAR(100) ='CookingFuelWaste';
DECLARE @CookingFuelWasteConstantValue INT;
DECLARE @CookingFuelWaste_Weight FLOAT;
DECLARE @CookingFuelWaste INT;


DECLARE @ToiletType_Constant VARCHAR(100) ='ToiletType';
DECLARE @ToiletTypeConstantValue INT;
DECLARE @ToiletType_Weight FLOAT;
DECLARE @ToiletType INT;


DECLARE @FlooringTypeMud_Constant VARCHAR(100) ='FlooringTypeMud';
DECLARE @FlooringTypeMudConstantValue INT;
DECLARE @FlooringTypeMud_Weight FLOAT;
DECLARE @FlooringTypeMud INT;


DECLARE @RoofingTypeTile_Constant VARCHAR(100) ='RoofingTypeTile';
DECLARE @RoofingTypeTileConstantValue INT;
DECLARE @RoofingTypeTile_Weight FLOAT;
DECLARE @RoofingTypeTile INT;


DECLARE @RoofingTypeWoodGrassPlasticOther_Constant VARCHAR(100) ='RoofingTypeWoodGrassPlasticOther';
DECLARE @RoofingTypeWoodGrassPlasticOtherConstantValue INT;
DECLARE @RoofingTypeWoodGrassPlasticOther_Weight FLOAT;
DECLARE @RoofingTypeWoodGrassPlasticOther INT;


DECLARE @HHHAccessAgriculturalland1HactoreOrGreater_Constant VARCHAR(100) ='HHHAccessAgriculturalland1HactoreOrGreater';
DECLARE @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue INT;
DECLARE @HHHAccessAgriculturalland1HactoreOrGreater_Weight FLOAT;
DECLARE @HHHAccessAgriculturalland1HactoreOrGreater INT;


DECLARE @HHHAccessNonAgriculturalland_Constant VARCHAR(100) ='HHHAccessNonAgriculturalland';
DECLARE @HHHAccessNonAgriculturallandConstantValue INT;
DECLARE @HHHAccessNonAgriculturalland_Weight FLOAT;
DECLARE @HHHAccessNonAgriculturalland INT;


DECLARE @HHHasRefrigerator_Constant VARCHAR(100) ='HHHasRefrigerator';
DECLARE @HHHasRefrigeratorConstantValue  INT;
DECLARE @HHHasRefrigerator_Weight FLOAT;
DECLARE @HHHasRefrigerator INT;


DECLARE @HHHasWashingmachine_Constant VARCHAR(100) ='HHHasWashingmachine';
DECLARE @HHHasWashingmachineConstantValue  INT;
DECLARE @HHHasWashingmachine_Weight FLOAT;
DECLARE @HHHasWashingmachine INT;


DECLARE @HHHasGasStove_Constant VARCHAR(100) ='HHHasGasStove';
DECLARE @HHHasGasStoveConstantvalue  INT;
DECLARE @HHHasGasStove_Weight FLOAT;
DECLARE @HHHasGasStove INT;


DECLARE @HHHasTV_Constant VARCHAR(100) ='HHHasTV';
DECLARE @HHHasTVConstantValue  INT;
DECLARE @HHHasTV_Weight FLOAT;
DECLARE @HHHasTV INT;


DECLARE @HHHasComputer_Constant VARCHAR(100) ='HHHasComputer';
DECLARE @HHHasComputerConstantValue  INT;
DECLARE @HHHasComputer_Weight FLOAT;
DECLARE @HHHasComputer INT;


DECLARE @HHHasSolarPanel_Constant VARCHAR(100) ='HHHasSolarPanel';
DECLARE @HHHasSolarPanelConstantValue  INT;
DECLARE @HHHasSolarPanel_Weight FLOAT;
DECLARE @HHHasSolarPanel INT;


DECLARE @HHHasGenerator_Constant VARCHAR(100) ='HHHasGenerator';
DECLARE @HHHasGeneratorConstantValue  INT;
DECLARE @HHHasGenerator_Weight FLOAT;
DECLARE @HHHasGenerator INT;


DECLARE @HHHasMotorCycle_Constant VARCHAR(100) ='HHHasMotorCycle';
DECLARE @HHHasMotorCycleConstantValue  INT;
DECLARE @HHHasMotorCycle_Weight FLOAT;
DECLARE @HHHasMotorCycle INT;


DECLARE @HHHasCar_Constant VARCHAR(100) ='HHHasCar';
DECLARE @HHHasCarConstantValue  INT;
DECLARE @HHHasCar_Weight FLOAT;
DECLARE @HHHasCar INT;


DECLARE @HHNumberOfCattleOwned_Constant VARCHAR(100) ='HHNumberOfCattleOwned';
DECLARE @HHNumberOfCattleOwnedConstantValue  INT;
DECLARE @HHNumberOfCattleOwned_Weight FLOAT;
DECLARE @HHNumberOfCattleOwned INT;

DECLARE @HHNumberOfSheepGoatsOwned_Constant VARCHAR(100) ='HHNumberOfSheepGoatsOwned';
DECLARE @HHNumberOfSheepGoatsOwnedConstantValue  INT;
DECLARE @HHNumberOfSheepGoatsOwned_Weight FLOAT;
DECLARE @HHNumberOfSheepGoatsOwned INT;


DECLARE @HHNumberOfDonkeysOwned_Constant VARCHAR(100) ='HHNumberOfDonkeysOwned';
DECLARE @HHNumberOfDonkeysOwnedConstantValue  INT;
DECLARE @HHNumberOfDonkeysOwned_Weight FLOAT;
DECLARE @HHNumberOfDonkeysOwned INT;

DECLARE @Bakool_Constant VARCHAR(100) ='Bakool';
DECLARE @BakoolConstantValue  INT;
DECLARE @Bakool_Weight FLOAT;
DECLARE @Bakool INT;

DECLARE @Bari_Constant VARCHAR(100) ='Bari';
DECLARE @BariConstantValue  INT;
DECLARE @Bari_Weight FLOAT;
DECLARE @Bari INT;

DECLARE @Hiraan_Constant VARCHAR(100) ='Hiraan';
DECLARE @HiraanConstantValue  INT;
DECLARE @Hiraan_Weight FLOAT;
DECLARE @Hiraan INT;

DECLARE @LowerShabelle_Constant VARCHAR(100) ='LowerShabelle';
DECLARE @LowerShabelleConstantValue  INT;
DECLARE @LowerShabelle_Weight FLOAT;
DECLARE @LowerShabelle INT;

DECLARE @WoqooyiGalbeed_Constant VARCHAR(100) ='WoqooyiGalbeed';
DECLARE @WoqooyiGalbeedConstantValue  INT;
DECLARE @WoqooyiGalbeed_Weight FLOAT;
DECLARE @WoqooyiGalbeed INT;

DECLARE @MiddleShabelle_Constant VARCHAR(100) ='MiddleShabelle';
DECLARE @MiddleShabelleConstantValue  INT;
DECLARE @MiddleShabelle_Weight FLOAT;
DECLARE @MiddleShabelle INT;

DECLARE @Mudug_Constant VARCHAR(100) ='Mudug';
DECLARE @MudugConstantValue  INT;
DECLARE @Mudug_Weight FLOAT;
DECLARE @Mudug INT;

DECLARE @Sanaag_Constant VARCHAR(100) ='Sanaag';
DECLARE @SanaagConstantValue  INT;
DECLARE @Sanaag_Weight FLOAT;
DECLARE @Sanaag INT;

DECLARE @Sool_Constant VARCHAR(100) ='Sool';
DECLARE @SoolConstantValue  INT;
DECLARE @Sool_Weight FLOAT;
DECLARE @Sool INT;


DECLARE @Togdheer_Constant VARCHAR(100) ='Togdheer';
DECLARE @TogdheerConstantValue  INT;
DECLARE @Togdheer_Weight FLOAT;
DECLARE @Togdheer INT;


DECLARE @PMT_Constant VARCHAR(100) ='PMT Constant';
DECLARE @PMTConstantValue  INT;
DECLARE @PMTConstant_Weight FLOAT;
DECLARE @PMTConstant INT;

-- Clear already existing scores for the household
DELETE FROM HWSScores WHERE HouseholdId=@HouseholdId


-- Household Size

 SELECT @HouseHoldSize_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    
WHERE T1.ConstantCode=@HouseHoldSize_Constant AND T1.CategoryId=@CategoryId;

SELECT @HouseHoldSizeConstantValue = Id    from HWSConstants  WHERE Name =@HouseHoldSize_Constant;

SELECT @HouseHoldSize_Size = Count(1)    From HouseholdMembersWithAgeView T1    
WHERE T1.HouseholdId=@HouseholdId AND T1.Age>=0;

-- Household Size Squared
SELECT @SquaredHouseHoldSizeConstantValue = Id    from HWSConstants  WHERE Name =@SquaredHouseHoldSize_Constant;
SELECT @SquaredHouseHoldSize_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@SquaredHouseHoldSize_Constant AND T1.CategoryId=@CategoryId;
SET @SquaredHouseHoldSize = @HouseHoldSize_Size * @HouseHoldSize_Size;


-- Head Widowed
SELECT @HeadWidowedFemale_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HeadWidowedFemale_Constant AND t1.CategoryId=@CategoryId;
SELECT @HeadWidowedFemaleContantValue  = Id    from HWSConstants    WHERE Name =@HeadWidowedFemale_Constant

SELECT @IsHeadWidowedFemale = CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END    FROM HouseholdMembersWithAgeView T1
INNER JOIN SystemCodeDetailView T2 ON T1.MaritalStatusId=T2.Id AND T2.ParentCode='MAS' AND T2.Code='Widowed' --Widowed
INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId=T3.Id AND T3.ParentCode='Relationship' AND T3.Code='Self'
INNER JOIN SystemCodeDetailView T4 ON T1.SexId=T4.Id AND T4.ParentCode='Sex' AND T4.Code='Female' --Female
WHERE T1.HouseholdId=@HouseholdId AND T1.Age>=15;



-- EducationHHheadSecodaryHigher
SELECT @EducationHHheadSecodaryHigher_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1
    WHERE T1.ConstantCode=@EducationHHheadSecodaryHigher_Constant AND T1.CategoryId=@CategoryId;
SELECT @EducationHHheadSecodaryHigherConstantValue = Id    from HWSConstants    WHERE Name =@EducationHHheadSecodaryHigher_Constant;

 SELECT @IsEducationHHheadSecodaryHigher =  CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END    FROM HouseholdMembersWithAgeView T1
LEFT JOIN SystemCodeDetailView T5 ON T1.CurrentSchoolLevelId=T5.Id AND T5.ParentCode='SL'
LEFT JOIN SystemCodeDetailView T2 ON T1.HighestSchoolLevelId=T2.Id AND T2.ParentCode='SL'
INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId=T3.Id AND T3.ParentCode='Relationship' AND T3.Code='Self'
WHERE t1.HouseholdId=@HouseholdId AND T1.Age>=14 /*ADDED 15 years old condition to check if the head of the household is 15/14 years or older*/
AND ( (T5.Code IS NOT NULL AND T5.Code  IN ('OtherPostSecondary','PostSecondaryTechnical'))        
OR  (T2.Code IS NOT NULL AND T2.Code  IN ('OtherPostSecondary','PostSecondaryTechnical','Secondary')));


-- HHHasChildren04YearsOld
SELECT @HHHasChildren04YearsOld_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasChildren04YearsOld_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasChildren04YearsOldConstantValue = Id    from HWSConstants   WHERE Name =@HHHasChildren04YearsOld_Constant;
SELECT @HHHasChildren04YearsOld =   CASE  WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0  END    FROM HouseholdMembersWithAgeView T1    WHERE T1.HouseholdId = @HouseholdId AND T1.Age<=4  ;
 
       


-- NumberOfWorkingAgeMembersNotWorking
 SELECT @NumberOfWorkingAgeMembersNotWorking_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@NumberOfWorkingAgeMembersNotWorking_Constant AND T1.CategoryId=@CategoryId;
 SELECT @NumberOfWorkingAgeMembersNotWorkingConstantValue = Id    from HWSConstants   WHERE Name =@NumberOfWorkingAgeMembersNotWorking_Constant;
       
SELECT @HasNumberOfWorkingAgeMembersNotWorking =  COUNT(T1.Id)  from HouseholdMembersWithAgeView T1  
LEFT JOIN HouseholdMemberDisabilities T2 ON T1.Id = T2.MemberId
WHERE T1.HouseholdId = @HouseholdId AND  T1.Age >= 15 AND T1.Age <= 64
AND   ISNULL(T1.HasWorkedInMonthId,@NoSystemCodeDetailId) = @NoSystemCodeDetailId
AND   T2.Id IS NULL
AND ( ISNULL(T1.IsAttendingSchoolId, @NoSystemCodeDetailId)=@YesSystemCodeDetailId AND T1.Age >22 OR ISNULL(T1.IsAttendingSchoolId, @NoSystemCodeDetailId) =@NoSystemCodeDetailId)
             

-- AtLeastOneMemberOwnsBusiness
SELECT @AtLeastOneMemberOwnsBusiness_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@AtLeastOneMemberOwnsBusiness_Constant AND T1.CategoryId=@CategoryId;
SELECT @AtLeastOneMemberOwnsBusinessConstantValue = Id    from HWSConstants   WHERE Name =@AtLeastOneMemberOwnsBusiness_Constant;

SET @AtLeastOneMemberOwnsBusiness = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS MemberOwnsBusiness
FROM HouseholdMembersWithAgeView T1  INNER JOIN SystemCodeDetailView T2 ON T1.MonthMainActivityId=T2.Id AND T1.Age >= 15 AND T2.ParentCode='Employment Activities' AND T2.Code IN ('OwnBusiness')    WHERE T1.HouseholdId=@HouseholdId);


-- AtLeastOneMemberWorksForHHBusiness
 SELECT @AtLeastOneMemberWorksForHHBusiness_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@AtLeastOneMemberWorksForHHBusiness_Constant AND T1.CategoryId=@CategoryId;
SELECT @AtLeastOneMemberWorksForHHBusinessConstantvalue = Id    from HWSConstants   WHERE Name =@AtLeastOneMemberWorksForHHBusiness_Constant;
SET @AtLeastOneMemberWorksForHHBusiness = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS AtLeastOneMemberWorksForHHBusiness    FROM HouseholdMembersWithAgeView T1
INNER JOIN SystemCodeDetailView T2 ON T1.MonthMainActivityId=T2.Id AND  T2.ParentCode ='Employment Activities' AND T2.Code IN('FamilyMemberBusiness')    WHERE T1.HouseholdId=@HouseholdId  AND T1.Age >= 15);
       
       



--Employeed in Services
SELECT @AtLeastOneMemberEmployedInServices_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@AtLeastOneMemberEmployedInServices_Constant AND T1.CategoryId=@CategoryId;
SELECT @AtLeastOneMemberEmployedInServicesConstantValue  = Id    from HWSConstants   WHERE Name =@AtLeastOneMemberEmployedInServices_Constant;

SET @AtLeastOneMemberEmployedInServices = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS AtLeastOneMemberEmployedInServices
FROM HouseholdMembersWithAgeView T1 
INNER JOIN SystemCodeDetails T2 ON T1.SectorId=T2.Id AND T2.Code IN ('Construction','Wholesale','Accommodation','Transportation','Information','RealEstate',
'Financial','AdministrativeSupport','PublicAdministration','ProffessionalScientificTechnical','HumanHealth','Education','ArtsEntertainment','Other','WorkAsEmployers','ExtraTerritorialOrganizations')     WHERE T1.HouseholdId=@HouseholdId AND T1.Age >= 15);
 

-- URbanArea
SELECT @UrbanArea_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@UrbanArea_Constant AND T1.CategoryId=@CategoryId;

SELECT @UrbanAreaConstantValue = Id from HWSConstants   WHERE Name =@UrbanArea_Constant;

SET @LivesUrbanArea = (    SELECT
    CASE 
        WHEN COUNT(1) > 0 THEN 1
        ELSE 0
    END
FROM Households T1
    INNER JOIN Communities T2 ON T1.CommunityId = T2.Id
    INNER JOIN SystemCodeDetailView T3 ON T2.DesignationId = T3.Id
WHERE T1.Id = @HouseholdId AND T3.ParentCode = 'PMTRegionModel' AND T3.Code = 'Urban'
);

-- HHHasMembersAbove65
SELECT @HHHasMembersAbove65_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasMembersAbove65_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasMembersAbove65ConstantValue = Id    from HWSConstants   WHERE Name =@HHHasMembersAbove65_Constant;

SELECT @HHHasMembersAbove65 =  CASE WHEN COUNT(1) > 0 THEN 1 ELSE 0 END
FROM HouseholdMembersWithAgeView T1        WHERE T1.HouseholdId = @HouseholdId AND T1.Age >= 65 

-- NomadicHousehold
 SELECT @NomadicHousehold_Weight =T1.Weight  FROM HouseholdWelfareScoreWeightsConstantsView T1        WHERE T1.ConstantCode=@NomadicHousehold_Constant AND T1.CategoryId=@CategoryId;
SELECT @NomadicHouseholdConstantValue = Id from HWSConstants   WHERE Name =@NomadicHousehold_Constant;

SET @IsNomadicHousehold = (SELECT (CASE WHEN T1.ChangeLivingArrangementId =@YesSystemCodeDetailId  THEN 1 ELSE 0 END) AS IsNomadicHousehold
FROM HouseholdCharacteristics T1    WHERE T1.HouseholdId=@HouseholdId);

-- IDPHouseholdFor5Years
SELECT @IDPHouseholdFor5Years_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@IDPHouseholdFor5Years_Constant AND T1.CategoryId=@CategoryId;
SELECT @IDPHouseholdFor5YearsConstantValue =  Id    from HWSConstants   WHERE Name =@IDPHouseholdFor5Years_Constant;

SET @IsIDPHouseholdFor5Years = (SELECT 
CASE WHEN  COALESCE(T1.IsIdpHouseholdId, 0) = @YesSystemCodeDetailId  AND T1.YearsDisplaced > 1 THEN 1 ELSE 0 END AS IsIDPHousehold 
FROM HouseholdCharacteristics T1
WHERE T1.HouseholdId = @HouseholdId);       



-- HHLivesSeprateApartment
SELECT @HHLivesSeprateApartment_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHLivesSeprateApartment_Constant AND T1.CategoryId=@CategoryId;

SELECT @HHLivesSeprateApartmentConstantValue = Id    from HWSConstants   WHERE Name =@HHLivesSeprateApartment_Constant;

SET @IsHHLivesSeprateApartment = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesSeperateApartment    FROM HouseholdCharacteristics T1
INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Apartment'    WHERE T1.HouseholdId=@HouseholdId);

-- HHLivesInVilla
SELECT @HHLivesInVilla_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHLivesInVilla_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHLivesInVillaConstantValue = Id    from HWSConstants   WHERE Name =@HHLivesInVilla_Constant;
SET @IsHHLivesInVilla = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesInVilla    FROM HouseholdCharacteristics T1 
INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Villa'    WHERE t1.HouseholdId=@HouseholdId);


-- MembersWhoReadWrite15
SELECT @MembersWhoReadWrite15_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@MembersWhoReadWrite15_Constant AND T1.CategoryId=@CategoryId;
SELECT @MembersWhoReadWrite15ConstantValue = Id    from HWSConstants    WHERE Name =@MembersWhoReadWrite15_Constant;

SET @NumberMembersWhoReadWrite15 = (
SELECT COUNT(T1.Id)
    FROM HouseholdMembersWithAgeView T1
    WHERE T1.HouseholdId = @HouseholdId AND T1.Age >= 15-- Member is 15 or older
        AND (T1.MemberCanReadId = @YesSystemCodeDetailId -- Member can read or -- Member can write
        AND T1.MemberCanWriteId = @YesSystemCodeDetailId ) 
);


--- get the total number of member who can read or write and are above 15 years
SET @MembersWhoReadWriteAbove15 = (SELECT COUNT(T1.Id)    FROM HouseholdMembersWithAgeView T1    WHERE T1.HouseholdId = @HouseholdId AND T1.Age >= 15);

-- Calculate the ratio of members who can read and write to the members who are above 15 years
SET @HasMembersWhoReadWrite15 = 
CASE 
 WHEN @MembersWhoReadWriteAbove15 = 0 THEN 0 ELSE CAST(@NumberMembersWhoReadWrite15 AS FLOAT) /CAST(@MembersWhoReadWriteAbove15 AS FLOAT)  
END;


-- HHLivesInTent
SELECT @HHLivesInTent_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHLivesInTent_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHLivesInTentConstantValue = Id    from HWSConstants   WHERE Name =@HHLivesInTent_Constant;
SET @HHLivesInTent = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesinTent    FROM HouseholdCharacteristics T1 
INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Tent'
WHERE HouseholdId=@HouseholdId);




-- WaterPipedDwelling
SELECT @WaterPipedDwelling_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@WaterPipedDwelling_Constant AND T1.CategoryId=@CategoryId;
SELECT @WaterPipedDwellingConstantValue = Id    from HWSConstants   WHERE Name =@WaterPipedDwelling_Constant;
SET @WaterPipedDwelling = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard    FROM HouseholdCharacteristics T1
INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='PipedWaterHome'    WHERE HouseholdId=@HouseholdId);


-- WaterPipedYard
 SELECT @WaterPipedYard_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@WaterPipedYard_Constant AND T1.CategoryId=@CategoryId;
SELECT @WaterPipedYardConstantValue = Id    from HWSConstants   WHERE Name =@WaterPipedYard_Constant;
SET @WaterPipedYard = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard    FROM HouseholdCharacteristics T1
INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='PipedWaterCompound'    WHERE HouseholdId=@HouseholdId);


-- WaterBroughtInTanker
 SELECT @WaterBroughtInTanker_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@WaterBroughtInTanker_Constant AND T1.CategoryId=@CategoryId;
SELECT @WaterBroughtInTankerConstantValue = Id    from HWSConstants   WHERE Name =@WaterBroughtInTanker_Constant;
SET @WaterBroughtInTanker = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END)  AS WaterBroughtInTanker
FROM HouseholdCharacteristics T1            INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Tanker-truck' WHERE T1.HouseholdId=@HouseholdId);




-- ElectricitySource
SELECT @LightingSourceElectricity_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@LightingSourceElectricity_Constant AND T1.CategoryId=@CategoryId;
SELECT @LightingSourceElectricityConstantValue = Id    from HWSConstants   WHERE Name =@LightingSourceElectricity_Constant;
SET @LightingSourceElectricity = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS LightingSourceElectricity    FROM HouseholdCharacteristics T1
INNER JOIN SystemCodeDetailView T2 ON T1.ElectricitySourceId=T2.Id AND T2.ParentCode='Electricity source' AND T2.Code='GridConnectionFromPrivateCompany'    WHERE T1.HouseholdId=@HouseholdId);


-- CookingFuelWood
 SELECT @CookingFuelWood_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@CookingFuelWood_Constant AND T1.CategoryId=@CategoryId;
 SELECT @CookingFuelWoodConstantValue =Id    from HWSConstants   WHERE Name =@CookingFuelWood_Constant;
 SET @CookingFuelWood = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWood    FROM HouseholdCharacteristics T1      
 INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='Firewood'    WHERE T1.HouseholdId=@HouseholdId);


--CookingFuelWaste
SELECT @CookingFuelWaste_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@CookingFuelWaste_Constant AND T1.CategoryId=@CategoryId;
SELECT @CookingFuelWasteConstantValue = Id    from HWSConstants   WHERE Name =@CookingFuelWaste_Constant;
SET @CookingFuelWaste = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWaste    FROM HouseholdCharacteristics T1
INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='AnimalDung'    WHERE T1.HouseholdId=@HouseholdId);



--- ToiletType
SELECT @ToiletType_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@ToiletType_Constant AND T1.CategoryId=@CategoryId;
SELECT @ToiletTypeConstantValue = Id    from HWSConstants   WHERE Name =@ToiletType_Constant;
        
SET @ToiletType = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS ToiletType    FROM HouseholdCharacteristics T1
LEFT JOIN SystemCodeDetailView T3 ON T1.ToiletId=T3.Id AND T3.ParentCode='Toilet Type'
LEFT JOIN SystemCodeDetailView T4 ON T1.IsToiletFacilitySharedOtherId=T4.Id AND T4.ParentCode='BA'
WHERE T1.HouseholdId=@HouseholdId AND (T4.Id = @YesSystemCodeDetailId OR T3.Code IN('NeighbourToilet','Other','Pitlatrinewithslab','OpenPitLatrine','DryCompost','NoToilet')));




-- FlooringTypeMud
SELECT @FlooringTypeMud_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@FlooringTypeMud_Constant AND T1.CategoryId=@CategoryId;
    SELECT @FlooringTypeMudConstantValue = Id    from HWSConstants   WHERE Name =@FlooringTypeMud_Constant;

    -- Check if the flooring type is 'Mud/Sand'
    IF EXISTS (SELECT 1  FROM HouseholdCharacteristics T1  INNER JOIN SystemCodeDetailView T2  ON T1.FloorMaterialId = T2.Id AND T2.ParentCode = 'FloorMaterial' AND T2.Code = 'Mud/Sand'    WHERE T1.HouseholdId = @HouseholdId       )
    BEGIN
    SET @FlooringTypeMud = 1;
END
    ELSE
    BEGIN
    -- All households living in a Tent are considered to have mud flooring
    IF EXISTS (
            SELECT 1  FROM HouseholdCharacteristics T1  INNER JOIN SystemCodeDetailView T2  ON T1.HouseTypeId = T2.Id AND T2.ParentCode = 'HouseTypes' AND T2.Code = 'Tent'        WHERE T1.HouseholdId = @HouseholdId
    )        BEGIN
        SET @FlooringTypeMud = 1;
    END
    ELSE
    BEGIN
        SET @FlooringTypeMud = 0;
    END
END


-- RoofingTypeTile
SELECT @RoofingTypeTile_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@RoofingTypeTile_Constant AND T1.CategoryId=@CategoryId;
SELECT @RoofingTypeTileConstantValue = Id    from HWSConstants   WHERE Name =@RoofingTypeTile_Constant;
SET @RoofingTypeTile = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS RoofingTypeTile
FROM HouseholdCharacteristics T1        INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId=T2.Id AND T2.ParentCode='RoofMaterial' AND T2.Code='Tiles'    WHERE T1.HouseholdId=@HouseholdId);




-- RoofingTypeWoodGrassPlasticOther
SELECT @RoofingTypeWoodGrassPlasticOther_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@RoofingTypeWoodGrassPlasticOther_Constant AND T1.CategoryId=@CategoryId;
SELECT @RoofingTypeWoodGrassPlasticOtherConstantValue = Id    from HWSConstants   WHERE Name =@RoofingTypeWoodGrassPlasticOther_Constant;
   
        -- Check if the roofing type is Wood, Grass, Plastic, or Other
  IF EXISTS (
SELECT 1    FROM HouseholdCharacteristics T1  INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId = T2.Id   AND T2.ParentCode = 'RoofMaterial' AND T2.Code IN ('Wood','Plastic','Grass','Other')  WHERE T1.HouseholdId = @HouseholdId)
BEGIN
    SET @RoofingTypeWoodGrassPlasticOther = 1;
END
ELSE
BEGIN
    -- Tent falls under "Other" category; check house type
    IF EXISTS (        SELECT 1  FROM HouseholdCharacteristics T1    INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId = T2.Id  AND T2.ParentCode = 'HouseTypes' AND T2.Code = 'Tent'  WHERE T1.HouseholdId = @HouseholdId
)
BEGIN
        SET @RoofingTypeWoodGrassPlasticOther = 1;
    END
ELSE
BEGIN
        SET @RoofingTypeWoodGrassPlasticOther = 0;
    END
END



-- HHHAccessAgriculturalland1HactoreOrGreater
SELECT @HHHAccessAgriculturalland1HactoreOrGreater_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHAccessAgriculturalland1HactoreOrGreater_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue = Id    from HWSConstants   WHERE Name =@HHHAccessAgriculturalland1HactoreOrGreater_Constant;
SELECT @HHHAccessAgriculturalland1HactoreOrGreater =
CASE 
WHEN  (SUM(T1.TotalPlotsArea)/2.47105) >= 1 AND T3.Code = 'Darab/Acre' THEN 1
WHEN  (SUM(T1.TotalPlotsArea)) >= 1 AND T3.Code = 'Hectare' THEN  1
WHEN  (SUM(T1.TotalPlotsArea) * 0.0001) >= 1 AND T3.Code = 'Square meters' THEN  1
WHEN  (SUM(T1.TotalPlotsArea)/12) >= 1 AND T3.Code = 'Tacab' THEN  1
WHEN  (SUM(T1.TotalPlotsArea) * 0.0625) >= 1 AND T3.Code = 'Jibaal' THEN  1
WHEN  ((SUM(T1.TotalPlotsArea)/24)*1.037/2.47105) >= 1 AND T3.Code = 'Kirat' THEN  1
WHEN  ((SUM(T1.TotalPlotsArea)*1.037)/2.47105) >= 1 AND T3.Code = 'Feddan' THEN 1
ELSE 0 END
FROM HouseholdCharacteristics T1
LEFT JOIN SystemCodeDetailView T2 ON T1.HasLandAccessId = T2.Id AND T2.ParentCode = 'BA' AND T2.Code = 'Yes'
LEFT JOIN SystemCodeDetailView T3 ON T1.UnitOfMeasureId = T3.Id AND T3.ParentCode = 'UnitOfMeasure'
WHERE T1.HouseholdId = @HouseholdId
group by t3.Code



-- HHHAccessNonAgriculturalland
SELECT @HHHAccessNonAgriculturalland_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHAccessNonAgriculturalland_Constant AND T1.CategoryId=@CategoryId;
 SELECT @HHHAccessNonAgriculturallandConstantValue = Id    from HWSConstants   WHERE Name =@HHHAccessNonAgriculturalland_Constant;

 SET @HHHAccessNonAgriculturalland = (SELECT (CASE WHEN T1.HasNonAgriculturalLandId =@YesSystemCodeDetailId OR T1.HasRealEstateId=@YesSystemCodeDetailId THEN 1 ELSE 0 END)  AS HHHAccessNonAgriculturalland
 FROM HouseholdCharacteristics T1    WHERE T1.HouseholdId=@HouseholdId); -- ADDED REAL ESTATE



-- HHHasRefrigerator
SELECT @HHHasRefrigerator_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasRefrigerator_Constant AND T1.CategoryId=@CategoryId;
    SELECT @HHHasRefrigeratorConstantValue = Id    from HWSConstants   WHERE Name =@HHHasRefrigerator_Constant;
    SET @HHHasRefrigerator = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasRefrigerator
FROM Households T1
    INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
    INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Refrigerator'
WHERE T1.Id=@HouseholdId);



-- HHHasWashingmachine
SELECT @HHHasWashingmachine_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasWashingmachine_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasWashingmachineConstantValue = Id    from HWSConstants   WHERE Name =@HHHasWashingmachine_Constant;
SET @HHHasWashingmachine = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END)   AS HHHasWashingmachine    FROM Households T1 
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='WashingMachine'
WHERE T1.Id=@HouseholdId);


-- HHHasGasStove
 SELECT @HHHasGasStove_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasGasStove_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasGasStoveConstantvalue = Id    from HWSConstants    WHERE Name =@HHHasGasStove_Constant;
SET @HHHasGasStove = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END)   AS HHHasGasStove    FROM Households T1       
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId      
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='GasStove'    WHERE T1.Id=@HouseholdId);



-- HHHasTV
 SELECT @HHHasTV_Weight =T1.Weight FROM HouseholdWelfareScoreWeightsConstantsView T1 WHERE T1.ConstantCode=@HHHasTV_Constant AND T1.CategoryId=@CategoryId

SELECT @HHHasTVConstantValue = Id    from HWSConstants    WHERE Name =@HHHasTV_Constant;

SET @HHHasTV = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasTV    FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='TV'    
WHERE T1.Id=@HouseholdId);



-- HHHasComputer
SELECT @HHHasComputer_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHHasComputer_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasComputerConstantValue =Id    from HWSConstants    WHERE Name =@HHHasComputer_Constant;
SET @HHHasComputer = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasComputer    FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='ComputerEquipment' WHERE T1.Id=@HouseholdId);



-- HHHasSolarPanel
SELECT @HHHasSolarPanel_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHHasSolarPanel_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasSolarPanelConstantValue = Id    from HWSConstants    WHERE Name =@HHHasSolarPanel_Constant;
SET @HHHasSolarPanel = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasSolarPanel
FROM Households T1 INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='SolarPanel'  WHERE T1.Id=@HouseholdId);



--- HHGenerator
SELECT @HHHasGenerator_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1     WHERE T1.ConstantCode=@HHHasGenerator_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasGeneratorConstantValue = Id    FROM HWSConstants    WHERE Name =@HHHasGenerator_Constant;
SET @HHHasGenerator = (SELECT CASE WHEN COUNT(T2.Id) > 0 THEN 1   ELSE 0 END AS HHHasGenerator    FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id = T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3  ON T2.AssetId = T3.Id AND T3.ParentCode = 'Durable' AND T3.Code = 'Generator' WHERE T1.Id = @HouseholdId);
     

-- HHHasMotorCycle
SELECT @HHHasMotorCycle_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHHasMotorCycle_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasMotorCycleConstantValue = Id    from HWSConstants    WHERE Name =@HHHasMotorCycle_Constant;
SET @HHHasMotorCycle = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasMotorCycle    FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='MotorcycleScooter'    WHERE T1.Id=@HouseholdId);
    
-- HHHasCar
SELECT @HHHasCar_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHHasCar_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHHasCarConstantValue = Id    from HWSConstants    WHERE Name =@HHHasCar_Constant;
SET @HHHasCar = (SELECT (CASE WHEN COUNT(T2.Id) > 0 THEN 1 ELSE 0 END) AS HHHasCar    FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code IN ('Car','Truck','Mini-bus')    WHERE T1.Id=@HouseholdId);
   
   

-- HHNumberOfCattleOwned - Applies with those with more than 200
SELECT @HHNumberOfCattleOwned_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHNumberOfCattleOwned_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHNumberOfCattleOwnedConstantValue = Id    from HWSConstants    WHERE Name =@HHNumberOfCattleOwned_Constant;
SET @HHNumberOfCattleOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 200 THEN 200  WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS CatttleOwned    
FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Cattle'    WHERE T1.Id=@HouseholdId);


--- HHNumberOfSheepGoatsOwned -- Applies with those having more than 650
SELECT @HHNumberOfSheepGoatsOwned_Weight =  T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHNumberOfSheepGoatsOwned_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHNumberOfSheepGoatsOwnedConstantValue = Id    from HWSConstants    WHERE Name =@HHNumberOfSheepGoatsOwned_Constant;
SET @HHNumberOfSheepGoatsOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 650  THEN 650 WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfSheepGoatsOwned    FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='GoatsSheeps'    WHERE T1.Id=@HouseholdId);
     


-- HHNumberOfDonkeysOwned
 SELECT @HHNumberOfDonkeysOwned_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@HHNumberOfDonkeysOwned_Constant AND T1.CategoryId=@CategoryId;
SELECT @HHNumberOfDonkeysOwnedConstantValue = Id    from HWSConstants    WHERE Name =@HHNumberOfDonkeysOwned_Constant;
SET @HHNumberOfDonkeysOwned = (SELECT (CASE         WHEN SUM(T2.AssetNumber) > 100 THEN 100 WHEN SUM(T2.AssetNumber) > 0   THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfDonkeysOwned FROM Households T1        
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId        
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Donkeys'    WHERE T1.Id=@HouseholdId);



-- Bakool
SELECT @Bakool_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Bakool_Constant AND T1.CategoryId=@CategoryId;
SELECT @BakoolConstantValue = Id    from HWSConstants    WHERE Name =@Bakool_Constant;
SET @Bakool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bakool    FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bakool' WHERE T1.Id=@HouseholdId);
      

--- Bari
SELECT @Bari_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Bari_Constant AND T1.CategoryId=@CategoryId;
SELECT @BariConstantValue = Id    from HWSConstants    WHERE Name =@Bari_Constant
SET @Bari = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bari    FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bari'
WHERE T1.Id=@HouseholdId);
     


---- Hiraan
SELECT @Hiraan_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Hiraan_Constant AND T1.CategoryId=@CategoryId;
SELECT @HiraanConstantValue =Id    from HWSConstants    WHERE Name =@Hiraan_Constant;
SET @Hiraan = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Hiraan    FROM Households T1 
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Hiraan'
WHERE T1.Id=@HouseholdId);
    

----- LowerShabelle
SELECT @LowerShabelle_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@LowerShabelle_Constant AND T1.CategoryId=@CategoryId;
SELECT @LowerShabelleConstantValue = Id    from HWSConstants    WHERE Name =@LowerShabelle_Constant;
SET @LowerShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS LowerShabelle    FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Lower Shabelle'    WHERE T1.Id=@HouseholdId);
       



--- WoqooyiGalbeed
SELECT @WoqooyiGalbeed_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@WoqooyiGalbeed_Constant AND T1.CategoryId=@CategoryId;
SELECT @WoqooyiGalbeedConstantValue = Id    from HWSConstants    WHERE Name =@WoqooyiGalbeed_Constant;
SET @WoqooyiGalbeed = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS WoqooyiGalbeed    FROM Households T1       
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Woqooyi Galbeed'    WHERE T1.Id=@HouseholdId);
       



--- MiddleShabelle
SELECT @MiddleShabelle_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@MiddleShabelle_Constant AND T1.CategoryId=@CategoryId;
SELECT @MiddleShabelleConstantValue = Id    from HWSConstants    WHERE Name =@MiddleShabelle_Constant;
SET @MiddleShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END)AS MiddleShabelle    FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Middle Shabelle'    WHERE T1.Id=@HouseholdId);
      

--- Mudug
SELECT @Mudug_Weight =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Mudug_Constant AND T1.CategoryId=@CategoryId;
SELECT @MudugConstantValue = Id    from HWSConstants    WHERE Name =@Mudug_Constant;
SET @Mudug = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Mudug    FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Mudug'    WHERE T1.Id=@HouseholdId);


--- Sanaag
 SELECT @Sanaag_Weight = T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Sanaag_Constant AND T1.CategoryId=@CategoryId;
SELECT @SanaagConstantValue =Id    from HWSConstants    WHERE Name =@Sanaag_Constant;
SET @Sanaag = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sanaag    FROM Households T1       
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sanaag'    WHERE T1.Id=@HouseholdId);
        

--- Sool
 SELECT @Sool_Weight  =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@Sool_Constant AND T1.CategoryId=@CategoryId
SELECT @SoolConstantValue =  Id    from HWSConstants    WHERE Name =@Sool_Constant;
SELECT @Sool = CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END     FROM Households T1        
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sool'    WHERE T1.Id=@HouseholdId 



--PTM CONSTANT
SELECT @PMTConstant_Weight  =T1.Weight    FROM HouseholdWelfareScoreWeightsConstantsView T1    WHERE T1.ConstantCode=@PMT_Constant AND T1.CategoryId=@CategoryId
SELECT @PMTConstantValue =  Id    from HWSConstants    WHERE Name =@PMT_Constant;

     ----Insert Into HWSScores
    INSERT INTO HWSScores(HouseholdId,ConstantResult,HWSConstantId,Score,CreatedOn)
       SELECT @HouseholdId , @HouseHoldSize_Size, @HouseHoldSizeConstantValue , (@HouseHoldSize_Weight * @HouseHoldSize_Size), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @SquaredHouseHoldSize, @SquaredHouseHoldSizeConstantValue , (@SquaredHouseHoldSize_Weight * @SquaredHouseHoldSize), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsHeadWidowedFemale, @HeadWidowedFemaleContantValue , (@HeadWidowedFemale_Weight * @IsHeadWidowedFemale), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsEducationHHheadSecodaryHigher, @EducationHHheadSecodaryHigherConstantValue , (@EducationHHheadSecodaryHigher_Weight * @IsEducationHHheadSecodaryHigher), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasChildren04YearsOld, @HHHasChildren04YearsOldConstantValue , (@HHHasChildren04YearsOld_Weight * @HHHasChildren04YearsOld), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HasNumberOfWorkingAgeMembersNotWorking, @NumberOfWorkingAgeMembersNotWorkingConstantValue , (@NumberOfWorkingAgeMembersNotWorking_Weight * @HasNumberOfWorkingAgeMembersNotWorking), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @AtLeastOneMemberOwnsBusiness, @AtLeastOneMemberOwnsBusinessConstantValue , (@AtLeastOneMemberOwnsBusiness_Weight * @AtLeastOneMemberOwnsBusiness), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @AtLeastOneMemberWorksForHHBusiness, @AtLeastOneMemberWorksForHHBusinessConstantvalue , (@AtLeastOneMemberWorksForHHBusiness_Weight * @AtLeastOneMemberWorksForHHBusiness), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @AtLeastOneMemberEmployedInServices, @AtLeastOneMemberEmployedInServicesConstantValue , (@AtLeastOneMemberEmployedInServices_Weight * @AtLeastOneMemberEmployedInServices), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasMembersAbove65, @HHHasMembersAbove65ConstantValue , (@HHHasMembersAbove65_Weight * @HHHasMembersAbove65), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsNomadicHousehold, @NomadicHouseholdConstantValue , (@NomadicHousehold_Weight * @IsNomadicHousehold), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsIDPHouseholdFor5Years, @IDPHouseholdFor5YearsConstantValue , (@IDPHouseholdFor5Years_Weight * @IsIDPHouseholdFor5Years), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsHHLivesSeprateApartment, @HHLivesSeprateApartmentConstantValue , (@HHLivesSeprateApartment_Weight * @IsHHLivesSeprateApartment), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @IsHHLivesInVilla, @HHLivesInVillaConstantValue , (@HHLivesInVilla_Weight * @IsHHLivesInVilla), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HasMembersWhoReadWrite15, @MembersWhoReadWrite15ConstantValue , (@MembersWhoReadWrite15_Weight * @HasMembersWhoReadWrite15), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHLivesInTent, @HHLivesInTentConstantValue , (@HHLivesInTent_Weight * @HHLivesInTent), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @WaterPipedDwelling, @WaterPipedDwellingConstantValue , (@WaterPipedDwelling_Weight * @WaterPipedDwelling), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @WaterPipedYard, @WaterPipedYardConstantValue , (@WaterPipedYard_Weight * @WaterPipedYard), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @WaterBroughtInTanker, @WaterBroughtInTankerConstantValue , (@WaterBroughtInTanker_Weight * @WaterBroughtInTanker), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @LightingSourceElectricity, @LightingSourceElectricityConstantValue , (@LightingSourceElectricity_Weight * @LightingSourceElectricity), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @CookingFuelWood, @CookingFuelWoodConstantValue , (@CookingFuelWood_Weight * @CookingFuelWood), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @CookingFuelWaste, @CookingFuelWasteConstantValue , (@CookingFuelWaste_Weight * @CookingFuelWaste), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @ToiletType, @ToiletTypeConstantValue , (@ToiletType_Weight * @ToiletType), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @FlooringTypeMud, @FlooringTypeMudConstantValue , (@FlooringTypeMud_Weight * @FlooringTypeMud), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @RoofingTypeTile, @RoofingTypeTileConstantValue , (@RoofingTypeTile_Weight * @RoofingTypeTile), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @RoofingTypeWoodGrassPlasticOther, @RoofingTypeWoodGrassPlasticOtherConstantValue , (@RoofingTypeWoodGrassPlasticOther_Weight * @RoofingTypeWoodGrassPlasticOther), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHAccessAgriculturalland1HactoreOrGreater, @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue , (@HHHAccessAgriculturalland1HactoreOrGreater_Weight * @HHHAccessAgriculturalland1HactoreOrGreater), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHAccessNonAgriculturalland, @HHHAccessNonAgriculturallandConstantValue , (@HHHAccessNonAgriculturalland_Weight * @HHHAccessNonAgriculturalland), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasRefrigerator, @HHHasRefrigeratorConstantValue , (@HHHasRefrigerator_Weight * @HHHasRefrigerator), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasWashingmachine, @HHHasWashingmachineConstantValue , (@HHHasWashingmachine_Weight * @HHHasWashingmachine), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasGasStove, @HHHasGasStoveConstantvalue , (@HHHasGasStove_Weight * @HHHasGasStove), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasTV, @HHHasTVConstantValue , (@HHHasTV_Weight * @HHHasTV), @CurrentTimeStamp
UNION
        SELECT @HouseholdId , @HHHasComputer , @HHHasComputerConstantValue , (@HHHasComputer_Weight * @HHHasComputer), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasSolarPanel, @HHHasSolarPanelConstantValue , (@HHHasSolarPanel_Weight * @HHHasSolarPanel), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasGenerator, @HHHasGeneratorConstantValue , (@HHHasGenerator_Weight * @HHHasGenerator), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasMotorCycle, @HHHasMotorCycleConstantValue , (@HHHasMotorCycle_Weight * @HHHasMotorCycle), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHHasCar, @HHHasCarConstantValue , (@HHHasCar_Weight * @HHHasCar), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHNumberOfCattleOwned, @HHNumberOfCattleOwnedConstantValue , (@HHNumberOfCattleOwned_Weight * @HHNumberOfCattleOwned), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHNumberOfSheepGoatsOwned, @HHNumberOfSheepGoatsOwnedConstantValue , (@HHNumberOfSheepGoatsOwned_Weight * @HHNumberOfSheepGoatsOwned), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @HHNumberOfDonkeysOwned, @HHNumberOfDonkeysOwnedConstantValue , (@HHNumberOfDonkeysOwned_Weight * @HHNumberOfDonkeysOwned), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Bakool, @BakoolConstantValue , (@Bakool_Weight * @Bakool), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Bari, @BariConstantValue , (@Bari_Weight * @Bari), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Hiraan, @HiraanConstantValue , (@Hiraan_Weight * @Hiraan), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @LowerShabelle, @LowerShabelleConstantValue , (@LowerShabelle_Weight * @LowerShabelle), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @WoqooyiGalbeed, @WoqooyiGalbeedConstantValue , (@WoqooyiGalbeed_Weight * @WoqooyiGalbeed), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @MiddleShabelle, @MiddleShabelleConstantValue , (@MiddleShabelle_Weight * @MiddleShabelle), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Mudug, @MudugConstantValue , (@Mudug_Weight * @Mudug), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Sanaag, @SanaagConstantValue , (@Sanaag_Weight * @Sanaag), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @Sool, @SoolConstantValue , (@Sool_Weight * @Sool), @CurrentTimeStamp
    UNION
        SELECT @HouseholdId , @LivesUrbanArea, @UrbanAreaConstantValue , (@UrbanArea_Weight * @LivesUrbanArea), @CurrentTimeStamp
    UNION
    SELECT @HouseholdId , 1, @PMTConstantValue , @PMTConstant_Weight, @CurrentTimeStamp
   
     SELECT @TotalScore = CAST(SUM(Score) AS FLOAT)    FROM HWSScores    WHERE HouseholdId = @HouseholdId;
      ---Update Household Score
     UPDATE Households Set CRF13WelfareScore = @TotalScore WHERE Id = @HouseholdId;
     --  SELECT  @TotalScore  AS TotalScore

SELECT @TotalScore AS TotalScore
END
GO


