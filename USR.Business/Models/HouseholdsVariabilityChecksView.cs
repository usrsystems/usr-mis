using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class HouseholdsVariabilityChecksView
    {
        public int Id { get; set; }

        [DisplayName("Sample")]
        public int SampleHeaderId { get; set; }

        public int VarianceId { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }

        [DisplayName("Main Applicant Name")]
        public string ApplicantName { get; set; }

        [DisplayName("Household Variance %age")]
        public decimal? HouseholdVariance { get; set; }


        [DisplayName("Third Party Applicant Name")]
        public string ThirdPartyApplicantName { get; set; }

        [DisplayName("Main Household Welfare Score")]
        public decimal? MainScore { get; set; }

        [DisplayName("Third Party Household  Welfare Score")]
        public decimal? ThirdPartyScore { get; set; }

        public int HouseholdId { get; set; }
        public int DistrictId { get; set; }
    }

    public class HouseholdsVariabilityCheckDetailsView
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
        public int VarianceId { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }

        [DisplayName("Main Applicant Name")]
        public string ApplicantName { get; set; }

        [DisplayName("Household Variance")]
        public decimal HouseholdVariance { get; set; }

        [DisplayName("Third Party Applicant Name")]
        public string ThirdPartyApplicantName { get; set; }

        [DisplayName("Main Score")]
        public double? MainScore { get; set; }

        [DisplayName("Third Party Score")]
        public double? ThirdPartyScore { get; set; }

        [DisplayName("Variable Code")]
        public string VariableCode { get; set; }

        [DisplayName("Variable Description")]
        public string VariableDescription { get; set; }
        public int HouseholdId { get;set; }

        [DisplayName("Is Matching")]
        public string IsMatching { get; set; }

        [DisplayName("DC Firm Value")]
        public string DCFirmValue { get; set; }


        [DisplayName("QA Firm Value")]
        public string QAFirmValue { get; set; }
        public int HeaderId { get; set; }
    }

    public class VariabilityVariablesResultsSummaryView
    {
        public int Id { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("Variable Code")]
        public string VariableCode { get; set; }

        [DisplayName("Variable Description")]
        public string VariableDescription { get; set; }

        [DisplayName("Total Households")]
        public int TotalHouseholds { get; set; }

        [DisplayName("Households With Mismatches")]
        public int HouseholdsWithMismatches { get; set; }

        [DisplayName("Households Without Mismatches")]
        public int HouseholdsWithoutMismatches { get; set; }

        [DisplayName("Mismatch Percentage")]
        public decimal MismatchPercentage { get; set; }
    }

    public class VariabilityCheckDistrictSummary
    {

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }


        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }

        [DisplayName("Sample")]
        public int HeaderId { get; set; }

        [DisplayName("Total Households")]
        public int TotalHouseholds { get; set; }

        [DisplayName("Households With Mismatches")]
        public int HouseholdsWithMismatches { get; set; }

        [DisplayName("Households Without Mismatches")]
        public int HouseholdsWithoutMismatches { get; set; }

        [DisplayName("Mismatch Percentage")]
        public decimal MismatchPercentage { get; set; }
    }
}

