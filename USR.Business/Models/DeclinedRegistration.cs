using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class DeclinedRegistration
    {
        public int Id { get; set; }
        public string UniqueId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public int? CommunityId { get; set; }


        public Community Community { get; set; }


        public int? DeclineReasonId { get; set; }

        public SystemCodeDetail DeclineReason { get; set; }

        public int? EnumeratorId { get; set; }

        public Enumerator Enumerator { get; set; }

        public string SurveyDate { get; set; }

        public int? NoOfMembers { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
    }

    public class ThirdPartyDeclinedRegistration
    {
        public int Id { get; set; }
        public string UniqueId { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
        public ThirdPartySampleDetail ThirdPartySampleDetail { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int? CommunityId { get; set; }
        public Community Community { get; set; }
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string SurveyDate { get; set; }
        public int? NoOfMembers { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public int? DeclineReasonId { get; set; }
        public SystemCodeDetail DeclineReason { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
    }
    public class ThirdPartyDeclinedRegistrationViewModel
    {
        public string UniqueId { get; set; }
        public int? ThirdPartySampleDetailId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int? CommunityId { get; set; }
        public Community Community { get; set; }
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string SurveyDate { get; set; }
        public int? NoOfMembers { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public int? DeclineReasonId { get; set; }
        public SystemCodeDetail DeclineReason { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
    }
}
