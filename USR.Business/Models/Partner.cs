using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    public class Partner : ModifyFields
    {
        public int Id { get; set; }

        [NotMapped]
        public string ProtectedId { get; set; }

        [DisplayName("Partner Name"), Required]
        [RegularExpression("^[0-9a-zA-Z ]+$", ErrorMessage = "Invalid Name. Use alphabetical letters only")]
        public string PartnerName { get; set; }

        [DisplayName("Partner Type"), Required]
        public int PartnerTypeId { get; set; }


        [DisplayName("Registration Reason")]
        public int? RegistrationReasonId { get; set; }

        [DisplayName("Postal Address"), Required]
        public string Address { get; set; }

        [NotMapped, Required]
        [DisplayName("State")]
        public int StateId { get; set; }

        [NotMapped, Required]
        [DisplayName("Region")]
        public int RegionId { get; set; }

        [DisplayName("District"), Required]
        public int DistrictId { get; set; }

        [Display(Name = "Phone Number"), Required]
        [StringLength(12, ErrorMessage = "The Phone Number must be at 12 characters long", MinimumLength = 12)]
        public string Telephone { get; set; }

        [Display(Name = "Mobile Number")]
        [StringLength(12, ErrorMessage = "The Mobile Number must be at 12 characters long", MinimumLength = 12)]
        public string Cellphone { get; set; }

        [EmailAddress]
        [DisplayName("Official Email"), Required]
        public string Email { get; set; }

        [DisplayName("Focal Person Name"), Required]
        public string ContactPersonName { get; set; }
        [DisplayName("Focal Person First Name"), Required]
        public string FocalPersonFirstName { get; set; }
        [DisplayName("Focal Person Second Name"), Required]
        public string FocalPersonSecondName { get; set; }
        [DisplayName("Focal Person Third Name"), Required]
        public string FocalPersonThirdName { get; set; }
        [DisplayName("Focal Person Fourth Name"), Required]
        public string FocalPersonFourthName { get; set; }

        [DisplayName("Focal Person Designation"), Required]
        public string FocalPersonDesignation { get; set; }

        [DisplayName("Focal Person Telephone")]
        [StringLength(12, ErrorMessage = "Focal Person Telephone must be at 12 characters long", MinimumLength = 12)]
        public string FocalPersonTelephone { get; set; }


        [DisplayName("Focal Person Email"), Required]
        public string FocalPersonEmail { get; set; }

        [DisplayName("Registration Remarks"), Required]
        public string Remarks { get; set; }

        [DisplayName("Approval Status")]
        public int StatusId { get; set; }

        [DisplayName("Status Changed By")]
        public string StatusChangedById { get; set; }

        public DateTime? DateStatusChanged { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }

        [Display(Name = "Is Active?")]
        public bool IsActive { get; set; }

        [NotMapped]
        [DisplayName("Document Type")]
        public int? DocumentTypeId { get; set; }

        [NotMapped]
        [DisplayName("Document Type")]
        public int? DocumentTypeOne { get; set; }

        [NotMapped]
        [DisplayName("Document Type")]
        public int? DocumentTypeTwo { get; set; }

        [NotMapped]
        [DisplayName("Upload Supporting Document")]
        public string Document { get; set; }

        [JsonIgnore]
        public List<PartnerDocument> PartnerDocuments { get; set; }

        public SystemCodeDetail Status { get; set; }
        public SystemCodeDetail PartnerType { get; set; }
        public SystemCodeDetail RegistrationReason { get; set; }
        public District District { get; set; }

    }

    public class PartnerDocument : CreateFields
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public int DocumentTypeId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public Partner Partner { get; set; }
        public SystemCodeDetail DocumentType { get; set; }
    }

    public class PartnerUser
    {
        [Key]
        public int Id { get; set; }
        [NotMapped]
        public string ProtectedId { get; set; }

        [Display(Name = "Partner")]
        public int PartnerId { get; set; }
        public string UserId { get; set; }
        [JsonIgnore]
        public ApplicationUser User { get; set; }


        [Display(Name = "Is partner account Admin?")]
        public bool IsAdmin { get; set; }

        [Display(Name = "Is partner account Active?")]
        public bool IsActive { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Second Name")]
        public string SecondName { get; set; }

        [Display(Name = "Third Name"), Required]
        public string ThirdName { get; set; }
        [Display(Name = "Fourth Name"), Required]
        public string FourthName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }


        [Required]
        [StringLength(12, ErrorMessage = "Phone number must be 12 Characters"), MaxLength(12), MinLength(12)]
        public string Telephone { get; set; }

        public Partner Partner { get; set; }
        public string Role { get; set; }
        public int? DistrictId { get; set; }
        public District District { get; set; }
    }

    public class DataSharingMatrix : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Partner Type")]
        public int PartnerTypeId { get; set; }

        public SystemCodeDetail PartnerType { get; set; }

        [DisplayName("Data Request Type")]
        public int DataRequestTypeId { get; set; }

        public SystemCodeDetail DataRequestType { get; set; }
        [DisplayName("Data Request Format")]
        public ICollection<DataSharingMatrixDetail> Details { get; set; }

    }
    public class DataSharingMatrixDetail
    {
        public int Id { get; set; }

        public int DataSharingMatrixId { get; set; }

        public DataSharingMatrix DataSharingMatrix { get; set; }

        [DisplayName("Data Request Format")]
        public int DataRequestFormatId { get; set; }

        public SystemCodeDetail DataRequestFormat { get; set; }

    }

    public class PartnerDataTypeView
    {
        public int Id { get; set; }
        public int PartnerTypeId { get; set; }

        public string Description { get; set; }
    }
    public class DataSharingFormatView
    {
        public int Id { get; set; }

        public int DataSharingMatrixId { get; set; }

        public int PartnerTypeId { get; set; }

        public string Description { get; set; }

        public string DataRequestType { get; set; }
    }

    public class DataRequest : CreateFields
    {
        public int Id { get; set; }

        [DisplayName("Data Format Code")]
        public string DataRequestCode { get; set; }

        [DisplayName("Partner Name")]
        public int PartnerId { get; set; }

        [DisplayName("Data Format")]
        public int DataFormatId { get; set; }

        public string Remarks { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        [DisplayName("Status Changed By")]
        public string StatusChangedById { get; set; }

        public DateTime? DateStatusChanged { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }

        public bool Processed { get; set; }

        public DateTime? DateProcessed { get; set; }

        public string FileName { get; set; }

        public string FilePassword { get; set; }

        public Partner Partner { get; set; }

        [DisplayName("Data Format")]
        public SystemCodeDetail DataFormat { get; set; }

        public SystemCodeDetail Status { get; set; }

        [DisplayName("Data Type")]
        public int DataTypeId { get; set; }

        public SystemCodeDetail DataType { get; set; }


        [DisplayName("Target Households")]
        public int? TargetHouseholds { get; set; }


        [DisplayName("Availlable Households")]
        public int HouseholdsQueryResults { get; set; }

        [DisplayName("Data Urgency")]
        public int? DataUrgencyId { get; set; }
        public SystemCodeDetail DataUrgency { get; set; }

        [DisplayName("Welfare Score")]
        public double? WelfareScore { get; set; }

        [DisplayName("Welfare Score 2")]
        public double? WelfareScore2 { get; set; }

        public int? WelfareScoreExpressionId { get; set; }

        public int? ExludePreviousHouseholdsId { get; set; }
        public SystemCodeDetail ExludePreviousHouseholds { get; set; }

        public SystemCodeDetail WelfareScoreExpression { get; set; }

        [JsonIgnore]
        public List<DataRequestDetail> DataRequestDetails { get; set; }


        [DisplayName("CRF Form Format Type")]
        public int? CRFFormatTypeId { get; set; }
        public SystemCodeDetail CRFFormatType { get; set; }
    }

    public class DataRequestDetail
    {
        public int Id { get; set; }
        public int DataRequestId { get; set; }
        public string DataField { get; set; }
        public string DataOperator { get; set; }
        public string DataValueOne { get; set; }
        public string DataValueTwo { get; set; }
        [JsonIgnore]
        public DataRequest DataRequest { get; set; }
    }
    public class DataRequestField
    {
        public int Id { get; set; }
        public int DataRequestId { get; set; }
        public string FieldName { get; set; }
        public DataRequest DataRequest { get; set; }
        public bool IsAllowed { get; set; }
    }

    public class HouseholdsDataRequest : CreateFields
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public int DataRequestId { get; set; }
        public DataRequest DataRequest { get; set; }

    }
}