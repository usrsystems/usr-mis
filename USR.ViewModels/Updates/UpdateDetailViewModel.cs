using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using USR.Business.Models;
using  USR.ViewModels.Reports;
using X.PagedList;

namespace   USR.ViewModels.Updates
{
    [LocalizedModel]
    public class UpdateDetailViewModel
    {
        public int Id { get; set; }
        public Household Household { get; set; }

        public HouseholdUpdate HouseholdUpdate { get; set; }

        public HouseholdMember Member { get; set; }

    }
    public class ChangeActionViewModel
    {
        public int Id { get; set; }

        [Display(Name = "File for Upload")]
        public IFormFile FileInput { get; set; }
        [Display(Name = "Comment")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }
        [DisplayName("Document Type")]
        public int CategoryId { get; set; }
        [DisplayName("Document Type")]
        public int DocumentTypeId { get; set; }

        [DisplayName("Upload Document")]
        public string Document { get; set; }

        public Change Change { get; set; }
        public ChangeHistory ChangeHistory { get; set; }
        public Household Household { get; set; }
        [DisplayName("Recipient PhoneNumber")]
        public string RecipientPhoneNumber { get; set; }
        public string PhoneNumber { get; set; }
        [DisplayName("Community")]
        public string Community { get; set; }
        [DisplayName("New Recipient PhoneNumber")]
        public string UpdatedRecipientPhoneNumber { get; set; }
        public SystemCodeDetail ChangeType { get; set; }
    }
    [LocalizedModel]
    public class UpdatesListViewModel : PagerFields
    {
        public int Id { get; set; }
        [DisplayName("SRN")]
        public string Srn { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        public string ReportType { get; set; }

        [DisplayName("Update #")]
        public int? UpdateNumber { get; set; }

        [DisplayName("Names of Receiver")]
        public string ReceiverName { get; set; }

        [DisplayName("Email of Receiver")]
        public string ReceiverAddress { get; set; }

        [DisplayName("Telephone of Receiver")]
        public string ReceiverTelephone { get; set; }
        [DisplayName("Type of Update")]
        public int? ChangeTypeId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        [DisplayName("Districts")]
        public List<int> DistrictIds { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("Regions")]
        public List<int> RegionIds { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("States")]
        public List<int> StateIds { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }
        [DisplayName("Report Type")] public int? ReportTypeId { get; set; }
        [DisplayName("Chart Type")] public int? ChartTypeId { get; set; }

        [DisplayName("Sex")] public int? SexId { get; set; }

        [DisplayName("National ID")]
        public string NationalId { get; set; }

        public Change Change { get; set; }

        public IPagedList<Change> Changes { get; set; }

    }


    public class ChangeViewModel
    {

        [DisplayName("Name")]
        public string Name { get; set; }
        public int? UpdateId { get; set; }
        [Display(Name = "Application Number.")]
        public int? HouseholdId { get; set; }
        public Household Household { get; set; }
        [Display(Name = "Type of Update")]
        public int ChangeTypeId { get; set; }
        public SystemCodeDetail ChangeType { get; set; }
        [Display(Name = "Reporter's Type")]
        public int? ReportedByTypeId { get; set; }

        [Display(Name = "Reporter's Name")]
        public string ReportedByName { get; set; }

        [Display(Name = "Reporter's national ID Number")]
        public string ReportedByIdNo { get; set; }

        [Display(Name = "Reporter's Phone Number"), StringLength(12), MaxLength(12)]
        public string ReportedByPhone { get; set; }

        [DisplayName("Reporter District")]
        public int? ReporterDistrictId { get; set; }
        public District ReporterDistrict { get; set; }

        [Display(Name = "Reporter's Sex")]
        public int? ReportedBySexId { get; set; }
        public string CreatedById { get; set; }
        [Display(Name = "Received By")]
        public string ReceivedBy { get; set; }

        [Display(Name = "Received On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ReceivedOn { get; set; }
        public string Designation { get; set; }
        [Display(Name = "Rejected By")]
        public string RejectedById { get; set; }

        [Display(Name = "Rejected On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? RejectedOn { get; set; }

        [Display(Name = "Reported By")]
        public int? HouseholdMemberId { get; set; }

        [Display(Name = "Member to Update")]
        public int? UpdatedMemberId { get; set; }

        [Display(Name = "Deceased Member")]
        public int? DeceasedMemberId { get; set; }

        [DisplayName("Unique ID Number")]
        public string IdentityNumber { get; set; }

        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }
        

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }


        [DisplayName("Community")]
        public int? CommunityId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        

        [Display(Name = "New Phone Number"), StringLength(12), MaxLength(12)]
        public string PhoneNumber { get; set; }

        [DisplayName("Reaosn for Withdrawing Consent")]
        public string Reason { get; set; }

        [Display(Name = "Status")]
        public int? StatusId { get; set; }

        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }
        [DisplayName("Attach Supporting Document")]
        public string Document { get; set; }
        [Display(Name = "Type of Document attached")]
        public int? DocumentTypeId { get; set; }


    }



    [LocalizedModel]
    public class ChangesBeneficiaryListViewModel : PagerReportField
    {
        public int? Id { get; set; }
        [DisplayName("Batch No.")]
        public int? DataRequestId { get; set; }

        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Applicant Name")] public string Name { get; set; }

        [DisplayName("Phone Number")] public string PhoneNumber { get; set; }

        [DisplayName("Programme")]
        public int? ProgrammeId { get; set; }

        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Validation Plan")] public int? ValidationPlanId { get; set; }
        [DisplayName("Validation Point")] public int? ValidationPointId { get; set; }
        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }
        public Household Household { get; set; }

        public RegistrationSummaryViewModel Summary { get; set; }

        public List<RegistrationSummaryViewModel> SummaryData { get; set; }
        public IPagedList<Household> Households { get; set; }

    }

    public class ChangeDetailsViewModel
    {
        public string DistrictName { get; set; }
        public string RegionName { get; set; }
        public string StateName { get; set; }
        public string PhoneNumber { get; set; }
        public string RecipientPhoneNumber { get; set; }
        public Change Change { get; set; }
        public ChangeHistory ChangeHistory { get; set; }
        public ChangeNote ChangeNote { get; set; }
        public List<ChangeNote> ChangeNotes { get; set; }
        public List<ChangeDocument> ChangeDocuments { get; set; }


    }

}