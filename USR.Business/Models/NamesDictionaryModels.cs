using Newtonsoft.Json;

namespace USR.Business.Models
{
    public class MasterName : CreateFields
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required]
        public string Name { get; set; }

        [DisplayName("Gender")]
        public int? GenderId { get; set; }

        [DisplayName("Gender")]
        public SystemCodeDetail Gender { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; }

        [DisplayName("Parent Name")]
        public int? ParentId { get; set; }

        [DisplayName("Parent")]
        public MasterName Parent { get; set; }

        [DisplayName("Language")]
        public int? LanguageId { get; set; }

        [DisplayName("Language")]
        public SystemCodeDetail Language { get; set; }
    }

    public class ProposedMasterName
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Created on")]
        public DateTime? CreatedOn { get; set; }

        [DisplayName("Created By")]
        public int CreatedById { get; set; }
        public Enumerator CreatedBy { get; set; }

        [DisplayName("Date Approved")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }

        [DisplayName("Approved By")]
        [JsonIgnore]
        public ApplicationUser ApprovedBy { get; set; }

    }

    public class MasterNameImport : ApprovalFields
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        [DisplayName("Status")]
        public SystemCodeDetail Status { get; set; }

        [DisplayName("File Name")]
        public string FileName { get; set; }

        [DisplayName("File Path")]
        public string FilePath { get; set; }

        [DisplayName("Notes")]
        public string Notes { get; set; }

        [DisplayName("Imported Records")]
        public int? Records { get; set; }
    }



}
