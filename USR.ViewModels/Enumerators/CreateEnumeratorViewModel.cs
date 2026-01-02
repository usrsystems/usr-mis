using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using USR.Business.Views;
using USR.ViewModels.Registration;

namespace USR.ViewModels.Enumerators
{
    public class CreateEnumeratorViewModel
    {

        public int EnumeratorId { get; set; }
        [Display(Name = "Role Name")]
        public string RoleId { get; set; }

        [Display(Name = "Access Type")]
        public int AccessTypeId { get; set; }
        public SystemCodeDetail AccessType { get; set; }

        [Display(Name = "User Type")]
        public int UserTypeId { get; set; }
        public SystemCodeDetail UserType { get; set; }

        [Display(Name = "First Name"), Required]
        public string FirstName { get; set; }
        [Display(Name = "Second Name"), Required]
        public string MiddleName { get; set; }
        [Display(Name = "Third Name"), Required]
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        [Display(Name = "ID Number"), Required]
        public string IdNumber { get; set; }

        [Display(Name = "Mobile Number"), Required, StringLength(12)]
        public string PhoneNumber { get; set; }
        public string Username { get; set; }

        [Display(Name = "Email"), Required]
        public string Email { get; set; }

        [Display(Name = "Date Of Birth"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        public string PIN { get; set; }

        [DisplayName("Approve?")]
        public bool IsApproved { get; set; }

        [DisplayName("Supervisor (if enumerator)")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        [DisplayName("Partner Name")] public int? PartnerId { get; set; }

        [DisplayName("Community")] public int? CommunityId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        [DisplayName("Registration Plan")] public int? RegistrationPlanId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }

        [DisplayName("Expiry Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpiryDate { get; set; }
        [DisplayName("Device")]
        public int DataCollectionFirmDeviceId { get; set; }
    }

    public class SelfRegisterPartnerViewModel
    {
        [NotMapped]
        public string ProtectedId { get; set; }

        [DisplayName("Partner Organization Name"), Required]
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
        public int? StateId { get; set; }

        [NotMapped, Required]
        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District"), Required]
        public int? DistrictId { get; set; }

        [Display(Name = "Phone Number"), Required]
        [StringLength(12, ErrorMessage = "The Phone Number must be at 12 characters long", MinimumLength = 12)]
        public string Telephone { get; set; }

        [Display(Name = "Mobile Number")]
        [StringLength(12, ErrorMessage = "The Mobile Number must be at 12 characters long", MinimumLength = 12)]
        public string Cellphone { get; set; }

        [EmailAddress]
        [DisplayName("Official Email"), Required]

        public string Email { get; set; }

        [DisplayName("Focal Person Name"), NotMapped]
        public string FocalPersonName { get; set; }

        [DisplayName("Focal Person First Name")]
        [Required]
        public string FocalPersonFirstName { get; set; }

        [DisplayName("Focal Person Second Name")]
        [Required]
        public string FocalPersonSecondName { get; set; }

        [DisplayName("Focal Person Third Name")]
        [Required]
        public string FocalPersonThirdName { get; set; }

        [DisplayName("Focal Person Fourth Name")]
        [Required]
        public string FocalPersonFourthName { get; set; }

        [DisplayName("Focal Person Designation"), Required]
        public string FocalPersonDesignation { get; set; }

        [DisplayName("Focal Person Telephone")]
        [StringLength(12, ErrorMessage = "Focal Person Telephone must be at 12 characters long", MinimumLength = 12)]
        public string FocalPersonTelephone { get; set; }

        [EmailAddress]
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
    }

    public class ServiceProviderDocumentsViewModel
    {
        [DisplayName("Document Type")]
        public string DocumentTypeCode { get; set; }
        public IFormFile Document { get; set; }
        // Partner with Partner Documents
        public Partner Partner { get; set; }
    }

    public class SelfRegisterEnumeratorViewModel
    {

        [Display(Name = "User Type")]
        [Required]
        public int UserTypeId { get; set; }


        [Display(Name = "First Name"), Required]
        public string FirstName { get; set; }
        [Display(Name = "Second Name"), Required]
        public string MiddleName { get; set; }
        [Display(Name = "Third Name"), Required]
        public string LastName { get; set; }
        [Display(Name = "Other Name"), Required]
        public string OtherName { get; set; }

        [Display(Name = "ID Number")]
        public string IdNumber { get; set; } = null;

        [Display(Name = "Mobile Number"), Required, StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }


        [Display(Name = "Email"), Required]
        public string Email { get; set; }


        [DisplayName("Sex"), Required]
        public int? SexId { get; set; }

        [DisplayName("State"), NotMapped]
        public int? StateId { get; set; }
        [DisplayName("Region"), NotMapped]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        [Required, DisplayName("Date Of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        // @TODO Remove this
        [DisplayName("Attach Qualification Document"), NotMapped]
        public string Document { get; set; }

        // @TODO Remove this
        [DisplayName("Attach Qualification Document"), NotMapped]
        [DataType(DataType.Upload)]
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Only PDF files are allowed.")]
        public IFormFile? File { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherName}";

        
        //public EnumerationTeam Team { get; set; }
    }



}