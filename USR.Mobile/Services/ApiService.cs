using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Refit;
using System.Net;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.ViewModels;
using LoginVm = USR.Mobile.Models.LoginVm;

namespace USR.Mobile.Services
{
    public class ApiService : IApi
    {
        private static readonly Lazy<ApiService> _instance = new(() => new ApiService());
        public static ApiService Instance => _instance.Value;

        private readonly IApi _api;

        private ApiService()
        {
            var url = Constants.BaseApiAddress;

            var httpClientHandler = new HttpClientHandler
            {
                AllowAutoRedirect = true,
                SslProtocols = System.Security.Authentication.SslProtocols.Tls13 | System.Security.Authentication.SslProtocols.Tls12,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                UseCookies = false
            };

            httpClientHandler.ServerCertificateCustomValidationCallback = (message, certificate, chain, sslPolicyErrors) => true;


            var httpClient = new HttpClient(httpClientHandler)
            {
                BaseAddress = new Uri(url),
                Timeout = TimeSpan.FromMinutes(15)
            };

            httpClient.DefaultRequestHeaders.ConnectionClose = true; 

            var refitSettings = new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(
                new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    NullValueHandling = NullValueHandling.Ignore
                })
            };

            _api = RestService.For<IApi>(httpClient, refitSettings);
        }


        public async Task<AccountResponse> LoginAsync(LoginTokenVm vm)
        {
            return await _api.LoginAsync(vm);
        }

        public async Task<ApiStatus> PostDeclinedRegistration(DeclinedRegistration vm, string token)
        {
            return await _api.PostDeclinedRegistration(vm, token);
        }


        public async Task<ApiStatus> CloseRegistrationEnumerationArea(EnumerationAreaClosure vm, string token)
        {
            return await _api.CloseRegistrationEnumerationArea(vm, token);
        }
        

        public async Task<ApiStatus> PostRegistrationErrorLogs(RegistrationErrorLog vm, string token)
        {
            return await _api.PostRegistrationErrorLogs(vm, token);
        }

        public async Task<ScannedDeviceResponse> LinkDeviceAsync(DeviceLinkageVm vm)
        {
            return await _api.LinkDeviceAsync(vm);
        }

        public async Task<AccountResponse> ForgotPasswordAsync(ForgotPinVm vm, string token)
        {
            return await _api.ForgotPasswordAsync(vm, token);
        }

        public async Task<EnumeratorLoginResponse> LoginEnumerator(LoginVm vm, string token)
        {
            return await _api.LoginEnumerator(vm, token);
        }

        public async Task<ApiStatus> ResetPasswordsEnumerator(ResetPasswordVm vm, string token)
        {
            return await _api.ResetPasswordsEnumerator(vm, token);
        }

        public async Task<RegistrationDownloadDataResponse> RegistrationListByCentre(string id, string token)
        {
            return await _api.RegistrationListByCentre(id, token);
        }

        public async Task<RegistrationDownloadDataResponse> GetEnumeratorsSupervisionRegistrationList(DownloadQuery vm, string token)
        {

            return await _api.GetEnumeratorsSupervisionRegistrationList(vm, token);
        }


        public async Task<RegistrationDownloadDataResponse> DownloadRejectedEnumeratorRegistrationListByCentre(DownloadQuery vm, string token)
        {

            return await _api.DownloadRejectedEnumeratorRegistrationListByCentre(vm, token);
        }

        public async Task<VerificationVisitsRegistrationDownloadDataResponse> GetVerificationVisitsRegistrationbyCentre(string id, string token)
        {
            return await _api.GetVerificationVisitsRegistrationbyCentre(id, token);
        }


        public async Task<ApiStatus> PostSupervisorHouseholdRecords(SupervisorDataUploadPostVm household, string token)
        {
            return await _api.PostSupervisorHouseholdRecords(household, token);
        }

        public async Task<ApiStatus> PostHouseholdRegistration(DataSharingPostVm household, string token)
        {
            return await _api.PostHouseholdRegistration(household, token);
        }

        public async Task<ApiStatus> PostHouseholdRegistrationUpdates(SupervisorDataUploadPostVm household, string token)
        {
            return await _api.PostHouseholdRegistrationUpdates(household, token);
        }

        public async Task<ApiStatus> PostHouseholdVerificationVisit(VerificationVisitsPostVm household, string token)
        {
            return await _api.PostHouseholdVerificationVisit(household, token);
        }

        public async Task<ApiStatus> PostEnumeratorShadowing(EnumeratorShadowingCheckList vm, string token)
        {
            return await _api.PostEnumeratorShadowing(vm, token);
        }
        
        public async Task<EnumeratorLoginResponse> GetInitialSetups(string id, string token)
        {
            return await _api.GetInitialSetups(id, token);
        }

        public async Task<ApiStatus> ForgotPin(string nationalIdNo, string emailAddress, string token)
        {
            return await _api.ForgotPin(nationalIdNo, emailAddress, token);
        }

        public async Task<ApiStatus> ChangePin(string currentPin, string newPin, string id, string token)
        {
            return await _api.ChangePin(currentPin, newPin, id, token);
        }

        public async Task<VerifyFingerPrintResponse> VerifyEnumeratorFingerPrint(VerifyFingerPrintVm vm, string token)
        {
            return await _api.VerifyEnumeratorFingerPrint(vm, token);
        }

        public async Task<VerifyFingerPrintResponse> VerifyFingerPrint(VerifyFingerPrintVm vm, string token)
        {
            return await _api.VerifyFingerPrint(vm, token);
        }

        public async Task LogoutAsync(string token)
        {
            await _api.LogoutAsync(token);
        }

        public async Task<RegistrationUploadDataResponse> UpdatesRegistrationListByCentre(HouseholdUpdatesQuery household, string token)
        {
            return await _api.UpdatesRegistrationListByCentre(household, token);
        }


        public async Task<string> GetAppVersion()
        {
            return await _api.GetAppVersion();
        }

        public async Task<ApiStatus> TrackDevice(TrackDeviceViewModel vm, string token)
        {
            return await _api.TrackDevice(vm, token);
        }

        public async Task<EnumeratorResultVm> SearchEnumerator(EnumeratorSearchVm vm, string token)
        {
            return await _api.SearchEnumerator(vm, token);
        }

        public async Task<EnumeratorResultVm> UpdateEnumeratorFingerPrints(EnumeratorSubmitFingerprintsVm vm, string token)
        {
            return await _api.UpdateEnumeratorFingerPrints(vm, token);
        }

        public async Task<DeclinedRegistration> DownloadDeclinedRegistration(DeclinedHouseholdQuery vm, string token)
        {
            return await _api.DownloadDeclinedRegistration(vm, token);
        }

        public async Task<ApiStatus> PostEnumeratorDeviceStatistics(EnumeratorDeviceStatisticsVM  vm, string token)
        {
            return await _api.PostEnumeratorDeviceStatistics(vm, token);
        }

        public async Task<ApiStatus> PostSupervisorDeviceStatistics(SupervisorDeviceStatisticsVM vm, string token)
        {
            return await _api.PostSupervisorDeviceStatistics(vm, token);
        }

    }
}