using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.TrackingNumbers
{
    public class RegistrationTrackingViewModel : ModifyFields
    {
        public int Id { get; set; }
        [Display(Name = "State Name")]
        public int? StateId { get; set; }
        public State State { get; set; }

        [Display(Name = "Region Name")]
        public int? RegionId { get; set; }
        public Region Region { get; set; }

        [Display(Name = "District Name")]
        public int? DistrictId { get; set; }
        public District District { get; set; }

        [Display(Name = "Enumerator Name")]
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }

        [Display(Name = "Status")]
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [Display(Name = "Printed On")]
        public DateTime? PrintedOn { get; set; }

        [Display(Name = "Printed By")]
        public string PrintedById { get; set; }
        public ApplicationUser PrintedBy { get; set; }
        public RegistrationTrackingHeader TrackingHeader { get; set; }

        public IPagedList<RegistrationTrackingHeader> RegistrationTrackingHeaders { get; set; }

        [Display(Name = "Tracking No")]
        public string TrackingNo { get; set; }

        [Display(Name = "Scan QR Code")]
        public string TrackingNoQRCode { get; set; }


        [Display(Name = "Generated On")]
        public DateTime GeneratedOn { get; set; }

        public RegistrationTrackingDetail TrackingDetail { get; set; }

        public IPagedList<RegistrationTrackingDetail> TrackingDetails { get; set; }

        public List<RegistrationTrackingDetail> TrackingNumbers { get; set; }

        public IPagedList<PrintedHouseholdNumbersBatchLog> PrintedHouseholdNumbersBatchLogs { get; set; }

        public RegistrationTrackingDetail TrackingNumber { get; set; }
        public int? PageSize { get; set; } = 20;
        public int? Page { get; set; } = 1;

        [Display(Name = "No of Tracking Numbers")]
        public int NoOfTrackingNumbers { get; set; }

        [Display(Name = "Tracking Header")]
        public int TrackingGroupId { get; set; }

        [Display(Name = "Batch Number")]
        public int BatchNumber { get; set; }

        [Display(Name = "Batch Name")]
        public string BatchName { get; set; }

        [Display(Name = "No of Household Numbers")]
        public int PrintedCount { get; set; }

        [Display(Name = "Printed On")]
        public DateTime PrintedTime { get; set; }

        [Display(Name = "Total Batches")]
        public int TotalBatches { get; set; }

        [Display(Name = "Printed File Name")]
        public string PdfFileName { get; set; }
    }

    public class TrackingNumbersModel 
    {
        public List<RegistrationTrackingDetail> TrackingNumbers { get; set; }

    }

     public class RegistrationTrackingDetailViewModel
    {
        public int Id { get; set; }
        public int TrackingHeaderId { get; set; }
        public RegistrationTrackingHeader TrackingHeader { get; set; }

        [Display(Name = "Tracking No")]
        public string TrackingNo { get; set; }
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public DateTime GeneratedOn { get; set; }

        [Display(Name = "Scan QR Code")]
        public string TrackingNoQRCode { get; set; }

        public List<RegistrationTrackingDetail> TrackingNumbers { get; set; }

    }
    public class RegistrationErrorLogsViewModel
    {
        public int Id { get; set; }
        public RegistrationErrorLog RegistrationErrorLog { get; set; }

        [Display(Name = "Error Log")]
        public string Error { get; set; }


        [Display(Name = "Error Description")]
        public string ErrorDescription { get; set; }

        [Display(Name = "Enumerator")]
        public int EnumeratorId { get; set; }

        [Display(Name = "Role Name")]
        public int RoleId { get; set; }
        public Enumerator Enumerator { get; set; }

        [Display(Name = "Error Date")]
        public DateTime ErrorLogDate { get; set; }

        [Display(Name = "Respondent Name")]
        public string RespondentName { get; set; }
        public IPagedList<RegistrationErrorLog> RegistrationErrorLogs { get; set; }
        public int? PageSize { get; set; } = 20;
        public int? Page { get; set; } = 1;

    }
}
