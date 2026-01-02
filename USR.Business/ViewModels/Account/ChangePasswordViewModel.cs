using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Account
{
    using System.ComponentModel.DataAnnotations;
    public class ProfilesViewModel
    {
        public ICollection<SystemTask> SystemTasks { get; set; }
        public int[] Ids { get; set; }

        [DisplayName("User Group")]
        public string RoleId { get; set; }

        public ICollection<int> RoleProfileIds { get; set; }
    }
        [LocalizedModel]
    public class ChangePasswordViewModel
    {
        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }
        [Display(Name = "New password")]
        public string Password { get; set; }

    }
}