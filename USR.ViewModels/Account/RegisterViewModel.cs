namespace USR.ViewModels.Account
{
    [LocalizedModel]
    public class RegisterViewModel : CreateFields
    {
        [Display(Name = "User Group"), Required]
        public string RoleCode { get; set; }

        [Display(Name = "Service Provider/Partner Name")]
        public int? PartnerId { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password (Leave blank for the password to be auto generated.)")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "First Name"), Required]
        public string FirstName { get; set; }

        [Display(Name = "Second Name")]
        public string MiddleName { get; set; }

        [Display(Name = "Third Name"), Required]
        public string LastName { get; set; }

        [Display(Name = "Fourth Name"), Required]
        public string FourthName { get; set; }

        [Display(Name = "Date Of Birth"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        [Display(Name = "Phone Number"), Required]
        [StringLength(12, ErrorMessage = "The {0} must be at 12 characters long", MinimumLength = 12)]
        [RegularExpression("^+[0-9]*$", ErrorMessage = "Please enter a valid phone number with a country code")]
        public string PhoneNumber { get; set; }

        [Display(Name = "National ID Number"), MaxLength(12)]
        public string NationalIdNo { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }

        [Display(Name = "Registration Point")]
        public int? RegistrationPointId { get; set; }

        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        [DisplayName("Expiry Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpiryDate { get; set; }

    }
}