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
    public partial class AssignedVerificationsVisitsListPageViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<VerificationVisitHousehold> _assignedverificationsvisitsRegistrations = new();

        private static int assignedpageCount;

        public AssignedVerificationsVisitsListPageViewModel()
        {
            LoadInProgressHouseholdsVerificationVisits();
        }

        private VerificationVisitHousehold selectedExceptionRegistration;

        public VerificationVisitHousehold SelectedExceptionRegistration
        {
            get { return selectedExceptionRegistration; }
            set
            {
                selectedExceptionRegistration = value;
                OnPropertyChanged();
                if (selectedExceptionRegistration == null)
                    return;

                OnSelectedExceptionRegistration(value);

                SelectedExceptionRegistration = null;
            }
        }
        private async void OnSelectedExceptionRegistration(VerificationVisitHousehold item)
        {
            try
            {
                if (item == null)
                {
                    return;
                }
                if (item.VerifiedHouseholdId != null)
                {
                    await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseHoldRegistrationPage.RegistrationId)}={item.VerifiedHouseholdId}");
                }
                else
                {
                    await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseHoldRegistrationPage.RegistrationId)}={item.HouseholdId}");
                }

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



        private string _filterAssignedVerificationVisistsParameter;
        public string FilterAssignedVerificationVisistsParameter
        {
            get { return _filterAssignedVerificationVisistsParameter; }
            set
            {
                _filterAssignedVerificationVisistsParameter = value;
                FilterAssignedVerificationVisistsRegistrationList();
                OnPropertyChanged();
            }
        }

        private void FilterAssignedVerificationVisistsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterAssignedVerificationVisistsParameter))
            {
                var parm = FilterAssignedVerificationVisistsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterAssignedVerificationVisistsParameter, out _))
                    {
                        var loaded = LoadInProgressHouseholdsVerificationVisits().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationVisistsParameter.ToLower())).ToList();
                        AssignedVerificationsvisitsRegistrations.Clear();
                        AssignedVerificationsvisitsRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = LoadInProgressHouseholdsVerificationVisits().Where(i =>
                                                  i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                             || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                             || i.Address.Trim().ToLower().Contains(parm)).ToList();

                        AssignedVerificationsvisitsRegistrations.Clear();
                        AssignedVerificationsvisitsRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = LoadInProgressHouseholdsVerificationVisits();
                AssignedVerificationsvisitsRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
                AssignedVerificationsvisitsRegistrations.Clear();
                AssignedVerificationsvisitsRegistrations.AddRange(loaded);
            }
        }


        [ObservableProperty]
        public bool isRefreshing;

        public ObservableRangeCollection<VerificationVisitHousehold> AssignedVerificationsvisitsRegistrations
        {
            get { return _assignedverificationsvisitsRegistrations; }
            set { SetProperty(ref _assignedverificationsvisitsRegistrations, value); }
        }

        [RelayCommand]
        private async Task AssignedVerificationVisitsSearch()
        {
            ExecuteAssignedVerificationsVisitsRegistrations();
        }


        private void ExecuteAssignedVerificationsVisitsRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterAssignedVerificationVisistsParameter))
            {
                var loaded = LoadInProgressHouseholdsVerificationVisits().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationVisistsParameter.ToLower()));
                AssignedVerificationsvisitsRegistrations.ReplaceRange(loaded);
            }
            else
            {
                AssignedVerificationsvisitsRegistrations.ReplaceRange(LoadInProgressHouseholdsVerificationVisits());
            }

            IsBusy = false;
        }



        [RelayCommand]
        public async void AssginedRefreshing()
        {
            IsRefreshing = true;

            try
            {
                LoadHouseholdsVerificationVisitsInProgressDataAsync();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        public void LoadHouseholdsVerificationVisitsInProgressDataAsync()
        {
            AssignedVerificationsvisitsRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString()).Where(c => c.Reassigned == false).ToList();
            foreach (var item in verificationitems)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                AssignedVerificationsvisitsRegistrations.Add(item);
            }
        }

        public ObservableCollection<VerificationVisitHousehold> LoadInProgressHouseholdsVerificationVisits()
        {
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString()).Where(c => c.Reassigned == false).ToList();
            var hh = new ObservableCollection<VerificationVisitHousehold>();
            foreach (var item in verificationitems)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                hh.Add(item);
            }
            return hh;
        }
    }
}

            
