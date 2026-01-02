using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class RegistrationErrorLog
    {
        public int Id { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public DateTime ErrorLogDate { get; set; }
        public string RespondentName { get; set; }
        public string HouseholdHead { get; set; }
        
    }

    public class ThirdPartyRegistrationErrorLog
    {
        public int Id { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public DateTime ErrorLogDate { get; set; }
        public string RespondentName { get; set; }
        public string HouseholdHead { get; set; }

    }
}
