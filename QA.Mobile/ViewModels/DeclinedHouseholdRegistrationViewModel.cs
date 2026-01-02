using Acr.UserDialogs;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Converters;
using QA.Mobile.Database;
using QA.Mobile.Interface;
using QA.Mobile.Models;
using QA.Mobile.Services;
using QA.Mobile.Translations;
using QA.Mobile.ViewModels.DataDownload;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;
using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;
using static Android.Telecom.Call;
using static Android.Telephony.CarrierConfigManager;

namespace QA.Mobile.ViewModels
{
    public partial class DeclinedHouseholdRegistrationViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<Community> Communities = new();

        public ObservableRangeCollection<SystemCodeDetail> DeclinedReasons = new();

        private readonly FingerPrintService _fingerPrintService;

        private readonly IApi _api;

        public DeclinedHouseholdRegistrationViewModel(int? RegistrationId)
        {
            _api = ApiService.Instance;

            _fingerPrintService = new FingerPrintService();

            var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString()).FirstOrDefault();
            DeclinedRegistration = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "ThirdPartySampleDetailId", RegistrationId.ToString()).FirstOrDefault();

            if (DeclinedRegistration == null)
            {
                DeclinedRegistration = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "Id", RegistrationId.ToString()).FirstOrDefault();
                
                if (DeclinedRegistration == null)
                {
                    if (Enumerator != null)
                    {
                        DeclinedRegistration = new DeclinedRegistration
                        {
                            ThirdPartySampleDetailId = Convert.ToInt32(RegistrationId),
                            EnumeratorId = Enumerator.Id,
                        };
                    }
                }
            }

            var communities = App.Database.GetTableRows<Community>("Community");
            foreach (var community in communities)
            {
                LoadedCommunities.Add(community);
            }

            var declinedreasons = App.Database.SystemCodeDetailsGetByCode("DeclinedReasons");
            foreach (var reason in declinedreasons)
            {
                LoadedDeclinedReasons.Add(reason);
            }

            if (DeclinedRegistration != null )
            {
                SelectedCommunity = LoadedCommunities.FirstOrDefault(x => x.Id == DeclinedRegistration.CommunityId) ?? null;
                SelectedDeclinedReason = LoadedDeclinedReasons.FirstOrDefault(x => x.Id == DeclinedRegistration.DeclineReasonId) ?? null;
            }
        }

        private Community _selectedCommunity;
        public Community SelectedCommunity
        {
            get => _selectedCommunity;
            set
            {
                if (this._selectedCommunity == value) return;
                this._selectedCommunity = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedDeclinedReason;
        public SystemCodeDetail SelectedDeclinedReason
        {
            get => _selectedDeclinedReason;
            set
            {
                if (this._selectedDeclinedReason == value) return;
                this._selectedDeclinedReason = value;
                this.OnPropertyChanged();
            }
        }

        private string _filterName;
        public string FilterName
        {
            get { return _filterName; }
            set
            {
                _filterName = value;
                OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<Community> LoadedCommunities
        {
            get => Communities;
            set => SetProperty(ref Communities, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDeclinedReasons
        {
            get => DeclinedReasons;
            set => SetProperty(ref DeclinedReasons, value);
        }

        public DeclinedRegistration DeclinedRegistration { get; set; }




        [RelayCommand]
        public async Task SubmitDeclinedHousehold()
        {
            try
            {
                var reg = this.DeclinedRegistration;
                var pendingReview = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
                var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());

                // Show loading while GPS is being fetched
                UserDialogs.Instance.ShowLoading("Detecting GPS...", MaskType.Black);


                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(60));
                var location = await Geolocation.GetLocationAsync(request, new CancellationTokenSource(TimeSpan.FromSeconds(25)).Token);

                // Always hide loading when done
                UserDialogs.Instance.HideLoading();

                if (location == null)
                {
                    await App.Current.MainPage.DisplayAlert("Location Error", "Unable to fetch location. Ensure location services are enabled.", "OK");
                    return;
                }

                if (location.IsFromMockProvider)
                {
                    await App.Current.MainPage.DisplayAlert(Constants.LocationMockError, AppResources.LocationPermissionDescription, AppResources.OK);
                    return;
                }
                if (!string.IsNullOrEmpty(reg.PhoneNumber))
                {
                    var digitalPhone = $"252{reg.PhoneNumber}";
                    reg.PhoneNumber = digitalPhone;
                }


                if (SelectedCommunity != null)
                {
                    reg.CommunityId = SelectedCommunity.Id;
                }
                else
                {
                    UserDialogs.Instance.HideLoading();
                    UserDialogs.Instance.HideLoading();
                    await App.Current.MainPage.DisplayAlert(title: "Please Select Community!!", message: "You must select a community to proceed.", "OK");
                    return;

                }

                if (SelectedDeclinedReason != null)
                {
                    reg.DeclineReasonId = SelectedDeclinedReason.Id;
                }
                else
                {
                    UserDialogs.Instance.HideLoading();
                    UserDialogs.Instance.HideLoading();
                    await App.Current.MainPage.DisplayAlert(title: "Please Select Decline Reason!!", message: "You must select a reason for household declining registration.", "OK");
                    return;

                }

                if (DeclinedRegistration != null && DeclinedRegistration.Id < 1)
                {
                    reg.Id = 0;
                    reg.EnumerationAreaId = logggedInEnumerator.EnumerationAreaId;
                    reg.GpsLatitude = Convert.ToString(location.Latitude);
                    reg.GpsLongitude = Convert.ToString(location.Longitude);
                    reg.GpsAltitude = Convert.ToString(location.Altitude);
                    reg.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                    reg.SurveyDate = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
                    reg.StatusId = pendingReview.Id;
                    await App.Database.CreateAsync(reg);


                    var enumeratorStatistics = App.Database.GetTableRow<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "HouseholdUniqueId", reg.UniqueId.ToString());
                    //Save Enumerator Statistics
                    if (enumeratorStatistics != null)
                    {
                        enumeratorStatistics.CreatedOn = DateTime.UtcNow;
                        enumeratorStatistics.DeclinedRegistration = true;
                        await App.Database.UpdateAsync(enumeratorStatistics);
                    }
                    else
                    {
                        enumeratorStatistics = new EnumeratorHouseholdsStatistic
                        {
                            EnumeratorId = logggedInEnumerator.Id,
                            EnumerationAreaId = logggedInEnumerator.EnumerationAreaId,
                            HouseholdUniqueId = reg.UniqueId,
                            DeclinedRegistration = true
                        };
                        await App.Database.CreateAsync(enumeratorStatistics);
                    }

                    await DeleteHouseholdRecord(reg);

                    var toast = Toast.Make("Declined Household Details Registered Successfully", CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(DeclinedHouseholdRegistrationsListPage)}", true);

                }
                else
                {
                    reg.EnumerationAreaId = logggedInEnumerator.EnumerationAreaId;
                    reg.GpsLatitude = Convert.ToString(location.Latitude);
                    reg.GpsLongitude = Convert.ToString(location.Longitude);
                    reg.GpsAltitude = Convert.ToString(location.Altitude);
                    reg.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                    reg.SurveyDate = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
                    await App.Database.UpdateAsync<DeclinedRegistration>(reg);


                    var enumeratorStatistics = App.Database.GetTableRow<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "HouseholdUniqueId", reg.UniqueId.ToString());
                    //Save Enumerator Statistics
                    if (enumeratorStatistics != null)
                    {
                        enumeratorStatistics.CreatedOn = DateTime.UtcNow;
                        enumeratorStatistics.DeclinedRegistration = true;
                        await App.Database.UpdateAsync(enumeratorStatistics);
                    }
                    else
                    {
                        enumeratorStatistics = new EnumeratorHouseholdsStatistic
                        {
                            EnumeratorId = logggedInEnumerator.Id,
                            EnumerationAreaId = logggedInEnumerator.EnumerationAreaId,
                            HouseholdUniqueId = reg.UniqueId,
                            DeclinedRegistration = true
                        };
                        await App.Database.CreateAsync(enumeratorStatistics);
                    }

                    await DeleteHouseholdRecord(reg);

                    var toast = Toast.Make("Declined Household Details Updated", CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(DeclinedHouseholdRegistrationsListPage)}", true);
                }
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please Try Again!!",
                    message: e.Message,
                    "OK"
                );

            }
        }

        [RelayCommand]
        private async Task ApproveHousehold()
        {
            try
            {

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.MarkedReadyToSync, AppResources.Proceed, AppResources.Cancel);
                if (confirm)
                {
                    // UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
                    IsBusy = true;
                    //var initResult = await _fingerPrintService.LaunchAsync();
                    //if (initResult.Success)
                    //{
                    //UserDialogs.Instance.HideLoading();
                    //UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                    //var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
                    //UserDialogs.Instance.HideLoading();
                    //if (captureResult.Success == true)
                    //{
                    //    UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

                    //if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                    //{
                    //    await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //    UserDialogs.Instance.HideLoading();
                    //    IsBusy = false;
                    //}

                    //if (captureResult.Area < 60 || captureResult.Area is null)
                    //{
                    //    await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                    //    UserDialogs.Instance.HideLoading();
                    //    IsBusy = false;
                    //}

                    //if (captureResult.Quality < 60 || captureResult.Quality is null)
                    //{
                    //    await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //    UserDialogs.Instance.HideLoading();
                    //    IsBusy = false;
                    //}


                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    var reg = this.DeclinedRegistration;
                    var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                    reg.StatusId = approved.Id;
                    await App.Database.UpdateAsync(reg);
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.Success,
                    message: "The Declined Household Registration has been Marked as Complete. This is Now Ready to Sync",
                    AppResources.OK);
                    await Shell.Current.GoToAsync($"../{nameof(SupervisorDeclinedHouseholdRegistrationListPage)}?{nameof(SupervisorDeclinedHouseholdRegistrationListPage.EnumeratoId)}={reg.EnumeratorId}", true);

                    //    }
                    //    else
                    //    {
                    //        await UserDialogs.Instance.AlertAsync(title: "Fingerprint Capture Error", message: $"There was an error capturing fingerprint\n {captureResult.Message}", okText: "OK");
                    //        UserDialogs.Instance.HideLoading();
                    //        IsBusy = false;
                    //    }
                    //}
                    //else
                    //{
                    //    await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                    //    UserDialogs.Instance.HideLoading();
                    //    await _fingerPrintService.ReleaseAsync();
                    //    IsBusy = false;
                    //}
                }
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.OK,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }

        [RelayCommand]
        private async Task DeleteHousehold()
        {
            try
            {
                if (IsBusy)
                    return;

                IsBusy = true;

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.CannotbeReversed, AppResources.Delete, AppResources.Cancel);

                if (confirm)
                {
                    var declinedHousehold = App.Database.GetTableRow<DeclinedRegistration>("DeclinedRegistration", "Id", DeclinedRegistration.Id.ToString());

                    await App.Database.DeleteAsync(declinedHousehold);

                    var enumeratorStatistics = App.Database.GetTableRow<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "EnumeratorId", declinedHousehold.UniqueId.ToString());
                    if (enumeratorStatistics != null)
                    {
                        await App.Database.DeleteAsync(enumeratorStatistics);
                    }


                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationSuccessfull,
                    message: "Declined Household Deleted Successfully",
                    AppResources.OK);
                    IsBusy = false;
                    await Shell.Current.GoToAsync($"../{nameof(DeclinedHouseholdRegistrationsListPage)}");
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: ex.Message,
                 AppResources.OK);
                IsBusy = false;
                return;
            }
        }

        [RelayCommand]
        private async Task LoadNewHouseHold()
        {
            try
            {
                //Check Working Hours
                var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                if (HasExceededNormalWorkingHours! != null && HasExceededNormalWorkingHours() && workinghours != null)
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                    return;
                }

                //check previous days data
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var households = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
                var previousdayhouseholds = households.Where(x => Convert.ToDateTime(x.SurveyDate) < DateTime.Today).ToList();
                if (previousdayhouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have Households pending submission to the supervisor. You cannot proceed with any household registration untill you share data with the supervisor. Total number of {previousdayhouseholds.Count} households are yet to be submitted to the Supervisor", "OK");
                    return;
                }
                await Shell.Current.GoToAsync($"{nameof(DeclinedRegistrationPage)}");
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


        [RelayCommand]
        private async Task SyncDownloadDeclinedRegistration()
        {
            var Name = string.Empty;

            if (!string.IsNullOrEmpty(FilterName))
            {
                Name = FilterName.ToUpper();

                try
                {
                    if (IsBusy)
                        return;

                    IsBusy = true;

                    try
                    {
                        var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName);

                        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                        {
                            await App.Current.MainPage.DisplayAlert(
                              title: AppResources.SyncFailed,
                              message: AppResources.OfflineText,
                              AppResources.OK);
                            return;
                        }

                        DeclinedRegistration result = new();

                        var model = new DeclinedHouseholdQuery
                        {
                            Name = Name,
                            EnumerationAreaId = Enumerator.EnumerationAreaId,
                        };

                        result = await _api.DownloadDeclinedRegistration(model, Settings.AccessToken);
                        if (result != null)
                        {
                            try
                            {
                                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");

                                var households = App.Database.GetTableRows<Registration>("Registration", "UniqueId", result.UniqueId.ToString()).Distinct().ToList();

                                if (households != null && households.Any())
                                {
                                    await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                                       message: AppResources.DataAlreadyExists,
                                      AppResources.OK);
                                    return;
                                }
                                else
                                {
                                    Registration registration = new Registration();
                                    registration.UniqueId = result.UniqueId;
                                    registration.CommunityId = result.CommunityId;
                                    registration.FirstName = result.FirstName;
                                    registration.MiddleName = result.MiddleName;
                                    registration.LastName = result.LastName;
                                    registration.OtherNames = result.OtherNames;
                                    registration.PhoneNumber = result.PhoneNumber;
                                    await App.Database.AddOrUpdateAsync(registration);

                                }

                            }
                            catch (Exception ex)
                            {
                                await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                                   message: AppResources.ErrorOccured + ex.Message,
                                  AppResources.OK);
                                IsBusy = false;
                                return;
                            }

                            await App.Current.MainPage.DisplayAlert(
                              title: AppResources.Success,
                              message: "Declined Household Registration has been successfully downloaded for Updates",
                              AppResources.OK);
                            await Shell.Current.GoToAsync($"/{nameof(DeclinedHouseholdRegistrationsListPage)}");
                            IsBusy = false;
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(
                              title: "Missing Declined Household Data",
                              message: "Full Household Registration Details Could not be found. Kindly try Again with the Correct SRN/Phone Number",
                              AppResources.OK);
                            IsBusy = false;
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.ErrorOccured,
                          message: ex.Message,
                          AppResources.OK);
                        IsBusy = false;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.UnabletoSync,
                      message: AppResources.SyncFailedDescription + ex.Message,
                      AppResources.OK);
                    IsBusy = false;
                    return;
                }

                finally
                {
                    IsBusy = false;
                    await Task.FromResult(0);
                }
            }
            else
            {
                await App.Current.MainPage.DisplayAlert(
                  title: AppResources.UnabletoSync,
                  message: "The Household Declined Name  cannot be Empty ",
                  AppResources.OK);
                IsBusy = false;
                return;

            }
        }

        public async Task DeleteHouseholdRecord(DeclinedRegistration registration)
        {
            var household = App.Database.GetTableRows<Registration>("Registration", "ThirdPartySampleDetailId", registration.ThirdPartySampleDetailId.ToString()).FirstOrDefault();
            if (household != null)
            {

                await App.Database.DeleteAsync(household);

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
    }
}