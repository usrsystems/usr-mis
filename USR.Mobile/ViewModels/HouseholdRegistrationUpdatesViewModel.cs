

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Helpers;
using System.Collections.ObjectModel;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using MvvmHelpers;
using USR.Mobile.Translations;
using CommunityToolkit.Mvvm.Input;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdRegistrationUpdatesViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<Registration> _pendingReviewsRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _completedRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _approvedRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _rejectedRegistrations = new ObservableRangeCollection<Registration>();

        private readonly IApi _api;

        private static int completedpageCount;

        private static int pendingreviewpageCount;

        private static int approvedpageCount;

        private static int rejectedpageCount;

        public HouseholdRegistrationUpdatesViewModel()
        {
            completedpageCount = (GetTotalCompletedRegistrationsList() / RecordCompletedPerPage) + 1;
            LoadCompletedHouseholds();

            pendingreviewpageCount = (GetTotalPendingReviewRegistrationsList() / PendingReviewRecordPerPage) + 1;
            PendingReviewHouseholds();

            approvedpageCount = (GetTotalApprovedRegistrationsList() / RecordApprovedPerPage) + 1;
            LoadApprovedHouseholds();

            rejectedpageCount = (GetTotalRejectedRegistrationsList() / RecordRejectedPerPage) + 1;
            LoadRejectedHouseholds();
        }

        public void LoadApprovedHouseholds()
        {
            var skip = (ApprovedPage - 1) * RecordApprovedPerPage;
            var loaded = GetApprovedRegistrations().Skip(skip).Take(RecordApprovedPerPage);
            ApprovedHouseholdRegistrations.Clear();
            ApprovedHouseholdRegistrations.AddRange(loaded);
            ApprovedPaginationText = "Page " + ApprovedPage + " / " + approvedpageCount;
        }

        public void LoadRejectedHouseholds()
        {
            var skip = (RejectedPage - 1) * RecordRejectedPerPage;
            var loaded = GetRejectedRegistrations().Skip(skip).Take(RecordRejectedPerPage);
            RejectedHouseholdRegistrations.Clear();
            RejectedHouseholdRegistrations.AddRange(loaded);
            RejectedPaginationText = "Page " + RejectedPage + " / " + rejectedpageCount;
        }

        public ObservableCollection<Registration> GetRejectedRegistrations()
        {
            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "R");
            var items = App.Database.GetTable("Registration");
            var hh = new ObservableCollection<Registration>();
            var TypeId = 2;
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                if (hhitem.StatusId == rejected.Id && hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public void LoadCompletedHouseholds()
        {
            var skip = (CompletedPage - 1) * RecordCompletedPerPage;
            var loaded = GetCompleteRegistrations().Skip(skip).Take(RecordCompletedPerPage);
            CompletedHouseholdRegistrations.Clear();
            CompletedHouseholdRegistrations.AddRange(loaded);
            CompletedPaginationText = AppResources.Page + CompletedPage + " / " + completedpageCount;
        }
        public int GetTotalRejectedRegistrationsList()
        {
            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "R");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", rejected.Id.ToString()).Where(c => c.TypeId == 2).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }

        public ObservableCollection<Registration> GetApprovedRegistrations()
        {
            var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            int? typeId = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString()).Where(c => c.TypeId == typeId).ToList();
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());

                if (hhitem.StatusId == approved.Id)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public int GetTotalCompletedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            int? typeId = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).Where(c => c.TypeId == typeId).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public ObservableCollection<Registration> GetCompleteRegistrations()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            int? typeId = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).Where(c => c.TypeId == typeId).ToList();
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                if (hhitem.SurveyConsentedId != 0)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public int GetTotalApprovedRegistrationsList()
        {
            var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            int? typeId = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString()).Where(c => c.TypeId == typeId).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public void PendingReviewHouseholds()
        {
            var skip = (PendingReviewPage - 1) * PendingReviewRecordPerPage;
            var loaded = GetPendingReviewRegistrations().Skip(skip).Take(PendingReviewRecordPerPage);
            PendingReviewHouseholdRegistrations.Clear();
            PendingReviewHouseholdRegistrations.AddRange(loaded);
            PendingReviewPaginationText = AppResources.Page + PendingReviewPage + " / " + pendingreviewpageCount;
        }
        public int GetTotalPendingReviewRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            int? typeid = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).Where(c => c.TypeId == typeid).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        private ICommand filterRejectedRegistrationsCommand;

        public ICommand FilterRejectedRegistrationsCommand =>
            filterRejectedRegistrationsCommand ?? (filterRejectedRegistrationsCommand = new Command(async () => await ExecuteForceRefreshRejectedCommandAsync()));

        public string FilterRejectedParemeter
        {
            get => FilterRejectedParemeter;
            set
            {
                FilterRejectedParemeter = value;
                ExecuteForceRefreshRejectedCommandAsync().ConfigureAwait(true);
                this.OnPropertyChanged();
            }
        }
        private async Task ExecuteForceRefreshRejectedCommandAsync()
        {
            ExecuteRejectedRegistrations();
        }
        private void ExecuteRejectedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterRejectedParemeter))
            {
                var loaded = GetRejectedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRejectedParemeter.ToLower()));
                RejectedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                RejectedHouseholdRegistrations.ReplaceRange(GetRejectedRegistrations());
            }

            IsBusy = false;
        }
       
      
        private string _filterrejectedParameter;

        public string FilterRejectedParameter
        {
            get { return _filterrejectedParameter; }
            set
            {
                _filterrejectedParameter = value;
                FilterRejectedRegistrationList();
                OnPropertyChanged();
            }
        }
        private void FilterRejectedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterRejectedParameter))
            {
                var parm = FilterRejectedParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterRejectedParameter, out _))
                    {
                        var loaded = GetRejectedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRejectedParameter.ToLower())).ToList();
                        RejectedHouseholdRegistrations.Clear();
                        RejectedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetRejectedRegistrations().Where(i =>
                                               i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.ToLower().Contains(parm)).ToList(); ;
                        RejectedHouseholdRegistrations.Clear();
                        RejectedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetRejectedRegistrations();
                RejectedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                RejectedHouseholdRegistrations.AddRange(loaded);
            }
        }
        private string _filterApprovedParameter;

        public string FilterApprovedParameter
        {
            get { return _filterApprovedParameter; }
            set
            {
                _filterApprovedParameter = value;
                FilterApprovedRegistrationList();
                OnPropertyChanged();
            }
        }
        private ICommand filterApprovedRegistrationsCommand;

        public ICommand FilterApprovedRegistrationsCommand =>
            filterApprovedRegistrationsCommand ?? (filterApprovedRegistrationsCommand = new Command(async () => await ExecuteForceRefreshApprovedCommandAsync()));
        private async Task ExecuteForceRefreshApprovedCommandAsync()
        {
            ExecuteApprovedRegistrations();
        }
        private void ExecuteApprovedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterApprovedParameter))
            {
                var loaded = GetApprovedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterApprovedParameter.ToLower()));
                ApprovedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                ApprovedHouseholdRegistrations.ReplaceRange(GetCompleteRegistrations());
            }

            IsBusy = false;
        }
        private ICommand _filterApprovedCommand;
        public ICommand FilterApprovedCommand =>
            _filterApprovedCommand ?? (_filterApprovedCommand = new Command(FilterApprovedRegistrationList));
        private void FilterApprovedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterApprovedParameter))
            {
                var parm = FilterApprovedParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterApprovedParameter, out _))
                    {
                        var loaded = GetApprovedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterApprovedParameter.ToLower())).ToList();
                        ApprovedHouseholdRegistrations.Clear();
                        ApprovedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetApprovedRegistrations().Where(i =>
                                               i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); ;
                        ApprovedHouseholdRegistrations.Clear();
                        ApprovedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.ErrorOccured, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetApprovedRegistrations();
                ApprovedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                ApprovedHouseholdRegistrations.AddRange(loaded);
            }
        }
        private string _filterCompleteParameter;

        public string FilterCompleteParameter
        {
            get { return _filterCompleteParameter; }
            set
            {
                _filterCompleteParameter = value;
                FilterCompleteRegistrationList();
                OnPropertyChanged();
            }
        }

        private string _approvedpaginationText;
        public string ApprovedPaginationText
        {
            get => _approvedpaginationText;
            set => SetProperty(ref _approvedpaginationText, value);
        }

        private string _rejectedpaginationText;
        public string RejectedPaginationText
        {
            get => _rejectedpaginationText;
            set => SetProperty(ref _rejectedpaginationText, value);
        }

        private ICommand forceRefreshCompleteCommand;
        public ICommand FilterCompleteRegistrationsCommand => forceRefreshCompleteCommand ?? (forceRefreshCompleteCommand = new Command(async () => await ExecuteForceRefreshCompleteCommandAsync()));

        private async Task ExecuteForceRefreshCompleteCommandAsync()
        {
            ExecuteCompleteRegistrations();
        }
        private void ExecuteCompleteRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterCompleteParameter))
            {
                var loaded = GetCompleteRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterCompleteParameter.ToLower()));
                CompletedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                CompletedHouseholdRegistrations.ReplaceRange(GetCompleteRegistrations());

            }

            IsBusy = false;
        }
        private void FilterCompleteRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterCompleteParameter))
            {
                var parm = FilterCompleteParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterCompleteParameter, out _))
                    {
                        var loaded = GetCompleteRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterCompleteParameter.ToLower())).ToList();
                        CompletedHouseholdRegistrations.Clear();
                        CompletedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetCompleteRegistrations().Where(i =>
                                               i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        CompletedHouseholdRegistrations.Clear();
                        CompletedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetCompleteRegistrations();
                CompletedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                CompletedHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterDownloadedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterRegistrationUpdateParameter))
            {
                var parm = FilterRegistrationUpdateParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterRegistrationUpdateParameter, out _))
                    {
                        var loaded = GetPendingReviewRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRegistrationUpdateParameter.ToLower())).ToList();
                        PendingReviewHouseholdRegistrations.Clear();
                        PendingReviewHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetPendingReviewRegistrations().Where(i =>
                                               i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        PendingReviewHouseholdRegistrations.Clear();
                        PendingReviewHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetPendingReviewRegistrations();
                PendingReviewHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                PendingReviewHouseholdRegistrations.AddRange(loaded);
            }
        }


        [RelayCommand]
        private async Task LoadNewHouseHold()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(RegistrationUpdatesSearchPage)}");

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



        public ObservableRangeCollection<Registration> ApprovedHouseholdRegistrations
        {
            get { return _approvedRegistrations; }
            set { SetProperty(ref _approvedRegistrations, value); }
        }
        private string _completedpaginationText;

        public string CompletedPaginationText
        {
            get => _completedpaginationText;
            set => SetProperty(ref _completedpaginationText, value);
        }
        public ObservableRangeCollection<Registration> CompletedHouseholdRegistrations
        {
            get { return _completedRegistrations; }
            set { SetProperty(ref _completedRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> RejectedHouseholdRegistrations
        {
            get { return _rejectedRegistrations; }
            set { SetProperty(ref _rejectedRegistrations, value); }
        }
        private int _completedpage = 1;
        public int CompletedPage
        {
            get => _completedpage;
            set => SetProperty(ref _completedpage, value);
        }
        private int _rejectedpage = 1;

        public int RejectedPage
        {
            get => _rejectedpage;
            set => SetProperty(ref _rejectedpage, value);
        }
        private int _recordRejectedPerPage = 10;
        public int RecordRejectedPerPage
        {
            get => _recordRejectedPerPage;
            set => SetProperty(ref _recordRejectedPerPage, value);
        }
        private int _approvedpage = 1;
        public int ApprovedPage
        {
            get => _approvedpage;
            set => SetProperty(ref _approvedpage, value);
        }
        private int _recordApprovedPerPage = 10;

        public int RecordApprovedPerPage
        {
            get => _recordApprovedPerPage;
            set => SetProperty(ref _recordApprovedPerPage, value);
        }
        private int _recordCompletedPerPage = 10;

        public int RecordCompletedPerPage
        {
            get => _recordCompletedPerPage;
            set => SetProperty(ref _recordCompletedPerPage, value);
        }
        private int _pendingreviewrecordPerPage = 10;
        public int PendingReviewRecordPerPage
        {
            get => _pendingreviewrecordPerPage;
            set => SetProperty(ref _pendingreviewrecordPerPage, value);
        }

        private int _pendingreviewpage = 1;
        public int PendingReviewPage
        {
            get => _pendingreviewpage;
            set => SetProperty(ref _pendingreviewpage, value);
        }
        private string _pendingreviewpaginationText;

        public string PendingReviewPaginationText
        {
            get => _pendingreviewpaginationText;
            set => SetProperty(ref _pendingreviewpaginationText, value);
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

        private Registration selectedRegistrationUpdates;

        public Registration SelectedRegistrationUpdates
        {
            get { return selectedRegistrationUpdates; }
            set
            {
                selectedRegistrationUpdates = value;
                OnPropertyChanged();
                if (selectedRegistrationUpdates == null)
                    return;

                OnSelectedRegUpdates(value);

                SelectedRegistrationUpdates = null;
            }
        }

        private async void OnSelectedRegUpdates(Registration item)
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

        private Registration selectedRegistrationRecertifications;

        public Registration SelectedRegistrationRecertifications
        {
            get { return selectedRegistrationRecertifications; }
            set
            {
                selectedRegistrationRecertifications = value;
                OnPropertyChanged();
                if (selectedRegistrationRecertifications == null)
                    return;

                OnSelectedRegRecertifications(value);

                SelectedRegistrationRecertifications = null;
            }
        }


        private async void OnSelectedRegRecertifications(Registration item)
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

        private Registration selectedRejectedRegistration;
        public Registration SelectedRejectedRegistration
        {
            get { return selectedRejectedRegistration; }
            set
            {
                selectedRejectedRegistration = value;
                OnPropertyChanged();
                if (selectedRejectedRegistration == null)
                    return;

                OnSelectedReg(value);

                SelectedRejectedRegistration = null;
            }
        }
        private Registration selectedHouseholdRegistration;

        public Registration SelectedHouseholdRegistration
        {
            get { return selectedHouseholdRegistration; }
            set
            {
                selectedHouseholdRegistration = value;
                OnPropertyChanged();
                if (selectedHouseholdRegistration == null)
                    return;

                OnSelectedHouseholdReg(value);

                SelectedHouseholdRegistration = null;
            }
        }
        private async void OnSelectedHouseholdReg(Registration item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(SupervisorRegistrationDetailPage)}?{nameof(SupervisorRegistrationDetailPage.RegistrationId)}={item.Id}");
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
        public ObservableCollection<Registration> GetPendingReviewRegistrations()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var updates = 3;
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).Where(c => c.TypeId == updates).ToList();
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                if (hhitem.SurveyConsentedId == 0)
                    hh.Add(hhitem);
            }
            return hh;

        }
        public ObservableRangeCollection<Registration> PendingReviewHouseholdRegistrations
        {
            get { return _pendingReviewsRegistrations; }
            set { SetProperty(ref _pendingReviewsRegistrations, value); }
        }
        private string _filterRegistrationUpdateParameter;

        public string FilterRegistrationUpdateParameter
        {
            get { return _filterRegistrationUpdateParameter; }
            set
            {
                _filterRegistrationUpdateParameter = value;
                FilterDownloadedRegistrationList();
                OnPropertyChanged();
            }
        }

    }
}
