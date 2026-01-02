CREATE OR ALTER FUNCTION [dbo].[SOMONTH] (@dd datetime)
       RETURNS date
    AS
    BEGIN
        declare @YYYY_MM_DD datetime;
        SET @YYYY_MM_DD = DATEADD(month, DATEDIFF(month, 0, @dd), 0);
        return @YYYY_MM_DD
END  
GO

IF NOT OBJECT_ID('WriteToFile') IS NULL 
DROP PROC WriteToFile
GO
CREATE PROCEDURE WriteToFile
        @File        VARCHAR(2000),
        @Text        VARCHAR(MAX)
AS
BEGIN
        DECLARE @OLE            INT
        DECLARE @FileID         INT
        EXECUTE sp_OACreate 'Scripting.FileSystemObject', @OLE OUT
        EXECUTE sp_OAMethod @OLE, 'OpenTextFile', @FileID OUT, @File, 8, 1
        EXECUTE sp_OAMethod @FileID, 'WriteLine', Null, @Text
        EXECUTE sp_OADestroy @FileID
        EXECUTE sp_OADestroy @OLE
END  
GO


IF NOT OBJECT_ID('sp_ReturnFields') IS NULL 
DROP PROC sp_ReturnFields
GO
CREATE PROCEDURE sp_ReturnFields
        (
        @TableName	varchar(100),
        @OneLine	bit=0
)
WITH
        EXECUTE AS CALLER
AS
SET DEADLOCK_PRIORITY LOW
Declare @FieldStr	varchar(4000),
		@FieldName	Varchar(100)
IF not Exists (select Name
from syscolumns
Where ID = object_Id(@TableName))
	BEGIN
        Print 'Invalid Object Name'
        Return
END
	ELse
	BEGIN
        Declare Fields Cursor For select Name
        from syscolumns
        Where ID = object_Id(@TableName)
        ORDER BY colid
        set  @FieldStr = ''
        Open Fields
        Fetch Next From Fields INTO @FieldName
        while @@Fetch_Status = 0
		Begin
                Set @FieldStr = @FieldStr + ',' + Case @OneLine When 0 Then '' Else Char(10) End + @FieldName
                Fetch Next From Fields INTO @FieldName
        End
        Close Fields
        Deallocate Fields
END

Set @FieldStr = right(@FieldStr,len(@FieldStr)-1)
Print @FieldStr



GO



IF NOT OBJECT_ID('GetTableClassesFromDatabase') IS NULL 
DROP PROC GetTableClassesFromDatabase
GO

CREATE  PROC  GetTableClassesFromDatabase
        @File VARCHAR(2000),
        @NameSpace VARCHAR(2000)
AS

BEGIN
        DECLARE @LoopId INT = 1
        DECLARE @TableName VARCHAR(100) =''
        DECLARE @Tab CHAR = CHAR(9)
        DECLARE @NewLine CHAR = CHAR(10)
        DECLARE @CarriageReturn CHAR = CHAR(13)
        DECLARE @OLE INT
        DECLARE @FileID INT
        DECLARE @Code VARCHAR(MAX) = ''
        DECLARE @tblLooper TABLE
	(
                Id INT NOT NULL IDENTITY(1,1),
                TableName VARCHAR(100)
	)


        DECLARE @DateStamp VARCHAR(2000)
        SELECT @DateStamp = CONVERT(VARCHAR(10), GETDATE(), 102)

        INSERT INTO @tblLooper
                (TableName)
        SELECT [NAME]
        FROM dbo.SysObjects
        WHERE TYPE = 'u'
        ORDER BY  [NAME] ASC
        WHILE EXISTS(SELECT 1
        FROM @tblLooper
        WHERE Id=@LoopId)
	
	BEGIN
                SELECT @TableName = TableName
                FROM @tblLooper
                WHERE Id=@LoopId
                DECLARE @Result VARCHAR(MAX) = @NewLine  + @NewLine + 'public class ' + @TableName +'
		{'

                SELECT @Result = @Result + @NewLine  + @Tab  + ' public ' + ColumnType + NullableSign + ' ' + ColumnName + ' { get; set; }
		'
                FROM
                        ( SELECT
                                replace(col.name, ' ', '_') ColumnName,
                                column_id ColumnId,
                                case typ.name 
			WHEN 'bigint' THEN 'long'
			WHEN 'binary' THEN 'byte[]'
			WHEN 'bit' THEN 'bool'
			WHEN 'char' THEN 'string'
			WHEN 'date' THEN 'DateTime'
			WHEN 'datetime' THEN 'DateTime'
			WHEN 'datetime2' THEN 'DateTime'
			WHEN 'datetimeoffset' THEN 'DateTimeOffset'
			WHEN 'decimal' THEN 'decimal'
			WHEN 'float' THEN 'float'
			WHEN 'image' THEN 'byte[]'
			WHEN 'int' THEN 'int'
			WHEN 'money' THEN 'decimal'
			WHEN 'nchar' THEN 'string'
			WHEN 'ntext' THEN 'string'
			WHEN 'numeric' THEN 'decimal'
			WHEN 'nvarchar' THEN 'string'
			WHEN 'real' THEN 'double'
			WHEN 'smalldatetime' THEN 'DateTime'
			WHEN 'smallint' THEN 'short'
			WHEN 'smallmoney' THEN 'decimal'
			WHEN 'text' THEN 'string'
			WHEN 'time' THEN 'TimeSpan'
			WHEN 'timestamp' THEN 'DateTime'
			WHEN 'tinyint' THEN 'byte'
			WHEN 'uniqueidentifier' THEN 'Guid'
			WHEN 'varbinary' THEN 'byte[]'
			WHEN 'varchar' THEN 'string'
			ELSE 'UNKNOWN_' + typ.name
		END ColumnType,
                                CASE 
			WHEN col.is_nullable = 1 and typ.name in ('bigint', 'bit', 'date', 'datetime', 'datetime2', 'datetimeoffset', 'decimal', 'float', 'int', 'money', 'numeric', 'real', 'smalldatetime', 'smallint', 'smallmoney', 'time', 'tinyint', 'uniqueidentifier') 
			THEN '?' 
			ELSE '' 
		END NullableSign
                        FROM sys.columns col
                                JOIN sys.types typ on
			col.system_type_id = typ.system_type_id AND col.user_type_id = typ.user_type_id
                        WHERE object_id = object_id(@TableName)
) t
                ORDER BY ColumnId

                SET @Result = @Result  +'}'
                SET @Code = @Code + @Result
                SET @LoopId = @LoopId+1
        END
        SET @Code = @Code + @NewLine
        SELECT @File = CONCAT( @File, DB_NAME(), '_',  @DateStamp,'.cs')
        EXEC dbo.WriteToFile @File,   @Code
END
GO


IF NOT OBJECT_ID('GetClassFromTable') IS NULL 
DROP PROC GetClassFromTable
GO

CREATE PROCEDURE GetClassFromTable
        (@TableName sysname)
AS
BEGIN
        DECLARE @Result VARCHAR(max) = 'public class ' + @TableName + '{'
        SELECT @Result = @Result + ' public ' + ColumnType + NullableSign + ' ' + ColumnName + ' { get; set; }'
        FROM
                ( SELECT REPLACE(col.name, ' ', '_') ColumnName, column_id ColumnId,
                        CASE typ.name 
			WHEN 'bigint' THEN 'long'
			WHEN 'binary' THEN 'byte[]'
			WHEN 'bit' THEN 'bool'
			WHEN 'char' THEN 'string'
			WHEN 'date' THEN 'DateTime'
			WHEN 'datetime' THEN 'DateTime'
			WHEN 'datetime2' THEN 'DateTime'
			WHEN 'datetimeoffset' THEN 'DateTimeOffset'
			WHEN 'decimal' THEN 'decimal'
			WHEN 'float' THEN 'float'
			WHEN 'image' THEN 'byte[]'
			WHEN 'int' THEN 'int'
			WHEN 'mONey' THEN 'decimal'
			WHEN 'nchar' THEN 'string'
			WHEN 'ntext' THEN 'string'
			WHEN 'numeric' THEN 'decimal'
			WHEN 'nvarchar' THEN 'string'
			WHEN 'real' THEN 'double'
			WHEN 'smalldatetime' THEN 'DateTime'
			WHEN 'smallint' THEN 'short'
			WHEN 'smallmONey' THEN 'decimal'
			WHEN 'text' THEN 'string'
			WHEN 'time' THEN 'TimeSpan'
			WHEN 'timestamp' THEN 'DateTime'
			WHEN 'tinyint' THEN 'byte'
			WHEN 'uniqueidentifier' THEN 'Guid'
			WHEN 'varbinary' THEN 'byte[]'
			WHEN 'varchar' THEN 'string'
			else 'UNKNOWN_' + typ.name
		END ColumnType,
                        CASE 
			WHEN col.is_nullable = 1 and typ.name in ('bigint', 'bit', 'date', 'datetime', 'datetime2', 'datetimeoffset', 'decimal', 'float', 'int', 'mONey', 'numeric', 'real', 'smalldatetime', 'smallint', 'smallmONey', 'time', 'tinyint', 'uniqueidentifier') 
			THEN '?' 
			else '' 
		END NullableSign
                FROM sys.columns col
                        join sys.types typ ON
			col.system_type_id = typ.system_type_id AND col.user_type_id = typ.user_type_id
                where object_id = object_id(@TableName)
) T
        ORDER BY ColumnId
        SET @Result = @Result  + '
	}'
        print @Result
END
GO

IF NOT OBJECT_ID('GetDateFormats') IS NULL 
DROP PROC GetDateFormats
GO
CREATE PROCEDURE   GetDateFormats
as
BEGIN

        DECLARE @counter INT = 0
        DECLARE @date DATETIME = '2006-12-30 00:38:54.840'

        CREATE TABLE #dateFormats
        (
                dateFormatOption int,
                dateOutput nvarchar(40)
        )

        WHILE (@counter <= 150 )
BEGIN
                BEGIN TRY
      INSERT INTO #dateFormats
                SELECT CONVERT(nvarchar, @counter), CONVERT(nvarchar,@date, @counter) 
      SET @counter = @counter + 1
   END TRY
   BEGIN CATCH;
      SET @counter = @counter + 1
      IF @counter >= 150
      BEGIN
                        BREAK
                END
   END CATCH
        END

        SELECT *
        FROM #dateFormats

END

GO


CREATE OR ALTER PROC GetProposedIndices
AS
BEGIN
        SELECT
                CONCAT('CREATE   NONCLUSTERED INDEX IX_',REPLACE(REPLACE(OBJECT_NAME(d.[object_id]),']',''),'[]',''),'_', ISNULL(d.equality_columns,inequality_columns), '   ON  ' 
 ,OBJECT_NAME(d.[object_id]), '( ',  d.equality_columns,  d.inequality_columns , ') INCLUDE ( ',  d.included_columns,  ') ;' )
        FROM sys.dm_db_missing_index_details AS d
                INNER JOIN sys.dm_db_missing_index_groups AS g
                ON d.index_handle = g.index_handle
                INNER JOIN sys.dm_db_missing_index_group_stats AS s
                ON g.index_group_handle = s.group_handle
        WHERE d.database_id = DB_ID()
                AND OBJECTPROPERTY(d.[object_id], 'IsMsShipped') = 0;
END
GO
 