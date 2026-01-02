using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Views
{
    public class EnumeratorMobileHouseholdsStatisticView
    {
        public int EnumeratorId { get; set; }
        public int TotalHouseholds { get; set; }
        public int RegistrationCentreId { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }

    }
    public class SupervisorMobileHouseholdsStatisticView
    {
        public int SupervisorId { get; set; }
        public int TotalHouseholds { get; set; }
        public int RegistrationCentreId { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }

    }
}
