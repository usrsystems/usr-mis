using USR.Business.Models;

namespace  USR.ViewModels.Account
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class UpdateProfileViewModel : CreateFields
    {
        public string Id { get; set; }

        [Display(Name = "Role")]
        public string RoleName { get; set; }

        public string RoleId { get; set; }
        public ApplicationRole Role { get; set; }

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

        [Display(Name = "Surname"), Required]
        public string Surname { get; set; }

        [Display(Name = "Phone Number"), Required]
        public string PhoneNumber { get; set; }

        [Display(Name = "National ID Number"), Required]
        public string NationalIdNo { get; set; }

        public DateTime? LockoutEndDateUtc { get; set; }
        public string IsActive { get; set; }

        [Display(Name = "Reset Password?")]
        public bool ResetPassword { get; set; }
    }
}