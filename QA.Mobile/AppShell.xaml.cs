using System.Globalization;
using QA.Mobile.Helpers;
using QA.Mobile.Platforms.Android;
using QA.Mobile.ViewModels;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;
namespace QA.Mobile
{
    public partial class AppShell : Shell
    {

        public LocalizationResourceManager LocalizationResourceManager => LocalizationResourceManager.Instance;
        public AppShell()
        {
            InitializeComponent();

            Navigated += OnShellNavigated;

            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(ApplicantDataPage), typeof(ApplicantDataPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(LogoutPage), typeof(LogoutPage));
            Routing.RegisterRoute(nameof(HouseHoldRegistrationPage), typeof(HouseHoldRegistrationPage));
            Routing.RegisterRoute(nameof(HouseholdMembersRegistrationPage), typeof(HouseholdMembersRegistrationPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(RegistrationDetailPage), typeof(RegistrationDetailPage));
            Routing.RegisterRoute(nameof(RegistrationUpdatesSearchPage), typeof(RegistrationUpdatesSearchPage));
            Routing.RegisterRoute(nameof(DataSharing), typeof(DataSharing));
            Routing.RegisterRoute(nameof(DeviceInformationPage), typeof(DeviceInformationPage));
            Routing.RegisterRoute(nameof(HouseholdMembersRegistrationPage), typeof(HouseholdMembersRegistrationPage));
            Routing.RegisterRoute(nameof(HouseHoldRegistrationPage), typeof(HouseHoldRegistrationPage));
            Routing.RegisterRoute(nameof(MyProfile), typeof(MyProfile));
            Routing.RegisterRoute(nameof(MyTeamMembersPage), typeof(MyTeamMembersPage));
            Routing.RegisterRoute(nameof(RegistrationConfirmationPage), typeof(RegistrationConfirmationPage));
            Routing.RegisterRoute(nameof(RegistrationDetailPage), typeof(RegistrationDetailPage));
            Routing.RegisterRoute(nameof(ResetPasswordPage), typeof(ResetPasswordPage));
            Routing.RegisterRoute(nameof(SyncPage), typeof(SyncPage));
            Routing.RegisterRoute(nameof(CompletedHouseholdRegistrationsPage), typeof(CompletedHouseholdRegistrationsPage));
            Routing.RegisterRoute(nameof(RegistrationMembersListPage), typeof(RegistrationMembersListPage));
            Routing.RegisterRoute(nameof(CompletedVerificationsVisitsListPage), typeof(CompletedVerificationsVisitsListPage));
            Routing.RegisterRoute(nameof(CompleteHouseholdUpdatesListPage), typeof(CompleteHouseholdUpdatesListPage));
            Routing.RegisterRoute(nameof(ConsentConfirmationPage), typeof(ConsentConfirmationPage));
            Routing.RegisterRoute(nameof(RecoverPinPage), typeof(RecoverPinPage));
            Routing.RegisterRoute(nameof(HouseholdRegistrationsAssetsPage), typeof(HouseholdRegistrationsAssetsPage));
            Routing.RegisterRoute(nameof(HouseholdRegistrationServices), typeof(HouseholdRegistrationServices));
            Routing.RegisterRoute(nameof(HouseholdSourceOfIncomepage), typeof(HouseholdSourceOfIncomepage));
            Routing.RegisterRoute(nameof(HouseholdRegistrationsHousingPage), typeof(HouseholdRegistrationsHousingPage));
            Routing.RegisterRoute(nameof(HouseholdMembersRegistrationDetailPage), typeof(HouseholdMembersRegistrationDetailPage));
            Routing.RegisterRoute(nameof(HouseholdRegistrationDisplacementPage), typeof(HouseholdRegistrationDisplacementPage));
            Routing.RegisterRoute(nameof(HouseholdsRegistrationsInProgressPage), typeof(HouseholdsRegistrationsInProgressPage));
            Routing.RegisterRoute(nameof(HouseholdsRegistrationsRejectedPage), typeof(HouseholdsRegistrationsRejectedPage));
            Routing.RegisterRoute(nameof(HouseholdRegistrationsCompletedPage), typeof(HouseholdRegistrationsCompletedPage));
            Routing.RegisterRoute(nameof(HouseholdsVerificationsLandingPage), typeof(HouseholdsVerificationsLandingPage));
            Routing.RegisterRoute(nameof(RegistrationLandingPage), typeof(RegistrationLandingPage));
            Routing.RegisterRoute(nameof(RecertificationsLandingPage), typeof(RecertificationsLandingPage));
            Routing.RegisterRoute(nameof(RegistrationMemberValidationPage), typeof(RegistrationMemberValidationPage));
            Routing.RegisterRoute(nameof(DeclinedHouseholdRegistrationPage), typeof(DeclinedHouseholdRegistrationPage));
            Routing.RegisterRoute(nameof(SupervisorDeclinedHouseholdRegistrationListPage), typeof(SupervisorDeclinedHouseholdRegistrationListPage));
            Routing.RegisterRoute(nameof(HouseholdUpdatesListPage), typeof(HouseholdUpdatesListPage));
            Routing.RegisterRoute(nameof(ScanEnumeratorDevicePage), typeof(ScanEnumeratorDevicePage));
            Routing.RegisterRoute(nameof(HouseholdApprovalFeedbackPage), typeof(HouseholdApprovalFeedbackPage));
            Routing.RegisterRoute(nameof(SupervisorRandomSurveyResponsePage), typeof(SupervisorRandomSurveyResponsePage));
            Routing.RegisterRoute(nameof(RejectedIncorrectHouseholdsListPage), typeof(RejectedIncorrectHouseholdsListPage));
            Routing.RegisterRoute(nameof(RejectedIncompleteHouseholdsListPage), typeof(RejectedIncompleteHouseholdsListPage));
            Routing.RegisterRoute(nameof(EnumeratorShadowingScanPage), typeof(EnumeratorShadowingScanPage));
            Routing.RegisterRoute(nameof(EnumeratorShadowingRegistrationPage), typeof(EnumeratorShadowingRegistrationPage));
            Routing.RegisterRoute(nameof(EnumeratorShadowingRegistrationListPage), typeof(EnumeratorShadowingRegistrationListPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdFamilyTreePage), typeof(SupervisorHouseholdFamilyTreePage));
            Routing.RegisterRoute(nameof(DeclinedHouseholdRegistrationsListPage), typeof(DeclinedHouseholdRegistrationsListPage));
            Routing.RegisterRoute(nameof(SupervisorDeclinedHouseholdRegistrationPage), typeof(SupervisorDeclinedHouseholdRegistrationPage));
            Routing.RegisterRoute(nameof(HouseholdQRCodePage), typeof(HouseholdQRCodePage));
            Routing.RegisterRoute(nameof(EnumerationAreaClosingFormPage), typeof(EnumerationAreaClosingFormPage));
            Routing.RegisterRoute(nameof(SupervisorAssignedEnumerators), typeof(SupervisorAssignedEnumerators));
            Routing.RegisterRoute(nameof(HouseholdsMapPage), typeof(HouseholdsMapPage));
            Routing.RegisterRoute(nameof(SupervisorApprovedDeclinedHouseholdsRegistrationsListPage), typeof(SupervisorApprovedDeclinedHouseholdsRegistrationsListPage));

            
            //SUpervisor Routes
            Routing.RegisterRoute(nameof(SupervisorRegistrationDetailPage), typeof(SupervisorRegistrationDetailPage));
            Routing.RegisterRoute(nameof(SupervisorRegistrationsApprovalsPage), typeof(SupervisorRegistrationsApprovalsPage));
            Routing.RegisterRoute(nameof(SupervisorRegisteredHouseholdsPage), typeof(SupervisorRegisteredHouseholdsPage));
            Routing.RegisterRoute(nameof(SupervisorRejectedHouseholRegistrationsListPage), typeof(SupervisorRejectedHouseholRegistrationsListPage));
            Routing.RegisterRoute(nameof(SupervisorApprovedHouseholdsRegistrationsListPage), typeof(SupervisorApprovedHouseholdsRegistrationsListPage));
            Routing.RegisterRoute(nameof(SupervisorDataSharing), typeof(SupervisorDataSharing));
            Routing.RegisterRoute(nameof(SupervisorDeviceInformationPage), typeof(SupervisorDeviceInformationPage));
            Routing.RegisterRoute(nameof(SupervisorRegistrationMembersListPage), typeof(SupervisorRegistrationMembersListPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdMembersRegistrationPage), typeof(SupervisorHouseholdMembersRegistrationPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdRegistrationUpdatesListPage), typeof(SupervisorHouseholdRegistrationUpdatesListPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdsPendingReviewPage), typeof(SupervisorHouseholdsPendingReviewPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdsRejectedPage), typeof(SupervisorHouseholdsRejectedPage));
            Routing.RegisterRoute(nameof(SupervisorHouseholdRegistrationUpdatesListPage), typeof(SupervisorHouseholdRegistrationUpdatesListPage));
            Routing.RegisterRoute(nameof(SupervisorRejectedRegistrationUpdatesListPage), typeof(SupervisorRejectedRegistrationUpdatesListPage));
            Routing.RegisterRoute(nameof(SupervisorApprovedRegistrationsUpdatesListPage), typeof(SupervisorApprovedRegistrationsUpdatesListPage));
            Routing.RegisterRoute(nameof(SupervisorVerificationsVisitsListPage), typeof(SupervisorVerificationsVisitsListPage));
            Routing.RegisterRoute(nameof(SupervisorReassignedVerificationVisitsListPage), typeof(SupervisorReassignedVerificationVisitsListPage));
            Routing.RegisterRoute(nameof(SupervisorPendingReviewsVerificationsListPage), typeof(SupervisorPendingReviewsVerificationsListPage));
            Routing.RegisterRoute(nameof(SupervisorApprovedVerificationVisitsListPage), typeof(SupervisorApprovedVerificationVisitsListPage));
            Routing.RegisterRoute(nameof(FingerPrintHouseholdMembersPage), typeof(FingerPrintHouseholdMembersPage));
            Routing.RegisterRoute(nameof(FingerPrintHouseholdMemberCapturePage), typeof(FingerPrintHouseholdMemberCapturePage));
            Routing.RegisterRoute(nameof(HouseholdMemberFingerPrintsPage), typeof(HouseholdMemberFingerPrintsPage));
            Routing.RegisterRoute(nameof(EnumeratorFingerPrintCapturePage), typeof(EnumeratorFingerPrintCapturePage));
            Routing.RegisterRoute(nameof(SupervisorMemberFingerPrintsPage), typeof(SupervisorMemberFingerPrintsPage));
            Routing.RegisterRoute(nameof(HouseholdFamilyTreePage), typeof(HouseholdFamilyTreePage));
            Routing.RegisterRoute(nameof(SupervisorDeclinedAssignedEnumerators), typeof(SupervisorDeclinedAssignedEnumerators));
            Routing.RegisterRoute(nameof(HouseholdsOnMapPage), typeof(HouseholdsOnMapPage));

            var worker = new USRAppForegroundWorkerService();
            worker.StartAll();

            BindingContext = vm = new AppViewModel();

        }
        AppViewModel ViewModel => vm ?? (vm = BindingContext as AppViewModel);
        private AppViewModel vm;

        private void OnLanguageSwitchToggled(object sender, ToggledEventArgs e)
        {
            var switchToCulture = e.Value ? new CultureInfo("so-SO")  // If Switch is ON → Somali
                : new CultureInfo("en-US"); // If Switch is OFF → English

            // Save the selected language in Preferences
            Preferences.Set("AppLanguage", e.Value ? "so" : "en");

            // Apply the new culture globally
            Thread.CurrentThread.CurrentCulture = switchToCulture;
            Thread.CurrentThread.CurrentUICulture = switchToCulture;

            // Update LocalizationResourceManager instance
            LocalizationResourceManager.Instance.Culture = switchToCulture;
        }

        protected override void OnDisappearing()
        {

            base.OnDisappearing();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is AppViewModel bindingContext)
            {
                try
                {
                    //var currentContext = Shell.Current.BindingContext;
                    //Shell.Current.BindingContext = null;
                    //Shell.Current.BindingContext = currentContext;
                    //Shell.Current.ForceLayout();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

        }
        private void OnShellNavigated(object sender, ShellNavigatedEventArgs e)
        {
            if (BindingContext is AppViewModel bindingContext)
            {
                try
                {
                    var currentContext = new AppViewModel();
                    //Shell.Current.BindingContext;
                    Shell.Current.BindingContext = null;
                    Shell.Current.BindingContext = currentContext;
                    Shell.Current.ForceLayout();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
        }
    }
}