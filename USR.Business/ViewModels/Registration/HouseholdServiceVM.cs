using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.Api.ViewModels
{
    public class HouseholdServiceVM
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public int PrimarySchoolNearbyId { get; set; } 

        public int HealthFacilityTimeId { get; set; }

        public int? ClinicFrequencyId { get; set; }

        public int? QuranicSchoolNearById { get; set; }

        public int? HealthFacilityTravelTimeId { get; set; }

        public int? HealthFacilityDistance { get; set; }

    }
}
