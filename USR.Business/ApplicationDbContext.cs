using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using USR.Business.Models;
using USR.Business.Views;

namespace USR.Business
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.UseModel(USR.Business.Models.ApplicationDbContextModel.Instance);

        }

        public DbSet<RegistrationTrackingHeader> RegistrationTrackingHeaders { get; set; }
        public DbSet<RegistrationTrackingDetail> RegistrationTrackingDetails { get; set; }
        public DbSet<UserGroupView> UserGroupView { get; set; }
        public DbSet<SystemTask> SystemTasks { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<RoleProfile> RoleProfiles { get; set; }
        public DbSet<SystemCode> SystemCodes { get; set; }
        public DbSet<SystemCodeDetail> SystemCodeDetails { get; set; }
        public DbSet<AuditTrail> AuditTrail { get; set; }

        /*Geo Locations*/
        public DbSet<State> States { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Community> Communities { get; set; }
        public DbSet<IDPCamp> IDPCamps { get; set; }

        /*Geo Locations*/
        public DbSet<Enumerator> Enumerators { get; set; }
        public DbSet<UnassignedDCTUsersView> UnassignedDCTUsersView { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<MasterDevicesImport> MasterDevicesImports { get; set; }
        public DbSet<DevicePosition> DevicePositions { get; set; }
        public DbSet<EnumeratorDevice> EnumeratorDevices { get; set; }
        public DbSet<EnumeratorFingerPrint> EnumeratorFingerPrints { get; set; }
        public DbSet<PartnerProgramme> PartnerProgrammes { get; set; }
        public DbSet<RegistrationCentre> RegistrationCentres { get; set; }
        public DbSet<RegistrationPlan> RegistrationPlans { get; set; }
        public DbSet<RegistrationPeriodCentre> RegistrationPeriodCentres { get; set; }
        public DbSet<RegistrationPlanPerformance> RegistrationPlanPerformances { get; set; }
        public DbSet<Cluster> Clusters { get; set; }
        public DbSet<ClusterView> ClustersView { get; set; }
        public DbSet<ClusterStateView> ClusterStatesView { get; set; }
        public DbSet<ClusterDistrictsView> ClusterDistrictsView { get; set; }
        public DbSet<ClusterCommunity> ClusterCommunities { get; set; }
        public DbSet<CommunityClusterAssignmentView> CommunityClusterAssignmentView { get; set; }
        public DbSet<RegistrationPlanCluster> RegistrationPlanClusters { get; set; }
        public DbSet<RegistrationPlanClustersView> RegistrationPlanClustersView { get; set; }
        public DbSet<RegistrationPlanState> RegistrationPlanStates { get; set; }
        public DbSet<RegistrationPlanStatesView> RegistrationPlanStatesView { get; set; }
        public DbSet<RegistrationPlanDistrict> RegistrationPlanDistricts { get; set; }
        public DbSet<RegistrationPlanDistrictsView> RegistrationPlanDistrictsView { get; set; }
        public DbSet<EnumerationArea> EnumerationAreas { get; set; }
        public DbSet<EnumerationTeam> EnumerationTeams { get; set; }
        public DbSet<EnumerationAreaCommunity> EnumerationAreaCommunities { get; set; }
        public DbSet<EnumerationTeamMember> EnumerationTeamMembers { get; set; }
        public DbSet<EnumerationTeamArea> EnumerationTeamAreas { get; set; }
        public DbSet<EnumerationAreaClosure> EnumerationAreaClosures { get; set; }
        public DbSet<DistrictPlanChange> DistrictPlanChanges { get; set; }
        public DbSet<DistrictPlanQAChange> DistrictPlanQAChanges { get; set; }
        public DbSet<SupervisorHouseholdsMonitoring> SupervisorHouseholdsMonitorings { get; set; }
        public DbSet<EnumerationAreasView> EnumerationAreasView { get; set; }

        /*Household Registration*/
        public DbSet<Household> Households { get; set; }
        public DbSet<ThirdPartyHousehold> ThirdPartyHouseholds { get; set; }
        public DbSet<DeclinedRegistration> DeclinedRegistrations { get; set; }
        public DbSet<ThirdPartyDeclinedRegistration> ThirdPartyDeclinedRegistrations { get; set; }
        public DbSet<HouseholdUpdate> HouseholdUpdates { get; set; }
        public DbSet<HouseholdMember> HouseholdMembers { get; set; }
        public DbSet<ThirdPartyHouseholdMember> ThirdPartyHouseholdMembers { get; set; }
        public DbSet<HouseholdFamilyTree> HouseholdFamilyTrees { get; set; }
        public DbSet<ThirdPartyHouseholdFamilyTree> ThirdPartyHouseholdFamilyTrees { get; set; }
        public DbSet<HouseholdMemberDisability> HouseholdMemberDisabilities { get; set; }
        public DbSet<ThirdPartyHouseholdMemberDisability> ThirdPartyHouseholdMemberDisabilities { get; set; }
        public DbSet<HouseholdApprovalEntry> HouseholdApprovalEntries { get; set; }
        public DbSet<ThirdPartyHouseholdApprovalEntry> ThirdPartyHouseholdApprovalEntries { get; set; }
        public DbSet<EnumeratorShadowingCheckList> EnumeratorShadowingCheckLists { get; set; }
        public DbSet<ThirdPartyEnumeratorShadowingCheckList> ThirdPartyEnumeratorShadowingCheckLists { get; set; }
        public DbSet<RegistrationErrorLog> RegistrationErrorLogs { get; set; }
        public DbSet<ThirdPartyRegistrationErrorLog> ThirdPartyRegistrationErrorLogs { get; set; }
        public DbSet<MemberAgricultureActivity> MemberAgricultureActivities { get; set; }
        public DbSet<ThirdPartyMemberAgricultureActivity> ThirdPartyMemberAgricultureActivities { get; set; }
        public DbSet<HouseholdMemberFingerPrint> HouseholdMemberFingerPrints { get; set; }
        public DbSet<ThirdPartyMemberFingerPrint> ThirdPartyHouseholdMemberFingerPrints { get; set; }
        public DbSet<HouseholdMemberMissingFingerPrint> HouseholdMemberMissingFingerPrints { get; set; }
        public DbSet<ThirdPartyHouseholdMemberMissingFingerPrint> ThirdPartyHouseholdMemberMissingFingerPrints { get; set; }
        public DbSet<DataRequestHousehold> DataRequestHouseholds { get; set; }
        public DbSet<HouseholdCharacteristic> HouseholdCharacteristics { get; set; }
        public DbSet<ThirdPartyHouseholdCharacteristic> ThirdPartyHouseholdCharacteristics { get; set; }
        public DbSet<HouseholdIncome> HouseholdIncomes { get; set; }
        public DbSet<ThirdPartyHouseholdIncome> ThirdPartyHouseholdIncomes { get; set; }
        public DbSet<HouseholdAsset> HouseholdAssets { get; set; }
        public DbSet<ThirdPartyHouseholdAsset> ThirdPartyHouseholdAssets { get; set; }
        public DbSet<HouseholdService> HouseholdServices { get; set; }
        public DbSet<ThirdPartyHouseholdService> ThirdPartyHouseholdServices { get; set; }
        public DbSet<HouseholdDuplicate> HouseholdDuplicates { get; set; }
        public DbSet<UsrHousehold> UsrHouseholds { get; set; }
        public DbSet<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public DbSet<CRFQuestion> CRFQuestions { get; set; }
        public DbSet<RandomSurveyResponse> RandomSurveyResponses { get; set; }
        public DbSet<ThirdPartyRandomSurveyResponse> ThirdPartyRandomSurveyResponses { get; set; }
        public DbSet<SurveyVerificationForm> SurveyVerificationForms { get; set; }
        public DbSet<SurveyVerificationResponse> SurveyVerificationResponses { get; set; }
        public DbSet<QASamplesView> QASamplesView { get; set; }

        /*Grievance*/
        public DbSet<DataRequestLog> DataRequestLogs { get; set; }
        public DbSet<Grievance> Grievances { get; set; }
        public DbSet<GrievanceDetail> GrievanceDetails { get; set; }
        public DbSet<GrievanceAction> GrievanceActions { get; set; }
        public DbSet<GrievanceDocument> GrievanceDocuments { get; set; }
        public DbSet<GrievanceCategoryTask> GrievanceCategoryTasks { get; set; }
        public DbSet<GrievanceCategory> GrievanceCategories { get; set; }
        public DbSet<VerificationVisit> VerificationVisits { get; set; }
        public DbSet<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }

        /*Data Sharing*/
        public DbSet<Partner> Partners { get; set; }
        public DbSet<PartnerDocument> PartnerDocuments { get; set; }
        public DbSet<PartnerUser> PartnerUsers { get; set; }
        public DbSet<DataRequest> DataRequests { get; set; }
        public DbSet<DataRequestDetail> DataRequestDetails { get; set; }
        public DbSet<DataRequestField> DataRequestFields { get; set; }
        public DbSet<DataSharingMatrix> DataSharingMatrices { get; set; }
        public DbSet<DataSharingMatrixDetail> DataSharingMatrixDetails { get; set; }
        public DbSet<DataSharingFormatView> DataSharingFormatView { get; set; }
        public DbSet<PartnerDataTypeView> PartnerDataTypeView { get; set; }
        public DbSet<HouseholdDataRequestView> HouseholdDataRequestView { get; set; }
        public DbSet<AssetDataRequestView> HouseholdAssetDataRequestView { get; set; }
        public DbSet<HouseholdIncomeDataRequestView> HouseholdIncomeDataRequestView { get; set; }
        public DbSet<ServicesDataRequestView> HouseholdServicesDataRequestView { get; set; }
        public DbSet<HouseholdMonthsAwayView> HouseholdMonthsAwayView { get; set; }
        public DbSet<HouseholdMembersDataRequestView> HouseholdMembersDataRequestView { get; set; }
        public DbSet<HouseholdCharacteristictsDataRequestView> HouseholdCharacteristictsDataRequestView { get; set; }

        /* Feedback i.e. Enrolment */
        public DbSet<HouseholdEnrolment> HouseholdEnrolments { get; set; }
        public DbSet<HouseholdEnrolmentDetail> HouseholdEnrolmentDetails { get; set; }
        public DbSet<FeedbackUpdate> FeedbackUpdates { get; set; }
        public DbSet<FeedbackUpdateDetail> FeedbackUpdateDetails { get; set; }
        public DbSet<FeedBackBenefit> FeedBackBenefits { get; set; }
        public DbSet<BeneficiaryEnrolmentView> BeneficiaryEnrolmentView { get; set; }
        public DbSet<EnrolledBeneficiaryView> EnrolledBeneficiaryView { get; set; }
        public DbSet<ExitedBeneficiaryView> ExitedBeneficiaryView { get; set; }
        public DbSet<SelfRegisteredEnumerator> SelfRegisteredEnumerators { get; set; }
        public DbSet<SelfRegisteredPartner> SelfRegisteredPartners { get; set; }
        public DbSet<MobileTranslation> MobileTranslations { get; set; }

        /* Test Data*/
        public DbSet<EnumeratorTestData> EnumeratorTestData { get; set; }
        public DbSet<EnumeratorTestDataDetail> EnumeratorTestDataDetail { get; set; }
        public DbSet<RawImport> RawImports { get; set; }
        public DbSet<ScopeDataImport> ScopeDataImports { get; set; }
        public DbSet<ScopeHousehold> ScopeHouseholds { get; set; }
        public DbSet<ScopeHouseholdMember> ScopeHouseholdMembers { get; set; }
        public DbSet<Village> Villages { get; set; }
        public DbSet<WfpHousehold> WfpHouseholds { get; set; }
        public DbSet<WfpHouseholdMember> WfpHouseholdMembers { get; set; }
        public DbSet<DataValidationRule> DataValidationRules { get; set; }
        public DbSet<DataValidationException> DataValidationExceptions { get; set; }
        public DbSet<CrfHouseholdMemberExceptionView> CrfHouseholdMemberExceptionView { get; set; }
        public DbSet<CrfHouseholdExceptionView> CrfHouseholdExceptionView { get; set; }
        public DbSet<CrfHousehold> CrfHouseholds { get; set; }
        public DbSet<CrfHouseholdMember> CrfHouseholdMembers { get; set; }

        //Welfare Ranking
        public DbSet<HWSConstant> HWSConstants { get; set; }
        public DbSet<HWSScore> HWSScores { get; set; }
        public DbSet<ThirdPartyHWSScore> ThirdPartyHWSScores { get; set; }
        public DbSet<HWSWeight> HWSWeights { get; set; }

        /*Community Validation*/
        public DbSet<CommunityValidation> CommunityValidations { get; set; }
        public DbSet<CommunityValidationList> CommunityValidationLists { get; set; }
        public DbSet<CommunityValidationListDetail> CommunityValidationListDetails { get; set; }

        // Data Breach
        public DbSet<DataBreach> DataBreaches { get; set; }
        public DbSet<ChangeNote> ChangeNotes { get; set; }
        public DbSet<Change> Changes { get; set; }
        public DbSet<ChangeDocument> ChangeDocuments { get; set; }
        public DbSet<ChangeHistory> ChangeHistory { get; set; }
        public DbSet<SmsTemplate> SmsTemplates { get; set; }
        public DbSet<SmsResponseJsonLog> SmsResponseJsonLogs { get; set; }

        /*Views*/
        public DbSet<RegistrationPeriodCentresView> RegistrationPeriodCentresView { get; set; }
        public DbSet<SystemCodeDetailView> SystemCodeDetailView { get; set; }
        public DbSet<EnumeratorStatsView> EnumeratorStatsView { get; set; }
        public DbSet<SupervisorStatsView> SupervisorStatsView { get; set; }
        public DbSet<StateStatsView> StateStatsView { get; set; }
        public DbSet<NationalStatsView> NationalStatsView { get; set; }
        public DbSet<CvListDetailView> CvListDetailView { get; set; }
        public DbSet<HouseholdDataView> HouseholdDataView { get; set; }
        public DbSet<HouseholdView> HouseholdView { get; set; }
        public DbSet<HouseholdMembersDataView> HouseholdMembersDataView { get; set; }
        public DbSet<HouseholdExit> HouseholdExitsView { get; set; }
        public DbSet<HouseholdEnrolmentsView> HouseholdEnromentsView { get; set; }
        public DbSet<MemberFingerPrintsView> MembersFingerPrintsView { get; set; }
        public DbSet<ValidCrfHouseholdsView> ValidCrfHouseholdsView { get; set; }
        public DbSet<ValidCrfHouseholdMemberView> ValidCrfHouseholdMembersView { get; set; }
        public DbSet<RegistrationPlanView> RegistrationPlansView { get; set; }

        /*Clusters Analysis*/
        public DbSet<ClustersDashboardView> ClustersDashboardView { get; set; }
        public DbSet<ThirdPartyClustersDashboardView> ThirdPartyClustersDashboardView { get; set; }
        public DbSet<ClusterStatesDashboardView> ClusterStatesDashboardView { get; set; }
        public DbSet<ThirdPartyClusterStatesDashboardView> ThirdPartyClusterStatesDashboardView { get; set; }
        public DbSet<ClustersDistrictsDashboardView> ClustersDistrictsDashboardView { get; set; }
        public DbSet<ThirdPartyClustersDistrictsDashboardView> ThirdPartyClustersDistrictsDashboardView { get; set; }
        public DbSet<ClustersEnumerationAreaDashboardView> ClustersEnumerationAreaDashboardView { get; set; }
        public DbSet<ThirdPartyClustersEnumerationAreaDashboardView> ThirdPartyClustersEnumerationAreaDashboardView { get; set; }
        public DbSet<ClustersEnumerationTeamDashboardView> ClustersEnumerationTeamDashboardView { get; set; }
        public DbSet<ThirdPartyClustersEnumerationTeamDashboardView> ThirdPartyClustersEnumerationTeamDashboardView { get; set; }
        public DbSet<ClustersEnumerationTeamMembersDashboardView> ClustersEnumerationTeamMembersDashboardView { get; set; }
        public DbSet<ThirdPartyClustersEnumerationTeamMembersDashboardView> ThirdPartyClustersEnumerationTeamMembersDashboardView { get; set; }


        /*Third Party Sample*/
        public DbSet<ThirdPartySampleHeader> ThirdPartySampleHeaders { get; set; }
        public DbSet<ThirdPartySampleLocation> ThirdPartySampleLocations { get; set; }
        public DbSet<ThirdPartySampleDetail> ThirdPartySampleDetails { get; set; }
        public DbSet<ThirdPartySampleDetailHouseholdsView> ThirdPartySampleDetailHouseholdsView { get; set; }
        public DbSet<AssignedEnumeratorHousehold> AssignedEnumeratorHouseholds { get; set; }
        public DbSet<DataCollectionFirmDevice> DataCollectionFirmDevices { get; set; }
        public DbSet<GeneratedThirdPartySamplesView> GeneratedThirdPartySamplesView { get; set; }
        public DbSet<AssignedThirdPartyEnumeratorHouseholdsView> AssignedThirdPartyEnumeratorHouseholdsView { get; set; }
        public DbSet<RegisteredThirdPartyEnumeratorHouseholdsView> RegisteredThirdPartyEnumeratorHouseholdsView { get; set; }
        public DbSet<EnumeratorHouseholdsView> EnumeratorHouseholdsView { get; set; }
        public DbSet<CRFHouseholdExceptionSummaryView> CRFHouseholdExceptionSummaryView { get; set; }
        public DbSet<LatestDevicePositionsView> LatestDevicePositionsView { get; set; }
        public DbSet<CrfHouseholdMemberExceptionSummaryView> CrfHouseholdMemberExceptionSummaryView { get; set; }

        public DbSet<UnAssignedDevicesView> UnAssignedDevicesView { get; set; }

        public DbSet<EnumeratorStatisticView> EnumeratorStatisticsView { get; set; }
        public DbSet<ThirdPartyHeaderEnumeratorHouseholdSummaryView> ThirdPartyHeaderEnumeratorHouseholdSummaryView { get; set; }

        public DbSet<ThirdPartyEnumeratorStatisticView> ThirdPartyEnumeratorStatisticsView { get; set; }

        public DbSet<RegistrationEstimatesView> RegistrationEstimatesView { get; set; }

        public DbSet<ThirdPartyRegistrationEstimatesView> ThirdPartyRegistrationEstimatesView { get; set; }

        public DbSet<HouseholdsProfileByGeolocationView> HouseholdsProfileByGeolocationView { get; set; }

        public DbSet<HouseholdsProfileByGeolocationView> ThirdPartyHouseholdsProfileByGeolocationView { get; set; }

        public DbSet<BeneficiaryPaymentsView> BeneficiaryPaymentsView { get; set; }

        public DbSet<DataRequestSharedHouseholdsView> DataRequestSharedHouseholdsView { get; set; }

        public DbSet<HouseholdsPendingSharingView> HouseholdsPendingSharingView { get; set; }

        public DbSet<SharedHouseholdsPendingFeedBackView> SharedHouseholdsPendingFeedBackView { get; set; }

        public DbSet<SharedHouseholdsWithFeedBackView> SharedHouseholdsWithFeedBackView { get; set; }
        public DbSet<EnumeratorMobileHouseholdsStatisticView> EnumeratorMobileHouseholdsStatisticView { get; set; }

        public DbSet<SupervisorMobileHouseholdsStatisticView> SupervisorMobileHouseholdsStatisticView { get; set; }
        public DbSet<BeneficiaryAnalysisView> BeneficiaryAnalysisView { get; set; }

        public DbSet<SmsDeliveryDetail> SmsDeliveryDetails { get; set; }
        public DbSet<MasterName> MasterNames { get; set; }
        public DbSet<ProposedMasterName> ProposedMasterNames { get; set; }
        public DbSet<MasterNameImport> MasterNameImports { get; set; }

        public DbSet<PrintedHouseholdNumbersBatchLog> PrintedHouseholdNumbersBatchLogs { get; set; }

        public DbSet<PrintedHouseholdTrackingNumbersLog> PrintedHouseholdTrackingNumbersLogs { get; set; }
        
        //Variablity Computation
        public DbSet<VariabilityVariable> VariabilityVariables { get; set; }
        public DbSet<VariabilityCheckHeader> VariabilityCheckHeaders { get; set; }
        public DbSet<VariabilityCheckDetail> VariabilityCheckDetails { get; set; }
        public DbSet<VariabilityVariablesResult> VariabilityVariablesResults { get; set; }
        public DbSet<VariabilityCheckSampleLocationsView> VariabilityCheckSampleLocationsView { get; set; }
        public DbSet<VariabilityChecksLocationsView> VariabilityChecksLocationsView { get; set; }
        public DbSet<HouseholdsVariabilityChecksView> HouseholdsVariabilityChecksView { get; set; }
        public DbSet<HouseholdsVariabilityCheckDetailsView> HouseholdsVariabilityCheckDetailsView { get; set; }
        public DbSet<VariabilityVariablesResultsSummaryView> VariabilityVariablesResultsSummaryView { get; set; }
        public DbSet<VariabilityCheckDistrictSummary> VariabilityCheckDistrictSummary { get; set; }
        public DbSet<EnumeratorHouseholdSizeSummary> EnumeratorHouseholdSizeSummary { get; set; }
        public DbSet<MobileAppUsersView> MobileAppUsersView { get; set; }
        public DbSet<EnumeratorShadowingCheckListView> EnumeratorShadowingCheckListView { get; set; }
        public DbSet<DeclinedRegistrationsView> DeclinedRegistrationsView { get; set; }
        public DbSet<ThirdPartyDeclinedRegistrationsView> ThirdPartyDeclinedRegistrationsView { get; set; }
        public DbSet<EnumerationTeamUsersView> EnumerationTeamUsersView { get; set; }
        public DbSet<TrackingNumbersView> TrackingNumbersView { get; set; }
        public DbSet<EnumerationTeamsView> EnumerationTeamsView { get; set; }
        public DbSet<SupervisorHouseholdsMonitoringView> SupervisorHouseholdsMonitoringView { get; set; }

        public DbSet<EnumeratorHouseholdsMonitoringView> EnumeratorHouseholdsMonitoringView { get; set; }
        
        public DbSet<EnumeratorDeviceHouseholdsStatistic> EnumeratorDeviceHouseholdsStatistics { get; set; }
        public DbSet<SupervisorDeviceHouseholdsStatistic> SupervisorDeviceHouseholdsStatistics { get; set; }
        public DbSet<HouseholdsVariabilitySummaryView> HouseholdsVariabilitySummaryView { get; set; }
        public DbSet<EnumerationAreaVariabilitySummaryView> EnumerationAreaVariabilitySummaryView { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RoleProfile>().HasKey(c => new { c.RoleId, c.TaskId });
            modelBuilder.Entity<MemberAgricultureActivity>().HasKey(c => new { c.HouseholdMemberId, c.AgricultureActivityId });
            modelBuilder.Entity<ThirdPartyMemberAgricultureActivity>().HasKey(c => new { c.HouseholdMemberId, c.AgricultureActivityId });
            modelBuilder.Entity<AuditTrail>().ToTable("AuditTrail");
            modelBuilder.Entity<HouseholdCharacteristic>().HasKey(i => new { i.HouseholdId });
            modelBuilder.Entity<RegistrationPeriodCentresView>().HasNoKey().ToView("RegistrationPeriodCentresView");
            modelBuilder.Entity<SystemCodeDetailView>().HasNoKey().ToView("SystemCodeDetailView");
            modelBuilder.Entity<CvListDetailView>().HasNoKey().ToView("CvListDetailView");
            modelBuilder.Entity<EnumeratorStatsView>().HasNoKey().ToView("EnumeratorStatsView");
            modelBuilder.Entity<StateStatsView>().HasNoKey().ToView("StateStatsView");
            modelBuilder.Entity<NationalStatsView>().HasNoKey().ToView("NationalStatsView");
            modelBuilder.Entity<SupervisorStatsView>().HasNoKey().ToView("SupervisorStatsView");
            modelBuilder.Entity<UserGroupView>().HasNoKey().ToView("UserGroupView");
            modelBuilder.Entity<HouseholdExit>().HasNoKey().ToView("HouseholdExitsView");
            modelBuilder.Entity<HouseholdEnrolmentsView>().HasNoKey().ToView("HouseholdEnromentsView");
            modelBuilder.Entity<RawImport>().HasNoKey();
            modelBuilder.Entity<RegistrationCentre>().HasOne(f => f.Supervisor).WithMany().HasForeignKey(f => f.SupervisorId);
            modelBuilder.Entity<HouseholdDataView>().HasNoKey().ToView("HouseholdDataView");
            modelBuilder.Entity<HouseholdView>().HasNoKey().ToView("HouseholdView");
            modelBuilder.Entity<HouseholdMembersDataView>().HasNoKey().ToView("HouseholdMembersDataView");
            modelBuilder.Entity<CrfHouseholdMemberExceptionView>().HasNoKey().ToView("CrfHouseholdMemberExceptionView");
            modelBuilder.Entity<CrfHouseholdExceptionView>().HasNoKey().ToView("CrfHouseholdExceptionView");
            modelBuilder.Entity<MemberFingerPrintsView>().HasNoKey().ToView("MembersFingerPrintsView");
            modelBuilder.Entity<BeneficiaryEnrolmentView>().HasNoKey().ToView("BeneficiaryEnrolmentView");
            modelBuilder.Entity<HouseholdDataRequestView>().HasNoKey().ToView("HouseholdDataRequestView");
            modelBuilder.Entity<AssetDataRequestView>().HasNoKey().ToView("HouseholdAssetDataRequestView");
            modelBuilder.Entity<HouseholdIncomeDataRequestView>().HasNoKey().ToView("HouseholdIncomeDataRequestView");
            modelBuilder.Entity<ServicesDataRequestView>().HasNoKey().ToView("HouseholdServicesDataRequestView");
            modelBuilder.Entity<HouseholdMonthsAwayView>().HasNoKey().ToView("HouseholdMonthsAwayView");
            modelBuilder.Entity<HouseholdMembersDataRequestView>().HasNoKey().ToView("HouseholdMembersDataRequestView");
            modelBuilder.Entity<HouseholdCharacteristictsDataRequestView>().HasNoKey().ToView("HouseholdCharacteristictsDataRequestView");
            modelBuilder.Entity<DataSharingFormatView>().HasNoKey().ToView("DataSharingFormatView");
            modelBuilder.Entity<PartnerDataTypeView>().HasNoKey().ToView("PartnerDataTypeView");
            modelBuilder.Entity<CRFHouseholdExceptionSummaryView>().HasNoKey().ToView("CRFHouseholdExceptionSummaryView");
            modelBuilder.Entity<CrfHouseholdMemberExceptionSummaryView>().HasNoKey().ToView("CrfHouseholdMemberExceptionSummaryView");
            modelBuilder.Entity<ValidCrfHouseholdsView>().HasNoKey().ToView("ValidCrfHouseholdsView");
            modelBuilder.Entity<ValidCrfHouseholdMemberView>().HasNoKey().ToView("ValidCrfHouseholdMembersView");
            modelBuilder.Entity<GeoViewCommunity>().HasNoKey().ToView("GeoViewCommunity");
            modelBuilder.Entity<ThirdPartySampleDetailHouseholdsView>().HasNoKey().ToView("ThirdPartySampleDetailHouseholdsView");
            modelBuilder.Entity<GeneratedThirdPartySamplesView>().HasNoKey().ToView("GeneratedThirdPartySamplesView");
            modelBuilder.Entity<AssignedThirdPartyEnumeratorHouseholdsView>().HasNoKey().ToView("AssignedThirdPartyEnumeratorHouseholdsView");
            modelBuilder.Entity<RegisteredThirdPartyEnumeratorHouseholdsView>().HasNoKey().ToView("RegisteredThirdPartyEnumeratorHouseholdsView");
            modelBuilder.Entity<EnumeratorHouseholdsView>().HasNoKey().ToView("EnumeratorHouseholdsView");
            modelBuilder.Entity<UnAssignedDevicesView>().HasNoKey().ToView("UnAssignedDevicesView");
            modelBuilder.Entity<EnumeratorStatisticView>().HasNoKey().ToView("EnumeratorStatisticsView");
            modelBuilder.Entity<RegistrationEstimatesView>().HasNoKey().ToView("RegistrationEstimatesView");
            modelBuilder.Entity<HouseholdsProfileByGeolocationView>().HasNoKey().ToView("HouseholdsProfileByGeolocationView");
            modelBuilder.Entity<ThirdPartyRegistrationEstimatesView>().HasNoKey().ToView("ThirdPartyRegistrationEstimatesView");
            modelBuilder.Entity<HouseholdsProfileByGeolocationView>().HasNoKey().ToView("ThirdPartyHouseholdsProfileByGeolocationView");
            modelBuilder.Entity<ThirdPartyEnumeratorStatisticView>().HasNoKey().ToView("ThirdPartyEnumeratorStatisticsView");
            modelBuilder.Entity<EnrolledBeneficiaryView>().HasNoKey().ToView("EnrolledBeneficiaryView");
            modelBuilder.Entity<ExitedBeneficiaryView>().HasNoKey().ToView("ExitedBeneficiaryView");
            modelBuilder.Entity<BeneficiaryPaymentsView>().HasNoKey().ToView("BeneficiaryPaymentsView");
            modelBuilder.Entity<DataRequestSharedHouseholdsView>().HasNoKey().ToView("DataRequestSharedHouseholdsView");
            modelBuilder.Entity<DataValidationException>().HasIndex(p => new { p.DataValidationRuleId });
            modelBuilder.Entity<HouseholdsPendingSharingView>().HasNoKey().ToView("HouseholdsPendingSharingView");
            modelBuilder.Entity<SharedHouseholdsPendingFeedBackView>().HasNoKey().ToView("SharedHouseholdsPendingFeedBackView");
            modelBuilder.Entity<SharedHouseholdsWithFeedBackView>().HasNoKey().ToView("SharedHouseholdsWithFeedBackView");
            modelBuilder.Entity<BeneficiaryAnalysisView>().HasNoKey().ToView("BeneficiaryAnalysisView");
            modelBuilder.Entity<VariabilityCheckSampleLocationsView>().HasNoKey().ToView("VariabilityCheckSampleLocationsView");
            modelBuilder.Entity<VariabilityChecksLocationsView>().HasNoKey().ToView("VariabilityChecksLocationsView");
            modelBuilder.Entity<HouseholdsVariabilityChecksView>().HasNoKey().ToView("HouseholdsVariabilityChecksView");
            modelBuilder.Entity<HouseholdsVariabilityCheckDetailsView>().HasNoKey().ToView("HouseholdsVariabilityCheckDetailsView");
            modelBuilder.Entity<VariabilityVariablesResultsSummaryView>().HasNoKey().ToView("VariabilityVariablesResultsSummaryView");
            modelBuilder.Entity<VariabilityCheckDistrictSummary>().HasNoKey().ToView("VariabilityCheckDistrictSummary");
            modelBuilder.Entity<EnumeratorMobileHouseholdsStatisticView>().HasNoKey().ToView("EnumeratorMobileHouseholdsStatisticView");
            modelBuilder.Entity<EnumeratorHouseholdSizeSummary>().HasNoKey().ToView("EnumeratorHouseholdSizeSummary");
            modelBuilder.Entity<LatestDevicePositionsView>().HasNoKey().ToView("LatestDevicePositionsView");
            modelBuilder.Entity<SupervisorMobileHouseholdsStatisticView>().HasNoKey().ToView("SupervisorMobileHouseholdsStatisticView");
            modelBuilder.Entity<ClusterView>().HasNoKey().ToView("ClustersView");
            modelBuilder.Entity<ClusterDistrictsView>().HasNoKey().ToView("ClusterDistrictsView");
            modelBuilder.Entity<ClustersDashboardView>().HasNoKey().ToView("ClustersDashboardView");
            modelBuilder.Entity<ThirdPartyClustersDashboardView>().HasNoKey().ToView("ThirdPartyClustersDashboardView");
            modelBuilder.Entity<ClusterStatesDashboardView>().HasNoKey().ToView("ClusterStatesDashboardView");
            modelBuilder.Entity<ThirdPartyClusterStatesDashboardView>().HasNoKey().ToView("ThirdPartyClusterStatesDashboardView");
            modelBuilder.Entity<ClustersDistrictsDashboardView>().HasNoKey().ToView("ClustersDistrictsDashboardView");
            modelBuilder.Entity<ThirdPartyClustersDistrictsDashboardView>().HasNoKey().ToView("ThirdPartyClustersDistrictsDashboardView");
            modelBuilder.Entity<ClustersEnumerationAreaDashboardView>().HasNoKey().ToView("ClustersEnumerationAreaDashboardView");
            modelBuilder.Entity<ThirdPartyClustersEnumerationAreaDashboardView>().HasNoKey().ToView("ThirdPartyClustersEnumerationAreaDashboardView");
            modelBuilder.Entity<ClustersEnumerationTeamDashboardView>().HasNoKey().ToView("ClustersEnumerationTeamDashboardView");
            modelBuilder.Entity<ThirdPartyClustersEnumerationTeamDashboardView>().HasNoKey().ToView("ThirdPartyClustersEnumerationTeamDashboardView");
            modelBuilder.Entity<ClustersEnumerationTeamMembersDashboardView>().HasNoKey().ToView("ClustersEnumerationTeamMembersDashboardView");
            modelBuilder.Entity<ThirdPartyClustersEnumerationTeamMembersDashboardView>().HasNoKey().ToView("ThirdPartyClustersEnumerationTeamMembersDashboardView");
            modelBuilder.Entity<MobileAppUsersView>().HasNoKey().ToView("MobileAppUsersView");
            modelBuilder.Entity<ThirdPartyHeaderEnumeratorHouseholdSummaryView>().HasNoKey().ToView("ThirdPartyHeaderEnumeratorHouseholdSummaryView");
            modelBuilder.Entity<RegistrationPlanDistrictsView>().HasNoKey().ToView("RegistrationPlanDistrictsView");
            modelBuilder.Entity<EnumeratorShadowingCheckListView>().HasNoKey().ToView("EnumeratorShadowingCheckListView");
            modelBuilder.Entity<DeclinedRegistrationsView>().HasNoKey().ToView("DeclinedRegistrationsView");
            modelBuilder.Entity<ThirdPartyDeclinedRegistrationsView>().HasNoKey().ToView("ThirdPartyDeclinedRegistrationsView");
            modelBuilder.Entity<EnumerationTeamUsersView>().HasNoKey().ToView("EnumerationTeamUsersView");
            modelBuilder.Entity<TrackingNumbersView>().HasNoKey().ToView("TrackingNumbersView");
            modelBuilder.Entity<RegistrationPlanClustersView>().HasNoKey().ToView("RegistrationPlanClustersView");
            modelBuilder.Entity<RegistrationPlanStatesView>().HasNoKey().ToView("RegistrationPlanStatesView");
            modelBuilder.Entity<EnumerationTeamsView>().HasNoKey().ToView("EnumerationTeamsView");
            modelBuilder.Entity<EnumerationAreasView>().HasNoKey().ToView("EnumerationAreasView");
            modelBuilder.Entity<UnassignedDCTUsersView>().HasNoKey().ToView("UnassignedDCTUsersView");
            modelBuilder.Entity<SupervisorHouseholdsMonitoringView>().HasNoKey().ToView("SupervisorHouseholdsMonitoringView");
            modelBuilder.Entity<QASamplesView>().HasNoKey().ToView("QASamplesView");
            modelBuilder.Entity<ClusterStateView>().HasNoKey().ToView("ClusterStatesView");
            modelBuilder.Entity<CommunityClusterAssignmentView>().HasNoKey().ToView("CommunityClusterAssignmentView");
            modelBuilder.Entity<EnumeratorHouseholdsMonitoringView>().HasNoKey().ToView("EnumeratorHouseholdsMonitoringView");
            modelBuilder.Entity<RegistrationPlanView>().HasNoKey().ToView("RegistrationPlansView");
            modelBuilder.Entity<HouseholdsVariabilitySummaryView>().HasNoKey().ToView("HouseholdsVariabilitySummaryView");
            modelBuilder.Entity<EnumerationAreaVariabilitySummaryView>().HasNoKey().ToView("EnumerationAreaVariabilitySummaryView");
          
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(f => f.District)
                .WithMany()
                .HasForeignKey(f => f.DistrictId);

            modelBuilder.Entity<HouseholdMember>()
                .HasOne(f => f.Father)
                .WithMany()
                .HasForeignKey(f => f.FatherId);

            modelBuilder.Entity<HouseholdMember>()
                .HasOne(f => f.Mother)
                .WithMany()
                .HasForeignKey(f => f.MotherId);

            modelBuilder.Entity<FeedbackUpdateDetail>()
            .HasOne(f => f.Programme)
            .WithMany()
            .HasForeignKey(f => f.ProgrammeId);


            modelBuilder.Entity<HouseholdAsset>()
              .HasIndex(c => new { c.AssetTypeId, c.HouseholdId }) // Define the indexed columns
              .HasDatabaseName("IX_HouseholdAssets_AssetTypeId_AssetId_AssetNumber")    // Name the index
              .IncludeProperties(c => new { c.AssetId, c.AssetNumber }); // Specify the included columns

            modelBuilder.Entity<Household>()
                .HasIndex(h => h.StatusId) // Define the indexed column
                .HasDatabaseName("IX_Households_StatusId_CommunityId") // Name the index
                .IncludeProperties(h => new { h.CommunityId }); // Include columns

            modelBuilder.Entity<Household>()
                 .HasIndex(h => h.WelfareScore) // Define the indexed column
                 .HasDatabaseName("IX_Households_WelfareScore"); // Name the index

            modelBuilder.Entity<DataValidationException>()
                .HasIndex(e => e.DataValidationRuleId) // Define the indexed column
                .HasDatabaseName("IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdId") // Name the index
                .IncludeProperties(e => e.CrfHouseholdId); // Include column

            modelBuilder.Entity<DataValidationException>()
                .HasIndex(e => e.DataValidationRuleId) // Define the indexed column
                .HasDatabaseName("IX_DataValidationExceptions_DataValidationRuleId_CrfHouseholdMemberId") // Name the index
                .IncludeProperties(e => e.CrfHouseholdMemberId); // Include column


            modelBuilder.Entity<SmsTemplate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Template).IsRequired();
                entity.Property(e => e.PlaceholderKeys).IsRequired();
            });

            modelBuilder.Entity<PartnerUser>()
                .HasIndex(pu => new { pu.UserId, pu.PartnerId })
                .IsUnique();


            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.CreatedBy)
                .WithMany()
                .HasForeignKey(u => u.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.ApprovedBy)
                .WithMany()
                .HasForeignKey(u => u.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EnumerationArea>()
                .Property(e => e.ProposedNoOfQATeams)
                .HasDefaultValue(0);
        }
    }
}