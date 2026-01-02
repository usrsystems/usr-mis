

 SELECT T1.SerialNumber ,COUNT(T1.Id) TotalMembers 
 FROM HouseholdMembers T1
 INNER JOIN Households T2 ON T1.HouseholdId = T2.Id AND T2.RegistrationPeriodId =3
 GROUP BY T1.SerialNumber
 HAVING COUNT(T1.Id) > 1





SELECT *  
INTO DaynileHHCRFDataSet 
FROM (
    SELECT 
	 CAST(PARENT_KEY AS nvarchar(100)) 
    + '[' + CAST(serial_no_in_individuals_sheet AS nvarchar(10)) + ']' AS MemberKey,
        Registration_date AS RegistrationDate,
        applicant_data_state AS StateName,
        applicant_data_district AS DistrictName,
        applicant_data_village AS VillageName,
        applicant_data_main_phone_no AS MainPhoneNumber,
        applicant_data_main_phone_no_owner AS MainPhoneNumberOwner,
        applicant_data_alternative_phone_no AS AlterNatePhoneNumber,
        applicant_data_onwer_alternative_phone_no AS AlterNatePhoneNumberOWner,
        applicant_data_applicant_first_name AS FirstName,
        applicant_data_applicant_second_name As MiddleName,
        applicant_data_applicant_third_name AS LastName, 
        applicant_data_applicant_fourth_name AS FourthName,
        serial_no_in_individuals_sheet AS MemberSerialNumber,
        CASE 
            WHEN applicant_data_applicant_is_household_member = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_household_member = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdMember,
        applicant_data_applicant_is_hh_head AS IsHouseholdHead,
        applicant_data_no_of_members_in_hh AS NofOfHouseholdMembers,
        PARENT_KEY AS ParentKey
    FROM DaynileHHCRF10_40442

    UNION ALL

    SELECT 
	 CAST(PARENT_KEY AS nvarchar(100)) 
    + '[' + CAST(serial_no_in_individuals_sheet AS nvarchar(10)) + ']' AS MemberKey,
        Registration_date AS RegistrationDate,
        applicant_data_state AS StateName,
        applicant_data_district AS DistrictName,
        applicant_data_village AS VillageName,
        applicant_data_main_phone_no AS MainPhoneNumber,
        applicant_data_main_phone_no_owner AS MainPhoneNumberOwner,
        applicant_data_alternative_phone_no AS AlterNatePhoneNumber,
        applicant_data_onwer_alternative_phone_no AS AlterNatePhoneNumberOWner,
        applicant_data_applicant_first_name AS FirstName,
        applicant_data_applicant_second_name As MiddleName,
        applicant_data_applicant_third_name AS LastName, 
        applicant_data_applicant_fourth_name AS FourthName,
        serial_no_in_individuals_sheet AS MemberSerialNumber,
        CASE 
            WHEN applicant_data_applicant_is_household_member = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_household_member = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdMember,
        CASE 
            WHEN applicant_data_applicant_is_hh_head = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_hh_head = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdHead,
        applicant_data_no_of_members_in_hh AS NofOfHouseholdMembers,
        PARENT_KEY AS ParentKey
    FROM DaynileHHCRF12_10090
) AS Combined;



--MisMatching First Names
SELECT T1.*, T2.RefId,T2.FirstName
FROM DaynileHHCRFDataSet T1
LEFT JOIN HouseholdMembers T2 
    ON T1.MemberKey = T2.RefId
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
WHERE T2.RefId IS NOT NULL
  AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
      <> REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '');

---MisMatching Middle Names
SELECT T1.*, T2.RefId,T2.FirstName
FROM DaynileHHCRFDataSet T1
LEFT JOIN HouseholdMembers T2 
    ON T1.MemberKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
WHERE T2.RefId IS NOT NULL
  AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
      <> REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '');


---MisMatching Last Names
SELECT T1.*, T2.RefId,T2.FirstName
FROM DaynileHHCRFDataSet T1
LEFT JOIN HouseholdMembers T2 
    ON T1.MemberKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
WHERE T2.RefId IS NOT NULL
  AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
      <> REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '');


--Household  Respondent not in Household Roster and Marked as NOT Household Head
SELECT T1.*, T2.RefId,T2.OtherNames
FROM DaynileHHCRFDataSet T1
LEFT JOIN HouseholdMembers T2 
 ON T1.MemberKey = T2.RefId
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')  = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')  = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
WHERE T2.RefId IS NULL
AND  T1.IsHouseholdHead IS NULL OR T1.IsHouseholdHead =0




--Household Members
SELECT * 
INTO DaynileHHCRFMembersSet 
FROM (
SELECT  member_serial_no AS MemberSerialNo,first_member_name AS FirstName,second_member_name AS MiddleName,
third_member_name AS LastName, fourth_member_name AS FourthName, national_id_no AS NatiNnalo, sex AS Sex,date_of_birth AS DateOfBirth,PARENT_KEY AS Parentkey,ROSTER_KEY AS RosterKey
FROM DaynileHHMembersCRF10
UNION ALL
SELECT  member_serial_no AS MemberSerialNo,first_member_name AS FirstName,second_member_name AS MiddleName,
third_member_name AS LastName, fourth_member_name AS FourthName, national_id_no AS NatiNnalo, sex AS Sex,date_of_birth AS DateOfBirth,PARENT_KEY AS Parentkey,ROSTER_KEY AS RosterKey
FROM DaynileHHMembersCRF12
) AS Combined



SELECT T1.*, T2.DateOfBirth
FROM DaynileHHCRFMembersSet T1
LEFT JOIN HouseholdMembers T2 
    ON T1.RosterKey = T2.RefId 
   AND T1.ParentKey IS NOT NULL
WHERE T2.Id IS NOT NULL
  AND TRY_CAST(T1.DateOfBirth AS DATE) <> CAST(T2.DateOfBirth AS DATE);




  SELECT T1.*, T2.DateOfBirth
FROM DaynileHHCRFMembersSet T1
LEFT JOIN HouseholdMembers T2 
LEFT JOIN SystemCodeDetailView T3 ON T2.SexId = T3.Id
    ON T1.RosterKey = T2.RefId 
   AND T1.ParentKey IS NOT NULL
WHERE T2.Id IS NOT NULL
  AND  REPLACE(LTRIM(RTRIM(ISNULL(T3.Description, ''))), ' ', '') 
      <> REPLACE(LTRIM(RTRIM(ISNULL(T1.Sex, ''))), ' ', '');



      --RESPONDENT NAMES
      SELECT T1.*,T2.FirstName,t2.MiddleName,T2.LastName,T2.OtherNames FROM DaynileHHCRFDataSet T1
LEFT JOIN Households T2 ON T1.ParentKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
WHERE T2.RefId IS NOT NULL
   AND  REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')




       SELECT T1.*,T2.FirstName,t2.MiddleName,T2.LastName,T2.OtherNames FROM DaynileHHCRFDataSet T1
LEFT JOIN Households T2 ON T1.ParentKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
WHERE T2.RefId IS NOT NULL
   AND  REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')






SELECT DISTINCT
    T1.*,
    T2.FirstName,
    T2.MiddleName,
    T2.LastName
FROM DaynileHHCRFDataSet T1
LEFT JOIN DaynileHHCRFMembersSet T2 
    ON T1.ParentKey = T2.ParentKey
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
WHERE T2.RosterKey IS  NULL
ORDER BY T1.ParentKey, T1.FirstName, T1.LastName;





UPDATE T1 SET  T1.PartnerApprovedOn =GETDATE(),
	T1.PartnerApprovedById ='4e892e44-f333-41cb-a361-103fd764ef67',
	T1.PartnerApproverComments='BULK APPROVALS',
	T1.StatusId =116
	FROM Households T1 where T1.RegistrationPeriodId =3 AND T1.StatusId =3345


    --MATCHING ROSTER KEYS 
    SELECT DISTINCT
    T1.*,
    T2.FirstName,
    T2.MiddleName,
    T2.LastName,
    T2.FourthName,
    T2.RosterKey
FROM DaynileHHCRFDataSet T1
LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey AND T1.MemberKey =T2.Rosterkey
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
WHERE T2.RosterKey IS NOT NULL
 


---MISMATCHING  MIDDLE NAMES


SELECT DISTINCT
    T1.*,
    T2.FirstName,
    T2.MiddleName,
    T2.LastName,
    T2.FourthName,
    T2.RosterKey
FROM DaynileHHCRFDataSet T1
LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey AND T1.MemberKey =T2.Rosterkey
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')  
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
WHERE T2.RosterKey IS NOT NULL
 AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '')  
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')


---MISMATCHING ALL NAMES
SELECT DISTINCT
    T1.*,
    T2.FirstName,
    T2.MiddleName,
    T2.LastName,
    T2.FourthName,
    T2.RosterKey
FROM DaynileHHCRFDataSet T1
LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey AND T1.MemberKey =T2.Rosterkey
WHERE T2.RosterKey IS NOT NULL
 AND ( REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')  
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
      OR REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
      OR REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '')  
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
      OR REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')  
       <> REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
      )

---MISMATCHING ALL NAMES
    SELECT DISTINCT
    T1.*,
    T2.FirstName,
    T2.MiddleName,
    T2.LastName,
    T2.FourthName,
    T2.RosterKey
FROM DaynileHHCRFDataSet T1
LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey 
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '')  = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '')   = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '')   = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
WHERE T2.RosterKey IS NOT NULL AND T1.MemberKey <> T2.Rosterkey




SELECT  T1.*,T3.FirstName,T3.MiddleName,T3.LastName,T3.OtherNames FROM DaynileExceptionList T1
INNER JOIN Households T2 ON T1.SRN = T2.SRN
INNER JOIN HouseholdMembers T3 ON T2.Id = T3.HouseholdId
AND REPLACE(LTRIM(RTRIM(ISNULL(T1.REAL_NAME, ''))), ' ', '') <> REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T3.FirstName,' ',T3.MiddleName,' ',T3.LastName,' ',T3.OtherNames), ''))), ' ', '')
WHERE T2.Id IS NOT NULL



SELECT DISTINCT 
    T4.ParentKey,
    T1.REAL_NAME AS [Actual Name],
    T1.SRN AS HouseholdSRN,
    T1.REGISTERED_NAME AS [Registered Name],
    CONCAT(T4.FirstName,' ',T4.MiddleName,' ',T4.LastName,' ',T4.FourthName) AS [WFP Main File FullName],
    T2.PhoneNumber AS USRPhoneNumber,
    T4.MainPhoneNumber AS WFPPhoneNumber,
    CASE 
        WHEN LTRIM(RTRIM(ISNULL(T2.PhoneNumber, ''))) = LTRIM(RTRIM(ISNULL(T4.MainPhoneNumber, ''))) 
             AND T2.PhoneNumber IS NOT NULL 
             THEN 'YES'
        ELSE 'NO'
    END AS IsMatching
FROM DaynileExceptionList T1
INNER JOIN Households T2 
    ON T1.SRN = T2.SRN
INNER JOIN DaynileHHCRFDataSet T4 
    ON T2.RefId = T4.ParentKey;



group by T1.SRN,T4.ParentKey, T1.REAL_NAME ,T1.SRN ,T1.REGISTERED_NAME,
CONCAT(T5.FirstName,' ',T5.MiddleName,' ',T5.LastName,' ',T5.FourthName) 

select PhoneNumber from HouseholdMembers


HAVING COUNT(T1.SRN) > 1
--WHERE  REPLACE(LTRIM(RTRIM(ISNULL(T1.REAL_NAME, ''))), ' ', '') <>REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T4.FirstName,' ',T4.MiddleName,' ',T4.LastName,' ',T4.FourthName), ''))), ' ', '')
 
 SELECT T4.ParentKey, T1.REAL_NAME AS RealName,T1.SRN AS SRN,T1.REGISTERED_NAME AS RegisteredName,
CONCAT(T4.FirstName,' ',T4.MiddleName,' ',T4.LastName,' ',T4.FourthName) AS WFPFullName,T2.RefId AS USRereferenceKey FROM DaynileExceptionList T1
INNER JOIN Households T2 ON T1.SRN = T2.SRN
INNER JOIN DaynileHHCRFMembersSet T4 ON T2.RefId =T4.ParentKey


select * from SystemCodeDetailView where ParentCode ='Relationship'





SELECT *  
INTO DaynileHHCRFUpdatedRecords
FROM (
    SELECT 
	 CAST(PARENT_KEY AS nvarchar(100)) 
    + '[' + CAST(serial_no_in_individuals_sheet AS nvarchar(10)) + ']' AS MemberKey,
        Registration_date AS RegistrationDate,
        applicant_data_state AS StateName,
        applicant_data_district AS DistrictName,
        applicant_data_village AS VillageName,
        applicant_data_main_phone_no AS MainPhoneNumber,
        applicant_data_main_phone_no_owner AS MainPhoneNumberOwner,
        applicant_data_alternative_phone_no AS AlterNatePhoneNumber,
        applicant_data_onwer_alternative_phone_no AS AlterNatePhoneNumberOWner,
        applicant_data_applicant_first_name AS FirstName,
        applicant_data_applicant_second_name As MiddleName,
        applicant_data_applicant_third_name AS LastName, 
        applicant_data_applicant_fourth_name AS FourthName,
        serial_no_in_individuals_sheet AS MemberSerialNumber,
        CASE 
            WHEN applicant_data_applicant_is_household_member = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_household_member = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdMember,
        applicant_data_applicant_is_hh_head AS IsHouseholdHead,
        applicant_data_no_of_members_in_hh AS NofOfHouseholdMembers,
        PARENT_KEY AS ParentKey
    FROM DaynileHHCRFUpdated10_40442

    UNION ALL

    SELECT 
	 CAST(PARENT_KEY AS nvarchar(100)) 
    + '[' + CAST(serial_no_in_individuals_sheet AS nvarchar(10)) + ']' AS MemberKey,
        Registration_date AS RegistrationDate,
        applicant_data_state AS StateName,
        applicant_data_district AS DistrictName,
        applicant_data_village AS VillageName,
        applicant_data_main_phone_no AS MainPhoneNumber,
        applicant_data_main_phone_no_owner AS MainPhoneNumberOwner,
        applicant_data_alternative_phone_no AS AlterNatePhoneNumber,
        applicant_data_onwer_alternative_phone_no AS AlterNatePhoneNumberOWner,
        applicant_data_applicant_first_name AS FirstName,
        applicant_data_applicant_second_name As MiddleName,
        applicant_data_applicant_third_name AS LastName, 
        applicant_data_applicant_fourth_name AS FourthName,
        serial_no_in_individuals_sheet AS MemberSerialNumber,
        CASE 
            WHEN applicant_data_applicant_is_household_member = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_household_member = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdMember,
        CASE 
            WHEN applicant_data_applicant_is_hh_head = 'Yes' THEN 1 
            WHEN applicant_data_applicant_is_hh_head = 'No' THEN 0 
            ELSE NULL
        END AS IsHouseholdHead,
        applicant_data_no_of_members_in_hh AS NofOfHouseholdMembers,
        PARENT_KEY AS ParentKey
    FROM DaynileHHCRFUpdated12_10090
) AS Combined;



--10009
SELECT T1.*, T2.RefId,T2.FirstName,T2.MiddleName,T2.LastName
FROM DaynileHHCRFUpdatedRecords T1
LEFT JOIN HouseholdMembers T2 
    ON T1.MemberKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
   = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
    AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
    = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
WHERE T2.RefId IS NULL

--MISMATCH NAMES
SELECT T1.*, T2.RefId,T2.FirstName,T2.MiddleName,T2.LastName,T2.RefId
FROM DaynileHHCRFUpdatedRecords T1
LEFT JOIN Households T2 
    ON T1.ParentKey = T2.RefId
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
   = REPLACE(LTRIM(RTRIM(ISNULL(T2.OtherNames, ''))), ' ', '')
    AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
    = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
WHERE T2.RefId IS NULL



SELECT * 
INTO DaynileHHCRFMembersSetAnalysisUpdated
FROM (
SELECT  member_serial_no AS MemberSerialNo,first_member_name AS FirstName,second_member_name AS MiddleName,
third_member_name AS LastName, fourth_member_name AS FourthName, national_id_no AS NatiNnalo, sex AS Sex,date_of_birth AS DateOfBirth,PARENT_KEY AS Parentkey,ROSTER_KEY AS RosterKey
FROM DaynileHHMembersCRF12_40442
UNION ALL
SELECT  member_serial_no AS MemberSerialNo,first_member_name AS FirstName,second_member_name AS MiddleName,
third_member_name AS LastName, fourth_member_name AS FourthName, national_id_no AS NatiNnalo, sex AS Sex,date_of_birth AS DateOfBirth,PARENT_KEY AS Parentkey,ROSTER_KEY AS RosterKey
FROM DaynileHHCRFMembersSetUpdated12_10090
) AS Combined











select top 5  * from DaynileHHCRFMembersSetAnalysisUpdated


SELECT T1.*,T2.FirstName,T2.MiddleName,T2.LastName,T3.FirstName,T3.MiddleName,T3.LastName
FROM DaynileHHCRFMembersSetAnalysisUpdated T1
INNER JOIN DaynileHHCRFUpdatedRecords T3 ON T1.ParentKey = T3.ParentKey
LEFT JOIN DaynileHHCRFMembersSet T2 ON T1.ParentKey = T2.Parentkey AND T1.Rosterkey = T2.Rosterkey
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
   = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
    AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
    = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
WHERE T2.Rosterkey IS NULL

SELECT * FROM DaynileHHCRFMembersSetAnalysisUpdated where ParentKey ='uuid:2f59b8c4-087d-4d5d-b615-540c6edc8248'

SELECT * FROM Households where RefId ='uuid:2f59b8c4-087d-4d5d-b615-540c6edc8248'
select * from HouseholdMembers where HouseholdId=163521









select COUNT(1) AS Totals from DaynileHHCRFMembersSetAnalysisUpdated


select COUNT(1) AS Totals from DaynileHHCRFMembersSet





SELECT
    name AS TableName,
    create_date AS CreationDate,
    modify_date AS LastModifiedDate
FROM
    sys.tables
WHERE
    modify_date >= '2025-08-06' -- Replace with your desired date
ORDER BY
    modify_date DESC;
 


SELECT T3.* FROM MissingMainRespondentdetails1788 T3
LEFT JOIN  HouseholdMembers T4 ON T3.MemberKey = T4.RefId
WHERE t4.Id Is  null










select top 5  * from DaynileHHCRFMembersSetAnalysisUpdated


SELECT T1.*,T2.FirstName,T2.MiddleName,T2.LastName,T3.FirstName,T3.MiddleName,T3.LastName
FROM DaynileHHCRFMembersSetAnalysisUpdated T1
INNER JOIN DaynileHHCRFUpdatedRecords T3 ON T1.ParentKey = T3.ParentKey
LEFT JOIN DaynileHHCRFMembersSet T2 ON T1.ParentKey = T2.Parentkey AND T1.Rosterkey = T2.Rosterkey
	AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') 
       = REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '')
   AND REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') 
   = REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '')
    AND REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') 
    = REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '')
WHERE T2.Rosterkey IS NULL

SELECT * FROM DaynileHHCRFMembersSetAnalysisUpdated where ParentKey ='uuid:2f59b8c4-087d-4d5d-b615-540c6edc8248'

SELECT * FROM Households where RefId ='uuid:2f59b8c4-087d-4d5d-b615-540c6edc8248'
select * from HouseholdMembers where HouseholdId=163521









select COUNT(1) AS Totals from DaynileHHCRFMembersSetAnalysisUpdated


select COUNT(1) AS Totals from DaynileHHCRFMembersSet





SELECT
    name AS TableName,
    create_date AS CreationDate,
    modify_date AS LastModifiedDate
FROM
    sys.tables
WHERE
    modify_date >= '2025-08-06' -- Replace with your desired date
ORDER BY
    modify_date DESC;
 


SELECT T3.* FROM MissingMainRespondentdetails1788 T3
LEFT JOIN  HouseholdMembers T4 ON T3.MemberKey = T4.RefId
WHERE t4.Id Is  null




SELECT 
    T1.ParentKey AS PreviousParentKey,
    T2.ParentKey AS CurrentParentKey,
    T1.Rosterkey AS PreviousRosterkey,
    T2.Rosterkey AS CurrentRosterkey,
    CONCAT(T1.FirstName,' ',T1.MiddleName, ' ',T1.LastName,' ',T1.FourthName) AS CurrentMemberName,
    CONCAT(T2.FirstName,' ',T2.MiddleName, ' ',T2.LastName,' ',T2.FourthName) AS PreviousMemberName,
   CONCAT(T3.FirstName,' ',T3.MiddleName, ' ',T3.LastName,' ',T3.FourthName) AS CurrentRespondentName,
    CONCAT(T4.FirstName,' ',T4.MiddleName, ' ',T4.LastName,' ',T4.FourthName) AS PreviousRespondentName,
    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FirstNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS MiddleNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS LastNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FourthNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName,T1.MiddleName,T1.LastName,T1.FourthName), ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T2.FirstName,T2.MiddleName,T2.LastName,T2.FourthName), ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FullNameMatch
FROM DaynileHHCRFMembersSetAnalysisUpdated T1
INNER JOIN DaynileHHCRFUpdatedRecords T3 ON T1.ParentKey = T3.ParentKey
LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.Parentkey AND T1.Rosterkey = T2.Rosterkey
LEFT JOIN DaynileHHCRFDataSet T4 ON T4.ParentKey = T2.ParentKey








SELECT 
    T1.ParentKey AS PreviousParentKey,
    T2.ParentKey AS CurrentParentKey,
    CONCAT(T1.FirstName,' ',T1.MiddleName, ' ',T1.LastName,' ',T1.FourthName) AS PreviousRespondentName ,
    CONCAT(T2.FirstName,' ',T2.MiddleName, ' ',T2.LastName,' ',T2.FourthName) AS CurrentRespondentName,
    T2.MainPhoneNumber AS PreviousMainPhoneNumber,
    T1.MainPhoneNumber AS CurrentMainPhoneNumber,
     CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.MainPhoneNumber, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.MainPhoneNumber, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS MainPhoneNumberMatch,
    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.FirstName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.FirstName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FirstNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.MiddleName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.MiddleName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS MiddleNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.LastName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.LastName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS LastNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(T1.FourthName, ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(T2.FourthName, ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FourthNameMatch,

    CASE 
        WHEN REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName,T1.MiddleName,T1.LastName,T1.FourthName), ''))), ' ', '') =
             REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T2.FirstName,T2.MiddleName,T2.LastName,T2.FourthName), ''))), ' ', '') 
        THEN 'YES' ELSE 'NO' END AS FullNameMatch
FROM DaynileHHCRFDataSet T1
INNER JOIN DaynileHHCRFUpdatedRecords T2 ON T1.ParentKey = T2.ParentKey





WITH CTE AS (
    SELECT
        T4.ParentKey AS PrevParentKey,
        T1.ParentKey AS CurrParentKey,
        CASE WHEN T3.ParentKey IS NOT NULL THEN 1 ELSE 0 END AS InT3,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName), ''))), ' ', '')) AS Name1,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T4.FirstName, T4.MiddleName, T4.LastName, T4.FourthName), ''))), ' ', '')) AS Name2
    FROM DaynileHHCRFDataSet T4  
    LEFT JOIN DaynileHHCRFUpdatedRecords T1 ON T4.ParentKey = T1.ParentKey
    LEFT JOIN DaynileHHCRFMembersSetAnalysisUpdated T3  ON T1.ParentKey = T3.ParentKey
    LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey
)
SELECT
    -- Original analysis
    COUNT(DISTINCT CurrParentKey) AS TotalCurrentRecords,     
    COUNT(DISTINCT PrevParentKey) AS TotalPreviousHouseholds,   
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL THEN CurrParentKey END) AS TotalMatchingRespondentNames,   
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL THEN CurrParentKey END) AS TotalMismatchingNames,

    -- Additional breakdown
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL AND InT3 = 1 THEN CurrParentKey END) AS MatchingPartofHousehold,
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL AND InT3 = 0 THEN CurrParentKey END) AS MatchingNotPartOfHousehold,

    -- NEW: Mismatching names breakdown
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL AND InT3 = 1 THEN CurrParentKey END) AS MismatchingPartofHousehold,
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL AND InT3 = 0 THEN CurrParentKey END) AS MismatchingNotPartOfHousehold
FROM CTE;



WITH CTE AS (
    SELECT
        T1.ParentKey AS CurrParentKey,
        T4.ParentKey AS PrevParentKey,
        T3.RosterKey AS CurrentRosterKey,
        CASE WHEN T3.ParentKey IS NOT NULL THEN 1 ELSE 0 END AS IsHouseholdMemberFlag,
        
        -- Readable names
        CONCAT(T4.FirstName, ' ', T4.MiddleName, ' ', T4.LastName, ' ', T4.FourthName) AS PrevFullName,
        CONCAT(T1.FirstName, ' ', T1.MiddleName, ' ', T1.LastName, ' ', T1.FourthName) AS CurrFullName,
        
        -- Cleaned names for comparison
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName), ''))), ' ', '')) AS Name1,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T4.FirstName, T4.MiddleName, T4.LastName, T4.FourthName), ''))), ' ', '')) AS Name2,
        
        ROW_NUMBER() OVER (PARTITION BY T1.ParentKey ORDER BY T1.ParentKey) AS rn
    FROM DaynileHHCRFUpdatedRecords T1
    LEFT JOIN DaynileHHCRFDataSet T4  
        ON T4.ParentKey = T1.ParentKey
    LEFT JOIN DaynileHHCRFMembersSetAnalysisUpdated T3  
        ON T1.ParentKey = T3.ParentKey
    LEFT JOIN DaynileHHCRFMembersSet T2 
        ON T4.ParentKey = T2.ParentKey
)
SELECT
    CurrParentKey,
    PrevParentKey,
    PrevFullName AS PreviousName,
    CurrFullName AS CurrentName,
    
    CASE WHEN Name1 = Name2 THEN 'YES' ELSE 'NO' END AS IsMatching,
    
    CASE WHEN Name1 <> Name2 
         THEN CONCAT('Replaced By (', ISNULL(CurrFullName, ''), ')')
         ELSE '' 
    END AS ReplacementInfo,
    
    CASE WHEN IsHouseholdMemberFlag = 1 THEN 'YES' ELSE 'NO' END AS IsHouseholdMember,

    CASE WHEN IsHouseholdMemberFlag = 1 THEN CurrentRosterKey ELSE NULL END AS HouseholdMemberRosterKey

FROM CTE
WHERE rn = 1
  AND Name1 <> Name2
  AND Name2 IS NOT NULL
ORDER BY CurrParentKey;



WITH CTE AS (
    SELECT
        T1.ParentKey AS CurrParentKey,
        T4.ParentKey AS PrevParentKey,
        
        -- Find matching household member's RosterKey by matching cleaned name
        T3.RosterKey AS MatchingRosterKey,
        
        CASE WHEN T3.ParentKey IS NOT NULL THEN 1 ELSE 0 END AS IsHouseholdMemberFlag,
        
        -- Readable names
        CONCAT(T4.FirstName, ' ', T4.MiddleName, ' ', T4.LastName, ' ', T4.FourthName) AS PrevFullName,
        CONCAT(T1.FirstName, ' ', T1.MiddleName, ' ', T1.LastName, ' ', T1.FourthName) AS CurrFullName,
        
        -- Cleaned names for comparison
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName), ''))), ' ', '')) AS Name1,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T4.FirstName, T4.MiddleName, T4.LastName, T4.FourthName), ''))), ' ', '')) AS Name2,
        
        ROW_NUMBER() OVER (PARTITION BY T1.ParentKey ORDER BY T1.ParentKey) AS rn
    FROM DaynileHHCRFUpdatedRecords T1
    LEFT JOIN DaynileHHCRFDataSet T4  
        ON T4.ParentKey = T1.ParentKey
    LEFT JOIN DaynileHHCRFMembersSetAnalysisUpdated T3  
        ON T1.ParentKey = T3.ParentKey
        AND UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T3.FirstName, T3.MiddleName, T3.LastName, T3.FourthName), ''))), ' ', '')) =
            UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName), ''))), ' ', ''))
    LEFT JOIN DaynileHHCRFMembersSet T2 
        ON T4.ParentKey = T2.ParentKey
)
SELECT
    CurrParentKey,
    PrevParentKey,
    PrevFullName AS PreviousName,
    CurrFullName AS CurrentName,
    
    CASE WHEN Name1 = Name2 THEN 'YES' ELSE 'NO' END AS IsMatching,
    
    CASE WHEN Name1 <> Name2 
         THEN CONCAT('Replaced By (', ISNULL(CurrFullName, ''), ')')
         ELSE '' 
    END AS ReplacementInfo,
    
    CASE WHEN IsHouseholdMemberFlag = 1 THEN 'YES' ELSE 'NO' END AS IsHouseholdMember,

    CASE WHEN IsHouseholdMemberFlag = 1 THEN MatchingRosterKey ELSE NULL END AS HouseholdMemberRosterKey

FROM CTE
WHERE rn = 1
  AND Name1 <> Name2
  AND Name2 IS NOT NULL
ORDER BY CurrParentKey;






WITH CTE AS (
    SELECT
        T4.ParentKey AS PrevParentKey,
        T1.ParentKey AS CurrParentKey,
        CASE WHEN T3.ParentKey IS NOT NULL THEN 1 ELSE 0 END AS InT3,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T1.FirstName, T1.MiddleName, T1.LastName, T1.FourthName), ''))), ' ', '')) AS Name1,
        UPPER(REPLACE(LTRIM(RTRIM(ISNULL(CONCAT(T4.FirstName, T4.MiddleName, T4.LastName, T4.FourthName), ''))), ' ', '')) AS Name2
    FROM DaynileHHCRFDataSet T4  
    LEFT JOIN DaynileHHCRFUpdatedRecords T1 ON T4.ParentKey = T1.ParentKey
    LEFT JOIN DaynileHHCRFMembersSetAnalysisUpdated T3  ON T1.ParentKey = T3.ParentKey
    LEFT JOIN DaynileHHCRFMembersSet T2  ON T1.ParentKey = T2.ParentKey
)
SELECT
    -- Original analysis
    COUNT(DISTINCT CurrParentKey) AS TotalCurrentRecords,     
    COUNT(DISTINCT PrevParentKey) AS TotalPreviousHouseholds,   
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL THEN CurrParentKey END) AS TotalMatchingRespondentNames,   
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL THEN CurrParentKey END) AS TotalMismatchingNames,

    -- Additional breakdown
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL AND InT3 = 1 THEN CurrParentKey END) AS MatchingPartofHousehold,
    COUNT(DISTINCT CASE WHEN Name1 = Name2 AND CurrParentKey IS NOT NULL AND InT3 = 0 THEN CurrParentKey END) AS MatchingNotPartOfHousehold,

    -- NEW: Mismatching names breakdown
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL AND InT3 = 1 THEN CurrParentKey END) AS MismatchingPartofHousehold,
    COUNT(DISTINCT CASE WHEN Name1 <> Name2 AND Name2 IS NOT NULL AND CurrParentKey IS NOT NULL AND InT3 = 0 THEN CurrParentKey END) AS MismatchingNotPartOfHousehold
FROM CTE;
