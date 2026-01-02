
using Acr.UserDialogs;
using Android.Bluetooth;
using Android.Content.Res;
using Android.Locations;
using Android.Net.Wifi;
using BaxMIS.Mobile.Interface;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using Java.Lang;
using Java.Util.Concurrent;
using MessagePack;
using MvvmHelpers;
using Newtonsoft.Json;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Interface;
using QA.Mobile.Models;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.Translations;
using QA.Mobile.ViewModels.DataDownload;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;
using System.Data;
using System.Data.SqlTypes;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;
using static Android.Icu.Util.LocaleData;
using static Android.Net.Wifi.WifiConfiguration;
using static Android.Provider.ContactsContract.CommonDataKinds;
using static AndroidX.ConstraintLayout.Core.Motion.Utils.HyperSpline;
using static QA.Mobile.Services.BluetoothService;

namespace QA.Mobile.ViewModels
{
    public partial class OfflineDataExchangeViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<BluetoothDeviceVm> PairedDevices = new();
        public ObservableRangeCollection<BluetoothDeviceVm> allpaireddevices = new();

        private readonly PeerToPeerSenderService _receiver;
        private readonly BluetoothService _bluetoothService;
        public readonly HouseholdProcessingService _householdservice;
        private readonly IApi _api;
        private TcpListener? _listener;
        public OfflineDataExchangeViewModel(string? address, IApi api)
        {
            _householdservice = new HouseholdProcessingService(ApiService.Instance);

            _bluetoothService = new BluetoothService();

            _receiver = new PeerToPeerSenderService();

            _api = api;
        }

        public async Task StartAsync(int port = 5555, CancellationToken token = default)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();

            while (!token.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(token);
                _ = Task.Run(() => HandleClient(client, token));
            }
        }


        private async Task HandleClient(TcpClient client, CancellationToken token)
        {
            try
            {
                client.ReceiveTimeout = 10000;
                using var stream = client.GetStream();

                // 1. Read length prefix
                byte[] lengthBytes = new byte[4];
                await stream.ReadAsync(lengthBytes, 0, 4, token);
                int length = BitConverter.ToInt32(lengthBytes, 0);

                // 2. Read compressed bytes
                byte[] buffer = new byte[length];

                int totalRead = 0;

                while (totalRead < length)
                {
                    int bytesRead = await stream.ReadAsync(buffer, totalRead, length - totalRead, token);
                    if (bytesRead == 0) break;
                    totalRead += bytesRead;
                }

                // 3. Decompress + Deserialize
                var decompressed = CompressionUtils.Decompress(buffer);
                var data = MessagePackSerializer.Deserialize<DataExchangeResponse>(decompressed);

                Console.WriteLine($"✅ Received household: {data.Household} ({data.Household.HouseholdMembers.Count} members)");

                // 4. Acknowledge
                byte[] ack = Encoding.UTF8.GetBytes("ACK");
                await stream.WriteAsync(ack, 0, ack.Length, token);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"❌ Server Error: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }


        public async Task<DataExchangeResponse> SendAsync(DataExchangeResponse data, string serverIp, int port = 5555, int retryCount = 3)
        {
            var dataExchangeResponse = new DataExchangeResponse();
            for (int attempt = 1; attempt <= retryCount; attempt++)
            {
                try
                {
                    var client = new TcpClient();
                    var connectTask = client.ConnectAsync(serverIp, port);
                    var status = await Task.WhenAny(connectTask, Task.Delay(3000));

                    if (status != connectTask)
                    {
                        client.Dispose();
                        dataExchangeResponse.Error = "Connection Timeout";
                        dataExchangeResponse.ErrorDescription = $"Failed to connect to {serverIp}:{port} after {attempt} attempts. Please check the server status or your network connection.";
                    }

                    //Await the actual connectTask to throw if it failed
                    await connectTask;

                    using var stream = client.GetStream();

                    //Serialize + compress
                    var raw = MessagePackSerializer.Serialize(data, MessagePack.Resolvers.ContractlessStandardResolver.Options);
                    var compressed = CompressionUtils.Compress(raw);

                    byte[] lengthBytes = BitConverter.GetBytes(compressed.Length);

                    //Send header
                    await stream.WriteAsync(lengthBytes, 0, 4);
                    //Send payload
                    await stream.WriteAsync(compressed, 0, compressed.Length);


                    //Process the Responses
                    // 1. Read the 4-byte length header
                    byte[] responselengthBytes = new byte[4];
                    int readHeader = await stream.ReadAsync(responselengthBytes, 0, 4);
                    if (readHeader != 4)
                    {
                        dataExchangeResponse.Error = "Wrong Response Header";
                        dataExchangeResponse.ErrorDescription = $"Expected 4 bytes, but got {readHeader} bytes. Please check the server response.";
                        return dataExchangeResponse;
                    }

                    int responseLength = BitConverter.ToInt32(responselengthBytes, 0);
                    // 2. Read the response body of expected length
                    byte[] compressedResponse = new byte[responseLength];
                    int totalRead = 0;
                    while (totalRead < responseLength)
                    {
                        int bytesRead = await stream.ReadAsync(compressedResponse, totalRead, responseLength - totalRead);
                        if (bytesRead == 0)
                        {
                            dataExchangeResponse.Error = "Connection Closed Prematurely";
                            dataExchangeResponse.ErrorDescription = $"Connection closed before full response was read. Expected {responseLength} bytes, but only read {totalRead} bytes.";
                            return dataExchangeResponse;
                        }
                        totalRead += bytesRead;
                    }

                    // 3. Decompress
                    byte[] decompressed = CompressionUtils.Decompress(compressedResponse);

                    // 4. Deserialize MessagePack response
                    dataExchangeResponse = MessagePackSerializer.Deserialize<DataExchangeResponse>(decompressed, MessagePack.Resolvers.ContractlessStandardResolver.Options);

                    return dataExchangeResponse;
                }
                catch (System.Exception ex)
                {
                    if (attempt == retryCount)
                    {
                        dataExchangeResponse.Error = "Connection Error";
                        dataExchangeResponse.ErrorDescription = $"Failed to connect to {serverIp}:{port} after {retryCount} attempts. Reason: {ex.Message}";
                        return dataExchangeResponse;
                    }
                    await Task.Delay(1000); // wait before retry
                }
            }

            return dataExchangeResponse;
        }

        public void Stop()
        {
            _listener?.Stop();
        }
        public Enumerator Recipient { get; set; }

        public async void PopulateAllPairedDevices()
        {
            try
            {

                BluetoothDevice? paireddevice = null;

                var status = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<BluetoothConnectPermission>();
                }

                var devices = App.Database.GetTableRows<Devices>("Devices").ToList();
                if (devices.Any())
                {
                    var allDevices = new List<BluetoothDeviceVm>();
                    foreach (var device in devices)
                    {
                        if (BluetoothAdapter.DefaultAdapter != null && BluetoothAdapter.DefaultAdapter.IsEnabled && !string.IsNullOrEmpty(device.BluetoothAddress))
                        {
                            paireddevice = BluetoothAdapter.DefaultAdapter.BondedDevices.Where(x => x?.Address == device.BluetoothAddress).FirstOrDefault();
                        }

                        var enumerator = App.Database.GetTableRow<EnumeratorDevice>("EnumeratorDevice", "DeviceId", device.Id.ToString());
                        if (enumerator != null)
                        {
                            var enumeratorInfo = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", enumerator.EnumeratorId.ToString());
                            if (paireddevice != null)
                            {

                                if (enumeratorInfo != null)
                                {
                                    var deviceVm = new BluetoothDeviceVm
                                    {
                                        DeviceName = device.Name,
                                        Address = paireddevice.Address,
                                        Alias = paireddevice.Alias,
                                        FullName = enumeratorInfo.FullName ?? "NOT REGISTERED"
                                    };

                                    allDevices.Add(deviceVm);
                                }
                            }
                            else
                            {
                                // Device is not paired, you can handle this case if needed
                                var deviceVm = new BluetoothDeviceVm
                                {
                                    DeviceName = device.Name,
                                    Address = device.BluetoothAddress,
                                    Alias = "NOT PAIRED",
                                    FullName = enumeratorInfo.FullName ?? "NOT REGISTERED"
                                };
                                allDevices.Add(deviceVm);
                            }

                        }
                    }

                    AllPairedDevices.ReplaceRange(allDevices);
                }

            }
            catch (System.Exception ex)
            {
                UserDialogs.Instance.AlertAsync(
                title: AppResources.ErrorOccuredPairedDevices,
                message: AppResources.ErrorOccuredPairedDevicesDescription + " " + ex.ToString(),
                okText: AppResources.OK);
                return;
            }
        }

        public BluetoothDevice GetSelectedDeviceInfomation(string address)
        {
            if (!string.IsNullOrEmpty(address))
            {
                var loggedinuser = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.Current.UserName.ToString());
                var Device = App.Database.GetTableRow<Devices>("Devices", "BluetoothAddress", address.ToString());
                if (Device != null)
                {
                    DeviceInformation = BluetoothAdapter.DefaultAdapter.BondedDevices.Where(x => x.Address == Device.BluetoothAddress).FirstOrDefault();
                    return DeviceInformation;
                }
                else
                {
                    UserDialogs.Instance.AlertAsync(
                    title: "Missing Enumerator Bluetooth Address",
                    message: "The Enumerator Device Selected has nto been paired and Bonded with your Device. Please Pair the Device before sharing the data",
                    okText: AppResources.OK);
                    return null; ;
                }
            }
            else
            {
                return null;
            }
        }
        public BluetoothDeviceVm selectedDeviceInformation;
        public BluetoothDeviceVm SelectedDeviceInformation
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
        private async void OnSelectedDevice(BluetoothDeviceVm device)
        {
            try
            {
                if (device == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(DeviceInformationPage)}?{nameof(DeviceInformationPage.Device)}={device.Address}");
            }
            catch (System.Exception e)
            {
                await UserDialogs.Instance.AlertAsync(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    okText: AppResources.OK
                );
            }
        }

        public BluetoothDeviceVm selectedSupervisorDeviceInformation;
        public BluetoothDeviceVm SelectedSupervisorDeviceInformation
        {
            get { return selectedSupervisorDeviceInformation; }
            set
            {
                selectedSupervisorDeviceInformation = value;
                OnPropertyChanged();
                if (selectedSupervisorDeviceInformation == null)
                    return;

                OnSelectedSupervisorDevice(value);

                selectedSupervisorDeviceInformation = null;
            }
        }
        private async void OnSelectedSupervisorDevice(BluetoothDeviceVm device)
        {
            try
            {
                if (device == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(SupervisorDeviceInformationPage)}?{nameof(SupervisorDeviceInformationPage.Device)}={device.Address}");
            }
            catch (System.Exception e)
            {
                await UserDialogs.Instance.AlertAsync(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    okText: AppResources.OK
                );
            }
        }
        public BluetoothDevice DeviceInformation { get; set; }

        public ObservableRangeCollection<BluetoothDeviceVm> AllPairedDevices
        {
            get => allpaireddevices;
            set => SetProperty(ref allpaireddevices, value);
        }
        public async Task<bool> PermissionsGrantedAsync()
        {
            var storagereadPermissionStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            var storagewritePermissionStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
            if (storagereadPermissionStatus != PermissionStatus.Granted)
            {
                var readstatus = await Permissions.RequestAsync<Permissions.StorageRead>();
                return readstatus == PermissionStatus.Granted;

            }
            if (storagewritePermissionStatus != PermissionStatus.Granted)
            {
                var writestatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
                return writestatus == PermissionStatus.Granted;

            }
            return true;

        }
        public async Task<bool> CheckBluetoothStatus()
        {
            BluetoothAdapter bluetoothAdapter = BluetoothAdapter.DefaultAdapter;
            if (!bluetoothAdapter.IsEnabled)
            {
                bluetoothAdapter.Enable();
                return false;
            }
            else
            {
                return true;
            }
        }

        [RelayCommand]
        public async Task ShareData()
        {
            IsBusy = true;

            var status = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<BluetoothConnectPermission>();
            }

            if (!await PermissionsGrantedAsync())
            {
                await UserDialogs.Instance.AlertAsync(
                title: AppResources.LocationPermission,
                message: AppResources.LocationPermissionDescription,
                okText: AppResources.OK);
                IsBusy = false;
                return;
            }
         
            
            if (BluetoothAdapter.DefaultAdapter.BondedDevices.Count < 1)
            {
                IsBusy = false;
                await UserDialogs.Instance.AlertAsync(
                title: AppResources.UnavaillablePairedDevices,
                message: AppResources.UnavaillablePairedDevicesDescription,
                okText: AppResources.OK);
                return;
            }

            try
            {
                BluetoothDevice device = DeviceInformation;

                var dataexchange = await _bluetoothService.ExecuteShareHouseholdsData(device);
                if (dataexchange != null && !string.IsNullOrEmpty(dataexchange.Error))
                {
                    await UserDialogs.Instance.AlertAsync(
                    title: "Error Sharing Household Data",
                    message: $"The connection to the device: {DeviceInformation.Name}  could not be established. The Household data could not be shared: Recipient Response. {dataexchange.ErrorDescription}. Kindly Try Again Later.",
                    okText: AppResources.OK);
                    IsBusy = false;
                    return;
                }
                else
                {
                    await UserDialogs.Instance.AlertAsync(
                    title: AppResources.ConnectionEstabblished,
                    message: $"Connection with the device {DeviceInformation.Name} has been established and Data successfully shared. Kindly Confirm that the data has been successfully sent and received by the recipient on the Device",
                    okText: AppResources.OK);
                    IsBusy = false;
                    return;
                }
            }
            catch (System.Exception ex)
            {
                await UserDialogs.Instance.AlertAsync(
                title: "Error Sending Data",
                message: "There was an error while sending the data to the device. Please try again later. Error: " + ex.Message,
                okText: AppResources.OK);
                IsBusy = false;
                return;
            }
        }


        [RelayCommand]
        public async Task ShareDataViaHotSpot()
        {
            try
            {
                IsBusy = true;

                DataExchangeResponse dataExchange = new();

                var recepientdetails = App.Database.GetTableRows<Enumerator>("Enumerator", "Id", Settings.Current.EnumeratorId.ToString()).FirstOrDefault();
                if (recepientdetails == null)
                {
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert("Enumerator Not Found", "The selected enumerator details could not be found. Please select a valid enumerator.", "OK");
                    return;
                }

                //Household Records to be shared
                var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                var householdsrecords = new List<Registration>();
                householdsrecords = App.Database.GetTableRows<Registration>("Registration", "StatusId", awaitingreview.Id.ToString()).ToList();

                //Declined Registrations
                var pendingReview = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
                var declinedhouseholdsrecords = new List<DeclinedRegistration>();
                declinedhouseholdsrecords = App.Database.GetTableRows<DeclinedRegistration>("DeclinedRegistration", "StatusId", pendingReview.Id.ToString()).ToList();

                //Security Details
                var assigneddevice = App.Database.GetTableRows<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", recepientdetails.Id.ToString()).FirstOrDefault();
                if (assigneddevice == null || assigneddevice.DeviceId <= 0)
                {
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert("Device Not Assigned", "The selected enumerator does not have a device assigned. Please assign a device before sharing data.", "OK");
                    return;
                }

                var DevicesDetails = App.Database.GetTableRows<Devices>("Devices", "Id", assigneddevice.DeviceId.ToString()).FirstOrDefault();

                if (DevicesDetails == null || string.IsNullOrEmpty(DevicesDetails.SerialNumber))
                {
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert("Device Not Found", "The assigned device details could not be found. Please check the device assignment.", "OK");
                    return;
                }
                var securitydetails = new SecurityCheckVM();
                securitydetails.DeviceSerial = DevicesDetails.SerialNumber;
                securitydetails.UserName = recepientdetails.UserName;
                securitydetails.EnumerationAreaId = recepientdetails.EnumerationAreaId;
                securitydetails.DeviceInfo = GetDeviceInfo();


                bool IsValid(DataExchangeResponse response) =>
                    response != null &&
                    string.IsNullOrEmpty(response.Error) &&
                    !string.IsNullOrEmpty(response.HouseholdUniqueId);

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
                        if (respondentfingerprints != null && respondentfingerprints.Any())
                        {
                            foreach (var finger in respondentfingerprints)
                            {
                                if (!string.IsNullOrEmpty(finger.Bmp))
                                {
                                    var BmpBytes = ReadFile(finger.Bmp);
                                    if (BmpBytes != null)
                                    {
                                        finger.BmpImage = BmpBytes;
                                        finger.Bmp = null;
                                    }
                                       
                                }

                                if (!string.IsNullOrEmpty(finger.Wsq))
                                {
                                    var WsqBytes = ReadFile(finger.Wsq);
                                    if (WsqBytes != null)
                                    {
                                        finger.WsqImage = WsqBytes;
                                        finger.Wsq = null;
                                    }  
                                }

                                if (!string.IsNullOrEmpty(finger.Iso))
                                {

                                    var IsoBytes = ReadFile(finger.Iso);
                                    if (IsoBytes != null)
                                    {
                                        finger.IsoImage = IsoBytes;
                                        finger.Iso = null;
                                    } 
                                }

                                finger.RespondentHouseholdId = household.Id;
                                household.RespondentFingerprints.Add(finger);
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
                              
                                //Household Member Fingers
                                var memberfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", member.Id.ToString());
                                if (memberfingerprints != null && memberfingerprints.Any())
                                {
                                    foreach (var finger in memberfingerprints)
                                    {
                                        if (!string.IsNullOrEmpty(finger.Bmp))
                                        {
                                            var BmpBytes = ReadFile(finger.Bmp);
                                            if (BmpBytes != null)
                                            {
                                                finger.BmpImage = BmpBytes;
                                                finger.Bmp = null;
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(finger.Wsq))
                                        {
                                            var WsqBytes = ReadFile(finger.Wsq);
                                            if (WsqBytes != null)
                                            {
                                                finger.WsqImage = WsqBytes;
                                                finger.Wsq = null;
                                            }  
                                        }

                                        if (!string.IsNullOrEmpty(finger.Iso))
                                        {
                                            var IsoBytes = ReadFile(finger.Iso);
                                            if (IsoBytes != null)
                                            {
                                                finger.IsoImage = IsoBytes;
                                                finger.Iso = null;
                                            }
                                        }

                                        finger.HouseholdMemberId = member.Id;
                                        finger.RespondentHouseholdId = member.HouseholdId;
                                        member.HouseholdMemberFingerPrints.Add(finger);
                                        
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
                        if (allassets != null && allassets.Any())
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
                        dataExchange = new DataExchangeResponse
                        {
                            Household = household,
                            EnumeratorUserName = Settings.Current.UserName,
                            SecurityDetails = securitydetails,
                        };


                        var ipAddress = _receiver.GetHotspotIpAddress();
                        if (string.IsNullOrEmpty(ipAddress) || ipAddress == "0.0.0.0")
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert("Invalid IP Address", "The IP address of the device is invalid. Please ensure the device is connected to a hotspot and try again.", "OK");
                            return;
                        }


                        var connected = await IsConnectionAvailable(ipAddress, 5555);
                        if (!connected)
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert("Connection Failed", $"Unable to reach device at {ipAddress}:{5555}", "OK");
                            return;
                        }

                        //Share Data
                        var response = await SendAsync(dataExchange, ipAddress);

                        if (IsValid(response))
                        {
                            syncedRecords++;
                            await _householdservice.DeleteHouseholdRecord(household);
                        }
                        else
                        {
                            if (response?.RejectedHouseholds != null && response.RejectedHouseholds.Any())
                            {
                                var rejectedExchange = new DataExchangeResponse
                                {
                                    RejectedHouseholds = new List<Registration>(),
                                    EnumeratorUserName = Settings.Current.UserName
                                };

                                foreach (var rejected in response.RejectedHouseholds)
                                {
                                    var retryResult = await _householdservice.ProccesesSharedHousehold(rejected);
                                    if (IsValid(retryResult))
                                    {
                                        syncedRecords++;
                                        rejectedExchange.RejectedHouseholds.Add(rejected);
                                    }

                                    var retryResponse = await SendAsync(rejectedExchange, ipAddress);
                                    if (IsValid(retryResponse))
                                    {
                                        syncedRecords++;
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(response?.Error) || !string.IsNullOrEmpty(response?.ErrorDescription))
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert($"Error Sharing Data: {response.Error}", $"{response.ErrorDescription}", AppResources.OK);
                            }
                        }
                    }

                    //Check for declined households
                    if (declinedhouseholdsrecords != null && declinedhouseholdsrecords.Any())
                    {
                        foreach (var household in declinedhouseholdsrecords)
                        {
                            //Exchange Format
                            dataExchange = new DataExchangeResponse
                            {
                                DeclinedHousehold = household,
                                EnumeratorUserName = Settings.Current.UserName,
                                SecurityDetails = securitydetails,
                            };
                            var ipAddress = _receiver.GetHotspotIpAddress();
                            if (string.IsNullOrEmpty(ipAddress) || ipAddress == "0.0.0.0")
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert("Invalid IP Address", "The IP address of the device is invalid. Please ensure the device is connected to a hotspot and try again.", "OK");
                                return;
                            }

                            var connected = await IsConnectionAvailable(ipAddress, 5555);
                            if (!connected)
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert("Connection Failed", $"Unable to reach device at {ipAddress}:{5555}", "OK");
                                return;
                            }

                            //Share Data
                            var response = await SendAsync(dataExchange, ipAddress);
                            if (IsValid(response))
                            {
                                syncedRecords++;
                                await App.Database.DeleteAsync<DeclinedRegistration>(household);
                            }
                            else
                            {
                                if (response?.RejectedHouseholds != null && response.RejectedHouseholds.Any())
                                {
                                    var rejectedExchange = new DataExchangeResponse
                                    {
                                        RejectedHouseholds = new List<Registration>(),
                                        EnumeratorUserName = Settings.Current.UserName
                                    };

                                    foreach (var rejected in response.RejectedHouseholds)
                                    {
                                        var retryResult = await _householdservice.ProccesesSharedHousehold(rejected);
                                        if (IsValid(retryResult))
                                        {
                                            syncedRecords++;
                                            rejectedExchange.RejectedHouseholds.Add(rejected);
                                        }

                                        var retryResponse = await SendAsync(rejectedExchange, ipAddress);
                                        if (IsValid(retryResponse))
                                        {
                                            syncedRecords++;
                                        }
                                    }
                                }

                                if (!string.IsNullOrEmpty(response?.Error) || !string.IsNullOrEmpty(response?.ErrorDescription))
                                {
                                    IsBusy = false;
                                    await App.Current.MainPage.DisplayAlert($"Error Sharing Data: {response.Error}", $"{response.ErrorDescription}",
                                        AppResources.OK);
                                }
                            }
                        }
                    }
                    //Display the result
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert("Data Synchronization Completed", $"Successfully Synchronized {syncedRecords} household record{(syncedRecords == 1 ? "" : "s")}",
                        AppResources.OK);
                }
                else if (declinedhouseholdsrecords != null && declinedhouseholdsrecords.Any())
                {
                    foreach (var household in declinedhouseholdsrecords)
                    {
                        //Exchange Format
                        dataExchange = new DataExchangeResponse
                        {
                            DeclinedHousehold = household,
                            EnumeratorUserName = Settings.Current.UserName,
                            SecurityDetails = securitydetails,
                        };
                        var ipAddress = _receiver.GetHotspotIpAddress();
                        if (string.IsNullOrEmpty(ipAddress) || ipAddress == "0.0.0.0")
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert("Invalid IP Address", "The IP address of the device is invalid. Please ensure the device is connected to a hotspot and try again.", "OK");
                            return;
                        }


                        var connected = await IsConnectionAvailable(ipAddress, 5555);
                        if (!connected)
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert("Connection Failed", $"Unable to reach device at {ipAddress}:{5555}", "OK");
                            return;
                        }

                        //Share Data
                        var response = await SendAsync(dataExchange, ipAddress);
                        if (IsValid(response))
                        {
                            syncedRecords++;
                            await App.Database.DeleteAsync<DeclinedRegistration>(household);
                        }
                        else
                        {
                            if (response?.RejectedHouseholds != null && response.RejectedHouseholds.Any())
                            {
                                var rejectedExchange = new DataExchangeResponse
                                {
                                    RejectedHouseholds = new List<Registration>(),
                                    EnumeratorUserName = Settings.Current.UserName
                                };

                                foreach (var rejected in response.RejectedHouseholds)
                                {
                                    var retryResult = await _householdservice.ProccesesSharedHousehold(rejected);
                                    if (IsValid(retryResult))
                                    {
                                        syncedRecords++;
                                        rejectedExchange.RejectedHouseholds.Add(rejected);
                                    }

                                    var retryResponse = await SendAsync(rejectedExchange, ipAddress);
                                    if (IsValid(retryResponse))
                                    {
                                        syncedRecords++;
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(response?.Error) || !string.IsNullOrEmpty(response?.ErrorDescription))
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert($"Error Sharing Data: {response.Error}", $"{response.ErrorDescription}",
                                    AppResources.OK);
                            }
                        }
                    }
                }
                else
                {
                    var emptyExchange = new DataExchangeResponse
                    {
                        RejectedHouseholds = new List<Registration>(),
                        EnumeratorUserName = Settings.Current.UserName,
                        SecurityDetails = securitydetails,
                    };


                    var ipAddress = _receiver.GetHotspotIpAddress();
                    var connected = await IsConnectionAvailable(ipAddress, 5555);
                    if (!connected)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert("Connection Failed", $"Unable to reach device at {ipAddress}:{5555}", "OK");
                        return;
                    }
                    //shared data
                    var response = await SendAsync(emptyExchange, ipAddress);
                    if (response?.RejectedHouseholds != null)
                    {
                        foreach (var rejected in response.RejectedHouseholds)
                        {
                            var retryResult = await _householdservice.ProccesesSharedHousehold(rejected);
                            if (IsValid(retryResult))
                            {
                                syncedRecords++;
                                emptyExchange.RejectedHouseholds.Add(rejected);
                            }
                        }

                        var retryResponse = await SendAsync(emptyExchange, ipAddress);
                        if (IsValid(retryResponse))
                        {
                            syncedRecords += emptyExchange.RejectedHouseholds.Count();
                        }
                    }

                    if (!string.IsNullOrEmpty(response?.Error) || !string.IsNullOrEmpty(response?.ErrorDescription))
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert($"Error Sharing Data: {response.Error}", $"{response.ErrorDescription}",
                            AppResources.OK);
                    }

                    IsBusy = false;

                    await App.Current.MainPage.DisplayAlert("Data Synchronization Completed",  $"Successfully Synchronized {syncedRecords} household records",
                        AppResources.OK);
                }

                IsBusy = false;
            }
            catch (System.Exception ex)
            {
                IsBusy = false;
                await UserDialogs.Instance.AlertAsync(
                    title: AppResources.ErrorOccured,
                    message: $"An error occurred while sharing data: {ex.Message}",
                    okText: AppResources.OK);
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
        private async Task SyncDownloadAssignedHouseholds()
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

                List<Registration> assignedHouseholds = new();

                int downloadedRecords = 0;

                try
                {


                    var alldownloadedhouseholds = await App.Database.GetTableRowsAsync<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic");

                    var DownloadedHouseholds = new List<DownloadedHouseholdsVm>();

                    if (alldownloadedhouseholds == null || !alldownloadedhouseholds.Any())
                    {
                        var registeredHousehold = await App.Database.GetTableRowsAsync<Registration>("Registration");

                        DownloadedHouseholds = registeredHousehold
                            .Select(r => new DownloadedHouseholdsVm
                            {
                                ThirdPartySampleDetailId = r.ThirdPartySampleDetailId
                            })
                            .ToList();
                    }
                    else
                    {
                        DownloadedHouseholds = alldownloadedhouseholds
                            .Select(h => new DownloadedHouseholdsVm
                            {
                                ThirdPartySampleDetailId = h.ThirdPartySampleDetailId
                            })
                            .ToList();
                    }

                    var enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName);
                    var settingsCurrent = await App.Database.GetTableRowAsync<SystemSettings>("SystemSettings", "key", "PAGESIZE");
                    if (settingsCurrent != null)
                    {
                        PageSize = Convert.ToInt32(settingsCurrent.Value);
                    }

                    var model = new DownloadQuery
                    {
                        UserName = enumerator.UserName.ToString(),
                        PageSize = PageSize,
                        PageNumber = PageNumber,
                        DownloadedHouseholds = DownloadedHouseholds
                    };

                    assignedHouseholds = await _api.GetAssignedThirdPartyHouseholds(model, Settings.Current.AccessToken);
                   
                    if (assignedHouseholds != null && assignedHouseholds.Count > 0)
                    {
                        try
                        {
                            var pendingregistration = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
                           
                            foreach (var item in assignedHouseholds.Distinct())
                            {
                                var household = await App.Database.GetTableRowAsync<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "ThirdPartySampleDetailId", item.ThirdPartySampleDetailId.ToString());
                                if (household == null)
                                {
                                    var registeredhousehold = await App.Database.GetTableRowAsync<Registration>("Registration", "ThirdPartySampleDetailId", item.ThirdPartySampleDetailId.ToString());
                                    if (registeredhousehold == null)
                                    {
                                        downloadedRecords++;
                                        item.Id = 0;
                                        item.SurveyConsentedId = 0;
                                        item.ThirdPartySampleDetailId = item.ThirdPartySampleDetailId;
                                        item.EnumeratorId = Settings.Current.EnumeratorId;
                                        item.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                                        item.TypeId = 1;
                                        item.StatusId = pendingregistration.Id;
                                        await App.Database.CreateAsync(item);

                                        var householdstatistic = new EnumeratorHouseholdsStatistic
                                        {
                                            Id = 0,
                                            EnumeratorId = Settings.Current.EnumeratorId,
                                            HouseholdUniqueId = item.UniqueId,
                                            EnumerationAreaId = item.EnumerationAreaId,
                                            StatusId = pendingregistration.Id,
                                            HouseholdSize = item.HouseholdMembers != null ? item.HouseholdMembers.Count : 0,
                                            CreatedOn = DateTime.UtcNow,
                                            DeclinedRegistration = false,
                                            ThirdPartySampleDetailId = item.ThirdPartySampleDetailId
                                        };

                                        await App.Database.CreateAsync(householdstatistic);
                                    } 
                                    else if (registeredhousehold.GpsLatitude == null && registeredhousehold.GpsLongitude == null)
                                    {
                                        registeredhousehold.GpsLatitude = item.GpsLatitude;
                                        registeredhousehold.GpsLongitude = item.GpsLongitude;
                                        registeredhousehold.GpsAltitude = item.GpsAltitude;
                                        await App.Database.UpdateAsync(registeredhousehold);
                                    }
                                }
                            }
                        }
                        catch (System.Exception ex)
                        {
                            await App.Current.MainPage.DisplayAlert(title: AppResources.SyncFailed,
                            message: AppResources.ErrorOccured + ex.ToString(),
                            AppResources.OK);
                        }

                        Settings.Current.LastSyncDown = DateTime.UtcNow;

                        Settings.Current.HasSyncedDataDownwards = true;

                        await App.Current.MainPage.DisplayAlert(
                        title: "Household Data Downloaded Successfully ",
                        message: "Households Data has been Downloaded Successfully. " + downloadedRecords + " household(s) records downloaded.",
                        AppResources.OK);
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(
                        title: "No Household Data",
                        message: "Assigned Households Records could not be found. Ensure that the Supervisor have assigned you registration Households.",
                         AppResources.OK);
                    }
                }
                catch (System.Exception ex)
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.OK,
                    message: ex.Message,
                    AppResources.OK);
                }
            }
            catch (System.Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.UnabletoSync,
                message: AppResources.SyncFailedDescription + ex.Message, AppResources.OK);
            }
            finally
            {
                IsBusy = false;
                await Task.FromResult(0);
            }
        }

        public async Task<bool> IsConnectionAvailable(string ipAddress, int port, int timeoutMs = 2000)
        {
            try
            {
                using var tcpClient = new TcpClient();
                var connectTask = tcpClient.ConnectAsync(ipAddress, port);
                var timeoutTask = Task.Delay(timeoutMs);

                var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                return completedTask == connectTask && tcpClient.Connected;
            }
            catch
            {
                return false;
            }
        }

    }
}


