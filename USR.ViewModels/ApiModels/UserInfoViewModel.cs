namespace USR.ViewModels.ApiModels
{



    public class DataEnumerator
    {
        public string Id { get; set; }
        public int PspId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }

    public class UserInfoViewModel
    {
        public string Email { get; set; }

        public bool HasRegistered { get; set; }

        public string LoginProvider { get; set; }
    }
}