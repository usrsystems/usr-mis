SELECT DISTINCT T2.MemberUniqueId
FROM HouseholdMembers T1
INNER JOIN Households T2  ON T1.HouseholdId = T2.Id
WHERE T2.RegistrationPeriodId in( 3,2)
GROUP BY T2.MemberUniqueId, T1.SerialNumber
HAVING COUNT(T1.Id) > 1
ORDER BY T2.Id;




SELECT DISTINCT T3.Srn, 
       T3.FirstName,
       T3.LastName,
       T3.DateOfBirth
FROM (
    SELECT T2.Srn, T3.Id, T3.FirstName, T3.LastName, T3.DateOfBirth, T3.SerialNumber
    FROM Households T2
    INNER JOIN HouseholdMembers T3 
        ON T2.Id = T3.HouseholdId
    WHERE T2.RegistrationPeriodId IN (2,3)
      AND YEAR(T3.DateOfBirth) = 2010
) AS T3
INNER JOIN (
    SELECT T2.Srn
    FROM HouseholdMembers T1
    INNER JOIN Households T2  
        ON T1.HouseholdId = T2.Id
    WHERE T2.RegistrationPeriodId IN (2,3)
    GROUP BY T2.Srn, T1.SerialNumber
    HAVING COUNT(T1.Id) > 1
) AS T4 
    ON T3.Srn = T4.Srn;





    SELECT DISTINCT T2.Srn, T3.FirstName, T3.LastName, T3.DateOfBirth,AgeInMonths
    FROM Households T2
    INNER JOIN HouseholdMembers T3 
        ON T2.Id = T3.HouseholdId
    WHERE T2.RegistrationPeriodId IN (2,3)
      AND YEAR(T3.DateOfBirth) = 2010






    
Select * from Households where  Srn ='S020102384078'


SELECT * FROM (
SELECT T2.Srn, T3.*
FROM Households T2
INNER JOIN HouseholdMembers T3 
    ON T2.Id = T3.HouseholdId
WHERE T2.RegistrationPeriodId IN (2,3)
  AND YEAR(T3.DateOfBirth) = 2010
  )T3
  LEFT JOIN (SELECT DISTINCT T2.Srn
FROM HouseholdMembers T1
INNER JOIN Households T2  ON T1.HouseholdId = T2.Id
WHERE T2.RegistrationPeriodId in( 3,2)
GROUP BY T2.Srn, T1.SerialNumber
HAVING COUNT(T1.Id) > 1
ORDER BY T2.Srn) T4 ON T3.Srn = T4.Srn
WHERE T4.Srn IS NOT NULL




GROUP BY T2.PhoneNumber
HAVING COUNT(T2.PhoneNumber) > 1
ORDER BY T2.PhoneNumber;





select * from Households where PhoneNumber ='252614236067' order by Id desc
select * from HouseholdMembers where HouseholdId 
select  * from RegistrationPeriods order by Id desc




  SELECT T1.RegistrationPeriodId,T1.UniqueId,COUNT(T1.Id) AS Totals FROM Households T1
  WHERE T1.RegistrationPeriodId  IN (2,3)
  GROUP BY T1.UniqueId,RegistrationPeriodId
  HAVING COUNT(T1.UniqueId) > 1






  --DUPLICATES
  WITH RankedHouseholds AS (
    SELECT *,
           ROW_NUMBER() OVER (PARTITION BY UniqueId ORDER BY Id DESC) AS rn
    FROM Households
    WHERE RegistrationPeriodId IN (2, 3)
),
DuplicatesOnly AS (
    SELECT *
    FROM RankedHouseholds
    WHERE rn > 1 -- these are the duplicates (not the latest)
)
SELECT UniqueId AS HouseholdId,
       COUNT(*) AS Totals
FROM DuplicatesOnly
GROUP BY UniqueId




WITH RankedHouseholds AS (
    SELECT *,
           ROW_NUMBER() OVER (PARTITION BY UniqueId ORDER BY Id DESC) AS rn
    FROM Households
    WHERE RegistrationPeriodId IN (2, 3)
)
SELECT *
FROM RankedHouseholds
WHERE rn = 1



-- 15  K Mmebers

WITH RankedDuplicates AS (
    SELECT 
        T1.*,
        T2.RegistrationPeriodId,
        ROW_NUMBER() OVER (
            PARTITION BY T1.MemberUniqueId, T1.SerialNumber
            ORDER BY T1.Id DESC
        ) AS rn
    FROM HouseholdMembers T1
    INNER JOIN Households T2   ON T1.HouseholdId = T2.Id
    WHERE T2.RegistrationPeriodId IN (2, 3)
)

SELECT *
FROM RankedDuplicates
WHERE rn = 1
ORDER BY MemberUniqueId;




WITH RankedDuplicates AS (
    SELECT 
        T1.*,
        T2.RegistrationPeriodId,
        ROW_NUMBER() OVER (
            PARTITION BY T1.MemberUniqueId, T1.SerialNumber
            ORDER BY T1.Id DESC
        ) AS rn
    FROM HouseholdMembers T1
    INNER JOIN Households T2  
        ON T1.HouseholdId = T2.Id
    WHERE T2.RegistrationPeriodId IN (2, 3)
)

-- Get only older records (not latest)
SELECT *
FROM RankedDuplicates
WHERE rn > 1
ORDER BY MemberUniqueId, SerialNumber, Id;


--- DELETE DUPLCIATE MEMEBERS
SELECT T1.* from  HouseholdMemberDisabilities T1
INNER JOIN SagalDuplicatedMembers T2 ON T1.MemberId =T2.Id 


-- DELETE MEMBERS DUPLICATED
SELECT T1.* from  HouseholdMembers T1
INNER JOIN SagalDuplicatedMembers T2 ON T1.Id =T2.Id 



--DELETE MOTHERS
DELETE T1  from  HouseholdMembers T1
INNER JOIN SagalDuplicatedMemberMothers T2 ON T1.Id =T2.Id 



--MOTHER DUPLICATES

SELECT  T2.*  from   SagalDuplicatedMemberMothers  T1
INNER JOIN HouseholdMembers T2 ON T1.Id =T2.Id 



SELECT  T2.*  from   SagalDuplicatedMemberMothers  T1
INNER JOIN HouseholdMembers T2 ON T1.Id =T2.Id 
   INNER JOIN Households T3  ON T2.HouseholdId = T3.Id
    WHERE T3.RegistrationPeriodId IN (2, 3)




--DELETE NOT MOTHER
SELECT T2.*
FROM SagalDuplicatedMembers T1
INNER JOIN HouseholdMembers T2 ON T1.Id = T2.Id
INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
WHERE T3.RegistrationPeriodId IN (2, 3)
  AND NOT EXISTS (
      SELECT 1
      FROM HouseholdMembers H
      WHERE H.MotherId = T1.Id
  );





  SELECT T2.*
FROM SagalDuplicatedMembers T1
INNER JOIN HouseholdMembers T2 ON T1.Id = T2.Id
INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
WHERE T3.RegistrationPeriodId IN (2, 3)
  AND NOT EXISTS (
      SELECT 1 FROM HouseholdMembers H1 WHERE H1.MotherId = T1.Id
  )
  AND NOT EXISTS (
      SELECT 1 FROM HouseholdMembers H2 WHERE H2.FatherId = T1.Id
  );

--DELETE CHILDREN NOT MOTHER OR FATHER
  DELETE T2
FROM SagalDuplicatedMembers T1
INNER JOIN HouseholdMembers T2 ON T1.Id = T2.Id
INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
WHERE T3.RegistrationPeriodId IN (2, 3)
  AND NOT EXISTS (
      SELECT 1 FROM HouseholdMembers H1 WHERE H1.MotherId = T1.Id
  )
  AND NOT EXISTS (
      SELECT 1 FROM HouseholdMembers H2 WHERE H2.FatherId = T1.Id
  );

  --delete mother only 
  SELECT  T2.*
FROM SagalDuplicatedMembers T1
INNER JOIN HouseholdMembers T2 ON T1.Id = T2.Id
WHERE NOT EXISTS (
    SELECT 1 FROM HouseholdMembers H
    WHERE H.MotherId = T1.Id
);



FATHERS


DELETE T2
FROM SagalDuplicatedMembers T1
INNER JOIN HouseholdMembers T2 ON T1.Id = T2.Id
INNER JOIN Households T3 ON T2.HouseholdId = T3.Id
WHERE T3.RegistrationPeriodId IN (2, 3)
  AND NOT EXISTS (
      SELECT 1 FROM HouseholdMembers H
      WHERE H.FatherId = T2.Id
  );---




  -- Nullify children whose FatherId is in the duplicated list
SELECT T1.* FROM HouseholdMembers T1
INNER JOIN SagalDuplicatedMembers T2 ON T1.Id = T2.Id
WHERE T1.FatherId IN (SELECT Id FROM SagalDuplicatedMembers);


UPDATE T1
SET T1.FatherId = NULL
FROM HouseholdMembers T1
INNER JOIN SagalDuplicatedMembers T2 ON T1.Id = T2.Id;


UPDATE T1
SET T1.MotherId = NULL
FROM HouseholdMembers T1
INNER JOIN SagalDuplicatedMembers T2 ON T1.Id = T2.Id;


-- Nullify children whose MotherId is in the duplicated list
UPDATE HouseholdMembers
SET MotherId = NULL
WHERE MotherId IN (SELECT Id FROM SagalDuplicatedMembers);


select * from HouseholdMembers where SerialNumber ='S020102922216/1'



-REFERENCED
WITH RankedDuplicates AS (
    SELECT 
        T1.*,
        T2.RegistrationPeriodId,
        ROW_NUMBER() OVER (
            PARTITION BY T1.MemberUniqueId, T1.SerialNumber
            ORDER BY T1.Id DESC
        ) AS rn
    FROM HouseholdMembers T1
    INNER JOIN Households T2  
        ON T1.HouseholdId = T2.Id
    WHERE T2.RegistrationPeriodId IN (2, 3)
),

DuplicatePairs AS (
    -- Pair older (duplicated) records with their latest version
    SELECT 
        older.Id AS OldMemberId,
        latest.Id AS NewMemberId,
        older.MemberUniqueId,
        older.SerialNumber
    FROM RankedDuplicates older
    JOIN RankedDuplicates latest
        ON older.MemberUniqueId = latest.MemberUniqueId
        AND older.SerialNumber = latest.SerialNumber
        AND latest.rn = 1
    WHERE older.rn > 1
),

AffectedReferences AS (
    -- Find members that reference the old IDs as Mother or Father
    SELECT 
        HM.Id AS ReferrerMemberId,
        HM.FirstName AS ReferrerFirstName,
        HM.MotherId,
        HM.FatherId,
        DP.OldMemberId,
        DP.NewMemberId,
        CASE 
            WHEN HM.MotherId = DP.OldMemberId THEN 'MotherId'
            WHEN HM.FatherId = DP.OldMemberId THEN 'FatherId'
        END AS ReferenceType
    FROM HouseholdMembers HM
    JOIN DuplicatePairs DP
        ON HM.MotherId = DP.OldMemberId
        OR HM.FatherId = DP.OldMemberId
)

-- Final output: who references which duplicate and what to replace it with
SELECT
    ReferrerMemberId,
    ReferrerFirstName,
    ReferenceType,
    OldMemberId,
    NewMemberId INTO DuplicatedAffectedReferences
FROM AffectedReferences 
ORDER BY ReferrerMemberId, ReferenceType;




SELECT DISTINCT  T1.Id,T2.OldMemberId,T2.NewMemberId,T3.MemberUniqueId,T1.MemberUniqueId AS OldMemberUniqueId FROM  SagalDuplicatedMembers T1
INNER JOIN DuplicatedAffectedReferences T2 ON T1.Id =T2.OldMemberId
INNER JOIN HouseholdMembers T3 ON T2.NewMemberId = T3.Id





SELECT DISTINCT  T1.Id,T2.OldMemberId,T2.NewMemberId,T3.MemberUniqueId,T1.MemberUniqueId AS OldMemberUniqueId,T2.ReferenceType FROM  SagalDuplicatedMembers T1
INNER JOIN DuplicatedAffectedReferences T2 ON T1.Id =T2.OldMemberId
INNER JOIN HouseholdMembers T3 ON T2.NewMemberId = T3.Id
WHERE T2.ReferenceType ='MotherId'



UPDATE T3 SET T3.MotherId =T2.NewMemberId FROM  SagalDuplicatedMembers T1
INNER JOIN DuplicatedAffectedReferences T2 ON T1.Id =T2.OldMemberId
INNER JOIN HouseholdMembers T3 ON T2.OldMemberId = T3.Id
WHERE T2.ReferenceType ='MotherId' AND T2.OldMemberId = T3.Id




SELECT DISTINCT  T1.Id,T2.OldMemberId,T2.NewMemberId,T3.MemberUniqueId,T1.MemberUniqueId AS OldMemberUniqueId,T2.ReferenceType FROM  SagalDuplicatedMembers T1
INNER JOIN DuplicatedAffectedReferences T2 ON T1.Id =T2.OldMemberId
INNER JOIN HouseholdMembers T3 ON T2.NewMemberId = T3.Id
WHERE T2.ReferenceType ='FatherId' AND T3.FatherSerialNumber IS NOT NULL


UPDATE T3 SET T3.FatherId =T2.NewMemberId  FROM  SagalDuplicatedMembers T1
INNER JOIN DuplicatedAffectedReferences T2 ON T1.Id =T2.OldMemberId
INNER JOIN HouseholdMembers T3 ON T2.OldMemberId = T3.Id
WHERE T2.ReferenceType ='FatherId' AND T2.OldMemberId = T3.Id AND T3.FatherSerialNumber IS NOT NULL



UPDATE HM SET  HM.MotherId =LDM.Id
FROM HouseholdMembers HM
INNER JOIN LatestSagalDuplicatedMembers LDM
    ON HM.MotherSerialNumber = LDM.MemberUniqueId
    WHERE HM.MotherSerialNumber IS NOT NULL




UPDATE HM SET  HM.FatherId =LDM.Id
FROM HouseholdMembers HM
INNER JOIN LatestSagalDuplicatedMembers LDM
    ON HM.FatherSerialNumber = LDM.MemberUniqueId
    WHERE HM.FatherSerialNumber IS NOT NULL




    SELECT * FROM SagalDuplicatedHouseholds 



--ASSETS
    DELETE T1 FROM  HouseholdAssets T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id


DELETE T1 FROM  HouseholdServices T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id



DELETE T1 FROM  HouseholdIncomes T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id




DELETE T1 FROM  HouseholdCharacteristics T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id




DELETE T0 FROM  HouseholdMemberDisabilities T0
INNER JOIN  HouseholdMembers T1 ON T0.MemberId = T1.Id
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id


DELETE T1 FROM  HouseholdMembers T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id



DELETE T1 FROM  HWSScores T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.HouseholdId =T2.Id




DELETE T1 FROM  Households T1
INNER JOIN SagalDuplicatedHouseholds T2 ON T1.Id =T2.Id




SELECT distinct T1.* FROM (SELECT T2.Srn, T3.Id,t3.HouseholdId, T3.FirstName, T3.LastName, T3.DateOfBirth, T3.SerialNumber
    FROM Households T2
    INNER JOIN HouseholdMembers T3 
        ON T2.Id = T3.HouseholdId
    WHERE T2.RegistrationPeriodId IN (2,3)
      AND YEAR(T3.DateOfBirth) = 2010
      )T1 LEFT JOIN HouseholdMembers T3 ON T1.HouseholdId = T3.HouseholdId
      where T3.IsPregnantId =5 AND T3.Id IS NOT NULL

      SELECT  t2.Srn,COUNT(T1.Id) AS TotalPregnaNTMembers from HouseholdMembers T1
      INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
      wHERE  T2.RegistrationPeriodId IN (2,3)  and IsPregnantId =5 
      GROUP BY T2.Srn
      HAVING COUNT(T2.Srn) >0





      

SELECT * FROM (SELECT 
    T2.Srn, 
    --T3.Id,
    --T3.HouseholdId, 
    --T3.FirstName, 
    --T3.LastName, 
    --T3.DateOfBirth, 
    --T3.SerialNumber,
    --DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()) 
    --  - CASE 
    --        WHEN DATEADD(YEAR, DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()), T3.DateOfBirth) > GETDATE() 
    --        THEN 1 
    --        ELSE 0 
    --    END AS Age
    count(T3.Id) AS TotalChildren
FROM Households T2
INNER JOIN HouseholdMembers T3 
    ON T2.Id = T3.HouseholdId
WHERE T2.RegistrationPeriodId IN (2,3)
  AND (
        DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()) 
        - CASE 
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()), T3.DateOfBirth) > GETDATE() 
            THEN 1 
            ELSE 0 
          END
      ) < 2

      GROUP BY T2.Srn
      HAVING COUNT(T2.Srn)  < 2
      ) T1 LEFT JOIN (
       SELECT  t2.Srn,COUNT(T1.Id) AS TotalPregnaNTMembers from HouseholdMembers T1
      INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
      wHERE  T2.RegistrationPeriodId IN (2,3)  and IsPregnantId =5 
      GROUP BY T2.Srn
      HAVING COUNT(T2.Srn) >0
      ) T2 ON T1.Srn = T2.Srn WHERE t2.Srn is not null






      

SELECT * FROM (SELECT 
    T2.Srn, 
    --T3.Id,
    --T3.HouseholdId, 
    --T3.FirstName, 
    --T3.LastName, 
    --T3.DateOfBirth, 
    --T3.SerialNumber,
    --DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()) 
    --  - CASE 
    --        WHEN DATEADD(YEAR, DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()), T3.DateOfBirth) > GETDATE() 
    --        THEN 1 
    --        ELSE 0 
    --    END AS Age
    count(T3.Id) AS TotalChildren
FROM Households T2
INNER JOIN HouseholdMembers T3 
    ON T2.Id = T3.HouseholdId
WHERE T2.RegistrationPeriodId IN (2,3)
  AND (
        DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()) 
        - CASE 
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, T3.DateOfBirth, GETDATE()), T3.DateOfBirth) > GETDATE() 
            THEN 1 
            ELSE 0 
          END
      ) < 2

      GROUP BY T2.Srn
      HAVING COUNT(T2.Srn)  < 2
      ) T1 LEFT JOIN (
       SELECT  t2.Srn,COUNT(T1.Id) AS TotalPregnaNTMembers from HouseholdMembers T1
      INNER JOIN Households T2 ON T1.HouseholdId = T2.Id
      wHERE  T2.RegistrationPeriodId IN (2,3)  and IsPregnantId =5 
      GROUP BY T2.Srn
      HAVING COUNT(T2.Srn) >0
      ) T2 ON T1.Srn = T2.Srn WHERE t2.Srn is  null