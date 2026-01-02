using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class HouseholdsProfileByGeolocationView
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
    }
}
