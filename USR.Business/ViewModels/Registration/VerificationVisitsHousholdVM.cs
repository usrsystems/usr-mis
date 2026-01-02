
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    public class VerificationVisitsHousholdVM
    {
        public int HouseholdId { get; set; }
        public string Srn { get; set; }
        public string IdentityNumber { get; set; }
        public string Address { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string ApplicantFullName => $"{FirstName} {LastName} {OtherNames}";
        public int IsApplicantHeadId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
