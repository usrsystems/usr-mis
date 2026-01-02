using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.PerformanceTracking
{
    public class HouseholdsByState
    {

        [DisplayName("Registered Households")]
        public float Registered { get; set; }

        [DisplayName("State Name")]
        public string State { get; set; }
        public int StateId { get; set; }

        [DisplayName("Total Population")]
        public int TotalPopulation { get; set; }

        [DisplayName("Average Household Size")]
        public decimal? AverageHouseholdSize { get; set; }


    }

    public class HouseholdsByRegion
    {
        [DisplayName("Registered Households")]
        public float Registered { get; set; }

        [DisplayName("State Name")]
        public string State { get; set; }

        [DisplayName("Region Name")]
        public string Region { get; set; }

        [DisplayName("Region Name")]
        public int RegionId { get; set; }

        [DisplayName("Total Population")]
        public int TotalPopulation { get; set; }

        [DisplayName("Average Household Size")]
        public decimal? AverageHouseholdSize { get; set; }

    }
    public class HouseholdsByDistrict
    {
        [DisplayName("Registered Households")]
        public float Registered { get; set; }

        [DisplayName("State Name")]
        public string State { get; set; }

        [DisplayName("District Name")]
        public string District { get; set; }

        [DisplayName("Region Name")]
        public string Region { get; set; }

        [DisplayName("District Name")]
        public int DistrictId { get; set; }

        [DisplayName("Total Population")]
        public int TotalPopulation { get; set; }

        [DisplayName("Average Household Size")]
        public decimal? AverageHouseholdSize { get; set; }
    }

    public class HouseholdsByCommunity
    {
        public float Registered { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Region { get; set; }
        public string Community { get; set; }
        public int CommunityId { get; set; }
    }
    public class KeyValuePairReport
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ProductivityReport
    {
        public string Enumerator { get; set; }
        public string Supervisor { get; set; }
        public Dictionary<DateTime, float> SurveyDate { get; set; }
    }
    public class SummaryEnumeratorPerformanceViewModel
    {

        [DisplayName(" No of Households Registered")]
        public int TotalHouseholds { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        [DisplayName("Enumerator Name")]
        public string FullName { get; set; }
        public int Failed { get; set; }

        [DisplayName("Total Time Taken in Minutes")]
        public decimal? TotalMinutes { get; set; }

        [DisplayName("Total Activity Days")]
        public decimal? TotalActivityDays { get; set; }

        [DisplayName("Average Households Per Day")]
        public decimal? AverageHouseholdsPerDay { get; set; }

        [DisplayName("Average Minutes Per Household")]
        public decimal? AverageMinutesPerHousehold { get; set; }

        public int EnumeratorId { get; set; }
    }


    public class DetailEnumeratorPerformanceViewModel
    {

        [DisplayName(" No of Households Registered")]
        public int TotalHouseholds { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        [DisplayName("Enumerator Name")]
        public string FullName { get; set; }
        public int Failed { get; set; }

        [DisplayName("Survey Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? SurveyDate { get; set; }

        [DisplayName("Total Time Taken in Minutes")]
        public decimal? TotalMinutes { get; set; }

        [DisplayName("Average Minutes Per Household")]
        public decimal? AverageMinutesPerHousehold { get; set; }

        [DisplayName("Recommended Minutes Per Household")]
        public int? RecommendedRegPerMinute { get; set; }
        public int? EnumerationAreaId { get; set; }
        public int? EnumeratorId { get; set; }
        public string ColorCode { get; set; }
    }

    public class SummarySupervisorPerformanceViewModel
    {

        [DisplayName(" No of Households Supervised")]
        public int TotalHouseholds { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        [DisplayName("Supervisor Name")]
        public string FullName { get; set; }
        public int Failed { get; set; }

        [DisplayName("Total Activity Days")]
        public decimal? TotalActivityDays { get; set; }

        [DisplayName("Average Households Per Day")]
        public decimal? AverageHouseholdsPerDay { get; set; }

        [DisplayName("No of Enumerators")]
        public int TotalEnumeratorsSupervised { get; set; }


        public string ColorCode { get; set; }

    }

    public class DetailSupervisorPerformanceViewModel
    {

        [DisplayName("Srn")]
        public string Srn { get; set; }
        public string Community { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Region { get; set; }

        [DisplayName("Applicant Name")]
        public string ApplicantName { get; set; }

        [DisplayName("Supervisor Name")]
        public string SupervisorName { get; set; }

        [DisplayName("User Name")]
        public string Username { get; set; }

        [DisplayName("Supervision Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? SupervisedOn { get; set; }


        [DisplayName("Uploaded On")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? UploadedOn { get; set; }



        [DisplayName("Survey Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? SurveyDate { get; set; }


        [DisplayName("Supervisor Name")]
        public int SupervisorId { get; set; }
        public int TotalHouseholds { get; set; }
        public int Failed { get; set; }
        public int AverageHouseholdsPerDay { get; set; }
        public int NoofMinutesPerHousehold { get; set; }

    }
    public class EnumeratorProductivityViewModel
    {
        public string Enumerator { get; set; }
        public Dictionary<DateTime, decimal> DailyProductivity { get; set; } = new Dictionary<DateTime, decimal>();
    }



}
