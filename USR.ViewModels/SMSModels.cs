using Newtonsoft.Json;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels
{

    public class SmsReportVm
    {
        public string MessageID { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Message { get; set; }
        public string DLRStatus { get; set; }
        public string DLRTime { get; set; }

    }
    public class SmsVm
    {
        public string mobile { get; set; }
        public string message { get; set; }
        public string senderid { get; set; }

    }

    public class SmsResponseVm
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }

        public Data Data { get; set; }
    }

    public class Data
    {
        public string MessageID { get; set; }
        public string Description { get; set; }
        public object DeliveryCallBack { get; set; }
        public object Details { get; set; }
    }

    public class GrievanceSmsModel
    {
        public string ClaimantFullName { get; set; }
        public string GrievanceNumber { get; set; }
        public string CreatedOn { get; set; }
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

        [JsonProperty("tokenExpiryDate")]
        public string ExpiresAt { get; set; }

        public string Error { get; set; }

        public string ErrorDescription { get; set; }
        public bool Success { get; set; }

        [JsonProperty("access_token")]
        public string access_token { get; set; }
    }
    public class SmsListViewModel : PagerFields
    {
        public IPagedList<SmsTemplate> SmsTemplates { get; set; }

        public SmsTemplate SmsTemplate { get; set; }
        public string Search { get; set; }
        public int? CategoryId { get; set; }

        public string Name { get; set; }

    }
}
