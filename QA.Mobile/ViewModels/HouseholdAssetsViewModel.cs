using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using QA.Mobile.Database;

namespace QA.Mobile.ViewModels
{
    class HouseholdAssetsViewModel
    {
        public int Id { get; set; }

        public int HouseholdId { get; set; }

        public Registration Household { get; set; }

        public int AssetId { get; set; }

        public SystemCodeDetail Asset { get; set; }

        public int AssetTypeId { get; set; }

        public SystemCodeDetail AssetType { get; set; }

        [DisplayName("Number")]
        public int AssetNumber { get; set; }
    }
}
