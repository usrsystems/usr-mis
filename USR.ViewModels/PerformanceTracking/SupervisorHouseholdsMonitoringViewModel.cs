using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.PerformanceTracking
{
    public class SupervisorHouseholdsMonitoringViewModel :PagerFields
    {
        [DisplayName("Enumeration Area")]
        public int? EnumerationAreaId { get; set; }

        [DisplayName("Supervisor Name")]
        public int? EnumeratorId { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        [DisplayName("Supervisor Name")]
        public string EnumeratorName { get; set; }

        [DisplayName("App Version ")]
        public string AppVersion { get; set; }

        [DisplayName("App Build ")]
        public string AppBuild { get; set; }

        [DisplayName("Device Approved Households")]
        public int TotalApprovedHouseholds { get; set; }

        [DisplayName("Households Pending Reviews")]
        public int TotalHouseholdsPendingReviews { get; set; }

        [DisplayName("Device Rejected Households")]
        public int TotalRejectedHouseholds { get; set; }

        [DisplayName("Device Declined Households")]
        public int TotalDeclinedHouseholds { get; set; }

        [DisplayName("Total Synced Households")]
        public int TotalSubmittedHouseholds { get; set; }

        [DisplayName("Last Synced On")]
        public DateTime SyncedOn { get; set; }

        [DisplayName("Synced Today")]
        public int SubmittedToday { get; set; }

        [DisplayName("Supervised Today")]
        public int SupervisedToday { get; set; }

        [DisplayName("Surveyed Today")]
        public int SurveyedToday { get; set; }

        [DisplayName("Surveyed Yesterday")]
        public int SurveyedYesterday { get; set; }

        public SupervisorHouseholdsMonitoringView SupervisorHouseholdsMonitoring { get; set; }
        public IPagedList<SupervisorHouseholdsMonitoringView> SupervisorHouseholds { get; set; }
    }

    public class EnumeratorHouseholdsMonitoringViewModel : PagerFields
    {
        [DisplayName("Enumeration Area")]
        public int? EnumerationAreaId { get; set; }

        [DisplayName("Supervisor Name")]
        public int? EnumeratorId { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        [DisplayName("Enumerator Name")]
        public string EnumeratorName { get; set; }

        [DisplayName("App Version ")]
        public string AppVersion { get; set; }

        [DisplayName("Enumerator UserName ")]
        public string UserName { get; set; }

        [DisplayName("Enumeration Area ")]
        public string EnumerationAreaName { get; set; }

        [DisplayName("Enumerator Name")]
        public string FullName { get; set; }

        [DisplayName("Synced Today")]
        public int SubmittedToday { get; set; }

        [DisplayName("Supervised Today")]
        public int SupervisedToday { get; set; }

        [DisplayName("Surveyed Today")]
        public int SurveyedToday { get; set; }

        [DisplayName("Surveyed Yesterday")]
        public int SurveyedYesterday { get; set; }

        [DisplayName("Device Registered Households")]
        public int TotalRegisteredHouseholds { get; set; }

        [DisplayName("Missing Households")]
        public int MissingRecords { get; set; }

        [DisplayName("Total Synced Households")]
        public int TotalSyncedRecords { get; set; }

        public EnumeratorHouseholdsMonitoringView EnumeratorHouseholdsMonitoring { get; set; }
        public IPagedList<EnumeratorHouseholdsMonitoringView> EnumeratorHouseholds { get; set; }
    }
}
