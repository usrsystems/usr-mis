SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROC [dbo].[DynamicPmtCalculation]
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
  EXEC  [dbo].[WelfareScoreAlgorithmCRF13v3] @HouseholdId; 
 
    INSERT INTO [dbo].[x_CheckCalls]    (     [HouseholdId], [CreatedAt]    )
    select @HouseholdId, getdate()
    

    FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
END
 
CLOSE HouseholdCursor;
DEALLOCATE HouseholdCursor;

GO
