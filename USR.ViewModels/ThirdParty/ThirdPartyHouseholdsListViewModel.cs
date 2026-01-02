using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using USR.ViewModels.Reports;
using X.PagedList;

namespace USR.ViewModels.ThirdParty
{
    public class ThirdPartyHouseholdsListViewModel : PagerReportField
    {
        public int Id { get; set; }
        public string Action { get; set; }
        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Applicant Name")] public string Name { get; set; }
        [DisplayName("Phone Number")] public string PhoneNumber { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Plan")] public int? RegistrationPlanId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName("Chart Type")] public int? ChartTypeId { get; set; }


        [DisplayName("Model")] public int? ModelTypeId { get; set; }
        [DisplayName("Order")] public int? OrderId { get; set; }
        public string OrderBy { get; set; }


        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }

        public Household Household { get; set; }

        public RegistrationSummaryViewModel Summary { get; set; }

        public List<RegistrationSummaryViewModel> SummaryData { get; set; }

        public List<ThirdPartyHousehold> HouseholdsList { get; set; }

        public IPagedList<ThirdPartyHousehold> Households { get; set; }

        public IPagedList<UsrHousehold> UsrHouseholds { get; set; }

        [DisplayName("Welfare Score")]
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double WelfareScore { get; set; }
        public IPagedList<HouseholdUpdate> HouseholdUpdates { get; set; }
        [DisplayName("Data Type")]
        public int DataTypeId { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);

        public string ValidateSearch { get; set; }

        [DisplayName("Household Type")]
        public int TypeId { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }


        [DisplayName("Has Pregnant Women")]
        public int? PregnantId { get; set; }

        [DisplayName("Has Lactating Women")]
        public int? LactatingId { get; set; }


        [DisplayName("Has Both Pregant and Lactating Women")]
        public int? PrengantLactatingId { get; set; }

        [DisplayName("Percentile")]
        public float? Percentile { get; set; }

        [DisplayName("End Age in Years")]
        public int? EndAgeInYears { get; set; }

        [DisplayName("End Age in Months")]
        public int? EndAgeInMonths { get; set; }

        [DisplayName("Age in Years")]
        public int? AgeInYears { get; set; }

        [DisplayName("Current Age in Years")]
        public int? CurrentAgeYears { get; set; }

        [DisplayName("Age in Months")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Current Age in Months")]
        public int? CurrentAgeMonths { get; set; }

        [DisplayName("Gender")]
        public int? GenderId { get; set; }


        [DisplayName("Age in Years Expression")]
        public string AgeInyearsExpressionId { get; set; }


        [DisplayName("Current Age in Years Expression")]
        public string CurrentAgeInyearsExpressionId { get; set; }

        [DisplayName("Age in Years Expression")]
        public string AgeInMonthssExpressionId { get; set; }


        [DisplayName("Current Age in Years Expression")]
        public string CurrentAgeInMonthsExpressionId { get; set; }

        public string ReportCategory { get; set; }
    }
}
