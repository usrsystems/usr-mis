using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Api.ViewModels;
using USR.Business.Models;
using USR.ViewModels.MobileApp;
using USR.ViewModels.RegApi;

namespace USR.ViewModels.Registration
{
    public class HouseholdVerificationVisitPostVm
    {
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        public HouseholdViewModel Household { get; set; }
       
        public SecurityCheckVM SupervisorDetails { get; set; }

    }
}
