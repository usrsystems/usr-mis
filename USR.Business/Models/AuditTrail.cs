namespace USR.Business.Models
{
    [LocalizedModel]
    public class AuditTrail
    {
        public int Id { get; set; }

        [DisplayName("User")]
        public string UserId { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy hh:mm }")]
        [DisplayName("Date")]
        public DateTime Date { get; set; }

        public DateTime DateNow => Date.AddHours(3);

        [DisplayName("User Agent")]
        public string UserAgent { get; set; }

        [DisplayName("Request Ip Address")]
        public string RequestIpAddress { get; set; }

        [DisplayName("Change Type")]
        public string ChangeType { get; set; }

        public string TableName { get; set; }

        [DisplayName("Record Id")]
        public string RecordId { get; set; }

        [DisplayName("Old Value")]
        public string OldValue { get; set; }

        [DisplayName("Record Details")]
        public string NewValue { get; set; }

        [DisplayName("PC Name")]
        public string PCName { get; set; }

        public string Description { get; set; }
        public ApplicationUser User { get; set; }
    }
    [LocalizedModel]
    public class AuditTrailTable
    {
        public int Id { get; set; }
        public string Module { get; set; }
        public string Tables { get; set; }
        public string Link { get; set; }
    }
}