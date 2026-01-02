using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.ThirdParty
{
    public class ThirdPartyMobileAppViewModel
    {

        public class AssignedThirdPartyEnumeratorHouseholds
        {
            public int Id { get; set; }
            public int ThirdPartySampleDetailId { get; set; }
            public int HeaderId { get; set; }
            public int HouseholdId { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string OtherNames { get; set; }
            [DisplayName("Applicant Name")]
            public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
            [DisplayName("Srn")]
            public string Srn { get; set; }
            public string GpsLatitude { get; set; }
            public string GpsLongitude { get; set; }
            public string GpsAltitude { get; set; }
            public string Address { get; set; }
            public string CommunityName { get; set; }
            public string PhoneNumber { get; set; }
            public int StateId { get; set; }
            public int DistrictId { get; set; }
            public int CommunityId { get; set; }
        }
    }
}
