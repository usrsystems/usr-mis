
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using static USR.Mobile.Extensions.EasyMd5;

namespace USR.Mobile.ViewModels
{
    public partial class SyncViewModel : LocalBaseViewModel
    {

        private string _email;

        public string Email
        {
            get { return _email; }
            set { SetProperty(ref _email, value); }
        }

        private string _password;

        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }

        private readonly IApi _api;


        public SyncViewModel(IApi api)
        {
            _api = api;

            _email = Settings.Current.Email;

            _password = Settings.Current.Password;

            SyncedDownloadListingTime = Settings.Current.LastSyncDown;

            SyncedUploadListingTime = Settings.Current.LastSync;

            IsBusyListing = false;

            SyncDownRegistrationText = AppResources.DownloadAllHouseholdData;

            SyncUpRegistrationText = AppResources.UploadAllHouseholdData;

            SyncDownVerificationVisitsRegistrationText = AppResources.DownloadAllVerificationVisits;

            SyncUpVerificationVisitsRegistrationText = AppResources.UploadAllVerificationVisits;

            SyncUpHouseholdRegistrationUpdatesText = AppResources.UploadHouseholdRegistrationUpdates;

        }

        private int _localListing;

        public int LocalListing
        {
            get { return _localListing; }
            set { SetProperty(ref _localListing, value); }
        }

        private DateTime _syncedUploadListingTime;

        public DateTime SyncedUploadListingTime
        {
            get { return _syncedUploadListingTime; }
            set { SetProperty(ref _syncedUploadListingTime, value); }
        }

        private DateTime _syncedDownloadListingTime;

        public DateTime SyncedDownloadListingTime
        {
            get { return _syncedDownloadListingTime; }
            set { SetProperty(ref _syncedDownloadListingTime, value); }
        }

        private string _syncUpListingText;

        public string SyncUpListingText
        {
            get { return _syncUpListingText; }
            set { SetProperty(ref _syncUpListingText, value); }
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

        private string _logListing;

        public string LogListing
        {
            get { return _logListing; }
            set { SetProperty(ref _logListing, value); }
        }

        private string _messageListing;

        public string MessageListing
        {
            get { return _messageListing; }
            set { SetProperty(ref _messageListing, value); }
        }
        private string _filterSerialNumber;

        public string FilterSerialNumber
        {
            get { return _filterSerialNumber; }
            set
            {
                _filterSerialNumber = value;
                OnPropertyChanged();
            }
        }
        private string _filterPhoneNumber;

        public string FilterPhoneNumber
        {
            get { return _filterPhoneNumber; }
            set
            {
                _filterPhoneNumber = value;
                OnPropertyChanged();
            }
        }
        private int _pageNumber = 1;

        public int PageNumber
        {
            get => _pageNumber;
            set => SetProperty(ref _pageNumber, value);
        }


        private int _pageSize = 1000;

        public int PageSize
        {
            get => _pageSize;
            set => SetProperty(ref _pageSize, value);
        }

        [RelayCommand]
        private async Task SyncDownloadRegistrationUpdates()
        {
            var SRN = string.Empty;

            var PhoneNumber = string.Empty;

            if (!string.IsNullOrEmpty(FilterSerialNumber) || !string.IsNullOrEmpty(FilterPhoneNumber))
            {
                if (FilterSerialNumber != null && FilterPhoneNumber != null)
                {
                    SRN = FilterSerialNumber.ToUpper();

                    PhoneNumber = FilterPhoneNumber.ToUpper();
                }
                if (FilterSerialNumber != null)
                {
                    SRN = FilterSerialNumber.ToUpper();
                }

                if (FilterPhoneNumber != null)
                {
                    PhoneNumber = FilterPhoneNumber.ToUpper();
                }
                try
                {
                    if (IsBusy)
                        return;

                    IsBusy = true;

                    RegistrationUploadDataResponse result = null;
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

                        var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());


                        var model = new HouseholdUpdatesQuery
                        {
                            Srn = SRN,
                            PhoneNumber = PhoneNumber,
                            EnumerationAreaId = enumerator.EnumerationAreaId,
                        };

                        result = await _api.UpdatesRegistrationListByCentre(model, Settings.Current.AccessToken);

                        if (result != null)
                        {
                            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                            try
                            {
                                if (result.Household != null)
                                {

                                    var households = App.Database.GetTableRows<Registration>("Registration", "Srn", result.Household.Srn.ToString()).Distinct().ToList();

                                    int NumberofMembers = result.Household.HouseholdMembers.Where(x => x.HouseholdId == result.Household.Id).Distinct().ToList().Count;

                                    if (households != null && households.Any())
                                    {
                                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                                           message: AppResources.DataAlreadyExists,
                                          AppResources.OK);
                                        return;
                                    }
                                    else
                                    {
                                        result.Household.TypeId = 3;
                                        result.Household.NumberOfHouseholdMembers = NumberofMembers;
                                        result.Household.SurveyConsentedId = 0;
                                        result.Household.StatusId = awaitingreview.Id;
                                        result.Household.EnumeratorId = Enumerator.Id;
                                        await App.Database.AddOrUpdateAsync(result.Household);

                                        if (result.Household.HouseholdCharacteristics != null)
                                        {
                                            await App.Database.AddOrUpdateAsync(result.Household.HouseholdCharacteristics);
                                        }

                                        if (result.Household.HouseholdAssets != null)
                                        {
                                            var HouseholdAssets = result.Household.HouseholdAssets.Where(z => z.HouseholdId == result.Household.Id).Distinct().ToList();

                                            foreach (var asset in HouseholdAssets)
                                            {
                                                await App.Database.AddOrUpdateAsync(asset);
                                            }
                                        }

                                        if (result.Household.HouseholdIncomes != null)
                                        {
                                            var HouseholdIncome = result.Household.HouseholdIncomes.Where(z => z.HouseholdId == result.Household.Id).Distinct().ToList();
                                            foreach (var income in HouseholdIncome)
                                            {
                                                await App.Database.AddOrUpdateAsync(income);
                                            }
                                        }


                                        if (result.Household.HouseholdServices != null)
                                        {
                                            await App.Database.AddOrUpdateAsync(result.Household.HouseholdServices);
                                        }

                                        if (result.Household.HouseholdMembers != null)
                                        {
                                            var HouseholdMembers = result.Household.HouseholdMembers.Where(z => z.HouseholdId == result.Household.Id).Distinct().ToList();
                                            foreach (var member in HouseholdMembers)
                                            {
                                                if (result.Household.ApplicantId != null)
                                                {
                                                    member.HouseholdApplicant = true;
                                                    await App.Database.AddOrUpdateAsync(member);
                                                }
                                                else
                                                {
                                                    await App.Database.AddOrUpdateAsync(member);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await App.Current.MainPage.DisplayAlert(
                                      title: "Error! Missing Household",
                                      message: "Household cannot be updated as it is not yet part of USR Database. Current Status:" + " " + result.Error,
                                      AppResources.OK);
                                    IsBusy = false;
                                    return;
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

                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                            await App.Current.MainPage.DisplayAlert(
                              title: AppResources.Success,
                              message: "Household Registration has been successfully downloaded for Updates",
                              AppResources.OK);
                            await Shell.Current.GoToAsync($"/{nameof(HouseholdUpdatesListPage)}");
                            IsBusy = false;
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(
                              title: "Missing Household Data",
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
                  message: "The Household Serial Number or Phone Number cannot be Empty ",
                  AppResources.OK);
                IsBusy = false;
                return;

            }
        }



        [RelayCommand]
        private async Task SyncUploadRegistration()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                var current = Connectivity.NetworkAccess;
                if (current != Connectivity.NetworkAccess)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncFailed,
                      message: AppResources.SyncFailed, AppResources.OK);
                    return;
                }


                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());

                SyncUpRegistrationText = AppResources.UploadingHouseholdRegistration;

                //Supervisor Details
                var Supervisor = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());

                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");

                var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");

                var localdata = App.Database.GetTableRows<Registration>("Registration").Where(c => c.TypeId == 1 && c.StatusId == approved.Id || c.StatusId == rejected.Id).ToList();
                if (localdata != null && localdata.Any())
                {
                    var toSync = localdata.Count;

                    var syncedRecords = 0;

                    foreach (var item in localdata)
                    {

                        //Supervisor Details
                        var mandatorysupervisordetails = new SecurityCheckVM();
                        mandatorysupervisordetails.UserName = Supervisor.UserName;
                        mandatorysupervisordetails.DeviceSerial = Settings.Current.DeviceSerialNumber;
                        mandatorysupervisordetails.EnumerationAreaId = Supervisor.EnumerationAreaId;
                        mandatorysupervisordetails.DeviceInfo = GetDeviceInfo();


                        var householdDetails = AutoMapModel.AutoMapTo<Registration, SupervisorRegistrationVM>(item);

                        var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);


                        var model = new SupervisorDataUploadPostVm
                        {
                            Household = householdDetails,
                            SupervisorDetails = mandatorysupervisordetails,
                        };

                        var jsondata = JsonConvert.SerializeObject(model);

                        var feedback = await _api.PostSupervisorHouseholdRecords(model, Settings.Current.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            syncedRecords += 1;

                            SyncedUploadListingTime = DateTime.Now;

                            //Insert statistics
                            if (feedback.SupervisorStatistics != null)
                            {
                                foreach (var stat in feedback.SupervisorStatistics)
                                {
                                    await App.Database.AddOrUpdateAsync(stat);
                                }
                            }


                            await App.Database.DeleteAsync(item);

                            var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", item.Id.ToString());
                            if (householdAssetReg != null)
                            {
                                foreach (var subItem2 in householdAssetReg)
                                {
                                    await App.Database.DeleteAsync(subItem2);
                                }
                            }

                            var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", item.Id.ToString());
                            if (householdIncomeReg != null)
                            {
                                foreach (var subItem3 in householdIncomeReg)
                                {
                                    App.Database.Delete(subItem3);
                                }
                            }

                            var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", item.Id.ToString());
                            if (householdMonthsAwayReg != null)
                            {
                                foreach (var subItem4 in householdMonthsAwayReg)
                                {
                                    App.Database.Delete(subItem4);
                                }
                            }

                            var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", item.Id.ToString());
                            if (householdService != null)
                            {
                                foreach (var subItem5 in householdService)
                                {
                                    App.Database.Delete(subItem5);
                                }
                            }

                            var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                            if (householdMembers != null)
                            {
                                foreach (var subItem6 in householdMembers)
                                {
                                    App.Database.Delete(subItem6);

                                    var householdMembersfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());

                                    if (householdMembersfingers != null && householdMembersfingers.Count > 0)
                                    {
                                        //Delete Fingers
                                        foreach (var finger in householdMembersfingers)
                                        {
                                            App.Database.Delete(finger);
                                        }
                                    }
                                }
                            }

                            var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", item.Id.ToString());
                            if (householdXctics != null)
                            {
                                foreach (var subItem7 in householdXctics)
                                {
                                    App.Database.Delete(subItem7);
                                }
                            }

                            var householdReg = App.Database.GetTableRows<Registration>("Registration", "Id", item.Id.ToString());
                            if (householdReg != null)
                            {
                                foreach (var subItem8 in householdReg)
                                {
                                    App.Database.Delete(subItem8);
                                }
                            }

                            Settings.LastSync = DateTime.UtcNow;
                            SyncUpRegistrationText = AppResources.UploadAllHouseholdData;
                        }
                        else
                        {
                            var msg = $"An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n";
                            msg += "No data uploaded.";
                            await App.Current.MainPage.DisplayAlert(
                            title: AppResources.Syncdata,
                            message: msg,
                            AppResources.OK);
                            IsBusy = false;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        IsBusy = false;
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                        await App.Current.MainPage.DisplayAlert(
                           title: AppResources.OperationSuccessful,
                           message: response,
                           AppResources.OK);
                    }
                    if (toSync != syncedRecords && syncedRecords > 0)
                    {
                        IsBusy = false;
                        response = $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. Kindly Ensure that All Data is Uploaded.";
                        await App.Current.MainPage.DisplayAlert(
                       title: AppResources.OperationSuccessful,
                       message: response,
                       AppResources.OK);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} listed households successfully uploaded.";
                        await App.Current.MainPage.DisplayAlert(title: AppResources.UploadComplete, message: successMessage, AppResources.OK);

                        Settings.LastSync = DateTime.UtcNow;
                        IsBusy = false;
                        SyncUpRegistrationText = AppResources.UploadAllHouseholdData;
                    }
                    else
                    {
                        Title = AppResources.NoDataUploaded;
                        var alertMessage = AppResources.NoApprovedRegistrationUploaded;
                        await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                        IsBusy = false;
                    }
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.HouseholdRegistrationsNotInitiated, message: AppResources.HouseholdRegistrationsNotInitiatedAlert, AppResources.OK);
                    IsBusy = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(Message = $"Data Upload failed.There was an error uploading registration data. \n {ex.Message} \n", "Unable to Upload. There ", "OK");
                IsBusy = false;
            }
            finally
            {
                SyncUpRegistrationText = AppResources.UploadAllHouseholdData;
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task SyncUploadRegistrationUpdates()
        {
            if (IsBusy)
                return;

            try
            {
                var current = Connectivity.NetworkAccess;
                if (current != Connectivity.NetworkAccess)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncFailed,
                      message: AppResources.SyncFailed, AppResources.OK);
                    return;
                }
                IsBusy = true;
                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());

                SyncUpHouseholdRegistrationUpdatesText = AppResources.UploadingHouseholdRegistration;

                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                int? typeId = 3;
                var localdata = App.Database.GetTableRows<Registration>("Registration", "StatusId", approved.Id.ToString()).Where(c => c.TypeId == typeId).ToList();
                var householdCharacterristics = App.Database.GetTable("HouseholdCharacteristics");


                //Supervisor Details
                var Supervisor = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                var SupervisorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", Supervisor.Id.ToString());
                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", SupervisorDevice.DeviceId.ToString());

                if (localdata != null && localdata.Any())
                {
                    var toSync = localdata.Count;

                    var syncedRecords = 0;

                    List<Registration> HouseholdsHolder = new List<Registration>();
                    foreach (var item in localdata)
                    {
                        var household = (Registration)item;

                        var capturedPhoto = ReadFile(item.IdentificationPhoto);

                        if (capturedPhoto != null)
                            household.IdentificationPhoto = Convert.ToBase64String(capturedPhoto);

                        HouseholdsHolder.Add(household);

                        //Supervisor Details
                        var mandatorysupervisordetails = new SecurityCheckVM();
                        mandatorysupervisordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        mandatorysupervisordetails.UserName = Supervisor.UserName;
                        mandatorysupervisordetails.EnumerationAreaId = Supervisor.EnumerationAreaId;
                        mandatorysupervisordetails.DeviceInfo = GetDeviceInfo();


                        var householdDetails = AutoMapModel.AutoMapTo<Registration, SupervisorRegistrationVM>(household);

                        var AllHouseholdMembers = new List<RegistrationMember>();

                        var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                        if (members.Count > 0)
                        {
                            foreach (var member in members)
                            {
                                member.HouseholdMemberFingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.MemberUniqueId.ToString());
                                AllHouseholdMembers.Add(member);
                            }
                        }

                        var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                        var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                        var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                        var AllhouseholdMonthsAway = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                        var AllhouseholdService = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                        var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);


                        if (householdDetails != null)
                        {
                            var model = new SupervisorDataUploadPostVm
                            {
                                Household = householdDetails,
                                SupervisorDetails = mandatorysupervisordetails,
                            };

                            Debug.WriteLine(JsonConvert.SerializeObject(model));

                            var feedback = await _api.PostHouseholdRegistrationUpdates(model, Settings.Current.AccessToken);

                            if (feedback.SuccessStatus == true && feedback.ErrorDescription == null)
                            {
                                syncedRecords += 1;
                                SyncedUploadListingTime = DateTime.Now;
                                foreach (var subItem in HouseholdsHolder)
                                {
                                    App.Database.Delete(subItem);
                                }
                                var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                                if (householdAssetReg != null)
                                {
                                    foreach (var subItem1 in householdAssetReg)
                                    {
                                        App.Database.Delete(subItem1);
                                    }
                                }

                                var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                                if (householdIncomeReg != null)
                                {
                                    foreach (var subItem2 in householdIncomeReg)
                                    {
                                        App.Database.Delete(subItem2);
                                    }
                                }

                                var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                                if (householdMonthsAwayReg != null)
                                {
                                    foreach (var subItem3 in householdMonthsAwayReg)
                                    {
                                        App.Database.Delete(subItem3);
                                    }
                                }

                                var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                                if (householdService != null)
                                {
                                    foreach (var subItem4 in householdService)
                                    {
                                        App.Database.Delete(subItem4);
                                    }
                                }

                                var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                                if (householdMembers != null)
                                {
                                    foreach (var subItem5 in householdMembers)
                                    {
                                        App.Database.Delete(subItem5);

                                        var householdMembersfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", subItem5.Id.ToString());
                                        if (householdMembersfingers != null && householdMembersfingers.Count > 0)
                                        {
                                            foreach (var finger in householdMembersfingers)
                                            {
                                                App.Database.Delete(finger);
                                            }
                                        }
                                    }
                                }

                                var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                                if (householdXctics != null)
                                {
                                    foreach (var subItem6 in householdXctics)
                                    {
                                        App.Database.Delete(subItem6);
                                    }
                                }

                                var householdReg = App.Database.GetTableRows<Registration>("Registration", "Id", household.Id.ToString());
                                if (householdReg != null)
                                {
                                    foreach (var subItem7 in householdReg)
                                    {
                                        App.Database.Delete(subItem7);
                                    }
                                }

                                Settings.LastSync = DateTime.UtcNow;
                                IsBusy = false;
                            }
                            else
                            {
                                var msg = $"An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n";
                                msg += "\nNo data uploaded.";
                                await App.Current.MainPage.DisplayAlert(
                                 title: AppResources.Syncdata,
                                 message: msg,
                                AppResources.OK);
                                IsBusy = false;
                            }
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        IsBusy = false;
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.OperationSuccessful,
                        message: response,
                        AppResources.OK);
                    }

                    if (toSync != syncedRecords && syncedRecords > 0)
                    {
                        IsBusy = false;
                        response = $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. Kindly Ensure that All Data is Uploaded.";
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.OperationSuccessful,
                        message: response,
                        AppResources.OK);
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        await App.Current.MainPage.DisplayAlert(title: AppResources.UploadComplete, message: successMessage, AppResources.OK);
                        Settings.LastSync = DateTime.UtcNow;
                        IsBusy = false;
                        SyncUpHouseholdRegistrationUpdatesText = AppResources.UploadHouseholdRegistrationUpdates;
                    }
                    else
                    {
                        Title = AppResources.NoDataUploaded;
                        var alertMessage = AppResources.NoApprovedRegistrationUploaded;
                        await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                        IsBusy = false;
                    }

                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.HouseholdRegistrationsNotInitiated, message: AppResources.HouseholdRegistrationsNotInitiatedAlert, AppResources.OK);
                    IsBusy = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(Message = $"The Upload failed. \n {ex.Message}", "Unable to Upload registered Households", "OK");
                IsBusy = false;
            }
            finally
            {
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task SyncUploadVerificationVisitsRegistration()
        {
            if (IsBusy)
                return;

            try
            {
                var current = Connectivity.NetworkAccess;
                if (current != Connectivity.NetworkAccess)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncFailed,
                      message: AppResources.SyncFailedAlert, AppResources.OK);
                    return;
                }

                IsBusy = true;

                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());


                SyncUpVerificationVisitsRegistrationText = AppResources.UploadingAllVerificationVisits;

                //Supervisor Details
                var Supervisor = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());

                var SupervisorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", Supervisor.Id.ToString());

                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", SupervisorDevice.DeviceId.ToString());

                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var verificationvisitsdata = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "StatusId", approved.Id.ToString())
                    .Where(c => c.VerifiedHouseholdId != null).ToList();
                if (verificationvisitsdata != null && verificationvisitsdata.Any())
                {
                    var toSync = verificationvisitsdata.Count;
                    var syncedRecords = 0;
                    List<Registration> HouseholdsHolder = new List<Registration>();
                    List<Registration> VerifiedHouseholdsHolder = new List<Registration>();
                    List<VerificationVisitHousehold> VerificationVisitsHouseholds = new List<VerificationVisitHousehold>();
                    foreach (var item in verificationvisitsdata)
                    {
                        // new Household Details
                        var localdata = App.Database.GetTableRow<Registration>("Registration", "Id", item.VerifiedHouseholdId.ToString());

                        if (localdata.StatusId == approved.Id)
                        {
                            //New Verification Visit details
                            var householdvisits = (VerificationVisitHousehold)item;
                            VerificationVisitsHouseholds.Add(householdvisits);

                            //New Household details
                            var household = (Registration)localdata;

                            HouseholdsHolder.Add(household);

                            //Supervisor Details
                            var mandatorysupervisordetails = new SecurityCheckVM();
                            mandatorysupervisordetails.DeviceSerial = DevicesDetails.SerialNumber;
                            mandatorysupervisordetails.UserName = Supervisor.UserName;
                            mandatorysupervisordetails.EnumerationAreaId = Supervisor.EnumerationAreaId;
                            mandatorysupervisordetails.DeviceInfo = GetDeviceInfo();

                            var householdDetails = AutoMapModel.AutoMapTo<Registration, RegistrationVM>(household);

                            var AllHouseholdMembers = new List<RegistrationMember>();

                            var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                            if (members.Count > 0)
                            {
                                foreach (var member in members)
                                {
                                    var membercapturedPhoto = ReadFile(member.IdentificationPhoto);

                                    if (membercapturedPhoto != null)
                                        member.IdentificationPhoto = Convert.ToBase64String(membercapturedPhoto);

                                    member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();

                                    //Household Member Fingers
                                    /* var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());

                                     if (memberfingerprints != null & memberfingerprints.Count > 0)
                                     {
                                         foreach (var finger in memberfingerprints)
                                         {
                                             if (!string.IsNullOrEmpty(finger.FingerPrintJPEGImage))
                                             {
                                                 var FingerPrintJPEGImagePath = ReadFile(finger.FingerPrintJPEGImage);
                                                 if (FingerPrintJPEGImagePath != null)
                                                     finger.FingerPrintJPEGImage = Convert.ToBase64String(FingerPrintJPEGImagePath);
                                             }

                                             if (!string.IsNullOrEmpty(finger.FingerPrintTemplate))
                                             {
                                                 var FingerPrintTemplatePath = ReadFile(finger.FingerPrintTemplate);
                                                 if (FingerPrintTemplatePath != null)
                                                     finger.FingerPrintTemplate = Convert.ToBase64String(FingerPrintTemplatePath);
                                             }

                                             if (!string.IsNullOrEmpty(finger.FingerPrintWSQImage))
                                             {

                                                 var FingerPrintWSQImagePath = ReadFile(finger.FingerPrintWSQImage);
                                                 if (FingerPrintWSQImagePath != null)
                                                     finger.FingerPrintWSQImage = Convert.ToBase64String(FingerPrintWSQImagePath);
                                             }

                                             if (finger != null && !string.IsNullOrEmpty(finger.FingerPrintJPEGImage) || !string.IsNullOrEmpty(finger.FingerPrintTemplate))
                                             {
                                                 finger.HouseholdMemberId = member.Id;
                                                 member.HouseholdMemberFingerPrints.Add(finger);
                                             }
                                         }
                                     }*/

                                    AllHouseholdMembers.Add(member);
                                }
                            }


                            var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                            var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                            var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                            var AllhouseholdMonthAways = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                            var AllhouseholdService = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                            var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);


                            if (householdDetails != null && AllHouseholdMembers.Count > 0 && householdcharacteristics != null && AllhouseholdAsset.Count > 0 && AllhouseholdIncome.Count > 0 && AllhouseholdService != null)
                            {
                                var model = new VerificationVisitsPostVm
                                {
                                    VerificationVisitHousehold = householdvisits,
                                    Household = householdDetails,
                                    SupervisorDetails = mandatorysupervisordetails,
                                };


                                //Household Assets
                                model.Household.HouseholdAssets = new List<HouseholdAsset>();
                                model.Household.HouseholdAssets = AllhouseholdAsset;

                                //Household Characteristics
                                model.Household.HouseholdCharacteristics = new HouseholdCharacteristics();
                                model.Household.HouseholdCharacteristics = householdcharacteristics;

                                //Household Income
                                model.Household.HouseholdIncomes = new List<HouseholdIncome>();
                                model.Household.HouseholdIncomes = AllhouseholdIncome;

                                //Household Services
                                model.Household.HouseholdServices = new HouseholdService();
                                model.Household.HouseholdServices = AllhouseholdService;

                                //Household Members
                                model.Household.HouseholdMembers = new List<RegistrationMember>();
                                model.Household.HouseholdMembers = AllHouseholdMembers;


                                var jsondata = JsonConvert.SerializeObject(model);

                                var feedback = await _api.PostHouseholdVerificationVisit(model, Settings.Current.AccessToken);
                                if (feedback.SuccessStatus == true && feedback.Error == null && feedback.ErrorDescription == null)
                                {
                                    syncedRecords += 1;
                                    SyncedUploadListingTime = DateTime.Now;

                                    if (VerificationVisitsHouseholds != null)
                                    {
                                        foreach (var verification in VerificationVisitsHouseholds)
                                        {
                                            App.Database.Delete(verification);
                                        }
                                    }

                                    if (HouseholdsHolder != null)
                                    {
                                        foreach (var householditem in HouseholdsHolder)
                                        {
                                            App.Database.Delete(householditem);
                                        }
                                    }

                                    var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                                    if (householdAssetReg != null)
                                    {
                                        foreach (var subItem1 in householdAssetReg)
                                        {
                                            App.Database.Delete(subItem1);
                                        }
                                    }

                                    var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                                    if (householdIncomeReg != null)
                                    {
                                        foreach (var subItem2 in householdIncomeReg)
                                        {
                                            App.Database.Delete(subItem2);
                                        }
                                    }

                                    var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", household.Id.ToString());
                                    if (householdMonthsAwayReg != null)
                                    {
                                        foreach (var subItem3 in householdMonthsAwayReg)
                                        {
                                            App.Database.Delete(subItem3);
                                        }
                                    }

                                    var householdReg = App.Database.GetTableRows<Registration>("Registration", "Id", household.Id.ToString());
                                    if (householdReg != null)
                                    {
                                        foreach (var subItem4 in householdReg)
                                        {
                                            App.Database.Delete(subItem4);
                                        }
                                    }

                                    var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                                    if (householdService != null)
                                    {
                                        foreach (var subItem5 in householdService)
                                        {
                                            App.Database.Delete(subItem5);
                                        }
                                    }

                                    var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                                    if (householdMembers != null)
                                    {
                                        foreach (var subItem6 in householdMembers)
                                        {
                                            App.Database.Delete(subItem6);

                                            var allfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", subItem6.Id.ToString());
                                            if (allfingerprints != null)
                                            {
                                                foreach (var finger in allfingerprints)
                                                {
                                                    await App.Database.DeleteAsync(finger);
                                                }
                                            }
                                        }
                                    }

                                    Settings.LastSync = DateTime.UtcNow;
                                    SyncUpVerificationVisitsRegistrationText = "Please  Wait,Uploading Verification Visits Data To Server";
                                }
                                else
                                {
                                    var msg = $"An Error Occurred.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n";
                                    if (syncedRecords > 0)
                                    {
                                        msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \nKindly Ensure that All Data is Uploaded.";
                                    }
                                    else
                                    {
                                        msg += "\nNo data uploaded.";
                                    }
                                    await App.Current.MainPage.DisplayAlert(
                                      title: "Sync!",
                                      message: msg,
                                      AppResources.OK);
                                    IsBusy = false;
                                }
                            }
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                    if (toSync != syncedRecords)
                        response = $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. Kindly Ensure that All Data is Uploaded.";

                    await App.Current.MainPage.DisplayAlert(
                       title: "Sync!",
                       message: response,
                       AppResources.OK);

                    SyncUpVerificationVisitsRegistrationText = AppResources.UploadAllVerificationVisits;

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} listed households successfully uploaded.";
                        await App.Current.MainPage.DisplayAlert(title: "Complete!", message: successMessage, "OK");
                        Settings.LastSync = DateTime.UtcNow;
                        IsBusy = false;
                        SyncUpVerificationVisitsRegistrationText = AppResources.UploadAllVerificationVisits;
                    }
                    else
                    {
                        Title = AppResources.NoVerificationVisitsDataUploaded;
                        var alertMessage = AppResources.NoVerificationVisitsDataUploadedAlert;
                        await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                        IsBusy = false;
                    }

                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.VerificationsVisitsnotInitiated, message: AppResources.VerificationsVisitsnotInitiatedAlert, AppResources.OK);
                    IsBusy = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(Message = $"The Upload failed. \n {ex.Message}", "Unable to Upload", "OK");
                IsBusy = false;
            }
            finally
            {
                SyncUpVerificationVisitsRegistrationText = AppResources.UploadAllVerificationVisits;
                IsBusy = false;
            }
        }

        private string _syncUpComValText;

        public string SyncUpComValText
        {
            get { return _syncUpComValText; }
            set { SetProperty(ref _syncUpComValText, value); }
        }

        private string _syncDownComValText;

        public string SyncDownComValText
        {
            get { return _syncDownComValText; }
            set { SetProperty(ref _syncDownComValText, value); }
        }

        private bool _isBusyComVal = false;

        public bool IsBusyComVal
        {
            get
            {
                return _isBusyComVal;
            }
            set
            {
                SetProperty(ref _isBusyComVal, value);
            }
        }

        private bool _isBusyDownloadingRegistration = false;

        public bool IsBusyDownloadingRegistration
        {
            get
            {
                return _isBusyDownloadingRegistration;
            }
            set
            {
                SetProperty(ref _isBusyDownloadingRegistration, value);
            }
        }
        private bool _isBusyUploadingRegistration = false;

        public bool IsBusyUploadingRegistration
        {
            get
            {
                return _isBusyUploadingRegistration;
            }
            set
            {
                SetProperty(ref _isBusyUploadingRegistration, value);
            }
        }
        private bool _isBusyUploadingVerificationVisits = false;

        public bool IsBusyUploadingVerificationVisits
        {
            get
            {
                return _isBusyUploadingVerificationVisits;
            }
            set
            {
                SetProperty(ref _isBusyUploadingVerificationVisits, value);
            }
        }

        private bool _isBusyUploadingHouseholdUpdates = false;

        public bool IsBusyUploadingHouseholdUpdates
        {
            get
            {
                return _isBusyUploadingHouseholdUpdates;
            }
            set
            {
                SetProperty(ref _isBusyUploadingHouseholdUpdates, value);
            }
        }
        private bool _isBusyDownloadingVerificationVisits = false;

        public bool IsBusyDownloadingVerificationVisits
        {
            get
            {
                return _isBusyDownloadingVerificationVisits;
            }
            set
            {
                SetProperty(ref _isBusyDownloadingVerificationVisits, value);
            }
        }
        private string _messageComVal;

        public string MessageComVal
        {
            get { return _messageComVal; }
            set { SetProperty(ref _messageComVal, value); }
        }

        private string _syncUpRegistrationText;

        public string SyncUpRegistrationText
        {
            get { return _syncUpRegistrationText; }
            set { SetProperty(ref _syncUpRegistrationText, value); }
        }

        private string _syncDownVerificationVisitsRegistrationText;

        public string SyncDownVerificationVisitsRegistrationText
        {
            get { return _syncDownVerificationVisitsRegistrationText; }
            set { SetProperty(ref _syncDownVerificationVisitsRegistrationText, value); }
        }
        private string _syncUpVerificationVisitsRegistrationText;

        public string SyncUpVerificationVisitsRegistrationText
        {
            get { return _syncUpVerificationVisitsRegistrationText; }
            set { SetProperty(ref _syncUpVerificationVisitsRegistrationText, value); }
        }

        private string _syncUpHouseholdRegistrationUpdatesText;

        public string SyncUpHouseholdRegistrationUpdatesText
        {
            get { return _syncUpHouseholdRegistrationUpdatesText; }
            set { SetProperty(ref _syncUpHouseholdRegistrationUpdatesText, value); }
        }

        private string _syncDownverificationRegistrationText;

        public string SyncDownRegistrationText
        {
            get { return _syncDownverificationRegistrationText; }
            set { SetProperty(ref _syncDownverificationRegistrationText, value); }
        }
        private string _logRegistration;

        public string LogRegistration
        {
            get { return _logRegistration; }
            set { SetProperty(ref _logRegistration, value); }
        }

        private string _messageRegistration;

        public string MessageRegistration
        {
            get { return _messageRegistration; }
            set { SetProperty(ref _messageRegistration, value); }
        }

        private ICommand _loadHouseHoldUpdatesCommand;
        public ICommand LoadListHouseHoldCommand => _loadHouseHoldUpdatesCommand ?? (_loadHouseHoldUpdatesCommand = new Command(async () => await ExecuteLoadHouseHoldUpdates()));
        private async Task ExecuteLoadHouseHoldUpdates()
        {
            try
            {

                await Shell.Current.GoToAsync($"{nameof(HouseholdUpdatesListPage)}");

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
        private async Task SyncDownloadRegistration()
        {
            if (IsBusyDownloadingRegistration)
                return;
            MessageRegistration = AppResources.EstablishingConnection;
            SyncDownRegistrationText = AppResources.DownloadingHouseholdRegistration;
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                          title: AppResources.SyncFailed,
                          message: AppResources.OfflineText,
                           AppResources.OK
                      );
                    return;
                }
                IsBusyDownloadingRegistration = true;
                RegistrationDownloadDataResponse enumeratorResult = null;
                try
                {
                    var households = App.Database.GetTableRows<Registration>("Registration");
                    var householdsCharacteristics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics");
                    var AllHouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember");
                    var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset");
                    var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome");
                    var AllhouseholdMonthsAway = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway");
                    var AllhouseholdService = App.Database.GetTableRows<HouseholdService>("HouseholdService");
                    var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);

                    if (households != null && households.Any())
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                              message: AppResources.DataAlreadyExists,
                         AppResources.OK
                          );
                        return;
                    }
                    if (householdsCharacteristics != null && householdsCharacteristics.Any())
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                              message: AppResources.DataAlreadyExists,
                             AppResources.OK
                          );
                        return;
                    }
                    if (AllhouseholdAsset != null && AllhouseholdAsset.Any())
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                              message: AppResources.DataAlreadyExists,
                             AppResources.OK
                          );
                        return;
                    }
                    if (AllHouseholdMembers != null && AllHouseholdMembers.Any())
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                              message: AppResources.DataAlreadyExists,
                              AppResources.OK
                          );
                        return;
                    }
                    if (AllhouseholdService != null && AllhouseholdService.Any())
                    {
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                              message: AppResources.DataAlreadyExists,
                            AppResources.OK
                          );
                        return;
                    }


                    var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());

                    MessageRegistration = AppResources.DownloadingHouseholdRegistration;
                    SyncDownRegistrationText = AppResources.DownloadingHouseholdRegistration;

                    enumeratorResult = await _api.RegistrationListByCentre(enumerator.EnumerationAreaId.ToString(), Settings.Current.AccessToken);

                    if (enumeratorResult != null)
                    {
                        MessageRegistration = AppResources.DownloadingHouseholdRegistration;

                        try
                        {
                            if (enumeratorResult != null && enumeratorResult.Households.Any())
                            {
                                foreach (var item in enumeratorResult.Households)
                                {
                                    App.Database.AddOrUpdate(item);


                                    if (item.HouseholdCharacteristics != null)
                                    {

                                        App.Database.AddOrUpdate(item.HouseholdCharacteristics);
                                    }
                                    if (item.HouseholdAssets != null && item.HouseholdAssets.Any())
                                    {
                                        foreach (var asset in item.HouseholdAssets)
                                        {
                                            App.Database.AddOrUpdate(asset);
                                        }
                                    }
                                    if (item.HouseholdIncomes != null && item.HouseholdIncomes.Any())
                                    {
                                        foreach (var income in item.HouseholdIncomes)
                                        {
                                            App.Database.AddOrUpdate(income);
                                        }
                                    }
                                    if (item.HouseholdServices != null)
                                    {
                                        App.Database.AddOrUpdate(item.HouseholdServices);
                                    }
                                    if (item.HouseholdMembers != null && item.HouseholdMembers.Any())
                                    {
                                        foreach (var member in item.HouseholdMembers)
                                        {
                                            App.Database.AddOrUpdate(member);

                                            foreach (var finger in member.HouseholdMemberFingerPrints)
                                            {
                                                App.Database.AddOrUpdate(finger);
                                            }
                                        }
                                    }

                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                               message: AppResources.ErrorOccured + ex.Message,
                              AppResources.OK);
                        }

                        Settings.Current.LastSyncDown = DateTime.UtcNow;
                        Settings.Current.HasSyncedDataDownwards = true;
                        MessageComVal = AppResources.DownloadRegistrationComplete;
                        await App.Current.MainPage.DisplayAlert(
                          title: AppResources.SyncComplete,
                          message: "Sync has been Completed Successfully. " + enumeratorResult.Households.Count + " household(s) downloaded.",
                          AppResources.OK);
                    }
                }
                catch (Exception ex)
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.OK,
                      message: ex.Message,
                      AppResources.OK);
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                  title: AppResources.UnabletoSync,
                  message: AppResources.SyncFailedDescription + ex.Message,
                  AppResources.OK);
            }
            finally
            {
                MessageRegistration = string.Empty;
                SyncDownRegistrationText = AppResources.DownloadRegistrationDatafromServer;
                IsBusyDownloadingRegistration = false;
                await Task.FromResult(0);
            }
        }

        [RelayCommand]
        private async Task SyncDownloadVerificationRegistration()
        {
            if (IsBusy)
                return;
            MessageRegistration = AppResources.EstablishingConnection;
            SyncDownVerificationVisitsRegistrationText = AppResources.DownloadingVerificationVisitsData;

            IsBusy = true;
            VerificationVisitsRegistrationDownloadDataResponse VerificationVisitResult = null;
            try
            {
                var verificationvisitshouseholds = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold");
                var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.UserName);
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncFailed,
                      message: AppResources.OfflineText,
                      AppResources.OK);
                    return;
                }
                if (verificationvisitshouseholds != null && verificationvisitshouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                          message: AppResources.DataAlreadyExists,
                          AppResources.OK);
                    return;
                }


                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());
                MessageRegistration = AppResources.DownloadingVerificationVisitsData;
                SyncDownVerificationVisitsRegistrationText = AppResources.DownloadingVerificationVisitsData; ;


                VerificationVisitResult = await _api.GetVerificationVisitsRegistrationbyCentre(enumerator.EnumerationAreaId.ToString(), Settings.Current.AccessToken);
                if (VerificationVisitResult != null)
                {
                    MessageRegistration = AppResources.UpdatingDatabase;

                    try
                    {
                        if (VerificationVisitResult.VerificationVisitHouseholds != null && VerificationVisitResult.Household != null)
                        {

                            if (VerificationVisitResult.VerificationVisitHouseholds.Any())
                            {
                                foreach (var item in VerificationVisitResult.VerificationVisitHouseholds)
                                {
                                    await App.Database.AddOrUpdateAsync(item);
                                }
                            }

                            if (VerificationVisitResult.Household != null && VerificationVisitResult.Household.Any())
                            {
                                foreach (var item in VerificationVisitResult.Household)
                                {
                                    var verificationVisits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "HouseholdId", item.Id.ToString());
                                    if (verificationVisits != null)
                                    {
                                        if (item.Id == verificationVisits.HouseholdId)
                                        {
                                            verificationVisits.IdentityNumber = item.IdentityNumber;
                                            verificationVisits.FirstName = item.FirstName;
                                            verificationVisits.LastName = item.LastName;
                                            verificationVisits.Srn = item.Srn;
                                            verificationVisits.OtherNames = item.OtherNames;
                                            verificationVisits.PhoneNumber = item.PhoneNumber;
                                            verificationVisits.Address = item.Address;
                                            verificationVisits.EnumeratorId = item.EnumeratorId;
                                            verificationVisits.verified = true;
                                            verificationVisits.IsApplicantHeadId = item.IsApplicantHeadId;
                                            await App.Database.UpdateAsync(verificationVisits);
                                        }
                                    }

                                    item.NumberOfHouseholdMembers = item.HouseholdMembers.Where(c => c.HouseholdId == item.Id).Distinct().ToList().Count();
                                    item.SurveyConsentedId = 0;
                                    await App.Database.AddOrUpdateAsync(item);

                                    //Household Characteristics
                                    if (item.HouseholdCharacteristics != null)
                                    {
                                        await App.Database.AddOrUpdateAsync(item.HouseholdCharacteristics);
                                    }

                                    //Household Assets
                                    if (item.HouseholdAssets != null)
                                    {
                                        var HouseholdAssets = item.HouseholdAssets.Where(c => c.HouseholdId == item.Id).Distinct().ToList();
                                        if (HouseholdAssets != null && HouseholdAssets.Any())
                                        {
                                            foreach (var asset in HouseholdAssets)
                                            {
                                                await App.Database.AddOrUpdateAsync(asset);
                                            }
                                        }
                                    }

                                    //HouseholdIncomes
                                    if (item.HouseholdIncomes != null)
                                    {

                                        var HouseholdIncomes = item.HouseholdIncomes.Where(c => c.HouseholdId == item.Id).Distinct().ToList();
                                        if (HouseholdIncomes != null && HouseholdIncomes.Any())
                                        {
                                            foreach (var income in HouseholdIncomes)
                                            {
                                                await App.Database.AddOrUpdateAsync(income);
                                            }
                                        }
                                    }

                                    //HouseholdServices
                                    if (item.HouseholdServices != null)
                                    {
                                        await App.Database.AddOrUpdateAsync(item.HouseholdServices);
                                    }

                                    //Household Members
                                    if (item.HouseholdMembers != null)
                                    {
                                        var HouseholdMembers = item.HouseholdMembers.Where(c => c.HouseholdId == item.Id).Distinct().ToList();
                                        if (HouseholdMembers != null && HouseholdMembers.Any())
                                        {
                                            foreach (var member in HouseholdMembers)
                                            {
                                                if (item.ApplicantId != null)
                                                {
                                                    member.HouseholdApplicant = true;
                                                    await App.Database.AddOrUpdateAsync(member);
                                                }
                                                else
                                                {
                                                    await App.Database.AddOrUpdateAsync(member);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                await App.Current.MainPage.DisplayAlert(
                                  title: "Sorry, Missing Household Records",
                                  message: "The Household Verifications Visits records could not be found for your Registration Point. Kindly try again later",
                                  AppResources.OK);
                                IsBusy = false;
                                return;
                            }
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(
                              title: "Sorry, Missing Household Records",
                              message: "The Household Verifications Visits records could not be found for your Registration Point. Kindly try again later",
                              AppResources.OK);
                            IsBusy = false;
                            return;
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

                    Settings.Current.LastSyncDown = DateTime.UtcNow;
                    Settings.Current.HasSyncedDataDownwards = true;
                    MessageComVal = AppResources.CompleteDownloadVerificatiomVisits;
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncComplete,
                      message: "Sync has been Completed Successfully. " + VerificationVisitResult.VerificationVisitHouseholds.Count() + " Verification Visits Household(s) downloaded.",
                      AppResources.OK);
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: "Sorry, Missing Verification Visits Records",
                      message: "The Household Verifications Visits records could not be found for your Enumeration Area" + " " + Settings.Current.EnumerationAreaName + " .Kindly try again later",
                      AppResources.OK);
                    IsBusy = false;
                    return;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                     message: ex.Message,
                      AppResources.OK);
                IsBusy = false;
                return;
            }
            finally
            {
                MessageRegistration = string.Empty;
                SyncDownVerificationVisitsRegistrationText = AppResources.DownloadVerificationVisitsData;
                IsBusy = false;
                await Task.FromResult(0);
            }
        }
        [RelayCommand]
        private async Task SyncDownloadRegistrationAwaitingReview()
        {
            if (IsBusy)
                return;


            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: AppResources.SyncFailed,
                      message: AppResources.OfflineText,
                      AppResources.OK);
                    return;
                }

                IsBusy = true;

                RegistrationDownloadDataResponse enumeratorResult = new RegistrationDownloadDataResponse();

                try
                {
                    var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());

                    var settingsCurrent = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "PAGESIZE");
                    if (settingsCurrent != null)
                    {
                        PageSize = Convert.ToInt32(settingsCurrent.Value);
                    }

                    var model = new DownloadQuery
                    {
                        UserName = enumerator.UserName,
                        RegistrationPoint = Convert.ToInt32(enumerator.EnumerationAreaId),
                        PageNumber = PageNumber,
                        PageSize = PageSize
                    };

                    var jsondata = JsonConvert.SerializeObject(model);

                    enumeratorResult = await _api.GetEnumeratorsSupervisionRegistrationList(model, Settings.Current.AccessToken);

                    if (enumeratorResult != null && enumeratorResult.Households != null)
                    {

                        try
                        {
                            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                            var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");


                            if (enumeratorResult.Households != null && enumeratorResult.Households.Count > 0)
                            {
                                foreach (var item in enumeratorResult.Households.Distinct())
                                {

                                    item.SuperviserDownloadedOn = DateTime.UtcNow;

                                    if (!string.IsNullOrEmpty(item.IdentificationPhoto))
                                    {
                                        string fileName = Guid.NewGuid() + "_" + "identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                        fileName += ".jpg";

                                        var imagelink = Constants.BaseMisLink + Constants.AllImages + item.IdentificationPhoto;

                                        using (HttpClient client = new HttpClient())
                                        {
                                            try
                                            {
                                                HttpResponseMessage response = await client.GetAsync(imagelink);

                                                if (response != null && response.IsSuccessStatusCode)
                                                {
                                                    byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();
                                                    item.IdentificationPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"Failed to retrieve image. Status code: {response?.StatusCode}");
                                                }
                                            }
                                            catch (HttpRequestException ex)
                                            {
                                                Console.WriteLine($"HTTP request exception: {ex.Message}");
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Exception while fetching image: {ex.Message}");
                                            }
                                        }
                                    }


                                    item.StatusId = awaitingreview.Id;
                                    item.NumberOfHouseholdMembers = item.HouseholdMembers.Where(c => c.HouseholdId == item.Id).Count();
                                    item.SurveyConsentedId = consented.Id;
                                    await App.Database.AddOrUpdateAsync(item);

                                    if (item.HouseholdCharacteristics != null)
                                    {
                                        await App.Database.AddOrUpdateAsync(item.HouseholdCharacteristics);
                                    }

                                    if (item.HouseholdAssets != null && item.HouseholdAssets.Count > 0)
                                    {
                                        foreach (var asset in item.HouseholdAssets)
                                        {
                                            await App.Database.AddOrUpdateAsync(asset);
                                        }
                                    }
                                    if (item.HouseholdIncomes != null && item.HouseholdIncomes.Count > 0)
                                    {
                                        foreach (var income in item.HouseholdIncomes)
                                        {
                                            await App.Database.AddOrUpdateAsync(income);
                                        }
                                    }
                                    if (item.HouseholdServices != null)
                                    {
                                        await App.Database.AddOrUpdateAsync(item.HouseholdServices);
                                    }

                                    if (item.HouseholdMembers != null && item.HouseholdMembers.Count > 0)
                                    {
                                        foreach (var member in item.HouseholdMembers)
                                        {

                                            if (!string.IsNullOrEmpty(member.IdentificationPhoto))
                                            {
                                                string fileName = Guid.NewGuid() + "_" + member.Id + "_identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                                fileName += ".jpg";
                                                var imagelink = Constants.BaseMisLink + Constants.AllImages + member.IdentificationPhoto;

                                                using (HttpClient client = new HttpClient())
                                                {
                                                    try
                                                    {
                                                        HttpResponseMessage response = await client.GetAsync(imagelink);

                                                        if (response != null && response.StatusCode == HttpStatusCode.OK)
                                                        {
                                                            byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();
                                                            member.IdentificationPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine($"Failed to retrieve image. Status code: {response?.StatusCode}");
                                                        }
                                                    }
                                                    catch (HttpRequestException ex)
                                                    {
                                                        Console.WriteLine($"HTTP request exception: {ex.Message}");
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        Console.WriteLine($"Exception: {ex.Message}");
                                                    }
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(member.PassportPhoto))
                                            {
                                                string fileName = Guid.NewGuid() + "_" + member.Id + "_PassportPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                                fileName += ".jpg";
                                                var imagelink = Constants.BaseMisLink + Constants.AllImages + member.PassportPhoto;

                                                using (HttpClient client = new HttpClient())
                                                {
                                                    try
                                                    {
                                                        HttpResponseMessage response = await client.GetAsync(imagelink);

                                                        if (response != null && response.StatusCode == HttpStatusCode.OK)
                                                        {
                                                            byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();
                                                            member.PassportPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine($"Failed to retrieve image. Status code: {response?.StatusCode}");
                                                        }
                                                    }
                                                    catch (HttpRequestException ex)
                                                    {
                                                        Console.WriteLine($"HTTP request exception: {ex.Message}");
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        Console.WriteLine($"Exception: {ex.Message}");
                                                    }
                                                }
                                            }

                                            //Add Member
                                            await App.Database.AddOrUpdateAsync(member);

                                            if (member.MemberDisabilities != null && member.MemberDisabilities.Count > 0)
                                            {
                                                foreach (var disability in member.MemberDisabilities)
                                                {
                                                    await App.Database.AddOrUpdateAsync(disability);
                                                }
                                            }

                                            /*  if (member.HouseholdMemberFingerPrints != null && member.HouseholdMemberFingerPrints.Count > 0)
                                              {
                                                  foreach (var finger in member.HouseholdMemberFingerPrints)
                                                  {
                                                      var imagelink = Constants.BaseMisLink + Constants.FingerPrintJPEGImages + finger.FingerPrintJPEGImage;

                                                      if (!string.IsNullOrEmpty(finger.FingerPrintJPEGImage))
                                                      {
                                                          using (HttpClient client = new HttpClient())
                                                          {
                                                              try
                                                              {
                                                                  HttpResponseMessage response = await client.GetAsync(imagelink);
                                                                  if (response != null && response.StatusCode == HttpStatusCode.OK)
                                                                  {
                                                                      byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();

                                                                      finger.FingerPrintJPEGImage = await LoadPhotoStreamAsync(imagebytes, finger.FingerPrintJPEGImage);
                                                                  }
                                                                  else
                                                                  {
                                                                      Console.WriteLine($"Failed to retrieve image. Status code: {response?.StatusCode}");
                                                                  }
                                                              }
                                                              catch (HttpRequestException ex)
                                                              {
                                                                  Console.WriteLine($"HTTP request exception: {ex.Message}");
                                                              }
                                                              catch (Exception ex)
                                                              {
                                                                  Console.WriteLine($"Exception: {ex.Message}");
                                                              }
                                                          }
                                                      }
                                                      await App.Database.AddOrUpdateAsync(finger);
                                                  }
                                              }*/
                                        }
                                    }
                                }
                            }
                            else
                            {
                                await App.Current.MainPage.DisplayAlert(
                                  title: "No Household Data",
                                  message: "Shared Enumerator Records could not be found. Ensure that the Enumerator Uploads the records before you Sync\n" + enumeratorResult.ErrorDescription,
                                  AppResources.OK);
                                IsBusy = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                               message: AppResources.ErrorOccured + ex.Message,
                              AppResources.OK);
                            IsBusy = false;
                        }

                        Settings.Current.LastSyncDown = DateTime.UtcNow;
                        Settings.Current.HasSyncedDataDownwards = true;
                        await App.Current.MainPage.DisplayAlert(
                       title: "Household Data Downloaded Successfully ",
                       message: "Enumerator Households Data has been Downloaded Successfully. " + enumeratorResult.Households.Count + " household(s) records downloaded.",
                       AppResources.OK);
                        IsBusy = false;
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(
                          title: "No Household Data",
                          message: "Shared Enumerator Records could not be found. Ensure that the Enumerator Uploads the records before you Sync \n" + enumeratorResult.ErrorDescription,
                          AppResources.OK);
                    }
                }
                catch (Exception ex)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.UnabletoSync,
                    message: AppResources.SyncFailedDescription + ex.Message,
                    AppResources.OK);
                    IsBusy = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.UnabletoSync,
                message: AppResources.SyncFailedDescription + ex.Message,
                 AppResources.OK);
                IsBusy = false;
            }
            finally
            {
                IsBusy = false;
                await Task.FromResult(0);
            }
        }

        private string _syncUpRecertificationText;

        public string SyncUpRecertificationText
        {
            get { return _syncUpRecertificationText; }
            set { SetProperty(ref _syncUpRecertificationText, value); }
        }

        private string _syncDownRecertificationText;

        public string SyncDownRecertificationText
        {
            get { return _syncDownRecertificationText; }
            set { SetProperty(ref _syncDownRecertificationText, value); }
        }

        private string _logRecertification;

        public string LogRecertification
        {
            get { return _logRecertification; }
            set { SetProperty(ref _logRecertification, value); }
        }

        private string _messageRecertification;

        public string MessageRecertification
        {
            get { return _messageRecertification; }
            set { SetProperty(ref _messageRecertification, value); }
        }

        public new static byte[] ReadFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return null;
            byte[] buffer;

            try
            {
                FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                int length = (int)fileStream.Length;  // get file length
                buffer = new byte[length];            // create buffer
                int count;                            // actual number of bytes read
                int sum = 0;                          // total number of bytes read

                // read until Read method returns 0 (end of the stream has been reached)
                while ((count = fileStream.Read(buffer, sum, length - sum)) > 0)
                    sum += count;  // sum is a buffer offset for next reading

                fileStream.Close();

                return buffer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}