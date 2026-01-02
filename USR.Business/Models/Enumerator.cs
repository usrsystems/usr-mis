using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    [LocalizedModel]
    public class Enumerator : ModifyFields
    {
        public int Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName("Third Name")]
        public string LastName { get; set; }
        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("National ID No.")]
        public string IdNumber { get; set; }

        [DisplayName("Username")] public string Username { get; set; }
        [Display(Name = "Mobile Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsSupervisor { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public int AccessFailedCount { get; set; } = 0;
        [DisplayName("Is Active")]
        public bool IsActive { get; set; }

        [DisplayName("Deactivated By")]
        public string DeactivatedById { get; set; }
        public DateTime? DeactivatedOn { get; set; }
        public DateTime? PasswordChangedOn { get; set; }
        public bool LockoutEnabled { get; set; }
        public DateTime? LockoutEndDateUtc { get; set; }
        public string SecurityStamp { get; set; }

        [Display(Name = "Date Of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        [DisplayName("Approved?")] public bool IsApproved { get; set; }

        [DisplayName("Approved On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")] public string ApprovedById { get; set; }
        [Ignore]
        [DisplayName("Approved By")] public ApplicationUser ApprovedBy { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }

        [Ignore]
        public Enumerator Supervisor { get; set; }

        [NotMapped]
        public string EnumeratorQRCode { get; set; }

        [DisplayName("Role Name")]
        public string RoleId { get; set; }
        [Ignore]
        public ApplicationRole Role { get; set; }

        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }

        public RegistrationCentre RegistrationCentre { get; set; }


        [Display(Name = "Access Type")]
        public int? AccessTypeId { get; set; }
        public SystemCodeDetail AccessType { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [DisplayName("Expiry Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "User Type")]
        public int? UserTypeId { get; set; }
        public SystemCodeDetail UserType { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        public Partner Partner { get; set; }
        public bool? Blacklisted { get; set; }
        public string BlackListReasons { get; set; }

        public ICollection<EnumeratorDevice> EnumeratorDevices { get; set; }

        public ICollection<EnumerationTeamMember> TeamMembership { get; set; }

    }

    public class EnumeratorFingerPrint
    {
        public int Id { get; set; }

        [ForeignKey(nameof(Enumerator))]
        public int EnumeratorId { get; set; }

        [Display(Name = "BMP Data")]
        public string Bmp { get; set; }

        [Display(Name = "ISO Data")]
        public string Iso { get; set; }

        [Display(Name = "WSQ Data")]
        public string Wsq { get; set; }

        [Display(Name = "Finger Type")]
        public int FingerTypeId { get; set; }

        [Display(Name = "Finger Type")]
        public SystemCodeDetail FingerType { get; set; }
    }

    public class SelfRegisteredEnumerator
    {
        public int Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string MiddleName { get; set; }
        [DisplayName("Third Name")]
        public string LastName { get; set; }

        [DisplayName("Fourth Name")]
        public string OtherName { get; set; }
        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherName}";

        [DisplayName("National ID No.")]
        public string IdNumber { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [Display(Name = "Mobile Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }
        [Ignore]
        [DisplayName("Approved By")]
        public ApplicationUser ApprovedBy { get; set; }



        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }

        public RegistrationCentre RegistrationCentre { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Date of birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedOn { get; set; }



        [Display(Name = "User Type")]
        public int UserTypeId { get; set; }
        public SystemCodeDetail UserType { get; set; }
        [DisplayName("Partner")]
        public int PartnerId { get; set; }
        public Partner Partner { get; set; }

        [DisplayName("Attach Supporting Document")]
        public string Document { get; set; }
        [DisplayName("Status")]
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Approval Notes")]
        public string ApprovalNotes { get; set; }


        [Display(Name = "Sex")]
        public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }
        public List<SelfRegisteredEnumeratorQualificationDocument> QualificationDocuments { get; set; }
    }

    public class SelfRegisteredEnumeratorQualificationDocument
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public int DocumentTypeId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public Enumerator Enumerator { get; set; }
        public SystemCodeDetail DocumentType { get; set; }
    }


    public class SelfRegisteredPartner
    {
        public int Id { get; set; }

        [DisplayName("Partner Name"), Required]
        public string PartnerName { get; set; }

        [DisplayName("Partner Type"), Required]
        public int PartnerTypeId { get; set; }

        public SystemCodeDetail PartnerType { get; set; }


        [DisplayName("Registration Reason")]
        public int? RegistrationReasonId { get; set; }
        public SystemCodeDetail RegistrationReason { get; set; }

        [DisplayName("Postal Address"), Required]
        public string Address { get; set; }

        [DisplayName("District"), Required]
        public int DistrictId { get; set; }

        public District District { get; set; }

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
        public string FocalPersonName { get; set; }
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
        public SystemCodeDetail Status { get; set; }

        [DisplayName("Status Changed By")]
        public string StatusChangedById { get; set; }

        [DisplayName("Status Changed By")]
        public ApplicationUser StatusChangedBy { get; set; }

        public DateTime? DateStatusChanged { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }

        [DisplayName("Document Type")]
        public int? DocumentTypeId { get; set; }
        public SystemCodeDetail DocumentType { get; set; }

        public string DataProtectionPolicy { get; set; }

        public string AuthorizedDataRequestForm { get; set; }

        public string RegistrationCertificateForm { get; set; }

        public string MOUForm { get; set; }

        public string DataPrivacyDocument { get; set; }

        [DisplayName("Upload Supporting Document")]
        public string Document { get; set; }

        public string ApprovalNotes { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }
        [Ignore]
        [DisplayName("Approved By")]
        public ApplicationUser ApprovedBy { get; set; }
    }

    public class UnassignedDCTUsersView
    {
        public string FullName { get; set; }
        public string UserId { get; set; }
        public int? EnumeratorId { get; set; }
        public string RoleName { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public int PartnerId { get; set; }
    }
}