 
ALTER   VIEW [dbo].[RegisteredThirdPartyEnumeratorHouseholdsView] AS
SELECT T7.Id, T1.HeaderId,T5.Id AS PartnerId,T5.PartnerName, T3.Id AS HouseholdId,T3.FirstName,T3.MiddleName,T3.LastName,T3.OtherNames,T3.Srn,T3.Address,T3.GpsLongitude,
T3.GpsLatitude,T3.GpsAltitude,T4.StateId,T4.StateCode,T4.[state],T4.DistrictId,T4.DistrictCode,T4.District,T4.RegionId,T4.RegionCode,T4.Region,T4.Community,T4.CommunityId,
T3.IdentityNumber,T3.PhoneNumber/*,T3.MotherFirstName,T3.MotherMiddleName,T3.MotherLastName,T3.MotherOtherNames*/,T3.WelfareScore,
T6.Code AS Status,CONCAT(T8.FirstName,' ',T8.MiddleName,' ',T8.LastName) AS EnumeratorName,T8.Id AS EnumeratorId
 FROM AssignedEnumeratorHouseholds T7
 INNER JOIN ThirdPartySampleDetails T1  ON T7.ThirdPartySampleDetailId=T1.Id
 INNER JOIN  ThirdPartySampleHeaders T2 ON T1.HeaderId = T2.Id
 INNER JOIN  Enumerators T8 ON T7.EnumeratorId = T8.Id
 INNER JOIN Partners T5 ON T2.PartnerId = T5.Id
 INNER JOIN  Households T3 ON T1.HouseholdId = T3.Id
 INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
 INNER JOIN SystemCodeDetailView T6 ON T7.StatusId = T6.Id
 LEFT JOIN ThirdPartyHouseholds T9 ON T7.ThirdPartySampleDetailId = T9.ThirdPartySampleDetailId
 WHERE T9.Id IS NOT NULL
GO



CREATE OR ALTER VIEW [dbo].[EnumeratorHouseholdsView] AS
SELECT  T5.Id AS PartnerId,T5.PartnerName, T3.Id AS HouseholdId,T3.FirstName,T3.MiddleName,T3.LastName,T3.OtherNames,T3.Srn,T3.Address,T3.GpsLongitude,
T3.GpsLatitude,T3.GpsAltitude,T4.StateId,T4.StateCode,T4.[state],T4.DistrictId,T4.DistrictCode,T4.District,T4.RegionId,T4.RegionCode,T4.Region,T4.Community,T4.CommunityId,
T3.IdentityNumber,T3.PhoneNumber/*,T3.MotherFirstName,T3.MotherMiddleName,T3.MotherLastName,T3.MotherOtherNames*/,T3.WelfareScore,
T6.Code AS Status,CONCAT(T8.FirstName,' ',T8.MiddleName,' ',T8.LastName) AS EnumeratorName,T8.Id AS EnumeratorId
, t3.SupervisorId
 FROM  Enumerators T8  
 INNER JOIN Partners T5 ON T8.PartnerId = T5.Id
 INNER JOIN  Households T3 ON T8.Id = T3.EnumeratorId
 INNER JOIN GeoViewCommunity T4 ON T3.CommunityId = T4.CommunityId
 INNER JOIN SystemCodeDetailView T6 ON T3.StatusId = T6.Id
 
GO



CREATE OR ALTER PROC AssignEnumeratorPoint
@EnumeratorId INT,
@UserId VARCHAR(50),
@RegistrationCentreId INT,
@SupervisorId INT,
@RoleId VARCHAR(50)

as BEGIN

IF(@RoleId = 'Supervisor')
BEGIN

UPDATE T1 SET 
    T1.RegistrationCentreId = @RegistrationCentreId, 
    T1.SupervisorId = NULL, 
    ModifiedById=@UserId, 
    ModifiedOn = GETDATE()
FROM Enumerators T1 WHERE T1.Id = @EnumeratorId

END 
ELSE IF (@RoleId = 'Enumerator')
BEGIN
    UPDATE T1 SET 
        T1.RegistrationCentreId = @RegistrationCentreId, 
        T1.SupervisorId = @SupervisorId,
        ModifiedById=@UserId,
        ModifiedOn = GETDATE()
    FROM Enumerators T1 WHERE T1.Id = @EnumeratorId
END
SELECT @EnumeratorId AS Id
END
GO


CREATE OR ALTER PROC UnAssignEnumeratorPoint
@EnumeratorId INT,
@RoleId VARCHAR(50),
@UserId VARCHAR(50)

as 
BEGIN

IF(@RoleId = 'Supervisor')
BEGIN

UPDATE T1 SET 
    T1.SupervisorId = NULL, 
    ModifiedById=@UserId, 
    ModifiedOn = GETDATE()
FROM Enumerators T1 WHERE T1.SupervisorId = @EnumeratorId


END 
 UPDATE T1 SET 
   T1.SupervisorId = NULL, T1.RegistrationCentreId = NULL,
    ModifiedById=@UserId, 
    ModifiedOn = GETDATE()
FROM Enumerators T1 WHERE T1.SupervisorId = @EnumeratorId

SELECT @EnumeratorId AS Id
END
GO

 