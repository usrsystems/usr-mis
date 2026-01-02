using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class RegistrationTrackingHeader : ModifyFields
    {
        public int Id { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public DateTime? PrintedOn { get; set; }
        public string PrintedById { get; set; }
        public ApplicationUser PrintedBy { get; set; }
        public ICollection<RegistrationTrackingDetail> TrackingDetails { get; set; }
    }
    public class RegistrationTrackingDetail
    {
        public int Id { get; set; }
        public int TrackingHeaderId { get; set; }
        public RegistrationTrackingHeader TrackingHeader { get; set; }
        public string TrackingNo { get; set; }
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public DateTime GeneratedOn { get; set; }
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }

        [NotMapped]
        public string District { get; set; }

        [NotMapped]
        public string Region { get; set; }
        [NotMapped]
        public string State { get; set; }

        [NotMapped]
        public string TrackingNoQRCode { get; set; }
    }
    public class PrintedHouseholdNumbersBatchLog
    {
        public int Id { get; set; }
        public int TrackingGroupId { get; set; }
        public RegistrationTrackingHeader TrackingGroup { get; set; }
        public int BatchNumber { get; set; }
        public string BatchName { get;set; }
        public int PrintedCount { get; set; }
        public DateTime PrintedTime { get; set; }
        public int TotalBatches { get; set; }
        public string PdfFileName { get; set; }
    }
    public class PrintedHouseholdTrackingNumbersLog
    {
        public int Id { get; set; }
        public int BatchNumberId { get; set; }
        public PrintedHouseholdNumbersBatchLog BatchNumber { get; set; }
        public int TrackingNumberId { get; set; }
        public RegistrationTrackingDetail TrackingNumber { get; set; }
        public DateTime PrintedTime { get; set; }
    }

    public class PrintedHouseholdTrackingNumbersViewModel
    {
        public int Id { get; set; }
        public int TrackingGroupId { get; set; }
        public int BatchNumber { get; set; }
        public string BatchName { get; set; }
        public int PrintedCount { get; set; }
        public DateTime PrintedTime { get; set; }
        public int TotalBatches { get; set; }
        public string PdfFileName { get; set; }
        public List<RegistrationTrackingDetail> TrackingNumbers { get; set; }

    }
    public class TrackingNumbersView
    {
        public int Id { get; set; }
        public string District { get; set; }
        public string Region { get; set; }
        public string State { get; set; }
        public string TrackingNo { get; set; }
    }
    public class AdditionalTrackingNumbersView
    {
        public int Id { get; set; }
        public string District { get; set; }
        public string Region { get; set; }
        public string State { get; set; }
        public string TrackingNo { get; set; }
    }
    
    public class EnumeratorTrackingDetail
    {
        public int Id { get; set; }
        public int DetailId { get; set; }
        public RegistrationTrackingDetail TrackingHeader { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public DateTime? PrintedOn { get; set; }
        public string PrintedById { get; set; }
        public ApplicationUser PrintedBy { get; set; }
    }


}
