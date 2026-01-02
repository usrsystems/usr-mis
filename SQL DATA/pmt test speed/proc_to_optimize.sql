create     or alter    PROC  [dbo].[WelfareScoreAlgorithmCRF13v2]        @HouseholdId INT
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

 

        DECLARE 
            @Age_15_And_Below   DATETIME,
            @Age_15_And_Above   DATETIME,
            @Age_65_And_Above   DATETIME,
            @Age_0_And_4        DATETIME,
            @Age_10_And_Above   DATETIME;

        -- Use a single reference to @CurrentTimeStamp for consistency
        SET @Age_15_And_Below = DATEADD(YEAR, -15, @CurrentTimeStamp);
        SET @Age_15_And_Above = DATEADD(YEAR, -15, @CurrentTimeStamp); -- Redundant with above, can be removed if same
        SET @Age_65_And_Above = DATEADD(YEAR, -65, @CurrentTimeStamp);
        SET @Age_0_And_4      = DATEADD(YEAR, -4,  @CurrentTimeStamp);
        SET @Age_10_And_Above = DATEADD(YEAR, -10, @CurrentTimeStamp);
        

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
        DECLARE @HasMembersWhoReadWrite15 FLOAT;
        DECLARE @MembersWhoReadWriteAbove15 FLOAT;
        DECLARE @NumberMembersWhoReadWrite15 INT;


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

        DELETE FROM HouseholdWelfareScores WHERE HouseholdId=@HouseholdId



SELECT
    @HeadWidowedFemaleContantValue                     = MAX(CASE WHEN Name = @HeadWidowedFemale_Constant THEN Id END),
    @HouseHoldSizeConstantValue                        = MAX(CASE WHEN Name = @HouseHoldSize_Constant THEN Id END),
    @SquaredHouseHoldSizeConstantValue                 = MAX(CASE WHEN Name = @SquaredHouseHoldSize_Constant THEN Id END),
    @EducationHHheadSecodaryHigherConstantValue        = MAX(CASE WHEN Name = @EducationHHheadSecodaryHigher_Constant THEN Id END),
    @HHHasChildren04YearsOldConstantValue              = MAX(CASE WHEN Name = @HHHasChildren04YearsOld_Constant THEN Id END),
    @NumberOfWorkingAgeMembersNotWorkingConstantValue  = MAX(CASE WHEN Name = @NumberOfWorkingAgeMembersNotWorking_Constant THEN Id END),
    @AtLeastOneMemberOwnsBusinessConstantValue         = MAX(CASE WHEN Name = @AtLeastOneMemberOwnsBusiness_Constant THEN Id END),
    @AtLeastOneMemberWorksForHHBusinessConstantvalue   = MAX(CASE WHEN Name = @AtLeastOneMemberWorksForHHBusiness_Constant THEN Id END),
    @AtLeastOneMemberEmployedInServicesConstantValue   = MAX(CASE WHEN Name = @AtLeastOneMemberEmployedInServices_Constant THEN Id END),
    @UrbanAreaConstantValue                            = MAX(CASE WHEN Name = @UrbanArea_Constant THEN Id END),
    @HHHasMembersAbove65ConstantValue                  = MAX(CASE WHEN Name = @HHHasMembersAbove65_Constant THEN Id END),
    @NomadicHouseholdConstantValue                     = MAX(CASE WHEN Name = @NomadicHousehold_Constant THEN Id END),
    @IDPHouseholdFor5YearsConstantValue                = MAX(CASE WHEN Name = @IDPHouseholdFor5Years_Constant THEN Id END),
    @HHLivesSeprateApartmentConstantValue              = MAX(CASE WHEN Name = @HHLivesSeprateApartment_Constant THEN Id END),
    @HHLivesInVillaConstantValue                       = MAX(CASE WHEN Name = @HHLivesInVilla_Constant THEN Id END),
    @MembersWhoReadWrite15ConstantValue                = MAX(CASE WHEN Name = @MembersWhoReadWrite15_Constant THEN Id END),
    @HHLivesInTentConstantValue                        = MAX(CASE WHEN Name = @HHLivesInTent_Constant THEN Id END),
    @WaterPipedDwellingConstantValue                   = MAX(CASE WHEN Name = @WaterPipedDwelling_Constant THEN Id END),
    @WaterPipedYardConstantValue                       = MAX(CASE WHEN Name = @WaterPipedYard_Constant THEN Id END),
    @WaterBroughtInTankerConstantValue                 = MAX(CASE WHEN Name = @WaterBroughtInTanker_Constant THEN Id END),
    @LightingSourceElectricityConstantValue            = MAX(CASE WHEN Name = @LightingSourceElectricity_Constant THEN Id END),
    @CookingFuelWoodConstantValue                                = MAX(CASE WHEN Name = @CookingFuelWood_Constant THEN Id END),
    @CookingFuelWasteConstantValue                               = MAX(CASE WHEN Name = @CookingFuelWaste_Constant THEN Id END),
    @ToiletTypeConstantValue                                     = MAX(CASE WHEN Name = @ToiletType_Constant THEN Id END),
    @FlooringTypeMudConstantValue                                = MAX(CASE WHEN Name = @FlooringTypeMud_Constant THEN Id END),
    @RoofingTypeTileConstantValue                                = MAX(CASE WHEN Name = @RoofingTypeTile_Constant THEN Id END),
    @RoofingTypeWoodGrassPlasticOtherConstantValue               = MAX(CASE WHEN Name = @RoofingTypeWoodGrassPlasticOther_Constant THEN Id END),
    @HHHAccessAgriculturalland1HactoreOrGreaterConstantValue     = MAX(CASE WHEN Name = @HHHAccessAgriculturalland1HactoreOrGreater_Constant THEN Id END),
    @HHHAccessNonAgriculturallandConstantValue                   = MAX(CASE WHEN Name = @HHHAccessNonAgriculturalland_Constant THEN Id END),
    @HHHasRefrigeratorConstantValue                              = MAX(CASE WHEN Name = @HHHasRefrigerator_Constant THEN Id END),
    @HHHasWashingmachineConstantValue                            = MAX(CASE WHEN Name = @HHHasWashingmachine_Constant THEN Id END),
    @HHHasGasStoveConstantvalue                                  = MAX(CASE WHEN Name = @HHHasGasStove_Constant THEN Id END),
    @HHHasTVConstantValue                                        = MAX(CASE WHEN Name = @HHHasTV_Constant THEN Id END),
    @HHHasComputerConstantValue                                  = MAX(CASE WHEN Name = @HHHasComputer_Constant THEN Id END),
    @HHHasSolarPanelConstantValue                                = MAX(CASE WHEN Name = @HHHasSolarPanel_Constant THEN Id END),
    @HHHasGeneratorConstantValue                                 = MAX(CASE WHEN Name = @HHHasGenerator_Constant THEN Id END),
    @HHHasMotorCycleConstantValue                                = MAX(CASE WHEN Name = @HHHasMotorCycle_Constant THEN Id END),
    @HHHasCarConstantValue                                       = MAX(CASE WHEN Name = @HHHasCar_Constant THEN Id END),
    @HHNumberOfCattleOwnedConstantValue                          = MAX(CASE WHEN Name = @HHNumberOfCattleOwned_Constant THEN Id END),
    @HHNumberOfSheepGoatsOwnedConstantValue                      = MAX(CASE WHEN Name = @HHNumberOfSheepGoatsOwned_Constant THEN Id END),
    @HHNumberOfDonkeysOwnedConstantValue                         = MAX(CASE WHEN Name = @HHNumberOfDonkeysOwned_Constant THEN Id END),
    @BakoolConstantValue                                         = MAX(CASE WHEN Name = @Bakool_Constant THEN Id END),
    @BariConstantValue                                           = MAX(CASE WHEN Name = @Bari_Constant THEN Id END),
    @HiraanConstantValue                                         = MAX(CASE WHEN Name = @Hiraan_Constant THEN Id END),
    @LowerShabelleConstantValue                                  = MAX(CASE WHEN Name = @LowerShabelle_Constant THEN Id END),
    @WoqooyiGalbeedConstantValue                                 = MAX(CASE WHEN Name = @WoqooyiGalbeed_Constant THEN Id END),
    @MiddleShabelleConstantValue                                 = MAX(CASE WHEN Name = @MiddleShabelle_Constant THEN Id END),
    @MudugConstantValue                                          = MAX(CASE WHEN Name = @Mudug_Constant THEN Id END),
    @SanaagConstantValue                                         = MAX(CASE WHEN Name = @Sanaag_Constant THEN Id END),
    @SoolConstantValue                                           = MAX(CASE WHEN Name = @Sool_Constant THEN Id END),
    @PMTConstantValue                                            = MAX(CASE WHEN Name = @PMT_Constant THEN Id END)

FROM HouseholdWelfareScoreConstants
WHERE Name IN (
    @HeadWidowedFemale_Constant,
    @HouseHoldSize_Constant,
    @SquaredHouseHoldSize_Constant,
    @EducationHHheadSecodaryHigher_Constant,
    @HHHasChildren04YearsOld_Constant,
    @NumberOfWorkingAgeMembersNotWorking_Constant,
    @AtLeastOneMemberOwnsBusiness_Constant,
    @AtLeastOneMemberWorksForHHBusiness_Constant,
    @AtLeastOneMemberEmployedInServices_Constant,
    @UrbanArea_Constant,
    @HHHasMembersAbove65_Constant,
    @NomadicHousehold_Constant,
    @IDPHouseholdFor5Years_Constant,
    @HHLivesSeprateApartment_Constant,
    @HHLivesInVilla_Constant,
    @MembersWhoReadWrite15_Constant,
    @HHLivesInTent_Constant,
    @WaterPipedDwelling_Constant,
    @WaterPipedYard_Constant,
    @WaterBroughtInTanker_Constant,
    @LightingSourceElectricity_Constant,
    @CookingFuelWood_Constant,
    @CookingFuelWaste_Constant,
    @ToiletType_Constant,
    @FlooringTypeMud_Constant,
    @RoofingTypeTile_Constant,
    @RoofingTypeWoodGrassPlasticOther_Constant,
    @HHHAccessAgriculturalland1HactoreOrGreater_Constant,
    @HHHAccessNonAgriculturalland_Constant,
    @HHHasRefrigerator_Constant,
    @HHHasWashingmachine_Constant,
    @HHHasGasStove_Constant,
    @HHHasTV_Constant,
    @HHHasComputer_Constant,
    @HHHasSolarPanel_Constant,
    @HHHasGenerator_Constant,
    @HHHasMotorCycle_Constant,
    @HHHasCar_Constant,
    @HHNumberOfCattleOwned_Constant,
    @HHNumberOfSheepGoatsOwned_Constant,
    @HHNumberOfDonkeysOwned_Constant,
    @Bakool_Constant,
    @Bari_Constant,
    @Hiraan_Constant,
    @LowerShabelle_Constant,
    @WoqooyiGalbeed_Constant,
    @MiddleShabelle_Constant,
    @Mudug_Constant,
    @Sanaag_Constant,
    @Sool_Constant,
    @PMT_Constant
);

-- Step 1: Create a table variable to hold all weights
DECLARE @Weights TABLE (
    Code NVARCHAR(100),
    Weight NVARCHAR(100)
);
/*SELECT @SquaredHouseHoldSize_Weight = T1.Weight
        FROM HouseholdWelfareScoreWeights T1
                INNER JOIN HouseholdWelfareScoreConstants  T2 ON T1.HWSConstantId=T2.Id
                INNER JOIN SystemCodeDetails  T3 ON T2.PMTParameterId=T3.Id
        WHERE T3.Code=@SquaredHouseHoldSize_Constant AND T1.CategoryId=@CategoryId;
        */
-- Step 2: Insert all needed weights in one go
INSERT INTO @Weights (Code, Weight)
SELECT T3.Code, T1.Weight
FROM HouseholdWelfareScoreWeights T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId = T2.Id
INNER JOIN SystemCodeDetails T3 ON T2.PMTParameterId = T3.Id
WHERE T1.CategoryId = @CategoryId
    AND T3.Code IN (
        @HouseHoldSize_Constant,
        @SquaredHouseHoldSize_Constant,
        @HeadWidowedFemale_Constant,
        @EducationHHheadSecodaryHigher_Constant,
        @HHHasChildren04YearsOld_Constant,
        @NumberOfWorkingAgeMembersNotWorking_Constant,
        @AtLeastOneMemberOwnsBusiness_Constant,
        @AtLeastOneMemberWorksForHHBusiness_Constant,
        @AtLeastOneMemberEmployedInServices_Constant,
        @UrbanArea_Constant,
        @HHHasMembersAbove65_Constant,
        @NomadicHousehold_Constant,
        @IDPHouseholdFor5Years_Constant,
        @HHLivesSeprateApartment_Constant,
        @HHLivesInVilla_Constant,
        @MembersWhoReadWrite15_Constant,
        @HHLivesInTent_Constant,
        @WaterPipedDwelling_Constant,
        @WaterPipedYard_Constant,
        @WaterBroughtInTanker_Constant,
        @LightingSourceElectricity_Constant,
        @CookingFuelWood_Constant,
        @CookingFuelWaste_Constant,
        @ToiletType_Constant,
        @FlooringTypeMud_Constant,
        @RoofingTypeTile_Constant,
        @RoofingTypeWoodGrassPlasticOther_Constant,
        @HHHAccessAgriculturalland1HactoreOrGreater_Constant,
        @HHHAccessNonAgriculturalland_Constant,
        @HHHasRefrigerator_Constant,
        @HHHasWashingmachine_Constant,
        @HHHasGasStove_Constant,
        @HHHasTV_Constant,
        @HHHasComputer_Constant,
        @HHHasSolarPanel_Constant,
        @HHHasGenerator_Constant,
        @HHHasMotorCycle_Constant,
        @HHHasCar_Constant,
        @HHNumberOfCattleOwned_Constant,
        @HHNumberOfSheepGoatsOwned_Constant,
        @HHNumberOfDonkeysOwned_Constant,
        @Bakool_Constant,
        @Bari_Constant,
        @Hiraan_Constant,
        @LowerShabelle_Constant,
        @WoqooyiGalbeed_Constant,
        @MiddleShabelle_Constant,
        @Mudug_Constant,
        @Sanaag_Constant,
        @Sool_Constant,
        @PMT_Constant
    );

-- Step 3: Assign values from @Weights to your variables
SELECT
    @HouseHoldSize_Weight = MAX(CASE WHEN Code = @HouseHoldSize_Constant THEN Weight END),
    @SquaredHouseHoldSize_Weight = MAX(CASE WHEN Code = @SquaredHouseHoldSize_Constant THEN Weight END),
    @HeadWidowedFemale_Weight = MAX(CASE WHEN Code = @HeadWidowedFemale_Constant THEN Weight END),
    @EducationHHheadSecodaryHigher_Weight = MAX(CASE WHEN Code = @EducationHHheadSecodaryHigher_Constant THEN Weight END),
    @HHHasChildren04YearsOld_Weight = MAX(CASE WHEN Code = @HHHasChildren04YearsOld_Constant THEN Weight END),
    @NumberOfWorkingAgeMembersNotWorking_Weight = MAX(CASE WHEN Code = @NumberOfWorkingAgeMembersNotWorking_Constant THEN Weight END),
    @AtLeastOneMemberOwnsBusiness_Weight = MAX(CASE WHEN Code = @AtLeastOneMemberOwnsBusiness_Constant THEN Weight END),
    @AtLeastOneMemberWorksForHHBusiness_Weight = MAX(CASE WHEN Code = @AtLeastOneMemberWorksForHHBusiness_Constant THEN Weight END),
    @AtLeastOneMemberEmployedInServices_Weight = MAX(CASE WHEN Code = @AtLeastOneMemberEmployedInServices_Constant THEN Weight END),
    @UrbanArea_Weight = MAX(CASE WHEN Code = @UrbanArea_Constant THEN Weight END),
    @HHHasMembersAbove65_Weight = MAX(CASE WHEN Code = @HHHasMembersAbove65_Constant THEN Weight END),
    @NomadicHousehold_Weight = MAX(CASE WHEN Code = @NomadicHousehold_Constant THEN Weight END),
    @IDPHouseholdFor5Years_Weight = MAX(CASE WHEN Code = @IDPHouseholdFor5Years_Constant THEN Weight END),
    @HHLivesSeprateApartment_Weight = MAX(CASE WHEN Code = @HHLivesSeprateApartment_Constant THEN Weight END),
    @HHLivesInVilla_Weight = MAX(CASE WHEN Code = @HHLivesInVilla_Constant THEN Weight END),
    @MembersWhoReadWrite15_Weight = MAX(CASE WHEN Code = @MembersWhoReadWrite15_Constant THEN Weight END),
    @HHLivesInTent_Weight = MAX(CASE WHEN Code = @HHLivesInTent_Constant THEN Weight END),
    @WaterPipedDwelling_Weight = MAX(CASE WHEN Code = @WaterPipedDwelling_Constant THEN Weight END),
    @WaterPipedYard_Weight = MAX(CASE WHEN Code = @WaterPipedYard_Constant THEN Weight END),
    @WaterBroughtInTanker_Weight = MAX(CASE WHEN Code = @WaterBroughtInTanker_Constant THEN Weight END),
    @LightingSourceElectricity_Weight = MAX(CASE WHEN Code = @LightingSourceElectricity_Constant THEN Weight END),
    @CookingFuelWood_Weight = MAX(CASE WHEN Code = @CookingFuelWood_Constant THEN Weight END),
    @CookingFuelWaste_Weight = MAX(CASE WHEN Code = @CookingFuelWaste_Constant THEN Weight END),
    @ToiletType_Weight = MAX(CASE WHEN Code = @ToiletType_Constant THEN Weight END),
    @FlooringTypeMud_Weight = MAX(CASE WHEN Code = @FlooringTypeMud_Constant THEN Weight END),
    @RoofingTypeTile_Weight = MAX(CASE WHEN Code = @RoofingTypeTile_Constant THEN Weight END),
    @RoofingTypeWoodGrassPlasticOther_Weight = MAX(CASE WHEN Code = @RoofingTypeWoodGrassPlasticOther_Constant THEN Weight END),
    @HHHAccessAgriculturalland1HactoreOrGreater_Weight = MAX(CASE WHEN Code = @HHHAccessAgriculturalland1HactoreOrGreater_Constant THEN Weight END),
    @HHHAccessNonAgriculturalland_Weight = MAX(CASE WHEN Code = @HHHAccessNonAgriculturalland_Constant THEN Weight END),
    @HHHasRefrigerator_Weight = MAX(CASE WHEN Code = @HHHasRefrigerator_Constant THEN Weight END),
    @HHHasWashingmachine_Weight = MAX(CASE WHEN Code = @HHHasWashingmachine_Constant THEN Weight END),
    @HHHasGasStove_Weight = MAX(CASE WHEN Code = @HHHasGasStove_Constant THEN Weight END),
    @HHHasTV_Weight = MAX(CASE WHEN Code = @HHHasTV_Constant THEN Weight END),
    @HHHasComputer_Weight = MAX(CASE WHEN Code = @HHHasComputer_Constant THEN Weight END),
    @HHHasSolarPanel_Weight = MAX(CASE WHEN Code = @HHHasSolarPanel_Constant THEN Weight END),
    @HHHasGenerator_Weight = MAX(CASE WHEN Code = @HHHasGenerator_Constant THEN Weight END),
    @HHHasMotorCycle_Weight = MAX(CASE WHEN Code = @HHHasMotorCycle_Constant THEN Weight END),
    @HHHasCar_Weight = MAX(CASE WHEN Code = @HHHasCar_Constant THEN Weight END),
    @HHNumberOfCattleOwned_Weight = MAX(CASE WHEN Code = @HHNumberOfCattleOwned_Constant THEN Weight END),
    @HHNumberOfSheepGoatsOwned_Weight = MAX(CASE WHEN Code = @HHNumberOfSheepGoatsOwned_Constant THEN Weight END),
    @HHNumberOfDonkeysOwned_Weight = MAX(CASE WHEN Code = @HHNumberOfDonkeysOwned_Constant THEN Weight END),
    @Bakool_Weight = MAX(CASE WHEN Code = @Bakool_Constant THEN Weight END),
    @Bari_Weight = MAX(CASE WHEN Code = @Bari_Constant THEN Weight END),
    @Hiraan_Weight = MAX(CASE WHEN Code = @Hiraan_Constant THEN Weight END),
    @LowerShabelle_Weight = MAX(CASE WHEN Code = @LowerShabelle_Constant THEN Weight END),
    @WoqooyiGalbeed_Weight = MAX(CASE WHEN Code = @WoqooyiGalbeed_Constant THEN Weight END),
    @MiddleShabelle_Weight = MAX(CASE WHEN Code = @MiddleShabelle_Constant THEN Weight END),
    @Mudug_Weight = MAX(CASE WHEN Code = @Mudug_Constant THEN Weight END),
    @Sanaag_Weight = MAX(CASE WHEN Code = @Sanaag_Constant THEN Weight END),
    @Sool_Weight = MAX(CASE WHEN Code = @Sool_Constant THEN Weight END),
    @PMTConstant_Weight = MAX(CASE WHEN Code = @PMT_Constant THEN Weight END)
from @Weights
        -- Household Size

SELECT
    -- Household size and squared size
    @HouseHoldSize_Size = COUNT(HM.Id),
    @SquaredHouseHoldSize = COUNT(HM.Id) * COUNT(HM.Id),

    -- Is head widowed female
    @IsHeadWidowedFemale = MAX(CASE 
        WHEN MS.Id IS NOT NULL AND RS.Id IS NOT NULL AND SX.Id IS NOT NULL THEN 1 
        ELSE 0 
    END),

    -- Is education of HH head secondary or higher
    @IsEducationHHheadSecodaryHigher = MAX(CASE 
        WHEN SL.Id IS NOT NULL AND RS2.Id IS NOT NULL THEN 1 
        ELSE 0 
    END),

    -- Has children aged 0–4
    @HHHasChildren04YearsOld = MAX(CASE 
        WHEN HM.DateOfBirth <= HH.SurveyDate 
             AND DATEADD(YEAR, 5, HM.DateOfBirth) > HH.SurveyDate THEN 1 
        ELSE 0 
    END),

    -- Count of working-age members not working
    @HasNumberOfWorkingAgeMembersNotWorking = SUM(CASE 
        WHEN DATEDIFF(YEAR, HM.DateOfBirth, HH.SurveyDate) >= 10
             AND HM.HasWorkedInMonthId = @NoSystemCodeDetailId
             AND HM.IsAttendingSchoolId = @NoSystemCodeDetailId
             AND (HM.HasDisabilityId = @NoSystemCodeDetailId OR HM.HasDisabilityId IS NULL) 
        THEN 1 ELSE 0 
    END),

    -- At least one owns a business
    @AtLeastOneMemberOwnsBusiness = MAX(CASE 
        WHEN MA1.Code = 'Non-farm Own-account work' THEN 1 
        ELSE 0 
    END),

    -- At least one works for HH business
    @AtLeastOneMemberWorksForHHBusiness = MAX(CASE 
        WHEN MA2.Code = 'Help in any kind of non-farm business owned by household' THEN 1 
        ELSE 0 
    END),

    -- At least one employed in services
    @AtLeastOneMemberEmployedInServices = MAX(CASE 
        WHEN SE.Code IN (
            'Construction','Wholesale','Accommodation','Transportation','Information','RealEstate','Financial',
            'Administrative and support service activities','Public administration and defense / security',
            'Professional, scientific, technical activities','Human health and social work','Education',
            'Arts, entertainment and recreation','Other','Household work as employers and for own use',
            'Activities for extraterritorial organizations.'
        ) THEN 1 ELSE 0 
    END)

FROM HouseholdMembers HM
LEFT JOIN Households HH ON HM.HouseholdId = HH.Id

-- For IsHeadWidowedFemale
LEFT JOIN SystemCodeDetailView MS ON HM.MaritalStatusId = MS.Id 
    AND MS.ParentCode = 'MAS' AND MS.Code = 'Widowed'
LEFT JOIN SystemCodeDetailView RS ON HM.RelationshipId = RS.Id 
    AND RS.ParentCode = 'Relationship' AND RS.Code = 'Self'
LEFT JOIN SystemCodeDetailView SX ON HM.SexId = SX.Id 
    AND SX.ParentCode = 'Sex' AND SX.Code = 'Female'

-- For IsEducationHHheadSecodaryHigher
LEFT JOIN SystemCodeDetailView SL ON HM.HighestSchoolLevelId = SL.Id 
    AND SL.ParentCode = 'SL' 
    AND SL.Code NOT IN ('Pre-school', 'Lower primary (class 1 - 5)', 'Upper primary (class 6 - 8)')
LEFT JOIN SystemCodeDetailView RS2 ON HM.RelationshipId = RS2.Id 
    AND RS2.ParentCode = 'Relationship' AND RS2.Code = 'Self'

-- For Business ownership and help
LEFT JOIN SystemCodeDetails MA1 ON HM.MonthMainActivityId = MA1.Id
LEFT JOIN SystemCodeDetails MA2 ON HM.MonthMainActivityId = MA2.Id

-- For service sector employment
LEFT JOIN SystemCodeDetails SE ON HM.SectorId = SE.Id

WHERE HM.HouseholdId = @HouseholdId;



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







        SET @IsNomadicHousehold = (SELECT (CASE WHEN T1.ChangeLivingArrangementId =@YesSystemCodeDetailId  THEN 1 ELSE 0 END) AS IsNomadicHousehold
        FROM HouseholdCharacteristics T1
        WHERE T1.HouseholdId=@HouseholdId);




      


        SET @IsIDPHouseholdFor5Years = (
    SELECT CASE 
            WHEN  COALESCE(T1.IsIdpHouseholdId, 0) = @YesSystemCodeDetailId THEN 1 
            ELSE 0 
           END AS IsIDPHousehold
        FROM HouseholdCharacteristics T1
        -- INNER JOIN SystemCodeDetailView T2
        -- ON T1.YearsDisplacedId = T2.Id
        --AND T2.ParentCode = 'IDPYears'
        --AND T2.Code NOT IN ('BETWEEN1AND2YESRS','BETWEEN2AND3YEARS', 'BETWEEN3AND4YEARS','BETWEEN4AND5YEARS')
        WHERE T1.HouseholdId = @HouseholdId
);


     

        SET @IsHHLivesSeprateApartment = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesSeperateApartment
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Apartment'
        WHERE T1.HouseholdId=@HouseholdId);



    



        SET @IsHHLivesInVilla = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesInVilla
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Separated house'
        WHERE t1.HouseholdId=@HouseholdId);


      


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



     


        SET @HHLivesInTent = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS HHLivesinTent
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.HouseTypeId=T2.Id AND T2.ParentCode='HouseTypes' AND T2.Code='Tent'
        WHERE HouseholdId=@HouseholdId);







        SET @WaterPipedDwelling = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Piped water into the home'
        WHERE HouseholdId=@HouseholdId);

       


        SET @WaterPipedYard = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS WaterPipedYard
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Piped water into compound'
        WHERE HouseholdId=@HouseholdId);



   

        SET @WaterBroughtInTanker = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END)  AS WaterBroughtInTanker
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.WaterSourceId=T2.Id AND T2.ParentCode='WaterSource' AND T2.Code='Tanker-truck'
        WHERE T1.HouseholdId=@HouseholdId);


       


        SET @LightingSourceElectricity = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS LightingSourceElectricity
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.ElectricitySourceId=T2.Id AND T2.ParentCode='Electricity source' AND T2.Code='Connection to a mini-grid or grid'
        WHERE T1.HouseholdId=@HouseholdId);





        SET @CookingFuelWood = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWood
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='Wood'
        WHERE T1.HouseholdId=@HouseholdId);







        SET @CookingFuelWaste = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS CookingFuelWaste
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.EnergySourceId=T2.Id AND T2.ParentCode='CES' AND T2.Code='Animal Waste/Dung'
        WHERE T1.HouseholdId=@HouseholdId);





        SET @ToiletType = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS ToiletType
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.ToiletId=T2.Id AND T2.ParentCode='Toilet Type' AND T2.Code IN('Shared toilet','Other')
        WHERE T1.HouseholdId=@HouseholdId);



       



        --SET @FlooringTypeMud = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS FlooringTypeMud
        --FROM HouseholdCharacteristics T1
        --INNER JOIN SystemCodeDetailView T2 ON T1.FloorMaterialId=T2.Id AND T2.ParentCode='FloorMaterial' AND t2.Code='Mud/Sand'
        --WHERE T1.HouseholdId=@HouseholdId);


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







        SET @RoofingTypeTile = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS RoofingTypeTile
        FROM HouseholdCharacteristics T1
                INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId=T2.Id AND T2.ParentCode='RoofMaterial' AND T2.Code='Tiles'
        WHERE T1.HouseholdId=@HouseholdId);





        --SET @RoofingTypeWoodGrassPlasticOther = (SELECT (CASE WHEN COUNT(T1.HouseholdId) > 0 THEN 1 ELSE 0 END) AS RoofingTypeWoodGrassPlasticOther
        --FROM HouseholdCharacteristics T1
        --INNER JOIN SystemCodeDetailView T2 ON T1.RoofMaterialId=T2.Id AND T2.ParentCode='RoofMaterial' AND T2.Code IN('Wood','Plastic sheet or cloth','Harar (Somali traditional)','Raar','Other')
        --WHERE T1.HouseholdId=@HouseholdId);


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






        SET @HHHAccessNonAgriculturalland = (SELECT (CASE WHEN T1.HasNonAgriculturalLandId =@YesSystemCodeDetailId THEN 1 ELSE 0 END)  AS HHHAccessNonAgriculturalland
        FROM HouseholdCharacteristics T1
        WHERE T1.HouseholdId=@HouseholdId);



        SET @HHHasRefrigerator = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasRefrigerator
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Refrigerator'
        WHERE T1.Id=@HouseholdId);



      

        SET @HHHasWashingmachine = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasWashingmachine
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Washing machine'
        WHERE T1.Id=@HouseholdId);




      


        SET @HHHasGasStove = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END)   AS HHHasGasStove
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Gas stove'
        WHERE T1.Id=@HouseholdId);


    




        SET @HHHasTV = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasTV
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='TV'
        WHERE T1.Id=@HouseholdId);





     


        SET @HHHasComputer = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasComputer
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Computer equipment and accessories'
        WHERE T1.Id=@HouseholdId);







        SET @HHHasSolarPanel = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasSolarPanel
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Solar panel'
        WHERE T1.Id=@HouseholdId);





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



        SET @HHHasMotorCycle = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasMotorCycle
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code='Motorcycle or scooter'
        WHERE T1.Id=@HouseholdId);


 

     

        SET @HHHasCar = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN 1 ELSE 0 END) AS HHHasCar
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Durable' AND T3.Code IN ('Car','Truck','Mini-bus')
        WHERE T1.Id=@HouseholdId);




        SET @HHNumberOfCattleOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS CatttleOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Cattle'
        WHERE T1.Id=@HouseholdId);








        SET @HHNumberOfSheepGoatsOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfSheepGoatsOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Goats or sheep'
        WHERE T1.Id=@HouseholdId);





        SET @HHNumberOfDonkeysOwned = (SELECT (CASE WHEN SUM(T2.AssetNumber) > 0 THEN SUM(T2.AssetNumber) ELSE 0 END) AS HHNumberOfDonkeysOwned
        FROM Households T1
                INNER JOIN HouseholdAssets T2 ON T1.Id=T2.HouseholdId
                INNER JOIN SystemCodeDetailView T3 ON T2.AssetId=T3.Id AND T3.ParentCode='Livestock' AND T3.Code='Donkeys'
        WHERE T1.Id=@HouseholdId);







        SET @Bakool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bakool
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bakool'
        WHERE T1.Id=@HouseholdId);



  

        SET @Bari = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Bari
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Bari'
        WHERE T1.Id=@HouseholdId);







        SET @Hiraan = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Hiraan
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Hiraan'
        WHERE T1.Id=@HouseholdId);



  

        SET @LowerShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS LowerShabelle
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Lower Shabelle'
        WHERE T1.Id=@HouseholdId);






        SET @WoqooyiGalbeed = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS WoqooyiGalbeed
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Galgaduud'
        WHERE T1.Id=@HouseholdId);




 

        SET @MiddleShabelle = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END)AS MiddleShabelle
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Middle Shabelle'
        WHERE T1.Id=@HouseholdId);




      

        SET @Mudug = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Mudug
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Mudug'
        WHERE T1.Id=@HouseholdId);








        SET @Sanaag = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sanaag
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sanaag'
        WHERE T1.Id=@HouseholdId);


       


        SET @Sool = (SELECT (CASE WHEN COUNT(T1.Id) > 0 THEN 1 ELSE 0 END) AS Sool
        FROM Households T1
                INNER JOIN GeoViewCommunity T2 ON T1.CommunityId=T2.CommunityId AND T2.Region ='Sool'
        WHERE T1.Id=@HouseholdId);


       


       


        ----Insert Into HWSScores
INSERT INTO HouseholdWelfareScores
        (HouseholdId,ConstantResult,HWSConstantId,Score,CreatedOn)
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


SELECT @TotalScore = CAST(SUM(Score) AS FLOAT)
FROM HouseholdWelfareScores
WHERE HouseholdId = @HouseholdId;

---Update Household Score
UPDATE Households Set CRF13WelfareScore = @TotalScore WHERE Id = @HouseholdId;

--  SELECT  @TotalScore  AS TotalScore
PRINT  @TotalScore
END
GO
