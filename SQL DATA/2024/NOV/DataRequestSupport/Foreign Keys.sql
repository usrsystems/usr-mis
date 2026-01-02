ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_Communities_CommunityId] FOREIGN KEY([CommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_Devices_DeviceId] FOREIGN KEY([DeviceId]) 
REFERENCES [dbo].[Devices] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY([GrievanceTaskId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceCategories] WITH CHECK ADD CONSTRAINT [FK_GrievanceCategories_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceCategories] WITH CHECK ADD CONSTRAINT [FK_GrievanceCategories_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] WITH CHECK ADD CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId]) 
REFERENCES [dbo].[RegistrationCentres] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] WITH CHECK ADD CONSTRAINT [FK_GrievanceCategoryTasks_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId]) 
REFERENCES [dbo].[RegistrationPeriods] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceCategoryTasks] WITH CHECK ADD CONSTRAINT [FK_GrievanceCategoryTasks_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_AlternatePhoneOwnershipId] FOREIGN KEY([AlternatePhoneOwnershipId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_Grievances_GrievanceId] FOREIGN KEY([GrievanceId]) 
REFERENCES [dbo].[Grievances] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_CommunityResidenceDurationId] FOREIGN KEY([CommunityResidenceDurationId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_DuplicateReasonId] FOREIGN KEY([DuplicateReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_HasAlternatePhoneId] FOREIGN KEY([HasAlternatePhoneId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY([ClaimantGenderId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY([ClaimantTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHeadId] FOREIGN KEY([IsApplicantHeadId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsAnonymousId] FOREIGN KEY([IsAnonymousId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_IsApplicantHHMemberId] FOREIGN KEY([IsApplicantHHMemberId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDetails] WITH CHECK ADD CONSTRAINT [FK_GrievanceDetails_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY([IsUsrRegisteredId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_PhoneOwnershipId] FOREIGN KEY([PhoneOwnershipId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDocuments] WITH CHECK ADD CONSTRAINT [FK_GrievanceDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDocuments] WITH CHECK ADD CONSTRAINT [FK_GrievanceDocuments_GrievanceActions_GrievanceActionId] FOREIGN KEY([GrievanceActionId]) 
REFERENCES [dbo].[GrievanceActions] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_ResideInCommunityId] FOREIGN KEY([ResideInCommunityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDocuments] WITH CHECK ADD CONSTRAINT [FK_GrievanceDocuments_Grievances_GrievanceId] FOREIGN KEY([GrievanceId]) 
REFERENCES [dbo].[Grievances] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceDocuments] WITH CHECK ADD CONSTRAINT [FK_GrievanceDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_SystemCodeDetails_SurveyConsentedId] FOREIGN KEY([SurveyConsentedId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_AllocatedToId] FOREIGN KEY([AllocatedToId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdServices] WITH CHECK ADD CONSTRAINT [FK_HouseholdServices_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdServices] WITH CHECK ADD CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_ClinicFrequencyId] FOREIGN KEY([ClinicFrequencyId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_ClosedById] FOREIGN KEY([ClosedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetRoleClaims] WITH CHECK ADD CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) 
REFERENCES [dbo].[AspNetRoles] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdServices] WITH CHECK ADD CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_HealthFacilityTravelTimeId] FOREIGN KEY([HealthFacilityTravelTimeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetRoles] WITH CHECK ADD CONSTRAINT [FK_AspNetRoles_SystemCodeDetails_AccessLevelId] FOREIGN KEY([AccessLevelId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdServices] WITH CHECK ADD CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_PrimarySchoolNearbyId] FOREIGN KEY([PrimarySchoolNearbyId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUserClaims] WITH CHECK ADD CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdServices] WITH CHECK ADD CONSTRAINT [FK_HouseholdServices_SystemCodeDetails_QuranicSchoolNearById] FOREIGN KEY([QuranicSchoolNearById]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_AspNetUsers_ResolvedById] FOREIGN KEY([ResolvedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUserLogins] WITH CHECK ADD CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdSynchronizations] WITH CHECK ADD CONSTRAINT [FK_HouseholdSynchronizations_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_Communities_VillageId] FOREIGN KEY([VillageId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) 
REFERENCES [dbo].[AspNetRoles] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdSynchronizations] WITH CHECK ADD CONSTRAINT [FK_HouseholdSynchronizations_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId]) 
REFERENCES [dbo].[RegistrationPeriods] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataUrgencyId] FOREIGN KEY([DataUrgencyId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_WelfareScoreExpressionId] FOREIGN KEY([WelfareScoreExpressionId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUsers] WITH CHECK ADD CONSTRAINT [FK_AspNetUsers_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) 
REFERENCES [dbo].[AspNetRoles] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUsers] WITH CHECK ADD CONSTRAINT [FK_AspNetUsers_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_AdmissibilityId] FOREIGN KEY([AdmissibilityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUsers] WITH CHECK ADD CONSTRAINT [FK_AspNetUsers_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantGenderId] FOREIGN KEY([ClaimantGenderId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[AspNetUserTokens] WITH CHECK ADD CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_PartnerProgrammes_ProgrammeId] FOREIGN KEY([ProgrammeId]) 
REFERENCES [dbo].[PartnerProgrammes] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_ClaimantTypeId] FOREIGN KEY([ClaimantTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[AuditTrail] WITH CHECK ADD CONSTRAINT [FK_AuditTrail_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_Households_UpdateId] FOREIGN KEY([UpdateId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_ExludePreviousHouseholdsId] FOREIGN KEY([ExludePreviousHouseholdsId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeDocuments] WITH CHECK ADD CONSTRAINT [FK_ChangeDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId]) 
REFERENCES [dbo].[RegistrationCentres] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_FeedbackOutcomeId] FOREIGN KEY([FeedbackOutcomeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeDocuments] WITH CHECK ADD CONSTRAINT [FK_ChangeDocuments_Changes_ChangeId] FOREIGN KEY([ChangeId]) 
REFERENCES [dbo].[Changes] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_CRFFormatTypeId] FOREIGN KEY([CRFFormatTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCategoryId] FOREIGN KEY([GrievanceCategoryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeDocuments] WITH CHECK ADD CONSTRAINT [FK_ChangeDocuments_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdUpdates] WITH CHECK ADD CONSTRAINT [FK_HouseholdUpdates_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceCommunicationModeId] FOREIGN KEY([GrievanceCommunicationModeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeHistory] WITH CHECK ADD CONSTRAINT [FK_ChangeHistory_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HWSConstants] WITH CHECK ADD CONSTRAINT [FK_HWSConstants_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceStatusId] FOREIGN KEY([GrievanceStatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeHistory] WITH CHECK ADD CONSTRAINT [FK_ChangeHistory_Changes_ChangeId] FOREIGN KEY([ChangeId]) 
REFERENCES [dbo].[Changes] ([Id]) 
GO
ALTER TABLE [dbo].[HWSConstants] WITH CHECK ADD CONSTRAINT [FK_HWSConstants_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_GrievanceTaskId] FOREIGN KEY([GrievanceTaskId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeHistory] WITH CHECK ADD CONSTRAINT [FK_ChangeHistory_Communities_CommunityId] FOREIGN KEY([CommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[HWSConstants] WITH CHECK ADD CONSTRAINT [FK_HWSConstants_SystemCodeDetails_PMTParameterId] FOREIGN KEY([PMTParameterId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_IsAnonymousId] FOREIGN KEY([IsAnonymousId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeHistory] WITH CHECK ADD CONSTRAINT [FK_ChangeHistory_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HWSScores] WITH CHECK ADD CONSTRAINT [FK_HWSScores_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_IsUsrRegisteredId] FOREIGN KEY([IsUsrRegisteredId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeNotes] WITH CHECK ADD CONSTRAINT [FK_ChangeNotes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HWSScores] WITH CHECK ADD CONSTRAINT [FK_HWSScores_HWSConstants_HWSConstantId] FOREIGN KEY([HWSConstantId]) 
REFERENCES [dbo].[HWSConstants] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_ReasonId] FOREIGN KEY([ReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ChangeNotes] WITH CHECK ADD CONSTRAINT [FK_ChangeNotes_Changes_ChangeId] FOREIGN KEY([ChangeId]) 
REFERENCES [dbo].[Changes] ([Id]) 
GO
ALTER TABLE [dbo].[HWSWeights] WITH CHECK ADD CONSTRAINT [FK_HWSWeights_HWSConstants_HWSConstantId] FOREIGN KEY([HWSConstantId]) 
REFERENCES [dbo].[HWSConstants] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_RejectionReasonId] FOREIGN KEY([RejectionReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HWSWeights] WITH CHECK ADD CONSTRAINT [FK_HWSWeights_SystemCodeDetails_CategoryId] FOREIGN KEY([CategoryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_SexId] FOREIGN KEY([SexId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[IDPs] WITH CHECK ADD CONSTRAINT [FK_IDPs_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[IDPs] WITH CHECK ADD CONSTRAINT [FK_IDPs_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Grievances] WITH CHECK ADD CONSTRAINT [FK_Grievances_SystemCodes_ChannelId] FOREIGN KEY([ChannelId]) 
REFERENCES [dbo].[SystemCodes] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_Communities_CommunityId] FOREIGN KEY([CommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[IDPs] WITH CHECK ADD CONSTRAINT [FK_IDPs_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdAssets] WITH CHECK ADD CONSTRAINT [FK_HouseholdAssets_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_Communities_UpdatedCommunityId] FOREIGN KEY([UpdatedCommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdAssets] WITH CHECK ADD CONSTRAINT [FK_HouseholdAssets_SystemCodeDetails_AssetId] FOREIGN KEY([AssetId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_Districts_ReporterDistrictId] FOREIGN KEY([ReporterDistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[MemberAgricultureActivities] WITH CHECK ADD CONSTRAINT [FK_MemberAgricultureActivities_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdAssets] WITH CHECK ADD CONSTRAINT [FK_HouseholdAssets_SystemCodes_AssetTypeId] FOREIGN KEY([AssetTypeId]) 
REFERENCES [dbo].[SystemCodes] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_HouseholdMembers_DeceasedMemberId] FOREIGN KEY([DeceasedMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[MemberAgricultureActivities] WITH CHECK ADD CONSTRAINT [FK_MemberAgricultureActivities_SystemCodeDetails_AgricultureActivityId] FOREIGN KEY([AgricultureActivityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_Districts_OriginDistrictId] FOREIGN KEY([OriginDistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[MemberFingerPrints] WITH CHECK ADD CONSTRAINT [FK_MemberFingerPrints_HouseholdMembers_HouseholdMemberId] FOREIGN KEY([HouseholdMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_Districts_ReturneeDistrictId] FOREIGN KEY([ReturneeDistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_HouseholdMembers_UpdatedMemberId] FOREIGN KEY([UpdatedMemberId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[MemberFingerPrints] WITH CHECK ADD CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_FingerTypeId] FOREIGN KEY([FingerTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[MemberFingerPrints] WITH CHECK ADD CONSTRAINT [FK_MemberFingerPrints_SystemCodeDetails_HandTypeId] FOREIGN KEY([HandTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_States_OriginStateId] FOREIGN KEY([OriginStateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_SystemCodeDetails_ChangeTypeId] FOREIGN KEY([ChangeTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerDocuments] WITH CHECK ADD CONSTRAINT [FK_PartnerDocuments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_States_ReturneeStateId] FOREIGN KEY([ReturneeStateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerDocuments] WITH CHECK ADD CONSTRAINT [FK_PartnerDocuments_Partners_PartnerId] FOREIGN KEY([PartnerId]) 
REFERENCES [dbo].[Partners] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_AnyMemberFishId] FOREIGN KEY([AnyMemberFishId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedBySexId] FOREIGN KEY([ReportedBySexId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerDocuments] WITH CHECK ADD CONSTRAINT [FK_PartnerDocuments_SystemCodeDetails_DocumentTypeId] FOREIGN KEY([DocumentTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ChangeLivingArrangementId] FOREIGN KEY([ChangeLivingArrangementId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_SystemCodeDetails_ReportedByTypeId] FOREIGN KEY([ReportedByTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ElectricitySourceId] FOREIGN KEY([ElectricitySourceId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Changes] WITH CHECK ADD CONSTRAINT [FK_Changes_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_EnergySourceId] FOREIGN KEY([EnergySourceId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Communities] WITH CHECK ADD CONSTRAINT [FK_Communities_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_Partners_PartnerId] FOREIGN KEY([PartnerId]) 
REFERENCES [dbo].[Partners] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_FloorMaterialId] FOREIGN KEY([FloorMaterialId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Communities] WITH CHECK ADD CONSTRAINT [FK_Communities_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BeneficiaryTypeId] FOREIGN KEY([BeneficiaryTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasLandAccessId] FOREIGN KEY([HasLandAccessId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Communities] WITH CHECK ADD CONSTRAINT [FK_Communities_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasNonAgriculturalLandId] FOREIGN KEY([HasNonAgriculturalLandId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Communities] WITH CHECK ADD CONSTRAINT [FK_Communities_SystemCodeDetails_DesignationId] FOREIGN KEY([DesignationId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_ExitReasonId] FOREIGN KEY([ExitReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasRealEstateId] FOREIGN KEY([HasRealEstateId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationListDetails_AspNetUsers_ActionedById] FOREIGN KEY([ActionedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerProgrammes] WITH CHECK ADD CONSTRAINT [FK_PartnerProgrammes_SystemCodeDetails_PaymentFrequencyId] FOREIGN KEY([PaymentFrequencyId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HasToiletFacilityId] FOREIGN KEY([HasToiletFacilityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationListDetails_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY([CommunityValidationListId]) 
REFERENCES [dbo].[CommunityValidationLists] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseHoldRaiseLivestockId] FOREIGN KEY([HouseHoldRaiseLivestockId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationListDetails_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseOwnershipId] FOREIGN KEY([HouseOwnershipId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_ReasonId] FOREIGN KEY([ReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_HouseTypeId] FOREIGN KEY([HouseTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationListDetails] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationListDetails_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_SystemCodeDetails_PartnerTypeId] FOREIGN KEY([PartnerTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IdpCampId] FOREIGN KEY([IdpCampId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationLists] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationLists_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_SystemCodeDetails_RegistrationReasonId] FOREIGN KEY([RegistrationReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsHouseholdReturneeId] FOREIGN KEY([IsHouseholdReturneeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationLists] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationLists_Communities_CommunityId] FOREIGN KEY([CommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[Partners] WITH CHECK ADD CONSTRAINT [FK_Partners_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsIdpHouseholdId] FOREIGN KEY([IsIdpHouseholdId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationLists] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationLists_CommunityValidations_CommunityValidationId] FOREIGN KEY([CommunityValidationId]) 
REFERENCES [dbo].[CommunityValidations] ([Id]) 
GO
ALTER TABLE [dbo].[PartnerUsers] WITH CHECK ADD CONSTRAINT [FK_PartnerUsers_Partners_PartnerId] FOREIGN KEY([PartnerId]) 
REFERENCES [dbo].[Partners] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsLivingInIdpCampId] FOREIGN KEY([IsLivingInIdpCampId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidationLists] WITH CHECK ADD CONSTRAINT [FK_CommunityValidationLists_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Regions] WITH CHECK ADD CONSTRAINT [FK_Regions_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNomadHouseholdId] FOREIGN KEY([IsNomadHouseholdId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Regions] WITH CHECK ADD CONSTRAINT [FK_Regions_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsNonIdpLivingAroundCampId] FOREIGN KEY([IsNonIdpLivingAroundCampId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Regions] WITH CHECK ADD CONSTRAINT [FK_Regions_States_StateId] FOREIGN KEY([StateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsRefugeeId] FOREIGN KEY([IsRefugeeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_Communities_CommunityId] FOREIGN KEY([CommunityId]) 
REFERENCES [dbo].[Communities] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationCentres_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_IsToiletFacilitySharedOtherId] FOREIGN KEY([IsToiletFacilitySharedOtherId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationCentres_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_LandOwnershipId] FOREIGN KEY([LandOwnershipId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_Regions_RegionId] FOREIGN KEY([RegionId]) 
REFERENCES [dbo].[Regions] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationCentres_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_MainIncomeSourceId] FOREIGN KEY([MainIncomeSourceId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_States_StateId] FOREIGN KEY([StateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationCentres_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_NonAgriculturalLandUnitOfMeasureId] FOREIGN KEY([NonAgriculturalLandUnitOfMeasureId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CommunityValidations] WITH CHECK ADD CONSTRAINT [FK_CommunityValidations_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[CrfHouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_CrfHouseholdMembers_ScopeDataImports_ImportId] FOREIGN KEY([ImportId]) 
REFERENCES [dbo].[ScopeDataImports] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationCentres_States_StateId] FOREIGN KEY([StateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RefugeeCountryId] FOREIGN KEY([RefugeeCountryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[County] WITH CHECK ADD CONSTRAINT [FK_County_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationCentres_CentreId] FOREIGN KEY([CentreId]) 
REFERENCES [dbo].[RegistrationCentres] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeCountryId] FOREIGN KEY([ReturneeCountryId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[County] WITH CHECK ADD CONSTRAINT [FK_County_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationPeriodCentres] WITH CHECK ADD CONSTRAINT [FK_RegistrationPeriodCentres_RegistrationPeriods_PeriodId] FOREIGN KEY([PeriodId]) 
REFERENCES [dbo].[RegistrationPeriods] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ReturneeFromId] FOREIGN KEY([ReturneeFromId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[County] WITH CHECK ADD CONSTRAINT [FK_County_States_StateId] FOREIGN KEY([StateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationPeriods] WITH CHECK ADD CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_RoofMaterialId] FOREIGN KEY([RoofMaterialId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_AspNetUsers_ClosedById] FOREIGN KEY([ClosedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationPeriods] WITH CHECK ADD CONSTRAINT [FK_RegistrationPeriods_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_ToiletId] FOREIGN KEY([ToiletId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[RegistrationPeriods] WITH CHECK ADD CONSTRAINT [FK_RegistrationPeriods_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_UnitOfMeasureId] FOREIGN KEY([UnitOfMeasureId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[RoleProfiles] WITH CHECK ADD CONSTRAINT [FK_RoleProfiles_SystemTasks_TaskId] FOREIGN KEY([TaskId]) 
REFERENCES [dbo].[SystemTasks] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceId] FOREIGN KEY([WaterSourceId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_SystemCodeDetails_CauseId] FOREIGN KEY([CauseId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeDataImports] WITH CHECK ADD CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdCharacteristics] WITH CHECK ADD CONSTRAINT [FK_HouseholdCharacteristics_SystemCodeDetails_WaterSourceTimeId] FOREIGN KEY([WaterSourceTimeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_SystemCodeDetails_NotificationMethodId] FOREIGN KEY([NotificationMethodId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeDataImports] WITH CHECK ADD CONSTRAINT [FK_ScopeDataImports_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdDuplicates] WITH CHECK ADD CONSTRAINT [FK_HouseholdDuplicates_Households_DuplicateId] FOREIGN KEY([DuplicateId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[DataBreaches] WITH CHECK ADD CONSTRAINT [FK_DataBreaches_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeDataImports] WITH CHECK ADD CONSTRAINT [FK_ScopeDataImports_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolmentDetails_HouseholdEnrolments_HouseholdEnrolmentId] FOREIGN KEY([HouseholdEnrolmentId]) 
REFERENCES [dbo].[HouseholdEnrolments] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequestDetails] WITH CHECK ADD CONSTRAINT [FK_DataRequestDetails_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId]) 
REFERENCES [dbo].[DataRequests] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeDataImports] WITH CHECK ADD CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_FileTypeId] FOREIGN KEY([FileTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolmentDetails] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolmentDetails_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequestFields] WITH CHECK ADD CONSTRAINT [FK_DataRequestFields_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId]) 
REFERENCES [dbo].[DataRequests] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeDataImports] WITH CHECK ADD CONSTRAINT [FK_ScopeDataImports_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequestHouseholds] WITH CHECK ADD CONSTRAINT [FK_DataRequestHouseholds_DataRequests_DataRequestId] FOREIGN KEY([DataRequestId]) 
REFERENCES [dbo].[DataRequests] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeHouseholds] WITH CHECK ADD CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequestHouseholds] WITH CHECK ADD CONSTRAINT [FK_DataRequestHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeHouseholds] WITH CHECK ADD CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[ScopeHouseholds] WITH CHECK ADD CONSTRAINT [FK_ScopeHouseholds_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_FeedbackUpdateDetails_FeedbackUpdateDetailId] FOREIGN KEY([FeedbackUpdateDetailId]) 
REFERENCES [dbo].[FeedbackUpdateDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_Partners_PartnerId] FOREIGN KEY([PartnerId]) 
REFERENCES [dbo].[Partners] ([Id]) 
GO
ALTER TABLE [dbo].[States] WITH CHECK ADD CONSTRAINT [FK_States_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataFormatId] FOREIGN KEY([DataFormatId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[States] WITH CHECK ADD CONSTRAINT [FK_States_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY([EnrolmentStatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_DataTypeId] FOREIGN KEY([DataTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[SystemCodeDetails] WITH CHECK ADD CONSTRAINT [FK_SystemCodeDetails_SystemCodes_SystemCodeId] FOREIGN KEY([SystemCodeId]) 
REFERENCES [dbo].[SystemCodes] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ExitReasonId] FOREIGN KEY([ExitReasonId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataRequests] WITH CHECK ADD CONSTRAINT [FK_DataRequests_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[SystemTasks] WITH CHECK ADD CONSTRAINT [FK_SystemTasks_SystemTasks_ParentId] FOREIGN KEY([ParentId]) 
REFERENCES [dbo].[SystemTasks] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_GenderId] FOREIGN KEY([GenderId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrices] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Town] WITH CHECK ADD CONSTRAINT [FK_Town_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdEnrolments] WITH CHECK ADD CONSTRAINT [FK_HouseholdEnrolments_SystemCodeDetails_ProgrammeId] FOREIGN KEY([ProgrammeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrices] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[LocalizationResourceTranslations] WITH CHECK ADD CONSTRAINT [FK_LocalizationResourceTranslations_LocalizationResources_ResourceId] FOREIGN KEY([ResourceId]) 
REFERENCES [dbo].[LocalizationResources] ([Id]) 
GO
ALTER TABLE [dbo].[Town] WITH CHECK ADD CONSTRAINT [FK_Town_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdIncomes] WITH CHECK ADD CONSTRAINT [FK_HouseholdIncomes_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrices] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_DataRequestTypeId] FOREIGN KEY([DataRequestTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Town] WITH CHECK ADD CONSTRAINT [FK_Town_County_CountyId] FOREIGN KEY([CountyId]) 
REFERENCES [dbo].[County] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdIncomes] WITH CHECK ADD CONSTRAINT [FK_HouseholdIncomes_SystemCodeDetails_IncomeTypeId] FOREIGN KEY([IncomeTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrices] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrices_SystemCodeDetails_PartnerTypeId] FOREIGN KEY([PartnerTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[UsrHouseholds] WITH CHECK ADD CONSTRAINT [FK_UsrHouseholds_CommunityValidationLists_CommunityValidationListId] FOREIGN KEY([CommunityValidationListId]) 
REFERENCES [dbo].[CommunityValidationLists] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_FatherId] FOREIGN KEY([FatherId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrixDetails_DataSharingMatrices_DataSharingMatrixId] FOREIGN KEY([DataSharingMatrixId]) 
REFERENCES [dbo].[DataSharingMatrices] ([Id]) 
GO
ALTER TABLE [dbo].[UsrHouseholds] WITH CHECK ADD CONSTRAINT [FK_UsrHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_HouseholdMembers_MotherId] FOREIGN KEY([MotherId]) 
REFERENCES [dbo].[HouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[DataSharingMatrixDetails] WITH CHECK ADD CONSTRAINT [FK_DataSharingMatrixDetails_SystemCodeDetails_DataRequestFormatId] FOREIGN KEY([DataRequestFormatId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] WITH CHECK ADD CONSTRAINT [FK_VerificationVisitHouseholds_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[DataValidationExceptions] WITH CHECK ADD CONSTRAINT [FK_DataValidationExceptions_CrfHouseholdMembers_CrfHouseholdMemberId] FOREIGN KEY([CrfHouseholdMemberId]) 
REFERENCES [dbo].[CrfHouseholdMembers] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] WITH CHECK ADD CONSTRAINT [FK_VerificationVisitHouseholds_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_CurrentSchoolLevelId] FOREIGN KEY([CurrentSchoolLevelId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataValidationExceptions] WITH CHECK ADD CONSTRAINT [FK_DataValidationExceptions_CrfHouseholds_CrfHouseholdId] FOREIGN KEY([CrfHouseholdId]) 
REFERENCES [dbo].[CrfHouseholds] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] WITH CHECK ADD CONSTRAINT [FK_VerificationVisitHouseholds_Households_VerifiedHouseholdId] FOREIGN KEY([VerifiedHouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasAttendedSchoolId] FOREIGN KEY([HasAttendedSchoolId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[DataValidationExceptions] WITH CHECK ADD CONSTRAINT [FK_DataValidationExceptions_DataValidationRules_DataValidationRuleId] FOREIGN KEY([DataValidationRuleId]) 
REFERENCES [dbo].[DataValidationRules] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] WITH CHECK ADD CONSTRAINT [FK_VerificationVisitHouseholds_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasChronicIllnessId] FOREIGN KEY([HasChronicIllnessId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Devices] WITH CHECK ADD CONSTRAINT [FK_Devices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisitHouseholds] WITH CHECK ADD CONSTRAINT [FK_VerificationVisitHouseholds_VerificationVisits_VerificationVisitId] FOREIGN KEY([VerificationVisitId]) 
REFERENCES [dbo].[VerificationVisits] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasDisabilityId] FOREIGN KEY([HasDisabilityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Devices] WITH CHECK ADD CONSTRAINT [FK_Devices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasHealthInsuranceId] FOREIGN KEY([HasHealthInsuranceId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Devices] WITH CHECK ADD CONSTRAINT [FK_Devices_SystemCodeDetails_TypeId] FOREIGN KEY([TypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_Districts_DistrictId] FOREIGN KEY([DistrictId]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedPreNatalCareId] FOREIGN KEY([HasReceivedPreNatalCareId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Districts] WITH CHECK ADD CONSTRAINT [FK_Districts_Regions_RegionId] FOREIGN KEY([RegionId]) 
REFERENCES [dbo].[Regions] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_Regions_RegionId] FOREIGN KEY([RegionId]) 
REFERENCES [dbo].[Regions] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedTreatmentId] FOREIGN KEY([HasReceivedTreatmentId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorDevices] WITH CHECK ADD CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_RegistrationPeriods_RegistrationPeriodId] FOREIGN KEY([RegistrationPeriodId]) 
REFERENCES [dbo].[RegistrationPeriods] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasReceivedVaccineId] FOREIGN KEY([HasReceivedVaccineId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorDevices] WITH CHECK ADD CONSTRAINT [FK_EnumeratorDevices_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_States_StateId] FOREIGN KEY([StateId]) 
REFERENCES [dbo].[States] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HasWorkedInMonthId] FOREIGN KEY([HasWorkedInMonthId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorDevices] WITH CHECK ADD CONSTRAINT [FK_EnumeratorDevices_Devices_DeviceId] FOREIGN KEY([DeviceId]) 
REFERENCES [dbo].[Devices] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_HighestSchoolLevelId] FOREIGN KEY([HighestSchoolLevelId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorDevices] WITH CHECK ADD CONSTRAINT [FK_EnumeratorDevices_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[VerificationVisits] WITH CHECK ADD CONSTRAINT [FK_VerificationVisits_SystemCodeDetails_VerificationTypeId] FOREIGN KEY([VerificationTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IdentityTypeId] FOREIGN KEY([IdentityTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorDevices] WITH CHECK ADD CONSTRAINT [FK_EnumeratorDevices_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Villages] WITH CHECK ADD CONSTRAINT [FK_Villages_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsAttendingSchoolId] FOREIGN KEY([IsAttendingSchoolId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_AspNetRoles_RoleId] FOREIGN KEY([RoleId]) 
REFERENCES [dbo].[AspNetRoles] ([Id]) 
GO
ALTER TABLE [dbo].[Villages] WITH CHECK ADD CONSTRAINT [FK_Villages_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsFatherResidentId] FOREIGN KEY([IsFatherResidentId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Villages] WITH CHECK ADD CONSTRAINT [FK_Villages_Town_TownId] FOREIGN KEY([TownId]) 
REFERENCES [dbo].[Town] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsJobSearchingId] FOREIGN KEY([IsJobSearchingId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsLactatingId] FOREIGN KEY([IsLactatingId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Programmes] WITH CHECK ADD CONSTRAINT [FK_Programmes_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMalnutritionedId] FOREIGN KEY([IsMalnutritionedId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_AspNetUsers_UserId] FOREIGN KEY([UserId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Programmes] WITH CHECK ADD CONSTRAINT [FK_Programmes_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsMotherResidentId] FOREIGN KEY([IsMotherResidentId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_Enumerators_SupervisorId] FOREIGN KEY([SupervisorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_IsPregnantId] FOREIGN KEY([IsPregnantId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_RegistrationCentres_RegistrationCentreId] FOREIGN KEY([RegistrationCentreId]) 
REFERENCES [dbo].[RegistrationCentres] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsDOBId] FOREIGN KEY([KnowsDOBId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[Enumerators] WITH CHECK ADD CONSTRAINT [FK_Enumerators_SystemCodeDetails_AccessTypeId] FOREIGN KEY([AccessTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_KnowsMonthOfBirthId] FOREIGN KEY([KnowsMonthOfBirthId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[EnumeratorTestData] WITH CHECK ADD CONSTRAINT [FK_EnumeratorTestData_Enumerators_EnumeratorId] FOREIGN KEY([EnumeratorId]) 
REFERENCES [dbo].[Enumerators] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MaritalStatusId] FOREIGN KEY([MaritalStatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedBackBenefits] WITH CHECK ADD CONSTRAINT [FK_FeedBackBenefits_FeedbackUpdateDetails_DetailId] FOREIGN KEY([DetailId]) 
REFERENCES [dbo].[FeedbackUpdateDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanReadId] FOREIGN KEY([MemberCanReadId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedBackBenefits] WITH CHECK ADD CONSTRAINT [FK_FeedBackBenefits_SystemCodeDetails_BenefitTypeId] FOREIGN KEY([BenefitTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_Programmes_ProgrammeId] FOREIGN KEY([ProgrammeId]) 
REFERENCES [dbo].[Programmes] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MemberCanWriteId] FOREIGN KEY([MemberCanWriteId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_Districts_DistrictId1] FOREIGN KEY([DistrictId1]) 
REFERENCES [dbo].[Districts] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthMainActivityId] FOREIGN KEY([MonthMainActivityId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_FeedbackUpdates_FeedbackUpdateId] FOREIGN KEY([FeedbackUpdateId]) 
REFERENCES [dbo].[FeedbackUpdates] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_MonthOfBirthId] FOREIGN KEY([MonthOfBirthId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_EnrolmentStatusId] FOREIGN KEY([EnrolmentStatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_RelationshipId] FOREIGN KEY([RelationshipId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdateDetails] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdateDetails_SystemCodeDetails_GenderId] FOREIGN KEY([GenderId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SectorId] FOREIGN KEY([SectorId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_SexId] FOREIGN KEY([SexId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdates] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMembers] WITH CHECK ADD CONSTRAINT [FK_HouseholdMembers_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdates] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdates_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMonthsAway] WITH CHECK ADD CONSTRAINT [FK_HouseholdMonthsAway_Households_HouseholdId] FOREIGN KEY([HouseholdId]) 
REFERENCES [dbo].[Households] ([Id]) 
GO
ALTER TABLE [dbo].[FeedbackUpdates] WITH CHECK ADD CONSTRAINT [FK_FeedbackUpdates_SystemCodeDetails_StatusId] FOREIGN KEY([StatusId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[HouseholdMonthsAway] WITH CHECK ADD CONSTRAINT [FK_HouseholdMonthsAway_SystemCodeDetails_MonthId] FOREIGN KEY([MonthId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_AspNetUsers_AllocatedToId] FOREIGN KEY([AllocatedToId]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_AspNetUsers_ApprovedById] FOREIGN KEY([ApprovedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_AspNetUsers_CreatedById] FOREIGN KEY([CreatedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_Grievances_GrievanceId] FOREIGN KEY([GrievanceId]) 
REFERENCES [dbo].[Grievances] ([Id]) 
GO
ALTER TABLE [dbo].[Households] WITH CHECK ADD CONSTRAINT [FK_Households_AspNetUsers_ModifiedById] FOREIGN KEY([ModifiedById]) 
REFERENCES [dbo].[AspNetUsers] ([Id]) 
GO
ALTER TABLE [dbo].[GrievanceActions] WITH CHECK ADD CONSTRAINT [FK_GrievanceActions_SystemCodeDetails_ActionTypeId] FOREIGN KEY([ActionTypeId]) 
REFERENCES [dbo].[SystemCodeDetails] ([Id]) 
GO

