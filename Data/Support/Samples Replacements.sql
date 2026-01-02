--UPDATE t1 set t1.StatusId =3428,t1.DownloadedOn = NULL, T1.SharedWithSupervisorOn = NULL from ThirdPartySampleDetails t1
--inner join Households t4 on t1.HouseholdId = t4.Id 
--inner join MobileAppUsersView t2  on t1.EnumerationTeammemberId = t2.teamMemberId
--where t1.RegisteredById IS NULL AND t1.SharedWithSupervisorOn IS NULL AND t4.EnumerationAreaId =28

--UPDATE t1 set t1.StatusId =3428,t1.DownloadedOn = NULL, t1.SharedWithSupervisorOn = NULL ,t1.EnumerationTeamMemberId = NULL
--from ThirdPartySampleDetails t1
--inner join Households t4 on t1.HouseholdId = t4.Id 
--inner join MobileAppUsersView t2  on t1.EnumerationTeammemberId = t2.teamMemberId
--where t1.RegisteredById IS NULL AND t1.SharedWithSupervisorOn IS NULL AND t4.EnumerationAreaId =28

--224 -119

----select * from EnumerationAreas where Re IS NOT NULL



--SELECT t1.*  from ThirdPartySampleDetails t1
--inner join Households t4 on t1.HouseholdId = t4.Id 
--inner join MobileAppUsersView t2  on t1.EnumerationTeammemberId = t2.teamMemberId
--where t1.RegisteredById IS  NULL AND t1.SharedWithSupervisorOn IS NOT  NULL  AND  t1.StatusId =3295

--SELECT * FROM SystemCodeDetailView Where ParentCode ='ThirdPartySampleStatus'