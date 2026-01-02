using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using USR.Mobile.Translations;
using CommunityToolkit.Mvvm.Input;

namespace USR.Mobile.ViewModels
{
    public partial class RegistrationListViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<Registration> _downloadedRegistrations = new ObservableRangeCollection<Registration>();
        private ObservableRangeCollection<Registration> _ongoingRegistrations = new ObservableRangeCollection<Registration>();
        private ObservableRangeCollection<Registration> _completedRegistrations = new ObservableRangeCollection<Registration>();
        private ObservableRangeCollection<Registration> _pendingReviewsRegistrations = new ObservableRangeCollection<Registration>();
        private ObservableRangeCollection<Registration> _rejectedRegistrations = new ObservableRangeCollection<Registration>();

        public int OngoingRegistration;

        public int PendingInterview;

        public int OngoingInterview;

        public int CompleteInterview;

        private static int pageCount;

        private static int pendingreviewpageCount;

        private static int downloadedpageCount;

        private static int completedpageCount;

        private static int rejectedpageCount;

        private static int ongoingpageCount;
        
        public RegistrationListViewModel()
        {

            pageCount = (GetTotalOngoingRegistrationsList() / RecordOngoingPerPage) + 1;
            LoadOngoingHouseholds();

            downloadedpageCount = (GetTotalDownloadedRegistrationsList() / RecordDownloadPerPage) + 1;
            LoadDownloadedHouseholds();

            completedpageCount = (GetTotalCompletedRegistrationsList() / RecordCompletedPerPage) + 1;
            LoadCompletedHouseholds();


            pendingreviewpageCount = (GetTotalPendingReviewRegistrationsList() / PendingReviewRecordPerPage) + 1;
            PendingReviewHouseholds();

            rejectedpageCount =(GetTotalRejectedRegistrationsList() / RecordRejectedPerPage) + 1;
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
            OngoingPaginationText = AppResources.Page + " " + OngoingPage + " / " + pageCount;
        }

        public void PendingReviewHouseholds()
        {
            var skip = (PendingReviewPage - 1) * PendingReviewRecordPerPage;
            var loaded = GetPendingReviewRegistrations().Skip(skip).Take(PendingReviewRecordPerPage);
            PendingReviewHouseholdRegistrations.Clear();
            PendingReviewHouseholdRegistrations.AddRange(loaded);
            PendingReviewPaginationText = AppResources.Page + " " + PendingReviewPage + " / " + pendingreviewpageCount;
        }

        public void LoadDownloadedHouseholds()
        {
            var skip = (Page - 1) * RecordPerPage;
            var loaded = GetDownloadedRegistrations().Skip(skip).Take(RecordPerPage);
            DownloadedHouseholdRegistrations.Clear();
            DownloadedHouseholdRegistrations.AddRange(loaded);
            DownloadedPaginationText = AppResources.Page + " "+ Page + " / " + downloadedpageCount;
        }
        public void LoadCompletedHouseholds()
        {
            var skip = (CompletedPage - 1) * RecordCompletedPerPage;
            var loaded = GetCompleteRegistrations().Skip(skip).Take(RecordCompletedPerPage);
            CompletedHouseholdRegistrations.Clear();
            CompletedHouseholdRegistrations.AddRange(loaded);
            CompletedPaginationText = AppResources.Page + " " + CompletedPage + " / " + completedpageCount;
        }
        public void LoadRejectedHouseholds()
        {
            var skip = (RejectedPage - 1) * RecordRejectedPerPage;
            var loaded = GetRejectedRegistrations().Skip(skip).Take(RecordRejectedPerPage);
            RejectedHouseholdRegistrations.Clear();
            RejectedHouseholdRegistrations.AddRange(loaded);
            RejectedPaginationText = AppResources.Page + " " + RejectedPage + " / " + rejectedpageCount;
        }
        public int GetTotalOngoingRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows< Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            var ongoinghouseholdsregistrations = items.Where(i => i.SurveyConsentedId == 0);
            int totalhouseholds = ongoinghouseholdsregistrations.Count();
            return totalhouseholds;
        }

        public int GetTotalPendingReviewRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalDownloadedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalCompletedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalRejectedRegistrationsList()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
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
        private string _filterPendingReviewParameter;

        public string FilterPendingReviewParameter
        {
            get { return _filterPendingReviewParameter; }
            set
            {
                _filterPendingReviewParameter = value;
                FilterPendingReviewRegistrationList();
                OnPropertyChanged();
            }
        }
        private string _filterHouseholdRegistrationUpdateParameter;

        public string FilterHouseholdRegistrationUpdateParameter
        {
            get { return _filterHouseholdRegistrationUpdateParameter; }
            set
            {
                _filterHouseholdRegistrationUpdateParameter = value;
                FilterPendingReviewRegistrationList();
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
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); ;
                        DownloadedHouseholdRegistrations.Clear();
                        DownloadedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = GetDownloadedRegistrations();
                DownloadedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                DownloadedHouseholdRegistrations.AddRange(loaded);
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
                                             i.ApplicantFullName.Trim().ToLower().Contains(parm)
                                             ||i.PhoneNumber.Trim().ToLower().Contains(parm)
                                             || i.Address.Trim().ToLower().Contains(parm)).ToList();

                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = GetOngoingRegistrations();
                OngoingHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                OngoingHouseholdRegistrations.Clear();
                OngoingHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterPendingReviewRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterPendingReviewParameter))
            {
                var parm = FilterPendingReviewParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterPendingReviewParameter, out _))
                    {
                        var loaded = GetPendingReviewRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterPendingReviewParameter.ToLower())).ToList();
                        PendingReviewHouseholdRegistrations.Clear();
                        PendingReviewHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetPendingReviewRegistrations().Where(i =>
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.ToLower().Contains(parm)).ToList(); ;
                     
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
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.ToLower().Contains(parm)).ToList(); 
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
                CompletedHouseholdRegistrations.Clear();
                CompletedHouseholdRegistrations.AddRange(loaded);
            }
        }
        private ICommand filterRejectedRegistrationsCommand;

        public ICommand FilterRejectedRegistrationsCommand =>
            filterRejectedRegistrationsCommand ?? (filterRejectedRegistrationsCommand = new Command(async () => await ExecuteForceRefreshRejectedCommandAsync()));
        private async Task ExecuteForceRefreshRejectedCommandAsync()
        {
            ExecuteRejectedRegistrations();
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

    
    private int _rejectedpage = 1;

    public int RejectedPage
    {
        get => _rejectedpage;
        set => SetProperty(ref _rejectedpage, value);
    }
        private int _page = 1;
        public int Page
        {
            get => _page;
            set => SetProperty(ref _page, value);
        }


        private int _ongoingpage = 1;

        public int OngoingPage
        {
            get => _ongoingpage;
            set => SetProperty(ref _ongoingpage, value);
        }
        private int _pendingreviewpage = 1;

        public int PendingReviewPage
        {
            get => _pendingreviewpage;
            set => SetProperty(ref _pendingreviewpage, value);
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
        private string _rejectedpaginationText;

        public string RejectedPaginationText
        {
            get => _rejectedpaginationText;
            set => SetProperty(ref _rejectedpaginationText, value);
        }
        private int _recordRejectedPerPage = 10;
        public int RecordRejectedPerPage
        {
            get => _recordRejectedPerPage;
            set => SetProperty(ref _recordRejectedPerPage, value);
        }

        private string _ongoingpaginationText;

        public string OngoingPaginationText
        {
            get => _ongoingpaginationText;
            set => SetProperty(ref _ongoingpaginationText, value);
        }
        private string _pendingreviewpaginationText;

        public string PendingReviewPaginationText
        {
            get => _pendingreviewpaginationText;
            set => SetProperty(ref _pendingreviewpaginationText, value);
        }
        private string _downloadedpaginationText;

        public string DownloadedPaginationText
        {
            get => _downloadedpaginationText;
            set => SetProperty(ref _downloadedpaginationText, value);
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

        private int _pendingreviewrecordPerPage = 10;
        public int PendingReviewRecordPerPage
        {
            get => _pendingreviewrecordPerPage;
            set => SetProperty(ref _pendingreviewrecordPerPage, value);
        }
        private int _recordDownloadPerPage = 10;

        public int RecordDownloadPerPage
        {
            get => _recordDownloadPerPage;
            set => SetProperty(ref _recordDownloadPerPage, value);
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

        public ObservableRangeCollection<Registration> RejectedHouseholdRegistrations
        {
            get { return _rejectedRegistrations; }
            set { SetProperty(ref _rejectedRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> OngoingHouseholdRegistrations
        {
            get { return _ongoingRegistrations; }
            set { SetProperty(ref _ongoingRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> PendingReviewHouseholdRegistrations
        {
            get { return _pendingReviewsRegistrations; }
            set { SetProperty(ref _pendingReviewsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> DownloadedHouseholdRegistrations
        {
            get { return _downloadedRegistrations; }
            set { SetProperty(ref _downloadedRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> HouseholdRegistrationsPendingReviews
        {
            get { return _pendingReviewsRegistrations; }
            set { SetProperty(ref _pendingReviewsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> CompletedHouseholdRegistrations
        {
            get { return _completedRegistrations; }
            set { SetProperty(ref _completedRegistrations, value); }
        }
        public ObservableCollection<Registration> GetCompleteRegistrations()
        {
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            var hh = new ObservableCollection<Registration>();
            var TypeId = 1;
            foreach (var item in items)
            {
                item.Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString()).FirstOrDefault();
                item.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();
                var hhitem = (Registration)item;
                if (hhitem.SurveyConsentedId !=0 && hhitem.TypeId== TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }
       
        public ObservableCollection<Registration> GetOngoingRegistrations()
        {

            var hh = new ObservableCollection<Registration>();
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS","AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            OngoingRegistration = hh.Count();
            int TypedId = 1;
            foreach (var item in items)
            {
                //HouseholdId //VerifiedHouseholdId
                var verificationitems = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "HouseholdId", item.Id.ToString());
                if(verificationitems == null)
                {
                    item.Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString()).FirstOrDefault();
                    item.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();
                    var hhitem = (Registration)item;
                    if (hhitem.SurveyConsentedId == 0 && hhitem.TypeId == TypedId)
                        hh.Add(hhitem);
                }
            }
            return hh;

        }
        public ObservableCollection<Registration> GetRejectedRegistrations()
        {
            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", rejected.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                item.Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString()).FirstOrDefault();
                item.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();
                var hhitem = (Registration)item;
                if (hhitem.StatusId == rejected.Id)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public ObservableCollection<Registration> GetPendingReviewRegistrations()
        {

            var hh = new ObservableCollection<Registration>();
            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var items = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
            foreach (var item in items)
            {
                item.Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString()).FirstOrDefault();
                item.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();
                var hhitem = (Registration)item;
                if (hhitem.SurveyConsentedId != 0)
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


        [RelayCommand]
        private async Task LoadNewHouseHold()
        {
            try
            {
                // await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseholdRegistrationViewModel.RegistrationId)}={0}");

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

        
        private ICommand forceRefreshDownloadedCommand;

        public ICommand ForceRefreshDownloadedCommand => forceRefreshDownloadedCommand ?? (forceRefreshDownloadedCommand = new Command(async () => await ExecuteForceRefreshDownloadedCommandAsync()));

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


        private ICommand forceRefreshPendingReviewCommand;

        public ICommand FilterPendingReviewRegistrationsCommand => forceRefreshPendingReviewCommand ?? (forceRefreshPendingReviewCommand = new Command(async () => await ExecuteForceRefreshAllPendingReviewCommandAsync()));

        private async Task ExecuteForceRefreshAllPendingReviewCommandAsync()
        {
            ExecutePendingReviewsRegistrations();
        }

        private void ExecutePendingReviewsRegistrations()
        {
            IsBusy = true;

            if (!string.IsNullOrEmpty(FilterPendingReviewParameter))
            {
                var loaded = GetPendingReviewRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterPendingReviewParameter.ToLower()));
                PendingReviewHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                PendingReviewHouseholdRegistrations.ReplaceRange(GetPendingReviewRegistrations());
            }

            IsBusy = false;
        }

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
                OngoingHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                OngoingHouseholdRegistrations.ReplaceRange(GetOngoingRegistrations());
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

        private void ExecuteDownloadedRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterParameter))
            {
                var loaded = GetDownloadedRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterParameter.ToLower()));
                DownloadedHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                DownloadedHouseholdRegistrations.ReplaceRange(GetDownloadedRegistrations());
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



        private Registration supervisorselectedRegistration;

        public Registration SupervisorSelectedRegistration
        {
            get { return supervisorselectedRegistration; }
            set
            {
                supervisorselectedRegistration = value;
                OnPropertyChanged();
                if (supervisorselectedRegistration == null)
                    return;

                OnSupervisorSelectedReg(value);

                SupervisorSelectedRegistration = null;
            }
        }




        private async void OnSupervisorSelectedReg(Registration item)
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

                OnSelectedRejectedReg(value);

                SelectedRejectedRegistration = null;
            }
        }

        private async void OnSelectedRejectedReg(Registration item)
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

        private Registration selectedCompletedRegistration;

        public Registration SelectedCompletedRegistration
        {
            get { return selectedCompletedRegistration; }
            set
            {
                selectedCompletedRegistration = value;
                OnPropertyChanged();
                if (selectedCompletedRegistration == null)
                    return;

                OnSelectedCompletedReg(value);

                SelectedCompletedRegistration = null;
            }
        }

        private async void OnSelectedCompletedReg(Registration item)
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