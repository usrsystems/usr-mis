using Acr.UserDialogs;
using Android.App;
using Android.Bluetooth;
using Android.Content;
using Android.Content.PM;
using Android.Locations;
using Android.OS;
using AndroidX.Core.App;
using CommunityToolkit.Maui.Alerts;
using Newtonsoft.Json;
using System.Text;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;
using static Microsoft.Maui.ApplicationModel.Permissions;
using static USR.Mobile.Services.BluetoothService;

namespace USR.Mobile.Platforms.Android
{
    [Service(Exported = true, ForegroundServiceType = ForegroundService.TypeLocation | ForegroundService.TypeDataSync | ForegroundService.TypeConnectedDevice)]
    public class BackgroundWorkerService : Service
    {
        private const int NotificationId = 1001;
        private const string ChannelId = "LocationServiceChannel";
        private bool isRunning;
        private bool isUploading;
        private bool isDetectingDevice;
        private bool isBluetoothRunning;
        private bool isBiometricLoginInterval;

        public HouseholdProcessingService _householdservice;
        public BackgroundWorkerService()
        {
            _householdservice = new HouseholdProcessingService(ApiService.Instance);
        }

        public override IBinder OnBind(Intent intent) => null;

        public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
        {
            try
            {
                // Ensure notification is created immediately
                StartForeground(NotificationId, BuildNotification());

                if (intent?.Action == "START_SERVICE")
                {
                    if (!isRunning)
                    {
                        isRunning = true;

                        // Biometric Login Intervals
                        StartDeviceBiometricLoginIntervalsBackgroundTask();

                        //device location service
                        //StartDeviceLocationBackgroundTask();

                        //Bluetooth service
                        //StartBluetoothBackgroundTask();

                        //data upload service
                        StartAutomaticDataUploadBackgroundTask();
                    }

                }
                else if (intent?.Action == "STOP_SERVICE")
                {
                    isRunning = false;

                    StopForeground(true);


                    StopSelfResult(startId);
                }

                return StartCommandResult.Sticky;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in OnStartCommand: " + ex.Message);
                return StartCommandResult.NotSticky;
            }
        }


        private void StartForegroundServiceWithNotification()
        {
            var channel = new NotificationChannel(ChannelId, "Location Background Service", NotificationImportance.Default)
            {
                Description = "Tracks and syncs device location"
            };

            var manager = (NotificationManager)GetSystemService(NotificationService);
            manager.CreateNotificationChannel(channel);

            var notification = new NotificationCompat.Builder(this, ChannelId)
                .SetContentTitle("Service Running")
                .SetContentText("Tracking device location")
                .SetSmallIcon(Resource.Drawable.logo)
                .SetOngoing(true)
                .Build();

            StartForeground(NotificationId, notification);
        }

        private Notification BuildNotification()
        {
            var channel = new NotificationChannel(ChannelId, "Location Background Service", NotificationImportance.Default)
            {
                Description = "Tracks and syncs device location"
            };

            var manager = (NotificationManager)GetSystemService(NotificationService);
            manager.CreateNotificationChannel(channel);

            var notification = new NotificationCompat.Builder(this, ChannelId)
                .SetContentTitle("Service Running")
                .SetContentText("Tracking device location")
                .SetSmallIcon(Resource.Drawable.logo)
                .SetOngoing(true)
                .Build();

            return notification;
        }
        private void StartDeviceBiometricLoginIntervalsBackgroundTask()
        {
            try
            {
                if (isBiometricLoginInterval)
                    return;

                isBiometricLoginInterval = true;

                Task.Run(async () =>
                {
                    // Define required biometric check-in times (local time)
                    var loginTimes = new[]
                    {
                        new TimeSpan(8, 0, 0),   // 8:00 AM
                        new TimeSpan(12, 0, 0),  // 12:00 PM
                        new TimeSpan(16, 0, 0)   // 4:00 PM
                    };

                    while (isBiometricLoginInterval)
                    {
                        try
                        {
                            await CheckConnectionAndLogLocation();

                            var user = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.Current.UserName?.ToString()).FirstOrDefault();

                            if (user != null)
                            {
                                var now = DateTime.Now.TimeOfDay;
                                var lastLogin = user.LastActivityDate ?? DateTime.MinValue;

                                // Find the next scheduled login time that is <= current time
                                var dueTime = loginTimes.Where(t => now >= t).OrderByDescending(t => t)
                                    .FirstOrDefault();

                                if (dueTime != default && lastLogin.TimeOfDay < dueTime)
                                {
                                    // Force logout due to missed scheduled biometric check
                                    user.IsLoggedIn = false;
                                    user.LastLoginDate = DateTime.Now;
                                    await App.Database.UpdateAsync(user);

                                    var snackbar = Snackbar.Make("Biometric login required. Please log in again.", null, "OK",
                                        TimeSpan.FromSeconds(10), null);
                                    snackbar.Show();

                                    Preferences.Clear();
                                    Settings.Current.UserName = string.Empty;
                                    await Shell.Current.GoToAsync("//LoginPage");
                                }
                            }

                            // Check again in 5 minutes
                            await Task.Delay(TimeSpan.FromMinutes(5));
                        }
                        catch (Exception innerEx)
                        {
                            Console.WriteLine($"Biometric interval task error: {innerEx.Message}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to start biometric login background task: {ex.Message}");
            }
        }



        //private void StartDeviceLocationBackgroundTask()
        //{
        //    if (isDetectingDevice) return;
        //    isDetectingDevice = true;

        //    Task.Run(async () =>
        //    {
        //        while (isDetectingDevice)
        //        {
        //            await CheckConnectionAndLogLocation();
        //            var durationdelay = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "DEVICE.LOCATION.SYNC.MINUTES").FirstOrDefault()?.Value ?? "5";
        //            int delayInMinutes = int.TryParse(durationdelay, out int result) ? result : 5;
        //            // Convert minutes to milliseconds for delay
        //            int delayInMilliseconds = delayInMinutes * 60 * 1000; // 5 minutes
        //            await Task.Delay(delayInMilliseconds);
        //        }
        //    });
        //}
        //private async void StartBluetoothBackgroundTask()
        //{
        //    try
        //    {
        //        if (isBluetoothRunning) return;

        //        isBluetoothRunning = true;

        //        if (OperatingSystem.IsAndroidVersionAtLeast(31))
        //        {
        //            var status = await Permissions.CheckStatusAsync<Bluetooth>();
        //            if (status != PermissionStatus.Granted)
        //            {
        //                status = await Permissions.RequestAsync<Bluetooth>();
        //                if (status != PermissionStatus.Granted)
        //                {
        //                    return;
        //                }
        //            }
        //        }

        //        Task.Run(async () =>
        //        {
        //            while (isBluetoothRunning)
        //            {
        //                await BluetoothListerService();
        //                await Task.Delay(2000);
        //            }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.ToString());
        //    }

        //}

        private void StartAutomaticDataUploadBackgroundTask()
        {
            try
            {

                if (isUploading) return;
                isUploading = true;

                Task.Run(async () =>
                {
                    while (isUploading)
                    {
                        await _householdservice.UploadHouseholdRegistrationService();
                        // declined registrations
                        await _householdservice.UploadDeclinedHouseholdRegistrationService();

                        // enumerator shadoing
                        await _householdservice.UploadEnumeratorShadowingService();

                        // check app version
                        await _householdservice.CheckMobileAppversionService();

                        // error logs
                        await _householdservice.UploadRegistrationErrorLogsService();

                        await Task.Delay(2000);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        private async Task BluetoothListerService()
        {
            var dataexchange = new DataExchangeResponse();

            try
            {

                var status = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<BluetoothConnectPermission>();
                }

                var bluetoothAdapter = BluetoothAdapter.DefaultAdapter;
                BluetoothDevice btDevice = null;
                if (bluetoothAdapter == null || !bluetoothAdapter.IsEnabled)
                {
                    await Task.Delay(2000);
                    Console.WriteLine("Bluetooth is off or not enabled.");
                    return;
                }


                ParcelUuid[] uuids = null;

                Java.Util.UUID sppUuid = Java.Util.UUID.FromString("00001101-0000-1000-8000-00805f9b34fb");

                string serviceName = "USRBluetoothService";

                BluetoothServerSocket serverSocket = bluetoothAdapter.ListenUsingRfcommWithServiceRecord(serviceName, sppUuid);

                Console.WriteLine("Listening for incoming Bluetooth connections...");

                var socket = await Task.Run(() => serverSocket.Accept()); // wait for connection Accepting incoming connections (this will block)

                if (socket != null && socket.IsConnected)
                {
                    using var inputStream = socket.InputStream;

                    byte[] lengthBuffer = new byte[4];

                    await inputStream.ReadAsync(lengthBuffer, 0, 4);

                    int jsonLength = BitConverter.ToInt32(lengthBuffer, 0);

                    byte[] jsonBuffer = new byte[jsonLength];

                    int totalRead = 0;

                    while (totalRead < jsonLength)
                    {
                        int bytesRead = await inputStream.ReadAsync(jsonBuffer, totalRead, jsonLength - totalRead);
                        if (bytesRead == 0) throw new IOException("Stream closed");
                        totalRead += bytesRead;
                    }

                    string jsonData = Encoding.UTF8.GetString(jsonBuffer);
                    Console.WriteLine($"Received JSON: {jsonData}");

                    if (!string.IsNullOrEmpty(jsonData))
                    {
                        //Deserialize Data and process before sending acknowledgement
                        var households = JsonConvert.DeserializeObject<DataExchangeResponse>(jsonData);
                        if (households.Household != null)
                        {
                            dataexchange = await _householdservice.ProccesesSharedHousehold(households.Household);
                            if (dataexchange != null)
                            {
                                TimeSpan duration = TimeSpan.FromSeconds(4);
                                var snackbar = Snackbar.Make($"Household Processed Successfully: Respondent Name: {dataexchange.ApplicantFullName}", null, "OK", duration, null);
                                snackbar.Show();

                                
                            }
                            else
                            {
                                dataexchange.Error = "Household Processing Error";
                                dataexchange.ErrorDescription = "Household information could not be processed.Kindly try again later";
                            }
                        }

                        if (households.DeclinedHousehold != null)
                        {
                            dataexchange = await _householdservice.ProcesessDeclinedHousehold(households.DeclinedHousehold);
                            if (dataexchange != null)
                            {
                                TimeSpan duration = TimeSpan.FromSeconds(4);
                                var snackbar = Snackbar.Make($"Household Processed Successfully: Applicant Name: {dataexchange.ApplicantFullName}", null, "OK", duration, null);
                                snackbar.Show();

                                
                            }
                            else
                            {
                                dataexchange.Error = "Household Processing Error";
                                dataexchange.ErrorDescription = "Household information could not be processed.Kindly try again later";
                            }
                        }
                        else
                        {
                            dataexchange.Error = "Connection/Handshake Error";
                            dataexchange.ErrorDescription = "Household information could not be received by the client.Kindly try again later";
                        }

                        // Send acknowledgment, the data has been processed
                        using var outputStream = socket.OutputStream;
                        using var writer = new StreamWriter(outputStream);
                        string jsonResponse = JsonConvert.SerializeObject(dataexchange);
                        await writer.WriteLineAsync(jsonResponse);
                        await writer.FlushAsync();

                    }

                    //close the connection
                    socket?.Close();
                    serverSocket?.Close();
                }
                else
                {
                    Console.WriteLine("Could not establish a connection with the client. Please try again later.");
                }

            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Connection Issue", "There was an issue establishing connection with the client " + ex.Message, "OK");
                Console.WriteLine($"[Service] Error: {ex.Message}");
            }
        }


        private async Task CheckConnectionAndLogLocation()
        {
            bool isOnline = Connectivity.NetworkAccess == NetworkAccess.Internet;
            try
            {
                await LogDevicePositionAsync(isOnline);

                if (isOnline)
                {
                    var vm = new AutoSyncViewModel(ApiService.Instance);
                    await vm.SyncDeviceLocation();


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Service] Error: {ex.Message}");
            }
        }

        private async Task LogDevicePositionAsync(bool isOnline)
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status == PermissionStatus.Granted)
                {
                    if (IsGpsEnabled())
                    {
                        var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                        var location = await Geolocation.GetLocationAsync(request);

                        if (location != null)
                        {
                            var position = new DevicePosition
                            {
                                Latitude = location.Latitude.ToString(),
                                Longitude = location.Longitude.ToString(),
                                Altitude = location.Altitude?.ToString() ?? "0",
                                Accuracy = location.Accuracy?.ToString() ?? "0",
                                DeviceTime = DateTime.Now,
                                IsOnline = isOnline
                            };

                            await App.Database.CreateAsync(position);
                        }
                        else
                        {
                            Console.WriteLine("GPS is disabled. Please enable it to get location.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("GPS is disabled. Please enable it to get location.");
                    }
                }
                else
                {
                    Console.WriteLine("Location permission was denied.");
                }
            }
            catch (FeatureNotEnabledException)
            {
                // Location services are disabled
                Console.WriteLine("GPS Disabled Please turn on location services (GPS) in your device settings.", "OK");
            }
            catch (PermissionException)
            {
                Console.WriteLine("Permission Denied Location permission is required to get your current location.", "OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Location] Error: {ex.Message}");
            }
        }

        public bool IsGpsEnabled()
        {
            var locationManager = (LocationManager)Platform.AppContext.GetSystemService(Context.LocationService);
            return locationManager?.IsProviderEnabled(LocationManager.GpsProvider) == true
                || locationManager?.IsProviderEnabled(LocationManager.NetworkProvider) == true;
        }

    }
}