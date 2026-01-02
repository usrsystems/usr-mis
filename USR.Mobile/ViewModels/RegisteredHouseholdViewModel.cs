
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using Xamarin.Google.Crypto.Tink.Prf;
using static Android.Icu.Util.LocaleData;

namespace USR.Mobile.ViewModels
{
    public partial class RegisteredHouseholdViewModel : LocalBaseViewModel
    {
        private ObservableRangeCollection<Registration> _downloadedRegistrations = new();
        private ObservableRangeCollection<Registration> _ongoingRegistrations = new();
        private ObservableRangeCollection<Registration> _completedRegistrations = new();
        private ObservableRangeCollection<Registration> _rejectedRegistrations = new();
        private ObservableRangeCollection<Registration> _approvedRegistrations = new();

        public int OngoingRegistration;

        public int PendingInterview;

        public int OngoingInterview;

        public int CompleteInterview;

        private static int pageCount;

        private static int downloadedpageCount;

        private static int completedpageCount;

        private static int ongoingpageCount;

        private static int approvedpageCount;

        private static int rejectedpageCount;

        public RegisteredHouseholdViewModel()
        {

        }
        public async Task InitializePendingReviewsAsync(int enumeratorId = 0)
        {
            try
            {
                IsBusy = true; // show loader


                await LoadOngoingHouseholds(enumeratorId);
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader

                await LoadRejectedHouseholds();

                await LoadApprovedHouseholds();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }
        public async Task LoadOngoingHouseholds(int enumeratorId)
        {
            var loaded = await GetOngoingRegistrations(enumeratorId);
            OngoingHouseholdRegistrations.Clear();
            OngoingHouseholdRegistrations.AddRange(loaded);
        }

        public async Task LoadRejectedHouseholds()
        {
            var loaded = await GetRejectedRegistrations();
            RejectedHouseholdRegistrations.Clear();
            RejectedHouseholdRegistrations.AddRange(loaded);
        }


        public async Task LoadApprovedHouseholds()
        {
            var loaded = await GetApprovedRegistrations();
            ApprovedHouseholdRegistrations.Clear();
            ApprovedHouseholdRegistrations.AddRange(loaded);
        }

        public async Task LoadDownloadedHouseholds()
        {
            var loaded = GetDownloadedRegistrations();
            DownloadedHouseholdRegistrations.Clear();
        }

        public async Task LoadCompletedHouseholds()
        {
            var loaded = await GetCompleteRegistrations();
            CompletedHouseholdRegistrations.Clear();
            CompletedHouseholdRegistrations.AddRange(loaded);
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


        private async Task FilterApprovedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterApprovedParameter))
            {
                var parm = FilterApprovedParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterApprovedParameter, out _))
                    {
                        var households = await GetApprovedRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterApprovedParameter.ToLower())).ToList();
                        ApprovedHouseholdRegistrations.Clear();
                        ApprovedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetApprovedRegistrations();
                        var loaded = households.Where(i =>
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Enumerator.FullName.ToLower().Contains(parm)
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
                var households = await GetApprovedRegistrations();
                ApprovedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                ApprovedHouseholdRegistrations.AddRange(households);
            }
        }

        private async Task FilterDownloadedRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterParameter))
            {
                var parm = FilterParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterParameter, out _))
                    {
                        var households = await GetDownloadedRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterParameter.ToLower())).ToList();
                        DownloadedHouseholdRegistrations.Clear();
                        DownloadedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetDownloadedRegistrations();
                        var loaded = households.Where(i =>
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                             || i.Enumerator.FullName.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); ;
                        DownloadedHouseholdRegistrations.Clear();
                        DownloadedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.ErrorOccured, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var households = await GetDownloadedRegistrations();
                DownloadedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                DownloadedHouseholdRegistrations.AddRange(households);
            }
        }
        private async Task FilterOngoingRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var parm = FilterOngoingParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterOngoingParameter, out _))
                    {
                        var households = await GetOngoingRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower())).ToList();
                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetOngoingRegistrations();
                        var loaded = households.Where(i =>
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Enumerator.FullName.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.ErrorOccured, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var households = await GetOngoingRegistrations();
                OngoingHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                OngoingHouseholdRegistrations.AddRange(households);
            }
        }
        private async Task FilterCompleteRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterCompleteParameter))
            {
                var parm = FilterCompleteParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterCompleteParameter, out _))
                    {
                        var households = await GetCompleteRegistrations();
                        var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterCompleteParameter.ToLower())).ToList();
                        CompletedHouseholdRegistrations.Clear();
                        CompletedHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var households = await GetCompleteRegistrations();
                        var loaded = households.Where(i =>
                                              i.ApplicantFullName.ToLower().Contains(parm)
                                            || i.Enumerator.FullName.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        CompletedHouseholdRegistrations.Clear();
                        CompletedHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.ErrorOccured, ex.ToString(), "OK");
                }
            }
            else
            {
                var households = await GetCompleteRegistrations();
                CompletedHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                CompletedHouseholdRegistrations.AddRange(households);
            }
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
        private int _approvedpage = 1;

        public int ApprovedPage
        {
            get => _approvedpage;
            set => SetProperty(ref _approvedpage, value);
        }
        private int _rejectedpage = 1;

        public int RejectedPage
        {
            get => _rejectedpage;
            set => SetProperty(ref _rejectedpage, value);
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


        private int _recordPerPage = 1000;
        public int RecordPerPage
        {
            get => _recordPerPage;
            set => SetProperty(ref _recordPerPage, value);
        }
        private int _recordDownloadPerPage = 1000;

        public int RecordDownloadPerPage
        {
            get => _recordDownloadPerPage;
            set => SetProperty(ref _recordDownloadPerPage, value);
        }
        private int _recordOngoingPerPage = 1000;

        public int RecordOngoingPerPage
        {
            get => _recordOngoingPerPage;
            set => SetProperty(ref _recordOngoingPerPage, value);
        }
        private int _recordRejectedPerPage = 1000;

        public int RecordRejectedPerPage
        {
            get => _recordRejectedPerPage;
            set => SetProperty(ref _recordRejectedPerPage, value);
        }
        private int _recordApprovedPerPage = 1000;

        public int RecordApprovedPerPage
        {
            get => _recordApprovedPerPage;
            set => SetProperty(ref _recordApprovedPerPage, value);
        }
        private int _recordCompletedPerPage = 1000;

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
                FilterDownloadedRegistrationList();
                this.OnPropertyChanged();
            }
        }

        public string FilterRejectedParemeter
        {
            get => FilterRejectedParemeter;
            set
            {
                FilterRejectedParemeter = value;
                FilterCompleteRegistrationList();
                this.OnPropertyChanged();
            }
        }


        public string FilterOngoing
        {
            get => FilterOngoingParameter;
            set
            {
                FilterOngoingParameter = value;
                FilterOngoingRegistrationList();
                this.OnPropertyChanged();
            }
        }

        public string FilterComplete
        {
            get => FilterCompleteParameter;
            set
            {
                FilterCompleteParameter = value;
                FilterCompleteRegistrationList();
                this.OnPropertyChanged();
            }
        }

        public string FilterApproved
        {
            get => FilterApprovedParameter;
            set
            {
                FilterApprovedParameter = value;
                FilterApprovedRegistrationList();
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<Registration> OngoingHouseholdRegistrations
        {
            get { return _ongoingRegistrations; }
            set { SetProperty(ref _ongoingRegistrations, value); }
        }

        public ObservableRangeCollection<Registration> ApprovedHouseholdRegistrations
        {
            get { return _approvedRegistrations; }
            set { SetProperty(ref _approvedRegistrations, value); }
        }

        public ObservableRangeCollection<Registration> RejectedHouseholdRegistrations
        {
            get { return _rejectedRegistrations; }
            set { SetProperty(ref _rejectedRegistrations, value); }
        }

        public ObservableRangeCollection<Registration> DownloadedHouseholdRegistrations
        {
            get { return _downloadedRegistrations; }
            set { SetProperty(ref _downloadedRegistrations, value); }
        }

        public ObservableRangeCollection<Registration> CompletedHouseholdRegistrations
        {
            get { return _completedRegistrations; }
            set { SetProperty(ref _completedRegistrations, value); }
        }

        public async Task<ObservableCollection<Registration>> GetCompleteRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration");
            var hh = new ObservableCollection<Registration>();
            var TypeId = 1;
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", hhitem.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }

                if (hhitem.StatusId == awaitingreview.Id && hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }


        public async Task<ObservableCollection<Registration>> GetOngoingRegistrations(int enumeratorId =0)
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            var enumeratorHouseholds = (enumeratorId == 0)? items.ToList() : items.Where(x => x.EnumeratorId == enumeratorId).ToList();
            var hh = new ObservableCollection<Registration>();
            OngoingRegistration = hh.Count();
            var TypeId = 1;
            foreach (var item in enumeratorHouseholds)
            {
                var hhitem = item;
                hhitem.Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", hhitem.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                if (hhitem.StatusId == awaitingreview.Id && hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }


        public async Task<ObservableCollection<Registration>> GetRejectedRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var incorrectrejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
            var incompleterejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration");
            var households = items.Where(x => x.StatusId == rejected.Id || x.StatusId == incorrectrejected.Id || x.StatusId == incompleterejected.Id).ToList();
            var hh = new ObservableCollection<Registration>();
            var TypeId = 1;
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", hhitem.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                if (hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public async Task<ObservableCollection<Registration>> GetApprovedRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
            var items = await App.Database.GetTableRowsPagedAsync<Registration>( "Registration", "StatusId",approved.Id.ToString(), 0,100);
            var hh = new ObservableCollection<Registration>();
            var TypeId = 1;
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", hhitem.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                if (hhitem.StatusId == approved.Id && hhitem.TypeId == TypeId)
                    hh.Add(hhitem);
            }
            return hh;
        }
        public async Task<ObservableCollection<Registration>> GetDownloadedRegistrations()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var awaitingreview = await  App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in items)
            {
                var hhitem = (Registration)item;
                hhitem.Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "Id", hhitem.EnumeratorId.ToString());
                hhitem.Community = await App.Database.GetTableRowAsync<Community>("Community", "Id", hhitem.CommunityId.ToString());
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                 var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                hh.Add(hhitem);
            }
            return hh;
        }

        [RelayCommand]
        private async Task LoadNewHouseHold()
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


        private Registration selectedPendingRegistration;

        public Registration SelectedPendingRegistration
        {
            get { return selectedPendingRegistration; }
            set
            {
                selectedPendingRegistration = value;
                OnPropertyChanged();
                if (selectedPendingRegistration == null)
                    return;

                OnSelectedReg(value);

                SelectedPendingRegistration = null;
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


        private Registration selectedApprovedRegistration;

        public Registration SelectedApprovedRegistration
        {
            get { return selectedApprovedRegistration; }
            set
            {
                selectedApprovedRegistration = value;
                OnPropertyChanged();
                if (selectedApprovedRegistration == null)
                    return;

                OnSelectedReg(value);

                SelectedApprovedRegistration = null;
            }
        }


        private async void OnSelectedRegistrationPreview(Registration item)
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

        private Registration enumselectedRejectedRegistration;

        public Registration EnumSelectedRejectedRegistration
        {
            get { return enumselectedRejectedRegistration; }
            set
            {
                enumselectedRejectedRegistration = value;
                OnPropertyChanged();
                if (enumselectedRejectedRegistration == null)
                    return;

                OnEnumSelectedReg(value);

                EnumSelectedRejectedRegistration = null;
            }
        }


        private async void OnEnumSelectedReg(Registration item)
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


        private async void OnSelectedReg(Registration item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"./{nameof(SupervisorRegistrationDetailPage)}?{nameof(SupervisorRegistrationDetailPage.RegistrationId)}={item.Id}");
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


        private Registration enumselectedApprovedRegistration;

        public Registration EnumSelectedApprovedRegistration
        {
            get { return enumselectedApprovedRegistration; }
            set
            {
                enumselectedApprovedRegistration = value;
                OnPropertyChanged();
                if (enumselectedApprovedRegistration == null)
                    return;

                OnEnumApprovedSelectedReg(value);

                EnumSelectedApprovedRegistration = null;
            }
        }


        private async void OnEnumApprovedSelectedReg(Registration item)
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