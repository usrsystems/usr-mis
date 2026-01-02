using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QA.Mobile.Database;
using QA.Mobile.Translations;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;

namespace QA.Mobile.ViewModels
{
	public partial class SupervisorRegistrationLandingPageViewModel : LocalBaseViewModel
    {
        public SupervisorRegistrationLandingPageViewModel()
        {

        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader
                OnAppearing();
                await UpdateRecordCountsAsync();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }
        public async Task UpdateRecordCountsAsync()
        {
            CompletedRecordsCount = await GetTotalCompletedRegistrationsList();

            RejectedRecordsCount = await GetTotalRejectedRegistrationsList();

            PendingRecordsCount = await GetTotalPendingReviewRegistrationsList();

            DeclinedRecordsCount = await GetTotalDeclinedRegistrationsList();

            ApprovedDeclinedRecordsCount = await GetTotalApprovedDeclinedRegistrationsList();
        }

        public async Task<int> GetTotalDeclinedRegistrationsList()
        {
            var pendingstatus = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration", "StatusId", pendingstatus.Id.ToString());
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public async Task<int> GetTotalPendingReviewRegistrationsList()
        {
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            int totalhouseholds = items.Where(x=>x.TypeId==1).Count();
            return totalhouseholds;
        }

        public async Task<int> GetTotalCompletedRegistrationsList()
        {
            var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", approved.Id.ToString());
            int totalhouseholds = items.Where(x => x.TypeId  ==1).Count();
            return totalhouseholds;
        }


        public async Task<int> GetTotalRejectedRegistrationsList()
        {
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");

            var totalhouseholds = await App.Database.GetTableRowsAsync<Registration>("Registration");
            int totalRejectedHouseholds = totalhouseholds.Where(x => x.TypeId == 1 && x.StatusId != awaitingreview.Id && x.StatusId != approved.Id).Count();

            return totalRejectedHouseholds;
        }

        public async Task<int> GetTotalApprovedDeclinedRegistrationsList()
        {
            var approveddeclined = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration", "StatusId", approveddeclined.Id.ToString());
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }


        [ObservableProperty]
        public int completedRecordsCount;

        [ObservableProperty]
        public int rejectedRecordsCount;

        [ObservableProperty]
        public int pendingRecordsCount;

        [ObservableProperty]
        public int declinedRecordsCount;


        [ObservableProperty]
        public int approvedDeclinedRecordsCount;

        [RelayCommand]
        private async Task LoadPendingRegistrations()
        {
            try
            {
                
                await Shell.Current.GoToAsync($"/{nameof(SupervisorAssignedEnumerators)}?{nameof(SupervisorAssignedEnumerators)}");
                //await Shell.Current.GoToAsync($"/{nameof(SupervisorRegisteredHouseholdsPage)}?{nameof(SupervisorRegisteredHouseholdsPage)}");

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
                await Shell.Current.GoToAsync($"{nameof(SupervisorRejectedHouseholRegistrationsListPage)}?{nameof(SupervisorRejectedHouseholRegistrationsListPage)}");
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
        private async Task LoadApprovedDeclinedRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorApprovedDeclinedHouseholdsRegistrationsListPage)}?{nameof(SupervisorApprovedDeclinedHouseholdsRegistrationsListPage)}");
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
                await Shell.Current.GoToAsync($"{nameof(SupervisorApprovedHouseholdsRegistrationsListPage)}?{nameof(SupervisorApprovedHouseholdsRegistrationsListPage)}");
                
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
        private async Task LoadDeclinedRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorDeclinedAssignedEnumerators)}?{nameof(SupervisorDeclinedAssignedEnumerators)}");

                // await Shell.Current.GoToAsync($"{nameof(SupervisorDeclinedHouseholdRegistrationListPage)}?{nameof(SupervisorDeclinedHouseholdRegistrationListPage)}");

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

