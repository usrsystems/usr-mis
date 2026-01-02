
CREATE      PROC [dbo].[RunHouseholdsVariabilityCheck]
@VariabilityId INT
AS 
BEGIN
DECLARE @YesSystemCodeDetailId INT;
DECLARE @NoSystemCodeDetailId INT;
DECLARE @CategoryId INT;
DECLARE @IsHouseholdHeadWidowed VARCHAR(50)
DECLARE @TotalScore FLOAT;
DECLARE @WelfareScoreMatchVariableId INT;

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

DECLARE @Age_15_And_Below DATETIME;
SET @Age_15_And_Below = DATEADD(YEAR, -15, GETDATE())

---Age 15 and above
DECLARE @Age_15_And_Above DATETIME;
SET @Age_15_And_Above = DATEADD(YEAR, -15, GETDATE())

--Age above 65 Years
DECLARE @Age_65_And_Above DATETIME;
SET @Age_65_And_Above = DATEADD(YEAR, -65, GETDATE())

---Age between 0 and 4 Years
DECLARE @Age_0_And_4 DATETIME;
SET @Age_0_And_4 = DATEADD(YEAR, -4, GETDATE())

-- Age 10 and Above
DECLARE @Age_10_And_Above DATETIME;
SET @Age_10_And_Above = DATEADD(YEAR, -10, GETDATE())

DECLARE @HouseHoldSize_Constant VARCHAR(100) ='HouseHoldSize';
DECLARE @HouseHoldSize_VariableId INT;


DECLARE @HeadWidowedFemale_Constant VARCHAR(100) ='HeadWidowedFemale';
DECLARE @HeadWidowedFemaleContantValue INT;

DECLARE @EducationHHheadSecodaryHigher_Constant VARCHAR(100) ='EducationHHheadSecodaryHigher';
DECLARE @EducationHHheadSecodaryHigherConstantValue INT;

DECLARE @HHHasChildren04YearsOld_Constant VARCHAR(100) ='HHHasChildren0-4YearsOld';
DECLARE @HHHasChildren04YearsOldConstantValue INT;

DECLARE @NumberOfWorkingAgeMembersNotWorking_Constant VARCHAR(100) ='NumberOfWorkingAgeMembersNotWorking';
DECLARE @NumberOfWorkingAgeMembersNotWorkingConstantValue INT;

DECLARE @AtLeastOneMemberOwnsBusiness_Constant VARCHAR(100) ='AtLeastOneMemberOwnsBusiness';
DECLARE @AtLeastOneMemberOwnsBusinessConstantValue INT;


DECLARE @AtLeastOneMemberWorksForHHBusiness_Constant VARCHAR(100) ='AtLeastOneMemberWorksForHHBusiness';
DECLARE @AtLeastOneMemberWorksForHHBusinessConstantvalue INT;

DECLARE @AtLeastOneMemberEmployedInServices_Constant VARCHAR(100) ='AtLeastOneMemberEmployedInServices';
DECLARE @AtLeastOneMemberEmployedInServicesConstantValue INT;

DECLARE @UrbanArea_Constant VARCHAR(100) ='UrbanArea';
DECLARE @UrbanAreaConstantValue INT;

DECLARE @HHHasMembersAbove65_Constant VARCHAR(100) ='HHHasMembers65+';
DECLARE @HHHasMembersAbove65ConstantValue INT;

DECLARE @NomadicHousehold_Constant VARCHAR(100) ='NomadicHousehold';
DECLARE @NomadicHouseholdConstantValue INT;

DECLARE @IDPHouseholdFor5Years_Constant VARCHAR(100) ='IDPHouseholdFor5Years';
DECLARE @IDPHouseholdFor5YearsConstantValue INT;


DECLARE @HHLivesSeprateApartment_Constant VARCHAR(100) ='HHLivesSeprateApartment';
DECLARE @HHLivesSeprateApartmentConstantValue INT;

DECLARE @HHLivesInVilla_Constant VARCHAR(100) ='HHLivesInVilla';
DECLARE @HHLivesInVillaConstantValue INT;


DECLARE @MembersWhoReadWrite15_Constant VARCHAR(100) ='MembersWhoRead';
DECLARE @MembersWhoReadWrite15ConstantValue INT;
DECLARE @HHLivesInTent_Constant VARCHAR(100) ='HHLivesInTent';
DECLARE @HHLivesInTentConstantValue INT;

DECLARE @WaterPipedDwelling_Constant VARCHAR(100) ='WaterPipedDwelling';
DECLARE @WaterPipedDwellingConstantValue INT;


DECLARE @WaterPipedYard_Constant VARCHAR(100) ='WaterPipedYard';
DECLARE @WaterPipedYardConstantValue INT;


DECLARE @WaterBroughtInTanker_Constant VARCHAR(100) ='WaterBroughtInTanker';
DECLARE @WaterBroughtInTankerConstantValue INT;

DECLARE @LightingSourceElectricity_Constant VARCHAR(100) ='LightingSourceElectricity';
DECLARE @LightingSourceElectricityConstantValue INT;

DECLARE @CookingFuelWood_Constant VARCHAR(100) ='CookingFuelWood';
DECLARE @CookingFuelWoodConstantValue INT;

DECLARE @CookingFuelWaste_Constant VARCHAR(100) ='CookingFuelWaste';
DECLARE @CookingFuelWasteConstantValue INT;

DECLARE @ToiletType_Constant VARCHAR(100) ='ToiletType';
DECLARE @ToiletTypeConstantValue INT;

DECLARE @FlooringTypeMud_Constant VARCHAR(100) ='FlooringTypeMud';
DECLARE @FlooringTypeMudConstantValue INT;


DECLARE @RoofingTypeTile_Constant VARCHAR(100) ='RoofingTypeTile';
DECLARE @RoofingTypeTileConstantValue INT;
DECLARE @RoofingTypeTile_Weight FLOAT;
DECLARE @RoofingTypeTile INT;


DECLARE @RoofingTypeWoodGrassPlasticOther_Constant VARCHAR(100) ='RoofingTypeWoodGrassPlasticOther';
DECLARE @RoofingTypeWoodGrassPlasticOtherConstantValue INT;

DECLARE @HHHAccessAgriculturalland1HactoreOrGreater_Constant VARCHAR(100) ='HHHAccessAgriculturalland1HactoreOrGreater';
DECLARE @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue INT;


DECLARE @HHHAccessNonAgriculturalland_Constant VARCHAR(100) ='HHHAccessNonAgriculturalland';
DECLARE @HHHAccessNonAgriculturallandConstantValue INT;


DECLARE @HHHasRefrigerator_Constant VARCHAR(100) ='HHHasRefrigerator';
DECLARE @HHHasRefrigeratorConstantValue  INT;


DECLARE @HHHasWashingmachine_Constant VARCHAR(100) ='HHHasWashingmachine';
DECLARE @HHHasWashingmachineConstantValue  INT;


DECLARE @HHHasGasStove_Constant VARCHAR(100) ='HHHasGasStove';
DECLARE @HHHasGasStoveConstantvalue  INT;


DECLARE @HHHasTV_Constant VARCHAR(100) ='HHHasTV';
DECLARE @HHHasTVConstantValue  INT;


DECLARE @HHHasComputer_Constant VARCHAR(100) ='HHHasComputer';
DECLARE @HHHasComputerConstantValue  INT;


DECLARE @HHHasSolarPanel_Constant VARCHAR(100) ='HHHasSolarPanel';
DECLARE @HHHasSolarPanelConstantValue  INT;


DECLARE @HHHasGenerator_Constant VARCHAR(100) ='HHHasGenerator';
DECLARE @HHHasGeneratorConstantValue  INT;


DECLARE @HHHasMotorCycle_Constant VARCHAR(100) ='HHHasMotorCycle';
DECLARE @HHHasMotorCycleConstantValue  INT;


DECLARE @HHHasCar_Constant VARCHAR(100) ='HHHasCar';
DECLARE @HHHasCarConstantValue  INT;


DECLARE @HHNumberOfCattleOwned_Constant VARCHAR(100) ='HHNumberOfCattleOwned';
DECLARE @HHNumberOfCattleOwnedConstantValue  INT;

DECLARE @HHNumberOfSheepGoatsOwned_Constant VARCHAR(100) ='HHNumberOfSheepGoatsOwned';
DECLARE @HHNumberOfSheepGoatsOwnedConstantValue  INT;


DECLARE @HHNumberOfDonkeysOwned_Constant VARCHAR(100) ='HHNumberOfDonkeysOwned';
DECLARE @HHNumberOfDonkeysOwnedConstantValue  INT;

DECLARE @Bakool_Constant VARCHAR(100) ='Bakool';
DECLARE @BakoolConstantValue  INT;

DECLARE @Bari_Constant VARCHAR(100) ='Bari';
DECLARE @BariConstantValue  INT;

DECLARE @Hiraan_Constant VARCHAR(100) ='Hiraan';
DECLARE @HiraanConstantValue  INT;

DECLARE @LowerShabelle_Constant VARCHAR(100) ='LowerShabelle';
DECLARE @LowerShabelleConstantValue  INT;

DECLARE @WoqooyiGalbeed_Constant VARCHAR(100) ='WoqooyiGalbeed';
DECLARE @WoqooyiGalbeedConstantValue  INT;

DECLARE @MiddleShabelle_Constant VARCHAR(100) ='MiddleShabelle';
DECLARE @MiddleShabelleConstantValue  INT;

DECLARE @Mudug_Constant VARCHAR(100) ='Mudug';
DECLARE @MudugConstantValue  INT;

DECLARE @Sanaag_Constant VARCHAR(100) ='Sanaag';
DECLARE @SanaagConstantValue  INT;

DECLARE @Sool_Constant VARCHAR(100) ='Sool';
DECLARE @SoolConstantValue  INT;


DECLARE @Togdheer_Constant VARCHAR(100) ='Togdheer';
DECLARE @TogdheerConstantValue  INT;


--Assign Variables
select @HeadWidowedFemaleContantValue = Id
FROM VariabilityVariables
WHERE Code = @HeadWidowedFemale_Constant;



SELECT @HouseHoldSize_VariableId = Id
FROM VariabilityVariables
WHERE Code = @HouseHoldSize_Constant;


select @EducationHHheadSecodaryHigherConstantValue = Id
FROM VariabilityVariables
WHERE Code = @EducationHHheadSecodaryHigher_Constant;



SELECT @HHHasChildren04YearsOldConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHHasChildren04YearsOld_Constant;


SELECT @NumberOfWorkingAgeMembersNotWorkingConstantValue = Id
FROM VariabilityVariables
WHERE Code = @NumberOfWorkingAgeMembersNotWorking_Constant;



SELECT @AtLeastOneMemberOwnsBusinessConstantValue = Id
FROM VariabilityVariables
WHERE Code = @AtLeastOneMemberOwnsBusiness_Constant;


SELECT @AtLeastOneMemberEmployedInServicesConstantValue = Id
FROM VariabilityVariables
WHERE Code = @AtLeastOneMemberEmployedInServices_Constant;


SELECT @HHHasMembersAbove65ConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHHasMembersAbove65_Constant;



SELECT @IDPHouseholdFor5YearsConstantValue = Id
FROM VariabilityVariables
WHERE Code = @IDPHouseholdFor5Years_Constant;


SELECT @NomadicHouseholdConstantValue = Id
FROM VariabilityVariables
WHERE Code = @NomadicHousehold_Constant;

SELECT @HHLivesSeprateApartmentConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHLivesSeprateApartment_Constant;

SELECT @HHLivesInVillaConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHLivesInVilla_Constant;


SELECT @MembersWhoReadWrite15ConstantValue = Id
FROM VariabilityVariables
WHERE Code = @MembersWhoReadWrite15_Constant;


SELECT @WaterPipedDwellingConstantValue = Id
FROM VariabilityVariables
WHERE Code = @WaterPipedDwelling_Constant;



SELECT @WaterPipedYardConstantValue = Id
FROM VariabilityVariables
WHERE Code = @WaterPipedYard_Constant;


SELECT @WaterBroughtInTankerConstantValue = Id
FROM VariabilityVariables
WHERE Code = @WaterBroughtInTanker_Constant;


SELECT @LightingSourceElectricityConstantValue = Id
FROM VariabilityVariables
WHERE Code = @LightingSourceElectricity_Constant;


SELECT @CookingFuelWoodConstantValue = Id
FROM VariabilityVariables
WHERE Code = @CookingFuelWood_Constant;


SELECT @CookingFuelWasteConstantValue = Id
FROM VariabilityVariables
WHERE Code = @CookingFuelWaste_Constant;


SELECT @ToiletTypeConstantValue = Id
FROM VariabilityVariables
WHERE Code = @ToiletType_Constant;



SELECT @FlooringTypeMudConstantValue = Id
FROM VariabilityVariables
WHERE Code = @FlooringTypeMud_Constant;

SELECT @RoofingTypeTileConstantValue = Id
FROM VariabilityVariables
WHERE Code = @RoofingTypeTile_Constant;



SELECT @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHHAccessAgriculturalland1HactoreOrGreater_Constant;


SELECT @HHHAccessNonAgriculturallandConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHHAccessNonAgriculturalland_Constant;


SELECT @RoofingTypeWoodGrassPlasticOtherConstantValue = Id
FROM VariabilityVariables
WHERE Code = @RoofingTypeWoodGrassPlasticOther_Constant;


SELECT @HHHasRefrigeratorConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHHasRefrigerator_Constant;


SELECT @HHLivesInTentConstantValue = Id
FROM VariabilityVariables
WHERE Code = @HHLivesInTent_Constant;

SELECT @WelfareScoreMatchVariableId = Id
FROM VariabilityVariables
WHERE Name = 'Welfare_Score_Match';

DELETE FROM VariabilityVariablesResults WHERE HeaderId=@VariabilityId



----Insert Into variability Results table 
INSERT INTO VariabilityVariablesResults
(VariableId,HeaderId,MismatchResult,HouseholdId)

-- Household Size
                                                                                                                                                                                                                SELECT
        @HouseHoldSize_VariableId AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN COUNT(T1.Id) = COUNT(T6.Id) THEN 1
ELSE 0
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
        LEFT JOIN ThirdPartyHouseholdMembers T6 ON T4.Id = T6.HouseholdId
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId


UNION
-- Head Widowed -Check for widow head in HouseholdMembers

SELECT
        @HeadWidowedFemaleContantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN SystemCodeDetailView T2 ON T1.MaritalStatusId = T2.Id
                                AND T2.ParentCode = 'MAS' AND T2.Code = 'Widowed'
                        INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId = T3.Id
                                AND T3.ParentCode = 'Relationship' AND T3.Code = 'Self'
                        INNER JOIN SystemCodeDetailView T4 ON T1.SexId = T4.Id
                                AND T4.ParentCode = 'Sex' AND T4.Code = 'Female'
                WHERE T1.HouseholdId = T9.Id) > 0

                AND
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN SystemCodeDetailView T5 ON T6.MaritalStatusId = T5.Id
                                AND T5.ParentCode = 'MAS' AND T5.Code = 'Widowed'
                        INNER JOIN SystemCodeDetailView T7 ON T6.RelationshipId = T7.Id
                                AND T7.ParentCode = 'Relationship' AND T7.Code = 'Self'
                        INNER JOIN SystemCodeDetailView T8 ON T6.SexId = T8.Id
                                AND T8.ParentCode = 'Sex' AND T8.Code = 'Female'
                WHERE T6.HouseholdId = T11.Id) > 0
THEN 1  -- Both are widowed females
ELSE 0  -- Either one or both are not widowed females
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T9 ON T1.HouseholdId = T9.Id
        INNER JOIN ThirdPartySampleDetails T10 ON T9.Id = T10.HouseholdId
        INNER JOIN ThirdPartyHouseholds T11 ON T10.Id = T11.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T13 ON T9.Id = T13.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T13.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T9.Id, T11.Id

UNION



-- EducationHHheadSecodaryHigher

SELECT
        @EducationHHheadSecodaryHigherConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household head has secondary or higher education
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN SystemCodeDetailView T2 ON T1.HighestSchoolLevelId = T2.Id
                                AND T2.ParentCode = 'SL'
                                AND T2.Code NOT IN ('Pre-school', 'Lower primary(class 1 - 5)')
                        INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId = T3.Id
                                AND T3.ParentCode = 'Relationship'
                                AND T3.Code = 'Self'
                WHERE T1.HouseholdId = T9.Id) > 0
                AND
                -- Check if the third-party member has secondary or higher education
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN SystemCodeDetailView T5 ON T6.HighestSchoolLevelId = T5.Id
                                AND T5.ParentCode = 'SL'
                                AND T5.Code NOT IN ('Pre-school', 'Lower primary(class 1 - 5)')
                        INNER JOIN SystemCodeDetailView T7 ON T6.RelationshipId = T7.Id
                                AND T7.ParentCode = 'Relationship'
                                AND T7.Code = 'Self'
                WHERE T6.HouseholdId = T11.Id) > 0
THEN 1  -- Both have secondary or higher education
ELSE 0 -- Either one or both do not have secondary or higher education
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T9 ON T1.HouseholdId = T9.Id
        INNER JOIN ThirdPartySampleDetails T10 ON T9.Id = T10.HouseholdId
        INNER JOIN ThirdPartyHouseholds T11 ON T10.Id = T11.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T13 ON T9.Id = T13.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T13.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T9.Id, T11.Id


UNION

-- HHHasChildren04YearsOld
SELECT
        @HHHasChildren04YearsOldConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if there are children between 0 and 4 in the household
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                WHERE T1.HouseholdId = T2.Id
                        AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) BETWEEN 0 AND 4
                        AND T1.DateOfBirth <= T2.SurveyDate) > 0
                AND
                -- Check if there are children between 0 and 4 in the third-party household
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN ThirdPartyHouseholds T7 ON T6.HouseholdId = T7.Id
                        INNER JOIN ThirdPartySampleDetails T8 ON T7.ThirdPartySampleDetailId = T8.Id
                WHERE T6.HouseholdId = T4.Id
                        AND DATEDIFF(YEAR, T6.DateOfBirth, T7.SurveyDate) BETWEEN 0 AND 4
                        AND T6.DateOfBirth <= T7.SurveyDate) > 0
THEN 1  -- Both household and third-party have children between 0 and 4
ELSE 0  -- Either one or both do not have children between 0 and 4
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION
-- NumberOfWorkingAgeMembersNotWorking

SELECT
        @NumberOfWorkingAgeMembersNotWorkingConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if there are household members aged 10 or older who haven't worked in the given month
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                WHERE T1.HouseholdId = t2.Id
                        AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 10
                        AND T1.HasWorkedInMonthId = @NoSystemCodeDetailId) > 0
                AND
                -- Check if there are third-party members aged 10 or older who haven't worked in the given month
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN ThirdPartyHouseholds T7 ON T6.HouseholdId = T7.Id
                        INNER JOIN ThirdPartySampleDetails T8 ON T7.ThirdPartySampleDetailId = T8.Id
                WHERE T6.HouseholdId = T7.Id
                        AND DATEDIFF(YEAR, T6.DateOfBirth, T7.SurveyDate) >= 10
                        AND T6.HasWorkedInMonthId = @NoSystemCodeDetailId) > 0
THEN 1  -- Both household and third-party members are aged 10 or older and haven't worked
ELSE 0  -- Either one or both do not meet the criteria
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
  INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION
-- AtLeastOneMemberOwnsBusiness
SELECT
        @AtLeastOneMemberOwnsBusinessConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if any household members own a business
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN SystemCodeDetails T2 ON T1.MonthMainActivityId = T2.Id AND T2.Code = 'OwnBusiness'
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if any third-party members own a business
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN SystemCodeDetails T5 ON T6.MonthMainActivityId = T5.Id AND T5.Code = 'OwnBusiness'
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                WHERE T6.HouseholdId = T3.Id) > 0
THEN 1  -- Both household and third-party members own a business
ELSE 0  -- Either one or both do not own a business
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION
-- AtLeastOneMemberWorksForHHBusiness

SELECT
        @AtLeastOneMemberEmployedInServicesConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if any household members work for the family business
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN SystemCodeDetails T2 ON T1.MonthMainActivityId = T2.Id AND T2.Code = 'FamilyMemberBusiness'
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if any third-party members work for the family business
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN SystemCodeDetails T5 ON T6.MonthMainActivityId = T5.Id AND T5.Code = 'FamilyMemberBusiness'
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                WHERE T6.HouseholdId = T6.HouseholdId) > 0
THEN 1  -- Both household and third-party members work for the family business
ELSE 0  -- Either one or both do not work for the family business
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id




/*
-- URbanArea
SELECT @UrbanArea_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@UrbanArea_Constant AND T1.CategoryId=@CategoryId;


SELECT @UrbanAreaConstantValue = Id
from HWSConstants
WHERE Name =@UrbanArea_Constant;

*/



UNION

-- HHHasMembersAbove65
SELECT
        @HHHasMembersAbove65ConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if there are household members who are 65 or older
(SELECT COUNT(1)
          FROM HouseholdMembers T1
                        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                WHERE T1.HouseholdId = T2.Id AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 65) > 0
                AND
                -- Check if there are third-party members who are 65 or older
                (SELECT COUNT(1)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN ThirdPartyHouseholds T7 ON T6.HouseholdId = T7.Id
                        INNER JOIN ThirdPartySampleDetails T8 ON T7.ThirdPartySampleDetailId = T8.Id
                WHERE T6.HouseholdId = T7.Id
                        AND DATEDIFF(YEAR, T6.DateOfBirth, T7.SurveyDate) >= 65) > 0
THEN 1  -- Both household and third-party members are 65 or older
ELSE 0  -- Either one or both are not 65 or older
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION

-- NomadicHousehold
SELECT
        @NomadicHouseholdConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household is marked as a nomadic household
(SELECT COUNT(1)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                WHERE T1.HouseholdId = T2.Id AND T1.IsNomadHouseholdId = @YesSystemCodeDetailId) > 0
                AND
                -- Check if the third-party household is marked as a nomadic household
                (SELECT COUNT(1)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T7 ON T6.HouseholdId = T7.Id
                WHERE T6.HouseholdId = T7.Id AND T6.IsNomadHouseholdId = @YesSystemCodeDetailId) > 0
THEN 1  -- Both household and third-party households are nomadic
ELSE 0  -- Either one or both are not nomadic
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id



UNION


-- IDPHouseholdFor5Years
SELECT
        @IDPHouseholdFor5YearsConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household is identified as an IDP household
(SELECT COUNT(1)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.YearsDisplacedId = T2.Id AND T2.ParentCode = 'IDPYears'
                                AND T2.Code NOT IN ('BETWEEN1AND2YESRS', 'BETWEEN2AND3YEARS', 'BETWEEN3AND4YEARS', 'BETWEEN4AND5YEARS')
                WHERE T1.HouseholdId = T3.Id AND T1.IsIdpHouseholdId = @YesSystemCodeDetailId) > 0
                AND
                -- Check if the third-party household is identified as an IDP household
                (SELECT COUNT(1)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
INNER JOIN SystemCodeDetailView T7 ON T6.YearsDisplacedId = T7.Id AND T7.ParentCode = 'IDPYears'
                                AND T7.Code NOT IN ('BETWEEN1AND2YESRS', 'BETWEEN2AND3YEARS', 'BETWEEN3AND4YEARS', 'BETWEEN4AND5YEARS')
                WHERE T6.HouseholdId = T8.Id
                        AND T6.IsIdpHouseholdId = @YesSystemCodeDetailId) > 0
THEN 1  -- Both household and third-party households are IDP households
ELSE 0  -- Either one or both are not IDP households
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- HHLivesSeprateApartment

SELECT
        @HHLivesSeprateApartmentConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household lives in an apartment
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId = T2.Id AND T2.ParentCode = 'HouseTypes' AND T2.Code = 'Apartment'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household lives in an apartment
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.HouseTypeId = T7.Id AND T7.ParentCode = 'HouseTypes' AND T7.Code = 'Apartment'
                WHERE T6.HouseholdId = T8.Id) > 0

THEN 1  -- Both household and third-party households live in an apartment
ELSE 0  -- Either one or both do not live in an apartment
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION

-- HHLivesInVilla

SELECT
        @HHLivesInVillaConstantValue AS VariableId,
        @VariabilityId AS HeaderId,

        CASE 
WHEN 
-- Check if the household lives in a villa
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId = T2.Id AND T2.ParentCode = 'HouseTypes' AND T2.Code = 'Villa'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household lives in a villa
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.HouseTypeId = T7.Id AND T7.ParentCode = 'HouseTypes' AND T7.Code = 'Villa'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households live in a villa
ELSE 0  -- Either one or both do not live in a villa
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
      INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION
-- MembersWhoReadWrite15

SELECT
        @MembersWhoReadWrite15ConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household member is 15 or older, can read, and can write
(SELECT COUNT(T1.Id)
                FROM HouseholdMembers T1
                        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
                WHERE T1.HouseholdId = t2.Id
                        AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 15 -- Member is 15 or older
                        AND T1.MemberCanReadId = @YesSystemCodeDetailId -- Member can read
                        AND T1.MemberCanWriteId = @YesSystemCodeDetailId) > 0
                AND
                -- Check if the third-party household member is 15 or older, can read, and can write
                (SELECT COUNT(T6.Id)
                FROM ThirdPartyHouseholdMembers T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN ThirdPartySampleDetails T10 ON T8.ThirdPartySampleDetailId = T10.Id
                WHERE T6.HouseholdId = T8.Id
                        AND DATEDIFF(YEAR, T6.DateOfBirth, T8.SurveyDate) >= 15 -- Third-party member is 15 or older
                        AND T6.MemberCanReadId = @YesSystemCodeDetailId -- Third-party member can read
                        AND T6.MemberCanWriteId = @YesSystemCodeDetailId) > 0
THEN 1  -- Both household and third-party members meet the criteria
ELSE 0  -- Either one or both do not meet the criteria
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdMembers T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- HHLivesInTent
SELECT
        @HHLivesInTentConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household lives in a tent
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId = T2.Id
                                AND T2.ParentCode = 'HouseTypes'
                                AND T2.Code = 'Tent'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household lives in a tent
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.HouseTypeId = T7.Id
                                AND T7.ParentCode = 'HouseTypes'
                                AND T7.Code = 'Tent'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households live in a tent
ELSE 0  -- Either one or both do not live in a tent
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- WaterPipedDwelling
SELECT
        @WaterPipedDwellingConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has water piped to the dwelling
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId = T2.Id
                                AND T2.ParentCode = 'WaterSource'
                                AND T2.Code = 'WaterPipedDwelling'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has water piped to the dwelling
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.WaterSourceId = T7.Id
                                AND T7.ParentCode = 'WaterSource'
                                AND T7.Code = 'WaterPipedDwelling'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have water piped to the dwelling
ELSE 0  -- Either one or both do not have water piped to the yard
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id



UNION

-- WaterPipedYard
SELECT
        @WaterPipedYardConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has piped water to the yard
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId = T2.Id
                                AND T2.ParentCode = 'WaterSource'
                                AND T2.Code = 'WaterPipedYard'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has piped water to the yard
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.WaterSourceId = T7.Id
                                AND T7.ParentCode = 'WaterSource'
                                AND T7.Code = 'WaterPipedYard'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have water piped to the yard
ELSE 0  -- Either one or both do not have water piped to the yard
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION
-- WaterBroughtInTanker
SELECT
        @WaterBroughtInTankerConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household gets water from a tanker-truck
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId = T2.Id
                                AND T2.ParentCode = 'WaterSource'
                                AND T2.Code = 'Tanker-truck'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household gets water from a tanker-truck
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.WaterSourceId = T7.Id
                                AND T7.ParentCode = 'WaterSource'
                                AND T7.Code = 'Tanker-truck'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households get water from a tanker-truck
ELSE 0  -- Either one or both do not get water from a tanker-truck
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- LightingSourceElectricity
SELECT
        @LightingSourceElectricityConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has electricity as a lighting source
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.LightingSourceId = T2.Id AND T2.ParentCode = 'Electricity source' AND T2.Code = 'Electricity'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has electricity as a lighting source
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.LightingSourceId = T7.Id AND T7.ParentCode = 'Electricity source' AND T7.Code = 'Electricity'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have electricity as a lighting source
ELSE 0  -- Either one or both do not have electricity as a lighting source
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- CookingFuelWood
SELECT
        @CookingFuelWoodConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household uses wood as a cooking fuel
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
    INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId = T2.Id AND T2.ParentCode = 'CES' AND T2.Code = 'Wood'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household uses wood as a cooking fuel
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.EnergySourceId = T7.Id AND T7.ParentCode = 'CES' AND T7.Code = 'Wood'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households use wood as cooking fuel
ELSE 0  -- Either one or both do not use wood as cooking fuel
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

--CookingFuelWaste
SELECT
        @CookingFuelWasteConstantValue as VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household uses wood as cooking fuel
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId = T2.Id AND T2.ParentCode = 'CES' AND T2.Code = 'Wood'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household uses wood as cooking fuel
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.EnergySourceId = T7.Id AND T7.ParentCode = 'CES' AND T7.Code = 'Wood'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households use wood as cooking fuel
ELSE 0  -- Either one or both do not use wood as cooking fuel
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION


--- ToiletType

SELECT
        @ToiletTypeConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has a specified toilet type
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.LightingSourceId = T2.Id
                                AND T2.ParentCode = 'Toilet Type'
                                AND T2.Code IN ('OpenPitLatrine', 'NoToilet', 'NeighbourToilet', 'DryCompost', 'Shared toilet', 'Other')
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has a specified toilet type
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
        INNER JOIN SystemCodeDetailView T7 ON T6.LightingSourceId = T7.Id
                                AND T7.ParentCode = 'Toilet Type'
                                AND T7.Code IN ('OpenPitLatrine', 'NoToilet', 'NeighbourToilet', 'DryCompost', 'Shared toilet', 'Other')
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have one of the specified toilet types
ELSE 0  -- Either one or both do not have a specified toilet type
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION


-- FlooringTypeMud
SELECT

        @FlooringTypeMudConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has 'Mud/Sand' as the flooring type
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.FloorMaterialId = T2.Id AND T2.ParentCode = 'FloorMaterial' AND T2.Code = 'Mud/Sand'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has 'Mud/Sand' as the flooring type
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.FloorMaterialId = T7.Id AND T7.ParentCode = 'FloorMaterial' AND T7.Code = 'Mud/Sand'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have 'Mud/Sand' as the flooring type
ELSE 0  -- Either one or both do not have 'Mud/Sand' as the flooring type
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION

-- RoofingTypeTile
SELECT
        @RoofingTypeTileConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has 'Tiles' as the roofing type
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId = T2.Id
                                AND T2.ParentCode = 'RoofMaterial'
                                AND T2.Code = 'Tiles'
                WHERE T1.HouseholdId = T3.Id) > 0
                AND
                -- Check if the third-party household has 'Tiles' as the roofing type
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.RoofMaterialId = T7.Id
                                AND T7.ParentCode = 'RoofMaterial'
                                AND T7.Code = 'Tiles'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have 'Tiles' as the roofing type
ELSE 0  -- Either one or both do not have 'Tiles' as the roofing type
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- RoofingTypeWoodGrassPlasticOther
SELECT
        @RoofingTypeWoodGrassPlasticOtherConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has one of the specified roofing types ('Wood', 'Plastic', 'Grass', 'Other')
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T7 ON T1.HouseholdId = T7.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId = T2.Id
                                AND T2.ParentCode = 'RoofMaterial'
                                AND T2.Code IN ('Wood', 'Plastic', 'Grass', 'Other')
                WHERE T1.HouseholdId = T7.Id) > 0
                AND
                -- Check if the third-party household has one of the specified roofing types ('Wood', 'Plastic', 'Grass', 'Other')
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.RoofMaterialId = T7.Id
                                AND T7.ParentCode = 'RoofMaterial'
                                AND T7.Code IN ('Wood', 'Plastic', 'Grass', 'Other')
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have one of the specified roofing types
ELSE 0  -- Either one or both do not have one of the specified roofing types
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION

-- HHHAccessAgriculturalland1HactoreOrGreater
SELECT
        @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has TotalPlotsArea >= 1
(SELECT MAX(T1.TotalPlotsArea)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T9 ON T1.HouseholdId = T9.Id
                        INNER JOIN SystemCodeDetailView T2 ON T1.HasLandAccessId = T2.Id
                                AND T2.ParentCode = 'BA'
                                AND T2.Code = 'Yes'
                        INNER JOIN SystemCodeDetailView T3 ON T1.UnitOfMeasureId = T3.Id
                                AND T3.ParentCode = 'UnitOfMeasure'
                                AND T3.Code = 'Hectare'
                WHERE T1.HouseholdId = T9.Id) >= 1
                AND
                -- Check if the third-party household has TotalPlotsArea >= 1
                (SELECT MAX(T6.TotalPlotsArea)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T9 ON T6.HouseholdId = T9.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.HasLandAccessId = T7.Id
                                AND T7.ParentCode = 'BA'
                                AND T7.Code = 'Yes'
                        INNER JOIN SystemCodeDetailView T8 ON T6.UnitOfMeasureId = T8.Id
                                AND T8.ParentCode = 'UnitOfMeasure'
                                AND T8.Code = 'Hectare'
                WHERE T6.HouseholdId = T9.Id) >= 1
THEN 1  -- Both household and third-party household have TotalPlotsArea >= 1
ELSE 0  -- Either one or both do not have TotalPlotsArea >= 1
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id


UNION

-- HHHAccessNonAgriculturalland
SELECT

        @HHHAccessNonAgriculturallandConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has access to non-agricultural land
(SELECT COUNT(T1.HouseholdId)
                FROM HouseholdCharacteristics T1
                        INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
                WHERE T1.HouseholdId = T3.Id AND T1.HasNonAgriculturalLandId = @YesSystemCodeDetailId) > 0
                AND
                -- Check if the third-party household has access to non-agricultural land
                (SELECT COUNT(T6.HouseholdId)
                FROM ThirdPartyHouseholdCharacteristics T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                WHERE T6.HouseholdId = T8.Id AND T6.HasNonAgriculturalLandId = @YesSystemCodeDetailId) > 0
THEN 1  -- Both household and third-party household have access to non-agricultural land
ELSE 0  -- Either one or both do not have access to non-agricultural land
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
        INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T4.Id

UNION
-- HHHasRefrigerator
SELECT

        @HHHasRefrigeratorConstantValue AS VariableId,
        @VariabilityId AS HeaderId,
        CASE 
WHEN 
-- Check if the household has a refrigerator
(SELECT SUM(T2.AssetNumber)
                FROM HouseholdAssets T2
                        INNER JOIN Households T1 ON T2.HouseholdId = T1.Id
                        INNER JOIN SystemCodeDetailView T3 ON T2.AssetId = T3.Id
                                AND T3.ParentCode = 'Durable' AND T3.Code = 'Refrigerator'
                WHERE T2.HouseholdId = T1.Id) > 0
                AND
                -- Check if the third-party household has a refrigerator
                (SELECT SUM(T6.AssetNumber)
                FROM ThirdPartyHouseholdAssets T6
                        INNER JOIN ThirdPartyHouseholds T8 ON T6.HouseholdId = T8.Id
                        INNER JOIN SystemCodeDetailView T7 ON T6.AssetId = T7.Id
                                AND T7.ParentCode = 'Durable' AND T7.Code = 'Refrigerator'
                WHERE T6.HouseholdId = T8.Id) > 0
THEN 1  -- Both household and third-party households have a refrigerator
ELSE 0  -- Either one or both do not have a refrigerator
END AS IsMatching,
        T1.HouseholdId
FROM HouseholdCharacteristics T1
        INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        INNER JOIN ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
        INNER JOIN ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
        INNER JOIN VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
       INNER JOIN VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE T7.Id = @VariabilityId
GROUP BY T1.HouseholdId, T2.Id, T2.Id, T4.Id

UNION ALL
-- WelfareScore Match Comparison
SELECT
    @WelfareScoreMatchVariableId AS VariableId,
    @VariabilityId AS HeaderId,
    CASE
        WHEN T2.WelfareScore = T4.WelfareScore THEN 1 -- Returns 1 if scores match
        ELSE 0                                   -- Returns 0 if scores do not match
    END AS MismatchResult, -- Aligns with the 'MismatchResult' column name you provided
    T2.Id AS HouseholdId -- Use the HouseholdId from the Households table
FROM
    Households T2
INNER JOIN
    ThirdPartySampleDetails T3 ON T2.Id = T3.HouseholdId
INNER JOIN
    ThirdPartyHouseholds T4 ON T3.Id = T4.ThirdPartySampleDetailId
INNER JOIN
    VariabilityCheckDetails T5 ON T2.Id = T5.HouseholdId
INNER JOIN
    VariabilityCheckHeaders T7 ON T5.HeaderId = T7.Id
WHERE
    T7.Id = @VariabilityId
    AND @WelfareScoreMatchVariableId IS NOT NULL -- Ensures this block only runs if the VariableId was found
GROUP BY
    T2.Id, T2.WelfareScore, T4.WelfareScore;

/*
-- HHHasWashingmachine
SELECT @HHHasWashingmachine_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasWashingmachine_Constant AND T1.CategoryId=@CategoryId;

SELECT @HHHasWashingmachineConstantValue = Id
from HWSConstants
WHERE Name =@HHHasWashingmachine_Constant;

SET @HHHasWashingmachine = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasWashingmachine
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='WashingMachine'
WHERE T1.Id=@HouseholdId);



-- HHHasGasStove
SELECT @HHHasGasStove_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasGasStove_Constant AND T1.CategoryId=@CategoryId;


SELECT @HHHasGasStoveConstantvalue = Id
from HWSConstants
WHERE Name =@HHHasGasStove_Constant;


SET @HHHasGasStove = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasGasStove
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='GasStove'
WHERE T1.Id=@HouseholdId);





-- HHHasTV
SELECT @HHHasTV_Weight =(SELECT T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasTV_Constant AND T1.CategoryId=@CategoryId)


SELECT @HHHasTVConstantValue = Id
from HWSConstants
WHERE Name =@HHHasTV_Constant;


SET @HHHasTV = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasTV
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='TV'
WHERE T1.Id=@HouseholdId);



-- HHHasComputer
SELECT @HHHasComputer_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasComputer_Constant AND T1.CategoryId=@CategoryId;


SELECT @HHHasComputerConstantValue =Id
from HWSConstants
WHERE Name =@HHHasComputer_Constant;


SET @HHHasComputer = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasComputer
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='ComputerEquipment'
WHERE T1.Id=@HouseholdId);



-- HHHasSolarPanel
SELECT @HHHasSolarPanel_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasSolarPanel_Constant AND T1.CategoryId=@CategoryId;


SELECT @HHHasSolarPanelConstantValue = Id
from HWSConstants
WHERE Name =@HHHasSolarPanel_Constant;


SET @HHHasSolarPanel = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasSolarPanel
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='SolarPanel'
WHERE T1.Id=@HouseholdId);




--- HHGenerator
SELECT @HHHasGenerator_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasGenerator_Constant AND T1.CategoryId=@CategoryId;



SELECT @HHHasGeneratorConstantValue = Id
from HWSConstants
WHERE Name =@HHHasGenerator_Constant;

SET @HHHasGenerator = (
SELECT
CASE 
WHEN SUM(T2.AssetNumber) > 0 THEN 1
ELSE 0
END AS HHHasGenerator
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id = T2.HouseholdId
INNER JOIN SystemCodeDetailView T3
ON T2.AssetId = T3.Id
AND T3.ParentCode = 'Durable'
AND T3.Code = 'Generator'
WHERE T1.Id = @HouseholdId
);



-- HHHasMotorCycle
select @HHHasMotorCycle_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasMotorCycle_Constant AND T1.CategoryId=@CategoryId;

SELECT @HHHasMotorCycleConstantValue = Id
from HWSConstants
WHERE Name =@HHHasMotorCycle_Constant;

SET @HHHasMotorCycle = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasMotorCycle
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='MotorcycleScooter'
WHERE T1.Id=@HouseholdId);


-- HHHasCar
SELECT @HHHasCar_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHHasCar_Constant AND T1.CategoryId=@CategoryId;


SELECT @HHHasCarConstantValue = Id
from HWSConstants
WHERE Name =@HHHasCar_Constant;

SET @HHHasCar = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasCar
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code IN ('PrivateCar','Truck','MiniBus')
WHERE T1.Id=@HouseholdId);


-- HHNumberOfCattleOwned
SELECT @HHNumberOfCattleOwned_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHNumberOfCattleOwned_Constant AND T1.CategoryId=@CategoryId;

SELECT @HHNumberOfCattleOwnedConstantValue = Id
from HWSConstants
WHERE Name =@HHNumberOfCattleOwned_Constant;

SET @HHNumberOfCattleOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS CatttleOwned
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Cattle'
WHERE T1.Id=@HouseholdId);



--- HHNumberOfSheepGoatsOwned
SELECT @HHNumberOfSheepGoatsOwned_Weight =  T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHNumberOfSheepGoatsOwned_Constant AND T1.CategoryId=@CategoryId;


SELECT @HHNumberOfSheepGoatsOwnedConstantValue = Id
from HWSConstants
WHERE Name =@HHNumberOfSheepGoatsOwned_Constant;


SET @HHNumberOfSheepGoatsOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHNumberOfSheepGoatsOwned
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='GoatsSheeps'
WHERE T1.Id=@HouseholdId);




-- HHNumberOfDonkeysOwned
SELECT @HHNumberOfDonkeysOwned_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@HHNumberOfDonkeysOwned_Constant AND T1.CategoryId=@CategoryId;



SELECT @HHNumberOfDonkeysOwnedConstantValue = Id
from HWSConstants
WHERE Name =@HHNumberOfDonkeysOwned_Constant;

SET @HHNumberOfDonkeysOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHNumberOfDonkeysOwned
FROM Households T1
INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Donkeys'
WHERE T1.Id=@HouseholdId);


-- Bakool
SELECT @Bakool_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Bakool_Constant AND T1.CategoryId=@CategoryId;


SELECT @BakoolConstantValue = Id
from HWSConstants
WHERE Name =@Bakool_Constant;

SET @Bakool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bakool
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bakool'
WHERE T1.Id=@HouseholdId);




--- Bari
SELECT @Bari_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Bari_Constant AND T1.CategoryId=@CategoryId;


SELECT @BariConstantValue = Id
from HWSConstants
WHERE Name =@Bari_Constant

SET @Bari = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bari
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bari'
WHERE T1.Id=@HouseholdId);




---- Hiraan
SELECT @Hiraan_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Hiraan_Constant AND T1.CategoryId=@CategoryId;


SELECT @HiraanConstantValue =Id
from HWSConstants
WHERE Name =@Hiraan_Constant;


SET @Hiraan = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Hiraan
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Hiraan'
WHERE T1.Id=@HouseholdId);



----- LowerShabelle
SELECT @LowerShabelle_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@LowerShabelle_Constant AND T1.CategoryId=@CategoryId;


SELECT @LowerShabelleConstantValue = Id
from HWSConstants
WHERE Name =@LowerShabelle_Constant;

SET @LowerShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS LowerShabelle
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Lower Shabelle'
WHERE T1.Id=@HouseholdId);



--- WoqooyiGalbeed
SELECT @WoqooyiGalbeed_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@WoqooyiGalbeed_Constant AND T1.CategoryId=@CategoryId;


SELECT @WoqooyiGalbeedConstantValue = Id
from HWSConstants
WHERE Name =@WoqooyiGalbeed_Constant;


SET @WoqooyiGalbeed = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS WoqooyiGalbeed
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Galgaduud'
WHERE T1.Id=@HouseholdId);



--- MiddleShabelle
SELECT @MiddleShabelle_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@MiddleShabelle_Constant AND T1.CategoryId=@CategoryId;


SELECT @MiddleShabelleConstantValue = Id
from HWSConstants
WHERE Name =@MiddleShabelle_Constant;

SET @MiddleShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END)AS MiddleShabelle
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Middle Shabelle'
WHERE T1.Id=@HouseholdId);



--- Mudug
SELECT @Mudug_Weight =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Mudug_Constant AND T1.CategoryId=@CategoryId;


SELECT @MudugConstantValue = Id
from HWSConstants
WHERE Name =@Mudug_Constant;

SET @Mudug = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Mudug
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Mudug'
WHERE T1.Id=@HouseholdId);


--- Sanaag
SELECT @Sanaag_Weight = T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Sanaag_Constant AND T1.CategoryId=@CategoryId;



SELECT @SanaagConstantValue =Id
from HWSConstants
WHERE Name =@Sanaag_Constant;



SET @Sanaag = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sanaag
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sanaag'
WHERE T1.Id=@HouseholdId);




--- Sool
SELECT @Sool_Weight  =T1.Weight
FROM HWSWeights T1
INNER JOIN HWSConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
WHERE T3.Code=@Sool_Constant AND T1.CategoryId=@CategoryId


SELECT @SoolConstantValue =  Id
from HWSConstants
WHERE Name =@Sool_Constant;


SET @Sool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sool
FROM Households T1
INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sool'
WHERE T1.Id=@HouseholdId);

*/

END
