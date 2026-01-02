using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class SupervisorHouseholdsMonitoring
    {
        public int Id { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public int TotalApprovedHouseholds { get; set; }
        public int TotalHouseholdsPendingReviews { get; set; }
        public int TotalRejectedHouseholds { get; set; }
        public int TotalDeclinedHouseholds { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public DateTime SyncedOn { get; set; }
    }
    public class SupervisorHouseholdsMonitoringView
    {
        public int EnumerationAreaId { get; set; }
        public int EnumeratorId { get; set; }
        public string EnumeratorName { get; set; }
        public string AppVersion { get; set; }
        public string AppBuild { get; set; }
        public int TotalApprovedHouseholds { get; set; }
        public int TotalHouseholdsPendingReviews { get; set; }
        public int TotalRejectedHouseholds { get; set; }
        public int TotalDeclinedHouseholds { get; set; }
        public int TotalSubmittedHouseholds { get; set; }
        public DateTime SyncedOn { get; set; }
        public int SubmittedToday { get; set; }
        public int SupervisedToday { get; set; }
        public int SurveyedToday { get; set; }
        public int SurveyedYesterday { get; set; }
        public int PartnerId { get; set; }

    }
    public class EnumeratorHouseholdsMonitoringView
    {
        public string UserName { get; set; }
        public int? EnumeratorId { get; set; }
        public string FullName { get; set; }
        public string AppVersion { get; set; }
        public int SubmittedToday { get; set; }
        public int SupervisedToday { get; set; }
        public int SurveyedToday { get; set; }
        public int SurveyedYesterday { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public int MissingRecords { get; set; }
        public int TotalSyncedRecords { get; set; }
        public int? PartnerId { get; set; }
        public int? EnumerationAreaId { get; set; }
    }
}
