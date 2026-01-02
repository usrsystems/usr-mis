using System.ComponentModel;
using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Account
{
    using System.ComponentModel.DataAnnotations;

    public class ResetPasswordViewModel
    {
        public string Code { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        public string Id { get; set; }
    }
    [LocalizedModel]
    public class ResetPinViewModel
    {
     
        [StringLength(4, ErrorMessage = "PIN must be at 4 characters long", MinimumLength = 4)]
        [DataType(DataType.Password)]
        [DisplayName("PIN")]
        public string Pin { get; set; }

        public string Code { get; set; }
        [StringLength(4, ErrorMessage = "PIN must be at 4 characters long", MinimumLength = 4)]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm PIN")]
        [Compare("Pin", ErrorMessage = "The PIN and confirmation PIN do not match.")]
        public string ConfirmPin { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public int Id { get; set; }
    }

}