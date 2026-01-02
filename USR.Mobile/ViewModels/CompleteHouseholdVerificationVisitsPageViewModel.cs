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
	public partial class CompleteHouseholdVerificationVisitsPageViewModel : LocalBaseViewModel
        {
            private ObservableRangeCollection<Registration> _completedverificationsvisitsRegistrations = new();

            private static int assignedpageCount;

            public CompleteHouseholdVerificationVisitsPageViewModel()
            {
                LoadCompleteHouseholdsVerificationVisits();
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
                            var loaded = LoadCompleteHouseholdsVerificationVisits().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationVisistsParameter.ToLower())).ToList();
                            CompletedVerificationsvisitsRegistrations.Clear();
                            CompletedVerificationsvisitsRegistrations.AddRange(loaded);
                        }
                        else
                        {
                            var loaded = LoadCompleteHouseholdsVerificationVisits().Where(i =>
                                                      i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                                 || i.PhoneNumber.Trim().ToLower().Contains(parm)
                                                 || i.Address.Trim().ToLower().Contains(parm)).ToList();

                                CompletedVerificationsvisitsRegistrations.Clear();
                                CompletedVerificationsvisitsRegistrations.AddRange(loaded);
                        }
                    }
                    catch (Exception ex)
                    {
                        Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                    }
                }
                else
                {
                    var loaded = LoadCompleteHouseholdsVerificationVisits();
                        CompletedVerificationsvisitsRegistrations = new ObservableRangeCollection<Registration>();
                        CompletedVerificationsvisitsRegistrations.Clear();
                        CompletedVerificationsvisitsRegistrations.AddRange(loaded);
                }
            }


            [ObservableProperty]
            public bool isRefreshing;

            public ObservableRangeCollection<Registration> CompletedVerificationsvisitsRegistrations
            {
                get { return _completedverificationsvisitsRegistrations; }
                set { SetProperty(ref _completedverificationsvisitsRegistrations, value); }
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
                    var loaded = LoadCompleteHouseholdsVerificationVisits().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationVisistsParameter.ToLower()));
                     CompletedVerificationsvisitsRegistrations.ReplaceRange(loaded);
                }
                else
                {
                   CompletedVerificationsvisitsRegistrations.ReplaceRange(LoadCompleteHouseholdsVerificationVisits());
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
               CompletedVerificationsvisitsRegistrations = new ObservableRangeCollection<Registration>();
                var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString());
                var hh = new ObservableCollection<Registration>();
                var TypeId = 2;
                foreach (var item in verificationitems)
                {
                    var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                    if (households != null && households.SurveyConsentedId > 0 && households.StatusId == pendingverifications.Id && households.TypeId == TypeId)
                    {
                        households.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                        CompletedVerificationsvisitsRegistrations.Add(households);
                    }
                }
           } 

            public ObservableCollection<Registration> LoadCompleteHouseholdsVerificationVisits()
            {
                var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString());
                var hh = new ObservableCollection<Registration>();
                var TypeId = 2;
                foreach (var item in verificationitems)
                {
                    var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                    if (households != null && households.SurveyConsentedId > 0 && households.StatusId == pendingverifications.Id && households.TypeId == TypeId)
                    {
                        households.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                        hh.Add(households);
                    }
                }
                return hh;
             }
        }
    }

