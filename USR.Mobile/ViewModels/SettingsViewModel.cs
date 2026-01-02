using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Location = USR.Mobile.Database.Location;
using Newtonsoft.Json;

using static USR.Mobile.Extensions.EasyMd5;
using USR.Mobile.Translations;
using MvvmHelpers;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;
using Kotlin.Jvm.Internal;

namespace USR.Mobile.ViewModels
{
    public partial class SettingsViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        public SettingsViewModel(IApi api)
        {
            _api = api;

            _email = Settings.Current.Email;

            SyncedDownloadListingTime = Settings.Current.LastSyncDown;

            IsBusyListing = false;

            SyncDownListingText = AppResources.DownloadDataFromtheServer;


            SetDefaultsAsync();
        }

        public async void SetDefaultsAsync()
        {
            Enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());
            if(Enumerator != null)
            {
                AssignedDistrict = (District)App.Database.GetTableRow("District", "Id", Enumerator.DistrictId.ToString());
            }
        }

        public ObservableRangeCollection<Location> UserLocations { get; } = new ObservableRangeCollection<Location>();

        private Enumerator _enumerator;

        public Enumerator Enumerator
        {
            get => _enumerator;
            set => SetProperty(ref _enumerator, value);
        }


        private RegistrationCentres _assignedregistrationCentre;

        public new RegistrationCentres AssignedRegistrationCentre
        {
            get { return _assignedregistrationCentre; }
            set { SetProperty(ref _assignedregistrationCentre, value); }
        }

        private District _district;

        public new  District AssignedDistrict
        {
            get { return _district; }
            set { SetProperty(ref _district, value); }
        }

        private State _state;

        public State AssignedState
        {
            get { return _state; }
            set { SetProperty(ref _state, value); }
        }



        private string _messageListing;

        public string MessageListing
        {
            get { return _messageListing; }
            set { SetProperty(ref _messageListing, value); }
        }

        private string _email;

        public string Email
        {
            get { return _email; }
            set { SetProperty(ref _email, value); }
        }
        private string _registrationCentre;

        public string RegistrationCentre
        {
            get { return _registrationCentre; }
            set { SetProperty(ref _registrationCentre, value); }
        }
        private string _syncDownListingText;

        public string SyncDownListingText
        {
            get { return _syncDownListingText; }
            set { SetProperty(ref _syncDownListingText, value); }
        }

        private bool _isBusyListing = false;

        public bool IsBusyListing
        {
            get
            {
                return _isBusyListing;
            }
            set
            {
                SetProperty(ref _isBusyListing, value);
            }
        }
        
        private DateTime _syncedDownloadListingTime;

        public DateTime SyncedDownloadListingTime
        {
            get { return _syncedDownloadListingTime; }
            set { SetProperty(ref _syncedDownloadListingTime, value); }
        }


        [RelayCommand]
        private async Task SyncDownSettings()
        {
            if (IsBusy)
                return;
            SyncDownListingText = "Downloading ...";
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                  await App.Current.MainPage.DisplayAlert(
                        title: "Sync Failed",
                        message: "Uh Oh, It looks like you have gone offline. Please check your internet connection to get the latest data and enable syncing data.",
                        "OK"
                    );
                    return;
                }

                IsBusyListing = true;
                IsBusy = true;

                SyncDownListingText = "Downloading Data";

                var enumeratorResult = await _api.GetInitialSetups(Enumerator.Id.ToString(), Settings.Current.AccessToken);

                if (enumeratorResult != null)
                {
                    foreach (var item in enumeratorResult.SystemCodes)
                        App.Database.AddOrUpdate(item);
                    foreach (var item in enumeratorResult.SystemCodeDetails)
                        App.Database.AddOrUpdate(item);

                    Settings.Current.LastSyncDown = DateTime.UtcNow;
                    Settings.Current.HasSyncedDataDownwards = true;
                    MessageListing = "Complete ... ...";

                  await App.Current.MainPage.DisplayAlert(
                    title: "Sync Complete",
                    message: "Sync has been Completed Successfully.",
                    "OK");

                    SyncedDownloadListingTime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
              await App.Current.MainPage.DisplayAlert(
                    title: "Unable to Sync",
                    message: "The Sync failed. Please try again later." + ex.Message,
                    "OK"
                );
            }
            finally
            {
                MessageListing = string.Empty;
                SyncDownListingText = "Download Household list Data From the Server";
                IsBusyListing = false;
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task DeleteHousehold()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");

                var localdata = App.Database.GetTableRows<Registration>("Registration").Where(c => c.TypeId == 1 && c.SurveyConsentedId != consented.Id && c.StatusId != approved.Id 
                || c.StatusId != rejected.Id || c.StatusId != awaitingreview.Id).ToList();

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.HouseholdMembersDelete, AppResources.Delete, AppResources.Cancel);
                if (confirm)
                {
                    if (localdata.Any())
                    {
                        foreach (var item in localdata)
                        {
                            App.Database.Delete(item);

                            var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                            var membersCount = members.Count();
                            if (membersCount > 0)
                            {
                                foreach (var member in members)
                                {
                                    //delete member
                                    App.Database.Delete(member);
                                }
                            }
                            var incomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", item.Id.ToString());
                            var incomesCount = incomes.Count();
                            if (incomesCount > 0)
                            {
                                foreach (var income in incomes)
                                {
                                    //delete member
                                    App.Database.Delete(income);
                                }
                            }
                            var assets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", item.Id.ToString());
                            var assetsCount = assets.Count();
                            if (assetsCount > 0)
                            {
                                foreach (var asset in assets)
                                {
                                    //delete member
                                    App.Database.Delete(asset);
                                }
                            }
                            var characteristrics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", item.Id.ToString());
                            var characteristricsCount = characteristrics.Count();
                            if (characteristricsCount > 0)
                            {
                                foreach (var characteristric in characteristrics)
                                {
                                    //delete member
                                    App.Database.Delete(characteristric);
                                }
                            }
                            var services = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", item.Id.ToString());
                            var servicesCount = services.Count();
                            if (servicesCount > 0)
                            {
                                foreach (var service in services)
                                {
                                    //delete member
                                    App.Database.Delete(service);
                                }
                            }

                            var VerificationVisitHousehold = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", item.Id.ToString());
                            var visitscount = VerificationVisitHousehold.Count();
                            if (visitscount > 0)
                            {
                                var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");

                                foreach (var visit in VerificationVisitHousehold)
                                {
                                    visit.VerifiedHouseholdId = 0;
                                    visit.StatusId = verificationvisists.Id;
                                    await App.Database.UpdateAsync(visit);
                                }
                            }
                        }
                    }
                
                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.OperationSuccessful,
                     message: AppResources.HouseholdDeleted,
                     AppResources.OK );
                    IsBusy = false;
                }
                IsBusy = false;
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                IsBusy = false;
                return;
            }
        }


        [RelayCommand]
        private async Task DeleteHouseholdData()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;

                var confirm = await App.Current.MainPage.DisplayAlert("Please Confirm!", "Are you sure you want to delete all household data under Household Registration and  Verification Visits from your mobile phone?.\n This action CANNOT be reversed.", "Delete", "Cancel");

                if (confirm)
                {
                    var totalDel = await App.Database.DeleteAllHouseholdsDataAsync();

                    var msg = totalDel > 0 ? "All household records have been successfully deleted from your device." : "No households found for deletion. Operation terminated.";

                     await App.Current.MainPage.DisplayAlert(
                        title: "Operation Completed!",
                        message: msg,
                        "OK" );
                }

                IsBusy = false;

                return;
            }
            catch (Exception e)
            {
              await App.Current.MainPage.DisplayAlert(
                title: "Failed!",
                message: e.Message,
                "OK");
                IsBusy = false;
                return;
            }
        }


        [RelayCommand]
        private async Task SyncDownloadNewAppVersion()
        {
            AppVersionResponse apiresponse = new();

            if (IsBusy)
                return;
            SyncDownListingText = "Downloading ...";
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: "Sync Failed",
                     message: "Uh Oh, It looks like you have gone offline. Please check your internet connection to get the latest data and enable syncing data.",
                      "OK");
                    return;
                }

                IsBusy = true;
                var currentAppVersion = AppInfo.VersionString;
                var serverAppVersion = await _api.GetAppVersion();
                if (!string.IsNullOrEmpty(serverAppVersion) && serverAppVersion != currentAppVersion)
                {
                    //apiresponse = await mobileCoreServices.DownloadAndInstallApk(serverAppVersion);
                    //if (apiresponse.Status == true)
                    //{

                    //    await Toast.Make("Mobile App Downloaded  and Updated... ...").Show();
                    //    IsBusy = false;
                    //}
                    //else
                    //{
                    //    await App.Current.MainPage.DisplayAlert(
                    //     title: "Unable to Update App Version",
                    //    message: $"The app update failed. Please try again later. {apiresponse.ErrorDescription.ToString()}",
                    //    "OK");
                    //    IsBusy = false;
                    //}
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: "Updated App Version",
                     message: $"You are on the latest App Version. {serverAppVersion}",
                     "OK");
                    IsBusy = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                  title: "Unable to Update App Version",
                message: $"The app update failed. Please try again later. {ex.Message.ToString()}",
                 "OK");
                IsBusy = false;
            }
        }
    }
}