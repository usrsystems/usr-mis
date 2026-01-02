using System;
using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
	public partial class HouseholdsVerificationsLandingPageViewModel :LocalBaseViewModel
	{
        public HouseholdsVerificationsLandingPageViewModel()
        {

            completedRecordsCount = GetTotalCompleteVerificationVisitsRegistrationsList();

            rejectedRecordsCount = GetTotalRejectedVerificationVisitsRegistrationsList();

            pendingRecordsCount = GetTotalAssignedVerificationVisitsRegistrationsList();
        }
        public int GetTotalCompleteVerificationVisitsRegistrationsList()
        {
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            var items = App.Database.GetTableRows("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalRejectedVerificationVisitsRegistrationsList()
        {
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "R");
            var items = App.Database.GetTableRows("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalAssignedVerificationVisitsRegistrationsList()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var items = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }


        [ObservableProperty]
        public int completedRecordsCount;

        [ObservableProperty]
        public int rejectedRecordsCount;

        [ObservableProperty]
        public int pendingRecordsCount;



        [RelayCommand]
        private async Task LoadCompleteVerificationVisits()
        {
            try
            {
                
                await Shell.Current.GoToAsync($"{nameof(CompleteHouseholdVerificationVisitsPage)}?{nameof(CompleteHouseholdVerificationVisitsPage)}");
               
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }
    }
}



