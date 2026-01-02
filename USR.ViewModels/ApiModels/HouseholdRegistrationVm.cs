using USR.Business.Models;

namespace USR.ViewModels.ApiModels
{
    public class HouseholdRegistrationVm
    {
        public Household Household { get; set; }
        public HouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public HouseholdService HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
    }
}
