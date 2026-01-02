using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using USR.Business.Views;
using X.PagedList;

namespace USR.ViewModels.Reports
{
    public class EnumeratorStatisticViewViewModel:PagerReportField
    {
        public int Id { get; set; }

        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [DisplayName("UserName")]
        public string Username { get; set; }

        [DisplayName("National Id No")]
        public string NationalIdNo { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        [DisplayName("Email Address")]
        public string Email { get; set; }

        [DisplayName("Registered Households")]
        public int RegisteredHouseholds { get; set; }

        [DisplayName("Partner Name")]
        public string PartnerName { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId{ get; set; }

        [DisplayName("Registration Plan")]
        public int? RegistrationPlanId { get; set; }

        [DisplayName("Registration Point")]
        public int? RegistrationCentreId { get; set; }

        [DisplayName("Supervisor")]
        public int? SupervisorId { get; set; }

        [DisplayName("Report Type")]
        public int? ReportGroupTypeId { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("Community")]
        public  int? CommunityId { get; set; }
        [DisplayName("Minimum Daily Forms")]
        public int? MinimumDailyForms { get; set; }
        [DisplayName("Maximum Daily Forms")]
        public int? MaximumDailyForms { get; set; }

        public EnumeratorHouseholdSizeSummary EnumeratorHouseholdSizeSummary { get; set; }
        public IPagedList<EnumeratorStatisticView> EnumeratorStatistics { get; set; }

        public List<EnumeratorStatisticView> EnumeratorStatisticsList { get; set; }

        public IPagedList<ThirdPartyEnumeratorStatisticView> ThirdPartyEnumeratorStatistics { get; set; }

        public List<EnumeratorHouseholdSizeSummary> EnumeratorHouseholdSizeSummaryList { get; set; }

        public IPagedList<EnumeratorHouseholdSizeSummary> EnumeratorHouseholdsSizeSummary { get; set; }
        public List<EnumeratorHouseholdSizeSummary> EnumeratorHouseholdsSizeSummaryList { get; set; }


        public EnumeratorHouseholdSizeDetail EnumeratorHouseholdSizeDetails { get; set; }
        public IPagedList<EnumeratorHouseholdSizeDetail> EnumeratorHouseholdsSizeDetails { get; set; }

        public List<EnumeratorHouseholdSizeDetail> EnumeratorHouseholdsSizeDetailsList { get; set; }
        
    }
}
