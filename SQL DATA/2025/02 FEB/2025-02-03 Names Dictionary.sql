CREATE OR ALTER PROC ProposedNameApprove
    @Id INT,
    @StatusId INT,
    @UserId VARCHAR(50)
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50), @StatusName VARCHAR(50)
    SELECT @StatusName = [Description] FROM SystemCodeDetailView WHERE Id = @StatusId

    IF(@StatusName = 'Approved')
    BEGIN
        INSERT INTO  MasterNames([Name],IsActive,CreatedOn,CreatedById)
        SELECT Name, 1 IsActive, GETDATE() AS CreatedOn, @UserId AS CreatedById
        FROM ProposedMasterNames
        WHERE Id = @Id
    END
    UPDATE ProposedMasterNames SET StatusId = @StatusId, ApprovedById = @UserId, ApprovedOn = GETDATE() 
    WHERE Id = @Id

    SELECT @Id AS Id, @StatusName [Name]
END
GO

CREATE OR ALTER PROC AddEditFeedbackUpdate
    @Id INT = NULL,
    @UserId VARCHAR(50)
AS
BEGIN

    DECLARE @ErrorMsg VARCHAR(256),@StatusId INT
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50), @StatusName VARCHAR(50)
    SELECT @StatusId = [Id] FROM SystemCodeDetailView WHERE ParentCode='BATCH_IMPORT_STATUS' AND [Code] = 'Upload'


    IF(@Id IS NULL)
    BEGIN
      
        INSERT INTO FeedbackUpdates([StatusId],CreatedOn,CreatedById, FileName,FilePath,RecordsCount,Processed)
        SELECT @StatusId,  GETDATE() AS CreatedOn, @UserId AS CreatedById,'' FileName, '' FilePath,0 RecordsCount,0 Processed
        
        SELECT @Id =  SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        UPDATE T1 SET T1.ModifiedById =@UserId, T1.ModifiedOn = GETDATE(), 
        T1.StatusId = @StatusId FROM FeedbackUpdates T1
        WHERE T1.Id = @Id
    END

    select @Id as Id
END
GO
