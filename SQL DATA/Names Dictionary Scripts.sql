/*
select top 10 * from SystemCodeDetails
GO
*/
DECLARE @SystemCodeId INT
INSERT INTO SystemCodes    (Code, [Description])
SELECT DISTINCT T1.Code, T1.[Description]
FROM
 ( 
    SELECT 'BATCH_IMPORT_STATUS' AS [CODE], 'Batch Import Status' AS [Description]

) T1 LEFT JOIN SystemCodes T2 ON T1.Code = T2.Code
WHERE T2.code IS NULL
ORDER BY 1 ASC
SELECT @SystemCodeId = null

SELECT @SystemCodeId = Id
FROM SystemCodes
WHERE Code= 'BATCH_IMPORT_STATUS'
IF(ISNULL(@SystemCodeId,0)>0)
BEGIN
    INSERT INTO SystemCodeDetails
        (SystemCodeId,[Code],OrderNo,[Description] )
    SELECT @SystemCodeId AS SystemCodeId , T1.Code, T1.OrderNo, T1.[Description]
    FROM
        ( 
            SELECT 'Upload' Code, 'Upload' [Description], 1 OrderNo
        UNION
            SELECT 'Validate' Code, 'Validate' [Description], 2 OrderNo
        UNION
            SELECT 'Review' Code, 'Review' [Description], 3 OrderNo
        UNION
            SELECT 'Approved' Code, 'Approved' [Description], 4 OrderNo
        UNION
            SELECT 'Rejected' Code, 'Rejected' [Description], 5 OrderNo

) T1 LEFT JOIN SystemCodeDetails T2 ON T1.CODE = T2.Code AND T2.SystemCodeId = @SystemCodeId
    WHERE T2.Code IS NULL
END

IF OBJECT_ID('MasterNamesImportData') IS NOT NULL
DROP TABLE MasterNamesImportData
GO

CREATE TABLE MasterNamesImportData
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MasterNamesImportId INT,
    [Name] NVARCHAR(200),
    Reasons NVARCHAR(1000)
)
GO

CREATE OR ALTER PROC AddMasterNameImport
@Description NVARCHAR(1000),
@UserId VARCHAR(50),
@Name NVARCHAR(1000)
AS
BEGIN

 DECLARE @StatusId INT, @Id INT
 SELECT @StatusId = Id    from SystemCodeDetailView    WHERE ParentCode='BATCH_IMPORT_STATUS' AND Code='Upload'
    INSERT INTO MasterNameImports (Description,StatusId,CreatedById,CreatedOn)
    SELECT @Description, @StatusId, @UserId, GETDATE()
    SELECT @Id = SCOPE_IDENTITY() 
    SELECT @Id Id, 'New' [Name]
END
GO

CREATE OR ALTER PROC MasterNameImportPopulate
  @UserId VARCHAR(50),
  @Id INT,  
  @Type VARCHAR(500),
  @ImportedData NVARCHAR(MAX) = ''
  AS
  BEGIN

 DECLARE @ErrorMsg NVARCHAR(100),@StatusId INT, @NewStatusId INT
IF(@Type = 'VALIDATE')
    BEGIN
        
        DELETE T1 FROM MasterNamesImportData T1 WHERE   T1.MasterNamesImportId = @Id    
        
        INSERT INTO  MasterNamesImportData (MasterNamesImportId,[Name],Reasons)
        SELECT  @Id, [Name],'' AS Reasons FROM OPENJSON(@ImportedData) WITH ( [Name] VARCHAR(1000) '$.Name' );

        --//UPDATE T1 set T1.Reasons='' FROM MasterNamesImportData T1 WHERE T1.MasterNamesImportId = @Id
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Name missing, ') FROM MasterNamesImportData T1 
        WHERE  T1.MasterNamesImportId = @Id AND (T1.Name IS NULL OR T1.Name='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Duplicate name with existing dictionary, ') FROM MasterNamesImportData T1 
        INNER JOIN MasterNames T2 ON T1.Name = T2.Name
        WHERE  T1.MasterNamesImportId = @Id AND T2.Id IS NULL
     
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Duplicate name with proposed dictionary, ') FROM MasterNamesImportData T1 
        INNER JOIN ProposedMasterNames T2 ON T1.Name = T2.Name
        WHERE  T1.MasterNamesImportId = @Id AND T2.Id IS NULL
    
        UPDATE T1 set T1.Reasons= 'Successfully Validated' FROM MasterNamesImportData T1 
        WHERE T1.MasterNamesImportId = @Id AND T1.Reasons = ''

        SELECT Id, Reasons FROM MasterNamesImportData T1 WHERE T1.MasterNamesImportId = @Id 

    END
IF(@Type='PROCESS')
    BEGIN

        DECLARE @Records INT
        select @Records = COUNT(1) FROM MasterNamesImportData T1 WHERE T1.MasterNamesImportId = @Id AND T1.Reasons = 'Successfully Validated'
        SELECT @NewStatusId = Id    from SystemCodeDetailView    WHERE ParentCode='BATCH_IMPORT_STATUS' AND Code='Review'
        UPDATE T0 SET T0.StatusId = @NewStatusId, T0.ModifiedById = @UserId, T0.ModifiedOn = GETDATE(), Records =@Records
        FROM MasterNameImports T0 WHERE T0.Id = @Id

      

 
        SELECT @Id AS Id, 'Successfully Processed' AS Message

    END 
IF(@Type='DOWNLOAD')
    BEGIN
        SELECT T1.[Name], T1.Reasons FROM MasterNamesImportData T1 WHERE T1.MasterNamesImportId = @Id  
    END
END
GO


CREATE OR ALTER PROC MasterNameImportApprove
  @UserId VARCHAR(50),
  @Id INT
  AS
  BEGIN
 DECLARE @ErrorMsg NVARCHAR(100),@StatusId INT, @NewStatusId INT

        SELECT @StatusId = Id    from SystemCodeDetailView    WHERE ParentCode='BATCH_IMPORT_STATUS' AND Code='Review'
        SELECT @NewStatusId = Id    from SystemCodeDetailView    WHERE ParentCode='BATCH_IMPORT_STATUS' AND Code='Approved'

    
        INSERT INTO MasterNames (Name,IsActive)
        SELECT T1.[Name], 1 FROM MasterNamesImportData T1
        LEFT JOIN MasterNames T2 ON T1.[Name] = T2.[Name]
        WHERE MasterNamesImportId = @Id AND T2.Id IS NULL
        AND Reasons = 'Successfully Validated'

        UPDATE T0 SET T0.StatusId = @NewStatusId, T0.ApprovedById = @UserId, T0.ApprovedOn = GETDATE()
        FROM MasterNameImports T0 WHERE T0.Id = @Id and T0.StatusId = @StatusId

        SELECT @Id AS Id, 'Successfully Processed' AS Message
  END
  GO

 