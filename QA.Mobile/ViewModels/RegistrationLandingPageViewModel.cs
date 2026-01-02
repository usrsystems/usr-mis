using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QA.Mobile.Database;
using QA.Mobile.Translations;
using QA.Mobile.Views;

namespace QA.Mobile.ViewModels
{
    public partial class RegistrationLandingPageViewModel : LocalBaseViewModel
    {
        public RegistrationLandingPageViewModel()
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
           RejectedRecordsCount = await  GetTotalRejectedRegistrationsList();
           RejectedIncorrectRecordsCount = await  GetTotalRejectedIncorrectRegistrationsList();
           RejectedIncompleteRecordsCount = await GetTotalRejectedIncompleteRegistrationsList();
           PendingRecordsCount = await  GetTotalPendingReviewRegistrationsList();
           DeclinedRecordsCount = await  GetTotalDeclinedRegistrationsList();
        }
        public async Task<int> GetTotalPendingReviewRegistrationsList()
        {
            var ongoingregistrations = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", ongoingregistrations.Id.ToString());
            int totalhouseholds = items.Where(x => x.SurveyConsentedId < 1 && x.TypeId == 1).Count();
            return totalhouseholds;
        }
        public async Task<int> GetTotalCompletedRegistrationsList()
        {
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            int totalhouseholds = items.Where(x => x.SurveyConsentedId > 0 && x.TypeId == 1).Count();
            return totalhouseholds;
        }
        public async Task<int> GetTotalRejectedRegistrationsList()
        {
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            int totalhouseholds = items.Where(x => x.TypeId == 1).Count();
            return totalhouseholds;
        }


        public async Task<int> GetTotalRejectedIncorrectRegistrationsList()
        {
            var incorrectstatus= await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", incorrectstatus.Id.ToString());
            int totalhouseholds = items.Where(x => x.TypeId == 1).Count();
            return totalhouseholds;
        }
        public async Task<int> GetTotalRejectedIncompleteRegistrationsList()
        {
            var incorrectstatus = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", incorrectstatus.Id.ToString());
            int totalhouseholds = items.Where(x => x.TypeId == 1).Count();
            return totalhouseholds;
        }
        public async Task<int> GetTotalDeclinedRegistrationsList()
        {
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration");
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }

        [ObservableProperty]
        public string newLine;


        [ObservableProperty]
        public int completedRecordsCount;

        [ObservableProperty]
        public int rejectedRecordsCount;


        [ObservableProperty]
        public int rejectedIncorrectRecordsCount;

        [ObservableProperty]
        public int rejectedIncompleteRecordsCount;

        [ObservableProperty]
        public int pendingRecordsCount;

        [ObservableProperty]
        public int declinedRecordsCount;

        [RelayCommand]
        private async Task LoadPendingRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(HouseholdsRegistrationsInProgressPage)}?{nameof(HouseholdsRegistrationsInProgressPage)}");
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
        private async Task LoadRejectedIncorrectRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(RejectedIncorrectHouseholdsListPage)}?{nameof(RejectedIncorrectHouseholdsListPage)}");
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
        private async Task LoadRejectedIncompleteRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(RejectedIncompleteHouseholdsListPage)}?{nameof(RejectedIncompleteHouseholdsListPage)}");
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
        private async Task LoadNewHouseHold()
        {
            try
            {

                //Check Working Hours
                //var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                //if (HasExceededNormalWorkingHours != null && HasExceededNormalWorkingHours() && workinghours != null)
                //{
                //    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                //    return;
                //}

                //check previous days data
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var households = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
                var previousdayhouseholds = households.Where(x => x.RegistrationEndTime.HasValue && x.RegistrationEndTime.Value < DateTime.Today).ToList();
                if (previousdayhouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied",
                   $"You have {previousdayhouseholds.Count} household(s) pending submission to the supervisor. You cannot proceed with any household registration until you share data with the supervisor.",
                    "OK");
                   return;
                }

                await Shell.Current.GoToAsync($"{nameof(ConsentConfirmationPage)}");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                 title: AppResources.PleaseTryAgain,
                 message: ex.Message,
                 AppResources.OK
             );
            }
        }

        [RelayCommand]
        private async Task LoadCompleteRegistrations()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(HouseholdRegistrationsCompletedPage)}?{nameof(HouseholdRegistrationsCompletedPage)}");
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
                await Shell.Current.GoToAsync($"{nameof(DeclinedHouseholdRegistrationsListPage)}?{nameof(DeclinedHouseholdRegistrationsListPage)}");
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

