SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[USRHouseholdDetails]
        @TypeId INT = 1,
        @StateId INT = NULL,
        @RegionId INT = NULL,
        @DistrictId INT = NULL,
        @CentreId INT = NULL,
        @StatusId INT = NULL,
        @DesignationId INT = NULL,
        @OrderBy VARCHAR(10) = NULL,
        @Percentile INT = NULL,
        @HasPregantWomenId INT = NULL,
        @HasLactingWomenId INT = NULL,
        @HasPregnanttLactatingWomenId INT = NULL,
        @GenderId INT = NULL,
        @AgeInYears INT = NULL,
        @CurrentAgeInYears INT = NULL,
        @AgeInMonths INT = NULL,
        @CurrentAgeInMonths INT = NULL,
        @AgeInyearsExpressionId VARCHAR(50) = NULL,
        @CurrentAgeInyearsExpressionId VARCHAR(50) = NULL,
        @AgeInMonthssExpressionId VARCHAR(50) = NULL,
        @CurrentAgeInMonthsExpressionId VARCHAR(50) = NULL
AS
BEGIN

        DECLARE @SQL NVARCHAR(MAX);

        DECLARE @ConditionFilters NVARCHAR(MAX) = '';

        -- Set default value for Percentile if NULL
        IF @Percentile IS NULL
        SET @Percentile = 100;

        -- Start building dynamic WHERE conditions
        SET @ConditionFilters = 'WHERE t1.TypeId = @TypeId';

        -- Dynamically add conditions for different parameters
        IF @StateId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t2.StateId = @StateId';

        IF @RegionId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t2.RegionId = @RegionId';

        IF @DistrictId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t2.DistrictId = @DistrictId';

        IF @CentreId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t1.RegistrationCentreId = @CentreId';

        IF @StatusId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t1.StatusId = @StatusId';

        IF @DesignationId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t9.DesignationId = @DesignationId';

        IF @GenderId IS NOT NULL
        SET @ConditionFilters = @ConditionFilters + ' AND t11.SexId = @GenderId';

        IF @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NULL AND @HasPregnanttLactatingWomenId IS NULL AND (@AgeInyearsExpressionId IS NOT NULL OR @CurrentAgeInyearsExpressionId IS NOT NULL OR @AgeInMonthssExpressionId IS NOT NULL OR @CurrentAgeInMonthsExpressionId IS NOT NULL) 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantId = @HasPregantWomenId';

        IF @HasLactingWomenId IS NOT NULL AND @HasPregantWomenId IS NULL AND @HasPregnanttLactatingWomenId IS NULL AND ( @AgeInyearsExpressionId IS NOT NULL OR @CurrentAgeInyearsExpressionId IS NOT NULL OR @AgeInMonthssExpressionId IS NOT NULL OR @CurrentAgeInMonthsExpressionId IS NOT NULL) 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsLactatingId = @HasLactingWomenId';

        IF @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NOT NULL AND @HasPregnanttLactatingWomenId IS NULL AND ( @AgeInyearsExpressionId IS NOT NULL OR @CurrentAgeInyearsExpressionId IS NOT NULL OR @AgeInMonthssExpressionId IS NOT NULL OR @CurrentAgeInMonthsExpressionId IS NOT NULL) 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantId = @HasPregantWomenId OR t11.IsLactatingId = @HasLactingWomenId';


        IF @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NOT NULL AND @HasPregnanttLactatingWomenId IS NOT NULL AND ( @AgeInyearsExpressionId IS NOT NULL OR @CurrentAgeInyearsExpressionId IS NOT NULL OR @AgeInMonthssExpressionId IS NOT NULL OR @CurrentAgeInMonthsExpressionId IS NOT NULL) 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantId = @HasPregantWomenId OR t11.IsLactatingId = @HasLactingWomenId OR  t11.IsPregnantLactatingId = @HasPregnanttLactatingWomenId';



        IF @HasPregnanttLactatingWomenId  IS NOT NULL AND @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NULL AND @AgeInyearsExpressionId IS  NULL AND @CurrentAgeInyearsExpressionId IS  NULL AND @AgeInMonthssExpressionId IS  NULL AND @CurrentAgeInMonthsExpressionId IS  NULL 
                        SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantId = @HasPregantWomenId OR t11.IsPregnantLactatingId = @HasPregnanttLactatingWomenId)';

        IF @HasPregnanttLactatingWomenId  IS NOT NULL AND @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NOT NULL AND @AgeInyearsExpressionId IS  NULL AND @CurrentAgeInyearsExpressionId IS  NULL AND @AgeInMonthssExpressionId IS  NULL AND @CurrentAgeInMonthsExpressionId IS  NULL 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantId = @HasPregantWomenId OR t11.IsLactatingId = @HasLactingWomenId OR t11.IsPregnantLactatingId = @HasPregnanttLactatingWomenId)';



        IF @HasPregnanttLactatingWomenId  IS  NULL AND @HasPregantWomenId IS NOT NULL AND @HasLactingWomenId IS NOT NULL AND @AgeInyearsExpressionId IS  NULL AND @CurrentAgeInyearsExpressionId IS  NULL AND @AgeInMonthssExpressionId IS  NULL AND @CurrentAgeInMonthsExpressionId IS  NULL 
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsLactatingId = @HasLactingWomenId OR t11.@HasPregantWomenId = @HasPregantWomenId)';



        IF @HasPregnanttLactatingWomenId IS NOT NULL AND @HasPregantWomenId IS NULL AND @HasLactingWomenId IS NULL AND (@AgeInyearsExpressionId IS NOT NULL OR @CurrentAgeInyearsExpressionId IS NOT NULL OR @AgeInMonthssExpressionId IS NOT NULL OR @CurrentAgeInMonthsExpressionId IS NOT NULL)
                SET @ConditionFilters = @ConditionFilters + '  AND (t11.IsPregnantLactatingId = @HasPregnanttLactatingWomenId';

        ---Apply dynamic Age comparison expressions
        IF @AgeInyearsExpressionId IS NOT NULL AND (@HasLactingWomenId IS NOT NULL OR @HasPregnanttLactatingWomenId IS NOT NULL OR @HasPregantWomenId IS NOT NULL)
                SET @ConditionFilters = @ConditionFilters + ' OR DATEDIFF(YEAR, t11.DateOfBirth, t11.SurveyDate) ' + @AgeInyearsExpressionId + ' @AgeInYears )';

        IF @AgeInyearsExpressionId IS NOT NULL AND (@HasLactingWomenId IS  NULL AND @HasPregnanttLactatingWomenId IS  NULL AND @HasPregantWomenId IS  NULL)
                SET @ConditionFilters = @ConditionFilters + ' AND DATEDIFF(YEAR, t11.DateOfBirth, t11.SurveyDate) ' + @AgeInyearsExpressionId + ' @AgeInYears';


        IF @CurrentAgeInyearsExpressionId IS NOT NULL AND (@HasLactingWomenId IS NOT NULL OR @HasPregnanttLactatingWomenId IS NOT NULL OR @HasPregantWomenId IS NOT NULL)
        SET @ConditionFilters = @ConditionFilters + ' OR DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) ' + @CurrentAgeInyearsExpressionId + ' @CurrentAgeInYears )';

        IF @CurrentAgeInyearsExpressionId IS NOT NULL AND (@HasLactingWomenId IS  NULL AND @HasPregnanttLactatingWomenId IS  NULL AND @HasPregantWomenId IS  NULL)
                SET @ConditionFilters = @ConditionFilters + ' AND DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) ' + @CurrentAgeInyearsExpressionId + ' @CurrentAgeInYears';


        IF @AgeInMonthssExpressionId IS NOT NULL AND (@HasLactingWomenId IS NOT NULL OR @HasPregnanttLactatingWomenId IS NOT NULL OR @HasPregantWomenId IS NOT NULL)
        SET @ConditionFilters = @ConditionFilters + ' OR (CASE WHEN DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate) = 0 THEN DATEDIFF(MONTH, t11.DateOfBirth, t1.SurveyDate) ELSE (DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate) * 12) + DATEDIFF(MONTH, DATEADD(YEAR, DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate), t11.DateOfBirth), t1.SurveyDate) END) ' + @AgeInMonthssExpressionId + ' @AgeInMonths)';


        IF @AgeInMonthssExpressionId IS NOT NULL AND (@HasLactingWomenId IS  NULL AND @HasPregnanttLactatingWomenId IS NULL AND @HasPregantWomenId IS  NULL)
                SET @ConditionFilters = @ConditionFilters + ' AND (CASE WHEN DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate) = 0 THEN DATEDIFF(MONTH, t11.DateOfBirth, t1.SurveyDate) ELSE (DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate) * 12) + DATEDIFF(MONTH, DATEADD(YEAR, DATEDIFF(YEAR, t11.DateOfBirth, t1.SurveyDate), t11.DateOfBirth), t1.SurveyDate) END) ' + @AgeInMonthssExpressionId + ' @AgeInMonths';


        IF @CurrentAgeInMonthsExpressionId IS NOT NULL AND (@HasLactingWomenId IS NOT NULL OR @HasPregnanttLactatingWomenId IS NOT NULL OR @HasPregantWomenId IS NOT NULL)
        SET @ConditionFilters = @ConditionFilters + ' OR (CASE WHEN DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) = 0 THEN DATEDIFF(MONTH, t11.DateOfBirth, GETDATE()) ELSE (DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) * 12) + DATEDIFF(MONTH, DATEADD(YEAR, DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()), t11.DateOfBirth), GETDATE()) END) ' + @CurrentAgeInMonthsExpressionId + ' @CurrentAgeInMonths)';


        IF @CurrentAgeInMonthsExpressionId IS NOT NULL AND (@HasLactingWomenId IS  NULL AND @HasPregnanttLactatingWomenId IS  NULL AND @HasPregantWomenId IS  NULL)
                SET @ConditionFilters = @ConditionFilters + ' AND (CASE WHEN DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) = 0 THEN DATEDIFF(MONTH, t11.DateOfBirth, GETDATE()) ELSE (DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()) * 12) + DATEDIFF(MONTH, DATEADD(YEAR, DATEDIFF(YEAR, t11.DateOfBirth, GETDATE()), t11.DateOfBirth), GETDATE()) END) ' + @CurrentAgeInMonthsExpressionId + ' @CurrentAgeInMonths';

        -- Construct the final SQL query with dynamic WHERE conditions
        SET @SQL = N'SELECT DISTINCT TOP ('+ CAST(@Percentile AS VARCHAR(10)) + ') PERCENT
        t1.srn,
        t1.IdentityNumber,
        t3.description AS identity_type,
        CONCAT(t1.FirstName, '' '', t1.MiddleName, '' '', t1.OtherNames) AS applicantname,
        t4.description AS isapplicanthead,
        t1.PhoneNumber,
        t1.address,
        t2.district,
        t2.region,
        t2.state,
        t9.Name AS community,
        t6.name AS registrationpoint,
        t7.name AS registrationplan,
        TRY_CONVERT(DATE, t1.SurveyDate, 103) AS SurveyDate,
        t8.WelfareScore,
        t10.description AS designation,
        t5.description AS Status
    FROM households t1
    INNER JOIN GEOVIEW t2 ON t2.DistrictId = t1.DistrictId
    LEFT JOIN SystemCodeDetails t3 ON t3.id = t1.IdentityTypeId
    INNER JOIN SystemCodeDetails t4 ON t4.id = t1.IsApplicantHeadId
    INNER JOIN SystemCodeDetails t5 ON t5.id = t1.StatusId
    INNER JOIN RegistrationCentres t6 ON t6.id = t1.RegistrationCentreId
    INNER JOIN RegistrationPeriods t7 ON t7.id = t1.RegistrationPeriodId
    INNER JOIN USRHouseholds t8 ON t8.HouseholdId = t1.id
    INNER JOIN communities t9 ON t9.id = t1.CommunityId
    INNER JOIN SystemCodeDetails t10 ON t10.id = t9.DesignationId
    LEFT JOIN HouseholdMembers t11 ON t1.id = t11.HouseholdId
    ' + @ConditionFilters;

        ---If @OrderBy is provided, add the ORDER BY clause
        IF @OrderBy IS NOT NULL
            SET @SQL = @SQL + ' ORDER BY t8.WelfareScore ' + @OrderBy;
        ELSE
            SET @SQL = @SQL + ' ORDER BY t8.WelfareScore ASC';

        PRINT @SQL;

        ---Execute the dynamic SQL
        EXEC sp_executesql @SQL, N'@Percentile INT, @TypeId INT, @StateId INT, @DistrictId INT, @RegionId INT, @CentreId INT, @StatusId INT, @DesignationId INT, @GenderId INT, @HasPregantWomenId INT, @HasLactingWomenId INT, @HasPregnanttLactatingWomenId INT, @AgeInYears INT, @CurrentAgeInYears INT, @AgeInMonths INT, @CurrentAgeInMonths INT, @AgeInyearsExpressionId VARCHAR(50), @CurrentAgeInyearsExpressionId VARCHAR(50), @AgeInMonthssExpressionId VARCHAR(50), @CurrentAgeInMonthsExpressionId VARCHAR(50)', 
                  @Percentile, @TypeId, @StateId, @DistrictId, @RegionId, @CentreId, @StatusId, @DesignationId, @GenderId, @HasPregantWomenId, @HasLactingWomenId, @HasPregnanttLactatingWomenId, @AgeInYears, @CurrentAgeInYears, @AgeInMonths, @CurrentAgeInMonths, @AgeInyearsExpressionId, @CurrentAgeInyearsExpressionId, @AgeInMonthssExpressionId, @CurrentAgeInMonthsExpressionId;
END
GO
