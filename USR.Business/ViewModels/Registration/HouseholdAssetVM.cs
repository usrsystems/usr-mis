using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.Api.ViewModels
{
    public class HouseholdAssetVM
    {
        public int HouseholdId { get; set; }
        public int AssetId { get; set; }
        public int AssetTypeId { get; set; }
        public int AssetNumber { get; set; }
    }
}
