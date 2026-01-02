using Newtonsoft.Json;

namespace USR.ViewModels.ApiModels
{
    public class DownloadQuery 
    {
        public string UserName { get; set; }
        public int EnumerationAreaId { get; set; }
       public List<DownloadedHouseholdsVm> DownloadedHouseholds { get; set; }
    }

    public class DownloadedHouseholdsVm
    {
        public int ThirdPartySampleDetailId { get; set; }
    }

public class DataRequestDownloadVm
    {
        [Required] public string DataRequestCode { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
    }

    public class SuccessLoginResult
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }

        /// <summary>
        /// The Username.
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// Issued.
        /// </summary>
        public string issued { get; set; }

        /// <summary>
        /// Expiry.
        /// </summary>
        public string expires { get; set; }
    }

    public class BearerLogin
    {
        public string username { get; set; }
        public string password { get; set; }
        public string grant_type { get; set; }
    }

    public class ErrorLoginResult
    {
        [JsonProperty("error")] public string Error { get; set; }

        [JsonProperty("error_description")] public string ErrorDescription { get; set; }
    }


    public class FeedBackResponse
    {
        public string Description { get; set; }
        public int? StatusId { get; set; }
        public string HouseholdSrn { get; set; }
        public string Code { get; set; }
        public string BeneficiaryNo { get; set; }
        public int? FeedbackId { get; set; }
    }

    public class BeneficiaryEnrolledProgrammes
    {
        public string ProgrammeCode { get; set; }
        public string HouseholdSrn { get; set; }
        public string ProgrammeName { get; set; }
        public string BeneficiaryNo { get; set; }
    }

    public class SystemCodeResponse
    {
        public string SystemCode { get; set; }
        public string SystemCodeDescription { get; set; }
        public string SystemCodeOption { get; set; }
        public string ParentCode { get; set; }
    }

    public class PartnerGeoMasterResponse
    {
        public string StateName { get; set; }
        public string StateCode { get; set; }
        public string RegionName { get; set; }
        public string RegionCode { get; set; }
        public string DistrictName { get; set; }
        public string DistrictCode { get; set; }
    }

    public class ApiFeedBackResponse
    {
        public string Description { get; set; }
        public int? StatusId { get; set; }
        public string HouseholdSrn { get; set; }
        public string Code { get; set; }
        public string BeneficiaryNo { get; set; }
    }


    public class ProcFeedBackResponse
    {
        public string Description { get; set; }
        public int? StatusId { get; set; }
    }

    public class ApiFeedBackProgrammeResponse
    {
        public string Description { get; set; }
        public int? StatusId { get; set; }
        public string HouseholdSrn { get; set; }
        public string Code { get; set; }
        public string BeneficiaryNo { get; set; }
        public string IDNumber { get; set; }
        public string BiometricID { get; set; }
        public List<EnrolledProgrammes> Programmes { get; set; }
    }

    public class EnrolledProgrammes
    {

        public string EnrolamentDate { get; set; }
        public string ProgrammeCode { get; set; }
        public string ProgrammeName { get; set; }
    }

    public class ApiError
    {
        public int Code { get; set; }

        public List<string> Errors { get; set; }
    }

    public class EnumeratorSearchVm
    {
        public string Id { get; set; }
        public bool ReturnFps { get; set; }
    }

    public class EnumeratorResultVm : ApiStatus
    {
        public string Id { get; set; }
        public MobileAppUsersView? Enumerator { get; set; }
        public List<EnumeratorFingerPrint> EnumeratorFingerPrints { get; set; }

    }

    public class EnumeratorSubmitFingerprintsVm
    {
        public int? EnumeratorId { get; set; }
        public List<EnumeratorFingerPrintModel> EnumeratorFingerPrints { get; set; }
        public List<EnumeratorMissingFingerPrintModel> MissingEnumeratorFingerPrints { get; set; }
    }

    public class EnumeratorFingerPrintModel
    {

        public int EnumeratorId { get; set; }
        public string Bmp { get; set; }
        public string Iso { get; set; }
        public string Wsq { get; set; }
        public string FingerType { get; set; }

    }

    public class EnumeratorMissingFingerPrintModel
    {
        public string FingerType { get; set; }
        public int ReasonId { get; set; }
    }

}
