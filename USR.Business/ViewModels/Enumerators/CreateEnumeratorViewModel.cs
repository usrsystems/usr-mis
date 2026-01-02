using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Enumerators
{
    [LocalizedModel]
    public class CreateEnumeratorViewModel
    {

        public int EnumeratorId { get; set; }
        [Display(Name = "User Group"),Required]
        public string RoleId { get; set; }



        [Display(Name = "Access Type")]
        public int AccessTypeId { get; set; }
        public SystemCodeDetail AccessType { get; set; }


        [Display(Name = "First Name"), Required]
        public string FirstName { get; set; }
        [Display(Name = "Second Name")]
        public string MiddleName { get; set; }
        [Display(Name = "Third Name")]
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        [Display(Name = "ID Number")]
        public string IdNumber { get; set; }

        [Display(Name = "Mobile Number"), Required, StringLength(12), MaxLength(12),MinLength(12)]
        public string PhoneNumber { get; set; }
        public string Username { get; set; }

        [Display(Name = "Email"), Required]
        public string Email { get; set; }

        public string PIN { get; set; }

        [DisplayName("Approve?")]
        public bool IsApproved { get; set; }

        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Point"), Required] public int? RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        [DisplayName("Expiry Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ExpiryDate { get; set; }
    }
}