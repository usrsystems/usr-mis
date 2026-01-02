using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Reports
{
    public class RegistrationEstimatesViewModel:PagerReportField
    {
        [DisplayName("Registration Period")]
        public string RegistrationPeriod { get; set; }

        [DisplayName("Registration Point")]
        public string RegistrationPoint { get; set; }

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

        [DisplayName("Third Party Verified")]
        public int ThirdPartyVerified { get; set; }

        [DisplayName("State")] 
        public int? StateId { get; set; }
        [DisplayName("Region")] 
        public int? RegionId { get; set; }
        [DisplayName("District")] 
        public int? DistrictId { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }

        [DisplayName("Registration Plan")] 
        public int? RegistrationPlanId { get; set; }

        [DisplayName("Registration Point")] 
        public int? RegistrationCentreId { get; set; }

        [DisplayName("Coverage Percentage")]
        public int? RegistrationPercentage { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }
        
        public IPagedList<RegistrationEstimatesView> RegistrationEstimates { get; set; }

        public List<RegistrationEstimatesView> RegistrationEstimatesList { get; set; }
    }


    public class ThirdPartyRegistrationEstimatesViewModel : PagerReportField
    {
        [DisplayName("Registration Period")]
        public string RegistrationPeriod { get; set; }

        [DisplayName("Registration Point")]
        public string RegistrationPoint { get; set; }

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

        [DisplayName("Third Party Verified")]
        public int ThirdPartyVerified { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("Registration Plan")]
        public int? RegistrationPlanId { get; set; }
        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }

        [DisplayName("Total Samples ")]
        public int? TotalSampleHouseholds { get; set; }


        [DisplayName("Pending Registrations")]
        public int? PendingRegistrations { get; set; }

        public IPagedList<ThirdPartyRegistrationEstimatesView> RegistrationEstimates { get; set; }
        public List<ThirdPartyRegistrationEstimatesView> RegistrationEstimatesList { get; set; }


    }
}
