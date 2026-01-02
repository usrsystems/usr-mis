using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Views
{
    public class EnumeratorHouseholdSizeSummary
    {
        public int Id { get; set; }
        [DisplayName("Enumerator Name")]
        public string EnumeratorName { get; set; }

        [DisplayName("Partner Id")]
        public int PartnerId { get; set; }

        [DisplayName("Partner Name")]
        public string PartnerName { get; set; }

        [DisplayName("Total Households")]
        public int TotalHouseholds { get; set; }

        [DisplayName("Total Household Members")]
        public int TotalHouseholdMembers { get; set; }

        [DisplayName("Average Household Size")]
        public int AverageHouseholdSize { get; set; }
    }
    public class EnumeratorHouseholdSizeDetail
    {
        public int Id { get; set; }

        [DisplayName("Enumerator")]
        public string EnumeratorName { get; set; }

        [DisplayName("Srn")]
        public string Srn { get; set; }

        [DisplayName("Partner Id")]
        public int PartnerId { get; set; }

        [DisplayName("Community")]
        public int CommunityId { get; set; }

        [DisplayName("Community")]
        public string Community { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("Region")]
        public string Region { get; set; }

        [DisplayName("District")]
        public string District { get; set; }

        [DisplayName("Identity Number")]
        public string IdentityNumber { get; set; }

        [DisplayName("Applicant Name")]
        public string ApplicantName { get; set; }

        [DisplayName("Household Size")]
        public int HouseholdSize { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public DateTime SurveyDate { get; set; }
    }
}
