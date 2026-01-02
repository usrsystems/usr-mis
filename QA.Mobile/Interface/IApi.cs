using Refit;
using QA.Mobile.Database;
using QA.Mobile.Models;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Interface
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


        [Get("/api/v1/ThirdPartyRegistration/GetRegistration/{id}/")]
        Task<RegistrationDownloadDataResponse> RegistrationListByCentre([AliasAs("id")] string id, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/GetEnumeratorsSupervisionRegistrationList/")]
        Task<RegistrationDownloadDataResponse> GetEnumeratorsSupervisionRegistrationList([Body] DownloadQuery vm, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/GetRejectedEnumeratorRegistrationListByCentre/")]
        Task<RegistrationDownloadDataResponse> DownloadRejectedEnumeratorRegistrationListByCentre([Body] DownloadQuery vm, [Header("Authorization")] string token);



        [Post("/api/v1/ThirdPartyRegistration/GetHouseholdRegistrationUpdates/")]
        Task<RegistrationUploadDataResponse> UpdatesRegistrationListByCentre([Body] HouseholdUpdatesQuery household, [Header("Authorization")] string token);


        [Get("/api/v1/ThirdPartyRegistration/GetVerificationVisitsRegistration/{id}/")]
        Task<VerificationVisitsRegistrationDownloadDataResponse> GetVerificationVisitsRegistrationbyCentre([AliasAs("id")] string id, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostSupervisorHouseholdRecords/")]
        Task<ApiStatus> PostSupervisorHouseholdRecords([Body] SupervisorDataUploadPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostHouseholdRegistration/")]
        Task<ApiStatus> PostHouseholdRegistration([Body] DataSharingPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostDeclinedRegistration/")]
        Task<ApiStatus> PostDeclinedRegistration([Body] DeclinedRegistration household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/CloseRegistrationEnumerationArea/")]
        Task<ApiStatus> CloseRegistrationEnumerationArea([Body] EnumerationAreaClosure household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostEnumeratorShadowing/")]
        Task<ApiStatus> PostEnumeratorShadowing([Body] EnumeratorShadowingCheckList household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostRegistrationErrorLogs/")]
        Task<ApiStatus> PostRegistrationErrorLogs([Body] RegistrationErrorLog household, [Header("Authorization")] string token);

        [Post("/api/v1/ThirdPartyRegistration/PostHouseholdRegistrationUpdates/")]
        Task<ApiStatus> PostHouseholdRegistrationUpdates([Body] SupervisorDataUploadPostVm household, [Header("Authorization")] string token);


        [Post("/api/v1/ThirdPartyRegistration/PostHouseholdVerificationVisits/")]
        Task<ApiStatus> PostHouseholdVerificationVisit([Body] VerificationVisitsPostVm household, [Header("Authorization")] string token);


        [Get("/api/v1/ThirdPartyRegistration/DownloadInitialSetups/{id}/")]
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



        [Post("/api/v1/ThirdPartyRegistration/SearchDeclinedHousehold/")]
        Task<DeclinedRegistration> DownloadDeclinedRegistration([Body] DeclinedHouseholdQuery household, [Header("Authorization")] string token);



        [Post("/api/v1/ThirdPartyRegistration/GetEnumeratorAssignedHouseholds/")]
        Task<List<Registration>> GetAssignedThirdPartyHouseholds([Body] DownloadQuery vm, [Header("Authorization")] string token);


    }
}