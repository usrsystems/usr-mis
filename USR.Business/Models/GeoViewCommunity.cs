using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class GeoViewCommunity
    {
        public int StateId { get; set; }
        public string StateCode { get; set; }
        public int RegionId { get; set; }
        public string RegionCode { get; set; }
        public int DistrictId { get; set; }
        public string DistrictCode { get; set; }
        public int? CommunityId { get; set; }
        public string Community { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
    }
}
