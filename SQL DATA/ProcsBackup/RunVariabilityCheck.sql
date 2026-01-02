CREATE   PROCEDURE [dbo].[RunVaribilityCheck]
        @DistrictId INT,
        @SampleHeaderId INT,
        @CreatedById VARCHAR(50)
AS
BEGIN
        DECLARE @ErrorMsg VARCHAR(256)
        DECLARE @SysCode VARCHAR(50)
        DECLARE @SysDetailCode VARCHAR(50)
        DECLARE @StatusId VARCHAR(50)
        DECLARE @WelfareScoreExpressionCode VARCHAR(50)
        DECLARE @TotalHouseholdRecords INT
        DECLARE @UserId VARCHAR(50)
        DECLARE @TotalVariability Numeric(19,2)
        DECLARE @variabilityId INT

        SET @SysCode = 'VariabilityStatus'
        SET @SysDetailCode = 'Generated'

        -- Fetch the StatusId in a single step
        SELECT @StatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode = @SysCode AND T1.Code = @SysDetailCode

        -- Validation checks to ensure necessary records exist
        IF NOT EXISTS(SELECT 1
        FROM ThirdPartySampleLocations
        WHERE DistrictId = @DistrictId AND HeaderId = @SampleHeaderId)
                SET @ErrorMsg = 'District does not exist in generated third-party sample locations'
        
     IF NOT EXISTS(SELECT 1
        FROM ThirdPartyHouseholds
        WHERE DistrictId = @DistrictId)
        SET @ErrorMsg = 'Third Party Household does not exist in the selected district'
        
        
     IF EXISTS(SELECT 1
        FROM VariabilityCheckHeaders
        WHERE DistrictId = @DistrictId AND SampleHeaderId = @SampleHeaderId)
        SET @ErrorMsg = 'Variability Check already exists for the selected district for the specified sample'
        

        IF ISNULL(@ErrorMsg, '') <> ''
    BEGIN
                RAISERROR(@ErrorMsg, 16, 1)
                RETURN
        END

        BEGIN TRANSACTION

        -- Create and populate temporary table for Variability
        IF OBJECT_ID('tempdb..#Variability') IS NOT NULL DROP TABLE #Variability
        CREATE TABLE #Variability
        (
                Id BIGINT IDENTITY(1,1),
                HouseholdId INT,
                PMTScore DECIMAL(19,2) DEFAULT 0,
                PMTScore2 DECIMAL(19,2) DEFAULT 0,
                TotalVariability NUMERIC(19,2) DEFAULT 0,
                Action NVARCHAR(50) DEFAULT 'RETAIN'
        )

        -- Insert data into #Variability table using JOIN
        INSERT INTO #Variability
                (HouseholdId)
        SELECT DISTINCT t2.HouseholdId
        FROM ThirdPartyHouseholds t1
                INNER JOIN ThirdPartySampleDetails t2 ON t1.ThirdPartySampleDetailId = t2.Id
                INNER JOIN Households t4 ON t2.HouseholdId = t4.Id
                INNER JOIN GEOVIEW t3 ON t1.DistrictId = t3.DistrictId
        WHERE t3.DistrictId = @DistrictId AND t2.HeaderId = @SampleHeaderId;

        -- If no records were inserted, raise an error and return
        IF (SELECT COUNT(*)
        FROM #Variability) < 1
    BEGIN
                RAISERROR('There were no samples generated for this location. Therefore, variability cannot be determined.', 16, 1)
                RETURN
        END

        -- Update PMTScore and PMTScore2 in one step
        UPDATE v
        SET v.PMTScore = ISNULL(h.WelfareScore, 0),
            v.PMTScore2 = ISNULL(t.WelfareScore, 0)
        FROM #Variability v
        LEFT JOIN Households h ON v.HouseholdId = h.Id
        LEFT JOIN ThirdPartySampleDetails s ON h.Id = s.HouseholdId
        INNER JOIN ThirdPartyHouseholds t ON s.Id = t.ThirdPartySampleDetailId;

        -- Calculate TotalVariability and the overall Variability
        UPDATE v
        SET v.TotalVariability = (v.PMTScore2 / v.PMTScore) * 100.0
        FROM #Variability v;

        SELECT @TotalHouseholdRecords = COUNT(*)
        FROM #Variability;
        SELECT @TotalVariability = ISNULL(SUM(TotalVariability) / @TotalHouseholdRecords, 0)
        FROM #Variability;

        -- Insert into VariabilityCheckHeaders
        INSERT INTO VariabilityCheckHeaders
          (DistrictId, Variance, SampleHeaderId, StatusId, CreatedById, CreatedOn)
        VALUES
                (@DistrictId, @TotalVariability, @SampleHeaderId, @StatusId, @CreatedById, GETDATE());

        -- Fetch the VariabilityId from the inserted row
        SET @variabilityId = SCOPE_IDENTITY();

        -- Insert into VariabilityCheckDetails
        INSERT INTO VariabilityCheckDetails(HouseholdId, Variance, ActionId,HeaderId)
        SELECT HouseholdId, ISNULL(TotalVariability,0 ), @StatusId,@variabilityId  FROM #Variability;

        -- Run Household Variability Check
        EXEC RunHouseholdsVariabilityCheck @variabilityId

        -- Clean up temporary table
        IF OBJECT_ID('tempdb..#Variability') IS NOT NULL DROP TABLE #Variability;

        -- Commit or rollback transaction based on errors
        IF @@ERROR > 0
    BEGIN
                ROLLBACK TRANSACTION;
                SELECT -1 AS StatusId, 'Error occurred during the operation.' AS [Description];
        END
    ELSE
    BEGIN
                COMMIT TRANSACTION;
                SELECT 0 AS StatusId, 'Success' AS [Description];
        END
END;
