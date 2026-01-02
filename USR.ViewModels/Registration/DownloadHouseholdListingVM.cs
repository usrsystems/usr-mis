using USR.ViewModels.ApiModels;
using USR.Business.Models;
using  USR.ViewModels.RegApi;

namespace  USR.ViewModels.Registration
{
    public class DownloadHouseholdListingVM
    {
        public EnumeratorVm Enumerator { get; set; }
        public List<HouseholdVm> Household { get; set; }
        public HouseholdCharacteristicVM HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public List<HouseholdService> HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
    }
}
