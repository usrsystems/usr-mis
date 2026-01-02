using Newtonsoft.Json;

namespace USR.Business.Models
{
    public class CreateFields
    {
        [DisplayName("Date Created"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedById { get; set; }

        [DisplayName("Created By")]

        [JsonIgnore]
        public ApplicationUser CreatedBy { get; set; }
    }

    public class ModifyFields : CreateFields
    {
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Modified On")] public DateTime? ModifiedOn { get; set; }
        [DisplayName("Modified By")] public string ModifiedById { get; set; }

        [JsonIgnore, DisplayName("Modified By")]
        public ApplicationUser ModifiedBy { get; set; }
    }

    public class ApprovalFields : ModifyFields
    {
        [DisplayName("Date Approved")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }

        [DisplayName("Approved By")]
        [JsonIgnore]
        public ApplicationUser ApprovedBy { get; set; }
    }

    public class AssignmentFields : ModifyFields
    {
        [DisplayName("Date Assigned")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? AssignedOn { get; set; }

        [DisplayName("Assigned By")]
        public string AssignedById { get; set; }

        [DisplayName("Assigned By")]
        [JsonIgnore]
        public ApplicationUser AssignedBy { get; set; }
    }

    public class CreateApprovalFields : CreateFields
    {
        [DisplayName("Date Approved")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }

        [DisplayName("Approved By")]
        [JsonIgnore]
        public ApplicationUser ApprovedBy { get; set; }
    }

    public class CloseFields : ModifyFields
    {
        [DisplayName("Date Closed")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ClosedOn { get; set; }

        [DisplayName("Closed By")]
        public string ClosedById { get; set; }

        public ApplicationUser ClosedBy { get; set; }
    }


}