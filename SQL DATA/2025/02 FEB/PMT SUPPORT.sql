DECLARE @HouseholdId INT;

DECLARE HouseholdCursor CURSOR FOR
SELECT  T1.Id AS HouseholdId FROM Households T1 WHERE T1.CRF13WelfareScore IS NULL ORDER BY T1.Id ASC
OFFSET     50000 ROWS        
FETCH NEXT 50000 ROWS ONLY;  
OPEN HouseholdCursor;
FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;

WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC WelfareScoreAlgorithmCRF13 @HouseholdId;

    FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
END

CLOSE HouseholdCursor;
DEALLOCATE HouseholdCursor;
