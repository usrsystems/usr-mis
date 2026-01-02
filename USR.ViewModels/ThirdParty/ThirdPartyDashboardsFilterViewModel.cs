using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.ViewModels.Dashboards;

namespace USR.ViewModels.ThirdParty
{
    public class ThirdPartyDashboardsFilterViewModel
    {
        [DisplayName("Approved Samples")] 
        public int? ApprovedSamples { get; set; }
        [DisplayName("Generated Samples")] 
        public int? GeneratedSamples { get; set; }
        [DisplayName("Pending Samples")] 
        public int? PendingRegistration { get; set; }
        [DisplayName("Registered Samples")]
        public int? RegisteredSamples  { get; set; }
        [DisplayName("Total Samples")] 
        public int? TotalSamples { get; set; }
        public DashboardThirdPartySummaryData SummaryData { get; set; }
        public List<DashboardThirdPartySummaryDataByGeolocations> SummaryDataByGeolocation { get; set; }
    }
    public class DataCollectionDashboardsFilterViewModel
    {
        [DisplayName("Approved Samples")]
        public int? ApprovedSamples { get; set; }
        [DisplayName("Generated Samples")]
        public int? GeneratedSamples { get; set; }
        [DisplayName("Pending Samples")]
        public int? PendingRegistration { get; set; }
        [DisplayName("Registered Samples")]
        public int? RegisteredSamples { get; set; }
        [DisplayName("Total Samples")]
        public int? TotalSamples { get; set; }
        public DataCollectionDashboardSummaryData SummaryData { get; set; }
        public List<DashboardThirdPartySummaryDataByGeolocations> SummaryDataByGeolocation { get; set; }
    }
    public class DashboardThirdPartySummaryData
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string GeneratedSamples { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string PendingRegistration { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int RegisteredSamples { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? TotalSamples { get; set; }
    }

    public class DataCollectionDashboardSummaryData
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string TotalHousehods { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string AwaitingSupervisorReview { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string AwaitingEnumeratorReview { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string Approved { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string AwaitingPartnerReview { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string AwaitingReview { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string Rejected { get; set; }
    }
    public class DataCollectionDashboardSummaryDataByGeolocations
    {
        public string State { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHousehods { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AwaitingSupervisorReview { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AwaitingEnumeratorReview { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Approved { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AwaitingPartnerReview { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AwaitingReview { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Rejected { get; set; }
    }
    public class DashboardThirdPartySummaryDataByGeolocations
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHouseholds { get; set; }
        public string State { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int GeneratedSamples { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int PendingRegistration { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int RegisteredSamples { get; set; }
    }
}
