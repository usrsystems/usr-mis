using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class VariabilityChecksLocationsView
    {
        public int Id { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        public int DistrictId { get; set; }


        public int SampleHeaderId { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }

        [DisplayName("District Variance")]
        public decimal? LocationVariance { get; set; }
    }
}
