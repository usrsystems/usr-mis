SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER        PROC  [dbo].[WelfareScoreAlgorithmCRF13]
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

        --PMT INDEPENDENT VARIABLES DEFINATIONS
        
        -- Household Size
        DECLARE @HouseHoldSize_Constant VARCHAR(100) ='HouseHoldSize';
        DECLARE @HouseHoldSize_Size INT;
        DECLARE @HouseHoldSizeConstantValue INT;
        DECLARE @HouseHoldSize_Weight FLOAT;

        -- Household Size Squared
        DECLARE @SquaredHouseHoldSize_Constant VARCHAR(100) ='SquaredHouseHoldSize';
        DECLARE @SquaredHouseHoldSizeConstantValue INT;
        DECLARE @SquaredHouseHoldSize INT;
        DECLARE @SquaredHouseHoldSize_Weight FLOAT;

        --Head = widowed female
        DECLARE @HeadWidowedFemale_Constant VARCHAR(100) ='HeadWidowedFemale';
        DECLARE @HeadWidowedFemaleContantValue INT;
        DECLARE @HeadWidowedFemale_Weight FLOAT;
        DECLARE @IsHeadWidowedFemale INT;

        --Education of HH head: secondary or higher
        DECLARE @EducationHHheadSecodaryHigher_Constant VARCHAR(100) ='EducationHHheadSecodaryHigher';
        DECLARE @EducationHHheadSecodaryHigherConstantValue INT;
        DECLARE @EducationHHheadSecodaryHigher_Weight FLOAT;
        DECLARE @IsEducationHHheadSecodaryHigher INT;

        -- HHHasChildren 0-4 Years Old
        DECLARE @HHHasChildren04YearsOld_Constant VARCHAR(100) ='HHHasChildren0-4YearsOld';
        DECLARE @HHHasChildren04YearsOldConstantValue INT;
        DECLARE @HHHasChildren04YearsOld_Weight FLOAT;
        DECLARE @HHHasChildren04YearsOld INT;


         -- Number of Working Age Members Not Working
        DECLARE @NumberOfWorkingAgeMembersNotWorking_Constant VARCHAR(100) ='NumberOfWorkingAgeMembersNotWorking';
        DECLARE @NumberOfWorkingAgeMembersNotWorkingConstantValue INT;
        DECLARE @NumberOfWorkingAgeMembersNotWorking_Weight FLOAT;
        DECLARE @HasNumberOfWorkingAgeMembersNotWorking INT;


       -- At least one HH member owns a business or own account worker
        DECLARE @AtLeastOneMemberOwnsBusiness_Constant VARCHAR(100) ='AtLeastOneMemberOwnsBusiness';
        DECLARE @AtLeastOneMemberOwnsBusinessConstantValue INT;
        DECLARE @AtLeastOneMemberOwnsBusiness_Weight FLOAT;
        DECLARE @AtLeastOneMemberOwnsBusiness INT;

        -- At least one HH member works for a household business
        DECLARE @AtLeastOneMemberWorksForHHBusiness_Constant VARCHAR(100) ='AtLeastOneMemberWorksForHHBusiness';
        DECLARE @AtLeastOneMemberWorksForHHBusinessConstantvalue INT;
        DECLARE @AtLeastOneMemberWorksForHHBusiness_Weight FLOAT;
        DECLARE @AtLeastOneMemberWorksForHHBusiness INT;

         -- At least one HH member employed in services
        DECLARE @AtLeastOneMemberEmployedInServices_Constant VARCHAR(100) ='AtLeastOneMemberEmployedInServices';
        DECLARE @AtLeastOneMemberEmployedInServicesConstantValue INT;
        DECLARE @AtLeastOneMemberEmployedInServices_Weight FLOAT;
        DECLARE @AtLeastOneMemberEmployedInServices INT;


      -- HH Lives in Urban Area
        DECLARE @UrbanArea_Constant VARCHAR(100) ='UrbanArea';
        DECLARE @UrbanAreaConstantValue INT;
        DECLARE @UrbanArea_Weight FLOAT;
        DECLARE @LivesUrbanArea INT;


        -- HH Has Members 65+
        DECLARE @HHHasMembersAbove65_Constant VARCHAR(100) ='HHHasMembers65+';
        DECLARE @HHHasMembersAbove65ConstantValue INT;
        DECLARE @HHHasMembersAbove65_Weight FLOAT;
        DECLARE @HHHasMembersAbove65 INT;


        -- Is Nomadic Household
        DECLARE @NomadicHousehold_Constant VARCHAR(100) ='NomadicHousehold';
        DECLARE @NomadicHouseholdConstantValue INT;
        DECLARE @NomadicHousehold_Weight FLOAT;
        DECLARE @IsNomadicHousehold INT;


        -- IDP Household for 5 for 5 years or less
        DECLARE @IDPHouseholdFor5Years_Constant VARCHAR(100) ='IDPHouseholdFor5Years';
        DECLARE @IDPHouseholdFor5YearsConstantValue INT;
        DECLARE @IDPHouseholdFor5Years_Weight FLOAT;
        DECLARE @IsIDPHouseholdFor5Years INT;

        -- HH Lives in Separate Apartment
        DECLARE @HHLivesSeprateApartment_Constant VARCHAR(100) ='HHLivesSeprateApartment';
        DECLARE @HHLivesSeprateApartmentConstantValue INT;
        DECLARE @HHLivesSeprateApartment_Weight FLOAT;
        DECLARE @IsHHLivesSeprateApartment INT;

        -- HH Lives in Villa
        DECLARE @HHLivesInVilla_Constant VARCHAR(100) ='HHLivesInVilla';
        DECLARE @HHLivesInVillaConstantValue INT;
        DECLARE @HHLivesInVilla_Weight FLOAT;
        DECLARE @IsHHLivesInVilla INT;

        -- Share of members age 15 and older who can read or write
        DECLARE @MembersWhoReadWrite15_Constant VARCHAR(100) ='MembersWhoRead';
        DECLARE @MembersWhoReadWrite15ConstantValue INT;
        DECLARE @MembersWhoReadWrite15_Weight FLOAT;
        DECLARE @HasMembersWhoReadWrite15 FLOAT;
        DECLARE @MembersWhoReadWriteAbove15 FLOAT;
        DECLARE @NumberMembersWhoReadWrite15 INT;

       -- HH Lives in Tent
        DECLARE @HHLivesInTent_Constant VARCHAR(100) ='HHLivesInTent';
        DECLARE @HHLivesInTentConstantValue INT;
        DECLARE @HHLivesInTent_Weight FLOAT;
        DECLARE @HHLivesInTent INT;


       --  Water Piped Dwelling     
        DECLARE @WaterPipedDwelling_Constant VARCHAR(100) ='WaterPipedDwelling';
        DECLARE @WaterPipedDwellingConstantValue INT;
        DECLARE @WaterPipedDwelling_Weight FLOAT;
        DECLARE @WaterPipedDwelling INT;

         -- Water Piped Yard
        DECLARE @WaterPipedYard_Constant VARCHAR(100) ='WaterPipedYard';
        DECLARE @WaterPipedYardConstantValue INT;
        DECLARE @WaterPipedYard_Weight FLOAT;
        DECLARE @WaterPipedYard INT;

         -- Water Brought In a Tanker
        DECLARE @WaterBroughtInTanker_Constant VARCHAR(100) ='WaterBroughtInTanker';
        DECLARE @WaterBroughtInTankerConstantValue INT;
        DECLARE @WaterBroughtInTanker_Weight FLOAT;
        DECLARE @WaterBroughtInTanker INT;


        -- Lighting source: electricity
        DECLARE @LightingSourceElectricity_Constant VARCHAR(100) ='LightingSourceElectricity';
        DECLARE @LightingSourceElectricityConstantValue INT;
        DECLARE @LightingSourceElectricity_Weight FLOAT;
        DECLARE @LightingSourceElectricity INT;


        -- Cooking fuel type: wood
        DECLARE @CookingFuelWood_Constant VARCHAR(100) ='CookingFuelWood';
        DECLARE @CookingFuelWoodConstantValue INT;
        DECLARE @CookingFuelWood_Weight FLOAT;
        DECLARE @CookingFuelWood INT;


        -- Cooking fuel type: waste
        DECLARE @CookingFuelWaste_Constant VARCHAR(100) ='CookingFuelWaste';
        DECLARE @CookingFuelWasteConstantValue INT;
        DECLARE @CookingFuelWaste_Weight FLOAT;
        DECLARE @CookingFuelWaste INT;


        -- Toilet type: open pit, no toilet, neighbors', dry compost, other, shared toilet
        DECLARE @ToiletType_Constant VARCHAR(100) ='ToiletType';
        DECLARE @ToiletTypeConstantValue INT;
        DECLARE @ToiletType_Weight FLOAT;
        DECLARE @ToiletType INT;

        --Flooring type: mud
        DECLARE @FlooringTypeMud_Constant VARCHAR(100) ='FlooringTypeMud';
        DECLARE @FlooringTypeMudConstantValue INT;
        DECLARE @FlooringTypeMud_Weight FLOAT;
        DECLARE @FlooringTypeMud INT;

        --Roofing type: tile
        DECLARE @RoofingTypeTile_Constant VARCHAR(100) ='RoofingTypeTile';
        DECLARE @RoofingTypeTileConstantValue INT;
        DECLARE @RoofingTypeTile_Weight FLOAT;
        DECLARE @RoofingTypeTile INT;

        --Roofing type: wood, grass, plastic, other
        DECLARE @RoofingTypeWoodGrassPlasticOther_Constant VARCHAR(100) ='RoofingTypeWoodGrassPlasticOther';
        DECLARE @RoofingTypeWoodGrassPlasticOtherConstantValue INT;
        DECLARE @RoofingTypeWoodGrassPlasticOther_Weight FLOAT;
        DECLARE @RoofingTypeWoodGrassPlasticOther INT;

         --HH has access (owns or able to use) to agricultural land 1 ha or greater
        DECLARE @HHHAccessAgriculturalland1HactoreOrGreater_Constant VARCHAR(100) ='HHHAccessAgriculturalland1HactoreOrGreater';
        DECLARE @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue INT;
        DECLARE @HHHAccessAgriculturalland1HactoreOrGreater_Weight FLOAT;
        DECLARE @HHHAccessAgriculturalland1HactoreOrGreater INT;

        --HH has access (owns or able to use) non-agricultural land
        DECLARE @HHHAccessNonAgriculturalland_Constant VARCHAR(100) ='HHHAccessNonAgriculturalland';
        DECLARE @HHHAccessNonAgriculturallandConstantValue INT;
        DECLARE @HHHAccessNonAgriculturalland_Weight FLOAT;
        DECLARE @HHHAccessNonAgriculturalland INT;

        --HH has a refrigerator
        DECLARE @HHHasRefrigerator_Constant VARCHAR(100) ='HHHasRefrigerator';
        DECLARE @HHHasRefrigeratorConstantValue  INT;
        DECLARE @HHHasRefrigerator_Weight FLOAT;
        DECLARE @HHHasRefrigerator INT;

        --HH has a washing machine
        DECLARE @HHHasWashingmachine_Constant VARCHAR(100) ='HHHasWashingmachine';
        DECLARE @HHHasWashingmachineConstantValue  INT;
        DECLARE @HHHasWashingmachine_Weight FLOAT;
        DECLARE @HHHasWashingmachine INT;

       --HH has a gas stove
        DECLARE @HHHasGasStove_Constant VARCHAR(100) ='HHHasGasStove';
        DECLARE @HHHasGasStoveConstantvalue  INT;
        DECLARE @HHHasGasStove_Weight FLOAT;
        DECLARE @HHHasGasStove INT;

        --HH has a TV
        DECLARE @HHHasTV_Constant VARCHAR(100) ='HHHasTV';
        DECLARE @HHHasTVConstantValue  INT;
        DECLARE @HHHasTV_Weight FLOAT;
        DECLARE @HHHasTV INT;

        --HH has a computer
        DECLARE @HHHasComputer_Constant VARCHAR(100) ='HHHasComputer';
        DECLARE @HHHasComputerConstantValue  INT;
        DECLARE @HHHasComputer_Weight FLOAT;
        DECLARE @HHHasComputer INT;

        --HH has a solar panel
        DECLARE @HHHasSolarPanel_Constant VARCHAR(100) ='HHHasSolarPanel';
        DECLARE @HHHasSolarPanelConstantValue  INT;
        DECLARE @HHHasSolarPanel_Weight FLOAT;
        DECLARE @HHHasSolarPanel INT;

        --HH has a generator
        DECLARE @HHHasGenerator_Constant VARCHAR(100) ='HHHasGenerator';
        DECLARE @HHHasGeneratorConstantValue  INT;
        DECLARE @HHHasGenerator_Weight FLOAT;
        DECLARE @HHHasGenerator INT;

        --HH has a motorcycle
        DECLARE @HHHasMotorCycle_Constant VARCHAR(100) ='HHHasMotorCycle';
        DECLARE @HHHasMotorCycleConstantValue  INT;
        DECLARE @HHHasMotorCycle_Weight FLOAT;
        DECLARE @HHHasMotorCycle INT;

        --HH has a car
        DECLARE @HHHasCar_Constant VARCHAR(100) ='HHHasCar';
        DECLARE @HHHasCarConstantValue  INT;
        DECLARE @HHHasCar_Weight FLOAT;
        DECLARE @HHHasCar INT;

         --Number of cattle owned by HH
        DECLARE @HHNumberOfCattleOwned_Constant VARCHAR(100) ='HHNumberOfCattleOwned';
        DECLARE @HHNumberOfCattleOwnedConstantValue  INT;
        DECLARE @HHNumberOfCattleOwned_Weight FLOAT;
        DECLARE @HHNumberOfCattleOwned INT;


       --Number of sheep and goats owned by HH
        DECLARE @HHNumberOfSheepGoatsOwned_Constant VARCHAR(100) ='HHNumberOfSheepGoatsOwned';
        DECLARE @HHNumberOfSheepGoatsOwnedConstantValue  INT;
        DECLARE @HHNumberOfSheepGoatsOwned_Weight FLOAT;
        DECLARE @HHNumberOfSheepGoatsOwned INT;

         --Number of donkeys owned by HH
        DECLARE @HHNumberOfDonkeysOwned_Constant VARCHAR(100) ='HHNumberOfDonkeysOwned';
        DECLARE @HHNumberOfDonkeysOwnedConstantValue  INT;
        DECLARE @HHNumberOfDonkeysOwned_Weight FLOAT;
        DECLARE @HHNumberOfDonkeysOwned INT;


         --HH Lives in Bakool Region
        DECLARE @Bakool_Constant VARCHAR(100) ='Bakool';
        DECLARE @BakoolConstantValue  INT;
        DECLARE @Bakool_Weight FLOAT;
        DECLARE @Bakool INT;

        --HH Lives in Bari Region
        DECLARE @Bari_Constant VARCHAR(100) ='Bari';
        DECLARE @BariConstantValue  INT;
        DECLARE @Bari_Weight FLOAT;
        DECLARE @Bari INT;


        --HH Lives in Hiraan Region
        DECLARE @Hiraan_Constant VARCHAR(100) ='Hiraan';
        DECLARE @HiraanConstantValue  INT;
        DECLARE @Hiraan_Weight FLOAT;
        DECLARE @Hiraan INT;

        --HH Lives in LowerShabelle Region
        DECLARE @LowerShabelle_Constant VARCHAR(100) ='LowerShabelle';
        DECLARE @LowerShabelleConstantValue  INT;
        DECLARE @LowerShabelle_Weight FLOAT;
        DECLARE @LowerShabelle INT;


        --HH Lives in WoqooyiGalbeed Region
        DECLARE @WoqooyiGalbeed_Constant VARCHAR(100) ='WoqooyiGalbeed';
        DECLARE @WoqooyiGalbeedConstantValue  INT;
        DECLARE @WoqooyiGalbeed_Weight FLOAT;
        DECLARE @WoqooyiGalbeed INT;
 
         --HH Lives in MiddleShabelle Region
        DECLARE @MiddleShabelle_Constant VARCHAR(100) ='MiddleShabelle';
        DECLARE @MiddleShabelleConstantValue  INT;
        DECLARE @MiddleShabelle_Weight FLOAT;
        DECLARE @MiddleShabelle INT;


       --HH Lives in Mudug Region
        DECLARE @Mudug_Constant VARCHAR(100) ='Mudug';
        DECLARE @MudugConstantValue  INT;
        DECLARE @Mudug_Weight FLOAT;
        DECLARE @Mudug INT;

        --HH Lives in Sanaag Region
        DECLARE @Sanaag_Constant VARCHAR(100) ='Sanaag';
        DECLARE @SanaagConstantValue  INT;
        DECLARE @Sanaag_Weight FLOAT;
        DECLARE @Sanaag INT;


         --HH Lives in Sool Region
        DECLARE @Sool_Constant VARCHAR(100) ='Sool';
        DECLARE @SoolConstantValue  INT;
        DECLARE @Sool_Weight FLOAT;
        DECLARE @Sool INT;

        --HH Lives in Togdheer Region
        DECLARE @Togdheer_Constant VARCHAR(100) ='Togdheer';
        DECLARE @TogdheerConstantValue  INT;
        DECLARE @Togdheer_Weight FLOAT;
        DECLARE @Togdheer INT;

       --PMT Constant
        DECLARE @PMT_Constant VARCHAR(100) ='PMT Constant';
        DECLARE @PMTConstantValue  INT;
        DECLARE @PMTConstant_Weight FLOAT;
        DECLARE @PMTConstant INT;

        DELETE FROM HouseholdWelfareScores WHERE HouseholdId=@HouseholdId


        -- Household Size Indicator/Weigtht

        SELECT @HouseHoldSize_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants  T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HouseHoldSize_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HouseHoldSizeConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HouseHoldSize_Constant;


        SET @HouseHoldSize_Size =(SELECT Count(1)
        From HouseholdMembers T1
        WHERE T1.HouseholdId=@HouseholdId);


        -- Household Size Squared Indicator/Weight

        SELECT @SquaredHouseHoldSizeConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@SquaredHouseHoldSize_Constant;


        SELECT @SquaredHouseHoldSize_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants  T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails  T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@SquaredHouseHoldSize_Constant AND T1.CategoryId=@CategoryId;

        SET @SquaredHouseHoldSize = @HouseHoldSize_Size * @HouseHoldSize_Size;


        -- Head Widowed Indicator/Weight
        SELECT @HeadWidowedFemale_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HeadWidowedFemale_Constant AND t1.CategoryId=@CategoryId;

        SELECT @HeadWidowedFemaleContantValue  = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HeadWidowedFemale_Constant

        SET @IsHeadWidowedFemale = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END)as IsHeadWidowedFemale
        FROM HouseholdMembers T1
                INNER JOIN SystemCodeDetailView T2 ON T1.MaritalStatusId=T2.Id AND T2.ParentCode='MAS' AND T2.Code='Widowed'
                INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId=T3.Id AND T3.ParentCode='Relationship' AND T3.Code='Self'
                INNER JOIN SystemCodeDetailView T4 ON T1.SexId=T4.Id AND T4.ParentCode='Sex' AND T4.Code='Female'
        WHERE T1.HouseholdId=@HouseholdId );



        -- EducationHHheadSecodaryHigher Indicator/Weight
        SELECT @EducationHHheadSecodaryHigher_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@EducationHHheadSecodaryHigher_Constant AND T1.CategoryId=@CategoryId;

        SELECT @EducationHHheadSecodaryHigherConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@EducationHHheadSecodaryHigher_Constant;

        SET @IsEducationHHheadSecodaryHigher = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) as IsEducationHHheadSecodaryHigher
        FROM HouseholdMembers T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HighestSchoolLevelId=T2.Id AND T2.ParentCode='SL' AND T2.Code NOT IN ('Pre-school','Lower primary (class 1 - 5)','Upper primary (class 6 - 8)')
                INNER JOIN SystemCodeDetailView T3 ON T1.RelationshipId=T3.Id AND T3.ParentCode='Relationship' AND T3.Code='Self'
        WHERE t1.HouseholdId=@HouseholdId);



        -- HHHasChildren04YearsOld Indicator/Weight
        SELECT @HHHasChildren04YearsOld_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasChildren04YearsOld_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHasChildren04YearsOldConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasChildren04YearsOld_Constant;

        SET @HHHasChildren04YearsOld = (
    SELECT
                CASE 
            WHEN COUNT(T1.Id) > 0 THEN 1
            ELSE 0 
        END
        FROM HouseholdMembers T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        WHERE T1.HouseholdId = @HouseholdId
                AND T1.DateOfBirth <= T2.SurveyDate
                AND DATEADD(YEAR, 5, T1.DateOfBirth) > T2.SurveyDate);



        -- NumberOfWorkingAgeMembersNotWorking Indicator/Weight
        SELECT @NumberOfWorkingAgeMembersNotWorking_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@NumberOfWorkingAgeMembersNotWorking_Constant AND T1.CategoryId=@CategoryId;

        SELECT @NumberOfWorkingAgeMembersNotWorkingConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@NumberOfWorkingAgeMembersNotWorking_Constant;

        SET @HasNumberOfWorkingAgeMembersNotWorking = (
    SELECT COUNT(T1.Id)
        FROM HouseholdMembers T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        WHERE T1.HouseholdId = @HouseholdId
                AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 10
                AND T1.HasWorkedInMonthId = @NoSystemCodeDetailId AND (T1.HasDisabilityId =@NoSystemCodeDetailId OR T1.HasDisabilityId IS NULL)  -- Not working condition
);







        -- AtLeastOneMemberOwnsBusiness Indicator/Weight
        SELECT @AtLeastOneMemberOwnsBusiness_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@AtLeastOneMemberOwnsBusiness_Constant AND T1.CategoryId=@CategoryId;

        SELECT @AtLeastOneMemberOwnsBusinessConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@AtLeastOneMemberOwnsBusiness_Constant;


        SET @AtLeastOneMemberOwnsBusiness = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS MemberOwnsBusiness
        FROM HouseholdMembers T1
                INNER JOIN SystemCodeDetails T2 ON T1.MonthMainActivityId=T2.Id AND T2.Code='Non-farm Own-account work'
        WHERE T1.HouseholdId=@HouseholdId);


        -- AtLeastOneMemberWorksForHHBusiness Indicator/Weight
        SELECT @AtLeastOneMemberWorksForHHBusiness_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@AtLeastOneMemberWorksForHHBusiness_Constant AND T1.CategoryId=@CategoryId;

        SELECT @AtLeastOneMemberWorksForHHBusinessConstantvalue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@AtLeastOneMemberWorksForHHBusiness_Constant;


        SET @AtLeastOneMemberWorksForHHBusiness = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS AtLeastOneMemberWorksForHHBusiness
        FROM HouseholdMembers T1
                INNER JOIN SystemCodeDetails T2 ON T1.MonthMainActivityId=T2.Id AND T2.Code='Help in any kind of non-farm business owned by household'
        WHERE T1.HouseholdId=@HouseholdId);

        --Employeed in Services
        SELECT @AtLeastOneMemberEmployedInServices_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@AtLeastOneMemberEmployedInServices_Constant AND T1.CategoryId=@CategoryId;

        SELECT @AtLeastOneMemberEmployedInServicesConstantValue  = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@AtLeastOneMemberEmployedInServices_Constant;


        SET @AtLeastOneMemberEmployedInServices = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS AtLeastOneMemberEmployedInServices
        FROM HouseholdMembers T1
                INNER JOIN SystemCodeDetails T2 ON T1.SectorId=T2.Id AND T2.Code IN('Construction','Wholesale','Accommodation','Transportation','Information','RealEstate','Financial',' Administrative and support service activities','Public administration and defense / security','Professional, scientific, technical activities','Human health and social work','Education','Arts, entertainment and recreation','Other','Household work as employers and for own use','Activities for extraterritorial organizations.')
        WHERE T1.HouseholdId=@HouseholdId);


        -- URbanArea Indicator/Weight
        SELECT @UrbanArea_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@UrbanArea_Constant AND T1.CategoryId=@CategoryId;


        SELECT @UrbanAreaConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@UrbanArea_Constant;


        SET @LivesUrbanArea = (
    SELECT
                CASE 
            WHEN COUNT(1) > 0 THEN 1
            ELSE 0
        END
        FROM Households T1
                INNER JOIN Communities T2 ON T1.CommunityId = T2.Id
                INNER JOIN SystemCodeDetailView T3 ON T2.DesignationId = T3.Id
        WHERE T1.Id = @HouseholdId AND T3.ParentCode = 'PMTRegionModel' AND T3.Code = 'Urban'
);


        -- HHHasMembersAbove65 indicator/Weight
        SELECT @HHHasMembersAbove65_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasMembersAbove65_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHHasMembersAbove65ConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasMembersAbove65_Constant;


        SET @HHHasMembersAbove65 = (
    SELECT
                CASE 
            WHEN COUNT(1) > 0 THEN 1
            ELSE 0
        END
        FROM HouseholdMembers T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        WHERE T1.HouseholdId = @HouseholdId AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 65
  -- Members who are 65 or older
);






        -- Is NomadicHousehold Indicator/Weight
        SELECT @NomadicHousehold_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@NomadicHousehold_Constant AND T1.CategoryId=@CategoryId;

        SELECT @NomadicHouseholdConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@NomadicHousehold_Constant;


        SET @IsNomadicHousehold = (SELECT (CASE WHEN T1.ChangeLivingArrangementId =@YesSystemCodeDetailId  THEN 1 ELSE 0 END) AS IsNomadicHousehold
        FROM HouseholdCharacteristics T1
        WHERE T1.HouseholdId=@HouseholdId);




        -- IDPHouseholdFor5Years Indicator/Weight
        SELECT @IDPHouseholdFor5Years_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@IDPHouseholdFor5Years_Constant AND T1.CategoryId=@CategoryId;

        SELECT @IDPHouseholdFor5YearsConstantValue =  Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@IDPHouseholdFor5Years_Constant;


        SET @IsIDPHouseholdFor5Years = (
    SELECT CASE 
            WHEN  COALESCE(T1.IsIdpHouseholdId, 0) = @YesSystemCodeDetailId THEN 1 
            ELSE 0 
           END AS IsIDPHousehold
        FROM HouseholdCharacteristics T1
        -- INNER JOIN SystemCodeDetailView T2 --Commented out as it is not used in CFR 12. IDP Years missing in CRF12
        -- ON T1.YearsDisplacedId = T2.Id
        --AND T2.ParentCode = 'IDPYears'
        --AND T2.Code NOT IN ('BETWEEN1AND2YESRS','BETWEEN2AND3YEARS', 'BETWEEN3AND4YEARS','BETWEEN4AND5YEARS')
        WHERE T1.HouseholdId = @HouseholdId
);


        -- HHLivesSeprateApartment Indicator/Weight
        SELECT @HHLivesSeprateApartment_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHLivesSeprateApartment_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHLivesSeprateApartmentConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHLivesSeprateApartment_Constant;


        SET @IsHHLivesSeprateApartment = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesSeperateApartment
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Apartment'
        WHERE T1.HouseholdId=@HouseholdId);



        -- HHLivesInVilla Indicator/Weight
        SELECT @HHLivesInVilla_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHLivesInVilla_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHLivesInVillaConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHLivesInVilla_Constant;


        SET @IsHHLivesInVilla = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesInVilla
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Separated house'
        WHERE t1.HouseholdId=@HouseholdId);


        -- MembersWhoReadWrite15 Indicator/Weight
        SELECT @MembersWhoReadWrite15_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@MembersWhoReadWrite15_Constant AND T1.CategoryId=@CategoryId;

        SELECT @MembersWhoReadWrite15ConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@MembersWhoReadWrite15_Constant;



        SET @NumberMembersWhoReadWrite15 = (
    SELECT COUNT(T1.Id)
        FROM HouseholdMembers T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        WHERE T1.HouseholdId = @HouseholdId
                AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 15-- Member is 15 or older
                AND (T1.MemberCanReadId = @YesSystemCodeDetailId -- Member can read or -- Member can write
                OR T1.MemberCanWriteId = @YesSystemCodeDetailId ) 
        );




        --- get the total number of member who can read or write and are above 15 years
        SET @MembersWhoReadWriteAbove15 = (
        SELECT COUNT(T1.Id)
        FROM HouseholdMembers T1
                INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
        WHERE T1.HouseholdId = @HouseholdId
                AND DATEDIFF(YEAR, T1.DateOfBirth, T2.SurveyDate) >= 15-- Member is 15 or older
        );

        -- Calculate the ratio of members who can read and write to the members who are above 15 years
        SET @HasMembersWhoReadWrite15 = 
        CASE 
                WHEN @MembersWhoReadWriteAbove15 = 0 THEN 0 
                ELSE CAST(@NumberMembersWhoReadWrite15 AS FLOAT) /CAST(@MembersWhoReadWriteAbove15 AS FLOAT)  
        END;



        -- HHLivesInTent Indicator/Weight
        SELECT @HHLivesInTent_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHLivesInTent_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHLivesInTentConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHLivesInTent_Constant;


        SET @HHLivesInTent = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesinTent
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Tent'
        WHERE HouseholdId=@HouseholdId);



        -- WaterPipedDwelling Indicator/Weight
        SELECT @WaterPipedDwelling_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@WaterPipedDwelling_Constant AND T1.CategoryId=@CategoryId;


        SELECT @WaterPipedDwellingConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@WaterPipedDwelling_Constant;



        SET @WaterPipedDwelling = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Piped water into the home'
        WHERE HouseholdId=@HouseholdId);

        -- WaterPipedYard Indicator/Weight
        SELECT @WaterPipedYard_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@WaterPipedYard_Constant AND T1.CategoryId=@CategoryId;


        SELECT @WaterPipedYardConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@WaterPipedYard_Constant;


        SET @WaterPipedYard = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Piped water into compound'
        WHERE HouseholdId=@HouseholdId);


        -- WaterBroughtInTanker Indicator/Weight
        SELECT @WaterBroughtInTanker_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@WaterBroughtInTanker_Constant AND T1.CategoryId=@CategoryId;


        SELECT @WaterBroughtInTankerConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@WaterBroughtInTanker_Constant;

        SET @WaterBroughtInTanker = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END)  AS WaterBroughtInTanker
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Tanker-truck'
        WHERE T1.HouseholdId=@HouseholdId);


        -- LightingSourceElectricity Indicator/Weight
        SELECT @LightingSourceElectricity_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@LightingSourceElectricity_Constant AND T1.CategoryId=@CategoryId;

        SELECT @LightingSourceElectricityConstantValue = id
        from HouseholdWelfareScoreConstants
        WHERE Name =@LightingSourceElectricity_Constant;


        SET @LightingSourceElectricity = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS LightingSourceElectricity
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.ElectricitySourceId=T2.Id AND T2.ParentCode='Electricity source' AND T2.Code='Connection to a mini-grid or grid'
        WHERE T1.HouseholdId=@HouseholdId);



        -- CookingFuelWood Indicator/Weight
        SELECT @CookingFuelWood_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@CookingFuelWood_Constant AND T1.CategoryId=@CategoryId;

        SELECT @CookingFuelWoodConstantValue =Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@CookingFuelWood_Constant;


        SET @CookingFuelWood = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWood
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='Wood'
        WHERE T1.HouseholdId=@HouseholdId);





        --CookingFuelWaste Indicator/Weight
        SELECT @CookingFuelWaste_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@CookingFuelWaste_Constant AND T1.CategoryId=@CategoryId;


        SELECT @CookingFuelWasteConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@CookingFuelWaste_Constant;


        SET @CookingFuelWaste = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWaste
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='Animal Waste/Dung'
        WHERE T1.HouseholdId=@HouseholdId);



        --- ToiletType indicator/Weight
        SELECT @ToiletType_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@ToiletType_Constant AND T1.CategoryId=@CategoryId;

        SELECT @ToiletTypeConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@ToiletType_Constant;


        SET @ToiletType = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS ToiletType
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.ToiletId=T2.Id AND T2.ParentCode='Toilet Type' AND T2.Code IN('Shared toilet','Other')
        WHERE T1.HouseholdId=@HouseholdId);



        -- FlooringTypeMud Indicator/Weight
        SELECT @FlooringTypeMud_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@FlooringTypeMud_Constant AND T1.CategoryId=@CategoryId;


        SELECT @FlooringTypeMudConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@FlooringTypeMud_Constant;



        -- Check if the flooring type is 'Mud/Sand'
        IF EXISTS (
        SELECT 1
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2
                ON T1.FloorMaterialId = T2.Id
                        AND T2.ParentCode = 'FloorMaterial'
                        AND T2.Code = 'Mud/Sand'
        WHERE T1.HouseholdId = @HouseholdId
        )
        BEGIN
                SET @FlooringTypeMud = 1;
        END
        ELSE
        BEGIN
                -- All households living in a Tent are considered to have mud flooring
                IF EXISTS (
                SELECT 1
                FROM HouseholdCharacteristics T1
                        INNER JOIN SystemCodeDetailView T2
                        ON T1.HouseTypeId = T2.Id AND T2.ParentCode = 'HouseTypes' AND T2.Code = 'Tent'
                WHERE T1.HouseholdId = @HouseholdId
        )
        BEGIN
                        SET @FlooringTypeMud = 1;
                END
        ELSE
        BEGIN
                        SET @FlooringTypeMud = 0;
                END
        END



        -- RoofingTypeTile Indicator/Weight
        SELECT @RoofingTypeTile_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@RoofingTypeTile_Constant AND T1.CategoryId=@CategoryId;



        SELECT @RoofingTypeTileConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@RoofingTypeTile_Constant;


        SET @RoofingTypeTile = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS RoofingTypeTile
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId=T2.Id AND T2.ParentCode='RoofMaterial' AND T2.Code='Tiles'
        WHERE T1.HouseholdId=@HouseholdId);




        -- RoofingTypeWoodGrassPlasticOther indicator/Weight
        SELECT @RoofingTypeWoodGrassPlasticOther_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@RoofingTypeWoodGrassPlasticOther_Constant AND T1.CategoryId=@CategoryId;


        SELECT @RoofingTypeWoodGrassPlasticOtherConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@RoofingTypeWoodGrassPlasticOther_Constant;



        -- Check if the roofing type is Wood, Grass, Plastic, or Other
        IF EXISTS (
SELECT 1
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2
                ON T1.RoofMaterialId = T2.Id
                        AND T2.ParentCode = 'RoofMaterial'
                        AND T2.Code IN ('Wood','Plastic sheet or cloth','Harar (Somali traditional)','Raar','Other')
        WHERE T1.HouseholdId = @HouseholdId
)
BEGIN
                SET @RoofingTypeWoodGrassPlasticOther = 1;
        END
ELSE
BEGIN
                -- Tent falls under "Other" category; check house type
                IF EXISTS (
        SELECT 1
                FROM HouseholdCharacteristics T1
                        INNER JOIN SystemCodeDetailView T2
                        ON T1.HouseTypeId = T2.Id
                                AND T2.ParentCode = 'HouseTypes'
                                AND T2.Code = 'Tent'
                WHERE T1.HouseholdId = @HouseholdId
    )
    BEGIN
                        SET @RoofingTypeWoodGrassPlasticOther = 1;
                END
    ELSE
    BEGIN
                        SET @RoofingTypeWoodGrassPlasticOther = 0;
                END
        END



        -- HHHAccessAgriculturalland1HactoreOrGreater Indicator/Weight
        SELECT @HHHAccessAgriculturalland1HactoreOrGreater_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHAccessAgriculturalland1HactoreOrGreater_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHAccessAgriculturalland1HactoreOrGreater_Constant;


        SET @HHHAccessAgriculturalland1HactoreOrGreater = (
SELECT
                CASE 
        WHEN MAX(T1.TotalPlotsArea) >= 1 THEN 1
        ELSE 0
END
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2
                ON T1.HasLandAccessId = T2.Id
                        AND T2.ParentCode = 'BA'
                        AND T2.Code = 'Yes'
                INNER JOIN SystemCodeDetailView T3
                ON T1.UnitOfMeasureId = T3.Id
                        AND T3.ParentCode = 'UnitOfMeasure'
                        AND T3.Code = 'Hectare'
        WHERE T1.HouseholdId = @HouseholdId);



      -- UNIT OF MEASURE CONVERSION

        -- I Hectare is equal to 3 darab
        IF @HHHAccessAgriculturalland1HactoreOrGreater = 0
        BEGIN
                SET @HHHAccessAgriculturalland1HactoreOrGreater = (
        SELECT
                        CASE 
        WHEN MAX(T1.TotalPlotsArea) >= 3 THEN 1
        ELSE 0 END
                FROM HouseholdCharacteristics T1
                        INNER JOIN SystemCodeDetailView T2
                        ON T1.HasLandAccessId = T2.Id
                                AND T2.ParentCode = 'BA'
                                AND T2.Code = 'Yes'
                        INNER JOIN SystemCodeDetailView T3
                        ON T1.UnitOfMeasureId = T3.Id
                                AND T3.ParentCode = 'UnitOfMeasure'
                                AND T3.Code = 'Darab/Acre'
                WHERE T1.HouseholdId = @HouseholdId);
        END;

        IF @HHHAccessAgriculturalland1HactoreOrGreater = 0
        BEGIN
                -- I Hectare is equal to 12 Tacab
                SET @HHHAccessAgriculturalland1HactoreOrGreater = (
        SELECT
                        CASE 
        WHEN MAX(T1.TotalPlotsArea) >= 12 THEN 1
        ELSE 0 END
                FROM HouseholdCharacteristics T1
                        INNER JOIN SystemCodeDetailView T2
                        ON T1.HasLandAccessId = T2.Id
                                AND T2.ParentCode = 'BA'
                                AND T2.Code = 'Yes'
                        INNER JOIN SystemCodeDetailView T3
                        ON T1.UnitOfMeasureId = T3.Id
                                AND T3.ParentCode = 'UnitOfMeasure'
                                AND T3.Code = 'Tacab'
                WHERE T1.HouseholdId = @HouseholdId);
        END;


        IF @HHHAccessAgriculturalland1HactoreOrGreater = 0
        BEGIN
                -- I Hectare is equal to 16 Jibaal
                SET @HHHAccessAgriculturalland1HactoreOrGreater = (
        SELECT
                        CASE 
        WHEN MAX(T1.TotalPlotsArea) >= 16 THEN 1
        ELSE 0 END
                FROM HouseholdCharacteristics T1
                        INNER JOIN SystemCodeDetailView T2
                        ON T1.HasLandAccessId = T2.Id
                                AND T2.ParentCode = 'BA'
                                AND T2.Code = 'Yes'
                        INNER JOIN SystemCodeDetailView T3
                        ON T1.UnitOfMeasureId = T3.Id
                                AND T3.ParentCode = 'UnitOfMeasure'
                                AND T3.Code = 'Jibaal'
                WHERE T1.HouseholdId = @HouseholdId);
        END;




        -- HHHAccessNonAgriculturalland Indicator/Weight
        SELECT @HHHAccessNonAgriculturalland_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHAccessNonAgriculturalland_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHHAccessNonAgriculturallandConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHAccessNonAgriculturalland_Constant;


        SET @HHHAccessNonAgriculturalland = (SELECT (CASE WHEN T1.HasNonAgriculturalLandId =@YesSystemCodeDetailId THEN 1 ELSE 0 END)  AS HHHAccessNonAgriculturalland
        FROM HouseholdCharacteristics T1
        WHERE T1.HouseholdId=@HouseholdId);


        -- HHHasRefrigerator Indicator/Weight
        SELECT @HHHasRefrigerator_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasRefrigerator_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHHasRefrigeratorConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasRefrigerator_Constant;

        SET @HHHasRefrigerator = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasRefrigerator
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Refrigerator'
        WHERE T1.Id=@HouseholdId);



        -- HHHasWashingmachine Indicator/Weight
        SELECT @HHHasWashingmachine_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasWashingmachine_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHHasWashingmachineConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasWashingmachine_Constant;

        SET @HHHasWashingmachine = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasWashingmachine
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Washing machine'
        WHERE T1.Id=@HouseholdId);



        -- HHHasGasStove Indicator/Weight
        SELECT @HHHasGasStove_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasGasStove_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHasGasStoveConstantvalue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasGasStove_Constant;


        SET @HHHasGasStove = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasGasStove
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Gas stove'
        WHERE T1.Id=@HouseholdId);


        -- HHHasTV indicator/Weight
        SELECT @HHHasTV_Weight =(SELECT T1.Weight
                FROM HouseholdWelfareScoreWeights T1
                        INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                        INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
                WHERE T3.Code=@HHHasTV_Constant AND T1.CategoryId=@CategoryId)


        SELECT @HHHasTVConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasTV_Constant;


        SET @HHHasTV = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasTV
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='TV'
        WHERE T1.Id=@HouseholdId);




        -- HHHasComputer indicator/Weight
        SELECT @HHHasComputer_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasComputer_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHasComputerConstantValue =Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasComputer_Constant;


        SET @HHHasComputer = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasComputer
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Computer equipment and accessories'
        WHERE T1.Id=@HouseholdId);




        -- HHHasSolarPanel Indicator/Weight
        SELECT @HHHasSolarPanel_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasSolarPanel_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHasSolarPanelConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasSolarPanel_Constant;


        SET @HHHasSolarPanel = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasSolarPanel
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Solar panel'
        WHERE T1.Id=@HouseholdId);


        --- HHGenerator Indicator/Weight
        SELECT @HHHasGenerator_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasGenerator_Constant AND T1.CategoryId=@CategoryId;



        SELECT @HHHasGeneratorConstantValue = Id
        from HouseholdWelfareScoreConstants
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
                ON T2.AssetId = T3.Id AND T3.ParentCode = 'Durable' AND T3.Code = 'Generator'
        WHERE T1.Id = @HouseholdId);



        -- HHHasMotorCycle Indicator/Weight
        select @HHHasMotorCycle_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasMotorCycle_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHHasMotorCycleConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasMotorCycle_Constant;

        SET @HHHasMotorCycle = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasMotorCycle
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Motorcycle or scooter'
        WHERE T1.Id=@HouseholdId);


        -- HHHasCar Indicator/Weight
        SELECT @HHHasCar_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHHasCar_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHHasCarConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHHasCar_Constant;

        SET @HHHasCar = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasCar
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code IN ('Car','Truck','Mini-bus')
        WHERE T1.Id=@HouseholdId);


        -- HHNumberOfCattleOwned Indicator/Weight
        SELECT @HHNumberOfCattleOwned_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHNumberOfCattleOwned_Constant AND T1.CategoryId=@CategoryId;

        SELECT @HHNumberOfCattleOwnedConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHNumberOfCattleOwned_Constant;

        SET @HHNumberOfCattleOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS CatttleOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Cattle'
        WHERE T1.Id=@HouseholdId);




        --- HHNumberOfSheepGoatsOwned Indicator/Weight
        SELECT @HHNumberOfSheepGoatsOwned_Weight =  T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHNumberOfSheepGoatsOwned_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HHNumberOfSheepGoatsOwnedConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHNumberOfSheepGoatsOwned_Constant;


        SET @HHNumberOfSheepGoatsOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfSheepGoatsOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Goats or sheep'
        WHERE T1.Id=@HouseholdId);


        -- HHNumberOfDonkeysOwned Indicator/Weight
        SELECT @HHNumberOfDonkeysOwned_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@HHNumberOfDonkeysOwned_Constant AND T1.CategoryId=@CategoryId;



        SELECT @HHNumberOfDonkeysOwnedConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@HHNumberOfDonkeysOwned_Constant;

        SET @HHNumberOfDonkeysOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfDonkeysOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Donkeys'
        WHERE T1.Id=@HouseholdId);






        -- Bakool Region Indicator/Weight
        SELECT @Bakool_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Bakool_Constant AND T1.CategoryId=@CategoryId;


        SELECT @BakoolConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Bakool_Constant;

        SET @Bakool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bakool
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bakool'
        WHERE T1.Id=@HouseholdId);


        --- Bari Region Indicator/Weight
        SELECT @Bari_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Bari_Constant AND T1.CategoryId=@CategoryId;


        SELECT @BariConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Bari_Constant

        SET @Bari = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bari
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bari'
        WHERE T1.Id=@HouseholdId);



        ---- Hiraan Indicator/Weight
        SELECT @Hiraan_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Hiraan_Constant AND T1.CategoryId=@CategoryId;


        SELECT @HiraanConstantValue =Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Hiraan_Constant;


        SET @Hiraan = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Hiraan
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Hiraan'
        WHERE T1.Id=@HouseholdId);



        ----- LowerShabelle Indicator/Weight
        SELECT @LowerShabelle_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@LowerShabelle_Constant AND T1.CategoryId=@CategoryId;


        SELECT @LowerShabelleConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@LowerShabelle_Constant;

        SET @LowerShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS LowerShabelle
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Lower Shabelle'
        WHERE T1.Id=@HouseholdId);



        --- WoqooyiGalbeed Indicator/Weight
        SELECT @WoqooyiGalbeed_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@WoqooyiGalbeed_Constant AND T1.CategoryId=@CategoryId;


        SELECT @WoqooyiGalbeedConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@WoqooyiGalbeed_Constant;


        SET @WoqooyiGalbeed = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS WoqooyiGalbeed
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Galgaduud'
        WHERE T1.Id=@HouseholdId);



        --- MiddleShabelle Indicator/Weight
        SELECT @MiddleShabelle_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@MiddleShabelle_Constant AND T1.CategoryId=@CategoryId;


        SELECT @MiddleShabelleConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@MiddleShabelle_Constant;

        SET @MiddleShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END)AS MiddleShabelle
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Middle Shabelle'
        WHERE T1.Id=@HouseholdId);



        --- Mudug indicator/Weight
        SELECT @Mudug_Weight =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Mudug_Constant AND T1.CategoryId=@CategoryId;


        SELECT @MudugConstantValue = Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Mudug_Constant;

        SET @Mudug = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Mudug
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Mudug'
        WHERE T1.Id=@HouseholdId);




        --- Sanaag indicator/Weight
        SELECT @Sanaag_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Sanaag_Constant AND T1.CategoryId=@CategoryId;



        SELECT @SanaagConstantValue =Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Sanaag_Constant;



        SET @Sanaag = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sanaag
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sanaag'
        WHERE T1.Id=@HouseholdId);


        --- Sool indicator/Weight
        SELECT @Sool_Weight  =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@Sool_Constant AND T1.CategoryId=@CategoryId


        SELECT @SoolConstantValue =  Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@Sool_Constant;


        SET @Sool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sool
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sool'
        WHERE T1.Id=@HouseholdId);


        --PTM CONSTANT
        SELECT @PMTConstant_Weight  =T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@PMT_Constant AND T1.CategoryId=@CategoryId


        SELECT @PMTConstantValue =  Id
        from HouseholdWelfareScoreConstants
        WHERE Name =@PMT_Constant;


        ----Insert Into HouseholdWelfareScores individual Inidcator and their values
         INSERT INTO HouseholdWelfareScores(HouseholdId,ConstantResult,HWSConstantId,Score,CreatedOn)
             SELECT @HouseholdId , @HouseHoldSize_Size,@HouseHoldSizeConstantValue , (@HouseHoldSize_Weight * @HouseHoldSize_Size), @CurrentTimeStamp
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


        SELECT @TotalScore = CAST(SUM(Score) AS FLOAT)
        FROM HouseholdWelfareScores
        WHERE HouseholdId = @HouseholdId;

        ---Update Household Welfare Score with the new Computed Score
        UPDATE Households Set CRF13WelfareScore = @TotalScore WHERE Id = @HouseholdId;

         SELECT  @TotalScore  AS TotalScore
        --PRINT  @TotalScore
END
GO
