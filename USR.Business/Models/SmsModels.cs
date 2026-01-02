namespace USR.Business.Models
{
    public class SmsTemplate
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public SystemCodeDetail Category { get; set; }
        public string Code { get; set; }

        public string Template { get; set; }

        public string PlaceholderKeys { get; set; }

    }
    public class SmsResponseJsonLog
    {
        public int Id { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Json { get; set; }

    }
    public class SmsDeliveryDetail
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Message { get; set; }
        public string Reponse { get; set; }
        public string DeliveryReport { get; set; }

    }
}
