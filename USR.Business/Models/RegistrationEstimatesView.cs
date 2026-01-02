using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class RegistrationEstimatesView
    {
        [DisplayName("Registration Period")]
        public string RegistrationPlan { get; set; }
        [DisplayName("Registration Point")]
        public string EnumerationArea { get; set; }
        [DisplayName("Partner")]
        public int? PartnerId { get; set; }

        [DisplayName("Registration Centre")]
        public int EnumerationAreaId { get; set; }

        [DisplayName("Registration Plan")]
        public int RegistrationPlanId { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("State")]
        public int StateId { get; set; }

        [DisplayName("Region")]
        public int RegionId { get; set; }


        [DisplayName("District")]
        public int DistrictId { get; set; }

        [DisplayName("Community")]
        public int CommunityId { get; set; }

        [DisplayName("Community")]
        public string Community { get; set; }

        [DisplayName("Estimates")]
        public int EstimatedHouseholds { get; set; }

        [DisplayName("Registered")]
        public int RegisteredHouseholds { get; set; }

        [DisplayName("Third Party Verified")]
        public int ThirdPartyVerified { get; set; }

        [DisplayName("Coverage Percentage")]
        public double RegistrationPercentage { get; set; }
        
    }

    public class ThirdPartyRegistrationEstimatesView
    {
        [DisplayName("Registration Plan")]
        public string RegistrationPlan { get; set; }

        [DisplayName("Enumeration Area")]
        public string EnumerationArea { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("Estimates")]
        public int EstimatedHouseholds { get; set; }

        [DisplayName("Registered")]
        public int RegisteredHouseholds { get; set; }

        [DisplayName("Pending Registrations")]
        public int PendingRegistration { get; set; }

        [DisplayName("Total Sample Households")]
        public int TotalSampleHouseholds { get; set; }
    }
}
