SELECT TOP 4 Id,Srn,RefId FROM Households where Id = 106662

SELECT TOP 4 Id,HouseholdId ,RefId FROM HouseholdMembers where HouseholdId =106662

Select  T1.first_member_name AS ExcelName,t1.ROSTER_KEY ,T2.FirstName AS UsrName,t2.RefId from HMCRFVersion10DaynilePhase2Batch2  t1
INNER JOIN  HouseholdMembers t2 ON T1.ROSTER_KEY =t2.RefId
INNER JOIN Households t3 ON t2.HouseholdId = t3.Id
where t3.RefId = 'uuid:5c9a6e99-2b92-4c88-bb23-7a654685a30f'  and  t2.RefId = t1.ROSTER_KEY

SELECT Count(T1.Id) AS TotalHouseholds,T2.[Description] AS IsPregnantLactating 
FROM HouseholdMembers T1
INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
INNER JOIN SystemCodeDetailView T2 ON T1.IsPregnantLactatingId = T2.Id
WHERE T3.DistrictId =5
GROUP BY T2.[Description]

SELECT Count(T1.Id) AS TotalHouseholds, T2.[Description] AS IsPregnant
FROM HouseholdMembers T1
INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
INNER JOIN SystemCodeDetailView T2 ON T1.IsPregnantId = T2.Id
WHERE T3.DistrictId =5
GROUP BY T2.[Description]

SELECT Count(T1.Id) AS TotalHouseholds, T2.[Description] AS IsLactating
FROM HouseholdMembers T1
INNER JOIN Households T3 ON T1.HouseholdId = T3.Id
INNER JOIN SystemCodeDetailView T2 ON T1.IsLactatingId = T2.Id
WHERE T3.DistrictId =5
GROUP BY T2.[Description]


SELECT Count(1) AS TotyalHouseholds, 
CASE WHEN T1.lactating_pregnant = 1 THEN 'Yes' 
 WHEN T1.lactating_pregnant = 0 THEN 'No' ELSE 'Null'
END As PregantLactating 
FROM HMCRFVersion10DaynilePhase2Batch1 T1
Group By T1.lactating_pregnant

SELECT  T1.*
FROM HMCRFVersion10DaynilePhase2Batch1 T1
        LEFT JOIN HouseholdMembers T2 ON T1.ROSTER_KEY = T2.RefId
WHERE T1.lactating_pregnant =0 and t2.Id IS NULL


SELECT COUNT(1) FROM HouseholdMembersDataView WHERE LOWER(TRIM(District)) = LOWER(TRIM('GARASBALAY'))
AND IsPregnantLactating ='Yes'

select count(1) as TotalHouseholds from HouseholdMembers t1
inner join Households t2 on t1.HouseholdId = t2.Id
where T2.DistrictId = 125 and IsPregnantId =5


SELECT  T1.*
FROM HMCRFVersion10DaynilePhase2Batch1 T1
LEFT JOIN HouseholdMembers T2 ON T1.ROSTER_KEY = T2.RefId
WHERE T1.lactating_pregnant =0 and t2.Id IS NULL