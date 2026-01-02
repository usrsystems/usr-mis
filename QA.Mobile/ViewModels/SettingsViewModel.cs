using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Interface;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Location = QA.Mobile.Database.Location;
using Newtonsoft.Json;

using static QA.Mobile.Extensions.EasyMd5;
using QA.Mobile.Translations;
using MvvmHelpers;
using CommunityToolkit.Mvvm.Input;
using QA.Mobile.ViewModels.DataDownload;
using QA.Mobile.Views;
using Kotlin.Jvm.Internal;

namespace QA.Mobile.ViewModels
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
            if (Enumerator != null)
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

        public new District AssignedDistrict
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
                var pendingregistration = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
                var localdata = App.Database.GetTableRows<Registration>("Registration").Where(c => c.TypeId == 1 && c.SurveyConsentedId == 0 && c.StatusId == pendingregistration.Id).ToList();
                var pendingsamples = localdata.Where(x => x.RegistrationStartTime == null).ToList();
                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, "Are you sure you want to delete all the samples that are yet to be completed?", AppResources.Delete, AppResources.Cancel);
                if (confirm)
                {
                    if (pendingsamples != null && pendingsamples.Any())
                    {
                        foreach (var household in pendingsamples)
                        {
                            await App.Database.DeleteAsync(household);

                            var statistics = await App.Database.GetTableRowAsync<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "ThirdPartySampleDetailId", household.ThirdPartySampleDetailId.ToString());
                            if(statistics != null)
                            {
                              await App.Database.DeleteAsync(statistics);
                            }

                            var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                            if (householdAssetReg != null)
                            {
                                foreach (var subItem2 in householdAssetReg)
                                {
                                    await App.Database.DeleteAsync(subItem2);
                                }
                            }

                            var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                            if (householdIncomeReg != null)
                            {
                                foreach (var subItem3 in householdIncomeReg)
                                {
                                    await App.Database.DeleteAsync(subItem3);
                                }
                            }

                            var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                            if (householdMonthsAwayReg != null)
                            {
                                foreach (var subItem4 in householdMonthsAwayReg)
                                {
                                    await App.Database.DeleteAsync(subItem4);
                                }
                            }

                            var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                            if (householdService != null)
                            {
                                foreach (var subItem5 in householdService)
                                {
                                    await App.Database.DeleteAsync(subItem5);
                                }
                            }

                            var householdapprovals = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", household.Id.ToString());
                            if (householdapprovals != null)
                            {
                                foreach (var approval in householdapprovals)
                                {
                                    await App.Database.DeleteAsync(approval);
                                }
                            }


                            var householdrandomquestions = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString());
                            if (householdrandomquestions != null)
                            {
                                foreach (var random in householdrandomquestions)
                                {
                                    await App.Database.DeleteAsync(random);
                                }
                            }

                            var respondentfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                            if (respondentfingers != null)
                            {
                                foreach (var finger in respondentfingers)
                                {
                                    await App.Database.DeleteAsync(finger);
                                }
                            }

                            var respondentmissingfingers = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString());
                            if (respondentmissingfingers != null)
                            {
                                foreach (var finger in respondentmissingfingers)
                                {
                                    await App.Database.DeleteAsync(finger);
                                }
                            }


                            var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                            if (householdMembers != null)
                            {
                                foreach (var subItem6 in householdMembers)
                                {
                                    await App.Database.DeleteAsync(subItem6);

                                    var allfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());
                                    if (allfingerprints != null)
                                    {
                                        foreach (var finger in allfingerprints)
                                        {
                                            await App.Database.DeleteAsync(finger);
                                        }
                                    }

                                    var allmissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());
                                    if (allmissingfingerprints != null)
                                    {
                                        foreach (var finger in allmissingfingerprints)
                                        {
                                            await App.Database.DeleteAsync(finger);
                                        }
                                    }
                                }
                            }

                            var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                            if (householdXctics != null)
                            {
                                foreach (var subItem7 in householdXctics)
                                {
                                    await App.Database.DeleteAsync(subItem7);
                                }
                            }

                        }
                    }

                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.OperationSuccessful,
                     message: AppResources.HouseholdDeleted,
                     AppResources.OK);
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

                var confirm = await App.Current.MainPage.DisplayAlert("Please Confirm!", "Are you sure you want to delete all the samples that are yet to be completed?.\n This action CANNOT be reversed.", "Delete", "Cancel");

                if (confirm)
                {
                    var totalDel = await App.Database.DeleteAllHouseholdsDataAsync();

                    var msg = totalDel > 0 ? "All sample records have been successfully deleted from your device." : "No households found for deletion. Operation terminated.";

                    await App.Current.MainPage.DisplayAlert(
                       title: "Operation Completed!",
                       message: msg,
                       "OK");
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