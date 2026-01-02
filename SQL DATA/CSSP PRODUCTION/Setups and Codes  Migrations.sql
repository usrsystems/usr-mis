USE USEMISLIVE
GO
INSERT INTO USRMISLIVE.DBO.AspNetRoles(Id,[Name],NormalizedName,ConcurrencyStamp,CreatedOn,ReviewedOn)
SELECT distinct T1.Id, [Name], UPPER(T1.NAME), '' ConcurrencyStamp, GETDATE(),GETDATE()
FROM SomaliaUSRTest.DBO.AspNetRoles T1
GO


INSERT INTO USRMISLIVE.DBO.ASPNETUSERS(Id,T1.RoleId,IsLocked,IsActive,IsApproved,ActivityDate,ApprovedOn,LoginDate,NationalIdNo,ExpiryDate,Email,EmailConfirmed,PasswordHash,SecurityStamp,PhoneNumber,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnabled,AccessFailedCount,UserName,FirstName,MiddleName,LastName,LastPasswordChangedDate,LastActivityDate,ConcurrencyStamp,LockoutEnd,NormalizedEmail,NormalizedUserName,CreatedOn,PasswordChangedOn)
SELECT T1.Id,T1.RoleId,T1.IsLocked,T1.IsActive, T1.IsApproved,T1.ActivityDate,T1.ApprovedOn,T1.LoginDate,T1.NationalIdNo, T1.ExpiryDate,Email, EmailConfirmed, PasswordHash, SecurityStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount, UserName, FirstName, MiddleName, LastName, LastPasswordChangedDate, LastActivityDate, NEWID() ConcurrencyStamp, LockoutEnd, UPPER(T1.EMAIL), UPPER(T1.EMAIL) NormalizedUserName,GETDATE(),GETDATE()
FROM SomaliaUSRTest.DBO.ASPNETUSERS T1
GO


INSERT INTO USRMISLIVE.DBO.AspNetUserRoles(UserId,RoleId)
SELECT UserId, RoleId FROM SomaliaUSRTest.DBO.AspNetUserRoles T1
GO


SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodes ON;
INSERT INTO USRMISLIVE.DBO.SystemCodes (Id,Code,Description)
SELECT T1.Id,T1.Code,T1.Description FROM USRMISV3.DBO.SystemCodes T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodes OFF;  
go


SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodeDetails ON;  
INSERT INTO USRMISLIVE.DBO.SystemCodeDetails(SystemCodeId,Code,OrderNo,Description,Id)
SELECT SystemCodeId,Code,OrderNo,Description,Id FROM  USRMISV3.DBO.SystemCodeDetails T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemCodeDetails OFF;  
go


UPDATE T1 SET T1.AccessLevelId = T2.Id FROM USRMISLIVE.DBO.AspNetRoles T1
INNER JOIN USRMISV3.DBO.AspNetRoles T3 ON T1.Id = T3.Id
LEFT JOIN USRMISLIVE.DBO.SYSTemCodeDetailView T2 ON T3.AccessLevelId = T2.Id
WHERE T2.ParentCode = 'AccessLevels' 




SET IDENTITY_INSERT USRMISLIVE.DBO.SystemTasks ON;
INSERT INTO USRMISLIVE.DBO.SystemTasks (Id,ParentId,[Name],[Order])
SELECT Id, ParentId, Name, [Order] FROM USRMISV3.DBO.SystemTasks  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemTasks OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.States ON;  
INSERT INTO USRMISLIVE.DBO.States(Id,Code,Name,CreatedOn)
SELECT T1.Id,T1.Code,T1.Name,GetDate() FROM  SomaliaUSRTest.DBO.States T1
SET IDENTITY_INSERT USRMISLIVE.DBO.States OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Regions ON;  
INSERT INTO USRMISLIVE.DBO.Regions(Id,Code,[Name],OtherName,StateId,CreatedOn)
SELECT T1.Id,Code,[Name],OtherName,StateId,GetDate() FROM  SomaliaUSRTest.DBO.Regions T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Regions OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Districts ON;  
INSERT INTO USRMISLIVE.DBO.Districts(Id,Code,[Name],OtherName,RegionId)
SELECT T1.Id,Code,[Name],OtherName,RegionId FROM  SomaliaUSRTest.DBO.Districts T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Districts OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Communities ON;  
INSERT INTO USRMISLIVE.DBO.Communities(Id,Code,[Name],DesignationId,DistrictId,CreatedOn,CreatedById)
SELECT T1.Id,Code,[Name],DesignationId,DistrictId ,GetDate(),CreatedById FROM  SomaliaUSRTest.DBO.Communities T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Communities OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.DataSharingMatrices ON;  
INSERT INTO USRMISLIVE.DBO.DataSharingMatrices(Id,PartnerTypeId,DataRequestTypeId,CreatedOn,CreatedById)
SELECT T1.Id,PartnerTypeId,DataRequestTypeId ,GetDate(),CreatedById FROM  USRMISV3.DBO.DataSharingMatrices T1
SET IDENTITY_INSERT USRMISLIVE.DBO.DataSharingMatrices OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.GrievanceCategories ON;  
INSERT INTO USRMISLIVE.DBO.GrievanceCategories(Id,Name,SLA,CreatedOn,CreatedById,Code,UrgencyId)
SELECT T1.Id,T1.Name,SLA,GetDate(),CreatedById,Code,UrgencyId FROM  USRMISV3.DBO.GrievanceCategories T1
SET IDENTITY_INSERT USRMISLIVE.DBO.GrievanceCategories OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.HWSConstants ON;  
INSERT INTO USRMISLIVE.DBO.HWSConstants(Id,Name,PMTParameterId,CreatedOn,CreatedById)
SELECT T1.Id,T1.Name,PMTParameterId,GetDate(),CreatedById FROM  USRMISV3.DBO.HWSConstants T1
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSConstants OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.HWSWeights ON;  
INSERT INTO USRMISLIVE.DBO.HWSWeights(Id,HWSConstantId,CategoryId,Weight)
SELECT T1.Id,T1.HWSConstantId,CategoryId,Weight FROM  USRMISV3.DBO.HWSWeights T1
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSWeights OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.HWSScores ON;  
INSERT INTO USRMISLIVE.DBO.HWSScores(Id,HWSConstantId,HouseholdId,Score)
SELECT T1.Id,T1.HWSConstantId,T1.HouseholdId,T1.Score FROM  SomaliaUSRTest.DBO.HWSScores T1
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSScores OFF;  
go

SET IDENTITY_INSERT USRMISLIVE.DBO.SmsTemplates ON;  
INSERT INTO USRMISLIVE.DBO.SmsTemplates(Id,CategoryId,Code,Template,PlaceholderKeys)
SELECT T1.Id,T1.CategoryId,T1.Code,T1.Template,T1.PlaceholderKeys FROM  USRMISV3.DBO.SmsTemplates T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SmsTemplates OFF;  
go

INSERT INTO USRMISLIVE.DBO.RoleProfiles(TaskId,RoleId)
SELECT T1.TaskId,T1.RoleId FROM  SomaliaUSRTest.DBO.RoleProfiles T1
go

--INSERT INTO USRMISLIVE.DBO.RoleProfiles(TaskId,RoleId)
--SELECT T1.TaskId,T1.RoleId FROM  USRMISV3.DBO.RoleProfiles T1 WHERE RoleId = 'cd7b41da-22bc-4c90-bef4-10a48e884dc6'
--go


SET IDENTITY_INSERT USRMISLIVE.DBO.SystemSettings ON; 
INSERT INTO USRMISLIVE.DBO.SystemSettings(Id,[key],[Value],MaxValue,MinValue)
SELECT T1.Id,T1.[key],T1.[Value],T1.MaxValue,T1.MinValue FROM  USRMISV3.DBO.SystemSettings T1
SET IDENTITY_INSERT USRMISLIVE.DBO.SystemSettings OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Partners ON; 
INSERT INTO USRMISLIVE.DBO.Partners(Id,PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,ContactPersonDesignation,ContactPersonTelephone,ContactPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,IsActive,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT Id,PartnerName,PartnerTypeId,RegistrationReasonId,Address,DistrictId,Telephone,Cellphone,Email,ContactPersonName,ContactPersonDesignation,ContactPersonTelephone,ContactPersonEmail,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,IsActive,CreatedOn,CreatedById,ModifiedOn,ModifiedById FROM  SomaliaUSRTest.DBO.Partners  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Partners OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerUsers ON; 
INSERT INTO USRMISLIVE.DBO.PartnerUsers(Id,PartnerId,UserId,IsAdmin,IsActive,FirstName,MiddleName,Surname,Email,Telephone)
SELECT Id,PartnerId,UserId,IsAdmin,IsActive,FirstName,MiddleName,Surname,Email,Telephone FROM  SomaliaUSRTest.DBO.PartnerUsers  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerUsers OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerDocuments ON; 
INSERT INTO USRMISLIVE.DBO.PartnerDocuments(Id,PartnerId,DocumentTypeId,FileName,FilePath,CreatedOn,CreatedById)
SELECT Id,PartnerId,DocumentTypeId,FileName,FilePath,CreatedOn,CreatedById FROM  SomaliaUSRTest.DBO.PartnerDocuments  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerDocuments OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerProgrammes ON; 
INSERT INTO USRMISLIVE.DBO.PartnerProgrammes(Id,Code,Name,BeneficiaryTypeId,BenefitTypeId,ExitReasonId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,PaymentFrequencyId,PartnerId)
SELECT Id,Code,Name,BeneficiaryTypeId,BenefitTypeId,ExitReasonId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,PaymentFrequencyId,PartnerId FROM  SomaliaUSRTest.DBO.PartnerProgrammes  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerProgrammes OFF; 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestHouseholds ON; 
INSERT INTO USRMISLIVE.DBO.DataRequestHouseholds(Id,HouseholdId,DataRequestId)
SELECT Id,HouseholdId,DataRequestId FROM  SomaliaUSRTest.DBO.DataRequestHouseholds  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestHouseholds OFF; 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationPeriods ON; 
INSERT INTO USRMISLIVE.DBO.RegistrationPeriods(Id,Name,StartDate,EndDate,EffectiveDate,StatusId,RegistrationPoints,Target,Notes,CreatedOn,CreatedById,ModifiedOn,ModifiedById,AverageTimeId)
SELECT Id,Name,StartDate,EndDate,EffectiveDate,StatusId,RegistrationPoints,Target,Notes,CreatedOn,CreatedById,ModifiedOn,ModifiedById,AverageTimeId FROM  USRMISV3.DBO.RegistrationPeriods  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationPeriods OFF; 
go


SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationCentres ON;
INSERT INTO USRMISLIVE.DBO.RegistrationCentres
        (Id,Code,Name,SupervisorId,StateId,DistrictId,IsActive,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT Id, Code, Name, SupervisorId, StateId, DistrictId, IsActive, CreatedOn, CreatedById, ModifiedOn, ModifiedById
FROM SomaliaUSRTest.DBO.RegistrationCentres  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationCentres OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Enumerators ON;
INSERT INTO USRMISLIVE.DBO.Enumerators (Id,FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive,DeactivatedById,DeactivatedOn,PasswordChangedOn,LockoutEnabled,LockoutEndDateUtc,SecurityStamp,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RoleId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT Id,FirstName,MiddleName,LastName,IdNumber,Username,PhoneNumber,Email,PasswordHash,IsSupervisor,LastLoginDate,LastActivityDate,AccessFailedCount,IsActive,DeactivatedById,DeactivatedOn,PasswordChangedOn,LockoutEnabled,LockoutEndDateUtc,SecurityStamp,IsApproved,ApprovedOn,ApprovedById,SupervisorId,RoleId,RegistrationCentreId,AccessTypeId,UserId,ExpiryDate,CreatedOn,CreatedById,ModifiedOn,ModifiedById
FROM SomaliaUSRTest.DBO.Enumerators  T1
SET IDENTITY_INSERT USRMISLIVE.DBO.Enumerators OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Devices ON;
INSERT INTO USRPRELIVE.DBO.Devices (Id,SerialNumber,Name,TypeId,Number,IsActive,BluetoothAddress,Remarks,Blacklisted,CreatedOn,CreatedById,ModifiedOn,ModifiedById)
SELECT Id,SerialNumber,Name,TypeId,Number,IsActive,BluetoothAddress,Remarks,Blacklisted,CreatedOn,CreatedById,ModifiedOn,ModifiedById
FROM SomaliaUSRTest.DBO.Devices  T1
SET IDENTITY_INSERT USRPRELIVE.DBO.Devices OFF; 
go

SET IDENTITY_INSERT USRMISLIVE.DBO.Households ON;
INSERT INTO USRPRELIVE.dbo.Households(Id,Srn,RegistrationPeriodId,RegistrationCentreId,DistrictId,CommunityId,IdentityTypeId,OtherIdentityType,ApplicantId,IdentityNumber,FirstName,MiddleName,LastName,OtherNames,IsApplicantHeadId,PhoneNumber,PhoneOwnershipId,OtherPhoneNumber,Address,GpsLongitude,GpsLatitude,SurveyConsentedId,SurveyLocation,SurveyDate,IsActive,StatusId,RejectionReasonId,OtherRejectionReason,ApprovalNotes,EnumeratorComments,SupervisorComments,EnumeratorId,TypeId,MembersCount,FailedCount,RegistrationTimeSpan,Consent,ConsentWithdrawn,ConsentWithdrawnOn,IdentificationPhoto,WelfareScore,RefId,ScopeHouseholdId,DuplicateReasonId,IsApplicantHHMemberId,ApplicantRelationshipId,HasAlternatePhoneId,AlternatePhoneOwnershipId,ResideInCommunityId,CommunityResidenceDurationId,ProgrammeRecipientType,ScopeId,PmtCategoryId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,ApprovedOn,ApprovedById,AppBuild,AppVersion,DeviceId,SupervisedOn,SupervisorId,CRFVersion,Phase,GpsAltitude)
SELECT Id, Srn, RegistrationPeriodId, RegistrationCentreId, DistrictId, CommunityId, CASE WHEN IdentityTypeId IS NOT NULL THEN 1 END, CASE WHEN OtherIdentityType IS NOT NULL THEN 1 END, ApplicantId, IdentityNumber, FirstName, MiddleName, LastName, OtherNames, CASE WHEN IsApplicantHeadId IS NOT NULL THEN 1 END, PhoneNumber, CASE WHEN PhoneOwnershipId IS NOT NULL THEN 1 END, OtherPhoneNumber, Address, GpsLongitude, GpsLatitude, CASE WHEN SurveyConsentedId IS NOT NULL THEN 1 END, SurveyLocation, SurveyDate, IsActive,StatusId, RejectionReasonId, OtherRejectionReason, ApprovalNotes, EnumeratorComments, SupervisorComments, EnumeratorId, TypeId, MembersCount, FailedCount, RegistrationTimeSpan, Consent, ConsentWithdrawn, ConsentWithdrawnOn, IdentificationPhoto, WelfareScore, RefId, ScopeHouseholdId, DuplicateReasonId, CASE WHEN IsApplicantHHMemberId IS NOT NULL THEN 1 END, CASE WHEN ApplicantRelationship IS NOT NULL THEN 1 END, CASE WHEN HasAlternatePhoneId IS NOT NULL THEN 1 END, CASE WHEN AlternatePhoneOwnershipId IS NOT NULL THEN 1 END, CASE WHEN ResideInCommunityId IS NOT NULL THEN 1 END, CASE WHEN CommunityResidenceDurationId IS NOT NULL THEN 1 END, ProgrammeRecipientType, ScopeId, CASE WHEN PmtCategoryId IS NOT NULL THEN 1 END, CreatedOn, CreatedById, ModifiedOn, ModifiedById, ApprovedOn, ApprovedById, AppBuild, AppVersion, DeviceId, SupervisedOn, SupervisorId, CRFVersion, Phase, GpsAltitude
FROM SomaliaUSRTest.dbo.Households
SET IDENTITY_INSERT USRPRELIVE.DBO.Households OFF; 
go