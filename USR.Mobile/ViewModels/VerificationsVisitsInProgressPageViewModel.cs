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
	   public partial class VerificationsVisitsInProgressPageViewModel: LocalBaseViewModel
        {
            private ObservableRangeCollection<Registration> _ongoingverificationsvisitsRegistrations = new();

            private static int assignedpageCount;

            public VerificationsVisitsInProgressPageViewModel()
            {
                LoadInProgressHouseholdsVerificationVisits();
            }

        private Registration selectedVerifiedRegistration;
        public Registration SelectedVerifiedRegistration
        {
            get { return selectedVerifiedRegistration; }
            set
            {
                selectedVerifiedRegistration = value;
                OnPropertyChanged();
                if (selectedVerifiedRegistration == null)
                    return;

                OnSelectedVerifiedRegistration(value);

                selectedVerifiedRegistration = null;
            }
        }
        private async void OnSelectedVerifiedRegistration(Registration item)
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
                            OngoingVerificationsvisitsRegistrations.Clear();
                            OngoingVerificationsvisitsRegistrations.AddRange(loaded);
                        }
                        else
                        {
                            var loaded = LoadInProgressHouseholdsVerificationVisits().Where(i =>
                                                      i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                                 || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                                 || i.Address.Trim().ToLower().Contains(parm)).ToList();

                                OngoingVerificationsvisitsRegistrations.Clear();
                                OngoingVerificationsvisitsRegistrations.AddRange(loaded);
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
                        OngoingVerificationsvisitsRegistrations = new ObservableRangeCollection<Registration>();
                        OngoingVerificationsvisitsRegistrations.Clear();
                        OngoingVerificationsvisitsRegistrations.AddRange(loaded);
                }
            }


            [ObservableProperty]
            public bool isRefreshing;

            public ObservableRangeCollection<Registration> OngoingVerificationsvisitsRegistrations
            {
                get { return _ongoingverificationsvisitsRegistrations; }
                set { SetProperty(ref _ongoingverificationsvisitsRegistrations, value); }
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
                    OngoingVerificationsvisitsRegistrations.ReplaceRange(loaded);
                }
                else
                {
                    OngoingVerificationsvisitsRegistrations.ReplaceRange(LoadInProgressHouseholdsVerificationVisits());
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
                OngoingVerificationsvisitsRegistrations = new ObservableRangeCollection<Registration>();
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", awaitingreview.Id.ToString());
                foreach (var item in verificationitems)
                {
                    if (item.VerifiedHouseholdId != null)
                    {
                        var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                        var hhitem = (Registration)households;
                        if (hhitem != null && hhitem.SurveyConsentedId == 0 && hhitem.StatusId == awaitingreview.Id)
                        {
                            OngoingVerificationsvisitsRegistrations.Add(households);
                        }
                    }
                }
            }

            public ObservableCollection<Registration> LoadInProgressHouseholdsVerificationVisits()
            {
                var hh = new ObservableCollection<Registration>();
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", awaitingreview.Id.ToString());
                foreach (var item in verificationitems)
                {
                    if (item.VerifiedHouseholdId != null)
                    {
                        var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                        var hhitem = (Registration)households;
                        if (hhitem != null && hhitem.SurveyConsentedId == 0 && hhitem.StatusId == awaitingreview.Id)
                        {
                            hh.Add(households);
                        }
                    }
                }
            return hh;
          }
       }
    }


