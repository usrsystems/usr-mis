using Acr.UserDialogs;
using Camera.MAUI;
using CommunityToolkit.Maui;
using FFImageLoading.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Mopups.Hosting;
using Mopups.Interfaces;
using Mopups.Services;
using QA.Mobile.Database;
using QA.Mobile.Interface;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Syncfusion.Maui.Toolkit.Hosting;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace QA.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
            .UseMauiApp<App>()
              .UseMauiCommunityToolkit(options =>
              {
                  options.SetShouldEnableSnackbarOnWindows(true);
              })
            .UseFFImageLoading()
            .UseBarcodeReader()
            .UseMauiCameraView()
            .UseSkiaSharp()
            .UseMauiApp<App>()
            .ConfigureSyncfusionToolkit()
            .ConfigureMopups()
             .ConfigureFonts(fonts =>
             {
                 fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                 fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
             })
              .ConfigureLifecycleEvents(events =>
              {
                  events.AddAndroid(android => android.OnApplicationCreate(app => UserDialogs.Init(app)));
              })
               .ConfigureMauiHandlers(h =>
                {
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.CameraBarcodeReaderView), typeof(CameraBarcodeReaderViewHandler));
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.CameraView), typeof(CameraViewHandler));
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.BarcodeGeneratorView), typeof(BarcodeGeneratorViewHandler));
                });


            #if DEBUG
             builder.Logging.AddDebug();
            #endif

            builder.Services.AddLocalization();

            //Data
            builder.Services.AddSingleton<DataStore>();

            //Interfaces
            builder.Services.AddTransient<IApi, ApiService>();
            builder.Services.AddTransient<IServiceImei, ServiceImei>();
            builder.Services.AddTransient<IBluetoothService, BluetoothService>();
            builder.Services.AddSingleton<IPopupNavigation>(MopupService.Instance);
            builder.Services.AddTransient<HouseholdProcessingService>();
            builder.Services.AddTransient<PeerToPeerSenderService>();
            builder.Services.AddTransient<USRAppForegroundWorkerService>();
            builder.Services.AddTransient<WifiDirectService>();
            builder.Services.AddSingleton<IFingerPrintService, FingerPrintService>();
            builder.Services.AddSingleton<MobileAppVersionService>();
            
            //View Pages
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddTransient<ApplicantDataPage>();
            builder.Services.AddTransient<HouseholdMembersRegistrationPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<HouseHoldRegistrationPage>();
            builder.Services.AddTransient<LogoutPage>();
            builder.Services.AddTransient<MyProfile>();
            builder.Services.AddTransient<RegistrationDetailPage>();
            builder.Services.AddTransient<RegistrationUpdatesSearchPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<SyncPage>();
            builder.Services.AddTransient<SupervisorDataSharing>();
            builder.Services.AddTransient<SupervisorDeviceInformationPage>();
            builder.Services.AddTransient<SupervisorHouseholdMembersRegistrationPage>();
            builder.Services.AddTransient<SupervisorHouseholdRegistrationUpdatesListPage>();
            builder.Services.AddTransient<SupervisorHouseholdsPendingReviewPage>();
            builder.Services.AddTransient<SupervisorHouseholdsRejectedPage>();
            builder.Services.AddTransient<SupervisorRegisteredHouseholdsPage>();
            builder.Services.AddTransient<SupervisorRegistrationDetailPage>();
            builder.Services.AddTransient<SupervisorRegistrationsApprovalsPage>();
            builder.Services.AddTransient<SupervisorVerificationsVisitsListPage>();
            builder.Services.AddTransient<RegistrationMembersListPage>();
            builder.Services.AddTransient<SupervisorRegistrationMembersListPage>();
            builder.Services.AddTransient<CompletedVerificationsVisitsListPage>();
            builder.Services.AddTransient<CompleteHouseholdUpdatesListPage>();
            builder.Services.AddTransient<ConsentConfirmationPage>();
            builder.Services.AddTransient<ResetPasswordPage>();
            builder.Services.AddTransient<RecoverPinPage>();
            builder.Services.AddTransient<HouseholdRegistrationsAssetsPage>();
            builder.Services.AddTransient<HouseholdRegistrationServices>();
            builder.Services.AddTransient<HouseholdSourceOfIncomepage>();
            builder.Services.AddTransient<HouseholdRegistrationsHousingPage>();
            builder.Services.AddTransient<HouseholdMembersRegistrationDetailPage>();
            builder.Services.AddTransient<SupervisorDeclinedHouseholdRegistrationListPage>();
            builder.Services.AddTransient<HouseholdMemberFingerPrintsPage>();
            builder.Services.AddTransient<SupervisorMemberFingerPrintsPage>();
            builder.Services.AddTransient<HouseholdUpdatesListPage>();
            builder.Services.AddTransient<ScanEnumeratorDevicePage>();
            builder.Services.AddTransient<HouseholdApprovalFeedbackPage>();
            builder.Services.AddTransient<SupervisorHouseholdFamilyTreePage>();
            builder.Services.AddTransient<RegistrationLandingPage>();
            builder.Services.AddTransient<HouseholdsRegistrationsInProgressPage>();
            builder.Services.AddTransient<HouseholdsRegistrationsRejectedPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationDisplacementPage>();
            builder.Services.AddTransient<HouseholdRegistrationsCompletedPage>();
            builder.Services.AddTransient<SupervisorRegistrationLandingPage>();
            builder.Services.AddTransient<RecertificationsLandingPage>();
            builder.Services.AddTransient<SupervisorRecertificationsLandingPage>();
            builder.Services.AddTransient<SupervisorVerificationVisitsLandingPage>();
            builder.Services.AddTransient<RegistrationMemberValidationPage>();
            builder.Services.AddTransient<AppShell>();
            builder.Services.AddTransient<DeclinedHouseholdRegistrationPage>();
            builder.Services.AddTransient<DeclinedHouseholdRegistrationsListPage>();
            builder.Services.AddTransient<SupervisorDeclinedHouseholdRegistrationPage>();
            builder.Services.AddTransient<EnumerationAreaClosingFormPage>();
            builder.Services.AddTransient<HouseholdMemberRosterPage>();
            builder.Services.AddTransient<EnumeratorFingerPrintCapturePage>();
            builder.Services.AddTransient<SupervisorAssignedEnumerators>();
            builder.Services.AddTransient<SupervisorDeclinedAssignedEnumerators>();
            builder.Services.AddTransient<HouseholdsMapPage>();
            builder.Services.AddTransient<HouseholdsOnMapPage>();
            builder.Services.AddTransient<SupervisorApprovedDeclinedHouseholdsRegistrationsListPage>();
            

            //View Models
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddTransient<ApplicantDataPageViewModel>();
            builder.Services.AddTransient<SyncViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<ResetPasswordViewModel>();
            builder.Services.AddTransient<RegistrationMemberViewModel>();
            builder.Services.AddTransient<RegistrationDetailViewModel>();
            builder.Services.AddTransient<RegistrationConfirmationViewModel>();
            builder.Services.AddTransient<RegistrationConfirmationViewModel>();
            builder.Services.AddTransient<RegisteredHouseholdViewModel>();
            builder.Services.AddTransient<ReassignHouseholdViewModel>();
            builder.Services.AddTransient<MyProfileViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationUpdatesViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationPendingReviewModel>();
            builder.Services.AddTransient<HouseholdMemberRegistrationViewModel>();
            builder.Services.AddTransient<HouseholdListingDetailViewModel>();
            builder.Services.AddTransient<HouseholdAssetsViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<DataSharingViewModel>();
            builder.Services.AddTransient<OfflineDataExchangeViewModel>();
            builder.Services.AddTransient<AboutViewModel>();
            builder.Services.AddTransient<AppViewModel>();
            builder.Services.AddTransient<BaseViewModel>();
            builder.Services.AddTransient<VerificationVisitsViewModel>();
            builder.Services.AddTransient<VerificationVisitsListViewModel>();
            builder.Services.AddTransient<VerificationVisitsDetailViewModel>();
            builder.Services.AddTransient<VerificationVisitsApprovalsViewModel>();
            builder.Services.AddTransient<SupervisorVerificationVisitsHouseholdViewModel>();
            builder.Services.AddTransient<SupervisorRegistrationDetailPageViewModel>();
            builder.Services.AddTransient<SupervisorHouseholdMembersRegistrationViewModel>();
            builder.Services.AddTransient<SupervisorHomeViewModel>();
            builder.Services.AddTransient<RejectedHouseholdViewModel>();
            builder.Services.AddTransient<RegistrationListViewModel>();
            builder.Services.AddTransient<RegistrationEditViewModel>();
            builder.Services.AddTransient<RegistrationConfirmationViewModel>();
            builder.Services.AddTransient<RegistrationApprovalsViewModel>();
            builder.Services.AddTransient<RegisteredHouseholdViewModel>();
            builder.Services.AddTransient<MyTeamMembersViewModel>();
            builder.Services.AddTransient<ConsentConfirmationPageViewModel>();
            builder.Services.AddTransient<FingerPrintActivityViewModel>();
            builder.Services.AddTransient<RegistrationLandingPageViewModel>();
            builder.Services.AddTransient<HouseholdsRegistrationsInProgressPageViewModel>();
            builder.Services.AddTransient<HouseholdsRegistrationsRejectedPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationsCompletedPageViewModel>();
            builder.Services.AddTransient<VerifyFingerPrintPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationDisplacementPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationsHousingPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationsAssetsPageViewModel>();
            builder.Services.AddTransient<HouseholdRegistrationServicesViewModel>();
            builder.Services.AddTransient<HouseholdsVerificationsLandingPageViewModel>();
            builder.Services.AddTransient<AssignedVerificationsVisitsListPageViewModel>();
            builder.Services.AddTransient<VerificationsVisitsInProgressPageViewModel>();
            builder.Services.AddTransient<CompleteHouseholdVerificationVisitsPageViewModel>();
            builder.Services.AddTransient<SupervisorRegistrationLandingPageViewModel>();
            builder.Services.AddTransient<RecertificationsLandingPageViewModel>();
            builder.Services.AddTransient<SupervisorRecertificationsLandingPageViewModel>();
            builder.Services.AddTransient<SupervisorVerificationsLandingPageViewModel>();
            builder.Services.AddTransient<RegistrationMemberValidationViewModel>();
            builder.Services.AddTransient<DeclinedHouseholdRegistrationsPageViewModel>();
            builder.Services.AddTransient<SupervisorRandomSurveyResponsePageViewModel>();
            builder.Services.AddTransient<FingerPrintHouseholdsPage>();
            builder.Services.AddTransient<FingerPrintHouseholdMembersPage>();
            builder.Services.AddTransient<FingerPrintHouseholdMemberCapturePage>();
            builder.Services.AddTransient<SupervisorRandomSurveyResponsePage>();
            builder.Services.AddTransient<RejectedIncorrectHouseholdsListPage>();
            builder.Services.AddTransient<RejectedIncompleteHouseholdsListPage>();
            builder.Services.AddTransient<EnumeratorShadowingScanPage>();
            builder.Services.AddTransient<EnumeratorShadowingRegistrationPage>();
            builder.Services.AddTransient<EnumeratorShadowingRegistrationListPage>();
            builder.Services.AddTransient<HouseholdFamilyTreePageViewModel>();
            builder.Services.AddTransient<DeclinedHouseholdRegistrationViewModel>();
            builder.Services.AddTransient<EnumeratorShadowingRegistrationPageViewModel>();
            builder.Services.AddTransient<FingerPrintHouseholdsViewModel>();
            builder.Services.AddTransient<FingerPrintHouseholdMembersViewModel>();
            builder.Services.AddTransient<FingerPrintHouseholdMemberCaptureViewModel>();
            builder.Services.AddTransient<EnumeratorShadowingRegistrationListPageViewModel>();
            builder.Services.AddTransient<EnumerationAreaClosingFormPageViewModel>();
            builder.Services.AddTransient<EnumeratorSearchPage>();
            builder.Services.AddTransient<EnumeratorSearchViewModel>();
            builder.Services.AddTransient<HouseholdMemberRosterViewModel>();
            builder.Services.AddTransient<EnumeratorFingerPrintCaptureViewModel>();
            builder.Services.AddTransient<HouseholdQRCodePageViewModel>();
            builder.Services.AddTransient<SupervisorDeclinedAssignedEnumeratorsViewModel>();
            builder.Services.AddTransient<LogoutPageViewModel>();
            builder.Services.AddTransient<HouseholdsOnMapViewModel>();

            return builder.Build();
        }
    }
}
