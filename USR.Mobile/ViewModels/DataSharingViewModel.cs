
using Acr.UserDialogs;
using Android.Bluetooth;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using static USR.Mobile.Extensions.EasyMd5;

namespace USR.Mobile.ViewModels
{
    public partial class DataSharingViewModel : LocalBaseViewModel
    {
        ObservableRangeCollection<BluetoothDevice> PairedDevices = new ObservableRangeCollection<BluetoothDevice>();

        ObservableCollection<BluetoothDevice> UnPairedDevices = new ObservableCollection<BluetoothDevice>();

        private ObservableRangeCollection<BluetoothDevice> allpaireddevices = new ObservableRangeCollection<BluetoothDevice>();

        private ObservableRangeCollection<BluetoothDevice> allUnpaireddevices = new ObservableRangeCollection<BluetoothDevice>();

        private readonly IApi _api;
        private readonly BluetoothService _bluetoothService;

        public DataSharingViewModel(IApi api)
        {
            _api = api;
            _bluetoothService = new BluetoothService();
        }



        [RelayCommand]
        public async Task ScanningDevices()
        {
            try
            {
                var confirm = await App.Current.MainPage.DisplayAlert("Confirm Scanning of Paired Devices", "Kindly ensure that you have paired with the device you will wish to share data with before sharing data", "Proceed", "Cancel");
                if (confirm)
                {
                    IsBusyIndicator = true;

                    try
                    {
                        PairedDevices.Clear();
                        var devices = await _bluetoothService.StartScan();
                        if (devices != null && devices.Count > 0)
                        {
                            AllPairedDevices.Clear();
                            foreach (var item in devices)
                            {

                                AllPairedDevices.Add(item);
                            }
                        }
                        else
                        {
                            if (!BluetoothAdapter.DefaultAdapter.IsDiscovering)
                            {
                                BluetoothAdapter.DefaultAdapter.StartDiscovery();

                                if (BluetoothAdapter.DefaultAdapter != null && BluetoothAdapter.DefaultAdapter.IsEnabled)
                                {
                                    foreach (var pairedDevice in BluetoothAdapter.DefaultAdapter.BondedDevices)
                                    {
                                        AllPairedDevices.Add(pairedDevice);
                                    }
                                }
                            }
                        }

                       IsBusyIndicator = false;
                    }
                    catch (Exception ex)
                    {
                        IsBusyIndicator = false;
                        ex.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync(
                 title: AppResources.ErrorOccuredPairedDevices,
                 message: AppResources.ErrorOccuredPairedDevicesDescription + " " + ex.ToString(),
                 okText: AppResources.OK);
                return;
            }
        }


        public Registration Household { get; set; }

        public ObservableRangeCollection<BluetoothDevice> AllPairedDevices
        {
            get { return allpaireddevices; }
            set { SetProperty(ref allpaireddevices, value); }
        }
        public ObservableRangeCollection<BluetoothDevice> AllUnPairedDevices
        {
            get { return allUnpaireddevices; }
            set { SetProperty(ref allUnpaireddevices, value); }
        }

        public async void PopulateAllPairedDevices()
        {
            try
            {
                var devices = await _bluetoothService.StartScan();
                if (devices != null)
                {
                    PairedDevices.AddRange(devices);
                    if (PairedDevices.Count > 0)
                    {
                        AllPairedDevices.Clear();
                        foreach (var item in PairedDevices)
                        {

                            AllPairedDevices.Add(item);
                        }
                    }
                }
                else
                {
                    if (!BluetoothAdapter.DefaultAdapter.IsDiscovering)
                    {
                        BluetoothAdapter.DefaultAdapter.StartDiscovery();

                        if (BluetoothAdapter.DefaultAdapter != null && BluetoothAdapter.DefaultAdapter.IsEnabled)
                        {
                            foreach (var pairedDevice in BluetoothAdapter.DefaultAdapter.BondedDevices)
                            {
                                AllPairedDevices.Add(pairedDevice);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UserDialogs.Instance.AlertAsync(
                title: AppResources.ErrorOccuredPairedDevices,
                message: AppResources.ErrorOccuredPairedDevicesDescription + " " + ex.ToString(),
                okText: AppResources.OK);
                return;
            }
        }

   
        public BluetoothDevice selectedDeviceInformation;

        public BluetoothDevice SelectedDeviceInformation
        {
            get { return selectedDeviceInformation; }
            set
            {
                selectedDeviceInformation = value;
                OnPropertyChanged();
                if (selectedDeviceInformation == null)
                    return;

                OnSelectedDevice(value);

                SelectedDeviceInformation = null;
            }
        }
        private async void OnSelectedDevice(BluetoothDevice device)
        {
            try
            {
                if (device == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(DeviceInformationPage)}?{nameof(DeviceInformationPage.Device)}={device.Address}");
            }
            catch (Exception e)
            {
                await UserDialogs.Instance.AlertAsync(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    okText: AppResources.OK
                );
            }
        }

        public BluetoothDevice selectedEnumeratorDeviceInformation;
        public BluetoothDevice SelectedEnumeratorDeviceInformation
        {
            get { return selectedEnumeratorDeviceInformation; }
            set
            {
                selectedEnumeratorDeviceInformation = value;
                OnPropertyChanged();
                if (selectedEnumeratorDeviceInformation == null)
                    return;

                OnSelectedEnumeratorDevice(value);

                selectedEnumeratorDeviceInformation = null;
            }
        }
        private async void OnSelectedEnumeratorDevice(BluetoothDevice device)
        {
            try
            {
                if (device == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(DeviceInformationPage)}?{nameof(DeviceInformationPage.Device)}={device.Address}");
            }
            catch (Exception e)
            {
                await UserDialogs.Instance.AlertAsync(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    okText: AppResources.OK
                );
            }
        }
        //Permission Read and Write to External Storage
        public async Task<bool> PermissionsGrantedAsync()
        {
            var ReadstoragePermissionStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();

            if (ReadstoragePermissionStatus != PermissionStatus.Granted)
            {
                var status = await Permissions.RequestAsync<Permissions.StorageRead>();
                return status == PermissionStatus.Granted;
            }
            var WritestoragePermissionStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            if (WritestoragePermissionStatus != PermissionStatus.Granted)
            {
                var status = await Permissions.RequestAsync<Permissions.StorageWrite>();
                return status == PermissionStatus.Granted;
            }
            var locationPermissionStatus = await Permissions.CheckStatusAsync<Permissions.LocationAlways>();

            if (locationPermissionStatus != PermissionStatus.Granted)
            {
                var status = await Permissions.RequestAsync<Permissions.LocationAlways>();
                return status == PermissionStatus.Granted;
            }
            return true;
        }


        [RelayCommand]
        private async Task SyncUploadSupervisorRegistration()
        {
            if (IsBusyUpload)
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

                IsBusyUpload = true;
                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());
                var Verificationvisitsdata = new VerificationVisitsExport();

                //Enumerator Details
                var EnumeratorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                var SupervisorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", EnumeratorDetails.Id.ToString());
                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", SupervisorDevice.DeviceId.ToString());
                var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
                var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
                var awaiting = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var householddata = App.Database.GetAllTableRows<Registration>("Registration", "StatusId", approved.Id.ToString(), rejected.Id.ToString())
                    .Where(c => c.SurveyConsentedId == consented.Id || c.SurveyConsentedId == 0).ToList();

                var syncedRecords = 0;
                if (householddata.Any() && householddata.Count > 0)
                {

                    var toSync = householddata.Count();

                    foreach (var item in householddata)
                    {
                        //Supervisor Details
                        var mandatorysupervisordetails = new SecurityCheckVM();
                        mandatorysupervisordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        mandatorysupervisordetails.UserName = EnumeratorDetails.UserName;
                        mandatorysupervisordetails.EnumerationAreaId = EnumeratorDetails.EnumerationAreaId;
                        mandatorysupervisordetails.DeviceInfo = GetDeviceInfo();

                        var householdDetails = AutoMapModel.AutoMapTo<Registration, SupervisorRegistrationVM>(item);

                        var model = new SupervisorDataUploadPostVm
                        {
                            Household = householdDetails,
                            SupervisorDetails = mandatorysupervisordetails,
                        };


                        var jsondata = JsonConvert.SerializeObject(model);

                        var feedback = await _api.PostSupervisorHouseholdRecords(model, Settings.Current.AccessToken);
                        if (feedback.SuccessStatus == true && feedback.Error == null && feedback.Description == null)
                        {
                            syncedRecords += 1;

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
                                    await App.Database.DeleteAsync(subItem3);
                                }
                            }

                            var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", item.Id.ToString());
                            if (householdMonthsAwayReg != null)
                            {
                                foreach (var subItem4 in householdMonthsAwayReg)
                                {
                                    await App.Database.DeleteAsync(subItem4);
                                }
                            }

                            var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", item.Id.ToString());
                            if (householdService != null)
                            {
                                foreach (var subItem5 in householdService)
                                {
                                    await App.Database.DeleteAsync(subItem5);
                                }
                            }

                            var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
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
                                }
                            }

                            var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", item.Id.ToString());
                            if (householdXctics != null)
                            {
                                foreach (var subItem7 in householdXctics)
                                {
                                    await App.Database.DeleteAsync(subItem7);
                                }
                            }

                            var verificationvisitsdata = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "HouseholdId", item.Id.ToString());
                            if (verificationvisitsdata != null)
                            {
                                if (verificationvisitsdata != null)
                                {
                                    foreach (var subItem9 in verificationvisitsdata)
                                    {
                                        await App.Database.DeleteAsync(subItem9);
                                    }
                                }
                            }
                            Settings.LastSync = DateTime.UtcNow;
                        }
                        else
                        {
                            var msg = $"An Error Occurred.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete for Household Records.  {syncedRecords} of {toSync} Records  were Uploaded. \nKindly Ensure that All Data is Uploaded.";
                            }
                            else
                            {
                                await App.Current.MainPage.DisplayAlert(
                                title: AppResources.Syncdata,
                                message: msg,
                                 AppResources.OK);
                            }

                            IsBusyUpload = false;
                        }
                    }


                    var response = "";
                    if (toSync == syncedRecords)
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";
                    if (toSync != syncedRecords)
                        response = $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. Kindly Ensure that All Data is Uploaded.";

                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationSuccessful,
                    message: response,
                     AppResources.OK);

                    IsBusyUpload = false;

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync}  records households successfully uploaded.";
                        await App.Current.MainPage.DisplayAlert(title: AppResources.UploadComplete, message: successMessage, AppResources.OK);
                        Settings.LastSync = DateTime.UtcNow;
                        IsBusyUpload = false;
                    }
                    else
                    {
                        Title = AppResources.NoDataUploaded;
                        var alertMessage = AppResources.NoDatatoShare;
                        await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                        IsBusyUpload = false;
                    }
                }
                else
                {
                    Title = AppResources.NoDataUploaded;
                    var alertMessage = AppResources.NoDatatoShare;
                    await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                    IsBusyUpload = false;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(Message = $"The Upload failed. \n {ex.Message}.Detailed Error:- {ex.StackTrace}", "Unable to Upload", "OK");
                IsBusyUpload = false;
            }
            finally
            {
                IsBusyUpload = false;
            }
        }

        public async Task<VerificationVisitsExport> GetVerificationVisitData()
        {
            var returnModel = new VerificationVisitsExport();
            var verificationvisitsdata = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold").ToList();
            if (verificationvisitsdata != null)
            {
                List<Registration> HouseholdsHolder = new List<Registration>();
                List<VerificationVisitHousehold> VerificationVisitsHouseholds = new List<VerificationVisitHousehold>();
                var consented = App.Database.SystemCodeDetailGetByCode("BA", "No");
                foreach (var item in verificationvisitsdata)
                {
                    // new Household Details
                    var localdata = App.Database.GetAllTableRows<Registration>("Registration", "Id", item.HouseholdId.ToString(), item.VerifiedHouseholdId.ToString());
                    if (localdata != null)
                    {
                        foreach (var singlehousehold in localdata)
                        {

                            singlehousehold.SurveyConsentedId = consented.Id;

                            //New Verification Visit details
                            var householdvisits = (VerificationVisitHousehold)item;
                            VerificationVisitsHouseholds.Add(householdvisits);

                            //New Household details
                            var household = (Registration)singlehousehold;
                            HouseholdsHolder.Add(household);


                        }
                    }
                }
                if (HouseholdsHolder != null && VerificationVisitsHouseholds != null)
                {
                    returnModel.VerificationVisitHouseholds = VerificationVisitsHouseholds;
                    returnModel.Households = HouseholdsHolder;

                }
            }
            return returnModel;
        }
        public static string EncryptString(string key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }
        public static string DecryptString(string key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        private bool _isBusyUpload = false;

        public bool IsBusyUpload
        {
            get
            {
                return _isBusyUpload;
            }
            set
            {
                SetProperty(ref _isBusyUpload, value);
            }
        }

        private bool _isBusyImport = false;

        public bool IsBusyImport
        {
            get
            {
                return _isBusyImport;
            }
            set
            {
                SetProperty(ref _isBusyImport, value);
            }
        }

        private bool _isBusyUploads = false;

        public bool IsBusyUploads
        {
            get
            {
                return _isBusyUploads;
            }
            set
            {
                SetProperty(ref _isBusyUploads, value);
            }
        }



        private bool _isBusyIndicator = false;

        public bool IsBusyIndicator
        {
            get
            {
                return _isBusyIndicator;
            }
            set
            {
                SetProperty(ref _isBusyIndicator, value);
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
        private async Task SyncEnumeratorDownloadRegistration()
        {
            if (IsBusyImport)
                return;



            IsBusyImport = true;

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



                RegistrationDownloadDataResponse enumeratorResult = new RegistrationDownloadDataResponse();


                try
                {
                    var households = App.Database.GetTableRows<Registration>("Registration");
                    var householdsCharacteristics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics");
                    var AllHouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember");
                    var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset");
                    var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome");
                    var AllhouseholdMonthAway = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway");
                    var AllhouseholdService = App.Database.GetTableRows<HouseholdService>("HouseholdService");
                    var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Username", Settings.UserName);

                    if (households != null && households.Any())
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                         AppResources.OK);
                        return;
                    }

                    if (householdsCharacteristics != null && householdsCharacteristics.Any())
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                        AppResources.OK);
                        return;
                    }

                    if (AllhouseholdAsset != null && AllhouseholdAsset.Any())
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                         AppResources.OK);
                        return;
                    }

                    if (AllhouseholdMonthAway != null && AllhouseholdMonthAway.Any())
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                         AppResources.OK);
                        return;
                    }

                    if (AllHouseholdMembers != null && AllHouseholdMembers.Any())
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                         AppResources.OK);
                        return;
                    }

                    if (AllhouseholdService != null && AllhouseholdService.Any())
                    {
                        IsBusyUpload = false;
                        await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                        message: AppResources.DataAlreadyOnDevice,
                         AppResources.OK);
                        return;
                    }

                    var enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName);

                    var settingsCurrent = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "PAGESIZE");
                    if (settingsCurrent != null)
                    {
                        PageSize = Convert.ToInt32(settingsCurrent.Value);
                    }

                    var model = new DownloadQuery
                    {
                        UserName = enumerator.UserName.ToString(),
                        PageSize = PageSize,
                        PageNumber = PageNumber
                    };


                    enumeratorResult = await _api.DownloadRejectedEnumeratorRegistrationListByCentre(model, Settings.Current.AccessToken);
                    if (enumeratorResult != null && enumeratorResult.Households.Count > 0)
                    {
                        try
                        {


                            Settings.Current.LastDownloadOn = DateTime.UtcNow;
                            var pendingverifications = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
                            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                            var rejectedhouseholds = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
                            var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
                            var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                            if (enumeratorResult.Households != null && enumeratorResult.Households.Count() > 0)
                            {
                                foreach (var item in enumeratorResult.Households.Distinct())
                                {

                                    if (!string.IsNullOrEmpty(item.IdentificationPhoto))
                                    {
                                        string fileName = Guid.CreateVersion7() + "_" + "identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                        fileName += ".jpg";

                                        var imagelink = Constants.BaseMisLink + Constants.AllImages + item.IdentificationPhoto;

                                        using (HttpClient client = new HttpClient())
                                        {
                                            HttpResponseMessage response = await client.GetAsync(imagelink);
                                            if (response != null && response.StatusCode == HttpStatusCode.OK)
                                            {
                                                byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();

                                                item.IdentificationPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);

                                            }
                                        }
                                    }

                                    if (item.StatusId == rejectedhouseholds.Id && item.TypeId != 2)
                                    {
                                        item.NumberOfHouseholdMembers = item.HouseholdMembers.Where(c => c.HouseholdId == item.Id).ToList().Count();
                                        item.SurveyConsentedId = 0;
                                        item.SupervisorComments = "Supervisor Comments: " + item.SupervisorComments;
                                        item.StatusId = rejectedhouseholds.Id;
                                        await App.Database.AddOrUpdateAsync(item);
                                    }
                                    else
                                    {
                                        item.NumberOfHouseholdMembers = item.HouseholdMembers.Where(c => c.HouseholdId == item.Id).ToList().Count();
                                        item.SurveyConsentedId = 0;
                                        item.SupervisorComments = "Supervisor Comments: " + item.SupervisorComments;
                                        item.StatusId = awaitingreview.Id;
                                        await App.Database.AddOrUpdateAsync(item);
                                    }

                                    if (enumeratorResult.VerificationVisitHouseholds != null && enumeratorResult.VerificationVisitHouseholds.Count > 0)
                                    {
                                        foreach (var visit in enumeratorResult.VerificationVisitHouseholds)
                                        {
                                            var household = App.Database.GetTableRows<Registration>("Registration", "Srn", item.Srn.ToString()).FirstOrDefault();

                                            if (visit != null && visit.HouseholdId == item.Id)
                                            {
                                                visit.IdentityNumber = item.IdentityNumber;
                                                visit.FirstName = item.FirstName;
                                                visit.LastName = item.LastName;
                                                visit.Srn = item.Srn;
                                                visit.OtherNames = item.OtherNames;
                                                visit.PhoneNumber = item.PhoneNumber;
                                                visit.Address = item.Address;
                                                visit.verified = true;
                                                visit.Reassigned = true;
                                                visit.IsApplicantHeadId = visit.IsApplicantHeadId;
                                                visit.StatusId = pendingverifications.Id;
                                                visit.EnumeratorId = logggedInEnumerator.Id;
                                                await App.Database.AddOrUpdateAsync(visit);
                                            }

                                            if (household != null && visit != null && visit.VerifiedHouseholdId == item.Id)
                                            {
                                                visit.VerifiedHouseholdId = household.Id;
                                                visit.IdentityNumber = item.IdentityNumber;
                                                visit.IdentityNumber = item.IdentityNumber;
                                                visit.FirstName = item.FirstName;
                                                visit.LastName = item.LastName;
                                                visit.Srn = item.Srn;
                                                visit.OtherNames = item.OtherNames;
                                                visit.PhoneNumber = item.PhoneNumber;
                                                visit.Address = item.Address;
                                                visit.verified = true;
                                                visit.Reassigned = true;
                                                visit.IsApplicantHeadId = visit.IsApplicantHeadId;
                                                visit.StatusId = pendingverifications.Id;
                                                visit.EnumeratorId = logggedInEnumerator.Id;
                                                await App.Database.AddOrUpdateAsync(visit);
                                            }
                                        }
                                    }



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

                                    //Names dictionary
                                    var availableNames = App.Database.GetTableRows<MasterName>("MasterName")
                                                                          .Select(x => x.Name?.Trim())
                                                                          .Where(x => !string.IsNullOrWhiteSpace(x))
                                                                          .ToHashSet(StringComparer.OrdinalIgnoreCase);


                                    if (item.HouseholdMembers != null && item.HouseholdMembers.Count > 0)
                                    {
                                        foreach (var member in item.HouseholdMembers)
                                        {

                                            if (!string.IsNullOrEmpty(member.IdentificationPhoto))
                                            {
                                                string fileName = Guid.CreateVersion7() + "_" + "identityPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                                fileName += ".jpg";

                                                var imagelink = Constants.BaseMisLink + Constants.AllImages + member.IdentificationPhoto;

                                                using (HttpClient client = new HttpClient())
                                                {
                                                    HttpResponseMessage response = await client.GetAsync(imagelink);
                                                    if (response != null && response.StatusCode == HttpStatusCode.OK)
                                                    {
                                                        byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();

                                                        member.IdentificationPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);
                                                    }
                                                }
                                            }


                                            if (!string.IsNullOrEmpty(member.PassportPhoto))
                                            {
                                                string fileName = Guid.CreateVersion7() + "_" + "PassportPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                                                fileName += ".jpg";

                                                var imagelink = Constants.BaseMisLink + Constants.AllImages + member.PassportPhoto;

                                                using (HttpClient client = new HttpClient())
                                                {
                                                    HttpResponseMessage response = await client.GetAsync(imagelink);
                                                    if (response != null && response.StatusCode == HttpStatusCode.OK)
                                                    {
                                                        byte[] imagebytes = await response.Content.ReadAsByteArrayAsync();

                                                        member.PassportPhoto = await LoadPhotoStreamAsync(imagebytes, fileName);
                                                    }
                                                }
                                            }


                                            // List of names from the member to check against the existing ones
                                            var namesToCheck = new[]
                                            {
                                                member.FirstName,
                                                member.MiddleName,
                                                member.LastName,
                                                member.OtherNames,
                                                member.MotherFirstName,
                                                member.MotherMiddleName,
                                                member.MotherLastName,
                                                member.MotherOtherNames
                                            };

                                            //Name to be availlabe in  names dictionary
                                            foreach (var name in namesToCheck)
                                            {
                                                var trimmedName = name?.Trim();

                                                if (!string.IsNullOrWhiteSpace(trimmedName) && !availableNames.Contains(trimmedName))
                                                {
                                                    await App.Database.AddOrUpdateProposedName(trimmedName, Settings.Current.EnumeratorId);

                                                    // Add the name to HashSet to prevent adding again during this loop
                                                    availableNames.Add(trimmedName);
                                                }
                                            }

                                            await App.Database.AddOrUpdateAsync(member);


                                          

                                            //disabilities
                                            if (member.MemberDisabilities != null && member.MemberDisabilities.Count > 0)
                                            {
                                                foreach (var disability in member.MemberDisabilities)
                                                {
                                                    await App.Database.AddOrUpdateAsync(disability);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                IsBusyImport = false;
                                await App.Current.MainPage.DisplayAlert(
                                title: "No Household Data",
                                message: "Shared Supervisor Records could not be found. Ensure that the Supervisor Uploads the records before you Sync",
                                 AppResources.OK);
                            }
                        }
                        catch (Exception ex)
                        {
                            IsBusyImport = false;
                            await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                             message: AppResources.ErrorOccured + ex.ToString(),
                             AppResources.OK);
                        }

                        Settings.Current.LastSyncDown = DateTime.UtcNow;

                        Settings.Current.HasSyncedDataDownwards = true;

                        await App.Current.MainPage.DisplayAlert(
                        title: "Household Data Downloaded Successfully ",
                        message: "Households Data has been Downloaded Successfully. " + enumeratorResult.Households.Count + " household(s) records downloaded.",
                        AppResources.OK);
                    }
                    else
                    {
                        IsBusyImport = false;
                        await App.Current.MainPage.DisplayAlert(
                       title: "No Household Data",
                       message: "Shared Supervisor Records could not be found. Ensure that the Supervisor Uploads the records before you Sync",
                        AppResources.OK);
                    }
                }
                catch (Exception ex)
                {
                    IsBusyImport = false;
                    await App.Current.MainPage.DisplayAlert(title: AppResources.OK, message: ex.Message, AppResources.OK);
                }
            }
            catch (Exception ex)
            {
                IsBusyImport = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.UnabletoSync,
                message: AppResources.SyncFailedDescription + ex.Message,
                 AppResources.OK);
            }
            finally
            {
                IsBusyImport = false;
                await Task.FromResult(0);
            }
        }


        // upload data captured by enumerator
        [RelayCommand]
        private async Task SyncUploadEnumeratorRegistration()
        {
            if (IsBusyUploads)
                return;


            IsBusyUploads = true;

            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.SyncFailed,
                     message: AppResources.OfflineText,
                      AppResources.OK);
                    IsBusyUploads = false;
                    return;
                }

                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "Username", Settings.UserName.ToString());

                var Verificationvisitsdata = new VerificationVisitsExport();

                //Enumerator Details
                var EnumeratorDetails = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());

                var EnumeratorDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", EnumeratorDetails.Id.ToString());

                var DevicesDetails = App.Database.GetTableRow<Devices>("Devices", "Id", EnumeratorDevice.DeviceId.ToString());

                var awaitingReview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");

                var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var householddata = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingReview.Id.ToString()).Where(c => c.SurveyConsentedId == consented.Id && c.TypeId == 1).ToList();

                if (householddata != null && householddata.Any())
                {
                    var toSync = householddata.Count;

                    var syncedRecords = 0;

                    var width = Constants.ImageWidth;

                    var height = Constants.ImageHeight;


                    List<Registration> HouseholdsHolder = new List<Registration>();

                    foreach (var item in householddata)
                    {

                        var household = (Registration)item;

                        if (household.IdentificationPhoto != null)
                        {
                            var capturedPhoto = ReadFile(household.IdentificationPhoto);

                            if (capturedPhoto != null)
                            {
                                capturedPhoto = ImageResizer.ResizeImageAndroid(capturedPhoto, width, height);

                                if (capturedPhoto != null)
                                    household.IdentificationPhoto = Convert.ToBase64String(capturedPhoto);
                            }

                        }

                        List<RegistrationMember> CurrentHouseholdMembers = new List<RegistrationMember>();

                        //Supervisor Details
                        var mandatoryenumeratordetails = new SecurityCheckVM();
                        mandatoryenumeratordetails.DeviceSerial = DevicesDetails.SerialNumber;
                        mandatoryenumeratordetails.UserName = EnumeratorDetails.UserName;
                        mandatoryenumeratordetails.EnumerationAreaId = EnumeratorDetails.EnumerationAreaId;
                        mandatoryenumeratordetails.DeviceInfo = GetDeviceInfo();


                        var householdDetails = AutoMapModel.AutoMapTo<Registration, RegistrationVM>(household);

                        var AllHouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());

                        foreach (var member in AllHouseholdMembers)
                        {
                            if (!string.IsNullOrEmpty(member.IdentificationPhoto))
                            {
                                var membercapturedPhoto = ReadFile(member.IdentificationPhoto);
                                if (membercapturedPhoto != null)
                                {
                                    membercapturedPhoto = ImageResizer.ResizeImageAndroid(membercapturedPhoto, width, height);

                                    if (membercapturedPhoto != null)
                                        member.IdentificationPhoto = Convert.ToBase64String(membercapturedPhoto);
                                }

                            }

                            if (!string.IsNullOrEmpty(member.PassportPhoto))
                            {
                                var passportphoto = ReadFile(member.PassportPhoto);
                                if (passportphoto != null)
                                {

                                    passportphoto = ImageResizer.ResizeImageAndroid(passportphoto, width, height);

                                    if (passportphoto != null)
                                        member.PassportPhoto = Convert.ToBase64String(passportphoto);
                                }
                            }

                            //Member Disabilities
                            member.MemberDisabilities = new List<RegistrationMemberDisability>();

                            var memberdisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", member.Id.ToString());
                            member.MemberDisabilities = memberdisabilities;



                            member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();

                            //Household Member Fingers
                            var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());

                         

                            CurrentHouseholdMembers.Add(member);
                        }



                        var characteristics = new List<HouseholdCharacteristics>();

                        var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                        var AllhouseholdAsset = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                        var AllhouseholdIncome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                        var AllhouseholdService = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                        var Enumerator = App.Database.GetTableRows<Enumerator>("Enumerator", "Username", Settings.UserName);
                        var proposednames = App.Database.GetTableRows<ProposedMasterName>("ProposedMasterName");

                        var model = new DataSharingPostVm
                        {
                            Household = householdDetails,
                            ProposedNames = proposednames,
                            SecurityDetails = mandatoryenumeratordetails
                        };


                        //Household Assets
                        model.Household.HouseholdAssets = new();
                        model.Household.HouseholdAssets = AllhouseholdAsset;

                        //Household Characteristics
                        model.Household.HouseholdCharacteristics = new();
                        model.Household.HouseholdCharacteristics = householdcharacteristics;

                        //Household Income
                        model.Household.HouseholdIncomes = new List<HouseholdIncome>();
                        model.Household.HouseholdIncomes = AllhouseholdIncome;

                        //Household Services
                        model.Household.HouseholdServices = new HouseholdService();
                        model.Household.HouseholdServices = AllhouseholdService;

                        //Household Members
                        model.Household.HouseholdMembers = new List<RegistrationMember>();
                        model.Household.HouseholdMembers = CurrentHouseholdMembers;



                        var jsondata = JsonConvert.SerializeObject(model);



                        var feedback = await _api.PostHouseholdRegistration(model, Settings.Current.AccessToken);

                        if (feedback.SuccessStatus == true && feedback.HouseholdId != null)
                        {
                            Settings.Current.LastSync = DateTime.UtcNow;


                            syncedRecords += 1;

                            //Enumerator Details
                            var stats = App.Database.GetTableRows<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic");

                            if (stats != null)
                            {
                                foreach (var stat in stats)
                                {
                                    await App.Database.DeleteAsync(stat);
                                }
                            }

                            //Insert statistics
                            if (feedback.EnumeratorStatistics != null)
                            {
                                foreach (var stat in feedback.EnumeratorStatistics)
                                {
                                    await App.Database.CreateAsync(stat);
                                }
                            }


                            //Household
                            await App.Database.DeleteAsync(item);

                            var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString());
                            if (householdAssetReg != null)
                            {

                                foreach (var item2 in householdAssetReg)
                                {
                                    await App.Database.DeleteAsync(item2);
                                }
                            }

                            var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString());
                            if (householdIncomeReg != null)
                            {
                                foreach (var item3 in householdIncomeReg)
                                {
                                    await App.Database.DeleteAsync(item3);
                                }
                            }

                            var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString());
                            if (householdService != null)
                            {
                                foreach (var item4 in householdService)
                                {
                                    await App.Database.DeleteAsync(item4);
                                }
                            }

                            var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString());
                            if (householdMembers != null)
                            {
                                foreach (var item5 in householdMembers)
                                {
                                    await App.Database.DeleteAsync(item5);
                                }
                            }

                            var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString());
                            if (householdXctics != null)
                            {
                                foreach (var item6 in householdXctics)
                                {
                                    await App.Database.DeleteAsync(item6);
                                }
                            }

                            var memberfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "Id", household.Id.ToString());
                            if (memberfingers != null)
                            {
                                foreach (var item8 in memberfingers)
                                {
                                    await App.Database.DeleteAsync(item8);
                                }
                            }

                            var householdReg = App.Database.GetTableRows<Registration>("Registration", "Id", household.Id.ToString());
                            if (householdReg != null)
                            {
                                foreach (var item7 in householdReg)
                                {
                                    await App.Database.DeleteAsync(item7);
                                }
                            }

                            Settings.LastSync = DateTime.UtcNow;
                        }
                        else
                        {
                            var msg = $"An Error Occurred during data upload.\nReason : {feedback.ErrorDescription} \n Upload has been Stopped.\n Kindly ensure that all data has been uploaded";
                            if (syncedRecords > 0)
                            {

                                msg += $"Partial Upload Complete.  {syncedRecords} of {toSync} Records  were Uploaded. \n Kindly Ensure that All Data is Uploaded.\n";
                            }
                            else
                            {
                                msg += "No data uploaded.";
                                await App.Current.MainPage.DisplayAlert(
                                 title: AppResources.Syncdata,
                                 message: msg,
                               AppResources.OK);
                            }

                            IsBusyUploads = false;
                            continue;
                        }
                    }

                    var response = "";
                    if (toSync == syncedRecords)
                    {
                        response = $"Upload was Successful.  {syncedRecords} of {toSync} Records  were Uploaded";

                        await App.Current.MainPage.DisplayAlert(title: AppResources.OperationSuccessful, message: response,
                         AppResources.OK);

                        IsBusyUploads = false;
                    }

                    if (syncedRecords > 0)
                    {
                        var successMessage = $"{syncedRecords} of {toSync} registered households successfully uploaded.";
                        await App.Current.MainPage.DisplayAlert(title: AppResources.UploadComplete, message: successMessage, AppResources.OK);

                        Settings.LastSync = DateTime.UtcNow;
                        IsBusyUploads = false;
                    }
                    else
                    {
                        Title = AppResources.NoDataUploaded;
                        var alertMessage = AppResources.NoApprovedRegistrationUploaded;
                        await App.Current.MainPage.DisplayAlert(title: Title, message: alertMessage, AppResources.OK);
                        IsBusyUploads = false;
                    }
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.HouseholdRegistrationsNotInitiated, message: AppResources.HouseholdRegistrationsNotInitiatedAlert, AppResources.OK);
                }
                IsBusyUploads = false;
            }
            catch (Refit.ApiException ex)
            {
                var errorMessage = $"Status Code: {ex.StatusCode} \n Message: {ex.Message} \n Content: {ex.Content} \n InnerException: {ex.InnerException} \n StackTrace: {ex.StackTrace} \n";
                await App.Current.MainPage.DisplayAlert("Sync Failed!", $"Household Details could not be synced,Error Message:\n {errorMessage}", "OK");
                IsBusyUploads = false;
            }
            catch (HttpRequestException ex)
            {
                var message = "HTTP Request Exception: " + ex.Message;
                var innerException = string.Empty;
                var exceptionreasons = string.Empty;
                if (ex.InnerException is System.IO.IOException ioException)
                {
                    innerException = "Inner Exception: " + ioException.Message;
                    if (ioException.Message.Contains("Connection reset by peer"))
                    {
                        exceptionreasons = "Connection reset by peer. Server may be experiencing issues.";
                    }
                }
                IsBusyUploads = false;
                await App.Current.MainPage.DisplayAlert("Sync Failed!", $"The Household Upload failed, Household Details could not be  synced. Please try again later.{message}-\n{innerException}\n{exceptionreasons}", "OK");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(Message = $"The Household  Upload failed. \n {ex.Message}", "Unable to Upload", "OK");
                IsBusyUploads = false;
            }
        }


        public string GetQueryString(object obj)
        {
            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return String.Join("&", properties.ToArray());
        }

        public static bool IsBase64String(string base64)
        {
            Span<byte> buffer = new Span<byte>(new byte[base64.Length]);
            return Convert.TryFromBase64String(base64, buffer, out int bytesParsed);
        }


        public static new byte[] ReadFile(string filePath)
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


        [RelayCommand]
        private async Task GoBackHome()
        {
            try
            {
                await Shell.Current.GoToAsync($"//{nameof(HomePage)}", true);
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }

        public async Task<bool> IsInternetAvailableAsync()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;

            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(5); // Set timeout
                var response = await client.GetAsync("https://www.google.com");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
