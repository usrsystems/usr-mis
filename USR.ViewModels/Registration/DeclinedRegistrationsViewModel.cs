using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.ViewModels.ThirdParty;

namespace USR.ViewModels.Registration
{
    public class DeclinedRegistrationsViewModel :PagerFields
    {
        [DisplayName("Enumeration Area")]
        public string EnumerationArea { get; set; }


        [DisplayName("Enumeration Area")]
        public int EnumerationAreaId { get; set; }


        [DisplayName("Enumeration Status")]
        public int StatusId { get; set; }


        [DisplayName("Registered Households")]

        public int RegisteredHouseholds { get; set; }



        [DisplayName("Declined Households")]
        public int DeclinedHouseholds { get; set; }


        [DisplayName("Estimated Population")]
        public int EstimatedPopulation { get; set; }


        [DisplayName("Average HH Size")]
        public float AverageHouseholdSize { get; set; }

        [DisplayName("Declined Rate")]

        public float DeclinedRate { get; set; }

        [DisplayName("HH Coverage Rate")]
        public float HouseholdCoverageRate { get; set; }


        public DeclinedRegistration DeclinedRegistration { get; set; }

        public IPagedList<DeclinedRegistrationsView> DeclinedRegistrations { get; set; }
    }
    public class ThirdPartyDeclinedRegistrationsViewModel : PagerFields
    {
        [DisplayName("Enumeration Area")]
        public string EnumerationArea { get; set; }


        [DisplayName("Enumeration Area")]
        public int EnumerationAreaId { get; set; }


        [DisplayName("Enumeration Status")]
        public int StatusId { get; set; }


        [DisplayName("Registered Households")]

        public int RegisteredHouseholds { get; set; }



        [DisplayName("Declined Households")]
        public int DeclinedHouseholds { get; set; }


        [DisplayName("Estimated Population")]
        public int EstimatedPopulation { get; set; }


        [DisplayName("Average HH Size")]
        public float AverageHouseholdSize { get; set; }

        [DisplayName("Declined Rate")]

        public float DeclinedRate { get; set; }

        [DisplayName("HH Coverage Rate")]
        public float HouseholdCoverageRate { get; set; }

        public int ThirdPartySampleDetailId { get; set; }

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }

        [DisplayName("Last Name")]
        public string LastName { get; set; }

        [DisplayName("Address Name")]
        public string Address { get; set; }

        [DisplayName("Decline Date")]
        public string SurveyDate { get; set; }

        [DisplayName("Decline Reason")]
        public string DeclineReason { get; set; }

        [DisplayName("Community Name")]
        public string CommunityName { get; set; }
        public DeclinedRegistration DeclinedRegistration { get; set; }

        public IPagedList<QADeclinedRegistrationsSummary> DeclinedRegistrations { get; set; }
    }
}
