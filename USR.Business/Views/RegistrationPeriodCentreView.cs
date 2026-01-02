using USR.Business.Models;

namespace USR.Business.Views
{
    public class RegistrationPeriodCentresView
    {
        [DisplayName("Centre Code")]
        public string Code { get; set; }

        [DisplayName("Centre Name")]
        public string Name { get; set; }
        public string Supervisor { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Community { get; set; }
        public int? PeriodId { get; set; }
        public int? CentreId { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("District")]
        public int? CommunityId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [DisplayName("Partner")]
        public int? PartnerId { get; set; }

        [DisplayName("Status")]
        public bool IsActive { get; set; }
        
    }

    public class EnumeratorStatsView
    {

        [DisplayName("Enumerator Username")]
        public string Username { get; set; }
        public string FullName { get; set; }

        [DisplayName("No. of Households registered")]
        public int Count { get; set; }

        [DisplayName("No. of households with Failed validation checks")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Failed { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }

        public TimeSpan? TimeSpan { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        public int EnumerationAreaId { get; set; }
        public int SupervisorId { get; set; }
        public string EnumerationAreaName { get; set; }
        public string RoleName { get; set; }
        public string RoleId { get; set; }

    }


    public class SupervisorStatsView
    {

        [DisplayName("Supervisor Username")]
        public string Username { get; set; }
        public string FullName { get; set; }

        [DisplayName("No. of Households registered")]
        public int Count { get; set; }

        [DisplayName("No. of households with Failed validation checks")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Failed { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? CreatedOn { get; set; }
        public TimeSpan? TimeSpan { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        public int RegistrationCentreId { get; set; }
        public int SupervisorId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }
        public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }
        public int TotalHouseholds { get; set; }
        public float TotalMinutes { get; set; }
        public decimal AverageTimePerHousehold { get; set; }
    }

    public class StateStatsView
    {

        [DisplayName("Registered Households")]

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Registered { get; set; }
        [DisplayName("State Name")]
        public string StateName { get; set; }
        [DisplayName("State Id")]
        public int StateId { get; set; }

        [DisplayName("Estimated Population")]
        public int? EstimatedPopulation { get; set; }

        [DisplayName("Registration PlanId")]
        public int RegistrationPlanId { get; set; }

        [DisplayName("Registration Plan Name")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string RegistrationPlanName { get; set; }

        [DisplayName("Percentage")]
        [DisplayFormat(DataFormatString = "{0:##0.##}%")] // Show up to 2 decimals
        public decimal? RegisteredPercent { get; set; }

    }
    public class NationalStatsView
    {

        [DisplayName("Registered Households")]

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Registered { get; set; }
        [DisplayName("State Name")]
        public string StateName { get; set; }
        [DisplayName("State Id")]
        public int StateId { get; set; }

        [DisplayName("Estimated Population")]
        public int? EstimatedPopulation { get; set; }

        [DisplayName("Registration PlanId")]
        public int RegistrationPlanId { get; set; }

        [DisplayName("Registration Plan Name")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public string RegistrationPlanName { get; set; }

        [DisplayName("Percentage")]
        [DisplayFormat(DataFormatString = "{0:##0.##}%")] // Show up to 2 decimals
        public decimal? RegisteredPercent { get; set; }
    }

}