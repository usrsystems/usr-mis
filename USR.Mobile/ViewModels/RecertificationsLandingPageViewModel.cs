using System;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
	public partial class RecertificationsLandingPageViewModel : LocalBaseViewModel
    {
        public RecertificationsLandingPageViewModel()
        {

            completedRecordsCount = GetTotalCompletedRegistrationsList();

            rejectedRecordsCount = GetTotalRejectedRegistrationsList();

            pendingRecordsCount = GetTotalPendingReviewRegistrationsList();
        }

        public int GetTotalPendingReviewRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x => x.SurveyConsentedId < 1 && x.TypeId==3).Count();
            return totalhouseholds;
        }
        public int GetTotalCompletedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x => x.SurveyConsentedId > 0 && x.TypeId == 3).Count();
            return totalhouseholds;
        }
        public int GetTotalRejectedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x =>x.TypeId == 3).Count();
            return totalhouseholds;
        }

        [ObservableProperty]
        public int completedRecordsCount;

        [ObservableProperty]
        public int rejectedRecordsCount;

        [ObservableProperty]
        public int pendingRecordsCount;

        [RelayCommand]
        private async Task LoadPendingRegistrations()
        {
            try
            {
                
                await Shell.Current.GoToAsync($"{nameof(HouseholdUpdatesListPage)}?{nameof(HouseholdUpdatesListPage)}");
               
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }


        [RelayCommand]
        private async Task LoadRejectedRegistrations()
        {
            try
            {
                
                await Shell.Current.GoToAsync($"{nameof(HouseholdsRegistrationsRejectedPage)}?{nameof(HouseholdsRegistrationsRejectedPage)}");
               
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }


        [RelayCommand]
        private async Task LoadCompleteRegistrations()
        {
            try
            {
                
                await Shell.Current.GoToAsync($"{nameof(CompleteHouseholdUpdatesListPage)}?{nameof(CompleteHouseholdUpdatesListPage)}");
               
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }
    }
}

