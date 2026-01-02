DECLARE 
    @Id INT =28, 
    @UserId VARCHAR(50) ='4d8bd5dd-07aa-4e99-829a-efd8bd01b87f',
    @FilePath VARCHAR(128)='D:\USRMISFILES\',
    @DBServer varchar(30)='102.218.215.79,1433',
	@DBName varchar(30)='USRMIS',
	@DBUser varchar(30) ='sa',
	@DBPassword nvarchar(30) ='@Admin890'

    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @FileName varchar(128)
	DECLARE @FileExtension varchar(5)
	DECLARE @FileCompression varchar(5)
	DECLARE @FilePathName varchar(128)
	DECLARE @SQLStmt varchar(8000)
	DECLARE @FileExists bit
	DECLARE @FileIsDirectory bit
	DECLARE @FileParentDirExists bit
	DECLARE @DatePart_Day char(2)
	DECLARE @DatePart_Month char(2)
	DECLARE @DatePart_Year char(4)
	DECLARE @DatePart_Time char(4)
    DECLARE @FilePassword nvarchar(64)
    DECLARE @RequiredFields NVARCHAR(MAX)
    DECLARE @SQL NVARCHAR(MAX)

   -- Fetch allowed fields
    SET @RequiredFields = (
        SELECT STRING_AGG(QUOTENAME(FieldName), ', ') 
        FROM DataRequestFields 
        WHERE DataRequestId = @Id AND IsAllowed = 1
    )

    IF @RequiredFields IS NULL
	SET @ErrorMsg='No allowed fields found for the specified DataRequest'
  
  
  IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END


    IF EXISTS(SELECT 1 FROM DataRequestHouseholds WHERE DataRequestId=@Id)
	BEGIN

        -- Generate password
		EXEC UTILITY_SP_PWDGEN @Output=@FilePassword OUTPUT;

		SELECT @FileName='DATA_REQUEST_FILE'+CONVERT(VARCHAR,@Id)
		 
		SET @DatePart_Day=CASE WHEN(DATEPART(D,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(D,GETDATE())) ELSE CONVERT(char(2),DATEPART(D,GETDATE())) END
		SET @DatePart_Month=CASE WHEN(DATEPART(M,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(M,GETDATE())) ELSE CONVERT(char(2),DATEPART(M,GETDATE())) END
		SET @DatePart_Year=CONVERT(char(4),DATEPART(YY,GETDATE()))
		SET @DatePart_Time=CASE WHEN(DATEPART(hour,GETDATE())<10) THEN '0'+CONVERT(char(1),DATEPART(hour,GETDATE()))+CASE WHEN(DATEPART(minute,GETDATE()))<10 THEN '0'+CONVERT(char(1),DATEPART(minute,GETDATE())) ELSE CONVERT(char(2),DATEPART(minute,GETDATE())) END ELSE CONVERT(char(2),DATEPART(hour,GETDATE()))+CASE WHEN(DATEPART(minute,GETDATE()))<10 THEN '0'+CONVERT(char(1),DATEPART(minute,GETDATE())) ELSE CONVERT(char(2),DATEPART(minute,GETDATE())) END END
		SET @FileName=@FileName+'_'+@DatePart_Day+@DatePart_Month+@DatePart_Year+'_'+@DatePart_Time
		SET @FilePathName=@FilePath+@FileName
		SET @FileExtension='.csv'
		SET @FileCompression='.rar'

    
		
        SET @SQLStmt='SQLCMD -S '+@DBServer +' -d ' + @DBName + ' -U ' + @DBUser + ' -P ' + @DBPassword  + ' -s , -W -Q ' + '"SET NOCOUNT ON; 
        WITH FilteredHouseholds AS (
                SELECT DISTINCT ' + @RequiredFields + '
                FROM DataRequestHouseholdsExportView 
                WHERE DataRequestId = ' + CAST(@Id AS NVARCHAR) + '
            )
        SELECT * FROM FilteredHouseholds" | findstr /V /C:"-" /B> "'+ @FilePathName + @FileExtension +'"'
		


		--SELECT @SQLStmt
		EXEC xp_cmdshell @SQLStmt, NO_OUTPUT;
		SET @SQLStmt='"C:\Program Files\WinRAR\rar.exe" a -m5 -hp' + @FilePassword + ' -ep -df ' + @FilePathName + @FileCompression + ' ' + @FilePathName + @FileExtension
		EXEC xp_cmdshell @SQLStmt, NO_OUTPUT;


        UPDATE T1
        SET T1.FileName =@FilePathName,
            T1.FilePassword=@FilePassword,
            DateProcessed=GETDATE(),
           Processed=1
        FROM  DataRequests T1
		WHERE T1.Id = @Id
        
    END



