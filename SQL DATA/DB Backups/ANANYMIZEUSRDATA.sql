/*
SELECT TOP 30 ID, SUBSTRING(SRN, 0,7), LEFT(REPLICATE('0', 7 - LEN(CONVERT(VARCHAR,ID))) + CONVERT(VARCHAR,ID),7), SRN, 
CONCAT(SUBSTRING(SRN, 0,7),LEFT(REPLICATE('0', 7 - LEN(CONVERT(VARCHAR,ID))) + CONVERT(VARCHAR,ID),7)) NEWSRN ,  LEN( CONCAT
(SUBSTRING
(SRN, 0,7),LEFT
(REPLICATE
('0', 7 - LEN
(CONVERT
(VARCHAR,ID))) + CONVERT
(VARCHAR,ID),7))), LEN(SRN)  FROM Households ORDER BY 1 DESC


UPDATE T1 SET T1.SRN = CONCAT
(SUBSTRING
(SRN, 0,7),LEFT
(REPLICATE
('0', 7 - LEN
(CONVERT
(VARCHAR,ID))) + CONVERT
(VARCHAR,ID),7)) 
FROM Households T1
 
*/

WITH
        RowNumbers
        AS
        (
                SELECT
                        *,
                        ROW_NUMBER() OVER (ORDER BY ID) AS RowNum
                FROM Households
        )

SELECT *
INTO HHToDelete
FROM RowNumbers
WHERE RowNum % 4 = 0
ORDER BY RowNum;


delete t1 from HHToDelete t0 inner join HouseholdServices t1 on t0.ID = t1.householdID
delete t1 from HHToDelete t0 inner join HouseholdAssets t1 on t0.ID = t1.householdID
delete t2 from HHToDelete t0 inner join HouseholdMembers t1 on t0.ID = t1.householdID
        inner join MemberAgricultureActivities t2 on t1.Id = t2.HouseholdMemberId

delete t2 from HHToDelete t0 inner join HouseholdMembers t1 on t0.ID = t1.householdID
        inner join MemberFingerPrints t2 on t1.Id = t2.HouseholdMemberId


delete t1 from HHToDelete t0 inner join HouseholdMembers t1 on t0.ID = t1.householdID


delete t1 from HHToDelete t0 inner join HouseholdCharacteristics t1 on t0.ID = t1.householdID

delete t1 from HHToDelete t0 inner join HouseholdIncomes t1 on t0.ID = t1.householdID


delete t1 from HHToDelete t0 inner join UsrHouseholds t1 on t0.ID = t1.householdID


delete t2 from HHToDelete t0 inner join HouseholdEnrolments t1 on t0.ID = t1.householdID
        INNER JOIN HouseholdEnrolmentDetails t2 on t1.Id = t2.HouseholdEnrolmentId



delete t1 from HHToDelete t0 inner join HouseholdEnrolments t1 on t0.ID = t1.householdID


delete t1 from HHToDelete t0 inner join HouseholdEnrolments t1 on t0.ID = t1.householdID

delete t2 from HHToDelete t0 inner join Households t1 on t0.ID = t1.ID
        INNER JOIN DataRequestHouseholds t2 on t1.Id = t2.HouseholdId


delete t2 from HHToDelete t0 inner join Households t1 on t0.ID = t1.ID
        INNER JOIN HWSScores t2 on t1.Id = t2.HouseholdId


delete t2 from HHToDelete t0 inner join Households t1 on t0.ID = t1.ID
        INNER JOIN HouseholdMonthsAway t2 on t1.Id = t2.HouseholdId

delete t1 from HHToDelete t0 inner join Households t1 on t0.ID = t1.ID



SELECT
        CASE 
        WHEN PhoneNumber LIKE '25261%' THEN '25471' + SUBSTRING(PhoneNumber, 6, LEN(PhoneNumber) - 5)
        ELSE PhoneNumber
    END AS ModifiedPhoneNumber
FROM Households;



delete t1 from HHToDelete t0 inner join Households t1 on t0.ID = t1.ID