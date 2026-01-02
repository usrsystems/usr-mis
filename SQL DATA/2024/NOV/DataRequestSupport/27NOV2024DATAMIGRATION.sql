SELECT t1.* FROM HMCRFVersion10DaynilePhase2Batch1 t1
INNER JOIN  Households  t3 on T3.RefId = T1.Parent_key 
LEFT JOIN HouseholdMembers t2 on t1.Roster_key = t2.RefId  AND T3.Id = t2.HouseholdId
where t2.RefId is null

UPDATE T1 SET t1.relationship_to_HOH ='Other' FROM HMCRFVersion10DaynilePhase2Batch1 t1
INNER JOIN  Households  t3 on T3.RefId = T1.Parent_key 
LEFT JOIN HouseholdMembers t2 on t1.Roster_key = t2.RefId  AND T3.Id = t2.HouseholdId
where t2.RefId is null


INSERT INTO HouseholdMembers(householdid, refid, SerialNumber,
 identitynumber,identitytypeid,OtherIdentityNumber,firstname,middlename, lastname,othernames,sexid
,KnowsDOBId,dateofbirth,AgeInYears,AgeInMonths,MonthOfBirthId
,relationshipid,relationshipother,ismotherresidentid, motherserialnumber, isfatherresidentid, fatherserialnumber,maritalstatusid, ispregnantid,islactatingid, membercanreadid, membercanwriteid, isattendingschoolid, currentschoollevelid, hasattendedschoolid, highestschoollevelid,
	  ismalnutritionedid, hasreceivedtreatmentid, hasreceivedvaccineid, hasdisabilityid, haschronicillnessid, hashealthinsuranceid, hasworkedinmonthid, monthmainactivityid, 
	  sectorid,sectorother, isjobsearchingid, hasreceivedprenatalcareid,crfversion,phase)
SELECT 
h.id as householdid,t1.Roster_Key,t1.Member_Serial_No,
t1.National_Id_No,v1.id as identitytypeid,other_id_type_number,first_member_name,second_member_name,third_member_name,fourth_member_name,t3.id sexid
,v2.id as KnowsDOBId
, TRY_CONVERT(DATE,t1.Date_Of_Birth,103) AS Date_Of_Birth
,NULLIF(age_years,'') as age_years
,NULLIF(age_in_months_less_than_1_yr,'') as age_in_months_less_than_1_yr
,v3.id as MonthOfBirthId
,t4.id relationshipid,Relationship_To_HoH_Other as relationshipother
,t6.id AS ismotherresidentid,serial_number_mother,t8.id AS isfatherresidentid,serial_number_father,t9.id AS maritalstatusid
,v4.id as ispregnantid,t10.id AS islactatingid,
t11.id AS membercanreadid,t12.id AS membercanwriteid,t13.id AS is_attendingschoolid,t14.id AS currentschoollevelid,t15.id AS hasattended_schoolid,t16.id AS highestschoollevelid,
t17.id as ismalnutritionedid,t18.id AS hasreceivedtreatmentid,t19.id AS hasreceivedvaccineid,t20.id AS hasdisabilityid,t21.id AS haschronicillnessid,t22.Id AS hashealthinsuranceid,
t23.id AS hasworkedinmonthid,t24.Id AS monthmainactivityid,t25.id AS sectorid,sector_last7days_other,t26.id AS isjobsearchingid,t27.id AS hasreceivedprenatalcareid,'CRF 10' AS crfversion,'Phase 2 Batch1 Daynile Data' as phase
 FROM HMCRFVersion10DaynilePhase2Batch1 t1
inner JOIN households h on h.RefId=t1.parent_key
INNER JOIN  SystemCodeDetails t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.sex))
INNER JOIN  SystemCodeDetailView t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.relationship_to_HOH)) and t4.ParentCode='Relationship'
left join HouseholdMembers vm1 on h.Id = vm1.HouseholdId AND vm1.RefId = t1.roster_key
LEFT JOIN  SystemCodeDetails t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.Mother_Resides_In_HH)) and t6.SystemCodeId=3 --Boolean Answers
LEFT JOIN  SystemCodeDetails t8  ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.Father_Resides_In_HH)) and t8.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t9  ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.Marital_Status))
LEFT JOIN  SystemCodeDetails t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.Lactating_pregnant)) and t10.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.Can_Read)) and t11.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.Can_Write)) and t12.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t13 ON TRIM(LOWER(t13.description))=TRIM(LOWER(t1.Schooling_Currently)) and t13.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t14 ON TRIM(LOWER(t14.description))=TRIM(LOWER(t1.Level_Of_Schooling))  
LEFT JOIN  SystemCodeDetails t15 ON TRIM(LOWER(t15.description))=TRIM(LOWER(t1.Schooled_Before)) and t15.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.Highest_Education))
LEFT JOIN  SystemCodeDetails t17 ON TRIM(LOWER(t17.description))=TRIM(LOWER(t1.Malnutrition)) and t17.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.Treatment))  and t18.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.Vaccination)) and t19.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.Disability)) and t20.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.Chronic_Illness)) and t21.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.Health_Insurance)) and t22.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.Worked_Last_7days)) and t23.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t24 ON TRIM(LOWER(t24.description))=TRIM(LOWER(t1.Main_Activity_Last7days))
LEFT JOIN  SystemCodeDetailView t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.Sector_Last7days)) and t25.ParentCode='Sector'
LEFT JOIN  SystemCodeDetails t26 ON TRIM(LOWER(t26.description))=TRIM(LOWER(t1.Willing_To_Work_Last7_Days)) and t26.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t27 ON TRIM(LOWER(t27.description))=TRIM(LOWER(t1.Pre_Natal_Care)) and t27.SystemCodeId=3
LEFT JOIN  SystemCodeDetailView v1 ON TRIM(LOWER(v1.description))=TRIM(LOWER(t1.Other_Id_Type)) and v1.ParentCode='IDType'
LEFT JOIN  SystemCodeDetails v2 ON TRIM(LOWER(v2.description))=TRIM(LOWER(t1.Know_Exact_Age)) and v2.SystemCodeId=3
LEFT JOIN  SystemCodeDetails v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.Birth_Month)) 
LEFT JOIN  SystemCodeDetails v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.Lactating_pregnant)) and v4.SystemCodeId=3 
where vm1.Id IS  NULL  



UPDATE t3
SET ApplicantId=t1.id,firstname=t1.FirstName,
MiddleName=t1.MiddleName,
LastName=t1.LastName,
OtherNames=t1.OtherNames,
IdentityTypeid=t1.IdentityTypeId,
IdentityNumber=t1.IdentityNumber
FROM HouseholdMembers t1 
inner join households t3 on t3.id=t1.householdid 
INNER JOIN IMPORTEDMISSINGHHMEBERSPHAS1CRF10DANYLE t2 ON t2.HouseholdId=t3.Id
WHERE t3.id=t1.HouseholdId and t1.SerialNumber=t2.Member_Serial_No and t1.RefId=t2.roster_key;


update t2 set t2.IsPregnantLactatingId = CASE WHEN t1.lactating_pregnant=1 THEN 5 ELSE 6 END 
from HMCRFVersion10DaynilePhase2Batch1  t1
INNER JOIN HouseholdMembers t2 on t1.roster_key = t2.RefId
INNER JOIN IMPORTEDMISSINGHHMEBERSPHAS1CRF10DANYLE T3 ON t2.HouseholdId = t3.HouseholdId
WHERE T1.lactating_pregnant IS NOT NULL AND T2.IsPregnantLactatingId IS NULL
AND  T2.RefId = t1.roster_key and t2.HouseholdId =t3.HouseholdId
 AND t1.lactating_pregnant =1



update t2 set t2.IsPregnantLactatingId = CASE 
WHEN t1.lactating_pregnant=0 THEN 6 
WHEN t1.lactating_pregnant=1 THEN 5
END 
from HMCRFVersion10DaynilePhase2Batch1  t1
INNER JOIN HouseholdMembers t2 on t1.roster_key = t2.RefId
INNER JOIN IMPORTEDMISSINGHHMEBERSPHAS1CRF10DANYLE T5 ON t2.HouseholdId = t5.HouseholdId
INNER JOIN SystemCodeDetailView  T3 ON T2.RelationshipId = T3.Id
INNER JOIN SystemCodeDetailView  T4 ON T2.SexId = T4.Id
WHERE T1.lactating_pregnant IS NOT NULL AND T2.IsPregnantLactatingId IS NULL


select count(1) AS Totals,t2.Description AS IsPregant from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsPregnantId =t2.Id
where  t4.DistrictId =5
group by t2.Description


select count(1) AS Totals,t2.Description AS IsLactating from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsLactatingId =t2.Id
where  t4.DistrictId =5
group by t2.Description

select count(1) AS Totals,t2.Description AS IsPregnantLactating from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsPregnantLactatingId =t2.Id
where  t4.DistrictId =5
group by t2.Description

select count(distinct T1.Id) TotaHouseholds from Households T1
INNER JOIN HMCRF9PHASE1HOUSEHOLDS T2 ON T1.RefId = T2.parent_key


select count(distinct T1.Id) TotaMembers from HouseholdMembers T1
INNER JOIN HMCRF9PHASE1HOUSEHOLDS T2 ON T1.RefId = T2.roster_key


select T1.*,T3.Id AS HouseholdId from HMCRF9PHASE1HOUSEHOLDS  T1
INNER JOIN Households T3 ON T1.parent_key = t3.refid
LEFT JOIN  HouseholdMembers T2 ON T1.roster_key  = T2.RefId
WHERE T2.ID IS NULL



Update  HMCRF9PHASE1HOUSEHOLDS set relationship_to_HOH ='Other' where relationship_to_HOH ='Other relative'




INSERT INTO HouseholdMembers(householdid, refid, SerialNumber,
 identitynumber,identitytypeid,OtherIdentityNumber,firstname,middlename, lastname,othernames,sexid
,KnowsDOBId,dateofbirth,AgeInYears,AgeInMonths,MonthOfBirthId
,relationshipid,relationshipother,ismotherresidentid, motherserialnumber, isfatherresidentid, fatherserialnumber,maritalstatusid, ispregnantlactatingid, membercanreadid, membercanwriteid, isattendingschoolid, currentschoollevelid, hasattendedschoolid, highestschoollevelid,
	  ismalnutritionedid, hasreceivedtreatmentid, hasreceivedvaccineid, hasdisabilityid, haschronicillnessid, hashealthinsuranceid, hasworkedinmonthid, monthmainactivityid, 
	  sectorid,sectorother, isjobsearchingid, hasreceivedprenatalcareid,crfversion,phase)
SELECT 
h.id as householdid,t1.Roster_Key,t1.Member_Serial_No,
t1.National_Id_No,v1.id as identitytypeid,other_id_type_number,first_member_name,second_member_name,third_member_name,fourth_member_name,t3.id sexid
,v2.id as KnowsDOBId
, TRY_CONVERT(DATE,t1.Date_Of_Birth,103) AS Date_Of_Birth
,NULLIF(age_years,'') as age_years
,NULLIF(age_in_months_less_than_1_yr,'') as age_in_months_less_than_1_yr
,v3.id as MonthOfBirthId
,t4.id relationshipid,Relationship_To_HoH_Other as relationshipother
,t6.id AS ismotherresidentid,serial_number_mother,t8.id AS isfatherresidentid,serial_number_father,t9.id AS maritalstatusid
,v4.id as ispregnantlactatingid,
t11.id AS membercanreadid,t12.id AS membercanwriteid,t13.id AS is_attendingschoolid,t14.id AS currentschoollevelid,t15.id AS hasattended_schoolid,t16.id AS highestschoollevelid,
t17.id as ismalnutritionedid,t18.id AS hasreceivedtreatmentid,t19.id AS hasreceivedvaccineid,t20.id AS hasdisabilityid,t21.id AS haschronicillnessid,t22.Id AS hashealthinsuranceid,
t23.id AS hasworkedinmonthid,t24.Id AS monthmainactivityid,t25.id AS sectorid,sector_last7days_other,t26.id AS isjobsearchingid,t27.id AS hasreceivedprenatalcareid,'CRF 9' AS crfversion,'USR PHASE 1 Data' as phase
 FROM HMCRF9PHASE1HOUSEHOLDS t1
inner JOIN households h on h.RefId=t1.parent_key
INNER JOIN  SystemCodeDetails t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.sex))
INNER JOIN  SystemCodeDetailView t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.relationship_to_HOH)) and t4.ParentCode='Relationship'
left join HouseholdMembers vm1 on h.Id = vm1.HouseholdId AND vm1.RefId = t1.roster_key
LEFT JOIN  SystemCodeDetails t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.Mother_Resides_In_HH)) and t6.SystemCodeId=3 --Boolean Answers
LEFT JOIN  SystemCodeDetails t8  ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.Father_Resides_In_HH)) and t8.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t9  ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.Marital_Status))
LEFT JOIN  SystemCodeDetails t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.Lactating_pregnant)) and t10.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.Can_Read)) and t11.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.Can_Write)) and t12.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t13 ON TRIM(LOWER(t13.description))=TRIM(LOWER(t1.Schooling_Currently)) and t13.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t14 ON TRIM(LOWER(t14.description))=TRIM(LOWER(t1.Level_Of_Schooling))  
LEFT JOIN  SystemCodeDetails t15 ON TRIM(LOWER(t15.description))=TRIM(LOWER(t1.Schooled_Before)) and t15.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.Highest_Education))
LEFT JOIN  SystemCodeDetails t17 ON TRIM(LOWER(t17.description))=TRIM(LOWER(t1.Malnutrition)) and t17.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.Treatment))  and t18.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.Vaccination)) and t19.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.Disability)) and t20.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.Chronic_Illness)) and t21.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.Health_Insurance)) and t22.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.Worked_Last_7days)) and t23.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t24 ON TRIM(LOWER(t24.description))=TRIM(LOWER(t1.Main_Activity_Last7days))
LEFT JOIN  SystemCodeDetailView t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.Sector_Last7days)) and t25.ParentCode='Sector'
LEFT JOIN  SystemCodeDetails t26 ON TRIM(LOWER(t26.description))=TRIM(LOWER(t1.Willing_To_Work_Last7_Days)) and t26.SystemCodeId=3
LEFT JOIN  SystemCodeDetails t27 ON TRIM(LOWER(t27.description))=TRIM(LOWER(t1.Pre_Natal_Care)) and t27.SystemCodeId=3
LEFT JOIN  SystemCodeDetailView v1 ON TRIM(LOWER(v1.description))=TRIM(LOWER(t1.Other_Id_Type)) and v1.ParentCode='IDType'
LEFT JOIN  SystemCodeDetails v2 ON TRIM(LOWER(v2.description))=TRIM(LOWER(t1.Know_Exact_Age)) and v2.SystemCodeId=3
LEFT JOIN  SystemCodeDetails v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.Birth_Month)) 
LEFT JOIN  SystemCodeDetails v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.Lactating_pregnant)) and v4.SystemCodeId=3  
where vm1.Id IS  NULL  


UPDATE T2 SET T2.IsPregnantLactatingId=
CASE WHEN T1.Lactating_pregnant ='No' THEN 6
WHEN T1.Lactating_pregnant ='Yes' THEN 5 END 
from HMCRF9PHASE1HOUSEHOLDS  T1
INNER JOIN Households T3 ON T1.parent_key = t3.refid
INNER JOIN  HouseholdMembers T2 ON T1.roster_key  = T2.RefId
WHERE T3.Id = t2.HouseholdId and t2.RefId = t1.roster_key and  T2.IsPregnantLactatingId IS NULL and t1.Lactating_pregnant IS NOT NULL






select count(distinct T1.Id) TotaHouseholds from Households T1
INNER JOIN HMCRF9PHASE1HOUSEHOLDS T2 ON T1.RefId = T2.parent_key


select count(distinct T1.Id) TotaMembers from HouseholdMembers T1
INNER JOIN HMCRF9PHASE1HOUSEHOLDS T2 ON T1.RefId = T2.roster_key


SELECT COUNT(T2.Id) Totals,t4.Description AS IsPregnantLactating from HMCRF9PHASE1HOUSEHOLDS  T1
INNER JOIN Households T3 ON T1.parent_key = t3.refid
INNER JOIN  HouseholdMembers T2 ON T1.roster_key  = T2.RefId
inner join SystemCodeDetailView  t4 on t2.IsPregnantLactatingId =t4.Id
WHERE T3.Id = t2.HouseholdId and t2.RefId = t1.roster_key and  T2.IsPregnantLactatingId IS NOT NULL
GROUP BY t4.Description



select count(1) AS Totals,t2.Description AS IsPregnantLactating from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsPregnantLactatingId =t2.Id
where  t4.DistrictId =5
group by t2.Description




--242,263 Updated IsPregnantLactatingId Field (Phase 1)
--1,690 Members with Other Other Relative (Phase 1)
--1788-1739 - 49 (11)
--1,788 -MEMBERS
--161162 HHS
--161173 HH Members

select count(1) AS Totals,t2.Description AS IsPregant from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsPregnantId =t2.Id
where  t4.DistrictId =125
group by t2.Description


select count(1) AS Totals,t2.Description AS IsLactating from HouseholdMembers t1
inner join Households  t3 on t1.HouseholdId = t3.Id
inner join GEOVIEW t4 on t3.DistrictId = t4.DistrictId
inner join SystemCodeDetailView  t2 on t1.IsLactatingId =t2.Id
where  t4.DistrictId =125
group by t2.Description


select T2.* from HMCRF121BATCH1GARASBALAY T1
INNER JOIN HouseholdMembers T2 ON T1.roster_key  = T2.RefId
LEFT JOIN SystemCodeDetailView T3 ON T2.IsPregnantId = T3.Id
WHERE T3.Id IS NULL and t1.pregnant is not null







