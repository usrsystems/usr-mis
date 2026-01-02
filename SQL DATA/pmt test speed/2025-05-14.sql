/*
UPDATE T1 SET T1.CRF13WelfareScore = NULL   FROM Households T1 WHERE T1.CRF13WelfareScore IS NOT NULL 
GO

delete from x_CheckCalls
go 
*/
CREATE OR ALTER PROC DynamicPmtCalculation
@Items int, @LoopNo int

AS
DECLARE @HouseholdId INT;
 
DECLARE HouseholdCursor CURSOR FOR
SELECT  T1.Id AS HouseholdId FROM Households T1 WHERE T1.CRF13WelfareScore IS NULL 
ORDER BY T1.Id ASC
OFFSET @LoopNo*@Items ROWS        
FETCH NEXT @Items ROWS ONLY;  
OPEN HouseholdCursor;
FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
 
WHILE @@FETCH_STATUS = 0
BEGIN
  EXEC WelfareScoreAlgorithmCRF13 @HouseholdId; 
 
    INSERT INTO [dbo].[x_CheckCalls]    (     [HouseholdId], [CreatedAt]    )
    select @HouseholdId, getdate()
    

    FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
END
 
CLOSE HouseholdCursor;
DEALLOCATE HouseholdCursor;

GO
/*
 CREATE TABLE x_CheckCalls(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HouseholdId INT,
    CreatedAt DATETIME DEFAULT GETDATE()
 )
 GO*/


 --select * from x_CheckCalls


DECLARE @startDate datetime, @ROWS INT,
        @endDate datetime
select @startDate = min(createdat) , @endDate = max(createdat), @ROWS = COUNT(1) from x_CheckCalls
 
 SELECT 
    @startDate as StartDate,
    @endDate as EndDate,
    datediff(day, @startDate, @endDate) as DaysDiff,
    datediff(hour, @startDate, @endDate) as HoursDiff,
    datediff(minute, @startDate, @endDate) as MinutesDiff,
    datediff(second, @startDate, @endDate) as SecondsDiff,
    @ROWS as TotalRows

/*
    EXEC DBO.GetProposedIndices*/


    SELECT DB_NAME(dbid) AS DatabaseName, COUNT(dbid) AS ConnectionCount
FROM sys.sysprocesses
WHERE dbid > 0
GROUP BY dbid;

 