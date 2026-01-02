
 

 CREATE   PROC [dbo].[ApproveSelfRegisteredDCTUser]
    @Id INT,
    @StatusId INT,
    @Notes VARCHAR(500),
    @PasswordHash VARCHAR(500),
    @Password VARCHAR(12),
    @UserId VARCHAR(50),
    @ExpiryDate DATETIME,
    @RegistrationCentreId INT
    
AS
BEGIN
    DECLARE  @PendingStatusId INT, @ApprovedStatusId INT , @ActionStatusId INT, @RejectedStatusId INT,@SupervisorId INT, @NewId int
    DECLARE @Role NVARCHAR(50) = '', @RoleId NVARCHAR(50)
    DECLARE @ErrorMsg NVARCHAR(1000) = ''
    SELECT @Role = t2.Description from  SelfRegisteredEnumerators T1     INNER JOIN SystemCodeDetails t2 on T1.UserTypeId = t2.Id and T1.id = @Id
    SELECT @SupervisorId = SupervisorId FROM RegistrationCentres WHERE ID = @RegistrationCentreId 
    SELECT @RoleId  = Id from AspNetRoles where Name = @Role
    SELECT @PendingStatusId =  Id    FROM SystemCodeDetailView    WHERE [Code] = 'Pending' and [ParentCode]= 'PartnerStatus'
    SELECT @ApprovedStatusId =  Id    FROM SystemCodeDetailView    WHERE [Code] = 'Approved' and [ParentCode]= 'PartnerStatus'
    SELECT @RejectedStatusId =  Id    FROM SystemCodeDetailView    WHERE [Code] = 'Rejected' and [ParentCode]= 'PartnerStatus'
    SELECT @ActionStatusId =  Id    FROM SystemCodeDetailView    WHERE Id = @StatusId

 IF NOT EXISTS( SELECT top 1 1    FROM SelfRegisteredEnumerators T1    WHERE Id = @Id AND StatusId = @PendingStatusId)
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'The Account is not in Pending status, ')

 IF (@SupervisorId IS NULL and @Role LIKE '%Enumer%' and @ActionStatusId = @ApprovedStatusId)
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Please select a supervisor, ')

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

if(@ActionStatusId = @ApprovedStatusId)
BEGIN

    INSERT into Enumerators (FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive, LockoutEnabled,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,UserTypeId,PartnerId,RoleId,DateOfBirth)
    SELECT  FirstName,MiddleName,LastName,IdNumber,Id Username,PhoneNumber,Email,@PasswordHash,CASE WHEN @Role LIKE '%Super%' THEN 1 ELSE 0 END AS IsSupervisor,NULL LastLoginDate,NULL LastActivityDate,0 AccessFailedCount,1 IsActive, 1 LockoutEnabled,1 IsApproved,GETDATE() ApprovedOn, @UserId ApprovedById,@SupervisorId,@RegistrationCentreId,NULL AccessTypeId, NULL UserId, @ExpiryDate AS ExpiryDate, GETDATE() CreatedOn, @UserId CreatedById,UserTypeId,PartnerId,@RoleId,DateOfBirth
    FROM  SelfRegisteredEnumerators T1 WHERE Id = @Id AND T1.StatusId = @PendingStatusId
   
    select @NewId = SCOPE_IDENTITY()

    update T1 SET T1.Username ='1'+REPLICATE('0',5-LEN(CONVERT(varchar(6),T1.ID)))+CONVERT(varchar(5),T1.ID),
    T1.IsApproved=1,T1.ApprovedOn =GETDATE(), T1.ApprovedById = @UserId FROM Enumerators T1 
    WHERE T1.ID = @NewId

    UPDATE  T1 SET T1.ApprovedOn =GETDATE(), T1.ApprovedById = @UserId, T1.StatusId = @ActionStatusId, T1.ApprovalNotes = @Notes FROM SelfRegisteredEnumerators T1
    WHERE Id = @Id

  if(@Role LIKE '%Super%') --update registration centre to have the supervisor
        BEGIN
          UPDATE  T1 SET T1.SupervisorId = @NewId FROM RegistrationCentres T1 WHERE Id = @RegistrationCentreId
  END

 SELECT  Username AS Id, 'Approved' [Name] from Enumerators T1 WHERE Id = @NewId

END
ELSE IF (@ActionStatusId = @RejectedStatusId)
BEGIN
 UPDATE  T1 SET 
    T1.ApprovedOn = GETDATE(),
    T1.ApprovedById = @UserId,
    T1.StatusId = @RejectedStatusId,
    T1.ApprovalNotes = @Notes,
    T1.Email = CONCAT(T1.Email, '_rejected')
FROM SelfRegisteredEnumerators T1
WHERE Id = @Id

SELECT Id, 'Rejected' [Name] from SelfRegisteredEnumerators T1 WHERE Id = @Id
END
END
