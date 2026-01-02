using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
	public partial class HouseholdRegistrationsCompletedPageViewModel :LocalBaseViewModel
	{
        private ObservableRangeCollection<Registration> _completedHouseholds = new ObservableRangeCollection<Registration>();

        public HouseholdRegistrationsCompletedPageViewModel()
        {
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader
                await LoadHouseholdsCompletedDataAsync();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }

        private Registration selectedRegistration;

        public Registration SelectedRegistration
        {

            get { return selectedRegistration; }
            set
            {
                selectedRegistration = value;
                OnPropertyChanged();
                if (selectedRegistration == null)
                    return;

                OnSelectedReg(value);

                SelectedRegistration = null;
            }
        }
        private async void OnSelectedReg(Registration item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
            }
        }

        private string _filterCompletedParameter;
        public string FilterCompletedParameter
        {
            get { return _filterCompletedParameter; }
            set
            {
                _filterCompletedParameter = value;
                FilterCompletedRegistrationList();
                OnPropertyChanged();
            }
        }

        private async void FilterCompletedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterCompletedParameter))
            {
                var parm = FilterCompletedParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterCompletedParameter, out _))
                    {
                        var households = await GetCompletedRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterCompletedParameter.ToLower())).ToList();
                        AllCompletedHouseholds.Clear();
                        AllCompletedHouseholds.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetCompletedRegistrations();
                        var loaded = households.Where(i =>
                                                  i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                             || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                             || i.Address.Trim().ToLower().Contains(parm)).ToList();

                        AllCompletedHouseholds.Clear();
                        AllCompletedHouseholds.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var households = await GetCompletedRegistrations();
                AllCompletedHouseholds = new ObservableRangeCollection<Registration>();
                AllCompletedHouseholds.Clear();
                AllCompletedHouseholds.AddRange(households);
            }
        }

      

        [ObservableProperty]
        public bool isRefreshing;

        public ObservableRangeCollection<Registration> AllCompletedHouseholds
        {
            get { return _completedHouseholds; }
            set { SetProperty(ref _completedHouseholds, value); }
        }

        [RelayCommand]
        private async Task CompletedSearch()
        {
            ExecuteCompletedRegistrations();
        }


        private async void ExecuteCompletedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(_filterCompletedParameter))
            {
                var households = await GetCompletedRegistrations();
                var loaded = households.Where(x => x.Haystack.ToLower().Contains(_filterCompletedParameter.ToLower()));
                AllCompletedHouseholds.ReplaceRange(loaded);
            }
            else
            {
                var households = await GetCompletedRegistrations();
              AllCompletedHouseholds.ReplaceRange(households);
            }
            IsBusy = false;
        }



        [RelayCommand]
        private async void OnRefreshing()
        {
            IsRefreshing = true;

            try
            {
                LoadHouseholdsCompletedDataAsync();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        public async Task LoadHouseholdsCompletedDataAsync()
        {

            var relationship = await  App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            AllCompletedHouseholds = new ObservableRangeCollection<Registration>();
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            var TypeId = 1;
            foreach (var item in items)
            {
                item.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", item.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                if (hhitem.SurveyConsentedId != 0 && hhitem.TypeId == TypeId)
                    AllCompletedHouseholds.Add(hhitem);
            }
        }

        public async Task<ObservableCollection<Registration>> GetCompletedRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var hh = new ObservableCollection<Registration>();
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            var TypeId = 1;
            foreach (var item in items)
            {
                item.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", item.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                if (hhitem.SurveyConsentedId != 0 && hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }


        [RelayCommand]
        public async void DeleteHousehold(Registration registration)
        {

        }

        [RelayCommand]
        private async void GoToHouseholdDetail(Registration registration)
        {

        }
    }
}


