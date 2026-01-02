using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class DeclinedRegistrationsView
    {
        public string EnumerationArea { get; set; }
        public int EnumerationAreaId { get; set; }
        public int StatusId { get; set; }
        public int? RegisteredHouseholds { get; set; }
        public int? DeclinedHouseholds { get; set; }
        public int EstimatedPopulation { get; set; }
        public int? RegisteredPopulation { get; set; }
        public double? AverageHouseholdSize { get; set; }
        public double? DeclinedRate { get; set; }
        public double? HouseholdCoverageRate { get; set; }
    }

    public class ThirdPartyDeclinedRegistrationsView
    {
        public string EnumerationArea { get; set; }
        public int EnumerationAreaId { get; set; }
        public int ThirdPartySampleHeaderId { get; set; }
        public int StatusId { get; set; }
        public int RegisteredHouseholds { get; set; }
        public int? DeclinedHouseholds { get; set; }
        public int EstimatedPopulation { get; set; }
        public int? RegisteredPopulation { get; set; }
        public double? AverageHouseholdSize { get; set; }
        public double? DeclinedRate { get; set; }
        public double? HouseholdCoverageRate { get; set; }
    }

}
