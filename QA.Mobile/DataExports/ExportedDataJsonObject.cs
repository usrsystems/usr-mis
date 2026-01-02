using System;
using System.Collections.Generic;
using System.Text;
using QA.Mobile.DataExports;

namespace QA.Mobile.Database
{
    public class ExportedDataJsonObject
    {
        public RegistrationImport[] Registration { get; set; }

        public HouseholdCharacteristics[] HouseholdCharacteristics { get; set; }

        public HouseholdService[] HouseholdService { get; set; }
        
        public HouseholdIncome[] HouseholdIncome { get; set; }
        
        public HouseholdAsset[] HouseholdAssets { get; set; }
        
    }
}
