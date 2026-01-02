using USR.Business.Models;
using  USR.ViewModels.MobileApp;
using  USR.ViewModels.RegApi;

namespace  USR.ViewModels.Registration
{
    public class HouseholdVerificationVisitPostVm
    {
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        public HouseholdViewModel Household { get; set; }
       
        public SecurityCheckVM SupervisorDetails { get; set; }

    }
}
