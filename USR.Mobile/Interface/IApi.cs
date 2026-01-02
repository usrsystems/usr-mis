using Refit;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Interface
{
    public interface IAsyncInitialization
    {
        Task Initialization { get; }
    }
    public interface IApi
    {

        [Post("/api/v1/Account/Token")]
        Task<AccountResponse> LoginAsync([Body] LoginTokenVm vm);


        [Post("/api/v1/Account/ForgotPassword/")]
        Task<AccountResponse> ForgotPasswordAsync(ForgotPinVm vm, string token);


        [Post("/api/v1/Account/LinkDevice/")]
        Task<ScannedDeviceResponse> LinkDeviceAsync(DeviceLinkageVm vm);

        [Post("/api/v1/Account/Login")]
        Task<EnumeratorLoginResponse> LoginEnumerator([Body] LoginVm vm, [Header("Authorization")] string token);


        [Post("/api/v1/Account/ResetPassword")]
        Task<ApiStatus> ResetPasswordsEnumerator([Body] ResetPasswordVm vm, [Header("Authorization")] string token);


        [Get("/api/v1/Registration/GetRegistration/{id}/")]
        Task<RegistrationDownloadDataResponse> RegistrationListByCentre([AliasAs("id")] string id, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/GetEnumeratorsSupervisionRegistrationList/")]
        Task<RegistrationDownloadDataResponse> GetEnumeratorsSupervisionRegistrationList([Body] DownloadQuery vm, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/GetRejectedEnumeratorRegistrationListByCentre/")]
        Task<RegistrationDownloadDataResponse> DownloadRejectedEnumeratorRegistrationListByCentre([Body] DownloadQuery vm, [Header("Authorization")] string token);



        [Post("/api/v1/Registration/GetHouseholdRegistrationUpdates/")]
        Task<RegistrationUploadDataResponse> UpdatesRegistrationListByCentre([Body] HouseholdUpdatesQuery household, [Header("Authorization")] string token);


        [Get("/api/v1/Registration/GetVerificationVisitsRegistration/{id}/")]
        Task<VerificationVisitsRegistrationDownloadDataResponse> GetVerificationVisitsRegistrationbyCentre([AliasAs("id")] string id, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostSupervisorHouseholdRecords/")]
        Task<ApiStatus> PostSupervisorHouseholdRecords([Body] SupervisorDataUploadPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostHouseholdRegistration/")]
        Task<ApiStatus> PostHouseholdRegistration([Body] DataSharingPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostDeclinedRegistration/")]
        Task<ApiStatus> PostDeclinedRegistration([Body] DeclinedRegistration household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/CloseRegistrationEnumerationArea/")]
        Task<ApiStatus> CloseRegistrationEnumerationArea([Body] EnumerationAreaClosure household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostEnumeratorShadowing/")]
        Task<ApiStatus> PostEnumeratorShadowing([Body] EnumeratorShadowingCheckList household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostRegistrationErrorLogs/")]
        Task<ApiStatus> PostRegistrationErrorLogs([Body] RegistrationErrorLog household, [Header("Authorization")] string token);

        [Post("/api/v1/Registration/PostHouseholdRegistrationUpdates/")]
        Task<ApiStatus> PostHouseholdRegistrationUpdates([Body] SupervisorDataUploadPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostHouseholdVerificationVisits/")]
        Task<ApiStatus> PostHouseholdVerificationVisit([Body] VerificationVisitsPostVm household, [Header("Authorization")] string token);


        [Get("/api/v1/Registration/DownloadInitialSetups/{id}/")]
        Task<EnumeratorLoginResponse> GetInitialSetups(string id, [Header("Authorization")] string token);


        [Post("/api/v1/Account/ForgotPin/")]
        Task<ApiStatus> ForgotPin(string nationalIdNo, string emailAddress, [Header("Authorization")] string token);


        [Post("/api/v1/Account/ChangePin/")]
        Task<ApiStatus> ChangePin(string currentPin, string newPin, string id, [Header("Authorization")] string token);

        [Post("/api/v1/FingerPrints/VerifyEnumeratorFingerPrint/")]
        Task<VerifyFingerPrintResponse> VerifyEnumeratorFingerPrint([Body] VerifyFingerPrintVm vm, [Header("Authorization")] string token);

        [Post("/api/v1/FingerPrints/VerifyFingerPrint/")]
        Task<VerifyFingerPrintResponse> VerifyFingerPrint([Body] VerifyFingerPrintVm vm, [Header("Authorization")] string token);


        [Post("/api/v1/Account/Logout/")]
        Task LogoutAsync([Header("Authorization")] string token);


        [Get("/api/v1/Account/GetAppVersion")]
        Task<string> GetAppVersion();


        [Post("/api/v1/DevicesTracker/TrackDevice/")]
        Task<ApiStatus> TrackDevice([Body] TrackDeviceViewModel device, [Header("Authorization")] string token);


        [Post("/api/v1/FingerPrints/SearchEnumerator")]
        Task<EnumeratorResultVm> SearchEnumerator([Body] EnumeratorSearchVm vm, [Header("Authorization")] string token);


        [Post("/api/v1/FingerPrints/UpdateEnumeratorFingerPrints")]
        Task<EnumeratorResultVm> UpdateEnumeratorFingerPrints([Body] EnumeratorSubmitFingerprintsVm vm, [Header("Authorization")] string token);



        [Post("/api/v1/Registration/SearchDeclinedHousehold/")]
        Task<DeclinedRegistration> DownloadDeclinedRegistration([Body] DeclinedHouseholdQuery household, [Header("Authorization")] string token);


        [Post("/api/v1/Registration/PostEnumeratorDeviceStatistics/")]
        Task<ApiStatus> PostEnumeratorDeviceStatistics([Body] EnumeratorDeviceStatisticsVM household, [Header("Authorization")] string token);

        [Post("/api/v1/Registration/PostSupervisorDeviceStatistics/")]
        Task<ApiStatus> PostSupervisorDeviceStatistics([Body] SupervisorDeviceStatisticsVM household, [Header("Authorization")] string token);

    }
}