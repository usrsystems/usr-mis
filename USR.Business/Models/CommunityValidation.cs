namespace USR.Business.Models
{

    public class CommunityValidation : CreateApprovalFields
    {
        public int Id { get; set; }

        [DisplayName("No. of Registration Points")]
        public int RegistrationPoints { get; set; }

        [DisplayName("No. of Households")]
        public int Households { get; set; }

        [DisplayName("No. of Households Rejected")]
        public int Rejected { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }
        public Region Region { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }
        public State State { get; set; }
        [DisplayName("Notes")]
        public string Notes { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
       
    }

    [LocalizedModel]
    public class CommunityValidationList 
    {
        public int Id { get; set; }
        public int CommunityValidationId { get; set; }
        public CommunityValidation CommunityValidation { get; set; }

        [DisplayName("Community")]
        public int CommunityId { get; set; }
       
        public Community Community { get; set; }

        [DisplayName("No. of Households")]
        public int Households { get; set; }

        [DisplayName("No. of Households Rejected")]
        public int Rejected { get; set; }

        [DisplayName("No. of Households Approved")]
        public int Approved => Households - Rejected;

        [DisplayName("Status")]
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Date Approved")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }

        [DisplayName("Approved By")]

        public ApplicationUser ApprovedBy { get; set; }

        [DisplayName("Approval Remarks")]
        public string ApprovalRemarks { get; set; }
        

        [DisplayName("Signed Validation List")]
        public string SignedValidationList { get; set; }

    }
    public class CommunityValidationListDetail 
    {
        public int Id { get; set; }

        public int HouseholdId { get;  set; }
        public Household Household { get;  set; }

        public int CommunityValidationListId { get;  set; }
        public CommunityValidationList CommunityValidationList { get;  set; }

        [DisplayName("Status")]
        public int StatusId { get;  set; }
        public SystemCodeDetail Status { get;  set; }

        public int? ReasonId { get;  set; }
        public SystemCodeDetail Reason { get;  set; }


        [DisplayName("Date Actioned")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ActionedOn { get; set; }

        [DisplayName("Actioned By")]
        public string ActionedById { get; set; }

        public ApplicationUser ActionedBy { get; set; }

        public string Remarks { get; set; }

    }
}