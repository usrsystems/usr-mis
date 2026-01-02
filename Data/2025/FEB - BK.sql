 
ALTER      PROCEDURE [dbo].[GenerateApprovedDataRequest]
        @Id INT,
        @UserId VARCHAR(50),
        @PageNumber INT,
        @PageSize INT
AS
    
DECLARE @ErrorMsg VARCHAR(256)
DECLARE @SysCode VARCHAR(50)
DECLARE @SysDetailCode VARCHAR(50)
DECLARE @FileName varchar(128)
DECLARE @NoOfHouseholds INT
DECLARE @RequiredFields VARCHAR(MAX)
DECLARE @SQL NVARCHAR(MAX)
DECLARE @SQL2 NVARCHAR(MAX)

BEGIN TRAN

-- Fetch allowed fields
SET @RequiredFields = (
        SELECT STRING_AGG(QUOTENAME(FieldName), ', ')
        FROM DataRequestFields
        WHERE DataRequestId = @Id AND IsAllowed = 1)

        if(@RequiredFields not LIKE '%SerialNumber%')
        set @RequiredFields = 'SerialNumber, ' + @RequiredFields
     if(@RequiredFields not LIKE '%WelfareScore%')
        set @RequiredFields = 'WelfareScore, ' + @RequiredFields

IF @RequiredFields IS NULL
	SET @ErrorMsg='No allowed fields found for the specified Data Request'

IF ISNULL(@ErrorMsg,'')<>''
BEGIN
RAISERROR(@ErrorMsg,16,1)
RETURN
END


IF EXISTS(SELECT top 1 1 FROM DataRequestHouseholds WHERE DataRequestId=@Id)

  BEGIN
        /*SELECT @NoOfHouseholds = COALESCE(T1.TargetHouseholds, (SELECT COUNT(1) FROM DataRequestHouseholds WHERE DataRequestId = @Id))
        FROM DataRequests T1
        WHERE T1.Id = @Id;
*/
        -- Ensure @NoOfHouseholds is set to a default value (e.g., 0) if still NULL
       -- SET @NoOfHouseholds = COALESCE(@NoOfHouseholds, 0);

        -- Build and execute 
      /*SET @SQL = N'SELECT DISTINCT TOP ' + CAST(@NoOfHouseholds AS NVARCHAR) + ' ' + @RequiredFields + ' FROM DataRequestHouseholdsExportView WHERE DataRequestId = @Id';
          EXEC sp_executesql @SQL, N'@Id INT', @Id; */
  
  SET @SQL = N'  
    SELECT DISTINCT ' + @RequiredFields + '  
    FROM DataRequestHouseholdsExportView  
    WHERE DataRequestId = @Id  
    ORDER BY WelfareScore ASC, SerialNumber ASC  
    OFFSET ' + CAST((@PageNumber - 1) * @PageSize AS NVARCHAR) + ' ROWS  
    FETCH NEXT ' + CAST(@PageSize AS NVARCHAR) + ' ROWS ONLY';

EXEC sp_executesql @SQL, N'@Id INT', @Id;



SET @SQL2 = N'  
    INSERT INTO DataRequestLogs (DataRequestId, HouseholdId, UserId, LoggedOn)
    SELECT DataRequestId, HouseholdId, @UserId, GETDATE()   
    FROM DataRequestHouseholdsExportView  
    WHERE DataRequestId = @Id  
    ORDER BY WelfareScore ASC, SerialNumber ASC  
    OFFSET ' + CAST((@PageNumber - 1) * @PageSize AS NVARCHAR) + ' ROWS  
    FETCH NEXT ' + CAST(@PageSize AS NVARCHAR) + ' ROWS ONLY';

EXEC sp_executesql @SQL2, 
    N'@Id INT, @UserId varchar(50)', 
    @Id, @UserId;

        IF @@ERROR>0
BEGIN
                ROLLBACK TRAN
        END
 ELSE
   BEGIN
                COMMIT TRAN
                SELECT @Id  as DataRequestId
        END
END
GO 
 

 
   create or ALTER PROCEDURE [dbo].[GenerateCountApprovedDataRequest]
    @Id INT,
    @UserId VARCHAR(50),
    @PageNumber INT,
    @PageSize INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NoOfPages INT, @NoOfHouseholds INT, @NewPageSize INT;

    -- Get total number of households
    SELECT @NoOfHouseholds = COUNT(1)
    FROM DataRequestHouseholds
    WHERE DataRequestId = @Id;

    -- Calculate total number of pages
    SET @NoOfPages = CEILING(CAST(@NoOfHouseholds AS FLOAT) / @PageSize);

      SELECT @NewPageSize = COUNT(1) 
    FROM (
        SELECT 1 AS [Data]
        FROM DataRequestHouseholdsExportView  
        WHERE DataRequestId = @Id  
        ORDER BY WelfareScore ASC, SerialNumber ASC  
        OFFSET (@PageNumber - 1) * @PageSize ROWS  
        FETCH NEXT @PageSize ROWS ONLY
    ) AS PageResults;


    -- Return the result
    SELECT 
        @PageNumber AS PageNm, 
        @NewPageSize AS PageSize,  
        @NoOfPages AS TotalPages, 
        @NoOfHouseholds AS TotalItems;

 
END;
GO


[dbo].[GenerateCountApprovedDataRequest]
        @Id = 17,
        @UserId ='c90b4835-221a-4db2-93e3-b5e1668ddf3c',
        @PageNumber =30,
        @PageSize =100