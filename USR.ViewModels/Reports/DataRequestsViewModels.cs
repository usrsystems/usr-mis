namespace USR.ViewModels.Reports
{

    public class DeviceListViewModel : PagerReportField
    {
        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        [DisplayName("Registration Plan")]
        public int? RegistrationPlanId { get; set; }
        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }
        [DisplayName("Supervisor")]
        public int? SupervisorId { get; set; }
        [DisplayName("Enumerator")]
        public int? EnumeratorId { get; set; }
        [DisplayName("Device")]
        public int? DeviceId { get; set; }
        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? StatusId { get; set; }
        public IPagedList<LatestDevicePositionsView> LatestDevicePositions { get; set; }
        public List<LatestDevicePositionsView> LatestDevicePositionsList { get; set; }
        public LatestDevicePositionsView LatestDevicePosition { get; set; }

    }

    [LocalizedModel]
    public class DataRequestListViewModel : PagerReportField
    {
        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public DataRequest DataRequest { get; set; }
        public IPagedList<DataRequest> DataRequests { get; set; }

        public DataRequestSummaryViewModel Summary { get; set; }
        public List<DataRequestSummaryViewModel> SummaryData { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);
    }

    [LocalizedModel]
    public class DataRequestSummaryViewModel
    {
        [DisplayName("No. of Requests")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Count { get; set; }
        [DisplayName("Partner Name")]
        public string Name { get; set; }



    }

}