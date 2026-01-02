WITH EligibleHouseholds AS (
     SELECT DISTINCT T1.HouseholdId, T1.WelfareScore
     FROM DataRequestHouseholdQueryView T1
     INNER JOIN GeoViewCommunity T5 ON T1.CommunityId = T5.CommunityId
     INNER JOIN HouseholdMembersWithAgeView T6 ON T1.HouseholdId = T6.HouseholdId
     LEFT JOIN SystemCodeDetailView T7  ON T6.HighestSchoolLevelId = T7.Id
     WHERE T5.DistrictId =5  
     AND T6.Age BETWEEN 18 AND 29   
       AND (
        (T6.HighestSchoolLevelId IS NOT NULL AND T7.Code NOT IN (
            'Post secondary technical education',
            'Other post secondary (university first degree, masters, Phd)'
        ))
    )
   ),
RankedHouseholds AS (
    SELECT 
        EH.HouseholdId,
        EH.WelfareScore,
        PERCENT_RANK() OVER (ORDER BY EH.WelfareScore ASC, EH.HouseholdId ASC) AS Percentile
    FROM EligibleHouseholds EH
)


SELECT TOP 2000 T1.*
FROM RankedHouseholds RH
INNER JOIN DataRequestHouseholdQueryView T1 ON T1.HouseholdId = RH.HouseholdId
WHERE RH.Percentile <= 0.4
ORDER BY T1.WelfareScore ASC, T1.HouseholdId ASC;


select * from DataRequestFields where DatarequestId =11
UPDATE DataRequestFields SET FieldName ='ApplicantFourthName' WHERE ID =211 AND DataRequestId =11
UPDATE DataRequestFields SET FieldName ='NoOfMembers' WHERE ID =212 AND DataRequestId =11
UPDATE DataRequestFields SET FieldName ='PhoneOwnership' WHERE ID =214 AND DataRequestId =11
UPDATE DataRequestFields SET FieldName ='HasAlternatePhone' WHERE ID =215 AND DataRequestId =11
UPDATE DataRequestFields SET FieldName ='AlternatePhoneOwnership' WHERE ID =217 AND DataRequestId =11
UPDATE DataRequestFields SET FieldName ='OtherIdentityType' WHERE ID =222 AND DataRequestId =11