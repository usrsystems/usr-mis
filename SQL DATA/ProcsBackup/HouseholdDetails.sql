CREATE   PROC [dbo].[HouseholdDetails]
@TypeId int,
@StateId int,
@RegionId int,
@DistrictId int,
@CentreId int,
@StatusId int,
@StartDate datetime =NULL,
@EndDate datetime = NULL
AS

BEGIN
SELECT t1.srn
,t1.IdentityNumber
,t3.description as identitytype
,CONCAT (t1.FirstName,' ',t1.MiddleName,' ',t1.LastName,' ',t1.OtherNames) as applicantname
,t4.description as isapplicanthead
,t1.PhoneNumber
,t1.address	
,t2.community as village,t2.district,t2.region,t2.state 
,t6.name as registrationpoint
,t7.name as registrationplan
,TRY_CONVERT(DATE,t1.SurveyDate,103) AS SurveyDate
,t5.description as Status
	FROM households t1
INNER JOIN GeoViewCommunity t2 ON t2.CommunityId=t1.CommunityId
LEFT JOIN SystemCodeDetails t3 ON t3.id=t1.IdentityTypeId
INNER JOIN SystemCodeDetails t4 ON t4.id=t1.IsApplicantHeadId 
INNER JOIN SystemCodeDetails t5 ON t5.id=t1.StatusId 
INNER JOIN RegistrationCentres t6 ON t6.id=t1.RegistrationCentreId 
INNER JOIN RegistrationPeriods t7 ON t7.id=t1.RegistrationPeriodId 
WHERE t1.TypeId=@TypeId 
and (t2.StateId=@StateId or @StateId is null)
and (t2.DistrictId=@DistrictId or @DistrictId is null)
and (t2.RegionId=@RegionId or @RegionId is null)
and (t1.RegistrationCentreId=@CentreId or @CentreId is null)
and (t2.RegionId=@RegionId or @RegionId is null)
and (t1.StatusId=@StatusId or @StatusId is null)
and (t1.SurveyDate >=@StartDate or @StartDate is null)
and (t1.SurveyDate <=@EndDate or @EndDate is null);

end;
