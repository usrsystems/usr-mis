namespace USR.Business.Views
{
    [LocalizedModel]
    public class CvListDetailView
    {
        public int Id { get; set; }
        public int CommunityValidationListId { get; set; }
        [DisplayName("SRN")]
        public string Srn { get; set; }
        [DisplayName("HH Name")]
        public string ApplicantName { get; set; }
        [DisplayName("No. HH Members")]
        public int Members { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Community { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public string Reason { get; set; }
    }
}