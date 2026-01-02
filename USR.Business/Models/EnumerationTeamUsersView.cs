using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumerationTeamUsersView
    {
        public int Id { get; set; }

        [DisplayName("User Group")]
        public string RoleId { get; set; }
        [Display(Name = "Access Type")]
        public int? AccessTypeId { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }

        [DisplayName("Mobile Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }

        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }

        [DisplayName("Last Name")]
        public string LastName { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [Display(Name = "Partner Name ")]
        public int? PartnerId { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; }

        [Display(Name = "Created By")]
        public string CreatedById { get; set; }

        [Display(Name = "Role Name")]
        public string RoleName { get; set; }

        [Display(Name = "Partner Name")]
        public string PartnerName { get; set; }


        [Display(Name = "Expiry Date")]
        public DateTime? ExpiryDate { get; set; }


        [Display(Name = "Last Activity Date")]
        public DateTime? LastActivityDate { get; set; }


        [Display(Name = "Is Active")]
        public bool? IsActive { get; set; }
    }
}
