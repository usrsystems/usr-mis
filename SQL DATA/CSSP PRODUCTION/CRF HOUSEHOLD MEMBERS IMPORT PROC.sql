USE [USRMISV4]
GO

/****** Object:  StoredProcedure [dbo].[AddEditImportCRFHouseholdMembers]    Script Date: 24/07/2025 09:54:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




ALTER      PROC [dbo].[AddEditImportCRFHouseholdMembers]
    @FileTypeId INT,
    @CRFVersion VARCHAR(100),
    @Phase VARCHAR(100),
    @UserId VARCHAR(100) ,
    @CRFHouseholdMemberJson NVARCHAR(MAX),
    @EffectiveDate DATETIME NULL
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SystemCode VARCHAR(100)
    DECLARE @SystemCodeDetail VARCHAR(100)
    DECLARE @StatusId INT
    DECLARE @ScopeId INT

    SET @SystemCode ='FeedbackUpdatesStatus';
    SET @SystemCodeDetail ='Pending'
    SELECT @StatusId =  T1.Id
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail

    IF NOT  EXISTS(SELECT 1
    FROM AspNetUsers
    WHERE  Id = @UserId) 
	SET @ErrorMsg='Invalid User, Please ensure that the User account Provided has been registered in the USR system'

    IF (ISNULL(@CRFHouseholdMemberJson,'')='')
	 SET @ErrorMsg='Invalid CRF Household Members, Please ensure that the CRF Household Members Provided is not empty'

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    BEGIN TRAN


    IF NOT EXISTS(SELECT 1
    FROM ScopeDataImports
    WHERE FileTypeId = @FileTypeId)
    BEGIN
        INSERT INTO ScopeDataImports
            (FileTypeId,StatusId,CreatedById,CreatedOn,CRFVersion,Phase)
        SELECT @FileTypeId, @StatusId, @UserId, GetDate(), @CRFVersion, @Phase

        SELECT @ScopeId = SCOPE_IDENTITY()
    END
    ELSE
    BEGIN
        UPDATE T1 SET
        T1.FileTypeId =@FileTypeId,
        T1.ModifiedById=@UserId,
        T1.ModifiedOn=GETDATE(),
        T1.StatusId=@StatusId,
        T1.CRFVersion=@CRFVersion,
        T1.Records=0, 
        T1.WithExceptions=0,
        T1.Phase =@Phase
        FROM ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId

        SELECT @ScopeId = T1.Id from ScopeDataImports T1 WHERE T1.FileTypeId =@FileTypeId
    END

    SET @SystemCode ='Import Type';
    SET @SystemCodeDetail ='Household Members'
    IF EXISTS(SELECT 1
    from SystemCodeDetailView T1
    WHERE T1.ParentCode =@SystemCode AND T1.Code=@SystemCodeDetail AND T1.Id=@FileTypeId)
    BEGIN

        DELETE T1 FROM DataValidationExceptions T1
        INNER JOIN CrfHouseholdMembers T2 ON T1.CrfHouseholdMemberId = T2.Id
        WHERE T2.ImportId =@ScopeId

        DELETE FROM CrfHouseholdMembers  WHERE ImportId = @ScopeId
    END


    INSERT INTO  CrfHouseholdMembers
        (
        ImportId,
        NationalIdNo,
        HoHMother3rdName,
        SecondMemberName,
        ThirdMemberName,
        HoHMother4thName,
        OtherIdTypeNumber,
        OtherIdTypeOther,
        PreNatalCare,
        ParentKey,
        AgeYears,
        AgricultureTypes,
        BirthMonth,
        CanRead,
        Sex,
        MainActivityLast7Days,
        HoHMother1stName,
        FatherResidesInHH,
        DateOfBirth,
        AgeInMonthsLessThan1Yr,
        RelationshipToHoHOther,
        RosterKey,
        OtherIdType,
        SerialNumberMother,
        HoHMother2ndName,
        SerialNumberFather,
        MotherResidesInHH,
        Lactating,Pregnant,
        FourthMemberName,
        HealthInsurance,
        SchoolingCurrently,
        MaritalStatus,
        SchooledBefore,
        LevelOfSchooling ,
        Malnutrition,
        Treatment,
        Vaccination,
        RelationshipToHoH,
        Disability,
        HighestEducation,
        KnowExactAge,
        WorkedLast7Days,
        MemberSerialNo,
        SectorLast7Days,
        SectorLast7DaysOther,
        FirstMemberName,
        WillingToWorkLast7Days,
        CanWrite,
        ChronicIllness
        )
    SELECT
        @ScopeId,
        T1.NationalIdNo,
        T1.HoHMother3rdName,
        T1.SecondMemberName,
        T1.ThirdMemberName,
        T1.HoHMother4thName,
        T1.OtherIdTypeNumber,
        T1.OtherIdTypeOther,
        T1.PreNatalCare,
        T1.ParentKey,
        TRY_CAST(t1.AgeYears AS DECIMAL(10,2)) AS AgeYears,
        T1.AgricultureTypes,
        T1.BirthMonth,
        T1.CanRead,
        T1.Sex,
        T1.MainActivityLast7Days,
        T1.HoHMother1stName,
        T1.FatherResidesInHH,
        T1.DateOfBirth,
        T1.AgeInMonthsLessThan1Yr,
        T1.RelationshipToHoHOther,
        T1.RosterKey,
        T1.OtherIdType,
        T1.SerialNumberMother,
        T1.HoHMother2ndName,
        T1.SerialNumberFather,
        T1.MotherResidesInHH,
        T1.Lactating,
        T1.Pregnant,
        T1.FourthMemberName,
        T1.HealthInsurance,
        T1.SchoolingCurrently,
        T1.MaritalStatus,
        T1.SchooledBefore,
        T1.LevelOfSchooling,
        T1.Malnutrition,
        T1.Treatment,
        T1.Vaccination,
        T1.RelationshipToHoH,
        T1.Disability,
        T1.HighestEducation,
        T1.KnowExactAge,
        T1.WorkedLast7Days,
        T1.MemberSerialNo,
        T1.SectorLast7Days,
        T1.SectorLast7DaysOther,
        T1.FirstMemberName,
        T1.WillingToWorkLast7Days,
        T1.CanWrite,
        T1.ChronicIllness

    FROM
        (
    SELECT *
        FROM OPENJSON(@CRFHouseholdMemberJson) 
    WITH (
NationalIdNo VARCHAR(100) '$.NationalIdNo',
HoHMother3rdName VARCHAR(100) '$.HoHMother3rdName',
SecondMemberName VARCHAR(100) '$.SecondMemberName',
ThirdMemberName VARCHAR(100) '$.ThirdMemberName',
HoHMother4thName VARCHAR(100) '$.HoHMother4thName',
OtherIdTypeNumber VARCHAR(100) '$.OtherIdTypeNumber',
OtherIdTypeOther VARCHAR(100) '$.OtherIdTypeOther',
PreNatalCare VARCHAR(100) '$.PreNatalCare',
ParentKey VARCHAR(100) '$.ParentKey',
AgeYears VARCHAR(100) '$.AgeYears',
AgricultureTypes VARCHAR(100) '$.AgricultureTypes',
BirthMonth VARCHAR(100) '$.BirthMonth',
CanRead VARCHAR(100) '$.CanRead',
Sex VARCHAR(100) '$.Sex',
MainActivityLast7Days VARCHAR(100) '$.MainActivityLast7Days',
HoHMother1stName VARCHAR(100) '$.HoHMother1stName',
FatherResidesInHH VARCHAR(100) '$.FatherResidesInHH',
DateOfBirth VARCHAR(100) '$.DateOfBirth',
AgeInMonthsLessThan1Yr VARCHAR(100) '$.AgeInMonthsLessThan1Yr',
RelationshipToHoHOther VARCHAR(100) '$.RelationshipToHoHOther',
RosterKey VARCHAR(100) '$.RosterKey',
OtherIdType VARCHAR(100) '$.OtherIdType',
SerialNumberMother VARCHAR(100) '$.SerialNumberMother',
HoHMother2ndName VARCHAR(100) '$.HoHMother2ndName',
SerialNumberFather VARCHAR(100) '$.SerialNumberFather',
MotherResidesInHH VARCHAR(100) '$.MotherResidesInHH',
Lactating VARCHAR(100) '$.Lactating',
Pregnant VARCHAR(100) '$.Pregnant',
FourthMemberName VARCHAR(100) '$.FourthMemberName',
HealthInsurance VARCHAR(100) '$.HealthInsurance',
SchoolingCurrently VARCHAR(100) '$.SchoolingCurrently',
MaritalStatus VARCHAR(100) '$.MaritalStatus',
SchooledBefore VARCHAR(100) '$.SchooledBefore',
LevelOfSchooling VARCHAR(100) '$.LevelOfSchooling',
Malnutrition VARCHAR(100) '$.Malnutrition',
Treatment VARCHAR(100) '$.Treatment',
Vaccination VARCHAR(100) '$.Vaccination',
RelationshipToHoH VARCHAR(100) '$.RelationshipToHoH',
Disability VARCHAR(100) '$.Disability',
HighestEducation VARCHAR(100) '$.HighestEducation',
KnowExactAge VARCHAR(100) '$.KnowExactAge',
WorkedLast7Days VARCHAR(100) '$.WorkedLast7Days',
MemberSerialNo VARCHAR(100) '$.MemberSerialNo',
SectorLast7Days VARCHAR(100) '$.SectorLast7Days',
SectorLast7DaysOther VARCHAR(100) '$.SectorLast7DaysOther',
FirstMemberName VARCHAR(100) '$.FirstMemberName',
WillingToWorkLast7Days VARCHAR(100) '$.WillingToWorkLast7Days',
CanWrite VARCHAR(100) '$.CanWrite',
ChronicIllness VARCHAR(100) '$.ChronicIllness'
)
) T1

    ---Inserting the CRF Household Members Data Validations Exceptions
    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
    SELECT
        82,
        t2.Id,
        t1.NoOfMembersInHH
    FROM
        CrfHouseholds t1
        INNER JOIN
        CrfHouseholdMembers t2
        ON t2.ParentKey = t1.ParentKey
    GROUP BY
    t1.NoOfMembersInHH,
    t2.Id
    HAVING
    t1.NoOfMembersInHH <> COUNT(t2.Id);


    INSERT INTO DataValidationExceptions
        (DataValidationRuleId, CrfHouseholdMemberId)
        SELECT 84, t1.Id
        from CrfHouseholdMembers t1
        where FirstMemberName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 85, t1.Id
        from CrfHouseholdMembers t1
        where SecondMemberName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 87, t1.Id
        from CrfHouseholdMembers t1
        where ThirdMemberName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 88, t1.Id
        from CrfHouseholdMembers t1
        where FourthMemberName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 89, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother1stName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 90, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother2ndName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 91, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother3rdName  is null
    UNION
        SELECT 92, t1.Id
        from CrfHouseholdMembers t1
        where RelationshipToHoH like '%Self%' and HoHMother4thName  is null
        AND t1.ImportId =@ScopeId
    UNION
        SELECT 93, t1.Id
        from CrfHouseholdMembers t1
        where  sex  is null AND t1.ImportId =@ScopeId
    UNION
        SELECT 94, t1.Id
        from CrfHouseholdMembers t1
        where KnowExactAge ='Yes' and LEN(DateOfBirth)=0 AND t1.ImportId =@ScopeId
UNION
SELECT 95,t1.Id  from CrfHouseholdMembers t1  where KnowExactAge ='No'
and (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) is null  or TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) =0)  and AgeInMonthsLessThan1Yr IS null
AND t1.ImportId =@ScopeId
UNION
SELECT 96,t1.id  from CrfHouseholdMembers t1  where  KnowExactAge ='No'  and BirthMonth is null
AND t1.ImportId =@ScopeId
UNION
SELECT 97,t1.Id  from CrfHouseholdMembers t1  where  AgeYears='0.0' and  LEN(AgeInMonthsLessThan1Yr)=0
AND t1.ImportId =@ScopeId
UNION
SELECT 99,t1.Id  from CrfHouseholdMembers t1  where RelationshipToHoH='Other' 
and RelationshipToHoHOther  is null AND t1.ImportId =@ScopeId
UNION
SELECT 101,t1.Id  from CrfHouseholdMembers t1  where MotherResidesInHH='Yes' and SerialNumberMother is null
AND t1.ImportId =@ScopeId
UNION
SELECT 103,t1.Id  from CrfHouseholdMembers t1  where  FatherResidesInHH='Yes' and SerialNumberFather  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 101,t1.Id  from CrfHouseholdMembers t1  where MotherResidesInHH='Yes' and SerialNumberMother is null
AND t1.ImportId =@ScopeId
UNION
SELECT 103,t1.Id  from CrfHouseholdMembers t1  where  FatherResidesInHH='Yes' and SerialNumberFather  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 116,t1.Id  from CrfHouseholdMembers t1  where SchoolingCurrently='No' and SchooledBefore  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 118,t1.id  from CrfHouseholdMembers t1  where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5)  or t1.pregnant='Yes' or t1.lactating ='Yes')
and t1.malnutrition  is null AND t1.ImportId =@ScopeId
UNION
SELECT 119,t1.id  from CrfHouseholdMembers t1  where malnutrition='Yes' and treatment  is null
AND  t1.ImportId =@ScopeId
UNION
SELECT 120,t1.id  from CrfHouseholdMembers t1  where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) or t1.pregnant='Yes')
and t1.vaccination  is null AND t1.ImportId =@ScopeId
UNION
SELECT 133,t1.id  from CrfHouseholdMembers t1  
where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) AND t1.pregnant<>'NO'
and t1.vaccination  is not null AND t1.ImportId =@ScopeId
UNION
SELECT 121,t1.Id  from CrfHouseholdMembers t1  where 
 (t1.pregnant='Yes' or T1.lactating ='Yes')
and t1.PreNatalCare  is null AND t1.ImportId =@ScopeId
UNION
SELECT 134,t1.Id  from CrfHouseholdMembers t1  where 
 (t1.pregnant='No' and T1.lactating='No')
and t1.PreNatalCare  is NOT null AND t1.ImportId =@ScopeId
UNION
SELECT 122,t1.Id  from CrfHouseholdMembers t1  where  disability  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 123,t1.Id  from CrfHouseholdMembers t1  where ChronicIllness  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 124,t1.id  from CrfHouseholdMembers t1  where HealthInsurance  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 129,t1.Id  from CrfHouseholdMembers t1  where SectorLast7Days like '%Other%' and SectorLast7DaysOther  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 130,t1.Id  from CrfHouseholdMembers t1  where SectorLast7Days like '%Agriculture%' and AgricultureTypes  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 131,t1.Id  from CrfHouseholdMembers t1  where WorkedLast7Days ='No' and WillingToWorkLast7Days  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 153,t1.id  from CrfHouseholdMembers t1  where t1.MotherResidesInHH  ='Yes' and t1.SerialNumberMother  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 154,t1.id  from CrfHouseholdMembers t1  where t1.FatherResidesInHH  ='Yes' and t1.SerialNumberFather  is null
AND t1.ImportId =@ScopeId

----CRF Household Members Data Validations Exceptions STEP 2
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 86,t1.Id,OtherIdTypeOther  from CrfHouseholdMembers t1  
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.OtherIdTypeOther))
WHERE t1.ImportId =@ScopeId
UNION
SELECT 98,t1.Id,t1.RelationshipToHoH  from CrfHouseholdMembers t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.[Description])) = TRIM(LOWER(t1.RelationshipToHoH))  where t2.id  is null
AND t1.ImportId =@ScopeId
UNION
SELECT 100,t1.Id,MotherResidesInHH  from CrfHouseholdMembers t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.MotherResidesInHH))  
where t2.id  is null or MotherResidesInHH  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 102,t1.Id,FatherResidesInHH  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))  
where t2.Id  is null or FatherResidesInHH  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 102,t1.Id,FatherResidesInHH  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.FatherResidesInHH))  
where t2.Id  is null or FatherResidesInHH  is null AND  t1.ImportId =@ScopeId 

UNION
SELECT 104,t1.Id,t1.MaritalStatus  from CrfHouseholdMembers t1  
 where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=12) and  t1.MaritalStatus  is null
 AND  t1.ImportId =@ScopeId
UNION
SELECT 182,t1.Id,t1.MaritalStatus  from CrfHouseholdMembers t1  
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MaritalStatus)) 
where (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=12) and t1.MaritalStatus is not null 
and t2.id  is null AND  t1.ImportId =@ScopeId
UNION
SELECT 105,t1.Id,t1.AgeYears   from CrfHouseholdMembers t1  where sex ='Female' 
and (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) between 12 and 49)
and pregnant  is null AND  t1.ImportId =@ScopeId 

UNION
SELECT 106,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
(TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 12 and 49)  
and pregnant is not null AND  t1.ImportId =@ScopeId 
UNION
SELECT 107,t1.id,t1.AgeYears   from CrfHouseholdMembers t1  where sex ='Female' 
and ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) between 12 and 49) 
and lactating  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 108,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 12 and 49) 
and lactating is not null AND  t1.ImportId =@ScopeId 
UNION
SELECT 109,t1.Id,t1.AgeYears   from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=5) 
and t1.CanRead  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 110,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
(TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) 
and LEN(t1.CanRead)>1 AND  t1.ImportId =@ScopeId 
UNION
SELECT 111,t1.Id,t1.AgeYears from CrfHouseholdMembers t1  where 
 ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) >=5)  
and t1.CanWrite  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 112,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <5) 
and LEN(t1.CanWrite)>1 AND  t1.ImportId =@ScopeId 
UNION
SELECT 113,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=3) 
and t1.SchoolingCurrently  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 114,t1.id,AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <3)
and t1.SchoolingCurrently is not null AND  t1.ImportId =@ScopeId 
UNION
SELECT 115,t1.id,LevelOfSchooling  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.DESCRIPTION)) = TRIM(LOWER(t1.LevelOfSchooling))  
where t1.SchoolingCurrently='Yes' and t2.id  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 117,t1.id,HighestEducation  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.HighestEducation))   
where SchooledBefore ='Yes' and t2.id  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 125,t1.Id,AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) >=10)  
and t1.WorkedLast7Days  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 126,t1.id,t1.AgeYears  from CrfHouseholdMembers t1  where 
 (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <10) 
and t1.WorkedLast7Days  is not null AND  t1.ImportId =@ScopeId 
UNION
SELECT 127,t1.id,MainActivityLast7Days  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.MainActivityLast7Days))   
where WorkedLast7Days ='Yes' and t2.id  is null AND  t1.ImportId =@ScopeId;


WITH x AS (
    SELECT 
        t1.id,
        value AS AgricultureType
    FROM 
        CrfHouseholdMembers t1
    CROSS APPLY 
        STRING_SPLIT(t1.AgricultureTypes, ';')
)
INSERT INTO DataValidationExceptions (DataValidationRuleId, CrfHouseholdMemberId, ExceptionValue)
SELECT 
    158,
    x.id,
    x.AgricultureType
FROM 
    x
LEFT JOIN 
    SystemCodeDetailView t2 
    ON t2.ParentCode = 'AgricultureActivities' 
    AND trim(t2.description) = trim(x.AgricultureType)
WHERE 
     LTRIM(RTRIM(x.AgricultureType)) IS NOT NULL 
    AND t2.id IS NULL

UNION
SELECT 128,t1.id,SectorLast7Days  from CrfHouseholdMembers t1 
left join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.SectorLast7Days))   
where WorkedLast7Days ='Yes' and t2.id  is null AND  t1.ImportId =@ScopeId 
UNION
SELECT 147,t1.Id,RelationshipToHoH  from CrfHouseholdMembers t1 
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))   
where MemberSerialNo  ='1' and t2.[Description] not like '%Self%' AND  t1.ImportId =@ScopeId 
UNION
SELECT 149,t1.Id,
COALESCE(t1.HoHMother1stName,'') +' '+ COALESCE(t1.HoHMother2ndName,'') +' '+ COALESCE(t1.HoHMother3rdName,'') +' '+ COALESCE(t1.HoHMother4thName,'')  
from CrfHouseholdMembers t1 
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))   
where t2.[Description] not like '%Self%' and (HoHMother1stName is not null or HoHMother2ndName is not null 
or HoHMother3rdName is not null or HoHMother4thName is not null) AND  t1.ImportId =@ScopeId
UNION
SELECT 150,t1.Id,RelationshipToHoH  from CrfHouseholdMembers t1 
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoH))   
inner join CrfHouseholds t3 on t3.ParentKey  =t1.ParentKey and t3.SerialNoInIndividualsSheet=t1.MemberSerialNo
where t3.IsHHHead  ='No' and t2.description like 'Self%' AND  t1.ImportId =@ScopeId 
UNION
SELECT 151,T1.Id,t1.AgeYears from CrfHouseholdMembers t1 
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.Description)) = TRIM(LOWER(t1.RelationshipToHoH))   
where  t2.Description like '%Self%' and  (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) <16) 
AND  t1.ImportId =@ScopeId 
UNION
SELECT 152,t1.Id,'Father but Age: || '+t1.AgeYears +' ' + ' Marital Status: ||'+ COALESCE(t1.MaritalStatus,'')
from CrfHouseholdMembers t1 
inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo  =t2.SerialNumberFather
where  (TRY_CONVERT(int,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))<12) OR t1.MaritalStatus is null
AND  t1.ImportId =@ScopeId 

UNION
SELECT 159,t1.Id,'Mother but Age: ||'+ t1.AgeYears + ' '+ ' Marital Status: ||' +COALESCE(t1.MaritalStatus,'')
from CrfHouseholdMembers t1 
inner join CrfHouseholdMembers t2 on t2.ParentKey =t1.ParentKey and t1.MemberSerialNo=t2.SerialNumberMother
where  (TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))<12) or t1.MaritalStatus is null
AND  t1.ImportId =@ScopeId

UNION
SELECT 155,t1.id,t1.MemberSerialNo  from CrfHouseholdMembers t1  where  t1.MotherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberMother AND  t1.ImportId =@ScopeId 
UNION
SELECT 156,t1.id,SerialNumberFather  from CrfHouseholdMembers t1  where  t1.FatherResidesInHH  ='Yes' AND t1.MemberSerialNo = t1.SerialNumberFather AND  t1.ImportId =@ScopeId 
UNION
SELECT 160,t1.id,SerialNumberMother  from CrfHouseholdMembers t1  where  t1.MotherResidesInHH  <>'Yes' AND t1.SerialNumberMother is not null AND  t1.ImportId =@ScopeId 
UNION
SELECT 161,t1.id,SerialNumberFather  from CrfHouseholdMembers t1  where  t1.FatherResidesInHH  <>'Yes' AND t1.SerialNumberFather is not null 
AND  t1.ImportId =@ScopeId 
UNION
SELECT 162,p.id,c.sex
from CrfHouseholdMembers p 
INNER JOIN CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberFather
where  TRIM(LOWER(p.sex)) ='female' AND  c.ImportId =@ScopeId 
UNION
SELECT 163,p.Id,c.sex
from CrfHouseholdMembers p 
inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  =c.SerialNumberMother
where  TRIM(LOWER(p.sex)) ='male' AND  c.ImportId =@ScopeId 







/*	Child is older or equal to than the Mother */
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 164,p.Id,'Child Age: ||'+ c.AgeYears +' '+ ' Mother Age:||'+ p.AgeYears
from CrfHouseholdMembers p 
inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
where TRY_CAST(c.AgeYears AS DECIMAL(10,2)) >= TRY_CAST(p.AgeYears AS DECIMAL(10,2))
AND  c.ImportId =@ScopeId 
 order by c.AgeYears


/*	Child is older or equal to than the Father */
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 165,p.Id,'Child Age: || '+ c.AgeYears +' '+ ' Father Age: ||' +p.AgeYears
from CrfHouseholdMembers p 
inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
where  (TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2)))) >= TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2))) 
AND  c.ImportId =@ScopeId 
order by c.AgeYears 


/* Member assigned as Mother but the age gap between her and the child is less than 12 years */
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 166,p.Id, ' Mother Age: ||' + p.AgeYears +' '+ ' Child Age: ||' + c.AgeYears
from CrfHouseholdMembers p 
inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberMother
where  c.AgeYears <= p.AgeYears 
and (TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2))))  - (TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2)))) <= 12
AND  c.ImportId =@ScopeId 

/* Member assigned as Father but the age gap between her and the child is less than 12 years */
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 167,p.Id, ' Father Age :|| '+ p.AgeYears  +' '+' Child Age: ||' + c.AgeYears
from CrfHouseholdMembers p 
inner join CrfHouseholdMembers c on c.ParentKey =p.ParentKey and p.MemberSerialNo  = c.SerialNumberFather
where  TRY_CAST(c.AgeYears AS DECIMAL(10,2))  <= TRY_CAST(p.AgeYears AS DECIMAL(10,2)) 
and TRY_CONVERT(INT,TRY_CAST(p.AgeYears AS DECIMAL(10,2))) - TRY_CONVERT(INT,TRY_CAST(c.AgeYears AS DECIMAL(10,2))) <= 12
AND  c.ImportId =@ScopeId 

/*Added on 6th June*/
--Know Exact Age not specified
INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
SELECT 168,t1.Id  from CrfHouseholdMembers t1  where KnowExactAge is null AND  t1.ImportId =@ScopeId 

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 169,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 1 and AgeInMonthsLessThan1Yr is null
AND  t1.ImportId =@ScopeId 

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 170,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%pre%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) not between 3 and 7
AND  t1.ImportId =@ScopeId 

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 171,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%lower%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 5
AND  t1.ImportId =@ScopeId 

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 172,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%upper%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 10
AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 173,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%class 9%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))) < 13
AND  t1.ImportId =@ScopeId 

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 174,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%post secondary technical education%' and TRY_CAST(t1.AgeYears AS DECIMAL(10,2)) < 16
AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 175,t1.id,TRY_CAST(t1.AgeYears AS DECIMAL(10,2))  from CrfHouseholdMembers t1  
where LevelOfSchooling like '%other post secondary%' and TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))  < 16
AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId)
SELECT 178,t1.id  from CrfHouseholdMembers t1  
inner join SystemCodeDetails  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.RelationshipToHoHOther)) 
where  t2.id is not null AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 179, t1.id,t1.SerialNumberMother
FROM CrfHouseholdMembers t1
LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberMother = t2.MemberSerialNo
WHERE t1.MotherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 180, t1.id,t1.SerialNumberFather
FROM CrfHouseholdMembers t1
LEFT JOIN CrfHouseholdMembers t2 ON t1.ParentKey = t2.ParentKey AND t1.SerialNumberFather = t2.MemberSerialNo
WHERE t1.FatherResidesInHH = 'Yes' AND t2.MemberSerialNo IS NULL AND  t1.ImportId =@ScopeId

INSERT INTO DataValidationExceptions(DataValidationRuleId, CrfHouseholdMemberId,ExceptionValue)
SELECT 181,t1.id,t1.MaritalStatus  from CrfHouseholdMembers t1  
where MaritalStatus is not null  and ((TRY_CONVERT(INT,TRY_CAST(t1.AgeYears AS DECIMAL(10,2)))) < 12)
AND  t1.ImportId =@ScopeId


    UPDATE ScopeDataImports  SET WithExceptions=(select COUNT(t1.id)
    from DataValidationExceptions t1
   INNER JOIN DataValidationRules t2 on t2.Id=t1.DataValidationRuleId
    INNER JOIN CrfHouseholdMembers t3 on t3.Id=t1.CrfHouseholdMemberId
   WHERE  T2.TypeId=1 AND T3.ImportId =@ScopeId)  
   where Id=@ScopeId

    UPDATE ScopeDataImports  SET Records=(select COUNT(DISTINCT Id)
    from CrfHouseholdMembers
    WHERE ImportId=@ScopeId)  WHERE Id=@ScopeId

    IF @@ERROR>0
		BEGIN
        ROLLBACK TRAN
    END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT @ScopeId  as ScopeId
    END
END
GO


