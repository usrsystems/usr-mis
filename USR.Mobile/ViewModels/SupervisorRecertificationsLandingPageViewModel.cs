using System;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
	public partial class SupervisorRecertificationsLandingPageViewModel : LocalBaseViewModel
    {
        public SupervisorRecertificationsLandingPageViewModel()
        {

            completedRecordsCount = GetTotalCompletedRegistrationsList();

            rejectedRecordsCount = GetTotalRejectedRegistrationsList();

            pendingRecordsCount = GetTotalPendingReviewRegistrationsList();
        }

        public int GetTotalPendingReviewRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x => x.TypeId == 3).Count();
            return totalhouseholds;
        }

        public int GetTotalCompletedRegistrationsList()
        {
            var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x => x.TypeId == 3).Count();
            return totalhouseholds;
        }

        public int GetTotalRejectedRegistrationsList()
        {
            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", rejected.Id.ToString()).ToList();
            int totalhouseholds = items.Where(x => x.TypeId == 3).Count();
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
                
                await Shell.Current.GoToAsync($"/{nameof(SupervisorHouseholdRegistrationUpdatesListPage)}?{nameof(SupervisorHouseholdRegistrationUpdatesListPage)}");
               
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
                
                await Shell.Current.GoToAsync($"{nameof(SupervisorRejectedRegistrationUpdatesListPage)}?{nameof(SupervisorRejectedRegistrationUpdatesListPage)}");
               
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
                
                await Shell.Current.GoToAsync($"../{nameof(SupervisorApprovedRegistrationsUpdatesListPage )}?{nameof(SupervisorApprovedRegistrationsUpdatesListPage)}");
               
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

