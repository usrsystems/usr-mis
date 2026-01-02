using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumeratorStatisticView
    {
        public int EnumeratorId { get; set; }
        public int PartnerId { get; set; }
        public string FullName { get; set; }  
        public string Username { get; set; }  
        public string NationalIdNo { get; set; }  
        public string PhoneNumber { get; set; } 
        public string Email { get; set; }
        public int RegistrationPlanId { get; set; }
        public int? SupervisorId { get; set; }
        public int StateId { get; set; }
        public int RegionId { get; set; }
        public int DistrictId { get; set; }
        public int CommunityId { get; set; }
        public string CommunityName { get; set; }
        public int? MinimumDailyForms { get; set; }
        public int? MaximumDailyForms { get; set; }

        public int? RegisteredHouseholds { get; set; } 
    }

    public class ThirdPartyEnumeratorStatisticView
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string NationalIdNo { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public int RegisteredHouseholds { get; set; }
        public string PartnerName { get; set; }
    }
}
