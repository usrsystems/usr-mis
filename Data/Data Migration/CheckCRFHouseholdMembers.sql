CREATE OR ALTER PROC CheckCRFHouseholdMembers
@UserId VARCHAR(250),
@Id INT

AS 
BEGIN


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 82,t1.id from CrfHouseholds t1
INNER JOIN  CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey 
group by t1.id
HAVING  NoOfMembersInHH <> count(t2.id);
--INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
--select 83,t1.id  from CrfHouseholdMembers t1  where  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 84,t1.id  from CrfHouseholdMembers t1  where FirstMemberName  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 85,t1.id  from CrfHouseholdMembers t1  where SecondMemberName  is null;

--INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
--select 86,t1.id  from CrfHouseholdMembers t1  where third_member_name  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 87,t1.id  from CrfHouseholdMembers t1  where ThirdMemberName  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 88,t1.id  from CrfHouseholdMembers t1  where FourthMemberName  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 89,t1.id  from CrfHouseholdMembers t1  where RelationshipToHoH like '%Self%'  and HoHMother1stName  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 90,t1.id  from CrfHouseholdMembers t1  where RelationshipToHoH like '%Self%'  and HoHMother2ndName  is null;

/*
/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 91,t1.id  from CrfHouseholdMembers t1  where RelationshipToHoHOther like '%Self%'  and HoHMother3rdName  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 92,t1.id  from CrfHouseholdMembers t1  where RelationshipToHoH like '%Self%'  and HoHMother4thName  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 93,t1.id  from CrfHouseholdMembers t1  where  Sex  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 86,t1.id  from CrfHouseholdMembers t1  where  KnowExactAge  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 94,t1.id  from CrfHouseholdMembers t1  where KnowExactAge ='Yes' and  length(t1.DateOfBirth)=0;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 95,t1.id  from CrfHouseholdMembers t1  where KnowExactAge ='No' and AgeYears is null  and AgeInMonthsLessThan1Yr IS null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 96,t1.id  from CrfHouseholdMembers t1  where  KnowExactAge ='No'  and BirthMonth is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 97,t1.id  from CrfHouseholdMembers t1  where  AgeYears='0.0' and  length(t1.AgeInMonthsLessThan1Yr)=0;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 98,t1.id,t1.RelationshipToHoH  from CrfHouseholdMembers t1  
LEFT JOIN SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))  where t2.id  is null;


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 99,t1.id  from CrfHouseholdMembers t1  where RelationshipToHoH='Other' and RelationshipToHoH  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 100,t1.id  from CrfHouseholdMembers t1  where MotherResidesInHH  is null;




/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 101,t1.id  from CrfHouseholdMembers t1  where MotherResidesInHH='Yes' and SerialNumberMother is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 102,t1.id  from CrfHouseholdMembers t1  where FatherResidesInHH  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 103,t1.id  from CrfHouseholdMembers t1  where  FatherResidesInHH='Yes' and SerialNumberFather  is null;



INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 104,t1.id,t1.marital_status  from CrfHouseholdMembers t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MaritalStatus))  where t2.id  is null
and (( age_years::decimal>=12) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY')))>=12);

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 105,t1.id  from CrfHouseholdMembers t1  where sex ='Female' 
and (( age_years::decimal between 12 and 49) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) between 12 and 49 )
and pregnant  is null;


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 106,t1.id  from CrfHouseholdMembers t1  where 
(( age_years::decimal not between 12 and 49) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) not between 12 and 49 )
and pregnant is not null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 107,t1.id  from CrfHouseholdMembers t1  where sex ='Female' 
and (( age_years::decimal between 12 and 49) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) between 12 and 49 )
and lactating  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 108,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal not between 12 and 49) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) not between 12 and 49 )
and lactating is not null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 109,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal>=5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) >=5 )
and can_read  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 110,t1.id  from CrfHouseholdMembers t1  where 
(( age_years::decimal<5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) <5 )
and can_read is not null;


/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 111,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal>=5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) >=5 )
and can_write  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 112,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal<5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) <5 )
and can_write is not null;



INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 113,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal>=3) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) >=3 )
and t1.schooling_currently  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 114,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal<3) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) <3 )
and schooling_currently is not null;


update CrfHouseholdMembers set  LevelOfSchooling=REPLACE(LevelOfSchooling, 'to', '-') where LevelOfSchooling like '%to%';

update CrfHouseholdMembers set  HighestEducation= REPLACE(HighestEducation, 'to', '-') where HighestEducation like '%to%';

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 115,t1.id,LevelOfSchooling  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.LevelOfSchooling))  
where SchoolingCurrently='Yes' and t2.id  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 116,t1.id  from CrfHouseholdMembers t1  where SchoolingCurrently='No' and SchooledBefore  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 117,t1.id,HighestEducation  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HighestEducation))   
where SchooledBefore ='Yes' and t2.id  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 118,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal<5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY')))<5 or t1.pregnant='Yes' or t1.lactating ='Yes')
and t1.malnutrition  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 119,t1.id  from CrfHouseholdMembers t1  where malnutrition='Yes' and treatment  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 120,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal<5) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY')))<5 or t1.pregnant='Yes')
and t1.vaccination  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 133,t1.id  from CrfHouseholdMembers t1  
where ((age_years::decimal<5 or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY')))<5) AND t1.pregnant<>'NO')
and t1.vaccination  is not null;



/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 121,t1.id  from CrfHouseholdMembers t1  where 
 (t1.pregnant='Yes' or T1.lactating ='Yes')
and t1.PreNatalCare  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 134,t1.id  from CrfHouseholdMembers t1  where 
 (t1.pregnant='No' and T1.lactating='No')
and t1.PreNatalCare  is NOT null;


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 122,t1.id  from CrfHouseholdMembers t1  where  disability  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 123,t1.id  from CrfHouseholdMembers t1  where Chronicillness  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 124,t1.id  from CrfHouseholdMembers t1  where HealthInsurance  is null;
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 125,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal>=10) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) >=10 )
and t1.worked_last_7days  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 126,t1.id  from CrfHouseholdMembers t1  where 
 (( age_years::decimal<10) or EXTRACT(YEAR FROM age(GETDATE(),  TO_DATE(date_of_birth, 'DD/MM/YYYY'))) <10 )
and t1.worked_last_7days  is not null;



INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 127,t1.id,t1.MainActivityLast7Days  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainActivityLast7Days))   
where WorkedLast7Days ='Yes' and t2.id  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
select 128,t1.id,SectorLast7Days  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.SectorLast7Days))   
where WorkedLast7Days ='Yes' and t2.id  is null;


INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 129,t1.id  from CrfHouseholdMembers t1  where SectorLast7Days like '%Other%' and SectorLast7DaysOther  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 130,t1.id  from CrfHouseholdMembers t1  where SectorLast7Days like '%Agriculture%' and AgricultureTypes  is null;

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
select 131,t1.id  from CrfHouseholdMembers t1  where WorkedLast7Days ='No' and WillingToWorkLast7Days  is null;


update ScopeDataImports  set WithExceptions=(select COUNT(DISTINCT CrfHouseholdMemberId)
from DataValidationExceptions t1 inner join DataValidationRules t2 on t2.id=t1.DataValidationRuleId where t2.TypeId=2) where id=@Id;

update ScopeDataImports  set records=(select COUNT(*) from CrfHouseholdMembers)  where id=@Id;

 RETURN 1;
 */
END
