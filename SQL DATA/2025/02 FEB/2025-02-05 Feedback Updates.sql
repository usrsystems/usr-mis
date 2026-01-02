DECLARE @InputJson  NVARCHAR(MAX) = N'[{
  "SRN": "S010100079785",
  "First name": "Joe",
  "Middle Name": "Doe",
  "Last Name": "Doli",
  "Other Names": "Mungi",
  "Programme Code": "BAXNAANO",
  "Programme Name": "Baxnaano Programme",
  "Enrolment date (dd-MMM-yyyy)": "25-Jun-2023",
  "Benefits (Comma Seperated)": "Cash,InKind"
}]'

GO

IF OBJECT_ID('FeedbackUpdatesImportData') IS NOT NULL
DROP TABLE FeedbackUpdatesImportData
GO

CREATE TABLE FeedbackUpdatesImportData
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FeedbackUpdateId INT,
    [SRN] NVARCHAR(50),
    [FirstName] NVARCHAR(150),
    [MiddleName] NVARCHAR(150), 
    [LastName] NVARCHAR(150),
    [OtherNames] NVARCHAR(150),
    [ProgrammeCode] NVARCHAR(150),
    [ProgrammeName] NVARCHAR(150),
    [EnrolmentDate] NVARCHAR(150),
    [Benefits] NVARCHAR(1550),
    Reasons NVARCHAR(1000)
)
GO

CREATE OR ALTER PROC FeedbackUpdatePopulate
@InputJson NVARCHAR(MAX),
@Id INT,
@Type NVARCHAR(50),
@UserId VARCHAR(50)
AS
BEGIN

DECLARE @ParentCode NVARCHAR(50)
DECLARE @Code NVARCHAR(50)


 DECLARE @ErrorMsg NVARCHAR(100),@StatusId INT, @NewStatusId INT
IF(@Type = 'VALIDATE')
    BEGIN
        
        DELETE T1 FROM FeedbackUpdatesImportData T1 WHERE   T1.FeedbackUpdateId = @Id    
        
        INSERT INTO FeedbackUpdatesImportData ([SRN], [FirstName], [MiddleName], [LastName], [OtherNames], [ProgrammeCode], [ProgrammeName], [EnrolmentDate], [Benefits], Reasons)
SELECT 
    jsonData.[SRN],
    jsonData.[FirstName],
    jsonData.[MiddleName],
    jsonData.[LastName],
    jsonData.[OtherNames],
    jsonData.[ProgrammeCode],
    jsonData.[ProgrammeName],
    jsonData.[EnrolmentDate],
    jsonData.[Benefits],
    NULL -- Assuming Reasons is NULL for now
FROM OPENJSON(@InputJson)
WITH (
    [SRN] NVARCHAR(50) '$.SRN',
    [FirstName] NVARCHAR(150) '$."First name"',
    [MiddleName] NVARCHAR(150) '$."Middle Name"',
    [LastName] NVARCHAR(150) '$."Last Name"',
    [OtherNames] NVARCHAR(150) '$."Other Names"',
    [ProgrammeCode] NVARCHAR(150) '$."Programme Code"',
    [ProgrammeName] NVARCHAR(150) '$."Programme Name"',
    [EnrolmentDate] NVARCHAR(150) '$."Enrolment date (dd-MMM-yyyy)"',
    [Benefits] NVARCHAR(1550) '$."Benefits (Comma Seperated)"'
) AS jsonData
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'SRN missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.SRN IS NULL OR T1.SRN='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'First name missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.FirstName IS NULL OR T1.FirstName='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Middle name missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.MiddleName IS NULL OR T1.MiddleName='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Last name missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.LastName IS NULL OR T1.LastName='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Reasons, 'Other name missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.OtherNames IS NULL OR T1.OtherNames='')
        
        UPDATE T1 set T1.Reasons=CONCAT(T1.Benefits, 'Benefits missing, ') FROM FeedbackUpdatesImportData T1 
        WHERE  T1.FeedbackUpdateId = @Id AND (T1.Benefits IS NULL OR T1.Benefits='')
       
        UPDATE T1 set T1.Reasons=CONCAT(T1.Benefits, 'SRN not part of USR databse, ') FROM FeedbackUpdatesImportData T1
        LEFT JOIN Households T2 ON T1.SRN = T2.Srn
        WHERE  T1.FeedbackUpdateId = @Id AND T2.Id IS NULL 
         
         -- Names abd SRN mismatches the System names
       
        UPDATE T1 set T1.Reasons= 'Successfully Validated' FROM FeedbackUpdatesImportData T1 
        WHERE T1.FeedbackUpdateId = @Id AND T1.Reasons = ''

        SELECT Id, Reasons FROM FeedbackUpdatesImportData T1 WHERE T1.FeedbackUpdateId = @Id 

    END
IF(@Type='PROCESS')
    BEGIN

        DECLARE @Records INT
        select @Records = COUNT(1) FROM FeedbackUpdatesImportData T1 WHERE T1.FeedbackUpdateId = @Id AND T1.Reasons = 'Successfully Validated'
        SELECT @NewStatusId = Id    from SystemCodeDetailView    WHERE ParentCode='BATCH_IMPORT_STATUS' AND Code='Review'
        UPDATE T0 SET T0.StatusId = @NewStatusId, T0.ModifiedById = @UserId, T0.ModifiedOn = GETDATE(), Records =@Records
        FROM MasterNameImports T0 WHERE T0.Id = @Id

      

 
        SELECT @Id AS Id, 'Successfully Processed' AS Message

    END 
IF(@Type='DOWNLOAD')
    BEGIN
        SELECT T1.[SRN] as [Name], T1.Reasons FROM FeedbackUpdatesImportData T1 WHERE T1.FeedbackUpdateId = @Id  
    END
END
GO

