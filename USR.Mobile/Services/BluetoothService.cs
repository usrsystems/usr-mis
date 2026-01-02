using Acr.UserDialogs;
using Android.App;
using Android.Bluetooth;
using Android.Content;
using Android.Database;
using Android.Database.Sqlite;
using Android.Locations;
using Android.OS;
using Android.Runtime;
using Android.Views.Accessibility;
using CommunityToolkit.Maui.Alerts;
using FFImageLoading;
using GoogleGson;
using Java.IO;
using Newtonsoft.Json;
using Org.Json;
using Plugin.ValidationRules.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;
using USR.Mobile.ViewModels.DataDownload;
using static Android.Provider.MediaStore;
using static QRCoder.PayloadGenerator;

namespace USR.Mobile.Services
{
    public class BluetoothService : LocalBaseViewModel, IBluetoothService
    {
        public ObservableCollection<IDeviceDetails> scannedDevices = new ObservableCollection<IDeviceDetails>();

        public ObservableCollection<BluetoothDevice> PairedDevices = new ObservableCollection<BluetoothDevice>();

        public ObservableCollection<BluetoothDevice> UnPairedDevices = new ObservableCollection<BluetoothDevice>();

        public BluetoothDeviceReciever reciever;
        public ObservableCollection<IDeviceDetails> ScannedDevices { get => scannedDevices; set => scannedDevices = value; }

        CancellationTokenSource cancellationToken = new CancellationTokenSource();

        private static BluetoothService _instance;
        public static BluetoothService Instance => _instance ??= new BluetoothService();

        public event Action<double>? ProgressChanged;


        public void ReportProgress(double progress)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                ProgressChanged?.Invoke(progress);
            });
        }

        public BluetoothService()
        {

        }

        public async Task<ObservableCollection<BluetoothDevice>> StartScan()
        {
            try
            {
                bool granted = await RequestBluetoothPermissionsAsync();
                if (granted)
                {

                    if (!BluetoothAdapter.DefaultAdapter.IsDiscovering)
                    {
                        BluetoothAdapter.DefaultAdapter.StartDiscovery();

                        if (BluetoothAdapter.DefaultAdapter != null && BluetoothAdapter.DefaultAdapter.IsEnabled)
                        {
                            foreach (var pairedDevice in BluetoothAdapter.DefaultAdapter.BondedDevices)
                            {
                                PairedDevices.Add(pairedDevice);
                            }


                            return PairedDevices;
                        }
                        else
                        {
                            return null;
                        }
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static void RequestPairing(BluetoothDevice device, Activity activity)
        {
            Intent intent = new Intent("android.bluetooth.device.action.PAIRING_REQUEST");
            intent.PutExtra("android.bluetooth.device.extra.DEVICE", device);
            intent.PutExtra("android.bluetooth.device.extra.PAIRING_VARIANT", 0); ;
            activity.StartActivity(intent);
        }

        public class BluetoothScanPermission : Permissions.BasePlatformPermission
        {
            public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
                new List<(string, bool)>
                { ("android.permission.BLUETOOTH_SCAN", true)
                }.ToArray();
        }

        public static async Task<bool> RequestBluetoothPermissionsAsync()
        {
            if (DeviceInfo.Platform != DevicePlatform.Android)
                return true;

            var statusScan = await Permissions.RequestAsync<BluetoothScanPermission>();
            var statusConnect = await Permissions.RequestAsync<BluetoothConnectPermission>();
            var statusLocation = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (statusScan == PermissionStatus.Granted &&
                statusConnect == PermissionStatus.Granted &&
                statusLocation == PermissionStatus.Granted)
            {
                return true;
            }

            //   await App.Current.MainPage.DisplayAlert(
            //    "Permissions Needed",
            //    "Please grant Bluetooth and Location permissions in Settings.",
            //    "OK");

            //AppInfo.ShowSettingsUI(); // Redirect to app settings
            return false;
        }


        public class BluetoothConnectPermission : Permissions.BasePlatformPermission
        {
            public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
                new List<(string, bool)>
                {("android.permission.BLUETOOTH_CONNECT", true)
                }.ToArray();
        }

        public async void SendData(BluetoothDevice device)
        {
            BluetoothDevice btDevice = BluetoothAdapter.DefaultAdapter.BondedDevices.Where(x => x.Name == device.Name).SingleOrDefault();
            ParcelUuid[] uuids = null;
            if (btDevice.FetchUuidsWithSdp())
            {
                uuids = btDevice.GetUuids();
            }
        }
        public async Task<ObservableCollection<BluetoothDevice>> GetAllUnpairedDevices()
        {
            Context context = Android.App.Application.Context;
            Intent intent = new Intent();

            BluetoothAdapter.DefaultAdapter.StartDiscovery();

            var action = BluetoothDevice.ActionFound;
            // Get the device
            if (BluetoothDevice.ActionFound.Equals(action))
            {
                // Get a device
                switch (action)
                {
                    case BluetoothDevice.ActionFound:
                        // Get the deviceS
                        var device = (BluetoothDevice)intent.GetParcelableExtra(BluetoothDevice.ExtraDevice);
                        if (device.BondState != Bond.Bonded)
                        {
                            UnPairedDevices.Add(device);
                        }

                        break;
                    default:
                        break;
                }
            }
            return UnPairedDevices;
        }

        public ObservableCollection<BluetoothDevice> UnPairedStartScan()
        {
            try
            {
                if (!BluetoothAdapter.DefaultAdapter.IsDiscovering) BluetoothAdapter.DefaultAdapter.StartDiscovery();
                {
                    BluetoothAdapter adapter = BluetoothAdapter.DefaultAdapter;
                    if (adapter.IsEnabled)
                    {
                    }
                }
                return UnPairedDevices;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<DataExchangeResponse> ExecuteShareHouseholdsData(BluetoothDevice device)
        {

            DataExchangeResponse dataExchange = new();

            try
            {
                BluetoothDevice btDevice = BluetoothAdapter.DefaultAdapter.BondedDevices.Where(x => x.Address == device.Address).FirstOrDefault();
               
                BluetoothDevice SelectedDevice = device;

                BluetoothAdapter bluetoothAdapter = BluetoothAdapter.DefaultAdapter;

                if (device == null)
                {
                    dataExchange.Error = "The Bluetooth Device is not selected";
                    dataExchange.ErrorDescription = "Please select a Bluetooth Device to share Household Data.";
                    return dataExchange;
                }

                var Device = App.Database.GetTableRow<Devices>("Devices", "BluetoothAddress", device.Address.ToString());
                if (Device == null)
                {
                    dataExchange.Error = "Bluetooth Address Not Found";
                    dataExchange.ErrorDescription = "Bluetooth address not found in the. Please ensure you are logged in as a valid User and the device is registered.";
                    return dataExchange;
                }
                var RegisteredDevice = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "DeviceId", Device.Id.ToString());
                if (RegisteredDevice == null)
                {
                    dataExchange.Error = "User Device Not Found";
                    dataExchange.ErrorDescription = "The selected device is not registered to a User. Please ensure you are logged in as a valid User and the device is registered.";
                    return dataExchange;
                }

                var recepientdetails = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", RegisteredDevice.EnumeratorId.ToString());
                if (recepientdetails == null)
                {
                    dataExchange.Error = "User Details Not Found";
                    dataExchange.ErrorDescription = "User details not found in the database. Please ensure you are logged in as a valid User.";
                    return dataExchange;
                }

                if (!btDevice.BondState.Equals(Bond.Bonded))
                {
                    dataExchange.Error = "Device not Bonded";
                    dataExchange.ErrorDescription = "The Device cannot receive data since its not Bonded";
                    return dataExchange;
                }
                // ask operation
                var confirm = await App.Current.MainPage.DisplayAlert("Confirm Sharing Data!", "Confirm Sharing of Household Data to:" + btDevice.Name + " " + "Kindly note that this ACTION CANNOT BE REVERSED. Due to Security reasons you will be required to RE-SELECT the device to share Household Data.", "Share", "Cancel");
                if (confirm)
                {


                    if (!bluetoothAdapter.IsEnabled)
                    {
                        Intent intent = new Intent(BluetoothAdapter.ActionRequestEnable);
                        Android.App.Application.Context.StartActivity(intent);
                        dataExchange.Error = "Bluetooth Is not Enabled";
                        dataExchange.ErrorDescription = "The Bluetooth is not enabled, please turn on Bluetooth to share Data";
                        return dataExchange;
                    }

                    try
                    {

                        Java.Util.UUID sppUuid = Java.Util.UUID.FromString("00001101-0000-1000-8000-00805f9b34fb");

                        

                        if(bluetoothAdapter.IsDiscovering)
                            bluetoothAdapter.CancelDiscovery(); // Cancel discovery to prevent connection issues


                        using var btSocket = btDevice.CreateRfcommSocketToServiceRecord(sppUuid);
                        if (btSocket == null)
                        {
                            dataExchange.Error = "Connection Failed";
                            dataExchange.ErrorDescription = "Could not create Bluetooth socket. Ensure the device is compatible.";
                            return dataExchange;
                        }


                        using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken.Token);
                        connectCts.CancelAfter(TimeSpan.FromSeconds(15)); // safety timeout

                        await Task.Run(() =>{ btSocket.Connect(); // Blocking call
                        }, connectCts.Token);


                        //Establish Bluetooth Connection with the Recipient
                        if (btSocket != null && btSocket.IsConnected)
                        {
                            await Task.Delay(1000);
                            // Wait for the connection to stabilize


                            //Household Records to be shared
                            var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "RPR");
                            var incorrectrejected = App.Database.SystemCodeDetailGetByCode("HRS", "INCH");
                            var incompleterejected = App.Database.SystemCodeDetailGetByCode("HRS", "INCP");
                            var householdsrecords = new List<Registration>();

                            if (recepientdetails.RoleName== "Supervisor")
                            {
                                householdsrecords = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();
                            }
                            else
                            {
                                householdsrecords = App.Database.GetTableRows<Registration>("Registration").Where(x => x.StatusId == rejected.Id || x.StatusId == incorrectrejected.Id || x.StatusId == incompleterejected.Id).ToList();
                            }

                            //complete Households registrations
                            int toSync = householdsrecords.Count;
                            int syncedRecords = 0;
                            if (householdsrecords != null && householdsrecords.Any())
                            {
                                foreach (var household in householdsrecords)
                                {

                                    var IdPhoto = ReadFile(household.IdentificationPhoto);
                                    if (IdPhoto != null)
                                        household.IdentificationImage = IdPhoto;

                                    var structurephoto = ReadFile(household.HouseholdStructurePhoto);
                                    if (structurephoto != null)
                                        household.HouseholdStructureImage = structurephoto;

                                    var slipphoto = ReadFile(household.TrackingSlipPhoto);
                                    if (slipphoto != null)
                                        household.TrackingSlipPhotoBytes = slipphoto;

                                    household.RespondentMissingFingerprints = new List<HouseholdMemberMissingFingerPrint>();
                                    //Household Respondent Missing Fingers
                                    var respondentmissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                                    if (respondentmissingfingerprints != null && respondentmissingfingerprints.Count > 0)
                                    {
                                        foreach (var missingfinger in respondentmissingfingerprints)
                                        {
                                            missingfinger.RespondentHouseholdId = household.Id;
                                            household.RespondentMissingFingerprints.Add(missingfinger);
                                        }
                                    }

                                    //Household Respondent Fingers
                                    household.RespondentFingerprints = new List<HouseholdMemberFingerPrint>();
                                    var respondentfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", household.Id.ToString()).Where(x => x.HouseholdMemberId is null).ToList();
                                    if (respondentfingerprints != null & respondentfingerprints.Any())
                                    {
                                        foreach (var finger in respondentfingerprints)
                                        {
                                            if (!string.IsNullOrEmpty(finger.Bmp))
                                            {
                                                var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                                if (FingerPrintJPEGImagePath != null)
                                                    finger.BmpImage = FingerPrintJPEGImagePath;
                                            }

                                            if (!string.IsNullOrEmpty(finger.Wsq))
                                            {
                                                var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                                if (FingerPrintTemplatePath != null)
                                                    finger.WsqImage = FingerPrintTemplatePath;
                                            }

                                            if (!string.IsNullOrEmpty(finger.Iso))
                                            {

                                                var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                                if (FingerPrintWSQImagePath != null)
                                                    finger.IsoImage = FingerPrintWSQImagePath;
                                            }

                                            if (finger != null && !string.IsNullOrEmpty(finger.Bmp) || !string.IsNullOrEmpty(finger.Wsq))
                                            {
                                                finger.RespondentHouseholdId = household.Id;
                                                household.RespondentFingerprints.Add(finger);
                                            }
                                        }
                                    }

                                    //Household Members
                                    household.HouseholdMembers = new List<RegistrationMember>();
                                    household.HouseholdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", household.Id.ToString()).ToList();

                                    if (household.HouseholdMembers != null && household.HouseholdMembers.Any())
                                    {
                                        foreach (var member in household.HouseholdMembers)
                                        {

                                            var idPhoto = ReadFile(member.IdentificationPhoto);
                                            if (idPhoto != null)
                                                member.IdentificationImage = idPhoto;

                                            var passport = ReadFile(member.PassportPhoto);
                                            if (passport != null)
                                                member.PassportImage = passport;



                                            //Member Disabilities
                                            member.MemberDisabilities = new List<RegistrationMemberDisability>();
                                            member.MemberDisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", member.Id.ToString()).ToList();

                                            //Member Fingerprints
                                            member.HouseholdMemberFingerPrints = new List<HouseholdMemberFingerPrint>();
                                            member.HouseholdMemberFingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString()).ToList();


                                            //Household Member Fingers
                                            var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                            if (memberfingerprints != null & memberfingerprints.Any())
                                            {
                                                foreach (var finger in memberfingerprints)
                                                {
                                                    if (!string.IsNullOrEmpty(finger.Bmp))
                                                    {
                                                        var FingerPrintJPEGImagePath = ReadFile(finger.Bmp);
                                                        if (FingerPrintJPEGImagePath != null)
                                                            finger.BmpImage = FingerPrintJPEGImagePath;
                                                    }

                                                    if (!string.IsNullOrEmpty(finger.Wsq))
                                                    {
                                                        var FingerPrintTemplatePath = ReadFile(finger.Wsq);
                                                        if (FingerPrintTemplatePath != null)
                                                            finger.WsqImage = FingerPrintTemplatePath;
                                                    }

                                                    if (!string.IsNullOrEmpty(finger.Iso))
                                                    {

                                                        var FingerPrintWSQImagePath = ReadFile(finger.Iso);
                                                        if (FingerPrintWSQImagePath != null)
                                                            finger.IsoImage = FingerPrintWSQImagePath;
                                                    }

                                                    if (finger != null && !string.IsNullOrEmpty(finger.Bmp) || !string.IsNullOrEmpty(finger.Wsq))
                                                    {
                                                        finger.HouseholdMemberId = member.Id;
                                                        member.HouseholdMemberFingerPrints.Add(finger);
                                                    }
                                                }
                                            }

                                            member.HouseholdMemberMissingFingerPrints = new List<HouseholdMemberMissingFingerPrint>();
                                            //Household Member Missing Fingers
                                            var membermissingfingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                            if (membermissingfingerprints != null && membermissingfingerprints.Count > 0)
                                            {
                                                foreach (var missingfinger in membermissingfingerprints)
                                                {
                                                    missingfinger.HouseholdMemberId = member.Id;
                                                    member.HouseholdMemberMissingFingerPrints.Add(missingfinger);
                                                }
                                            }
                                        }
                                    }

                                    //Household Characteristics
                                    household.HouseholdCharacteristics = new HouseholdCharacteristics();
                                    household.HouseholdCharacteristics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", household.Id.ToString()).FirstOrDefault();


                                    //Household HouseholdService
                                    household.HouseholdServices = new HouseholdService();
                                    household.HouseholdServices = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", household.Id.ToString()).FirstOrDefault();

                                    //Household HouseholdAssets
                                    household.HouseholdAssets = new List<HouseholdAsset>();
                                    var allassets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", household.Id.ToString()).ToList();
                                    if (allassets != null & allassets.Any())
                                    {
                                        foreach (var asset in allassets)
                                        {
                                            if (!string.IsNullOrEmpty(asset.AssetPhoto))
                                            {
                                                var assetimage = ReadFile(asset.AssetPhoto);
                                                if (assetimage != null)
                                                    asset.AssetPhotoBytes = assetimage;
                                            }
                                            household.HouseholdAssets.Add(asset);
                                        }
                                    }


                                    //Household HouseholdIncomes
                                    household.HouseholdIncomes = new List<HouseholdIncome>();
                                    household.HouseholdIncomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", household.Id.ToString()).ToList();


                                    //Household Approval Comments
                                    household.HouseholdApprovalComments = new List<HouseholdApprovalEntry>();
                                    household.HouseholdApprovalComments = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", household.Id.ToString()).ToList();


                                    //Household Random Survey Responses
                                    household.RandomSurveyResponses = new List<RandomSurveyResponse>();
                                    household.RandomSurveyResponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", household.Id.ToString()).ToList();

                                    //Household HouseholdFamilyTrees
                                    household.HouseholdFamilyTrees = new List<HouseholdFamilyTree>();
                                    household.HouseholdFamilyTrees = App.Database.GetTableRows<HouseholdFamilyTree>("HouseholdFamilyTree", "HouseholdId", household.Id.ToString()).ToList();

                                    //Reset Ids
                                    household.Id = 0;

                                    //Exchange Format
                                    dataExchange.Household = household;
                                    dataExchange.DeclinedHousehold = null;



                                     try
                                        {
                                            // 1. Serialize and compress DataExchange
                                            var jsonData = JsonConvert.SerializeObject(dataExchange);
                                            byte[] compressedBytes;
                                            using (var ms = new MemoryStream())
                                            {
                                                using (var gzip = new GZipStream(ms, CompressionMode.Compress, true))
                                                using (var writer = new StreamWriter(gzip))
                                                    await writer.WriteAsync(jsonData);
                                                compressedBytes = ms.ToArray();
                                            }

                                            // 2. Get socket streams
                                            var stream = btSocket.OutputStream;
                                            var input = btSocket.InputStream;
                                            using var reader = new StreamReader(input, Encoding.UTF8, leaveOpen: true);

                                            // 3. Send header (length of compressed JSON)
                                            byte[] lengthBytes = BitConverter.GetBytes(compressedBytes.Length);
                                            await stream.WriteAsync(lengthBytes, 0, 4, cancellationToken.Token);

                                            // 4. Send in chunks
                                            int chunkSize = 4096;
                                            int totalBytes = compressedBytes.Length;
                                            int bytesSent = 0;
                                            for (int offset = 0; offset < totalBytes; offset += chunkSize)
                                            {
                                                int toWrite = Math.Min(chunkSize, totalBytes - offset);
                                                await stream.WriteAsync(compressedBytes, offset, toWrite, cancellationToken.Token);
                                                bytesSent += toWrite;

                                                double progress = (double)bytesSent / totalBytes;
                                                BluetoothService.Instance.ReportProgress(progress);
                                            }

                                            await stream.FlushAsync(cancellationToken.Token);
                                            await Task.Delay(100);

                                            // 5. Wait for client response
                                            var clientResponseLine = await reader.ReadLineAsync();
                                            if (string.IsNullOrWhiteSpace(clientResponseLine))
                                            {
                                                dataExchange.Error = "No Response Received";
                                                dataExchange.ErrorDescription = "No data received from the supervisor.";
                                                return dataExchange;
                                            }

                                            // 6. Deserialize client response
                                        var finalExchangeResponse = JsonConvert.DeserializeObject<DataExchangeResponse>(clientResponseLine);
                                        if (finalExchangeResponse != null && finalExchangeResponse.HouseholdUniqueId != null)
                                        {
                                               BluetoothService.Instance.ReportProgress(1.0);
                                               syncedRecords += 1;
                                                var snackbar = Snackbar.Make($"Household Processed Successfully: Respondent Name: {finalExchangeResponse.ApplicantFullName}", null, "OK", TimeSpan.FromSeconds(4), null);
                                                snackbar.Show();

                                                //Delete the record
                                                //await  DeleteHouseholdRecord(household);
                                             }
                                            else
                                            {
                                                dataExchange.Error = "Invalid Accknowledgement";
                                                dataExchange.ErrorDescription = $"{finalExchangeResponse.ErrorDescription}. Please ensure the data is correctly shared with the supervisor";
                                                return dataExchange;
                                            }
                                        }
                                        catch (Java.IO.IOException ioEx)
                                        {
                                            dataExchange.Error = "Stream Write Error";
                                            dataExchange.ErrorDescription = $"Connection was lost while sending data. Reason: {ioEx.Message}";
                                            return dataExchange;
                                        }
                                        catch (Exception ex)
                                        {
                                            dataExchange.Error = "Bluetooth Exchange Failed";
                                            dataExchange.ErrorDescription = ex.Message;
                                            return dataExchange;
                                        }
                                    }
                               }

                            //Send Declined Households
                             var declinedhouseholdsrecords = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration").ToList();
                            if (declinedhouseholdsrecords.Any())
                            {
                                foreach (var declinedhousehold in declinedhouseholdsrecords)
                                {
                                    //exchange format
                                    dataExchange.DeclinedHousehold = declinedhousehold;
                                    dataExchange.Household = null;

                                    if (!bluetoothAdapter.IsEnabled)
                                    {
                                        Intent intent = new Intent(BluetoothAdapter.ActionRequestEnable);
                                        Android.App.Application.Context.StartActivity(intent);
                                    }

                                    // 1. Serialize and compress DataExchange
                                    var jsonData = JsonConvert.SerializeObject(dataExchange);
                                    byte[] compressedBytes;
                                    using (var ms = new MemoryStream())
                                    {
                                        using (var gzip = new GZipStream(ms, CompressionMode.Compress, true))
                                        using (var writer = new StreamWriter(gzip))
                                            await writer.WriteAsync(jsonData);
                                        compressedBytes = ms.ToArray();
                                    }

                                    // 2. Get socket streams
                                    var stream = btSocket.OutputStream;
                                    var input = btSocket.InputStream;
                                    using var reader = new StreamReader(input, Encoding.UTF8, leaveOpen: true);

                                    // 3. Send header (length of compressed JSON)
                                    byte[] lengthBytes = BitConverter.GetBytes(compressedBytes.Length);
                                    await stream.WriteAsync(lengthBytes, 0, 4, cancellationToken.Token);

                                    // 4. Send in chunks
                                    int chunkSize = 4096;
                                    int totalBytes = compressedBytes.Length;
                                    int bytesSent = 0;
                                    for (int offset = 0; offset < totalBytes; offset += chunkSize)
                                    {
                                        int toWrite = Math.Min(chunkSize, totalBytes - offset);
                                        await stream.WriteAsync(compressedBytes, offset, toWrite, cancellationToken.Token);
                                        bytesSent += toWrite;

                                        double progress = (double)bytesSent / totalBytes;
                                        BluetoothService.Instance.ReportProgress(progress);
                                    }

                                    await stream.FlushAsync(cancellationToken.Token);
                                    await Task.Delay(100);
                                    BluetoothService.Instance.ReportProgress(1.0);

                                    // 5. Wait for client response
                                    var clientResponseLine = await reader.ReadLineAsync();
                                    if (string.IsNullOrWhiteSpace(clientResponseLine))
                                    {
                                        dataExchange.Error = "No Response Received";
                                        dataExchange.ErrorDescription = "No data received from the supervisor.";
                                        return dataExchange;
                                    }

                                    var exchangeresponse = JsonConvert.DeserializeObject<DataExchangeResponse>(clientResponseLine);
                                    if (exchangeresponse != null && exchangeresponse.HouseholdUniqueId != null)
                                    {
                                        syncedRecords += 1;
                                        TimeSpan duration = TimeSpan.FromSeconds(4);
                                        var snackbar = Snackbar.Make($"Household Processed Successfully: Respondent Name: {exchangeresponse.ApplicantFullName}", null, "OK", duration, null);
                                        snackbar.Show();

                                        await App.Database.DeleteAsync(declinedhousehold);
                                    }
                                    else
                                    {
                                        dataExchange.Error = "No Response Received";
                                        dataExchange.ErrorDescription = "Household Data was sent to the supervisor, but acknowledgment was not received.";
                                        return dataExchange;
                                    }
                                }
                            }


                            var response = "";
                            if (toSync == syncedRecords)
                                response = $"Sharing was Successful.  {syncedRecords} of {toSync} Records  were Shared";

                            if (toSync != syncedRecords)
                                response = $"Partial Sharing.  {syncedRecords} of {toSync} Records  were Shared. Kindly Ensure that All Data is Shared with the Supervisor.";

                            await App.Current.MainPage.DisplayAlert(title: AppResources.OperationSuccessful, message: response, AppResources.OK);
                            return dataExchange;

                        }
                        else
                        {
                            dataExchange.Error = "Socket Connection Failed";
                            dataExchange.ErrorDescription = "Could not establish Bluetooth connection after multiple attempts.Receipient Bluetooth Connection timeout, Connection lost(Broken Pipe).Please retry.";
                            btSocket?.Close();//Close the Socket
                            return dataExchange;
                        }

                    }
                    catch (Java.IO.IOException ioEx)
                    {
                        dataExchange.Error = "Connection Error";
                        dataExchange.ErrorDescription = $"Connection lost (Broken Pipe) during ConnectAsync {ioEx.Message}. Please retry again.";
                        return dataExchange;
                    }
                    catch (Exception ex)
                    {
                        dataExchange.Error = "Connection Failed";
                        dataExchange.ErrorDescription = $"Bluetooth Connection Failed.Could not establish Bluetooth connection with receipient.{ex.Message }.";
                        return dataExchange;
                    }
                }

                else
                {
                    dataExchange.Error = "Connection Failed";
                    dataExchange.ErrorDescription = "Could not establish Bluetooth connection after multiple attempts.Receipient Bluetooth Connection timeout, Connection lost(Broken Pipe).Please retry.";
                    return dataExchange;
                }
            }
            catch (Java.IO.IOException ioEx)
            {
                dataExchange.Error = "Connection Error";
                dataExchange.ErrorDescription = $"Connection lost (Broken Pipe) {ioEx.Message}. Please retry again.";
                return dataExchange;
            }
            catch (Exception ex)
            {
                dataExchange.Error = "Connection Error";
                dataExchange.ErrorDescription = "Unexpected error during Bluetooth sharing." + ex.Message;
                return dataExchange;
            }
        }

        public async Task DeleteHouseholdRecord(Registration registration)
        {
            try
            {

                await App.Database.DeleteAsync(registration);

                var householdAssetReg = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", registration.Id.ToString());
                if (householdAssetReg != null)
                {
                    foreach (var subItem2 in householdAssetReg)
                    {
                        await App.Database.DeleteAsync(subItem2);
                    }
                }

                var householdIncomeReg = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", registration.Id.ToString());
                if (householdIncomeReg != null)
                {
                    foreach (var subItem3 in householdIncomeReg)
                    {
                        await App.Database.DeleteAsync(subItem3);
                    }
                }

                var householdMonthsAwayReg = App.Database.GetTableRows<HouseholdMonthAway>("HouseholdMonthAway", "HouseholdId", registration.Id.ToString());
                if (householdMonthsAwayReg != null)
                {
                    foreach (var subItem4 in householdMonthsAwayReg)
                    {
                        await App.Database.DeleteAsync(subItem4);
                    }
                }

                var householdService = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", registration.Id.ToString());
                if (householdService != null)
                {
                    foreach (var subItem5 in householdService)
                    {
                        await App.Database.DeleteAsync(subItem5);
                    }
                }

                var householdapprovals = App.Database.GetTableRows<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", registration.Id.ToString());
                if (householdapprovals != null)
                {
                    foreach (var approval in householdapprovals)
                    {
                        await App.Database.DeleteAsync(approval);
                    }
                }


                var householdrandomquestions = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", registration.Id.ToString());
                if (householdrandomquestions != null)
                {
                    foreach (var random in householdrandomquestions)
                    {
                        await App.Database.DeleteAsync(random);
                    }
                }

                var respondentfingers = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", registration.Id.ToString());
                if (respondentfingers != null)
                {
                    foreach (var finger in respondentfingers)
                    {
                        await App.Database.DeleteAsync(finger);
                    }
                }

                var respondentmissingfingers = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "RespondentHouseholdId", registration.Id.ToString());
                if (respondentmissingfingers != null)
                {
                    foreach (var finger in respondentmissingfingers)
                    {
                        await App.Database.DeleteAsync(finger);
                    }
                }


                var householdMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", registration.Id.ToString());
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

                var householdXctics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", registration.Id.ToString());
                if (householdXctics != null)
                {
                    foreach (var subItem7 in householdXctics)
                    {
                        await App.Database.DeleteAsync(subItem7);
                    }
                }
            }catch(Exception ex)
            {
                
               System.Console.WriteLine($"Error deleting household record: {ex.Message}");
            }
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
    }
}
