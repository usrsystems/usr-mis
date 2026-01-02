CREATE PROCEDURE [dbo].[GenerateThirdPartyRandomSample]
        @Id INT,
        @UserId VARCHAR(50)
AS
BEGIN
        -- Declare variables
        DECLARE @TotalHouseholds INT, @CommunityId INT, @Percentage DECIMAL(5, 2);
        DECLARE @FinalSampleSize INT, @RemainingSampleSize INT;
        DECLARE @ErrorMsg VARCHAR(256);
        DECLARE @SysCode VARCHAR(50), @SysDetailCode VARCHAR(50);
        DECLARE @SystemCodeDetailId INT, @DataRequestCode VARCHAR(50);
        DECLARE @SampleSize INT;
         DECLARE @PartnerId INT;

        -- Set system code values
        SET @SysCode = 'ThirdPartySampleStatus';
        SET @SysDetailCode = 'Generated';

        -- Get System Code Detail Id
        SELECT @SystemCodeDetailId = Id
        FROM SystemCodeDetailView
        WHERE ParentCode = @SysCode AND Code = @SysDetailCode;

        -- Check if UserId is valid
        IF NOT EXISTS(SELECT 1
        FROM AspNetUsers
        WHERE Id = @UserId)
    BEGIN
                SET @ErrorMsg = 'Invalid User, Please ensure that the User account Provided has been registered in the USR system';
                RAISERROR(@ErrorMsg, 16, 1);
                RETURN;
        END

        -- Check if Sample Id is valid
        IF NOT EXISTS(SELECT 1
        FROM ThirdPartySampleHeaders
        WHERE Id = @Id)
    BEGIN
                SET @ErrorMsg = 'Invalid Sample Id, Please ensure that the Sample Id Provided exist in the system';
                RAISERROR(@ErrorMsg, 16, 1);
                RETURN;
        END

        -- Fetch the percentage for the sample
        SELECT @Percentage = Percentage
        FROM ThirdPartySampleHeaders
        WHERE Id = @Id;

         -- Fetch the PartnerId for the sample
        SELECT @PartnerId = PartnerId FROM ThirdPartySampleHeaders WHERE Id = @Id;

        -- Begin the transaction
        BEGIN TRANSACTION;

        -- Create temporary table to store filtered households
        CREATE TABLE #FilteredHouseholds
        (
                HouseholdId INT,
                EnumeratorId INT,
                DistrictId INT,
                CommunityId INT
        );

        -- Filter households based on the sample location (DistrictId or CommunityId)
        INSERT INTO #FilteredHouseholds (HouseholdId, EnumeratorId, DistrictId, CommunityId)
        SELECT t1.Id AS HouseholdId, t1.EnumeratorId, t1.DistrictId, t1.CommunityId
        FROM Households t1
        INNER JOIN ThirdPartySampleLocations t2 ON t1.DistrictId = t2.DistrictId
        INNER JOIN ThirdPartySampleHeaders t3 ON t2.HeaderId = t3.Id
        LEFT JOIN ThirdPartySampleDetails t4 ON t1.Id = t4.HouseholdId
        WHERE T4.Id IS NULL  AND T1.TypeId = 1 AND t3.Id = @Id AND (t2.CommunityId IS NULL OR t1.CommunityId = t2.CommunityId);
        -- CommunityId is optional

        -- Create temporary table to store sampled households for enumerators
        CREATE TABLE #EnumeratorSampledHouseholds
        (
                HouseholdId INT,
                EnumeratorId INT
        );

        -- Get unique enumerators in the filtered households
        INSERT INTO #EnumeratorSampledHouseholds
                (HouseholdId, EnumeratorId)
        SELECT HouseholdId, EnumeratorId
        FROM #FilteredHouseholds;

        -- Get the total number of filtered households
        SELECT @TotalHouseholds = COUNT(*)
        FROM #FilteredHouseholds;

        -- Calculate the sample size
        SET @SampleSize = CAST(@TotalHouseholds * @Percentage / 100 AS INT);

        -- Get the final sample size (including all enumerators)
        SELECT @FinalSampleSize = COUNT(*)
        FROM #EnumeratorSampledHouseholds;

        IF @FinalSampleSize >= @SampleSize
    BEGIN
                -- If we have enough households for all enumerators, select only the necessary amount
                DELETE FROM #EnumeratorSampledHouseholds  
        WHERE HouseholdId NOT IN
        (
     SELECT TOP (@SampleSize)
                        HouseholdId
                FROM #EnumeratorSampledHouseholds
                ORDER BY NEWID() -- Randomize selection
        );
        END
    ELSE
    BEGIN
                -- If we don't have enough households with enumerators, sample randomly from the remaining households
                SET @RemainingSampleSize = @SampleSize - @FinalSampleSize;

                -- Sample the remaining households randomly
                INSERT INTO #EnumeratorSampledHouseholds
                        (HouseholdId, EnumeratorId)
                SELECT HouseholdId, EnumeratorId
                FROM #FilteredHouseholds
                WHERE HouseholdId NOT IN (SELECT HouseholdId
                FROM #EnumeratorSampledHouseholds)
                ORDER BY NEWID()
        OFFSET 0 ROWS
        FETCH NEXT (@RemainingSampleSize) ROWS ONLY;
        END

        -- Insert the final sample into ThirdParty Sample Details
        INSERT INTO ThirdPartySampleDetails
                (HeaderId, HouseholdId, StatusId)
        SELECT @Id, HouseholdId, @SystemCodeDetailId
        FROM #EnumeratorSampledHouseholds;

        -- Update the status of the sample to Generated
        UPDATE ThirdPartySampleHeaders 
    SET StatusId = @SystemCodeDetailId, GeneratedById = @UserId, GeneratedOn = GETDATE()
    WHERE Id = @Id;

        -- If no errors occur, commit the transaction
        COMMIT TRANSACTION;

        -- Return the sample Id
        SELECT @Id AS Id;

        -- Clean up temporary tables
        DROP TABLE #FilteredHouseholds;
        DROP TABLE #EnumeratorSampledHouseholds;

END;
