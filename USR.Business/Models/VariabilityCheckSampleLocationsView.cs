using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class VariabilityCheckSampleLocationsView
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Percentage { get; set; }
        public decimal? LocationVariance { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public int DistrictId { get; set; }
        public int? VariabilityId { get; set; }
        public string District { get; set; }
        public string PartnerName { get; set; }
        public string VariabilityStatus { get; set; }

    }
}
