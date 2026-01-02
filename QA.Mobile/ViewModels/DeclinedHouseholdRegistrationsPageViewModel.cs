using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.Translations;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;

namespace QA.Mobile.ViewModels
{
    public partial class DeclinedHouseholdRegistrationsPageViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<DeclinedRegistration> _declinedHouseholds = new ObservableRangeCollection<DeclinedRegistration>();
        private ObservableRangeCollection<DeclinedRegistration> _approveddeclinedHouseholds = new ObservableRangeCollection<DeclinedRegistration>();
        private ObservableRangeCollection<DeclinedRegistration> _enumeratorDeclinedHouseholds = new ObservableRangeCollection<DeclinedRegistration>();


        public DeclinedHouseholdRegistrationsPageViewModel()
        {
           
        }

        public async Task InitializePendingReviewsAsync(int enumeratorId = 0)
        {
            try
            {
                IsBusy = true; // show loader


                await LoadDeclinedHouseholdsDataAsync(enumeratorId);
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }
        public async Task InitializeDeclinedRegistrationsAsync()
        {
            try
            {
                IsBusy = true; // show loader


                await LoadDeclinedHouseholdsDataAsync();
                await LoadApprovedDeclinedHouseholdsDataAsync();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }
        

        private string _filterOngoingParameter;
        public string FilterOngoingParameter
        {
            get { return _filterOngoingParameter; }
            set
            {
                _filterOngoingParameter = value;
                FilterOngoingRegistrationList();
                OnPropertyChanged();
            }
        }

        private void FilterOngoingRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var parm = FilterOngoingParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterOngoingParameter, out _))
                    {
                        var loaded = GetDeclinedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower())).ToList();
                        DeclinedHouseholdRegistrations.Clear();
                        DeclinedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetDeclinedRegistrations().Where(i =>
                                                     i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                                  || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                                  || i.Address.Trim().ToLower().Contains(parm)).ToList();

                        DeclinedHouseholdRegistrations.Clear();
                        DeclinedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = GetDeclinedRegistrations();
                DeclinedHouseholdRegistrations = new ObservableRangeCollection<DeclinedRegistration>();
                DeclinedHouseholdRegistrations.Clear();
                DeclinedHouseholdRegistrations.AddRange(loaded);
            }
        }


        private DeclinedRegistration selectedRegistration;

        public DeclinedRegistration SelectedRegistration
        {

            get { return selectedRegistration; }
            set
            {
                selectedRegistration = value;
                OnPropertyChanged();
                if (selectedRegistration == null)
                    return;

                OnSelectedDeclinedReg(value);

                SelectedRegistration = null;
            }
        }
        private async void OnSelectedDeclinedReg(DeclinedRegistration item)
        {
            try
            {
                //Check Working Hours
                var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                if (HasExceededNormalWorkingHours != null && HasExceededNormalWorkingHours() && workinghours != null)
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                    return;
                }

                //check previous days data
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var households = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
                var previousdayhouseholds = households.Where(x => Convert.ToDateTime(x.SurveyDate) < DateTime.Today).ToList();
                if (previousdayhouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have Households pending submission to the supervisor. You cannot proceed with any household registration untill you share data with the supervisor. Total number of {previousdayhouseholds.Count} households are yet to be submitted to the Supervisor", "OK");
                    return;
                }
                if (item == null)
                    return;

                await Shell.Current.GoToAsync($"{nameof(DeclinedHouseholdRegistrationPage)}?{nameof(DeclinedHouseholdRegistrationPage.RegistrationId)}={item.ThirdPartySampleDetailId}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.PleaseTryAgain, message: e.Message, AppResources.OK);
            }
        }



        private DeclinedRegistration selectedSupervisorRegistration;

        public DeclinedRegistration SelectedSupervisorRegistration
        {

            get { return selectedSupervisorRegistration; }
            set
            {
                selectedSupervisorRegistration = value;
                OnPropertyChanged();
                if (selectedSupervisorRegistration == null)
                    return;

                OnSelectedDeclinedSupervisorReg(value);

                SelectedSupervisorRegistration = null;
            }
        }

        private async void OnSelectedDeclinedSupervisorReg(DeclinedRegistration item)
        {
            try
            {
              
                if (item == null)
                    return;

                await Shell.Current.GoToAsync($"{nameof(SupervisorDeclinedHouseholdRegistrationPage)}?{nameof(SupervisorDeclinedHouseholdRegistrationPage.RegistrationId)}={item.ThirdPartySampleDetailId}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.PleaseTryAgain, message: e.StackTrace, AppResources.OK);
            }
        }



        [ObservableProperty]
        public bool isRefreshing;

        public ObservableRangeCollection<DeclinedRegistration> DeclinedHouseholdRegistrations
        {
            get { return _declinedHouseholds; }
            set { SetProperty(ref _declinedHouseholds, value); }
        }


        public ObservableRangeCollection<DeclinedRegistration> EnumeratorDeclinedHouseholdRegistrations
        {
            get { return _enumeratorDeclinedHouseholds; }
            set { SetProperty(ref _enumeratorDeclinedHouseholds, value); }
        }


        public ObservableRangeCollection<DeclinedRegistration> ApprovedDeclinedHouseholdRegistrations
        {
            get { return _approveddeclinedHouseholds; }
            set { SetProperty(ref _approveddeclinedHouseholds, value); }
        }

        [RelayCommand]
        private async Task OngoingSearch()
        {
            ExecuteOngoingRegistrations();
        }


        private void ExecuteOngoingRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var loaded = GetDeclinedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower()));
                DeclinedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                DeclinedHouseholdRegistrations.ReplaceRange(GetDeclinedRegistrations());
            }

            IsBusy = false;
        }


        public async Task LoadDeclinedHouseholdsDataAsync()
        {
            EnumeratorDeclinedHouseholdRegistrations = new ObservableRangeCollection<DeclinedRegistration>();
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration");
            var pendingStatus = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var pendingreview = items.Where(x => x.StatusId == pendingStatus.Id).ToList();
            foreach (var item in pendingreview)
            {
                var hhitem = item;
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", item.CommunityId.ToString());
                EnumeratorDeclinedHouseholdRegistrations.Add(hhitem);
            }
        }

        public async Task LoadDeclinedHouseholdsDataAsync(int enumeratorId)
        {
            DeclinedHouseholdRegistrations = new ObservableRangeCollection<DeclinedRegistration>();
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration", "EnumeratorId", enumeratorId.ToString());
            var pendingStatus = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var pendingreview = items.Where(x=>x.StatusId== pendingStatus.Id).ToList();
            foreach (var item in pendingreview)
            {
                var hhitem = item;
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", item.CommunityId.ToString());
                DeclinedHouseholdRegistrations.Add(hhitem);
            }
        }


        public async Task LoadApprovedDeclinedHouseholdsDataAsync()
        {
            var approvedstatus = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            ApprovedDeclinedHouseholdRegistrations = new ObservableRangeCollection<DeclinedRegistration>();
            var items = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration", "StatusId", approvedstatus.Id.ToString());
            foreach (var item in items)
            {
                var hhitem = item;
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", item.CommunityId.ToString());
                ApprovedDeclinedHouseholdRegistrations.Add(hhitem);
            }
        }


        public ObservableCollection<DeclinedRegistration> GetDeclinedRegistrations()
        {
            var pendingStatus = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var hh = new ObservableCollection<DeclinedRegistration>();
            var items = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration","StatusId", pendingStatus.Id.ToString()).ToList();
            foreach (var item in items)
            {
                item.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();
                hh.Add(item);
            }
            return hh;
        }

    }
}

