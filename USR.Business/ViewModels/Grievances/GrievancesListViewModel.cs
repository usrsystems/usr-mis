using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using USR.ViewModels;
using USR.Business.Views;
using X.PagedList;

namespace USR.ViewModels.Grievances
{
    [LocalizedModel]
    public class GrievancesListViewModel : PagerFields
    {
        public int Id { get; set; }
        [DisplayName("SRN")] public string Srn { get; set; }
        public string ReportType { get; set; }
        [DisplayName("Grievance #")] public string GrievanceNumber { get; set; }
        [DisplayName("Names of Receiver")] public string ReceiverName { get; set; }
        [DisplayName("Email of Receiver")] public string ReceiverAddress { get; set; }
        [DisplayName("Telephone of the Receiver")] public string ReceiverTelephone { get; set; }
        [DisplayName("Village")] public int? VillageId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Grievance Description")] public string GrievanceDescription { get; set; }
        [DisplayName("Admissibility")] public int? AdmissibilityId { get; set; }
        [DisplayName("Grievance Category")] public int? GrievanceCategoryId { get; set; }
        [DisplayName("Claimant Contact Method")]
        public int? GrievanceCommunicationModeId { get; set; }
        //[DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Sex")] public int? SexId { get; set; }
        [DisplayName("National ID")] public string NationalId { get; set; }

        [DisplayName("Date Complained")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? DateReceived { get; set; }

        [DisplayName("Grievance Status")] public int? GrievanceStatusId { get; set; }

        [DisplayName("Names of Complainant")] public string ComplainantName { get; set; }
        [DisplayName("Address of Complainant")] public string ComplainantAddress { get; set; }
        [DisplayName("Telephone of Complainant")] public string ComplainantTelephone { get; set; }

        [DisplayName("General or Household")] public int? isHousehold { get; set; }


        public Grievance Grievance { get; set; }
        public IPagedList<Grievance> Grievances { get; set; }
    }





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

}
