CREATE   PROCEDURE [dbo].[HouseholdSummaryVillages]
    @TypeId INT = NULL,
    @StateId INT = NULL,
    @RegionId INT = NULL,
    @DistrictId INT = NULL,
    @CentreId INT = NULL,
    @StatusId INT = NULL,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SELECT
        COUNT(*) AS [count],
        t2.community AS village,
        t2.district,
        t2.region,
        t2.state
    FROM
        households t1
    INNER JOIN
        GeoViewCommunity t2 ON t2.CommunityId = t1.CommunityId
    WHERE
        t1.TypeId = @TypeId
        AND (t2.StateId = @StateId OR @StateId IS NULL)
        AND (t2.DistrictId = @DistrictId OR @DistrictId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t1.RegistrationCentreId = @CentreId OR @CentreId IS NULL)
        AND (t2.RegionId = @RegionId OR @RegionId IS NULL)
        AND (t1.StatusId = @StatusId OR @StatusId IS NULL)
         AND (t1.SurveyDate >= @StartDate OR @StartDate IS NULL)
        AND (t1.SurveyDate <= @EndDate OR @EndDate IS NULL)
    GROUP BY
        t2.community,
        t2.district,
        t2.region,
        t2.state;
END;
