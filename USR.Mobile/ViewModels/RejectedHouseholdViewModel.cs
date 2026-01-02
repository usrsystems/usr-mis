
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Views;
using USR.Mobile.Translations;
using MvvmHelpers;

namespace USR.Mobile.ViewModels
{
    public class RejectedHouseholdViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<Registration> _downloadedRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _ongoingRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _completedRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _rejectedRegistrations = new ObservableRangeCollection<Registration>();

        public int OngoingRegistration;

        public int PendingInterview;

        public int OngoingInterview;

        public int CompleteInterview;

        private static int pageCount;

        private static int downloadedpageCount;

        private static int rejectedpageCount;

        private static int completedpageCount;

        private static int ongoingpageCount;

        public RejectedHouseholdViewModel()
        {

            pageCount = GetOngoingRegistrations().Count() / RecordPerPage;
            LoadOngoingHouseholds();

            downloadedpageCount = GetTotalDownloadedRegistrationsList() / RecordDownloadPerPage;
            LoadDownloadedHouseholds();

            completedpageCount = GetTotalCompletedRegistrationsList() / RecordCompletedPerPage;
            LoadCompletedHouseholds();


            rejectedpageCount = GetTotalRejectedRegistrationsList() / RecordRejectedPerPage;
            LoadRejectedHouseholds();

            PendingInterview = App.Database.SystemCodeDetailGetByCode("HRS", "AR").Id;

            OngoingInterview = App.Database.SystemCodeDetailGetByCode("HRS", "AR").Id;

            CompleteInterview = App.Database.SystemCodeDetailGetByCode("HRS", "A").Id;
        }
        public void LoadOngoingHouseholds()
        {
            var skip = (OngoingPage - 1) * RecordOngoingPerPage;
            var loaded = GetOngoingRegistrations().Skip(skip).Take(RecordOngoingPerPage);
            OngoingHouseholdRegistrations.Clear();
            OngoingHouseholdRegistrations.AddRange(loaded);
            OngoingPaginationText = "Page " + OngoingPage + " / " + pageCount;
        }
        public void LoadDownloadedHouseholds()
        {
            var skip = (Page - 1) * RecordPerPage;
            var loaded = GetDownloadedRegistrations().Skip(skip).Take(RecordPerPage);
            DownloadedHouseholdRegistrations.Clear();
            DownloadedHouseholdRegistrations.AddRange(loaded);
            DownloadedPaginationText = "Page " + Page + " / " + downloadedpageCount;
        }
        public void LoadRejectedHouseholds()
        {
            var skip = (Page - 1) * RecordPerPage;
            var loaded = GetRejectedRegistrations().Skip(skip).Take(RecordPerPage);
            RejectedHouseholdRegistrations.Clear();
            RejectedHouseholdRegistrations.AddRange(loaded);
            RejectedPaginationText = "Page " + RejectedPage + " / " + rejectedpageCount;
        }
        public void LoadCompletedHouseholds()
        {
            var skip = (CompletedPage - 1) * RecordCompletedPerPage;
            var loaded = GetCompleteRegistrations().Skip(skip).Take(RecordCompletedPerPage);
            CompletedHouseholdRegistrations.Clear();
            CompletedHouseholdRegistrations.AddRange(loaded);
            CompletedPaginationText = "Page " + CompletedPage + " / " + completedpageCount;
        }
        public int GetTotalOngoingRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalDownloadedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalRejectedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","R");
            var items = App.Database.GetTableRows("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalCompletedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        private string _filterParameter;

        public string FilterParameter
        {
            get { return _filterParameter; }
            set
            {
                _filterParameter = value;
                FilterDownloadedRegistrationList();
                OnPropertyChanged();
            }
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
        private ICommand _filterCommand;
        public ICommand FilterCommand =>
            _filterCommand ?? (_filterCommand = new Command(FilterDownloadedRegistrationList));

        private void FilterDownloadedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterParameter))
            {
                var parm = FilterParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterParameter, out _))
                    {
                        var loaded = GetDownloadedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterParameter.ToLower())).ToList();
                        DownloadedHouseholdRegistrations.Clear();
                        DownloadedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetDownloadedRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); 
                        DownloadedHouseholdRegistrations.Clear();
                        DownloadedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetDownloadedRegistrations();
                DownloadedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                DownloadedHouseholdRegistrations.AddRange(loaded);
            }
        }
        private ICommand _filterRejectedCommand;
        public ICommand FilterRejectedCommand =>
            _filterRejectedCommand ?? (_filterRejectedCommand = new Command(FilterRejectedRegistrationList));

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
                                              i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); ;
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
        private void FilterOngoingRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var parm = FilterOngoingParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterOngoingParameter, out _))
                    {
                        var loaded = GetOngoingRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower())).ToList();
                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetOngoingRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); 
                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.OK, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetOngoingRegistrations();
                OngoingHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                OngoingHouseholdRegistrations.AddRange(loaded);
            }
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
                                              i.Srn.ToLower().Contains(parm)
                                            || i.IdentityNumber.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); 
                        CompletedHouseholdRegistrations.Clear();
                        CompletedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.OK, ex.ToString(),AppResources.OK);
                }
            }
            else
            {
                var loaded = GetCompleteRegistrations();
                CompletedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                CompletedHouseholdRegistrations.AddRange(loaded);
            }
        }
      
        private int _page = 1;
        public int Page
        {
            get => _page;
            set => SetProperty(ref _page, value);
        }
        private int _rejectedpage = 1;

        public int RejectedPage
        {
            get => _rejectedpage;
            set => SetProperty(ref _rejectedpage, value);
        }
        private int _ongoingpage = 1;

        public int OngoingPage
        {
            get => _ongoingpage;
            set => SetProperty(ref _ongoingpage, value);
        }
        private int _completedpage = 1;

        public int CompletedPage
        {
            get => _completedpage;
            set => SetProperty(ref _completedpage, value);
        }
        private string _paginationText;

        public string PaginationText
        {
            get => _paginationText;
            set => SetProperty(ref _paginationText, value);
        }
        private string _ongoingpaginationText;

        public string OngoingPaginationText
        {
            get => _ongoingpaginationText;
            set => SetProperty(ref _ongoingpaginationText, value);
        }
        private string _downloadedpaginationText;

        public string DownloadedPaginationText
        {
            get => _downloadedpaginationText;
            set => SetProperty(ref _downloadedpaginationText, value);
        }
        private string _rejectedpaginationText;

        public string RejectedPaginationText
        {
            get => _rejectedpaginationText;
            set => SetProperty(ref _rejectedpaginationText, value);
        }
        private string _completedpaginationText;

        public string CompletedPaginationText
        {
            get => _completedpaginationText;
            set => SetProperty(ref _completedpaginationText, value);
        }
      
     
        private int _recordPerPage = 10;
        public int RecordPerPage
        {
            get => _recordPerPage;
            set => SetProperty(ref _recordPerPage, value);
        }
        private int _recordDownloadPerPage = 10;

        public int RecordDownloadPerPage
        {
            get => _recordDownloadPerPage;
            set => SetProperty(ref _recordDownloadPerPage, value);
        }

        private int _recordRejectedPerPage = 10;

        public int RecordRejectedPerPage
        {
            get => _recordRejectedPerPage;
            set => SetProperty(ref _recordRejectedPerPage, value);
        }
        private int _recordOngoingPerPage = 10;

        public int RecordOngoingPerPage
        {
            get => _recordOngoingPerPage;
            set => SetProperty(ref _recordOngoingPerPage, value);
        }
        private int _recordCompletedPerPage = 10;

        public int RecordCompletedPerPage
        {
            get => _recordCompletedPerPage;
            set => SetProperty(ref _recordCompletedPerPage, value);
        }
        public string FilterPending
        {
            get => FilterParameter;
            set
            {
                FilterParameter = value;
                ExecuteForceRefreshDownloadedCommandAsync().ConfigureAwait(true);
                this.OnPropertyChanged();
            }
        }
        public string FilterOngoing
        {
            get => FilterOngoingParameter;
            set
            {
                FilterOngoingParameter = value;
                ExecuteForceRefreshOngoingCommandAsync().ConfigureAwait(true);
                this.OnPropertyChanged();
            }
        }

        public string FilterComplete
        {
            get => FilterCompleteParameter;
            set
            {
                FilterCompleteParameter = value;
                ExecuteForceRefreshCompleteCommandAsync().ConfigureAwait(true);
                this.OnPropertyChanged();
            }
        }


        public ObservableRangeCollection<Registration> DownloadedRegistrations { get; } = new ObservableRangeCollection<Registration>();

        public ObservableRangeCollection<Registration> OngoingRegistrations { get; } = new ObservableRangeCollection<Registration>();

        public ObservableRangeCollection<Registration> CompletedRegistrations { get; } = new ObservableRangeCollection<Registration>();

        public ObservableRangeCollection<Registration> OngoingHouseholdRegistrations
        {
            get { return _ongoingRegistrations; }
            set { SetProperty(ref _ongoingRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> DownloadedHouseholdRegistrations
        {
            get { return _downloadedRegistrations; }
            set { SetProperty(ref _downloadedRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> RejectedHouseholdRegistrations
        {
            get { return _rejectedRegistrations; }
            set { SetProperty(ref _rejectedRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> CompletedHouseholdRegistrations
        {
            get { return _completedRegistrations; }
            set { SetProperty(ref _completedRegistrations, value); }
        }
        public ObservableCollection<Registration> GetCompleteRegistrations()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTable("Registration");
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                if (hhitem.StatusId == awaitingreview.Id)
                    hh.Add(hhitem);
            }
            return hh;
        }

        public ObservableCollection<Registration> GetOngoingRegistrations()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTable("Registration");
            var hh = new ObservableCollection<Registration>();
            OngoingRegistration = hh.Count();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                if (hhitem.StatusId != awaitingreview.Id)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public ObservableCollection<Registration> GetRejectedRegistrations()
        {
            var rejected = App.Database.SystemCodeDetailGetByCode("HRS","R");
            var items = App.Database.GetTableRows("Registration", "StatusId", rejected.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                if (hhitem.StatusId == rejected.Id)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public ObservableCollection<Registration> GetDownloadedRegistrations()
        {

            var items = App.Database.GetTable("Registration");
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hh.Add(hhitem);
            }
            return hh;
        }


        private ICommand loadNewHouseHoldCommand;

        public ICommand LoadNewHouseHoldCommand => loadNewHouseHoldCommand ?? (loadNewHouseHoldCommand = new Command(async () => await ExecuteLoadNewListingPageAsync()));

        private async Task ExecuteLoadNewListingPageAsync()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseholdRegistrationViewModel.RegistrationId)}=null");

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


        private ICommand forceRefreshDownloadedCommand;

        public ICommand ForceRefreshDownloadedCommand => forceRefreshDownloadedCommand ?? (forceRefreshDownloadedCommand = new Command(async () => await ExecuteForceRefreshDownloadedCommandAsync()));


        private async Task ExecuteForceRefreshRejectedCommandAsync()
        {
            ExecuteRejectedRegistrations();
        }

        private async Task ExecuteForceRefreshDownloadedCommandAsync()
        {
            ExecuteDownloadedRegistrations();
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

        private ICommand forceRefreshOngoingCommand;

        public ICommand FilterOngoingRegistrationsCommand => forceRefreshOngoingCommand ?? (forceRefreshOngoingCommand = new Command(async () => await ExecuteForceRefreshOngoingCommandAsync()));


        private async Task ExecuteForceRefreshOngoingCommandAsync()
        {
            ExecuteOngoingRegistrations();
        }

        private void ExecuteOngoingRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var loaded = GetOngoingRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower()));
                OngoingRegistrations.ReplaceRange(loaded);
            }
            else
            {
                OngoingRegistrations.ReplaceRange(GetOngoingRegistrations());
            }

            IsBusy = false;
        }

        private ICommand forceRefreshCompleteCommand;

        public ICommand FilterCompleteRegistrationsCommand => forceRefreshCompleteCommand ?? (forceRefreshCompleteCommand = new Command(async () => await ExecuteForceRefreshCompleteCommandAsync()));

        private async Task ExecuteForceRefreshCompleteCommandAsync()
        {
            ExecuteCompleteRegistrations();
        }

        private ICommand filterDownloadedRegistrationsCommand;

        public ICommand FilterDownloadedRegistrationsCommand =>
            filterDownloadedRegistrationsCommand ?? (filterDownloadedRegistrationsCommand = new Command(async () => await ExecuteForceRefreshDownloadedCommandAsync()));


        private ICommand filterRejectedRegistrationsCommand;

        public ICommand FilterRejectedRegistrationsCommand =>
            filterRejectedRegistrationsCommand ?? (filterRejectedRegistrationsCommand = new Command(async () => await ExecuteForceRefreshRejectedCommandAsync()));

        private void ExecuteDownloadedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterParameter))
            {
                var loaded = GetDownloadedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterParameter.ToLower()));
                DownloadedRegistrations.ReplaceRange(loaded);
            }
            else
            {
                DownloadedRegistrations.ReplaceRange(GetDownloadedRegistrations());
            }

            IsBusy = false;
        }
        private void ExecuteRejectedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterRejectedParameter))
            {
                var loaded = GetRejectedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRejectedParameter.ToLower()));
                RejectedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                RejectedHouseholdRegistrations.ReplaceRange(GetRejectedRegistrations());
            }

            IsBusy = false;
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

        private bool noRegistrationsFound;

        public bool NoRegistrationsFound
        {
            get { return noRegistrationsFound; }

            set { SetProperty(ref noRegistrationsFound, value); }
        }

        private string noRegistrationsFoundMessage;

        public string NoRegistrationsFoundMessage
        {
            get { return noRegistrationsFoundMessage; }

            set { SetProperty(ref noRegistrationsFoundMessage, value); }
        }

        private Registration selectedDownloaded;

        public Registration SelectedDownloaded
        {
            get { return selectedDownloaded; }
            set
            {
                selectedDownloaded = value;

                OnPropertyChanged();
                if (selectedDownloaded != null)
                {
                    OnSelectedReg(value);
                    return;
                }

            }
        }

        private Registration selectedOngoing;

        public Registration SelectedOngoing
        {
            get { return selectedOngoing; }
            set
            {
                selectedOngoing = value;
                OnPropertyChanged();
                if (selectedOngoing != null)
                {
                    OnSelectedReg(value);
                    return;
                }
            }
        }

        private Registration selectedComplete;

        public Registration SelectedComplete
        {
            get { return selectedComplete; }
            set
            {
                selectedComplete = value;
                OnPropertyChanged();
                if (selectedComplete != null)
                {
                    OnSelectedReg(value);
                    return;
                }
            }
        }
    }
}