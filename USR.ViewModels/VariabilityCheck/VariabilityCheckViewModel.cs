using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.VariabilityCheck
{
    public class VariabilityCheckViewModel : PagerFields
    {

        public int Id { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Samples Percentage")]
        public decimal Percentage { get; set; }

        [Display(Name = "State")]
        public string State { get; set; }


        [Display(Name = "Enumeration Area")]
        public int? EnumerationAreaId { get; set; }

        [Display(Name = "Region")]
        public string Region { get; set; }

        [Display(Name = "District")]
        public int? DistrictId { get; set; }
        public string District { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [Display(Name = "Partner")]
        public string PartnerName { get; set; }

        [Display(Name = "Status")]
        public string VariabilityStatus { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Variance")]
        public decimal Variance { get; set; }

        [Display(Name = "Variance Threshold")]
        public decimal VarianceThreshhold { get; set; }

        [Display(Name = "Approval Status")]
        public int ApprovalStatusId { get; set; }

        [Display(Name = "Approval Comments")]
        public string Comments { get; set; }

        [Display(Name = "Action Status")]
        public int ActionStatusId { get; set; }

        [Display(Name = "Action Comments")]
        public string ActionComments { get; set; }

        [Display(Name = "Main Applicant")]
        public string ApplicantName { get; set; }


        [Display(Name = "Household Variance")]
        public decimal HouseholdVariance { get; set; }

        [Display(Name = "Third Party Applicant")]
        public string ThirdPartyApplicantName { get; set; }

        [Display(Name = "Main Score")]
        public decimal MainScore { get; set; }

        [Display(Name = "Third Party Score")]
        public decimal ThirdPartyScore { get; set; }


        [Display(Name = "Variable Code")]
        public string VariableCode { get; set; }

        [Display(Name = "Variable Name")]
        public string VariableDescription { get; set; }
        public int HouseholdId { get; set; }

        [Display(Name = "Is Matching")]
        public string IsMatching { get; set; }

        [Display(Name = "Total Households")]
        public int TotalHouseholds { get; set; }

        [Display(Name = "Households With Mismatches")]
        public int HouseholdsWithMismatches { get; set; }

        [Display(Name = "Households Without Mismatches")]
        public int HouseholdsWithoutMismatches { get; set; }

        [Display(Name = "Mismatch Percentage")]
        public decimal MismatchPercentage { get; set; }

        [Display(Name = "Variable")]
        public int? VariableId { get; set; }

        public VariabilityCheckSampleLocationsView VariabilityLocation { get; set; }

        public IPagedList<VariabilityCheckSampleLocationsView> VariabilityLocations { get; set; }

        public VariabilityCheckHeader VariabilityCheckHeader { get; set; }

        public VariabilityVariable VariabilityVariable { get; set; }

        public ThirdPartySampleDetail ThirdPartySampleDetail { get; set; }

        public ThirdPartySampleHeader ThirdPartySampleHeaders { get; set; }
        

        public IPagedList<VariabilityVariable> VariabilityVariables { get; set; }

        public VariabilityChecksLocationsView VariabilityCheck { get; set; }

        public IPagedList<VariabilityChecksLocationsView> VariabilityChecks { get; set; }

        public HouseholdsVariabilityChecksView HouseholdVariabilityCheck { get; set; }

        public IPagedList<HouseholdsVariabilityChecksView> HouseholdVariabilityChecks { get; set; }

        public ICollection<HouseholdsVariabilitySummaryView> HouseholdVariabilityCheckSummary { get; set; }
        public EnumerationAreaVariabilitySummaryView EnumerationAreaVariabilitySummaryView { get; set; }

        public HouseholdsVariabilityCheckDetailsView HouseholdsVariabilityCheckDetail { get; set; }

        public IPagedList<HouseholdsVariabilityCheckDetailsView> HouseholdsVariabilityCheckDetails { get; set; }


        public VariabilityVariablesResultsSummaryView VariabilityVariablesSummaryResult { get; set; }

        public IPagedList<VariabilityVariablesResultsSummaryView> VariabilityVariablesSummaryResults { get; set; }


        public VariabilityCheckDistrictSummary VariabilityCheckDistrictSummaryResult { get; set; }

        public IPagedList<VariabilityCheckDistrictSummary> VariabilityCheckDistrictSummaryResults { get; set; }

        public int SampleHeaderId { get; set; }

        public ThirdPartySampleHeader SampleHeader { get; set; }

        [Display(Name = "DC Frim Value")]
        public string DCFirmValue { get; set; }

        [Display(Name = "QA Frim Value")]
        public string QAFirmValue { get; set; }
    }
}
