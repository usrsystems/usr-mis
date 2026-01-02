
 
create or alter   PROCEDURE [dbo].[GetClassFromTable]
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

CREATE OR ALTER PROC AddEditSelfRegisteredDCTUser
    @InputJson NVARCHAR(max)
AS
BEGIN
    DECLARE  @PendingStatusId INT, @ApprovedStatusId INT, @Id INT
    DECLARE @ErrorMsg NVARCHAR(1000) = ''

    SELECT @PendingStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Pending' and [ParentCode]= 'PartnerStatus'
    SELECT @ApprovedStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Approved' and [ParentCode]= 'PartnerStatus'

    IF(@PendingStatusId IS NULL)
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Status not found, ')

    IF EXISTS( SELECT 1
    FROM SelfRegisteredEnumerators
    WHERE Email = JSON_VALUE(@InputJson, '$.Email'))
 SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Email already exists, ')

    IF EXISTS( SELECT 1
    FROM SelfRegisteredEnumerators
    WHERE IdNumber = JSON_VALUE(@InputJson, '$.IdNumber'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'IdNumber already exists, ')

    IF EXISTS( SELECT 1
    FROM SelfRegisteredEnumerators
    WHERE PhoneNumber = JSON_VALUE(@InputJson, '$.PhoneNumber'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'PhoneNumber already exists, ')

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END


    INSERT INTO SelfRegisteredEnumerators
        (UserTypeId,FirstName,MiddleName,LastName,OtherName,IdNumber,PhoneNumber,Email,SexId,DistrictId,CommunityId,PartnerId,DateOfBirth,Document,StatusId,CreatedOn)
    SELECT UserTypeId, FirstName, MiddleName, LastName, OtherName, IdNumber, PhoneNumber, Email, SexId, DistrictId, CommunityId, PartnerId, DateOfBirth, Document, StatusId, CreatedOn
    FROM (
 SELECT
            JSON_VALUE(@InputJson, '$.UserTypeId') AS UserTypeId,
            JSON_VALUE(@InputJson, '$.FirstName') AS FirstName,
            JSON_VALUE(@InputJson, '$.MiddleName') AS MiddleName,
            JSON_VALUE(@InputJson, '$.LastName') AS LastName,
            JSON_VALUE(@InputJson, '$.OtherName') AS OtherName,
            JSON_VALUE(@InputJson, '$.IdNumber') AS IdNumber,
            JSON_VALUE(@InputJson, '$.PhoneNumber') AS PhoneNumber,
            JSON_VALUE(@InputJson, '$.Email') AS Email,
            JSON_VALUE(@InputJson, '$.SexId') AS SexId,
            JSON_VALUE(@InputJson, '$.StateId') AS StateId,
            JSON_VALUE(@InputJson, '$.RegionId') AS RegionId,
            JSON_VALUE(@InputJson, '$.DistrictId') AS DistrictId,
            JSON_VALUE(@InputJson, '$.CommunityId') AS CommunityId,
            JSON_VALUE(@InputJson, '$.PartnerId') AS PartnerId,
            JSON_VALUE(@InputJson, '$.DateOfBirth') AS DateOfBirth,
            JSON_VALUE(@InputJson, '$.Document') AS Document,
            @PendingStatusId StatusId,
            GETDATE() CreatedOn
 ) T1


    SELECT @Id = SCOPE_IDENTITY()
    SELECT @Id AS Id
END
GO



CREATE OR ALTER PROC ApproveSelfRegisteredDCTUser
    @Id INT,
    @StatusId INT,
    @Notes VARCHAR(500),
    @PasswordHash VARCHAR(500),
    @Password VARCHAR(12),
    @UserId VARCHAR(50),
    @RegistrationCentreId INT

AS
BEGIN
    DECLARE  @PendingStatusId INT, @ApprovedStatusId INT , @ActionStatusId INT, @RejectedStatusId INT,@SupervisorId INT, @NewId int
    DECLARE @Role NVARCHAR(50) = '', @RoleId NVARCHAR(50)
    DECLARE @ErrorMsg NVARCHAR(1000) = ''
    SELECT @Role = t2.Description
    from SelfRegisteredEnumerators T1 INNER JOIN SystemCodeDetails t2 on T1.UserTypeId = t2.Id and T1.id = @Id
    SELECT @SupervisorId = SupervisorId
    FROM RegistrationCentres
    WHERE ID = @RegistrationCentreId
    SELECT @RoleId  = Id
    from AspNetRoles
    where Name = @Role
    SELECT @PendingStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Pending' and [ParentCode]= 'PartnerStatus'
    SELECT @ApprovedStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Approved' and [ParentCode]= 'PartnerStatus'
    SELECT @RejectedStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Rejected' and [ParentCode]= 'PartnerStatus'
    SELECT @ActionStatusId =  Id
    FROM SystemCodeDetailView
    WHERE Id = @StatusId

    IF NOT EXISTS( SELECT top 1
        1
    FROM SelfRegisteredEnumerators T1
    WHERE Id = @Id AND StatusId = @PendingStatusId)
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'The Account is not in Pending status, ')

    IF (@SupervisorId IS NULL and @Role LIKE '%Enumer%')
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'The Registration centre must have a supervisor in order to assign an enumerator, ')

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    if(@ActionStatusId = @ApprovedStatusId)
BEGIN

        INSERT into Enumerators
            (FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive, LockoutEnabled,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,UserTypeId,PartnerId,RoleId)
        SELECT FirstName, MiddleName, LastName, IdNumber, Id Username, PhoneNumber, Email, @PasswordHash, CASE WHEN @Role LIKE '%Super%' THEN 1 ELSE 0 END AS IsSupervisor, NULL LastLoginDate, NULL LastActivityDate, 0 AccessFailedCount, 1 IsActive, 1 LockoutEnabled, 1 IsApproved, GETDATE() ApprovedOn, @UserId ApprovedById, @SupervisorId, @RegistrationCentreId, NULL AccessTypeId, NULL UserId, null ExpiryDate, GETDATE() CreatedOn, @UserId CreatedById, UserTypeId, PartnerId, @RoleId
        FROM SelfRegisteredEnumerators T1
        WHERE Id = @Id AND T1.StatusId = @PendingStatusId
        select @NewId = SCOPE_IDENTITY()

        update T1 SET T1.Username ='1'+REPLICATE('0',5-LEN(CONVERT(varchar(6),T1.ID)))+CONVERT(varchar(5),T1.ID) FROM Enumerators T1 
    WHERE T1.ID = @NewId

        UPDATE  T1 SET T1.ApprovedOn =GETDATE(), T1.ApprovedById = @UserId, T1.StatusId = @ActionStatusId, T1.ApprovalNotes = @Notes FROM SelfRegisteredEnumerators T1
    WHERE Id = @Id

        SELECT @Id AS Id, 'Approved' [Name]

    END
ELSE IF (@ActionStatusId = @RejectedStatusId)
BEGIN
        UPDATE  T1 SET T1.ApprovedOn =GETDATE(), T1.ApprovedById = @UserId, T1.StatusId = @RejectedStatusId, T1.ApprovalNotes = @Notes FROM SelfRegisteredEnumerators T1
    WHERE Id = @Id
        SELECT '1'+REPLICATE('0',5-LEN(CONVERT(varchar(6),@Id)))+CONVERT(varchar(5),@Id) AS Id, 'Rejected' [Name]
    END
END
GO



CREATE OR ALTER PROC AddEditSelfRegisteredPartner
    @InputJson NVARCHAR(max)
AS
BEGIN
    DECLARE  @PendingStatusId INT, @ApprovedStatusId INT, @Id INT
    DECLARE @ErrorMsg NVARCHAR(1000) = ''

    SELECT @PendingStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Pending' and [ParentCode]= 'PartnerStatus'
    SELECT @ApprovedStatusId =  Id
    FROM SystemCodeDetailView
    WHERE [Code] = 'Approved' and [ParentCode]= 'PartnerStatus'

    IF(@PendingStatusId IS NULL)
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Status not found, ')

    IF EXISTS( SELECT 1
    FROM SelfRegisteredPartners
    WHERE Email = JSON_VALUE(@InputJson, '$.Email'))
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Email already exists, ')

    IF EXISTS( SELECT 1
    FROM SelfRegisteredPartners
    WHERE ContactPersonEmail = JSON_VALUE(@InputJson, '$.ContactPersonEmail'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Contact Person Email already exists, ')

    IF EXISTS( SELECT 1
    FROM Partners
    WHERE Email = JSON_VALUE(@InputJson, '$.Email'))
     SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Email already exists, ')

    IF EXISTS( SELECT 1
    FROM Partners
    WHERE ContactPersonEmail = JSON_VALUE(@InputJson, '$.ContactPersonEmail'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Contact Person Email already exists, ')

    IF EXISTS( SELECT 1
    FROM AspNetUsers
    WHERE Email = JSON_VALUE(@InputJson, '$.Email'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Email already exists, ')

    IF EXISTS( SELECT 1
    FROM AspNetUsers
    WHERE Email = JSON_VALUE(@InputJson, '$.ContactPersonEmail'))
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Contact Email already in use by the system, ')

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END


    INSERT INTO SelfRegisteredPartners
        (PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,ContactPersonDesignation,ContactPersonTelephone,ContactPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,DocumentTypeId,DocumentTypeOne,DocumentTypeTwo,Document)

    select PartnerName, PartnerTypeId, RegistrationReasonId, Address, DistrictId, Telephone, Cellphone, Email, ContactPersonName, ContactPersonDesignation, ContactPersonTelephone, ContactPersonEmail, Remarks, @PendingStatusId, StatusChangedById, DateStatusChanged, StatusChangeRemarks, DocumentTypeId, DocumentTypeOne, DocumentTypeTwo, Document
    from
        (
  SELECT *
        FROM OPENJSON(@InputJson)  
WITH (
    ProtectedId int '$.ProtectedId',
    PartnerName NVARCHAR(255) '$.PartnerName',
    PartnerTypeId INT '$.PartnerTypeId',
    RegistrationReasonId INT '$.RegistrationReasonId',
    Address NVARCHAR(500) '$.Address',
    StateId INT '$.StateId',
    RegionId INT '$.RegionId',
    DistrictId INT '$.DistrictId',
    Telephone NVARCHAR(50) '$.Telephone',
    Cellphone NVARCHAR(50) '$.Cellphone',
    Email NVARCHAR(255) '$.Email',
    ContactPersonName NVARCHAR(255) '$.ContactPersonName',
    ContactPersonDesignation NVARCHAR(255) '$.ContactPersonDesignation',
    ContactPersonTelephone NVARCHAR(50) '$.ContactPersonTelephone',
    ContactPersonEmail NVARCHAR(255) '$.ContactPersonEmail',
    Remarks NVARCHAR(500) '$.Remarks',
    StatusChangedById UNIQUEIDENTIFIER '$.StatusChangedById',
    DateStatusChanged DATETIME '$.DateStatusChanged',
    StatusChangeRemarks NVARCHAR(MAX) '$.StatusChangeRemarks',
    IsActive BIT '$.IsActive',
    DocumentTypeId INT '$.DocumentTypeId',
    DocumentTypeOne NVARCHAR(500) '$.DocumentTypeOne',
    DocumentTypeTwo NVARCHAR(500) '$.DocumentTypeTwo',
    Document NVARCHAR(500) '$.Document'
 
)) t1

    SELECT @Id = SCOPE_IDENTITY()

    SELECT @Id AS Id
END
GO

CREATE OR ALTER PROC ApproveSelfRegisteredPartner
    @Id INT,
    @StatusId INT,
    @UserId VARCHAR(50),
    @PartnerDocuments VARCHAR(max),
    @Notes VARCHAR(500)
AS
BEGIN
    DECLARE  @PendingStatusId INT, @ApprovedStatusId INT, @PartnerId INT
    DECLARE @ErrorMsg NVARCHAR(1000) = ''
    SELECT @PendingStatusId =  Id    FROM SystemCodeDetailView    WHERE [Code] = 'Pending' and [ParentCode]= 'PartnerStatus'
    SELECT @ApprovedStatusId =  Id    FROM SystemCodeDetailView    WHERE [Code] = 'Approved' and [ParentCode]= 'PartnerStatus'

    IF(@PendingStatusId IS NULL)
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Status not found, ')

    IF EXISTS( SELECT 1    FROM Partners T1 INNER JOIN SelfRegisteredPartners t2 on (T1.Email = t2.Email OR T1.ContactPersonEmail = T2.Email OR T2.ContactPersonEmail = T1.Email OR T1.ContactPersonEmail = T2.ContactPersonEmail )AND T2.ID = @Id  )
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Email already exists, ')

    IF EXISTS( SELECT 1    FROM Partners T1 INNER JOIN SelfRegisteredPartners t2 on T1.ContactPersonEmail = t2.ContactPersonEmail
    WHERE T2.ID = @Id)
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Contact Person Email already exists, ')

    IF EXISTS( SELECT 1    FROM AspNetUsers t1 INNER JOIN SelfRegisteredPartners t2 on (T1.Email = t2.Email OR T1.Email = T2.ContactPersonEmail ) AND T2.ID = @Id  )
    SELECT @ErrorMsg = CONCAT(@ErrorMsg, 'Contact Email already in use by the system, ')

    IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
        RAISERROR(@ErrorMsg,16,1)
        RETURN
    END

    INSERT INTO Partners(PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,ContactPersonDesignation,ContactPersonTelephone,ContactPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,IsActive,CreatedOn,CreatedById)
    SELECT PartnerName, PartnerTypeId, RegistrationReasonId, Address, DistrictId, Telephone, Cellphone, Email, ContactPersonName, ContactPersonDesignation, ContactPersonTelephone, ContactPersonEmail, Remarks, StatusId, StatusChangedById, DateStatusChanged, @Notes  StatusChangeRemarks, 1 IsActive, CreatedOn, @UserId CreatedById
    FROM SelfRegisteredPartners T1
    WHERE T1.Id = @Id
    SELECT @PartnerId = SCOPE_IDENTITY()

    INSERT INTO PartnerDocuments(PartnerId,DocumentTypeId,FileName,FilePath,CreatedOn,CreatedById)
    SELECT @PartnerId PartnerId, DocumentTypeId, FileName, FilePath, GETDATE() CreatedOn, @UserId CreatedById
    FROM
        (   
        SELECT JSON_VALUE([value], '$.DocumentTypeId') AS DocumentTypeId, JSON_VALUE([value], '$.FileName') AS FileName, JSON_VALUE([value], '$.FilePath') AS FilePath
        FROM OPENJSON(@PartnerDocuments)   
         ) A
    SELECT @PartnerId Id, '' Name
END
  UPDATE T1 SET T1.StatusId = @ApprovedStatusId, T1.ApprovedOn = GETDATE(), T1.ApprovedById = @UserId
  FROM SelfRegisteredPartners T1 WHERE ID = @Id

GO

CREATE OR ALTER PROC StoreDevicePosition
    @InputJson NVARCHAR(max)
AS
BEGIN
    INSERT INTO DevicePositions(DeviceId, EnumeratorId, Longitude, Latitude, Altitude, Accuracy, IsOnline, DeviceTime)
    SELECT T3.ID, T4.Id EnumeratorId , Longitude, Latitude, Altitude, Accuracy, IsOnline, DeviceTime
    FROM (
            SELECT
            JSON_VALUE(@InputJson, '$.SecurityDetails.DeviceSerial') AS DeviceSerial,
            JSON_VALUE(@InputJson, '$.SecurityDetails.UserName') AS UserName ) T1
            CROSS JOIN 
            (
            SELECT
            JSON_VALUE(Position.value, '$.GpsLatitude') AS Latitude,
            JSON_VALUE(Position.value, '$.GpsLongitude') AS Longitude,
            JSON_VALUE(Position.value, '$.GpsAltitude') AS Altitude,
            JSON_VALUE(Position.value, '$.GpsAccuracy') AS Accuracy,
            JSON_VALUE(Position.value, '$.IsOnline') AS IsOnline,
            JSON_VALUE(Position.value, '$.DeviceTime') AS DeviceTime
            FROM OPENJSON(@InputJson, '$.DevicePositions') AS Position
            ) T2
        INNER JOIN Devices T3 on T1.DeviceSerial = T3.SerialNumber
        INNER JOIN Enumerators T4 on T1.UserName = T4.Username
END
GO


CREATE OR ALTER VIEW LatestDevicePositionsView
AS

 WITH LatestPositions AS
(
SELECT 
        T1.Id, 
       T1. DeviceId, 
       T1. EnumeratorId, 
        Longitude, 
        Latitude, 
        Altitude, 
        Accuracy, 
        IsOnline, 
        DeviceTime,
        ROW_NUMBER() OVER (PARTITION BY EnumeratorId ORDER BY DeviceTime DESC) AS RowNum
    FROM DevicePositions T1
)
SELECT T1.*, T2.SerialNumber, T2.Name DeviceName, T2.IsActive IsActiveDevice, T3.FirstName, T3.MiddleName, T3.LastName, T3.IdNumber, T3.Username, T3.PhoneNumber, T3.Email 
FROM LatestPositions T1 
INNER JOIN Devices T2 ON T1.DeviceId = T2.Id
INNER JOIN Enumerators T3 ON T1.EnumeratorId = T3.Id
WHERE RowNum = 1;

GO
 
 
/*
 CREATE OR ALTER PROC LogDataRequest
    @DataRequestCode NVARCHAR(max),
    @UserId VARCHAR(20),
    @RequestType VARCHAR(50)
AS
BEGIN
    INSERT INTO DataRequestLogs(DataRequestCode, UserId, RequestType, RequestDate)
    SELECT @DataRequestCode, @UserId, @RequestType, GETDATE()
END
*/