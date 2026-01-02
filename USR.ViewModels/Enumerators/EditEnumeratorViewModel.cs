using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace  USR.ViewModels.Enumerators
{
    public class EditEnumeratorViewModel
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        public string LastName { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}";

        public string IdNumber { get; set; }

        [Display(Name = "Mobile Number*"), Required]
        [MinLength(12)]
        public string PhoneNumber { get; set; }
        public string Username { get; set; }

        [Display(Name = "Email*"), Required]
        public string Email { get; set; }

        public string PasswordHash { get; set; }

        [DisplayName("Approve?")]
        public bool IsApproved { get; set; }

      
    }
}