using Newtonsoft.Json;
using QA.Mobile.Database;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Models
{

    public class ScannedDeviceResponse
    {
        public string ResultStatus { get; set; }
        public string Description { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public bool SuccessStatus { get; set; }
    }

  
   
    public class LocationParameters
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? Accuracy { get; set; }
    }

    public class SupervisorDataUploadPostVm
    {
        public SupervisorRegistrationVM Household { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }
    }


    public class SupervisorDataSharingPostVm
    {
        public RegistrationVM Household { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }
    }

    public class PostVm
    {
        public LocalDeviceInfo LocalDeviceInfo { get; set; }
    }

    public class ListingPostVm
    {
        public RegistrationVM Household { get; set; }
        public HouseholdCharacteristics HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<RegistrationMember> HouseholdMembers { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public HouseholdService HouseholdService { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }
    }
    public class DataSharingPostVm
    {
        public RegistrationVM Household { get; set; }
        public List<ProposedMasterName> ProposedNames { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }
    }
    public class TrackDeviceViewModel
    {
        public SecurityCheckVM SecurityDetails { get; set; }
        public List<DevicePositionViewModel> DevicePositions { get; set; }

    }
    public class DevicePositionViewModel
    {
        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public string GpsAccuracy { get; set; }
        public bool IsOnline { get; set; }
        public DateTime DeviceTime { get; set; }

    }
    public class VerificationVisitsPostVm
    {
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        public RegistrationVM Household { get; set; }
        public HouseholdCharacteristics HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<RegistrationMember> HouseholdMembers { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public HouseholdService HouseholdService { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }
    }
    public class RegistrationPostVm : PostVm
    {
        public Registration Household { get; set; }
    }
    public class DownloadQuery
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string UserName { get; set; }
        public int RegistrationPoint { get; set; }

        public List<DownloadedHouseholdsVm> DownloadedHouseholds { get; set; }
    }

    public class DownloadedHouseholdsVm
    {
        public int ThirdPartySampleDetailId { get; set; }
    }


    public class PaginationFilter
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
    }
    public class VerifyFingerPrintVm
    {
        public string Iso { get; set; }
        public string Bmp { get; set; }
        public string Wsq { get; set; }

    }
    public class VerifyFingerPrintResponse
    {
        public string Status { get; set; }
        public string Description { get; set; }
        public RegistrationMember HouseholdMember { get; set; }
    }
    public class LoginTokenVm
    {
        public string username { get; set; }
        public string password { get; set; }
        public string grant_type { get; set; }


    }

    public class EnumeratorSearchVm
    {
        public string Id { get; set; }
        public bool ReturnFps { get; set; }
    }

    public class EnumeratorResultVm : ApiStatus
    {
        public string Id { get; set; }
        public Enumerator? Enumerator { get; set; }
        public List<EnumeratorFingerPrint> EnumeratorFingerPrints { get; set; }
        public List<MissingEnumeratorFingerPrint> MissingEnumeratorFingerPrints { get; set; }


    }

    public class LoginVm
    {
        public string UserId { get; set; }
        public string Pin { get; set; }
        public string Id { get; set; }
        public string Wsq { get; set; }
        public string Bmp { get; set; }
        public string Iso { get; set; }
        public string SerialNumber { get; set; }
    }
    public class ResetPasswordVm
    {
        public string UserId { get; set; }
        public string OldPin { get; set; }
        public string NewPin { get; set; }
    }
    public class ForgotPinVm
    {
        public string NationalIdNo { get; set; }
        public int EmailAddress { get; set; }
    }
    public class DeviceLinkageVm
    {
        public string DeviceIMEI { get; set; }
        public string UserName { get; set; }
    }
    public class ApiStatus : PaginationFilter
    {
        public string Description { get; set; }
        public int? StatusId { get; set; }
        public int? Id { get; set; }
        public bool ResultStatus { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int? HouseholdId { get; set; }
        public bool SuccessStatus { get; set; }
        public string StatusCode { get; set; }
        public string Code { get; set; }
        public List<EnumeratorHouseholdsStatistic> EnumeratorStatistics { get; set; }
        public List<SupervisorHouseholdsStatistic> SupervisorStatistics { get; set; }
    }
    public class AppVersionVm
    {
        public string Version { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class LocalDeviceInfo
    {
        public string DeviceId { get; set; }

        public string DeviceModel { get; set; }

        public string DeviceManufacturer { get; set; }

        public string DeviceName { get; set; }

        public string Version { get; set; }

        public string VersionNumber { get; set; }

        public string AppVersion { get; set; }

        public string AppBuild { get; set; }

        public string Platform { get; set; }

        public string Idiom { get; set; }

        public bool IsDevice { get; set; }
    }
    public class ScannedDevicesInfo
    {
        public string DeviceName { get; set; }
        public string DeviceAddress { get; set; }
        public string BondedState { get; set; }

    }
    public class DeviceInfoVm
    {
        public string PhoneNumber { get; set; }
        public int SimSlotIndex { get; set; }
        public string Imei { get; set; }
        public string CarrierName { get; set; }
        public string SimState { get; set; }

        public Color Tint { get; set; }
    }

    public class AccountResponse
    {
        [JsonProperty("token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("tokenExpiryHours")]
        public int ExpiresIn { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("tokenIssuedDate")]
        public string IssuedAt { get; set; }

        public DateTime TokenExpiryDate { get; set; }

        public DateTime AccessTokenIssuedDate { get; set; }
        
        public string Error { get; set; }

        public string ErrorDescription { get; set; }

        public bool Success { get; set; }
    }

    public class EnumeratorLoginResponse 
    {
        public Enumerator Enumerator { get; set; }
        public Enumerator Supervisor { get; set; }
        public List<Enumerator> SupervisorMembers { get; set; }
        public List<Devices> Devices { get; set; }
        public List<Programme> Programes { get; set; }
        public List<State> States { get; set; }
        public List<Regions> Regions { get; set; }
        public List<District> Districts { get; set; }
        public List<EnumerationAreaCommunity> EnumerationAreaCommunities { get; set; }
        public List<Community> Communities { get; set; }
        public List<Village> Villages { get; set; }
        public List<SystemCode> SystemCodes { get; set; }
        public List<EnumeratorDevice> EnumeratorDevices { get; set; }
        public List<EnumeratorDevice> SupervisorDevices { get; set; }
        public List<SystemCodeDetail> SystemCodeDetails { get; set; }
        public List<EnumeratorDevice> MembersDevices { get; set; }
        public List<Roles> Roles { get; set; }
        public List<SystemSettings> SystemSetting { get; set; }
        public List<EnumeratorFingerPrintVm> EnumeratorFingerPrints { get; set; }
        public List<MasterName> MasterNames { get; set; }
        public List<CRFQuestion> CRFQuestions { get; set; }
        public AccountResponse Token { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
    }

    public class RegistrationDownloadDataResponse : ApiStatus
    {
        public List<Registration> Households { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
    }

    public class RegistrationUploadDataResponse : ApiStatus
    {
        public Registration Household { get; set; }
    }

    public class VerificationVisitsRegistrationDownloadDataResponse
    {
        public List<Registration> Household { get; set; }
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
        public List<VerificationVisitsHousholdVM> HouseholdDetails { get; set; }

        public string Error { get; set; }
        public bool ResultStatus { get; set; }
        public string ErrorDescription { get; set; }
    }



    public class SelectableItemWrapper<T>
    {
        public bool IsSelected { get; set; }
        public T Item { get; set; }
    }

    public class VerificationVisitsExport
    {
        public List<VerificationVisitHousehold> VerificationVisitHouseholds { get; set; }
        public List<Registration> Households { get; set; }
    }
}