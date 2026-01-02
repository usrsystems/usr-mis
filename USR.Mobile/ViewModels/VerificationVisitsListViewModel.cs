
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using USR.Mobile.Translations;

namespace USR.Mobile.ViewModels
{
    public class VerificationVisitsListViewModel:LocalBaseViewModel
    {

        private ObservableRangeCollection<VerificationVisitHousehold> _verificationvisitsRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();

        private ObservableRangeCollection<Registration> _verificationcompletevisitsRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _verificationrejectedvisitsRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<VerificationVisitHousehold> _verificationreassignedvisitsRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();

        private ObservableRangeCollection<Registration> _underwentverificationvisitsRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<Registration> _ongoingRegistrations = new ObservableRangeCollection<Registration>();

        private ObservableRangeCollection<VerificationVisitHousehold> _verificationassignedvisitsRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
        
        private static int verificationpageCount;

        private static int reviewverificationpageCount;

        private static int completeverificationpageCount;

        private static int rejectedverificationpageCount;

        private static int reassignedverificationpageCount;

        private static int ongoingpageCount;

        private static int  assignedpageCount;

        public VerificationVisitsListViewModel(INavigation navigation) : base(navigation)
        {
            ongoingpageCount =(GetTotalOngoingRegistrationsList() / RecordOngoingPerPage)+ 1;
            LoadOngoingHouseholdsVerificationVisits();

            verificationpageCount = (GetTotalVerificationVisitsRegistrationsList() / RecordVerificationVisitsPerPage) + 1;
            LoadVerificationVisitsHouseholds();

            completeverificationpageCount = (GetTotalCompleteVerificationVisitsRegistrationsList() / RecordCompleteVerificationVisitsPerPage) + 1;
            LoadCompleteVerificationVisitsHouseholds();

            reviewverificationpageCount = (GetTotalUnderwentVerificationVisitsRegistrationsList() / RecordCompleteVerificationVisitsPerPage) + 1;
            LoadUnderWentVerificationVisitsHouseholds();

            rejectedverificationpageCount = (GetTotalRejectedVerificationVisitsRegistrationsList() / RecordRejectedVerificationVisitsPerPage) + 1;
            LoadRejectedVerificationVisitsHouseholds();

            reassignedverificationpageCount =(GetTotalReassignedVerificationVisitsRegistrationsList() / RecordReassginedVerificationVisitsPerPage) + 1;
            LoadReassignedVerificationVisitsHouseholds();

            assignedpageCount = (GetTotalAssignedVerificationVisitsRegistrationsList() / RecordAssginedVerificationVisitsPerPage) + 1;
            LoadReassignedVerificationVisitsHouseholds();
        }
        public void LoadVerificationVisitsHouseholds()
        {
            var loaded = GetVerificationVisitsRegistrations();
            VerificationVisitsHouseholdRegistrations.Clear();
            VerificationVisitsHouseholdRegistrations.AddRange(loaded);
        }
        public void LoadCompleteVerificationVisitsHouseholds()
        {
            var loaded = GetCompleteVerificationVisitsRegistrations();
            VerificationCompleteVisitsHouseholdRegistrations.Clear();
            VerificationCompleteVisitsHouseholdRegistrations.AddRange(loaded);
        }

        public void LoadOngoingHouseholdsVerificationVisits()
        {
            var loaded = GetOngoingRegistrations();
            OngoingHouseholdRegistrations.Clear();
            OngoingHouseholdRegistrations.AddRange(loaded);
        }
        public void LoadRejectedVerificationVisitsHouseholds()
        {
            var loaded = GetRejectedVerificationVisitsRegistrations();
            VerificationRejectedVisitsHouseholdRegistrations.Clear();
            VerificationRejectedVisitsHouseholdRegistrations.AddRange(loaded);
        }
        public void LoadReassignedVerificationVisitsHouseholds()
        {
            var loaded = GetReassignedVerificationVisitsRegistrations();
            VerificationReassignedVisitsHouseholdRegistrations.Clear();
            VerificationReassignedVisitsHouseholdRegistrations.AddRange(loaded);
        }

        public void LoadAssignedVerificationVisitsHouseholds()
        {
            var loaded = GetAssignedVerificationVisitsRegistrations();
            VerificationAssignedVisitsHouseholdRegistrations.Clear();
            VerificationAssignedVisitsHouseholdRegistrations.AddRange(loaded);
        }
        public void LoadUnderWentVerificationVisitsHouseholds()
        {
            var loaded = GetVerificationVisitsRegistrationsPendingReview();
            UnderwentVerificationVisitsHouseholdRegistrations.Clear();
            UnderwentVerificationVisitsHouseholdRegistrations.AddRange(loaded);;
        }
        public int GetTotalOngoingRegistrationsList()
        {
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                if (item.VerifiedHouseholdId != null && item.verified==true)
                {
                    var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                    if (households !=null && households.SurveyConsentedId == 0)
                    {
                        hh.Add(households);
                    }
                }

            }
            return hh.Count();
        }
        public int GetEnumeratorTotalOngoingRegistrationsList()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString()).Where(c=>c.EnumeratorId== logggedInEnumerator.Id);
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                if(item.VerifiedHouseholdId != null)
                {
                    var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                    if (households != null && households.SurveyConsentedId == 0)
                    {
                        hh.Add(households);
                    }
                }
                
            }
            return hh.Count();
        }
        public int GetTotalVerificationVisitsRegistrationsList()
        {
            
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS","Pending");
            var items = App.Database.GetTableRows("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }

        public int GetTotalCompleteVerificationVisitsRegistrationsList()
        {
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            var items = App.Database.GetTableRows("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalRejectedVerificationVisitsRegistrationsList()
        {
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "R");
            var items = App.Database.GetTableRows("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalReassignedVerificationVisitsRegistrationsList()
        {
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var items = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).Where(c=>c.Reassigned==true).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalAssignedVerificationVisitsRegistrationsList()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var items = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id).ToList();
            int totalhouseholds = items.Count();
            return totalhouseholds;
        }
        public int GetTotalUnderwentVerificationVisitsRegistrationsList()
        {
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                if (households != null && households.SurveyConsentedId > 0)
                {
                    hh.Add(households);
                }
            }
            return hh.Count();
        }
        public int GetEnumeratorTotalUnderwentVerificationVisitsRegistrationsList()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString()).Where(c=>c.EnumeratorId== logggedInEnumerator.Id);
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                if (households != null && households.SurveyConsentedId > 0)
                {
                    hh.Add(households);
                }
            }
            return hh.Count();
        }
        public ObservableCollection<Registration> GetOngoingRegistrations()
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
        public ObservableCollection<Registration> GetEnumeratorOngoingRegistrations()
        {

            var hh = new ObservableCollection<Registration>();
            try
            {
                var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", awaitingreview.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id);
                foreach (var item in verificationitems)
                {
                    if (item.VerifiedHouseholdId != null)
                    {
                        var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                        var hhitem = (Registration)households;
                        if (hhitem !=null && hhitem.SurveyConsentedId == 0 && hhitem.StatusId == awaitingreview.Id)
                        {
                            hh.Add(households);
                        }
                    }
                }

            }
            catch (Exception ex)
            {


            }
            return hh;

        }
        private ICommand forceRefreshAssignedVerificationCommand;

        public ICommand FilterAssignedVerificationRegistrationsCommand => forceRefreshAssignedVerificationCommand ?? (forceRefreshAssignedVerificationCommand = new Command(async () => await ExecuteForceRefreshAssignedVerificationCommandAsync()));

        private async Task ExecuteForceRefreshAssignedVerificationCommandAsync()
        {
            ExecuteAssignedVerificationVisitsgRegistrations();
        }
        private ICommand forceRefreshVerificationCommand;

        public ICommand FilterVerificationRegistrationsCommand => forceRefreshVerificationCommand ?? (forceRefreshVerificationCommand = new Command(async () => await ExecuteForceRefreshVerificationCommandAsync()));

        private async Task ExecuteForceRefreshVerificationCommandAsync()
        {
            ExecuteVerificationVisitsgRegistrations();
        }
        private ICommand forceRefreshReassignedVerificationCommand;

        public ICommand FilterReassignedVerificationRegistrationsCommand => forceRefreshReassignedVerificationCommand ?? (forceRefreshReassignedVerificationCommand = new Command(async () => await ExecuteForceRefreshReassignedVerificationCommandAsync()));
        private async Task ExecuteForceRefreshReassignedVerificationCommandAsync()
        {
            ExecuteReassignedVerificationVisitsgRegistrations();
        }
        private ICommand forceRefreshRejectedVerificationCommand;

        public ICommand FilterRejectedVerificationRegistrationsCommand => forceRefreshRejectedVerificationCommand ?? (forceRefreshRejectedVerificationCommand = new Command(async () => await ExecuteForceRefreshRejectedVerificationCommandAsync()));
        private async Task ExecuteForceRefreshRejectedVerificationCommandAsync()
        {
            ExecuteRejectedVerificationVisitsgRegistrations();
        }
        private ICommand forceRefreshUnderwentVerificationCommand;

        public ICommand FilterUnderwentVerificationRegistrationsCommand => forceRefreshUnderwentVerificationCommand ?? (forceRefreshUnderwentVerificationCommand = new Command(async () => await ExecuteForceRefreshUnderwentVerificationCommandAsync()));

        private async Task ExecuteForceRefreshUnderwentVerificationCommandAsync()
        {
            ExecuteUnderwentVerificationVisitsgRegistrations();
        }
        private ICommand forceRefreshCompleteVerificationCommand;

        public ICommand FilterCompleteVerificationRegistrationsCommand => forceRefreshCompleteVerificationCommand ?? (forceRefreshCompleteVerificationCommand = new Command(async () => await ExecuteForceRefreshCompleteVerificationCommandAsync()));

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
                OngoingHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                OngoingHouseholdRegistrations.ReplaceRange(GetOngoingRegistrations());
            }

            IsBusy = false;
        }
        private async Task ExecuteForceRefreshCompleteVerificationCommandAsync()
        {
            ExecuteCompleteVerificationVisitsgRegistrations();
        }
        private void ExecuteCompleteVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterCompleteVerificationsParameter))
            {
                var loaded = GetCompleteVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterCompleteVerificationsParameter.ToLower()));
                VerificationCompleteVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                VerificationCompleteVisitsHouseholdRegistrations.ReplaceRange(GetCompleteVerificationVisitsRegistrations());
            }

            IsBusy = false;
        }
        private void ExecuteAssignedVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterAssignedVerificationsParameter))
            {
                var loaded = GetAssignedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationsParameter.ToLower()));
                VerificationAssignedVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                VerificationAssignedVisitsHouseholdRegistrations.ReplaceRange(GetAssignedVerificationVisitsRegistrations());
            }

            IsBusy = false;
        }
        private void ExecuteVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterVerificationsParameter))
            {
                var loaded = GetVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterVerificationsParameter.ToLower()));
                VerificationVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                VerificationVisitsHouseholdRegistrations.ReplaceRange(GetVerificationVisitsRegistrations());
            }

            IsBusy = false;
        }

        private void ExecuteReassignedVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterReassignedVerificationsParameter))
            {
                var loaded = GetReassignedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterReassignedVerificationsParameter.ToLower()));
                VerificationReassignedVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                VerificationReassignedVisitsHouseholdRegistrations.ReplaceRange(GetReassignedVerificationVisitsRegistrations());
            }

            IsBusy = false;
        }
        private void ExecuteRejectedVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterRejectedVerificationsParameter))
            {
                var loaded = GetRejectedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRejectedVerificationsParameter.ToLower()));
                VerificationRejectedVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                VerificationRejectedVisitsHouseholdRegistrations.ReplaceRange(GetRejectedVerificationVisitsRegistrations());
            }

            IsBusy = false;
        }
        private void ExecuteUnderwentVerificationVisitsgRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterUnderwentVerificationsParameter))
            {
                var loaded = GetVerificationVisitsRegistrationsPendingReview().Where(x => x.Haystack.ToLower().Contains(FilterUnderwentVerificationsParameter.ToLower()));
                UnderwentVerificationVisitsHouseholdRegistrations.ReplaceRange(loaded);
            }
            else
            {
                UnderwentVerificationVisitsHouseholdRegistrations.ReplaceRange(GetVerificationVisitsRegistrationsPendingReview());
            }

            IsBusy = false;
        }
        private string _filterAssignedVerificationsParameter;

        public string FilterAssignedVerificationsParameter
        {
            get { return _filterAssignedVerificationsParameter; }
            set
            {
                _filterAssignedVerificationsParameter = value;
                FilterVerificationVisitsRegistrationList();
                OnPropertyChanged();
            }
        }
        private string _filterVerificationsParameter;

        public string FilterVerificationsParameter
        {
            get { return _filterVerificationsParameter; }
            set
            {
                _filterVerificationsParameter = value;
                FilterVerificationVisitsRegistrationList();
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
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList(); ;
                        OngoingHouseholdRegistrations.Clear();
                        OngoingHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetOngoingRegistrations();
                OngoingHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                OngoingHouseholdRegistrations.AddRange(loaded);
            }
        }
        private string _filterassignedVerificationsParameter;

        public string FilterReassignedVerificationsParameter
        {
            get { return _filterassignedVerificationsParameter; }
            set
            {
                _filterassignedVerificationsParameter = value;
                FilterReassignedVerificationVisitsRegistrationList();
                OnPropertyChanged();
            }
        }
        private string _filterUnderwentVerificationsParameter;

        public string FilterUnderwentVerificationsParameter
        {
            get { return _filterUnderwentVerificationsParameter; }
            set
            {
                _filterUnderwentVerificationsParameter = value;
                FilterVerificationVisitsRegistrationList();
                OnPropertyChanged();
            }
        }
        private string _filterCompleteVerificationsParameter;

        public string FilterCompleteVerificationsParameter
        {
            get { return _filterCompleteVerificationsParameter; }
            set
            {
                _filterCompleteVerificationsParameter = value;
                FilterCompleteVerificationVisitsRegistrationList();
                OnPropertyChanged();
            }
        }
        private string _filterRejectedVerificationsParameter;

        public string FilterRejectedVerificationsParameter
        {
            get { return _filterRejectedVerificationsParameter; }
            set
            {
                _filterRejectedVerificationsParameter = value;
                FilterRejectedVerificationVisitsRegistrationList();
                OnPropertyChanged();
            }
        }
        private void FilterCompleteVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterCompleteVerificationsParameter))
            {
                var parm = FilterCompleteVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterCompleteVerificationsParameter, out _))
                    {
                        var loaded = GetCompleteVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterCompleteVerificationsParameter.ToLower())).ToList();
                        VerificationCompleteVisitsHouseholdRegistrations.Clear();
                        VerificationCompleteVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetCompleteVerificationVisitsRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        VerificationCompleteVisitsHouseholdRegistrations.Clear();
                        VerificationCompleteVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetCompleteVerificationVisitsRegistrations();
                VerificationCompleteVisitsHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                VerificationCompleteVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterRejectedVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterRejectedVerificationsParameter))
            {
                var parm = FilterRejectedVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterRejectedVerificationsParameter, out _))
                    {
                        var loaded = GetRejectedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterRejectedVerificationsParameter.ToLower())).ToList();
                        VerificationRejectedVisitsHouseholdRegistrations.Clear();
                        VerificationRejectedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetRejectedVerificationVisitsRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        VerificationRejectedVisitsHouseholdRegistrations.Clear();
                        VerificationRejectedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetRejectedVerificationVisitsRegistrations();
                VerificationRejectedVisitsHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                VerificationRejectedVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterVerificationsParameter))
            {
                var parm = FilterVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterVerificationsParameter, out _))
                    {
                        var loaded = GetVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterVerificationsParameter.ToLower())).ToList();
                        VerificationVisitsHouseholdRegistrations.Clear();
                        VerificationVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetVerificationVisitsRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();

                        VerificationVisitsHouseholdRegistrations.Clear();
                        VerificationVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetVerificationVisitsRegistrations();
                VerificationVisitsHouseholdRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
                VerificationVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterReassignedVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterReassignedVerificationsParameter))
            {
                var parm = FilterReassignedVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterReassignedVerificationsParameter, out _))
                    {
                        var loaded = GetReassignedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterVerificationsParameter.ToLower())).ToList();
                        VerificationReassignedVisitsHouseholdRegistrations.Clear();
                        VerificationReassignedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetReassignedVerificationVisitsRegistrations().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        VerificationReassignedVisitsHouseholdRegistrations.Clear();
                        VerificationReassignedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetReassignedVerificationVisitsRegistrations();
                VerificationReassignedVisitsHouseholdRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
                VerificationReassignedVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterAssignedVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterAssignedVerificationsParameter))
            {
                var parm = FilterAssignedVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterAssignedVerificationsParameter, out _))
                    {
                        var loaded = GetAssignedVerificationVisitsRegistrations().Where(x => x.Haystack.ToLower().Contains(FilterAssignedVerificationsParameter.ToLower())).ToList();
                        VerificationAssignedVisitsHouseholdRegistrations.Clear();
                        VerificationAssignedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetAssignedVerificationVisitsRegistrations().Where(i =>
                                               i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        VerificationAssignedVisitsHouseholdRegistrations.Clear();
                        VerificationAssignedVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetAssignedVerificationVisitsRegistrations();
                VerificationAssignedVisitsHouseholdRegistrations = new ObservableRangeCollection<VerificationVisitHousehold>();
                VerificationAssignedVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private void FilterUnderwentVerificationVisitsRegistrationList()
        {
            if (!string.IsNullOrEmpty(FilterUnderwentVerificationsParameter))
            {
                var parm = FilterUnderwentVerificationsParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterUnderwentVerificationsParameter, out _))
                    {
                        var loaded = GetVerificationVisitsRegistrationsPendingReview().Where(x => x.Haystack.ToLower().Contains(FilterUnderwentVerificationsParameter.ToLower())).ToList();
                        UnderwentVerificationVisitsHouseholdRegistrations.Clear();
                        UnderwentVerificationVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetVerificationVisitsRegistrationsPendingReview().Where(i =>
                                              i.Srn.ToLower().Contains(parm)
                                            || i.Address.ToLower().Contains(parm)
                                            || i.PhoneNumber.Equals(parm)).ToList();
                        UnderwentVerificationVisitsHouseholdRegistrations.Clear();
                        UnderwentVerificationVisitsHouseholdRegistrations.AddRange(loaded);
                    }
                }
                catch (Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert(AppResources.Success, ex.ToString(), AppResources.OK);
                }
            }
            else
            {
                var loaded = GetVerificationVisitsRegistrationsPendingReview();
                UnderwentVerificationVisitsHouseholdRegistrations = new ObservableRangeCollection<Registration>();
                UnderwentVerificationVisitsHouseholdRegistrations.AddRange(loaded);
            }
        }
        private int _recordVerificationvisitsPerPage = 10;
        public int RecordVerificationVisitsPerPage
        {
            get => _recordVerificationvisitsPerPage;
            set => SetProperty(ref _recordVerificationvisitsPerPage, value);
        }

        private int _recordPerPage = 10;
        public int RecordPerPage
        {
            get => _recordPerPage;
            set => SetProperty(ref _recordPerPage, value);
        }

        private int _ongoingpage = 1;
        public int OngoingPage
        {
            get => _ongoingpage;
            set => SetProperty(ref _ongoingpage, value);
        }

        private int _recordOngoingPerPage = 10;
        public int RecordOngoingPerPage
        {
            get => _recordOngoingPerPage;
            set => SetProperty(ref _recordOngoingPerPage, value);
        }
        private int _recordVerificationUnderwentPerPage = 10;
        public int RecordVerificationUnderWentPerPage
        {
            get => _recordVerificationUnderwentPerPage;
            set => SetProperty(ref _recordVerificationUnderwentPerPage, value);
        }
        private int _recordcompleteVerificationvisitsPerPage = 10;
        public int RecordCompleteVerificationVisitsPerPage
        {
            get => _recordcompleteVerificationvisitsPerPage;
            set => SetProperty(ref _recordcompleteVerificationvisitsPerPage, value);
        }

        private int _recordrejectedVerificationvisitsPerPage = 10;
        public int RecordRejectedVerificationVisitsPerPage
        {
            get => _recordrejectedVerificationvisitsPerPage;
            set => SetProperty(ref _recordrejectedVerificationvisitsPerPage, value);
        }
        private int _recordreassginedVerificationvisitsPerPage = 10;
        public int RecordReassginedVerificationVisitsPerPage
        {
            get => _recordreassginedVerificationvisitsPerPage;
            set => SetProperty(ref _recordreassginedVerificationvisitsPerPage, value);
        }

        private int _recordassginedVerificationvisitsPerPage = 10;
        public int RecordAssginedVerificationVisitsPerPage
        {
            get => _recordassginedVerificationvisitsPerPage;
            set => SetProperty(ref _recordassginedVerificationvisitsPerPage, value);
        }
        private string _rejectedverificationpaginationText;

        public string RejectedVerificationPaginationText
        {
            get => _rejectedverificationpaginationText;
            set => SetProperty(ref _rejectedverificationpaginationText, value);
        }
        private string _reassignedverificationpaginationText;

        public string ReassignedVerificationPaginationText
        {
            get => _reassignedverificationpaginationText;
            set => SetProperty(ref _reassignedverificationpaginationText, value);
        }
        private string _assignedverificationpaginationText;

        public string AssignedVerificationPaginationText
        {
            get => _assignedverificationpaginationText;
            set => SetProperty(ref _assignedverificationpaginationText, value);
        }
        private string _verificationpaginationText;

        public string VerificationPaginationText
        {
            get => _verificationpaginationText;
            set => SetProperty(ref _verificationpaginationText, value);
        }

        private string _underwentverificationpaginationText;

        public string UnderwentVerificationPaginationText
        {
            get => _underwentverificationpaginationText;
            set => SetProperty(ref _underwentverificationpaginationText, value);
        }
        private string _ongoingpaginationText;

        public string OngoingPaginationText
        {
            get => _ongoingpaginationText;
            set => SetProperty(ref _ongoingpaginationText, value);
        }
        private string _verificationcompletepaginationText;

        public string VerificationCompletePaginationText
        {
            get => _verificationcompletepaginationText;
            set => SetProperty(ref _verificationcompletepaginationText, value);
        }
        private int _visitpage = 1;

        public int VisitPage
        {
            get => _visitpage;
            set => SetProperty(ref _visitpage, value);
        }
        private int _visitrejectedpage = 1;

        public int VisitRejectedPage
        {
            get => _visitrejectedpage;
            set => SetProperty(ref _visitrejectedpage, value);
        }
        private int _visitreassignedpage = 1;

        public int VisitReassginedPage
        {
            get => _visitreassignedpage;
            set => SetProperty(ref _visitreassignedpage, value);
        }

        private int _visitrassignedpage = 1;

        public int VisitAssginedPage
        {
            get => _visitrassignedpage;
            set => SetProperty(ref _visitrassignedpage, value);
        }
        private int _visitcompletepage = 1;

        public int VisitCompletePage
        {
            get => _visitcompletepage;
            set => SetProperty(ref _visitcompletepage, value);
        }
        private int _visitunderwentpage = 1;
        public int VisitUndewentPage
        {
            get => _visitunderwentpage;
            set => SetProperty(ref _visitunderwentpage, value);
        }
        public ObservableRangeCollection<VerificationVisitHousehold> VerificationVisitsHouseholdRegistrations
        {
            get { return _verificationvisitsRegistrations; }
            set { SetProperty(ref _verificationvisitsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> VerificationCompleteVisitsHouseholdRegistrations
        {
            get { return _verificationcompletevisitsRegistrations; }
            set { SetProperty(ref _verificationcompletevisitsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> VerificationRejectedVisitsHouseholdRegistrations
        {
            get { return _verificationrejectedvisitsRegistrations; }
            set { SetProperty(ref _verificationrejectedvisitsRegistrations, value); }
        }
        public ObservableRangeCollection<VerificationVisitHousehold> VerificationReassignedVisitsHouseholdRegistrations
        {
            get { return _verificationreassignedvisitsRegistrations; }
            set { SetProperty(ref _verificationreassignedvisitsRegistrations, value); }
        }
        public ObservableRangeCollection<VerificationVisitHousehold> VerificationAssignedVisitsHouseholdRegistrations
        {
            get { return _verificationassignedvisitsRegistrations; }
            set { SetProperty(ref _verificationassignedvisitsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> UnderwentVerificationVisitsHouseholdRegistrations
        {
            get { return _underwentverificationvisitsRegistrations; }
            set { SetProperty(ref _underwentverificationvisitsRegistrations, value); }
        }
        public ObservableRangeCollection<Registration> OngoingHouseholdRegistrations
        {
            get { return _ongoingRegistrations; }
            set { SetProperty(ref _ongoingRegistrations, value); }
        }
        public ObservableCollection<VerificationVisitHousehold> GetVerificationVisitsRegistrations()
        {
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS","Pending");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString()).Where(c => c.Reassigned == false).ToList();
            var hh = new ObservableCollection<VerificationVisitHousehold>();
            foreach (var item in verificationitems)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                hh.Add(item);
            }
            return hh;
        }
        public ObservableCollection<Registration> GetRejectedVerificationVisitsRegistrations()
        {
            var rejectedverifications = App.Database.SystemCodeDetailGetByCode("HRS", "R");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", rejectedverifications.Id.ToString());
            var TypeId = 2;
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                if (households != null && households.StatusId == rejectedverifications.Id && households.TypeId== TypeId)
                {
                    households.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                    hh.Add(households);
                }
            }
            return hh;
        }
        public ObservableCollection<VerificationVisitHousehold> GetReassignedVerificationVisitsRegistrations()
        {
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString()).Where(c=>c.Reassigned==true).ToList();
            var hh = new ObservableCollection<VerificationVisitHousehold>();
            foreach (var item in verificationitems)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                hh.Add(item);
             
            }
            return hh;
        }
        public ObservableCollection<VerificationVisitHousehold> GetAssignedVerificationVisitsRegistrations()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id).ToList();
            var hh = new ObservableCollection<VerificationVisitHousehold>();
            foreach (var item in verificationitems)
            {
                hh.Add(item);
            }
            return hh;
        }
        public ObservableCollection<Registration> GetVerificationVisitsRegistrationsPendingReview()
        {
            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingverifications.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            var TypeId = 2;
            foreach (var item in verificationitems)
            {
                var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                if (households != null  && households.SurveyConsentedId > 0 && households.StatusId==pendingverifications.Id &&households.TypeId== TypeId)
                {
                    households.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                    hh.Add(households);
                }
            }
            return hh;
        }
        public ObservableCollection<Registration> GetCompleteVerificationVisitsRegistrations()
        {
            var approvedverifications = App.Database.SystemCodeDetailGetByCode("HRS", "A");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", approvedverifications.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            var TypeId = 2;
            foreach (var item in verificationitems)
            {
                var households = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());
                if (households!= null && households.StatusId == approvedverifications.Id && households.TypeId== TypeId)
                {
                    households.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                    hh.Add(households);
                }
            }
            return hh;
        }
      
        private Registration selectedHouseholdUnderwentVisit;

        public Registration SelectedHouseholdUnderwentVisit
        {
            get { return selectedHouseholdUnderwentVisit; }
            set
            {
                selectedHouseholdUnderwentVisit = value;
                OnPropertyChanged();
                if (selectedHouseholdUnderwentVisit == null)
                    return;

                OnSelectedHouseholdVisit(value);

                SelectedHouseholdUnderwentVisit = null;
            }
        }
        private async void OnSelectedHouseholdVisit(Registration item)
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
                if (item.VerifiedHouseholdId !=null)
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

    }
}
