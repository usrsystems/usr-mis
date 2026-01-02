using MessagePack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.ViewModels
{

    public class DataExchangeResponse
    {
        public  Registration Household { get; set; }
        public DeclinedRegistration DeclinedHousehold { get; set; }
        public List<Registration> RejectedHouseholds { get; set; } 
        public string EnumeratorUserName { get; set; }
        public string HouseholdUniqueId { get; set; }
        public string ApplicantFullName { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }
    }
}
