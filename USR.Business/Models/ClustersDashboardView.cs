using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class ClustersDashboardView
    {
        public int TotalHouseholds { get; set; }

        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int ClusterId { get; set; }
        public string ClusterName { get; set; }
        public int? RegistrationPlanId { get; set; }

    }

    public class ThirdPartyClustersDashboardView
    {
        public string ClusterName { get; set; }
        public int ClusterId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int? PartnerId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

}
