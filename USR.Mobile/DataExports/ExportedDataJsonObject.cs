using System;
using System.Collections.Generic;
using System.Text;
using USR.Mobile.DataExports;

namespace USR.Mobile.Database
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
