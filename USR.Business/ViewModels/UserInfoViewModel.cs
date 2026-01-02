using Newtonsoft.Json;
using System;

namespace USR.ViewModels
{ 
    
    public class SuccessLoginResult
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string userName { get; set; }
        public string issued { get; set; }
        public string expires { get; set; }
    }
  
    public class ErrorLoginResult
    {
       
        [JsonProperty("error")]
        public string Error { get; set; }
        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }

    public class DataEnumerator
    {
        public string Id { get; set; }
        public int PspId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
    public class TokenValidator
    {
        public string UserId { get; set; }
        public long ClientId { get; set; }
        public long PspId { get; set; }
        public int nbf { get; set; }
        public int exp { get; set; }
        public int iat { get; set; }
    }
    public class UserInfoViewModel
    {
        public string Email { get; set; }

        public bool HasRegistered { get; set; }

        public string LoginProvider { get; set; }
    }
}