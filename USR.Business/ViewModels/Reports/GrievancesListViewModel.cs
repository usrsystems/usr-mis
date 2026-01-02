using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Reports
{
    [LocalizedModel]
    public class GrievanceSummaryViewModel
    {
        [DisplayName("Received")] public int? Received { get; set; }

        [DisplayName("Approved")] public int? Approved { get; set; }

        [DisplayName("Rejected")] public int? Rejected { get; set; }

        [DisplayName("Pending")] public int? Pending { get; set; }

        [DisplayName("Open")] public int? Open { get; set; }

        [DisplayName("Followed Up")] public int? FollowedUp { get; set; }

        [DisplayName("Escalated")] public int? Escalated { get; set; }

        [DisplayName("Resolved")] public int? Resolved { get; set; }

        [DisplayName("Closed")] public int? Closed { get; set; }

        [DisplayName("No. of Records")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Count { get; set; }

        public string District { get; set; }
        public string Region { get; set; }
        public string State { get; set; }
        public string Total { get; set; }
    }

    public class HomeViewModel
    {
        [DisplayName("Registered")]
        public int? Registered { get; set; }
        public int? Updates { get; set; }
        public int? Complaints { get; set; }
    }
    [LocalizedModel]
    public class GrievancesListViewModel : PagerReportField
    {
        public int Id { get; set; }

        public string ReportType { get; set; }
        [DisplayName("Admissibility")] public int? AdmissibilityId { get; set; }
        [DisplayName("Grievance Category")] public int? GrievanceCategoryId { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Claimant Sex")] public int? SexId { get; set; }
        [DisplayName("Chart Type")] public int? ChartTypeId { get; set; }

        [DisplayName("Date Complained")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? DateReceived { get; set; }

        [DisplayName("Grievance Status")] public int? GrievanceStatusId { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        public Grievance Grievance { get; set; }
        public IPagedList<Grievance> Grievances { get; set; }

        public GrievanceSummaryViewModel Summary { get; set; }
        public List<GrievanceSummaryViewModel> SummaryData { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);

    }
}