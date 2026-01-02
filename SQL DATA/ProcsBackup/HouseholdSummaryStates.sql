CREATE   PROC [dbo].[HouseholdSummaryStates]
        @TypeId INT,
        @StateId INT,
        @RegionId INT,
        @DistrictId INT,
        @CentreId INT,
        @StatusId INT,
        @StartDate DATETIME,
        @EndDate DATETIME

AS
BEGIN

        SELECT COUNT(*) as Count, t2.state
        FROM households t1
                INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
        WHERE t1.TypeId=@TypeId
                and (t2.StateId=@StateId or @StatusId is null)
                and (t2.DistrictId=@DistrictId or @DistrictId is null)
                and (t2.RegionId=@RegionId or @RegionId is null)
                and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
                and (t2.RegionId=@RegionId or @RegionId is null)
                and (t1.StatusId=@StatusId or @StatusId is null)
                and (t1.SurveyDate>=@StartDate or @StartDate is null)
                and (t1.SurveyDate<=@EndDate or @EndDate is null)
        GROUP BY t2.state;
end;