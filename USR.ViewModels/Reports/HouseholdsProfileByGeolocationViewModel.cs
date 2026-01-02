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
    public class HouseholdsProfileByGeolocationViewModel :PagerReportField
    {
        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("Community")]
        public string Community { get; set; }

        [DisplayName("Registered Households")]
        public int RegisteredHouseholds { get; set; }

        [DisplayName("Household Members")]
        public int HouseholdMembers { get; set; }

        [DisplayName("Male")]
        public int MaleCount { get; set; }

        [DisplayName("Female")]
        public int FemaleCount { get; set; }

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

        public IPagedList<HouseholdsProfileByGeolocationView> HouseholdsProfileByGeolocations { get; set; }
    }
}
