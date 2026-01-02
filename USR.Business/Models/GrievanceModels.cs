using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    [LocalizedModel]
    public class Grievance : ModifyFields
    {
        public int Id { get; set; }
        [DisplayName("Grievance #")]
        public string GrievanceNumber { get; set; }
        public int? ChannelId { get; set; }
        public SystemCode Channel { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date Received")] public DateTime DateReceived { get; set; }

        [DisplayName("Receiver Name")] public string ReceiverName { get; set; }
        [DisplayName("Receiver Email Address")] public string ReceiverAddress { get; set; }
        [DisplayName("Receiver Telephone")] public string ReceiverTelephone { get; set; }

        [DisplayName("State")]
        [NotMapped]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        [NotMapped]
        public int? RegionId { get; set; }
        public int? VillageId { get; set; }
        public Community Village { get; set; }
        [DisplayName("Grievance Description")] public string GrievanceDescription { get; set; }
        [DisplayName("Admissibility")] public int? AdmissibilityId { get; set; }
        public SystemCodeDetail Admissibility { get; set; }
        [DisplayName("Grievance Category")] public int? GrievanceCategoryId { get; set; }
        public GrievanceCategory GrievanceCategory { get; set; }
        public DateTime? DateResolved { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public string ResolvedById { get; set; }

        public ApplicationUser ResolvedBy { get; set; }
        [DataType(DataType.MultilineText)] public string ResolutionDetails { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? FeedbackDate { get; set; }

        [DataType(DataType.MultilineText)] public string FeedbackDetails { get; set; }
        public int? FeedbackOutcomeId { get; set; }
        public SystemCodeDetail FeedbackOutcome { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? DateClosed { get; set; }

        public string ClosedById { get; set; }
        public ApplicationUser ClosedBy { get; set; }
        [DataType(DataType.MultilineText)] public string ClosureDetails { get; set; }
        [DisplayName("Rejection Reason")]
        public int? RejectionReasonId { get; set; }
        public SystemCodeDetail RejectionReason { get; set; }
        [DisplayName("Specify the reason")]
        public string OtherRejectionReason { get; set; }

        [DisplayName("Status")] public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Notes")] public string ApprovalNotes { get; set; }

        [DisplayName("Document")] public string DocumentName { get; set; }

        [DisplayName("Receiver  Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayName("Receiver National ID")] public string NationalId { get; set; }
        [DisplayName("Claimant National ID")] public string ClaimantNationalId { get; set; }

        [DisplayName("District")] public int DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("If It's an Appeal?")] public bool IsAppeal { get; set; }
        [DisplayName("Grievance #")] public int? GrievanceId { get; set; }

        [DisplayName("Household #")] public int? HouseholdId { get; set; }

        public Household Household { get; set; }

        [DisplayName("Document Type")] public int? DocumentTypeId { get; set; }
        public SystemCodeDetail DocumentType { get; set; }

        [DisplayName("Claimant Full Name")] public string ClaimantFullName { get; set; }
        [DisplayName("Claimant Email Address")]
        [EmailAddress]
        public string ClaimantAddress { get; set; }
        [DisplayName("Claimant Telephone")] public string ClaimantTelephone { get; set; }
        [DisplayName("Claimant Sex")] public int? ClaimantGenderId { get; set; }
        public SystemCodeDetail ClaimantGender { get; set; }
        [DisplayName("Claimant Type")] public int? ClaimantTypeId { get; set; }
        public SystemCodeDetail ClaimantType { get; set; }
        [DisplayName("Is Anonymous")] public int? IsAnonymousId { get; set; }
        public SystemCodeDetail IsAnonymous { get; set; }
        [DisplayName("Is Registered User")] public int? IsUsrRegisteredId { get; set; }
        public SystemCodeDetail IsUsrRegistered { get; set; }
        [DisplayName("Household Member")] public int? HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }

        [DisplayName("Actioned By")] public string ApprovedById { get; set; }
        public ApplicationUser ApprovedBy { get; set; }
        [DisplayName("Approved On")] public DateTime? ApprovedOn { get; set; }

        [DisplayName("Recommended Action")]
        public int? GrievanceTaskId { get; set; }

        public SystemCodeDetail GrievanceTask { get; set; }
        [DisplayName("Allocation Notes")] public string AllocationNotes { get; set; }
        [DisplayName("Allocated To")] public string AllocatedToId { get; set; }
        public ApplicationUser AllocatedTo { get; set; }

        [DisplayName("Grievance Status")] public int? GrievanceStatusId { get; set; }
        public SystemCodeDetail GrievanceStatus { get; set; }

        public List<GrievanceAction> GrievanceActions { get; set; }

        [DisplayName("Claimant Contact Method")]
        public int? GrievanceCommunicationModeId { get; set; }
        public SystemCodeDetail GrievanceCommunicationMode { get; set; }

        [DisplayName("Date of incident leading to complaint")]
        public DateTime? DateIncidentOccurred { get; set; }

        [DisplayName("Reason for complaint")]
        public int? ReasonId { get; set; }
        public SystemCodeDetail Reason { get; set; }

        [DisplayName("Any other Comments")]
        public string Comments { get; set; }




    }
    public class GrievanceDetail
    {
        public int Id { get; set; }
        public int GrievanceId { get; set; }
        public Grievance Grievance { get; set; }
        public string ClaimantFullName { get; set; }
        public string ClaimantAddress { get; set; }
        public string ClaimantTelephone { get; set; }
        public int ClaimantGenderId { get; set; }
        public SystemCodeDetail ClaimantGender { get; set; }
        public int ClaimantTypeId { get; set; }
        public SystemCodeDetail ClaimantType { get; set; }
        public int IsAnonymousId { get; set; }
        public SystemCodeDetail IsAnonymous { get; set; }
        public int IsUsrRegisteredId { get; set; }
        public SystemCodeDetail IsUsrRegistered { get; set; }
        public int? HouseholdId { get; set; }
        public Household Household { get; set; }
        public int? HouseholdMemberId { get; set; }
        public HouseholdMember HouseholdMember { get; set; }

    }
    public class GrievanceAction : CreateFields
    {
        public int Id { get; set; }
        public int GrievanceId { get; set; }
        //public Grievance Grievance { get; set; }
        public int ActionTypeId { get; set; }
        public SystemCodeDetail ActionType { get; set; }
        public string ResponsibleName { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpectedResolutionDate { get; set; }
        public string Comments { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? DateClaimantInformed { get; set; }

        public int? DocumentTypeId { get; set; }
        public SystemCodeDetail DocumentType { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string AllocatedToId { get; set; }
        public ApplicationUser AllocatedTo { get; set; }
        public int? GrievanceTaskId { get; set; }

        public int? FeedbackOutcomeId { get; set; }


        public DateTime? FeedbackDate { get; set; }
        public SystemCodeDetail GrievanceTask { get; set; }

    }
    public class GrievanceDocument : CreateFields
    {
        public int Id { get; set; }
        public int GrievanceId { get; set; }
        public Grievance Grievance { get; set; }
        public int GrievanceActionId { get; set; }
        public GrievanceAction GrievanceAction { get; set; }
        public int DocumentTypeId { get; set; }
        public SystemCodeDetail DocumentType { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
    [LocalizedModel]
    public class GrievanceCategoryTask : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Grievance Category")]
        public int CategoryId { get; set; }
        public GrievanceCategory Category { get; set; }
 
        public int OrderNo { get; set; }
        [DisplayName("Recommended Action")]
        public string Name { get; set; }
    }

    [LocalizedModel]
    public class GrievanceCategory : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Category Code")]
        public string Code { get; set; }

        [DisplayName("Category Name")]
        public string Name { get; set; }

        [DisplayName("Resolution SLA (Days)")]
        public int SLA { get; set; }

        [DisplayName("Urgency Level")]
        public int? UrgencyId { get; set; }
        public SystemCodeDetail Urgency { get; set; }
    }
}