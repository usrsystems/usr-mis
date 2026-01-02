using System;
using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdsRegistrationsRejectedPageViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<Registration> _inRejectedHouseholds = new();
        private ObservableRangeCollection<Registration> _incorrectRejectedHouseholds = new();
        private ObservableRangeCollection<Registration> _incompleteRejectedHouseholds = new();
        public HouseholdsRegistrationsRejectedPageViewModel()
        {

           
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader;
                await LoadHouseholdsRejectedDataAsync();

                await LoadHouseholdsIncorrectRejectedDataAsync();

                await LoadHouseholdsIncompleteRejectedDataAsync();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }

        public bool HasInCompleteHouseholds => AllIncompleteRejectedHouseholds?.Any() == true;

        public bool HasInCorrectHouseholds => AllIncorectRejectedHouseholds?.Any() == true;

        [ObservableProperty]
        public bool isRefreshing;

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

        private string _filterRejectedParameter;
        public string FilterRejectedParameter
        {
            get { return _filterRejectedParameter; }
            set
            {
                _filterRejectedParameter = value;
                FilterRejectedRegistrationList();
                OnPropertyChanged();
            }
        }

        private async void FilterRejectedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterRejectedParameter))
            {
                var parm = FilterRejectedParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterRejectedParameter, out _))
                    {
                        var households = await GetRejectedRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterRejectedParameter.ToLower())).ToList();
                        AllRejectedHouseholds.Clear();
                        AllRejectedHouseholds.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetRejectedRegistrations();
                        var loaded = households.Where(i =>
                                                  i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                             || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                             || i.Address.Trim().ToLower().Contains(parm)).ToList();

                        AllRejectedHouseholds.Clear();
                        AllRejectedHouseholds.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = await GetRejectedRegistrations();
                AllRejectedHouseholds = new ObservableRangeCollection<Registration>();
                AllRejectedHouseholds.Clear();
                AllRejectedHouseholds.AddRange(loaded);
            }
        }

        [RelayCommand]
        private async Task LoadNewHouseHold()
        {
            try
            {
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
        public ObservableRangeCollection<Registration> AllIncorectRejectedHouseholds
        {
            get { return _incorrectRejectedHouseholds; }
            set { SetProperty(ref _incorrectRejectedHouseholds, value); }
        }

        public ObservableRangeCollection<Registration> AllIncompleteRejectedHouseholds
        {
            get { return _incompleteRejectedHouseholds; }
            set { SetProperty(ref _incompleteRejectedHouseholds, value); }
        }


        public ObservableRangeCollection<Registration> AllRejectedHouseholds
        {
            get { return _inRejectedHouseholds; }
            set { SetProperty(ref _inRejectedHouseholds, value); }
        }

        [RelayCommand]
        private async Task RejectedSearch()
        {
            ExecuteRejectedRegistrations();
        }


        private async void ExecuteRejectedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterRejectedParameter))
            {
                var households = await GetRejectedRegistrations();
                var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterRejectedParameter.ToLower()));
                AllRejectedHouseholds.ReplaceRange(loaded);
            }
            else
            {
                var households = await GetRejectedRegistrations();
                AllRejectedHouseholds.ReplaceRange(households);
            }

            IsBusy = false;
        }



        [RelayCommand]
        private async void OnRefreshing()
        {
            IsRefreshing = true;

            try
            {
                LoadHouseholdsRejectedDataAsync();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        public async Task LoadHouseholdsRejectedDataAsync()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            AllRejectedHouseholds = new ObservableRangeCollection<Registration>();
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
            var incorrectrejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
            var incompleterejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
            var allhouseholds = await App.Database.GetTableRowsAsync<Registration>("Registration");
             var items = allhouseholds.Where(x => x.StatusId == rejected.Id || x.StatusId == incorrectrejected.Id || x.StatusId == incompleterejected.Id).ToList();
            foreach (var item in items)
            {
                var communities = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                 item.Community = communities.FirstOrDefault();
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                AllRejectedHouseholds.Add(hhitem);
            }
        }

        public async Task LoadHouseholdsIncorrectRejectedDataAsync()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            AllIncorectRejectedHouseholds = new ObservableRangeCollection<Registration>();
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", rejected.Id.ToString());
            foreach (var item in items)
            {
                var communities = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                 item.Community = communities.FirstOrDefault();
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                AllIncorectRejectedHouseholds.Add(hhitem);
            }
        }


        public async Task LoadHouseholdsIncompleteRejectedDataAsync()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            AllIncompleteRejectedHouseholds = new ObservableRangeCollection<Registration>();
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", rejected.Id.ToString());
            foreach (var item in items)
            {
                var communities = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                item.Community = communities.FirstOrDefault();
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                AllIncompleteRejectedHouseholds.Add(hhitem);
            }
        }

        public async Task <ObservableCollection<Registration>> GetRejectedRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", rejected.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
               var communities = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                item.Community = communities.FirstOrDefault();
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var hhitem = (Registration)item;
                if (hhitem.StatusId == rejected.Id)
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

