using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    public class HouseholdVewModel
    {
        public Household Household { get; set; }
        public HouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public List<HouseholdAsset> HouseholdAsset { get; set; }
        public HouseholdService HouseholdService { get; set; }
        public List<HouseholdIncome> HouseholdIncome { get; set; }
    }
}
