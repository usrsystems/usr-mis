CREATE   PROCEDURE [dbo].[GenerateThirdPartyRandomSample]
    @Id INT,
    @UserId VARCHAR(50)
AS
BEGIN
    -- Declare variables
    DECLARE @TotalHouseholds INT,
            @EnumerationAreaId INT,
            @Percentage DECIMAL(5, 2),
            @FinalSampleSize INT,
            @RemainingSampleSize INT,
            @ErrorMsg VARCHAR(256),
            @SysCode VARCHAR(50),
            @SysDetailCode VARCHAR(50),
            @SystemCodeDetailId INT,
            @SampleSize INT,
            @PartnerId INT;

    -- Set system code values
    SET @SysCode = 'ThirdPartySampleStatus';
    SET @SysDetailCode = 'Generated';

    -- Get System Code Detail Id
    SELECT @SystemCodeDetailId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode = @SysCode AND Code = @SysDetailCode;

    -- Validate sample header
    IF NOT EXISTS (
        SELECT 1 FROM ThirdPartySampleHeaders WHERE Id = @Id
    )
    BEGIN
        SET @ErrorMsg = 'Invalid Sample Id, Please ensure that the Sample Id Provided exists in the system';
        RAISERROR(@ErrorMsg, 16, 1);
        RETURN;
    END

    -- Fetch the percentage and EnumerationAreaId for the sample
    SELECT 
        @Percentage = Percentage,
        @EnumerationAreaId = EnumerationAreaId
    FROM ThirdPartySampleHeaders
    WHERE Id = @Id;

    -- Begin the transaction
    BEGIN TRANSACTION;

    -- Temp table: eligible households in the enumeration area
    CREATE TABLE #FilteredHouseholds
    (
        HouseholdId INT,
        EnumeratorId INT,
        EnumerationAreaId INT
    );

    -- Populate eligible households (not previously sampled, TypeId = 1)
    INSERT INTO #FilteredHouseholds (HouseholdId, EnumeratorId, EnumerationAreaId)
    SELECT 
        t1.Id AS HouseholdId,
        t1.EnumeratorId,
        t1.EnumerationAreaId
    FROM Households t1
    LEFT JOIN ThirdPartySampleDetails t2 ON t1.Id = t2.HouseholdId
    WHERE t2.Id IS NULL
      AND t1.TypeId = 1
      AND t1.EnumerationAreaId = @EnumerationAreaId;

    -- Temp table: sampled households
    CREATE TABLE #EnumeratorSampledHouseholds
    (
        HouseholdId INT,
        EnumeratorId INT
    );

    -- Add initially all eligible enumerator-linked households
    INSERT INTO #EnumeratorSampledHouseholds (HouseholdId, EnumeratorId)
    SELECT HouseholdId, EnumeratorId
    FROM #FilteredHouseholds;

    -- Get total number of filtered households
    SELECT @TotalHouseholds = COUNT(*) FROM #FilteredHouseholds;

    -- Calculate the required sample size
    SET @SampleSize = CAST(@TotalHouseholds * @Percentage / 100 AS INT);

    -- How many already inserted (enumerator-linked)
    SELECT @FinalSampleSize = COUNT(*) FROM #EnumeratorSampledHouseholds;

    IF @FinalSampleSize >= @SampleSize
    BEGIN
        -- Trim to desired sample size
        DELETE FROM #EnumeratorSampledHouseholds  
        WHERE HouseholdId NOT IN (
            SELECT TOP (@SampleSize) HouseholdId
            FROM #EnumeratorSampledHouseholds
            ORDER BY NEWID()
        );
    END
    ELSE
    BEGIN
        SET @RemainingSampleSize = @SampleSize - @FinalSampleSize;

        INSERT INTO #EnumeratorSampledHouseholds (HouseholdId, EnumeratorId)
        SELECT HouseholdId, EnumeratorId
        FROM #FilteredHouseholds
        WHERE HouseholdId NOT IN (
            SELECT HouseholdId FROM #EnumeratorSampledHouseholds
        )
        ORDER BY NEWID()
        OFFSET 0 ROWS
        FETCH NEXT (@RemainingSampleSize) ROWS ONLY;
    END

    -- Insert final sample into sample details
    INSERT INTO ThirdPartySampleDetails (HeaderId, HouseholdId, StatusId)
    SELECT @Id, HouseholdId, @SystemCodeDetailId
    FROM #EnumeratorSampledHouseholds;

    -- Update sample header as generated
    UPDATE ThirdPartySampleHeaders
    SET 
        StatusId = @SystemCodeDetailId,
        GeneratedById = @UserId,
        GeneratedOn = GETDATE()
    WHERE Id = @Id;

    COMMIT TRANSACTION;

    -- Return Sample ID
    SELECT @Id AS Id;

    -- Cleanup
    DROP TABLE #FilteredHouseholds;
    DROP TABLE #EnumeratorSampledHouseholds;
END;
