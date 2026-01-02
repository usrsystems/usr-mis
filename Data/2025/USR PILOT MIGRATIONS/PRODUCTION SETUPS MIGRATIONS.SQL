USE USRMISLIVE
GO
INSERT INTO USRMISLIVE.DBO.AspNetRoles(Id,[Name],NormalizedName,ConcurrencyStamp,CreatedOn,ReviewedOn)
SELECT distinct T1.Id, [Name], UPPER(T1.NAME), '' ConcurrencyStamp, GETDATE(),GETDATE()
FROM USRMISTEST.DBO.AspNetRoles T1
GO




INSERT INTO USRMISLIVE.DBO.ASPNETUSERS(Id,T1.RoleId,IsLocked,IsActive,IsApproved,ActivityDate,ApprovedOn,LoginDate,NationalIdNo,ExpiryDate,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnabled,AccessFailedCount,UserName,FirstName,MiddleName,LastName,LastPasswordChangedDate,LastActivityDate,ConcurrencyStamp,LockoutEnd,NormalizedEmail,NormalizedUserName,CreatedOn,PasswordChangedOn)
SELECT T1.Id,T1.RoleId,T1.IsLocked,T1.IsActive, T1.IsApproved,T1.ActivityDate,T1.ApprovedOn,T1.LoginDate,T1.NationalIdNo, T1.ExpiryDate,Email, EmailConfirmed, PasswordHash, SecurityStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount, UserName, FirstName, MiddleName, LastName, LastPasswordChangedDate, LastActivityDate, NEWID() ConcurrencyStamp, LockoutEnd, UPPER(T1.EMAIL), UPPER(T1.EMAIL) NormalizedUserName,GETDATE(),GETDATE()
FROM USRMISTEST.DBO.ASPNETUSERS T1 WHERE Id ='8027e130-c299-443a-8fd6-5da19f9b60ad'
GO




INSERT INTO USRMISLIVE.DBO.AspNetUserRoles(UserId,RoleId)
SELECT UserId, RoleId FROM USRMISTEST.DBO.AspNetUserRoles T1 where UserId ='8027e130-c299-443a-8fd6-5da19f9b60ad'
GO




SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodes ON;
INSERT INTO USRMISLIVE.DBO.SystemCodes (Id,Code,Description)
SELECT T1.Id,T1.Code,T1.Description FROM USRMISTEST.DBO.SystemCodes T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodes OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodeDetails ON;  
INSERT INTO USRMISLIVE.DBO.SystemCodeDetails(SystemCodeId,Code,OrderNo,Description,Id)
SELECT SystemCodeId,Code,OrderNo,Description,Id FROM  USRMISTEST.DBO.SystemCodeDetails T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodeDetails OFF;  
go





UPDATE T1 SET T1.AccessLevelId = T2.Id FROM USRMISLIVE.DBO.AspNetRoles T1
INNER JOIN USRMISTEST.DBO.AspNetRoles T3 ON T1.Id = T3.Id
LEFT JOIN USRMISLIVE.DBO.SYSTemCodeDetailView T2 ON T3.AccessLevelId = T2.Id
WHERE T2.ParentCode = 'AccessLevels' 





SET IDENTITY_INSERT USRMISLIVE.DBO.SystemTasks ON;
INSERT INTO USRMISLIVE.DBO.SystemTasks (Id,ParentId,[Name],[Order])
SELECT Id, ParentId, Name, [Order] FROM USRMISTEST.DBO.SystemTasks  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemTasks OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.States ON;  
INSERT INTO USRMISLIVE.DBO.States(Id,Code,Name,CreatedOn)
SELECT T1.Id,T1.Code,T1.Name,GetDate() FROM  USRMISTEST.DBO.States T1
SET IDENTITY_INSERT USRMISLIVE.DBO.States OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.Regions ON;  
INSERT INTO USRMISLIVE.DBO.Regions(Id,Code,[Name],OtherName,StateId,CreatedOn)
SELECT T1.Id,Code,[Name],OtherName,StateId,GetDate() FROM  USRMISTEST.DBO.Regions T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Regions OFF;  
go





SET IDENTITY_INSERT USRMISLIVE.DBO.Districts ON;  
INSERT INTO USRMISLIVE.DBO.Districts(Id,Code,[Name],OtherName,RegionId)
SELECT T1.Id,Code,[Name],OtherName,RegionId FROM  USRMISTEST.DBO.Districts T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Districts OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.Communities ON;  
INSERT INTO USRMISLIVE.DBO.Communities(Id,Code,[Name],DesignationId,DistrictId,CreatedOn,CreatedById)
SELECT T1.Id,Code,[Name],DesignationId,DistrictId ,GetDate(),CreatedById FROM  USRMISTEST.DBO.Communities T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Communities OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.DataSharingMatrices ON;  
INSERT INTO USRMISLIVE.DBO.DataSharingMatrices(Id,PartnerTypeId,DataRequestTypeId,CreatedOn,CreatedById)
SELECT T1.Id,PartnerTypeId,DataRequestTypeId ,GetDate(),CreatedById FROM  USRMISTEST.DBO.DataSharingMatrices T1
SET IDENTITY_INSERT USRMISLIVE.DBO.DataSharingMatrices OFF;  
go




SET IDENTITY_INSERT USRMISLIVE.DBO.GrievanceCategories ON;  
INSERT INTO USRMISLIVE.DBO.GrievanceCategories(Id,Name,SLA,CreatedOn,CreatedById,Code,UrgencyId)
SELECT T1.Id,T1.Name,SLA,GetDate(),CreatedById,Code,UrgencyId FROM  USRMISTEST.DBO.GrievanceCategories T1
SET IDENTITY_INSERT USRMISLIVE.DBO.GrievanceCategories OFF;  
go



SET IDENTITY_INSERT USRMISLIVE.DBO.HWSConstants ON;  
INSERT INTO USRMISLIVE.DBO.HWSConstants(Id,Name,PMTParameterId,CreatedOn,CreatedById)
SELECT T1.Id,T1.Name,PMTParameterId,GetDate(),CreatedById FROM  USRMISTEST.DBO.HWSConstants T1
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSConstants OFF;  
go



SET IDENTITY_INSERT USRMISLIVE.DBO.HWSWeights ON;  
INSERT INTO USRMISLIVE.DBO.HWSWeights(Id,HWSConstantId,CategoryId,Weight)
SELECT T1.Id,T1.HWSConstantId,CategoryId,Weight FROM  USRMISTEST.DBO.HWSWeights T1
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSWeights OFF;  
go


SET IDENTITY_INSERT USRMISLIVE.DBO.SmsTemplates ON;  
INSERT INTO USRMISLIVE.DBO.SmsTemplates(Id,CategoryId,Code,Template,PlaceholderKeys)
SELECT T1.Id,T1.CategoryId,T1.Code,T1.Template,T1.PlaceholderKeys FROM  USRMISTEST.DBO.SmsTemplates T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SmsTemplates OFF;  
go


INSERT INTO USRMISLIVE.DBO.RoleProfiles(TaskId,RoleId)
SELECT T1.TaskId,T1.RoleId FROM  USRMISTEST.DBO.RoleProfiles T1
INNER JOIN AspNetRoles T2 ON T1.RoleId = T2.Id 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.SystemSettings ON; 
INSERT INTO USRMISLIVE.DBO.SystemSettings(Id,[key],[Value],MaxValue,MinValue)
SELECT T1.Id,T1.[key],T1.[Value],T1.MaxValue,T1.MinValue FROM  USRMISTEST.DBO.SystemSettings T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemSettings OFF; 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.Partners ON; 
INSERT INTO USRMISLIVE.DBO.Partners(PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,FocalPersonDesignation,FocalPersonTelephone,FocalPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,IsActive,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,FocalPersonDesignation,FocalPersonTelephone,FocalPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,IsActive,CreatedOn,CreatedById,ModifiedOn,ModifiedById FROM  USRMISTEST.DBO.Partners  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Partners OFF; 
go



SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerUsers ON; 
INSERT INTO USRMISLIVE.DBO.PartnerUsers(Id,PartnerId,UserId,IsAdmin,IsActive,FirstName,SecondName,ThirdName,FourthName,Email,Telephone)
SELECT Id,PartnerId,UserId,IsAdmin,IsActive,FirstName,SecondName,ThirdName,FourthName,Email,Telephone FROM  USRMISTEST.DBO.PartnerUsers  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerUsers OFF; 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.Enumerators ON;
INSERT INTO USRMISLIVE.DBO.Enumerators (Id,FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive,DeactivatedById,DeactivatedOn,PasswordChangedOn,LockoutEnabled,LockoutEndDateUtc,SecurityStamp,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RoleId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT Id,FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive,DeactivatedById,DeactivatedOn,PasswordChangedOn,LockoutEnabled,LockoutEndDateUtc,SecurityStamp,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RoleId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,ModifiedOn,ModifiedById
FROM USRMISTEST.DBO.Enumerators T1 WHERE T1.Id  NOT IN (85,86,90,91,92,87,88,122,123,124,125,126,127,112,113,114,115,116,117,118)
SET IDENTITY_INSERT USRMISLIVE.DBO.Enumerators OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Devices ON;
INSERT INTO USRMISLIVE.DBO.Devices (Id,SerialNumber,Name,TypeId,Number,IsActive,BluetoothAddress,Remarks,Blacklisted,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT DISTINCT Id,SerialNumber,Name,TypeId,Number,IsActive,BluetoothAddress,Remarks,Blacklisted,CreatedOn,CreatedById,ModifiedOn,ModifiedById
FROM USRMISTEST.DBO.Devices  T1 WHERE  T1.Id NOT IN (401,400,402)
SET IDENTITY_INSERT USRMISLIVE.DBO.Devices OFF; 
go



SET IDENTITY_INSERT USRMISLIVE.DBO.EnumeratorDevices ON;
INSERT INTO USRMISLIVE.DBO.EnumeratorDevices (Id,EnumeratorId,DeviceId,IssuedOn,ToBeReturnedOn,ReturnedOn,Remarks,StatusId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,ReceivedById,ReasonId)
SELECT Id,EnumeratorId,DeviceId,IssuedOn,ToBeReturnedOn,ReturnedOn,Remarks,StatusId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,ReceivedById,ReasonId
FROM USRMISTEST.DBO.EnumeratorDevices T1 
SET IDENTITY_INSERT USRMISLIVE.DBO.EnumeratorDevices OFF; 
go