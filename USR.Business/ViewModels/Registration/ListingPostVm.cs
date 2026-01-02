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

    public class SupervisorDataUploadPostVm
    {
        public HouseholdViewModel Household { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }

    }
    public class SupervisorDataSharingPostVm
    {
        public HouseholdViewModel Household { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
    }
    public class ListingPostVm 
    {
        public HouseholdVm Household { get; set; }
        public HouseholdCharacteristicVM HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public HouseholdServiceVM HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }

        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public SecurityCheckVM SupervisorDetails { get; set; }

    }
    public class DataSharingPostVM 
    {
        public HouseholdViewModel Household { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }

    }

    public class DataSharingPostVM1
    {
        public HouseholdVm Household { get; set; }
        public HouseholdCharacteristicVM HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public HouseholdServiceVM HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthsAway { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }

    }
    public class UserDetailsVM
    {
        public string UserName { get; set; }
        public int? RegistrationPoint { get; set; }
    }

}

