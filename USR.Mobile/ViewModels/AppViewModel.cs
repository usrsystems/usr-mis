using System;
using System.Collections.Generic;
using System.Text;
using USR.Mobile.Helpers;
using USR.Mobile.Database;
namespace USR.Mobile.ViewModels
{
    public class AppViewModel : LocalBaseViewModel
    {
        public AppViewModel()
        {
            var fingerprints = App.Database.GetTableRows<EnumeratorFingerPrint>("EnumeratorFingerPrint").ToList();
            if (fingerprints != null && fingerprints.Any())
            {
                Preferences.Set("IsFingerPrintEnrolled", true);
            }
            else
            {
                Preferences.Set("IsFingerPrintEnrolled", false);
            }
        }

    }
}