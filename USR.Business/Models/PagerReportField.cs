namespace USR.Business.Models
{
    public class PagerReportField: PagerFields
    {
        [DisplayName("Report Type")]
        public int? ReportTypeId { get; set; }
        [DisplayName("Group By")]
        public string GroupBy { get; set; }
    }
}