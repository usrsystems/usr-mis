using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;

namespace USR.Business.Models
{
    [LocalizedModel]
    public class ApplicationUser : IdentityUser
    {


        //   [RegularExpression("^[a-zA-Z]*$", ErrorMessage = "Only Alphabets")]
        [Display(Name = "First Name"), Required, StringLength(50)]
        public string FirstName { get; set; }

        // [RegularExpression("^[a-zA-Z]*$", ErrorMessage = "Only Alphabets")]
        [Display(Name = "Second Name"), StringLength(50)]
        public string MiddleName { get; set; }

        // [RegularExpression("^[-_.A-Za-z]*$", ErrorMessage = "Invalid!")]
        [Display(Name = "Third Name"), Required, StringLength(50)]
        public string LastName { get; set; }

        [Display(Name = "Fourth Name"), Required, StringLength(50)]
        public string FourthName { get; set; }


        [Display(Name = "Date Of Birth")]
        public DateTime DateOfBirth { get; set; }


        [Display(Name = "Last Activity Date")]
        public DateTime? LastActivityDate { get; set; }

        [Display(Name = "Avatar"), StringLength(70)]
        public string Avatar { get; set; }

        [Display(Name = "Created By")]
        public string CreatedById { get; set; }
        [Ignore]
        public ApplicationUser CreatedBy { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; }

        [Display(Name = "Deactivate Date")]
        public DateTime? DeactivateDate { get; set; }

        public DateTime? LastPasswordChangedDate { get; set; }

        [RegularExpression("^[-_.A-Za-z0-9 ,]*$", ErrorMessage = "Invalid!")]
        [Display(Name = "Department"), StringLength(100)]
        public string Department { get; set; }

        [Display(Name = "Avatar")]
        public string DisplayAvatar => string.IsNullOrEmpty(Avatar) ? "avatar.png" : Avatar;

        [Display(Name = "Name")]
        public string DisplayName => $"{FirstName} {LastName}";

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email Address"), Required, StringLength(100), MaxLength(100)]
        public override string Email { get; set; }

        [Display(Name = "Is Email Address Confirmed")]
        public override bool EmailConfirmed { get; set; }

        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";

        [Display(Name = "Is Active?")]
        public bool IsActive { get; set; }

        [Display(Name = "Last Activity Date")]
        public DateTime? ActivityDate { get; set; }

        [DisplayName("Approved?")]
        public bool IsApproved { get; set; }

        [DisplayName("Approved On")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ApprovedOn { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedById { get; set; }
        [Ignore]
        public ApplicationUser ApprovedBy { get; set; }

        [Display(Name = "Locked Status")]
        public bool IsLocked { get; set; }

        [Display(Name = "Login Date")]
        public DateTime? LoginDate { get; set; }

        [Display(Name = "Modified By")]
        public string ModifiedById { get; set; }

        [Display(Name = "Modified On")]
        public DateTime? ModifiedOn { get; set; }

        [Display(Name = "Name")]
        public string Name => $"{FirstName}  {MiddleName}";

        [Display(Name = "Last Password Changed Date")]
        public DateTime? PasswordChangedOn { get; set; }

        // [Display(Name = "Access Failed Count")]
        // public override int AccessFailedCount { get; set; }
        [StringLength(256)]
        public override string PasswordHash { get; set; }

        [Display(Name = "Phone Number"), Required, StringLength(12), MaxLength(12), MinLength(12)]
        public override string PhoneNumber { get; set; }

        [Display(Name = "Is Phone Number Confirmed")]
        public override bool PhoneNumberConfirmed { get; set; }

        [StringLength(256)]
        public override string SecurityStamp { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Username"), Required, StringLength(100), MaxLength(100)]
        public override string UserName { get; set; }

        // [RegularExpression("^[-_.A-Za-z0-9]*$", ErrorMessage = "Invalid!")]
        [Display(Name = "Staff Number"), StringLength(100)]
        public string StaffNo { get; set; }

        [RegularExpression("^[0-9]*$", ErrorMessage = "Invalid!")]
        [Display(Name = "National ID No."), StringLength(12)]
        public string NationalIdNo { get; set; }

        [Display(Name = "User Group")]
        public string RoleId { get; set; }
        public ApplicationRole Role { get; set; }
        public int? AccessLevelId => Role?.AccessLevelId;
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("State")] public int? UserStateId { get; set; }
        [DisplayName("Region")] public int? UserRegionId { get; set; }
        [Ignore]
        public District District { get; set; }

        [Display(Name = "Registration Point")]
        public int? RegistrationPointId { get; set; }

        [DisplayName("Expiry Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpiryDate { get; set; }
        [JsonIgnore]
        public ICollection<PartnerUser> PartnerUsers { get; set; }
    }
    [LocalizedModel]
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole() : base()
        {
        }

        public ApplicationRole(string roleName) : base(roleName)
        {
        }

        public ApplicationRole(string roleName, string description,
            DateTime createdDate, bool isExternal, string createdById)
            : base(roleName)
        {
            base.Name = roleName;
            this.Description = description;
            this.CreatedOn = createdDate;
            this.CreatedById = createdById;
        }

        public string Code { get; set; }
        public string Description { get; set; }

        [DisplayName("Date Created")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedById { get; set; }

        [DisplayName("Access Level")]
        public int? AccessLevelId { get; set; }
        public SystemCodeDetail AccessLevel { get; set; }

        [DisplayName("Date Modified")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Modified By")]
        public string ModifiedById { get; set; }




        [DisplayName("Date Reviewed")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ReviewedOn { get; set; }

        [DisplayName("Reviewed By")]
        public string ReviewedById { get; set; }
    }
}