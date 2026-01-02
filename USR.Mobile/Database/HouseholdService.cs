using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
   public class HouseholdService
    {

        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }

        public int PrimarySchoolNearbyId { get; set; }

        [Ignore]
        public SystemCodeDetail PrimarySchoolNearby { get; set; }

        public int? PrimarySchoolWalkingTimeId { get; set; }

        [Ignore]
        public SystemCodeDetail PrimarySchoolWalkingTime { get; set; }

        public int? ClinicFrequencyId { get; set; }

        [Ignore]
        public SystemCodeDetail ClinicFrequency { get; set; }


        public int? HealthFacilityTravelTimeId { get; set; }

        [Ignore]
        public SystemCodeDetail HealthFacilityTravelTime { get; set; }

        public decimal? HealthFacilityDistance { get; set; }

        public int? QuranicSchoolNearById { get; set; }

        [Ignore]
        public SystemCodeDetail QuranicSchoolNearBy { get; set; }

        public bool CompleteRegistration { get; set; }

        public bool HouseholdServiceProvided { get; set; }
    }

   
}
