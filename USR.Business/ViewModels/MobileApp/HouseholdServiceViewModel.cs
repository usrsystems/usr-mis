using System;
using Microsoft.EntityFrameworkCore;
using USR.Business.Models;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdServiceViewModel
	{
        public int HouseholdId { get; set; }

        public int PrimarySchoolNearbyId { get; set; }

        public int HealthFacilityTimeId { get; set; }

        public int? ClinicFrequencyId { get; set; }

        public int? QuranicSchoolNearById { get; set; }

        public int? HealthFacilityTravelTimeId { get; set; }

        public int? HealthFacilityDistance { get; set; }

    }
}

