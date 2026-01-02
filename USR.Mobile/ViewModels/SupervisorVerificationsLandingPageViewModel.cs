using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public partial class SupervisorVerificationsLandingPageViewModel : LocalBaseViewModel
    {
        private static int verificationpageCount;

        private static int reviewverificationpageCount;

        private static int completeverificationpageCount;

        private static int rejectedverificationpageCount;

        private static int reassignedverificationpageCount;

        private static int ongoingpageCount;

        private static int assignedpageCount;
        public SupervisorVerificationsLandingPageViewModel()
        {
            ongoingpageCount = GetTotalOngoingRegistrationsList();

            verificationpageCount = GetTotalVerificationVisitsRegistrationsList();

            completeverificationpageCount = GetTotalCompleteVerificationVisitsRegistrationsList();

            reviewverificationpageCount = GetTotalUnderwentVerificationVisitsRegistrationsList();

            rejectedverificationpageCount = GetTotalRejectedVerificationVisitsRegistrationsList();

            reassignedverificationpageCount = GetTotalReassignedVerificationVisitsRegistrationsList();

            assignedpageCount = GetTotalAssignedVerificationVisitsRegistrationsList();
        }
      
        public int GetTotalOngoingRegistrationsList()
        {
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString());
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                if (item.VerifiedHouseholdId != null && item.verified == true)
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
        public int GetEnumeratorTotalOngoingRegistrationsList()
        {
            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            var pendingreviewverifications = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id);
            var hh = new ObservableCollection<Registration>();
            foreach (var item in verificationitems)
            {
                if (item.VerifiedHouseholdId != null)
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

            var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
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
            var items = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", verificationvisists.Id.ToString()).Where(c => c.Reassigned == true).ToList();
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
            var verificationitems = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", pendingreviewverifications.Id.ToString()).Where(c => c.EnumeratorId == logggedInEnumerator.Id);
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

        [RelayCommand]
        private async Task LoadCleanListVerifications()
        {
            try
            {
                await Shell.Current.GoToAsync($"/{nameof(SupervisorVerificationsVisitsListPage)}?{nameof(SupervisorVerificationsVisitsListPage)}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }


        [RelayCommand]
        private async Task LoadReassignedVerifications()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorReassignedVerificationVisitsListPage)}?{nameof(SupervisorReassignedVerificationVisitsListPage)}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }



        [RelayCommand]
        private async Task LoadPendingVerificationsVisits()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorPendingReviewsVerificationsListPage)}?{nameof(SupervisorPendingReviewsVerificationsListPage)}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }




        [RelayCommand]
        private async Task LoadApprovedVerificationsVisits()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorApprovedVerificationVisitsListPage)}?{nameof(SupervisorApprovedVerificationVisitsListPage)}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }
    }
}

