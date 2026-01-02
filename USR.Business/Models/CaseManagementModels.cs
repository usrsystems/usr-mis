using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class Change : ApprovalFields
    {
        public int Id { get; set; }

        [Display(Name = "Application Number.")]
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        [Display(Name = "Type of Update")]
        public int ChangeTypeId { get; set; }
        public SystemCodeDetail ChangeType { get; set; }
        [Display(Name = "Reported By ")]
        public int? ReportedByTypeId { get; set; }
        public SystemCodeDetail ReportedByType { get; set; }

        [Display(Name = "Reporter's Name")]
        public string ReportedByName { get; set; }

        [Display(Name = "Reporter's national ID Number")]
        public string ReportedByIdNo { get; set; }

        [Display(Name = "Reporter's Phone Number")]
        public string ReportedByPhone { get; set; }

        [Display(Name = "Reporter's Sex")]
        public int? ReportedBySexId { get; set; }
        public SystemCodeDetail ReportedBySex { get; set; }
        [Display(Name = "Received By")]
        public string ReceivedBy { get; set; }

        [Display(Name = "Received On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime ReceivedOn { get; set; }
        public string Designation { get; set; }
        [Display(Name = "Rejected By")]
        public string RejectedById { get; set; }

        [Display(Name = "Rejected On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? RejectedOn { get; set; }


        [Display(Name = "Reported By ")]
        //[Display(Name = "Member")]
        public int? HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }

        [Display(Name = "Deceased Member")]
        public int? DeceasedMemberId { get; set; }
        public HouseholdMember DeceasedMember { get; set; }

        [Display(Name = "Member to Update")]
        public int? UpdatedMemberId { get; set; }
        public HouseholdMember UpdatedMember { get; set; }

        [DisplayName("Unique ID Number")]
        public string IdentityNumber { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }

        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }


        [DisplayName("Reporter's District")]
        public int? ReporterDistrictId { get; set; }
        public District ReporterDistrict { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }

        [DisplayName("Reason for Withdrawing Consent")]
        public string Reason { get; set; }

        [Display(Name = "Phone Number")]
        public string PhoneNumber{ get; set; }

        [Display(Name = "Status")]
        public int StatusId { get; set; }

        [DisplayName("Community")]
        public int? UpdatedCommunityId { get; set; }
        public Community UpdatedCommunity { get; set; }

        public SystemCodeDetail Status { get; set; }
        public ICollection<ChangeNote> ChangeNotes { get; set; }
        public ICollection<ChangeDocument> ChangeDocuments { get; set; }

    }
    public class ChangeNote
    {
        [Display(Name = "Change Note ID")]
        public int Id { get; set; }

        [Display(Name = "Change")]
        public int ChangeId { get; set; }

        [Display(Name = "Created By")]
        public string CreatedById { get; set; }

        [Display(Name = "Created On")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime? CreatedOn { get; set; }

        [Display(Name = "Message")]
        public string Note { get; set; }

        [ForeignKey("CreatedById")]
        public ApplicationUser CreatedBy { get; set; }
    }

    public class ChangeDocument : CreateFields
    {
        [Display(Name = "Change Document")]
        public int Id { get; set; }
        [Display(Name = "Change")]
        public int ChangeId { get; set; }

        [Display(Name = "File Name")]
        public string FileName { get; set; }
        [Display(Name = "File Path")]
        public string FilePath { get; set; }
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }
        public SystemCodeDetail Category { get; set; }
    }

    public class ChangeHistory : CreateFields
    {
        public int Id { get; set; }
        public int ChangeId { get; set; }
        public string PhoneNumber { get; set; }
        public int? CommunityId { get; set; }

        [DisplayName("Unique ID Number")]
        public string IdentityNumber { get; set; }

        [DisplayName("Other Identity Type")]
        public string OtherIdentityType { get; set; }

        [DisplayName("Unique ID Type")]
        public int? IdentityTypeId { get; set; }
        public SystemCodeDetail IdentityType { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        public Community Community { get; set; }
        public Change Change { get; set; }

    }
}