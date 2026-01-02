using System;
using Android.Provider;
using SQLite;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using Settings = USR.Mobile.Helpers.Settings;

namespace USR.Mobile.Services
{
	public class ErrorLoggerService
	{
        public ErrorLoggerService()
        {

        }

        public async Task AddLogErrorAsync(ErrorLogVm vm)
        {
            var errorlog = new RegistrationErrorLog();
            errorlog.EnumeratorId = Settings.Current.EnumeratorId;
            errorlog.ErrorLogDate = DateTime.Now;
            errorlog.HouseholdHead = vm.HouseholdHead;
            errorlog.Error = vm.Error;
            errorlog.ErrorDescription = vm.ErrorDescription;
            await App.Database.AddOrUpdateAsync(errorlog);
        }
    }
}

