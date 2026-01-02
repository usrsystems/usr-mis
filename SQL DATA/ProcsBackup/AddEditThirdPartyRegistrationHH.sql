

CREATE    PROC [dbo].[AddEditThirdPartyRegistrationHH]
        @HouseHoldJson NVARCHAR(max)
AS
BEGIN
        DECLARE @ErrorMsg VARCHAR(256)
        DECLARE @SysCode VARCHAR(50)
        DECLARE @SysDetailCode VARCHAR(50)
        DECLARE @SystemCodeDetailId int
        DECLARE @EnumeratorDeviceId  INT
        DECLARE @EnumeratorId INT
        DECLARE @DeviceSerialNumber  VARCHAR(36)
        DECLARE @AppVersion  VARCHAR(10)
        DECLARE @AppBuild  VARCHAR(10)
        DECLARE @HouseholdMemberUniqueId  VARCHAR(50)
        DECLARE @Id INT, @MemberId INT
        DECLARE @StatusId INT
        DECLARE @AwaitingEnumeratorRegistrationStatusId INT
        DECLARE @AwaitingSupervisorReviewStatusId INT
        DECLARE @RejectedStatusId INT
        DECLARE @PendingVerificationStatusId INT
        DECLARE @AwaitingReviewStatusId INT
        DECLARE @RejectedHouseholdStatusId INT
        DECLARE @ApplicantId INT, @ApplicantSerialNumber VARCHAR(50)
        DECLARE @UniqueId VARCHAR(150),@IdentityNumber VARCHAR(50)
        DECLARE @SRNNumber VARCHAR(50)
        DECLARE @RegistrationPeriodId INT, @RegistrationCentreId INT,@DeviceId INT
        DECLARE @CommunityId INT,@RegistrationPointId INT,@HouseholdTypeId INT
        DECLARE @ThirdPartySampleDetailId INT,@HeaderId INT
        DECLARE @RegisteredStatusId INT

        SET @SysCode='HRS'
        SET @SysDetailCode='SPR'
        SELECT @AwaitingSupervisorReviewStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

        SET @SysCode='ThirdPartySampleStatus'
        SET @SysDetailCode='Registered'
        SELECT @RegisteredStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode
        

        SET @SysCode='HRS'
        SET @SysDetailCode='Pending'
        SELECT @PendingVerificationStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode


        SET @SysCode='HRS'
        SET @SysDetailCode='AER'
        SELECT @AwaitingEnumeratorRegistrationStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

        SET @SysCode='HRS'
        SET @SysDetailCode='AR'
        SELECT @AwaitingReviewStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

        SET @SysCode='HRS'
        SET @SysDetailCode='RPR'
        SELECT @RejectedHouseholdStatusId = T1.Id
        FROM SystemCodeDetailView T1
        WHERE T1.ParentCode=@SysCode AND T1.Code=@SysDetailCode

        -- Parse JSON and set variables
        SELECT  @UniqueId = UniqueId, 
                @RegistrationCentreId = RegistrationCentreId,
                @EnumerationAreaId = EnumerationAreaId,
                @EnumeratorId = EnumeratorId ,
                @CommunityId = CommunityId,
                @HouseholdTypeId = HouseholdTypeId,
                @ApplicantId = ApplicantId,
                @IdentityNumber = IdentityNumber,
                @DeviceSerialNumber = DeviceSerialNumber,
                @SRNNumber = SRNNumber,
                @AppVersion = AppVersion,
                @AppBuild = AppBuild,
                @PhoneNumber = PhoneNumber,
                @ThirdPartySampleDetailId = ThirdPartySampleDetailId,
                @HeaderId = HeaderId
          FROM OPENJSON(@HouseHoldJson) WITH 
          (
            UniqueId VARCHAR(50) '$.UniqueId',
            RegistrationCentreId INT '$.RegistrationCentreId',
            EnumerationAreaId INT '$.EnumerationAreaId',
            EnumeratorId INT '$.EnumeratorId',
            CommunityId INT '$.CommunityId',
            DeviceSerialNumber VARCHAR(36) '$.SecurityDetails.DeviceSerial',
            RegistrationPointId INT '$.RegistrationPointId',
            HouseholdTypeId INT '$.TypeId',
            ApplicantId  INT '$.ApplicantId',
            PhoneNumber VARCHAR(50) '$.PhoneNumber',
            ThirdPartySampleDetailId  INT '$.ThirdPartySampleDetailId',
            HeaderId  INT '$.HeaderId',
            IdentityNumber VARCHAR(50) '$.IdentityNumber',
            SRNNumber VARCHAR(50) '$.Srn',
            AppBuild VARCHAR (10) '$.SecurityDetails.DeviceInfo.AppBuild',
            AppVersion VARCHAR (10) '$.SecurityDetails.DeviceInfo.AppVersion'
        )



        IF NOT EXISTS(SELECT 1
        FROM Enumerators
        WHERE Id = @EnumeratorId AND IsActive = 1)
	SET @ErrorMsg='Enumerator with the specified UserName does not exist or is inactive. Please contact your supervisor for assistance.'


        IF NOT EXISTS(SELECT 1
        FROM Communities
        WHERE Id = @CommunityId )
	SET @ErrorMsg='The selected community does not exist. Please contact your supervisor for assistance.'


--        IF EXISTS(SELECT 1
--        FROM ThirdPartyHouseholds
--        WHERE Srn = @SRNNumber )
--	SET @ErrorMsg='The household with the specified SRN Number already exists. Please contact your supervisor for assistance.'
--
--
--        IF NOT EXISTS(SELECT 1
--        FROM Devices T1
--        INNER JOIN EnumeratorDevices T2 ON T1.Id = T2.DeviceId
--        WHERE T1.SerialNumber = @DeviceSerialNumber
--        AND T1.IsActive = 1 
--        AND T2.EnumeratorId = @EnumeratorId 
--        AND T2.ToBeReturnedOn >= GETDATE())
--	SET @ErrorMsg='The device used to register the household is not assigned to the Enumerator or the device is inactive. Please contact your supervisor for assistance.'



        SELECT @DeviceId = T1.Id
        FROM Devices T1
        WHERE T1.SerialNumber = @DeviceSerialNumber AND T1.IsActive = 1

        IF ISNULL(@ErrorMsg,'')<>''
	BEGIN
         RAISERROR(@ErrorMsg,16,1)
         RETURN
        END

        BEGIN TRAN

        IF  EXISTS(SELECT 1
        FROM ThirdPartyHouseholds
        WHERE UniqueId= @UniqueId 
        AND IdentityNumber=@IdentityNumber 
        AND EnumeratorId= @EnumeratorId 
        AND ThirdPartySampleDetailId = @ThirdPartySampleDetailId
        AND TypeId=@HouseholdTypeId)
	BEGIN

        UPDATE T0 SET
        T0.UniqueId = T1.UniqueId,
        T0.Consent =1,
        T0.Srn =T1.Srn,
        T0.RegistrationPeriodId = T1.RegistrationPeriodId,
        T0.RegistrationCentreId = T1.RegistrationCentreId,
        T0.IdentityTypeId = T1.IdentityTypeId,
        T0.IdentityNumber = T1.IdentityNumber,
        T0.IsApplicantHeadId = T1.IsApplicantHeadId,
        T0.PhoneNumber = T1.PhoneNumber,
        T0.OtherPhoneNumber = T1.OtherPhoneNumber,
        T0.PhoneOwnershipId = T1.PhoneOwnershipId,
        T0.Address = T1.Address,
        T0.GpsLongitude = T1.GpsLongitude,
        T0.GpsLatitude = T1.GpsLatitude,
        T0.GpsAltitude = T1.GpsAltitude,
        T0.SurveyConsentedId = T1.SurveyConsentedId,
        T0.DistrictId = T1.DistrictId,
        T0.CommunityId = T1.CommunityId,
        T0.SurveyLocation = T1.SurveyLocation,
        T0.SurveyDate = T1.SurveyDate,
        T0.StatusId = @AwaitingSupervisorReviewStatusId,
        T0.RejectionReasonId = T1.RejectionReasonId,
        T0.OtherRejectionReason = T1.OtherRejectionReason,
        T0.ApprovalNotes = T1.ApprovalNotes,
        T0.EnumeratorId = T1.EnumeratorId,
        T0.FirstName = T1.FirstName,
        T0.MiddleName = T1.MiddleName,
        T0.LastName = T1.LastName,
        T0.OtherNames = T1.OtherNames,
        T0.MembersCount = T1.MembersCount,
        T0.TypeId = T1.TypeId,
        T0.EnumeratorComments = T1.EnumeratorComments,
        T0.IdentificationPhoto = T1.IdentificationPhoto,
        T0.IsApplicantHHMemberId = T1.IsApplicantHHMemberId,
        T0.AlternatePhoneOwnershipId = T1.AlternatePhoneOwnershipId,
        T0.HasAlternatePhoneId = T1.HasAlternatePhoneId,
        T0.ResideInCommunityId = T1.ResideInCommunityId,
        T0.CommunityResidenceDurationId = T1.CommunityResidenceDurationId,
        T0.ApplicantRelationshipId = T1.ApplicantRelationshipId,
        T0.SupervisorId = T1.SupervisorId,
        T0.ApplicantConsentReasonsOther = T1.ApplicantConsentReasonsOther,
        T0.ApplicantConsentId = T1.ApplicantConsentId,
        T0.NumberOfWomenDied = T1.NumberOfWomenDied,
        T0.WomanDiedDuringBirthId = T1.WomanDiedDuringBirthId,
        T0.NumberOfChildrenDied = T1.NumberOfChildrenDied,
        T0.LostChildrenUnder5YearsId = T1.LostChildenUnder5YearsId,
        T0.RegistrationStartTime = T1.RegistrationStartTime,
        T0.RegistrationEndTime = T1.RegistrationEndTime,
        T0.ThirdPartySampleDetailId = T1.ThirdPartySampleDetailId,
        T0.ModifiedOn = GETDATE(),
        T0.IsActive = 1,
        T0.AppBuild = @AppBuild,
        T0.AppVersion = @AppVersion,
        T0.DeviceId = @DeviceId,
        T0.HouseholdStructurePhoto = T1.HouseholdStructurePhoto,
        T0.EnumerationAreaId = @EnumerationAreaId
    FROM ThirdPartyHouseholds T0
    INNER JOIN (
             SELECT *
             FROM OPENJSON(@HouseHoldJson) 
             WITH (
                UniqueId VARCHAR(50) '$.UniqueId',
                Srn VARCHAR(50) '$.Srn',
                RegistrationPeriodId INT '$.RegistrationPeriodId',
                RegistrationCentreId INT '$.RegistrationCentreId',
                IdentityTypeId INT '$.IdentityTypeId',
                IdentityNumber VARCHAR(50) '$.IdentityNumber',
                IsApplicantHeadId INT '$.IsApplicantHeadId',
                PhoneNumber VARCHAR(50) '$.PhoneNumber',
                OtherPhoneNumber VARCHAR(50) '$.OtherPhoneNumber',
                PhoneOwnershipId INT '$.PhoneOwnershipId',
                Address VARCHAR(50) '$.Address', 
                GpsLongitude VARCHAR(50)  '$.GpsLongitude',
                GpsLatitude VARCHAR(50) '$.GpsLatitude',
                GpsAltitude VARCHAR(50) '$.GpsAltitude',
                SurveyConsentedId INT '$.SurveyConsentedId',
                DistrictId INT '$.DistrictId',
                CommunityId INT '$.CommunityId',
                SurveyLocation VARCHAR(50) '$.SurveyLocation',
                SurveyDate DATETIME '$.SurveyDate',
                StatusId INT '$.StatusId',
                RejectionReasonId INT '$.RejectionReasonId',
                OtherRejectionReason VARCHAR(100)  '$.OtherRejectionReason',
                ApprovalNotes VARCHAR(100)  '$.ApprovalNotes',
                EnumeratorId VARCHAR(100)  '$.EnumeratorId',
                FirstName VARCHAR(100)  '$.FirstName',
                MiddleName VARCHAR(100)  '$.MiddleName',
                LastName VARCHAR(100)  '$.LastName',
                OtherNames VARCHAR(100)  '$.OtherNames',
                MembersCount INT '$.MembersCount',
                TypeId INT '$.TypeId',
                ThirdPartySampleDetailId INT '$.ThirdPartySampleDetailId',
                EnumeratorComments VARCHAR(100) '$.EnumeratorComments',
                IdentificationPhoto VARCHAR(100) '$.IdentificationPhoto',
                IsApplicantHHMemberId INT '$.IsApplicantHHMemberId',
                AlternatePhoneOwnershipId INT '$.AlternatePhoneOwnershipId',
                HasAlternatePhoneId INT '$.HasAlternatePhoneId',
                ResideInCommunityId INT '$.ResideInCommunityId',
                CommunityResidenceDurationId INT '$.CommunityResidenceDurationId',
                ApplicantRelationshipId INT '$.ApplicantRelationshipId',
                SupervisorId INT '$.SupervisorId',
                RegistrationTimeSpan TIME '$.RegistrationTimeSpan',
                ApplicantConsentReasonsOther VARCHAR(100) '$.ApplicantConsentReasonsOther',
                ApplicantConsentReasonId INT '$.ApplicantConsentReasonId',
                ApplicantConsentId INT '$.ApplicantConsentId',
                NumberOfWomenDied INT '$.NumberOfWomenDied',
                WomanDiedDuringBirthId INT '$.WomanDiedDuringBirthId',
                NumberOfChildrenDied INT '$.NumberOfChildrenDied',
                LostChildenUnder5YearsId INT '$.LostChildenUnder5YearsId',
                RegistrationStartTime VARCHAR(50) '$.RegistrationStartTime',
                RegistrationEndTime VARCHAR(50) '$.RegistrationEndTime'
            )T1
        ) T1 ON T0.UniqueId = T1.UniqueId 
        AND T0.IdentityNumber =T1.IdentityNumber 
        AND T1.EnumeratorId = T0.EnumeratorId 
        AND T1.ThirdPartySampleDetailId = T0.ThirdPartySampleDetailId 
        WHERE T0.UniqueId=@UniqueId

        SELECT @Id = T1.Id
        from ThirdPartyHouseholds T1
        WHERE  T1.UniqueId = @UniqueId 
        AND T1.IdentityNumber =@IdentityNumber 
        AND T1.EnumeratorId = @EnumeratorId 
        AND T1.ThirdPartySampleDetailId = @ThirdPartySampleDetailId 
        AND T1.TypeId=@HouseholdTypeId
        END
   ELSE 
    BEGIN
              --- Insert Household if it does not exist
              INSERT INTO ThirdPartyHouseholds
                (UniqueId,ThirdPartySampleDetailId,Srn,RegistrationPeriodId, RegistrationCentreId, IdentityTypeId, IdentityNumber, IsApplicantHeadId, PhoneNumber, OtherPhoneNumber, PhoneOwnershipId, Address, GpsLongitude, GpsLatitude, GpsAltitude, SurveyConsentedId, DistrictId, CommunityId, SurveyLocation, SurveyDate, CreatedOn, StatusId, RejectionReasonId, OtherRejectionReason, ApprovalNotes, EnumeratorId, FirstName, MiddleName, LastName,OtherNames, MembersCount,TypeId,EnumeratorComments,IdentificationPhoto,
                IsApplicantHHMemberId,AlternatePhoneOwnershipId,HasAlternatePhoneId,ResideInCommunityId,CommunityResidenceDurationId,ApplicantRelationshipId,IsActive,FailedCount,ConsentWithdrawn,AppVersion,AppBuild,DeviceId,ApplicantConsentId,ApplicantConsentReasonId,NumberOfWomenDied,WomanDiedDuringBirthId,NumberOfChildrenDied,LostChildrenUnder5YearsId,
                RegistrationStartTime,RegistrationEndTime,Consent,HouseholdStructurePhoto,EnumerationAreaId))
                SELECT DISTINCT T1.UniqueId,T1.ThirdPartySampleDetailId, T1.Srn, 1, 1, T1.IdentityTypeId, T1.IdentityNumber, T1. IsApplicantHeadId, T1. PhoneNumber, T1. OtherPhoneNumber, T1. PhoneOwnershipId, T1. Address, T1. GpsLongitude, T1.GpsLatitude, T1. GpsAltitude, T1. SurveyConsentedId, T1. DistrictId, T1. CommunityId, T1. SurveyLocation, T1.SurveyDate, GETDATE(), @AwaitingSupervisorReviewStatusId AS StatusId, T1. RejectionReasonId, T1. OtherRejectionReason, T1. ApprovalNotes, T1. EnumeratorId, T1. FirstName, T1. MiddleName, T1. LastName, T1.OtherNames, T1. MembersCount, T1.TypeId, T1.EnumeratorComments, T1.IdentificationPhoto,
                        T1.IsApplicantHHMemberId, T1.AlternatePhoneOwnershipId, T1.HasAlternatePhoneId, T1.ResideInCommunityId, T1.CommunityResidenceDurationId, T1.ApplicantRelationshipId, 1 AS IsActive, 0 AS FailedCount, 0 AS ConsentWithdrawn, @AppVersion, @AppBuild, @DeviceId, T1.ApplicantConsentId, T1.ApplicantConsentReasonId, T1.NumberOfWomenDied, T1.WomanDiedDuringBirthId, T1.NumberOfChildrenDied, T1.T1.LostChildrenUnder5YearsId
                FROM
             (  
             SELECT *
             FROM OPENJSON(@HouseHoldJson) 
             WITH (
                UniqueId VARCHAR(50) '$.UniqueId',
                Srn VARCHAR(50) '$.Srn',
                RegistrationPeriodId INT '$.RegistrationPeriodId',
                RegistrationCentreId INT '$.RegistrationCentreId',
                IdentityTypeId INT '$.IdentityTypeId',
                IdentityNumber VARCHAR(50) '$.IdentityNumber',
                IsApplicantHeadId INT '$.IsApplicantHeadId',
				PhoneNumber VARCHAR(50) '$.PhoneNumber',
                OtherPhoneNumber VARCHAR(50) '$.OtherPhoneNumber',
                PhoneOwnershipId INT '$.PhoneOwnershipId',
                Address VARCHAR(50) '$.Address', 
                GpsLongitude VARCHAR(50)  '$.GpsLongitude',
                GpsLatitude VARCHAR(50) '$.GpsLatitude',
                GpsAltitude VARCHAR(50) '$.GpsAltitude',
                SurveyConsentedId INT '$.SurveyConsentedId',
                DistrictId INT '$.DistrictId',
                CommunityId INT '$.CommunityId',
                SurveyLocation VARCHAR(50) '$.SurveyLocation',
                StatusId INT '$.StatusId',
                RejectionReasonId INT '$.RejectionReasonId',
                OtherRejectionReason VARCHAR(100)  '$.OtherRejectionReason',
                ApprovalNotes VARCHAR(100)  '$.ApprovalNotes',
                EnumeratorId VARCHAR(100)  '$.EnumeratorId',
                FirstName VARCHAR(100)  '$.FirstName',
                MiddleName VARCHAR(100)  '$.MiddleName',
                LastName VARCHAR(100)  '$.LastName',
                OtherNames VARCHAR(100)  '$.OtherNames',
                MembersCount INT '$.MembersCount',
                TypeId INT '$.TypeId',
                ThirdPartySampleDetailId INT '$.ThirdPartySampleDetailId',
                EnumeratorComments VARCHAR(100) '$.EnumeratorComments',
                IdentificationPhoto VARCHAR(100) '$.IdentificationPhoto',
                IsApplicantHHMemberId INT '$.IsApplicantHHMemberId',
                AlternatePhoneOwnershipId INT '$.AlternatePhoneOwnershipId',
                HasAlternatePhoneId INT '$.HasAlternatePhoneId',
                ResideInCommunityId INT '$.ResideInCommunityId',
                CommunityResidenceDurationId INT '$.CommunityResidenceDurationId',
                ApplicantRelationshipId INT '$.ApplicantRelationshipId',
                ApplicantConsentReasonsOther VARCHAR(100) '$.ApplicantConsentReasonsOther',
                ApplicantConsentReasonId INT '$.ApplicantConsentReasonId',
                ApplicantConsentId INT '$.ApplicantConsentId',
                NumberOfWomenDied INT '$.NumberOfWomenDied',
                WomanDiedDuringBirthId INT '$.WomanDiedDuringBirthId',
                NumberOfChildrenDied INT '$.NumberOfChildrenDied',
                LostChildenUnder5YearsId INT '$.LostChildenUnder5YearsId',
                SupervisorId INT '$.SupervisorId',
                RegistrationTimeSpan TIME '$.RegistrationTimeSpan',
                SurveyDate DATETIME '$.SurveyDate',
                RegistrationStartTime VARCHAR(50) '$.RegistrationStartTime',
                RegistrationEndTime VARCHAR(50) '$.RegistrationEndTime',
                HouseholdStructurePhoto VARCHAR(250) '$.HouseholdStructurePhoto'
            )T1 
        ) T1 LEFT JOIN ThirdPartyHouseholds T0 ON  T1.UniqueId = T0.UniqueId 
         AND T0.IdentityNumber=@IdentityNumber 
         AND T0.ThirdPartySampleDetailId=@ThirdPartySampleDetailId 
         AND T0.TypeId=@HouseholdTypeId
         WHERE T0.ThirdPartySampleDetailId IS NULL
             SELECT @Id = SCOPE_IDENTITY()
        END


        BEGIN
        IF EXISTS (SELECT 1
        FROM ThirdPartyHouseholdMembers T0
        INNER JOIN (
        SELECT T1.SerialNumber, T1.MemberUniqueId, T2.HouseholdId, T1.IdentityNumber FROM OPENJSON(@HouseHoldJson) 
        WITH (
               RegistrationMembers  nvarchar(max)  '$.HouseholdMembers' as JSON
             )
        OUTER APPLY OPENJSON (RegistrationMembers) WITH 
        (
         MemberUniqueId VARCHAR(50)  '$.MemberUniqueId',
         SerialNumber VARCHAR(50)  '$.SerialNumber',
         IdentityNumber VARCHAR(50)  '$.IdentityNumber'
         )T1 INNER JOIN ThirdPartyHouseholdMembers T2 ON T1.MemberUniqueId = T2.MemberUniqueId 
             AND T1.IdentityNumber = T2.IdentityNumber
             WHERE T2.HouseholdId = @Id
       )T1 ON T0.MemberUniqueId = T1.MemberUniqueId 
           AND T0.HouseholdId = T1.HouseholdId 
           AND T0.IdentityNumber = T1.IdentityNumber
           WHERE T0.HouseholdId=@Id
       )
        BEGIN
        --- Update Existing Household Members 
         UPDATE T0 SET
         T0.MemberUniqueId = T1.MemberUniqueId,
         T0.SerialNumber = T1.SerialNumber,
         T0.IdentityNumber = T1.IdentityNumber,
         T0.IdentityTypeId = T1.IdentityTypeId,
         T0.OtherIdentityType = T1.OtherIdentityType,
         T0.FirstName = T1.FirstName,
         T0.MiddleName = T1.MiddleName,
         T0.LastName = T1.LastName,
         T0.OtherNames = T1.OtherNames,
         T0.MotherFirstName = T1.MotherFirstName,
         T0.MotherMiddleName = T1.MotherMiddleName,
         T0.MotherLastName = T1.MotherLastName,
         T0.MotherOtherNames = T1.MotherOtherNames,
         T0.SexId = T1.SexId,
         T0.DateOfBirth = T1.DateOfBirth,
         T0.RelationshipId = T1.RelationshipId,
         T0.RelationshipOther =T1.RelationshipOther,
         T0.IsMotherResidentId = T1.IsMotherResidentId,
         T0.MotherId = T1.MotherId,
         T0.MotherSerialNumber = T1.MotherSerialNumber,
         T0.IsFatherResidentId = T1.IsFatherResidentId,
         T0.FatherSerialNumber = T1.FatherSerialNumber,
         T0.FatherId = T1.FatherId,
         T0.MaritalStatusId = T1.MaritalStatusId,
         T0.IsPregnantId = T1.IsPregnantId,
         T0.MemberCanReadId = T1.MemberCanReadId,
         T0.MemberCanWriteId = T1.MemberCanWriteId,
         T0.IsAttendingSchoolId = T1.IsAttendingSchoolId,
         T0.CurrentSchoolLevelId = T1.CurrentSchoolLevelId,
         T0.HasAttendedSchoolId = T1.HasAttendedSchoolId,
         T0.HighestSchoolLevelId = T1.HighestSchoolLevelId,
         T0.IsMalnutritionedId = T1.IsMalnutritionedId,
         T0.HasReceivedTreatmentId = T1.HasReceivedTreatmentId,
         T0.HasReceivedVaccineId = T1.HasReceivedVaccineId,
         T0.HasReceivedPreNatalCareId = T1.HasReceivedPreNatalCareId,
         T0.HasDisabilityId = T1.HasDisabilityId,
         T0.HasChronicIllnessId = T1.HasChronicIllnessId,
         T0.HasHealthInsuranceId = T1.HasHealthInsuranceId,
         T0.HasWorkedInMonthId = T1.HasWorkedInMonthId,
         T0.MonthMainActivityId = T1.MonthMainActivityId,
         T0.SectorId = T1.SectorId,
         T0.SectorOther = T1.SectorOther,
         T0.IsJobSearchingId=T1.IsJobSearchingId,
         T0.IdentificationPhoto =T1.IdentificationPhoto,
         T0.StatusId = T1.StatusId,
         T0.KnowsDOBId = T1.KnowsDOBId,
         T0.AgeInYears = T1.AgeInYears,
         T0.AgeInMonths = T1.AgeInMonths,
         T0.KnowsMonthOfBirthId = T1.KnowsMonthOfBirthId,
         T0.MonthOfBirthId = T1.MonthOfBirthId,
         T0.MemberConsentId = T1.MemberConsentId,
         T0.MemberConsentReasonId = T1.MemberConsentReasonId,
         T0.NominatedAsAlternateHHHeadId = T1.NominatedAsAlternateHHHeadId,
         T0.WorkedInOwnHouseholdFarmingId = T1.WorkedInOwnHouseholdFarmingId,
         T0.DisabilityTypeId = T1.DisabilityTypeId
         FROM ThirdPartyHouseholdMembers T0
         INNER JOIN (    
        SELECT *
        FROM OPENJSON(@HouseHoldJson)  WITH  
        (
          RegistrationMembers  nvarchar(max)  '$.HouseholdMembers' as JSON
        )
        OUTER APPLY OPENJSON (RegistrationMembers) WITH 
        (
                MemberUniqueId VARCHAR(50)  '$.MemberUniqueId',
                SerialNumber VARCHAR(50)  '$.SerialNumber',
                IdentityNumber VARCHAR(50)  '$.IdentityNumber',
                IdentityTypeId INT  '$.IdentityTypeId',
                OtherIdentityType VARCHAR(50)  '$.OtherIdentityType',
                FirstName VARCHAR(50)  '$.FirstName',
                MiddleName VARCHAR(50)  '$.MiddleName',
                LastName VARCHAR(50)  '$.LastName',
                OtherNames VARCHAR(50)  '$.OtherNames',
                MotherFirstName VARCHAR(50)  '$.MotherFirstName',
                MotherMiddleName VARCHAR(50)  '$.MotherMiddleName',
                MotherLastName VARCHAR(50)  '$.MotherLastName',
                MotherOtherNames VARCHAR(50)  '$.MotherOtherNames',
                SexId INT  '$.SexId',
                DateOfBirth DATETIME  '$.DateOfBirth',
                RelationshipId INT  '$.RelationshipId',
                RelationshipOther VARCHAR(50)  '$.RelationshipOther',
                IsMotherResidentId INT  '$.IsMotherResidentId',
                MotherId INT  '$.MotherId',
                MotherSerialNumber VARCHAR(50)  '$.MotherSerialNumber',
                IsFatherResidentId INT  '$.IsFatherResidentId',
                FatherSerialNumber VARCHAR(50)  '$.FatherSerialNumber',
                FatherId INT  '$.FatherId',
                MaritalStatusId INT  '$.MaritalStatusId',
                IsPregnantId INT  '$.IsPregnantId',
                MemberCanReadId INT  '$.MemberCanReadId',
                MemberCanWriteId INT  '$.MemberCanWriteId',
                IsAttendingSchoolId INT  '$.IsAttendingSchoolId',
                CurrentSchoolLevelId INT  '$.CurrentSchoolLevelId',
                HasAttendedSchoolId INT  '$.HasAttendedSchoolId',
                HighestSchoolLevelId INT  '$.HighestSchoolLevelId',
                IsMalnutritionedId INT  '$.IsMalnutritionedId',
                HasReceivedTreatmentId INT  '$.HasReceivedTreatmentId',
                HasReceivedVaccineId INT  '$.HasReceivedVaccineId',
                HasReceivedPreNatalCareId INT  '$.HasReceivedPreNatalCareId',
                HasDisabilityId INT  '$.HasDisabilityId',
                HasChronicIllnessId INT  '$.HasChronicIllnessId',
                HasHealthInsuranceId INT  '$.HasHealthInsuranceId',
                HasWorkedInMonthId INT  '$.HasWorkedInMonthId',
                MonthMainActivityId INT  '$.MonthMainActivityId',
                SectorId INT  '$.SectorId',
                SectorOther VARCHAR(50)  '$.SectorOther',
                IsJobSearchingId INT  '$.IsJobSearchingId',
                HasWorkedInYearId INT  '$.HasWorkedInYearId',
                YearMainActivityId INT  '$.YearMainActivityId',
                MonthsWorked INT  '$.MonthsWorked',
                IdentificationPhoto VARCHAR(50)  '$.IdentificationPhoto',
                StatusId INT  '$.StatusId',
                KnowsDOBId INT  '$.KnowsDOBId',
                AgeInYears INT  '$.AgeInYears',
                ActualAgeInYears INT  '$.ActualAgeInYears',
                AgeInMonths INT  '$.AgeInMonths',
                KnowsMonthOfBirthId INT  '$.KnowsMonthOfBirthId',
                MonthOfBirthId INT  '$.MonthOfBirthId',
                MemberConsentId INT  '$.MemberConsentId',
                MemberConsentReasonId INT  '$.MemberConsentReasonId',
                MemberConsentOther VARCHAR(50)  '$.MemberConsentOther',
                NominatedAsAlternateHHHeadId INT  '$.NominatedAsAlternateHHHeadId',
                AgriculturalActivityId INT  '$.AgriculturalActivityId',
                WorkedInOwnHouseholdFarmingId INT  '$.WorkedInOwnHouseholdFarmingId',
                DisabilityTypeId INT  '$.DisabilityTypeId'
        )T1
    ) T1 ON T0.MemberUniqueId = T1.MemberUniqueId 
     AND T0.IdentityNumber = T1.IdentityNumber  WHERE  T0.HouseholdId = @Id
   END

   BEGIN
        -- Insert Household Members
        INSERT INTO ThirdPartyHouseholdMembers
                (HouseholdId,SerialNumber,IdentityNumber,IdentityTypeId,OtherIdentityType,FirstName,MiddleName,LastName,OtherNames,MotherFirstName,MotherMiddleName,MotherLastName,MotherOtherNames,SexId,DateOfBirth,RelationshipId,RelationshipOther,IsMotherResidentId,MotherId,MotherSerialNumber,IsFatherResidentId,FatherSerialNumber,FatherId,MaritalStatusId,IsPregnantId,MemberCanReadId,MemberCanWriteId,IsAttendingSchoolId,CurrentSchoolLevelId,
                HasAttendedSchoolId,HighestSchoolLevelId,IsMalnutritionedId,HasReceivedTreatmentId,HasReceivedVaccineId,HasReceivedPreNatalCareId,HasDisabilityId,HasChronicIllnessId,HasHealthInsuranceId,HasWorkedInMonthId,MonthMainActivityId,SectorId,SectorOther,IsJobSearchingId,IdentificationPhoto,StatusId,KnowsDOBId,AgeInYears,AgeInMonths,KnowsMonthOfBirthId,MonthOfBirthId,MemberConsentId,
                MemberConsentReasonId,NominatedAsAlternateHHHeadId,WorkedInOwnHouseholdFarmingId,DisabilityTypeId,MemberUniqueId
                )
              SELECT @Id, T1.SerialNumber, T1.IdentityNumber, T1.IdentityTypeId, T1.OtherIdentityType, T1.FirstName, T1.MiddleName, T1.LastName, T1.OtherNames, T1. MotherFirstName, T1. MotherMiddleName, T1. MotherLastName, T1.
              MotherOtherNames, T1. SexId, T1. DateOfBirth, T1. RelationshipId, T1. RelationshipOther, T1. IsMotherResidentId, T1. MotherId, T1. MotherSerialNumber, T1. IsFatherResidentId, T1. FatherSerialNumber, T1. FatherId, T1. MaritalStatusId, T1. IsPregnantId, T1. MemberCanReadId, T1. MemberCanWriteId, T1. IsAttendingSchoolId, T1. CurrentSchoolLevelId, T1. HasAttendedSchoolId, T1. HighestSchoolLevelId, T1. IsMalnutritionedId, T1. HasReceivedTreatmentId, T1. HasReceivedVaccineId, T1. HasReceivedPreNatalCareId, T1. HasDisabilityId, T1. HasChronicIllnessId, T1. HasHealthInsuranceId, T1. HasWorkedInMonthId, T1. MonthMainActivityId, T1. SectorId, T1. SectorOther, T1.
              IsJobSearchingId, T1. IdentificationPhoto, T1. StatusId, T1. KnowsDOBId, T1. AgeInYears, T1. AgeInMonths, T1. KnowsMonthOfBirthId, T1. MonthOfBirthId, T1.MemberConsentId, T1.MemberConsentReasonId, T1. NominatedAsAlternateHHHeadId, T1.
              WorkedInOwnHouseholdFarmingId, T1. DisabilityTypeId, T1.MemberUniqueId
                FROM
                (    
                SELECT *
                FROM OPENJSON(@HouseHoldJson)  WITH  
                (
                 RegistrationMembers  nvarchar(max)  '$.HouseholdMembers' as JSON
                )
                OUTER APPLY OPENJSON (RegistrationMembers) WITH 
                (
		MemberUniqueId VARCHAR(50)  '$.MemberUniqueId',
                SerialNumber VARCHAR(50)  '$.SerialNumber',
                IdentityNumber VARCHAR(50)  '$.IdentityNumber',
                IdentityTypeId INT  '$.IdentityTypeId',
                OtherIdentityType VARCHAR(50)  '$.OtherIdentityType',
                FirstName VARCHAR(50)  '$.FirstName',
                MiddleName VARCHAR(50)  '$.MiddleName',
                LastName VARCHAR(50)  '$.LastName',
                OtherNames VARCHAR(50)  '$.OtherNames',
                MotherFirstName VARCHAR(50)  '$.MotherFirstName',
                MotherMiddleName VARCHAR(50)  '$.MotherMiddleName',
                MotherLastName VARCHAR(50)  '$.MotherLastName',
                MotherOtherNames VARCHAR(50)  '$.MotherOtherNames',
                SexId INT  '$.SexId',
                DateOfBirth DATETIME  '$.DateOfBirth',
                RelationshipId INT  '$.RelationshipId',
                RelationshipOther VARCHAR(50)  '$.RelationshipOther',
                IsMotherResidentId INT  '$.IsMotherResidentId',
                MotherId INT  '$.MotherId',
                MotherSerialNumber VARCHAR(50)  '$.MotherSerialNumber',
                IsFatherResidentId INT  '$.IsFatherResidentId',
                FatherSerialNumber VARCHAR(50)  '$.FatherSerialNumber',
                FatherId INT  '$.FatherId',
                MaritalStatusId INT  '$.MaritalStatusId',
                IsPregnantId INT  '$.IsPregnantId',
                MemberCanReadId INT  '$.MemberCanReadId',
                MemberCanWriteId INT  '$.MemberCanWriteId',
                IsAttendingSchoolId INT  '$.IsAttendingSchoolId',
                CurrentSchoolLevelId INT  '$.CurrentSchoolLevelId',
                HasAttendedSchoolId INT  '$.HasAttendedSchoolId',
 HighestSchoolLevelId INT  '$.HighestSchoolLevelId',
                IsMalnutritionedId INT  '$.IsMalnutritionedId',
                HasReceivedTreatmentId INT  '$.HasReceivedTreatmentId',
                HasReceivedVaccineId INT  '$.HasReceivedVaccineId',
                HasReceivedPreNatalCareId INT  '$.HasReceivedPreNatalCareId',
                HasDisabilityId INT  '$.HasDisabilityId',
                HasChronicIllnessId INT  '$.HasChronicIllnessId',
                HasHealthInsuranceId INT  '$.HasHealthInsuranceId',
                HasWorkedInMonthId INT  '$.HasWorkedInMonthId',
                MonthMainActivityId INT  '$.MonthMainActivityId',
                SectorId INT  '$.SectorId',
                SectorOther VARCHAR(50)  '$.SectorOther',
                IsJobSearchingId INT  '$.IsJobSearchingId',
                HasWorkedInYearId INT  '$.HasWorkedInYearId',
                YearMainActivityId INT  '$.YearMainActivityId',
                MonthsWorked INT  '$.MonthsWorked',
                IdentificationPhoto VARCHAR(50)  '$.IdentificationPhoto',
                StatusId INT  '$.StatusId',
                KnowsDOBId INT  '$.KnowsDOBId',
                AgeInYears INT  '$.AgeInYears',
                ActualAgeInYears INT  '$.ActualAgeInYears',
                AgeInMonths INT  '$.AgeInMonths',
                KnowsMonthOfBirthId INT  '$.KnowsMonthOfBirthId',
                MonthOfBirthId INT  '$.MonthOfBirthId',
                MemberConsentId INT  '$.MemberConsentId',
                MemberConsentReasonId INT  '$.MemberConsentReasonId',
                MemberConsentOther VARCHAR(50)  '$.MemberConsentOther',
                NominatedAsAlternateHHHeadId INT  '$.NominatedAsAlternateHHHeadId',
                AgriculturalActivityId INT  '$.AgriculturalActivityId',
                WorkedInOwnHouseholdFarmingId INT  '$.WorkedInOwnHouseholdFarmingId',
                DisabilityTypeId INT  '$.DisabilityTypeId'
            )T1
        ) T1 LEFT JOIN ThirdPartyHouseholdMembers T0 ON  T1.MemberUniqueId = T0.MemberUniqueId 
          AND T0.IdentityNumber = T1.IdentityNumber 
          AND T0.HouseholdId = @Id
          WHERE T0.MemberUniqueId IS NULL
         END
    END

        IF  EXISTS (SELECT 1
        FROM ThirdPartyHouseholdCharacteristics
        WHERE HouseholdId=@Id)
   BEGIN
      -- Update Household Characteristic
      UPDATE T0 SET
       T0.HouseholdId=@Id,
       T0.HouseTypeId = T1.HouseTypeId,
       T0.HouseTypeOther = T1.HouseTypeOther,
       T0.HouseOwnershipId = T1.HouseOwnershipId,
       T0.HouseOwnershipOther = T1.HouseOwnershipOther,
       T0.IsIdpHouseholdId = T1.IsIdpHouseholdId,
       T0.IsLivingInIdpCampId = T1.IsLivingInIdpCampId,
       T0.IsHouseholdReturneeId = T1.IsHouseholdReturneeId,
       T0.WaterSourceId = T1.WaterSourceId,
       T0.WaterSourceOther = T1.WaterSourceOther,
       T0.ElectricitySourceId = T1.ElectricitySourceId,
       T0.ElectricitySourceOther = T1.ElectricitySourceOther,
       T0.EnergySourceId = T1.EnergySourceId,
       T0.EnergySourceOther = T1.EnergySourceOther,
       T0.LightingSourceId = T1.LightingSourceId,
       T0.LightingSourceOther = T1.LightingSourceOther,
       T0.HasToiletFacilityOther = T1.HasToiletFacilityOther,
       T0.ToiletId = T1.ToiletId,
       T0.ToiletOther = T1.ToiletOther,
       T0.NumberOfRooms = T1.NumberOfRooms,
       T0.HasLandAccessId = T1.HasLandAccessId,
       T0.TotalPlotsArea = T1.TotalPlotsArea,
       T0.LandOwnershipId = T1.LandOwnershipId,
       T0.LandOwnershipOther = T1.LandOwnershipOther,
       T0.HasNonAgriculturalLandId = T1.HasNonAgriculturalLandId,
       T0.NonAgriculturalLandTotalPlotsArea = T1.NonAgriculturalLandTotalPlotsArea,
       T0.NonAgriculturalLandUnitOfMeasureId = T1.NonAgriculturalLandUnitOfMeasureId,
       T0.HasRealEstateId = T1.HasRealEstateId,
       T0.UnitOfMeasureId = T1.UnitOfMeasureId,
       T0.IsNonIdpLivingAroundCampId = T1.IsNonIdpLivingAroundCampId,
       T0.ChangeLivingArrangementId = T1.ChangeLivingArrangementId,
       T0.IsToiletFacilitySharedOtherId = T1.IsToiletFacilitySharedOtherId,
       T0.ToiletFacilitySharedBy = T1.ToiletFacilitySharedBy,
       T0.RoofMaterialId = T1.RoofMaterialId,
       T0.RoofOther = T1.RoofOther,
       T0.FloorMaterialId = T1.FloorMaterialId,
       T0.FloorOther= T1.FloorOther,
       T0.HeadOnLivestockMonthsAway = T1.HeadOnLivestockMonthsAway,
       T0.AnyMemberFishId = T1.AnyMemberFishId,
       T0.WallTypeId = T1.WallTypeId,
       T0.WallTypeOther = T1.WallTypeOther,
       T0.HouseHoldRaiseLivestockId = T1.HouseHoldRaiseLivestockId,
       T0.IsNomadHouseholdId = T1.IsNomadHouseholdId,
       T0.OriginStateId = T1.OriginStateId,
       T0.OriginDistrictId =T1.OriginDistrictId,
       T0.IdpCampId = T1.IdpCampId,
       T0.ReturneeFromId = T1.ReturneeFromId,
       T0.ReturneeStateId = T1.ReturneeStateId,
       T0.ReturneeDistrictId = T1.ReturneeDistrictId,
       T0.ReturneeCountryId = T1.ReturneeCountryId,
       T0.OtherReturneeCountry = T1.OtherReturneeCountry,
       T0.IsRefugeeId = T1.IsRefugeeId,
       T0.RefugeeCountryId = T1.RefugeeCountryId,
       T0.OtherRefugeeCountry = T1.OtherRefugeeCountry,
       T0.WaterSourceTimeId = T1.WaterSourceTimeId,
       T0.MainIncomeSourceId = T1.MainIncomeSourceId,
       T0.OtherIncomeSources =T1.OtherIncomeSources,
       T0.DrySeasonWaterSourceId = T1.DrySeasonWaterSourceId,
       T0.DrySeasonWaterSourceTimeId = T1.DrySeasonWaterSourceTimeId,
       T0.DrySeasonWaterSourceOther = T1.DrySeasonWaterSourceOther
        FROM ThirdPartyHouseholdCharacteristics T0
                        INNER JOIN (    
			 SELECT *, @Id AS HouseholdId
                        FROM OPENJSON(@HouseHoldJson)  WITH  
			 (
			   HouseholdCharacteristics  nvarchar(max)  '$.HouseholdCharacteristics' as JSON
			 )
			 OUTER APPLY OPENJSON (HouseholdCharacteristics) WITH 
			 (
			    HouseTypeId INT  '$.HouseTypeId',
                HouseTypeOther VARCHAR(50)  '$.HouseTypeOther',
                HouseOwnershipId INT  '$.HouseOwnershipId',
                HouseOwnershipOther INT  '$.HouseOwnershipOther',
                IsIdpHouseholdId INT  '$.IsIdpHouseholdId',
                IsLivingInIdpCampId INT  '$.IsLivingInIdpCampId',
                IsHouseholdReturneeId INT  '$.IsHouseholdReturneeId',
                WaterSourceId INT  '$.WaterSourceId',
                WaterSourceOther VARCHAR(50)  '$.WaterSourceOther',
                ElectricitySourceId INT  '$.ElectricitySourceId',
                ElectricitySourceOther VARCHAR(50)  '$.ElectricitySourceOther',
                EnergySourceId INT '$.EnergySourceId',
                EnergySourceOther VARCHAR(50)  '$.EnergySourceOther',
                LightingSourceId INT  '$.LightingSourceId',
                LightingSourceOther VARCHAR(50)  '$.LightingSourceOther',
                HasToiletFacilityOther VARCHAR(50)  '$.HasToiletFacilityOther',
                ToiletId INT  '$.ToiletId',
                ToiletOther VARCHAR(50)  '$.ToiletOther',
                NumberOfRooms INT  '$.NumberOfRooms',
                HasLandAccessId INT  '$.HasLandAccessId',
                TotalPlotsArea INT  '$.TotalPlotsArea',
                LandOwnershipId INT  '$.LandOwnershipId',
                LandOwnershipOther VARCHAR(50)  '$.LandOwnershipOther',
                HasNonAgriculturalLandId INT  '$.HasNonAgriculturalLandId',
                NonAgriculturalLandTotalPlotsArea INT  '$.NonAgriculturalLandTotalPlotsArea',
                NonAgriculturalLandUnitOfMeasureId INT  '$.NonAgriculturalLandUnitOfMeasureId',
                HasRealEstateId INT  '$.HasRealEstateId',
                UnitOfMeasureId INT  '$.UnitOfMeasureId',
                IsNonIdpLivingAroundCampId INT  '$.IsNonIdpLivingAroundCampId',
                ChangeLivingArrangementId INT  '$.ChangeLivingArrangementId',
                IsToiletFacilitySharedOtherId INT  '$.IsToiletFacilitySharedOtherId',
                ToiletFacilitySharedBy INT  '$.ToiletFacilitySharedBy',
                RoofMaterialId INT  '$.RoofMaterialId',
                RoofOther VARCHAR(50)  '$.RoofOther',
                FloorMaterialId INT  '$.FloorMaterialId',
                FloorOther VARCHAR(50)  '$.FloorOther',
                HeadOnLivestockMonthsAway INT  '$.HeadOnLivestockMonthsAway',
                AnyMemberFishId INT  '$.AnyMemberFishId',
                WallTypeId INT  '$.WallTypeId',
                WallTypeOther VARCHAR(50)  '$.WallTypeOther',
                HouseHoldRaiseLivestockId INT  '$.RaiseLivestockId',
                IsNomadHouseholdId INT  '$.IsNomadHouseholdId',
                OriginStateId INT  '$.OriginStateId',
                OriginDistrictId INT  '$.OriginDistrictId',
                OriginRegionId INT  '$.OriginRegionId',
                IdpCampId INT  '$.IdpCampId',
                ReturneeFromId INT  '$.ReturneeFromId',
                ReturneeStateId INT  '$.ReturneeStateId',
                ReturneeDistrictId INT  '$.ReturneeDistrictId',
                ReturneeCountryId INT  '$.ReturneeCountryId',
                OtherReturneeCountry VARCHAR(50)  '$.OtherReturneeCountry',
                IsRefugeeId INT  '$.IsRefugeeId',
                RefugeeCountryId INT  '$.RefugeeCountryId',
                OtherRefugeeCountry VARCHAR(50)  '$.OtherRefugeeCountry',
                WaterSourceTimeId INT  '$.WaterSourceTimeId',
                MainIncomeSourceId INT '$.MainIncomeSourceId',
                OtherIncomeSources VARCHAR(50)  '$.OtherIncomeSources',
                DrySeasonWaterSourceId INT  '$.DrySeasonWaterSourceId',
                DrySeasonWaterSourceTimeId INT  '$.DrySeasonWaterSourceTimeId',
                DrySeasonWaterSourceOther VARCHAR(100)  '$.DrySeasonWaterSourceOther'
            )T1
       ) T1 ON T0.HouseholdId=T1.HouseholdId WHERE T0.HouseholdId = @Id

        END
 ELSE 
    BEGIN
                -- Insert Household Characteristics
                INSERT INTO ThirdPartyHouseholdCharacteristics
                        (HouseholdId,HouseTypeId,HouseTypeOther,HouseOwnershipId,HouseOwnershipOther,IsIdpHouseholdId,IsLivingInIdpCampId,IsHouseholdReturneeId,WaterSourceId,
                        WaterSourceOther,ElectricitySourceId,ElectricitySourceOther,EnergySourceId,EnergySourceOther,LightingSourceId,LightingSourceOther,HasToiletFacilityOther,ToiletId,ToiletOther,
                        NumberOfRooms,HasLandAccessId,TotalPlotsArea,LandOwnershipId,LandOwnershipOther,HasNonAgriculturalLandId,NonAgriculturalLandTotalPlotsArea,NonAgriculturalLandUnitOfMeasureId,HasRealEstateId,UnitOfMeasureId,IsNonIdpLivingAroundCampId,
                        ChangeLivingArrangementId,IsToiletFacilitySharedOtherId,ToiletFacilitySharedBy,RoofMaterialId,RoofOther,FloorMaterialId,FloorOther,HeadOnLivestockMonthsAway,AnyMemberFishId,WallTypeId,WallTypeOther,HouseHoldRaiseLivestockId,
                        IsNomadHouseholdId,OriginStateId,OriginDistrictId,IdpCampId,ReturneeFromId,ReturneeStateId,ReturneeDistrictId,ReturneeCountryId,OtherReturneeCountry,IsRefugeeId,RefugeeCountryId,OtherRefugeeCountry,WaterSourceTimeId,MainIncomeSourceId,
                        OtherIncomeSources,DrySeasonWaterSourceId,DrySeasonWaterSourceTimeId)

                SELECT @Id, T1. HouseTypeId, T1.HouseTypeOther, T1.HouseOwnershipId, T1.HouseOwnershipOther, T1.IsIdpHouseholdId, T1.IsLivingInIdpCampId, T1.IsHouseholdReturneeId, T1.WaterSourceId, T1.
            WaterSourceOther, T1.ElectricitySourceId, T1.ElectricitySourceOther, T1.EnergySourceId, T1.EnergySourceOther, T1.LightingSourceId, T1.LightingSourceOther, T1.HasToiletFacilityOther, T1.ToiletId, T1.ToiletOther,
                        T1.NumberOfRooms, T1.HasLandAccessId, T1.TotalPlotsArea, T1.LandOwnershipId, T1.LandOwnershipOther, T1.HasNonAgriculturalLandId, T1.NonAgriculturalLandTotalPlotsArea, T1.NonAgriculturalLandUnitOfMeasureId, T1.HasRealEstateId, T1.UnitOfMeasureId, T1.IsNonIdpLivingAroundCampId,
                        T1.ChangeLivingArrangementId, T1.IsToiletFacilitySharedOtherId, T1.ToiletFacilitySharedBy, T1.RoofMaterialId, T1.RoofOther, T1.FloorMaterialId, T1.FloorOther, T1.HeadOnLivestockMonthsAway, T1.AnyMemberFishId, T1.WallTypeId, T1.WallTypeOther, T1.HouseHoldRaiseLivestockId,
                        T1.IsNomadHouseholdId, T1.OriginStateId, T1.OriginDistrictId, T1.IdpCampId, T1.ReturneeFromId, T1.ReturneeStateId, T1.ReturneeDistrictId, T1.ReturneeCountryId, T1.OtherReturneeCountry, T1.IsRefugeeId, T1.RefugeeCountryId, T1.OtherRefugeeCountry, T1.WaterSourceTimeId, T1.MainIncomeSourceId,
                        T1.OtherIncomeSources, T1.DrySeasonWaterSourceId, T1.DrySeasonWaterSourceTimeId
                FROM
                        (    
			 SELECT *
                        FROM OPENJSON(@HouseHoldJson)  WITH  
			 (
			   HouseholdCharacteristics  nvarchar(max)  '$.HouseholdCharacteristics' as JSON
			 )
			 OUTER APPLY OPENJSON (HouseholdCharacteristics) WITH 
			 (
			    HouseTypeId INT  '$.HouseTypeId',
                HouseTypeOther VARCHAR(50)  '$.HouseTypeOther',
                HouseOwnershipId INT  '$.HouseOwnershipId',
                HouseOwnershipOther INT  '$.HouseOwnershipOther',
                IsIdpHouseholdId INT  '$.IsIdpHouseholdId',
                IsLivingInIdpCampId INT  '$.IsLivingInIdpCampId',
                IsHouseholdReturneeId INT  '$.IsHouseholdReturneeId',
                WaterSourceId INT  '$.WaterSourceId',
                WaterSourceOther VARCHAR(50)  '$.WaterSourceOther',
                ElectricitySourceId INT  '$.ElectricitySourceId',
                ElectricitySourceOther VARCHAR(50)  '$.ElectricitySourceOther',
                EnergySourceId INT '$.EnergySourceId',
                EnergySourceOther VARCHAR(50)  '$.EnergySourceOther',
                LightingSourceId INT  '$.LightingSourceId',
                LightingSourceOther VARCHAR(50)  '$.LightingSourceOther',
                HasToiletFacilityOther VARCHAR(50)  '$.HasToiletFacilityOther',
                ToiletId INT  '$.ToiletId',
                ToiletOther VARCHAR(50)  '$.ToiletOther',
                NumberOfRooms INT  '$.NumberOfRooms',
                HasLandAccessId INT  '$.HasLandAccessId',
                TotalPlotsArea INT  '$.TotalPlotsArea',
                LandOwnershipId INT  '$.LandOwnershipId',
                LandOwnershipOther VARCHAR(50)  '$.LandOwnershipOther',
                HasNonAgriculturalLandId INT  '$.HasNonAgriculturalLandId',
                NonAgriculturalLandTotalPlotsArea INT  '$.NonAgriculturalLandTotalPlotsArea',
                NonAgriculturalLandUnitOfMeasureId INT  '$.NonAgriculturalLandUnitOfMeasureId',
                HasRealEstateId INT  '$.HasRealEstateId',
                UnitOfMeasureId INT  '$.UnitOfMeasureId',
                IsNonIdpLivingAroundCampId INT  '$.IsNonIdpLivingAroundCampId',
                ChangeLivingArrangementId INT  '$.ChangeLivingArrangementId',
                IsToiletFacilitySharedOtherId INT  '$.IsToiletFacilitySharedOtherId',
                ToiletFacilitySharedBy INT  '$.ToiletFacilitySharedBy',
                RoofMaterialId INT  '$.RoofMaterialId',
                RoofOther VARCHAR(50)  '$.RoofOther',
                FloorMaterialId INT  '$.FloorMaterialId',
                FloorOther VARCHAR(50)  '$.FloorOther',
                HeadOnLivestockMonthsAway INT  '$.HeadOnLivestockMonthsAway',
                AnyMemberFishId INT  '$.AnyMemberFishId',
                WallTypeId INT  '$.WallTypeId',
                WallTypeOther VARCHAR(50)  '$.WallTypeOther',
                HouseHoldRaiseLivestockId INT  '$.RaiseLivestockId',
                IsNomadHouseholdId INT  '$.IsNomadHouseholdId',
                OriginStateId INT  '$.OriginStateId',
                OriginDistrictId INT  '$.OriginDistrictId',
                OriginRegionId INT  '$.OriginRegionId',
                IdpCampId INT  '$.IdpCampId',
                ReturneeFromId INT  '$.ReturneeFromId',
                ReturneeStateId INT  '$.ReturneeStateId',
                ReturneeDistrictId INT  '$.ReturneeDistrictId',
                ReturneeCountryId INT  '$.ReturneeCountryId',
                OtherReturneeCountry VARCHAR(50)  '$.OtherReturneeCountry',
                IsRefugeeId INT  '$.IsRefugeeId',
                RefugeeCountryId INT  '$.RefugeeCountryId',
                OtherRefugeeCountry VARCHAR(50)  '$.OtherRefugeeCountry',
                WaterSourceTimeId INT  '$.WaterSourceTimeId',
                MainIncomeSourceId INT '$.MainIncomeSourceId',
                OtherIncomeSources VARCHAR(50)  '$.OtherIncomeSources',
                DrySeasonWaterSourceId INT  '$.DrySeasonWaterSourceId',
                DrySeasonWaterSourceTimeId INT  '$.DrySeasonWaterSourceTimeId'
            )T1
       ) T1
        END




        IF NOT EXISTS (SELECT 1
        FROM ThirdPartyHouseholdServices
        WHERE HouseholdId=@Id)
    BEGIN
                -- Insert Household Services
                INSERT INTO ThirdPartyHouseholdServices
                        (HouseholdId,PrimarySchoolNearbyId,QuranicSchoolNearById,HealthFacilityTravelTimeId,ClinicFrequencyId,HealthFacilityDistance)
                SELECT @Id, T1.PrimarySchoolNearbyId, T1.QuranicSchoolNearById, T1.HealthFacilityTravelTimeId, T1.ClinicFrequencyId, T1.HealthFacilityDistance
                FROM
                        (    
                    SELECT *
                        FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdServices  nvarchar(max)  '$.HouseholdServices' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdServices) WITH 
                    (
                        PrimarySchoolNearbyId INT  '$.PrimarySchoolNearbyId',
                        QuranicSchoolNearById INT  '$.QuranicSchoolNearById',
                        ClinicFrequencyId INT  '$.ClinicFrequencyId',
                        HealthFacilityTravelTimeId INT  '$.HealthFacilityTravelTimeId',
                        HealthFacilityDistance INT  '$.HealthFacilityDistance'
                        
                    )T1
                )T1

        END
 ELSE 
    BEGIN
     UPDATE T0 SET 
     T0.HouseholdId = @Id,
     T0.PrimarySchoolNearbyId = T1.PrimarySchoolNearbyId,
     T0.QuranicSchoolNearById = T1.QuranicSchoolNearById,
     T0.HealthFacilityTravelTimeId = T1.HealthFacilityTravelTimeId,
     T0.ClinicFrequencyId = T1.ClinicFrequencyId,
     T0.HealthFacilityDistance = T1.HealthFacilityDistance 
     FROM ThirdPartyHouseholdServices T0
                        INNER JOIN (    
                    SELECT *, @Id AS HouseholdId
                        FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdServices  nvarchar(max)  '$.HouseholdServices' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdServices) WITH 
                    (
                        PrimarySchoolNearbyId INT  '$.PrimarySchoolNearbyId',
                        QuranicSchoolNearById INT  '$.QuranicSchoolNearById',
                        ClinicFrequencyId INT  '$.ClinicFrequencyId',
                        HealthFacilityTravelTimeId INT  '$.HealthFacilityTravelTimeId',
                        HealthFacilityDistance INT  '$.HealthFacilityDistance'
                        
                    )T1
                )T1 ON T0.HouseholdId = T1.HouseholdId WHERE T0.HouseholdId = @Id

        END



        IF NOT EXISTS (SELECT 1
        FROM ThirdPartyHouseholdAssets T1
                INNER JOIN (SELECT *
                FROM OPENJSON(@HouseHoldJson)  WITH  
    (
                    HouseholdAssets  nvarchar(max)  '$.HouseholdAssets' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdAssets) WITH 
                    (
                        AssetId INT  '$.AssetId',
                        AssetTypeId INT  '$.AssetTypeId',
                        AssetNumber INT  '$.AssetNumber'
                    )T1
           )T2 ON T1.AssetTypeId = T2.AssetTypeId AND T1.AssetId = T2.AssetId
        WHERE T1.HouseholdId=@Id 
        )
  BEGIN
                -- Insert Household Assets
                INSERT INTO ThirdPartyHouseholdAssets
                        (HouseholdId,AssetId,AssetTypeId,AssetNumber)
                SELECT DISTINCT @Id, T1.AssetId, T1.AssetTypeId, T1.AssetNumber
                FROM
                        (    
                    SELECT *
                        FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdAssets  nvarchar(max)  '$.HouseholdAssets' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdAssets) WITH 
                    (
                        AssetId INT  '$.AssetId',
                        AssetTypeId INT  '$.AssetTypeId',
                        AssetNumber INT  '$.AssetNumber'
                    )T1
                )T1
        END
 ELSE 
BEGIN

 UPDATE T0 SET
 T0.HouseholdId = @Id,
 T0.AssetId = T1.AssetId,
 T0.AssetTypeId = T1.AssetTypeId,
 T0.AssetNumber = T1.AssetNumber
  FROM ThirdPartyHouseholdAssets T0
                        INNER JOIN (    
                    SELECT *, @Id AS HouseholdId
                        FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdAssets  nvarchar(max)  '$.HouseholdAssets' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdAssets) WITH 
                    (
                        AssetId INT  '$.AssetId',
                        AssetTypeId INT  '$.AssetTypeId',
                        AssetNumber INT  '$.AssetNumber'
                    )T1
                )T1 ON T0.AssetTypeId = T1.AssetTypeId AND T0.AssetId = T1.AssetId  WHERE T0.HouseholdId = @Id

        END


        IF NOT EXISTS (SELECT 1
        FROM ThirdPartyHouseholdIncomes T0
                INNER JOIN (    
                    SELECT T1.IncomeTypeId
                FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdIncomes  nvarchar(max)  '$.HouseholdIncomes' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdIncomes) WITH 
                    (
                        IncomeTypeId INT  '$.IncomeTypeId'
                    )T1
                )T1 ON T0.IncomeTypeId = T1.IncomeTypeId
        WHERE T0.HouseholdId=@Id)
BEGIN
                -- Insert Household Incomes
                INSERT INTO ThirdPartyHouseholdIncomes
                        (HouseholdId,IncomeTypeId)
                SELECT DISTINCT @Id, T1.IncomeTypeId
                FROM
                        (    
                    SELECT *
                        FROM OPENJSON(@HouseHoldJson)  WITH  
                    (
                    HouseholdIncomes  nvarchar(max)  '$.HouseholdIncomes' as JSON
                    )
                    OUTER APPLY OPENJSON (HouseholdIncomes) WITH 
                    (
                        IncomeTypeId INT  '$.IncomeTypeId'
                    )T1
                )T1
        END
 ELSE 
    BEGIN

   UPDATE T0 SET
    T0.HouseholdId = @Id,
    T0.IncomeTypeId = T1.IncomeTypeId
    FROM ThirdPartyHouseholdIncomes T0
    INNER JOIN (    
            SELECT *, @Id AS HouseholdId
                        FROM OPENJSON(@HouseHoldJson)  WITH  
            (
            HouseholdIncomes  nvarchar(max)  '$.HouseholdIncomes' as JSON
            )
            OUTER APPLY OPENJSON (HouseholdIncomes) WITH 
     (
                IncomeTypeId INT  '$.IncomeTypeId'
            )T1
        )T1 ON T0.IncomeTypeId=T1.IncomeTypeId WHERE T0.HouseholdId = @Id
        END


        --Update Applicant Details
        UPDATE T1
    SET T1.ApplicantId = T2.MemberId
    FROM ThirdPartyHouseholds T1
                INNER JOIN (
         SELECT T3.MemberSerialNumber, T4.Id AS MemberId, T4.HouseholdId, T3.ApplicantId
                FROM OPENJSON(@HouseHoldJson) 
        WITH (
               RegistrationMembers  nvarchar(max)  '$.HouseholdMembers' as JSON
			 )
			 OUTER APPLY OPENJSON (RegistrationMembers) WITH 
			 (
                ApplicantId INT  '$.Id',
	        MemberUniqueId VARCHAR(50)  '$.MemberUniqueId',
                MemberSerialNumber VARCHAR(50)  '$.SerialNumber'
            )T3 INNER JOIN ThirdPartyHouseholdMembers T4 ON T3.MemberSerialNumber = T4.SerialNumber 
             AND T3.MemberUniqueId = T4.MemberUniqueId
                WHERE T4.HouseholdId = @Id AND T3.ApplicantId = @ApplicantId
        )T2 ON T1.Id = T2.HouseholdId   WHERE T1.Id = @Id



       
       Update ThirdPartySampleDetails Set StatusId = @RegisteredStatusId,RegisteredOn=GETDATE(),RegisteredById =@EnumeratorId WHERE Id =@ThirdPartySampleDetailId 

       Update AssignedEnumeratorHouseholds Set StatusId = @RegisteredStatusId,ModifiedOn=GETDATE() 
       WHERE ThirdPartySampleDetailId =@ThirdPartySampleDetailId 
       AND EnumeratorId = @EnumeratorId

END
    
    IF @@ERROR>0
   BEGIN
        ROLLBACK TRAN
END
		ELSE
		BEGIN
        COMMIT TRAN
        SELECT 0 AS StatusId, 'Success' AS [Description], @Id AS HouseholdId
END

