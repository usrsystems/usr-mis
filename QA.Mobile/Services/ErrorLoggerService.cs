using System;
using Android.Provider;
using SQLite;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using Settings = QA.Mobile.Helpers.Settings;

namespace QA.Mobile.Services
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

