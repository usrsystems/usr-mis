
namespace USR.ViewModels
{
    public class SmsViewModel<T>
    {
        public T SMS { set; get; }
        public string PhoneNumber { set; get; }
    }

    public class EmailViewModel<T>
    {
        public string EmailAddress => To;
        public string FirstName { set; get; }
        public string Subject { set; get; }
        public string To { set; get; }
        public T Email { set; get; }
        public bool IsHtml { get; set; } = true;
        public string LinkHome { get; set; }
        public string SiteName { get; set; }
        public string QrCodeContentId { get; set; }
        public byte[] QRCode { get; set; }
    }
}
