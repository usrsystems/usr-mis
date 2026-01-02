using Android.Bluetooth;
using Android.Content;
using Android.Net;
using Android.Net.Wifi;
using Android.OS;
using CommunityToolkit.Maui.Alerts;
using Java.Net;
using Java.Util;
using MessagePack;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;
using static USR.Mobile.Services.BluetoothService;

namespace USR.Mobile.Platforms.Android
{
    public class USRAppForegroundWorkerService
    {
        private bool isRunning;
        private bool isUploading;
        private bool isDetectingDevice;
        private bool isBluetoothRunning;
        private bool isBiometricLoginInterval;
        private bool isHotspotDetectionRunning;

        CancellationTokenSource _bluetoothCts = new CancellationTokenSource();


        private readonly HouseholdProcessingService _householdservice;

        private readonly PeerToPeerSenderService _peerToPeerSenderService;

        public USRAppForegroundWorkerService()
        {
            _householdservice = new HouseholdProcessingService(ApiService.Instance);
            _peerToPeerSenderService = new PeerToPeerSenderService();  
        }

        public void StartAll()
        {
            if (isRunning) return;
            isRunning = true;
            StartDataUploadTask();
            StartHotsPotDataUploadTask();
            StartDeviceBiometricLoginIntervalsBackgroundTask();
        }

        private void StartHotsPotDataUploadTask()
        {
            if (isHotspotDetectionRunning) return;
            isHotspotDetectionRunning = true;

            Task.Run(async () =>
            {
                while (isHotspotDetectionRunning)
                {
                    await _peerToPeerSenderService.StartPeerToPeerConnectionAsync();
                    await Task.Delay(5000);
                }
            });
        }

        public void StopAll()
        {
            isRunning = false;
            isUploading = false;
            isDetectingDevice = false;
            isBluetoothRunning = false;
            isBiometricLoginInterval = false;
        }

        //private void StartDeviceLocationTask()
        //{
        //    if (isDetectingDevice) return;
        //    isDetectingDevice = true;

        //    Task.Run(async () =>
        //    {
        //        while (isDetectingDevice)
        //        {
        //            await CheckConnectionAndLogLocation();
        //            await Task.Delay(TimeSpan.FromMinutes(5));
        //        }
        //    });
        //}

        //private void StartBluetoothTask()
        //{
        //    if (isBluetoothRunning) return;
        //    isBluetoothRunning = true;

        //    Task.Run(async () =>
        //    {
        //        while (isBluetoothRunning)
        //        {
        //            await Task.Run(() => BluetoothListener(_bluetoothCts.Token));
        //            await Task.Delay(2000);
        //        }
        //    });
        //}

        private void StartDataUploadTask()
        {
            if (isUploading) return;
            isUploading = true;

            Task.Run(async () =>
            {
                while (isUploading)
                {

                    await _householdservice.UploadSupervisorDeviceRegistrationStatisticsService();
                    await _householdservice.UploadRegistrationErrorLogsService();
                    await _householdservice.UploadHouseholdRegistrationService();
                    await _householdservice.UploadDeclinedHouseholdRegistrationService();
                    await _householdservice.UploadEnumerationAreaClosureService();
                    await _householdservice.UploadEnumeratorShadowingService();
                    await _householdservice.UploadEnumeratorDeviceRegistrationStatisticsService();
                    
                    // check app version
                    await _householdservice.CheckMobileAppversionService();
                    await Task.Delay(4000);
                }
            });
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
                  

                    while (isBiometricLoginInterval)
                    {
                        try
                        {
                            await CheckConnectionAndLogLocation();
                         
                            
                             var user = App.Database.GetTableRows<Enumerator>("Enumerator", "UserName", Settings.Current.UserName?.ToString()).FirstOrDefault();
                            if (user != null && user.IsLoggedIn == true)
                            {
                                // Get biometric re-login interval
                                var setting = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "BIOMETRICS.LOGIN.INTERVALS.MINUTES").FirstOrDefault();
                                int intervalMinutes = int.TryParse(setting?.Value, out int parsed) ? parsed : 180; // Default 3 hours


                                var now = DateTime.Now.TimeOfDay;
                                var lastLogin = user.LastActivityDate ?? DateTime.MinValue;

                                // Calculate the next time biometric login is required
                                var nextLogoutTime = lastLogin.AddMinutes(intervalMinutes);
                                
                                if (lastLogin.Date != DateTime.Today || DateTime.Now >= nextLogoutTime)
                                {
                                    user.IsLoggedIn = false;
                                    user.LastLoginDate = DateTime.Now;
                                    user.LastActivityDate = DateTime.Now;
                                    await App.Database.UpdateAsync(user);

                                    var snackbar = Snackbar.Make("Biometric login required. Please log in again.",null, "OK",TimeSpan.FromSeconds(10), null);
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
        private async Task CheckConnectionAndLogLocation()
        {
            try
            {
                bool isOnline = Connectivity.NetworkAccess == NetworkAccess.Internet;
                var location = await Geolocation.GetLocationAsync();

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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Location] Error: {ex.Message}");
            }
        }
      

        private async Task BluetoothListener(CancellationToken cancellationToken)
        {
            Java.Util.UUID sppUuid = Java.Util.UUID.FromString("00001101-0000-1000-8000-00805f9b34fb");
            const string serviceName = "USRBluetoothService";

            BluetoothServerSocket serverSocket = null;
            BluetoothSocket socket = null;

            try
            {
                // Check Bluetooth permission
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    var status = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
                    if (status != PermissionStatus.Granted)
                        await Permissions.RequestAsync<BluetoothConnectPermission>();
                });

                var bluetoothAdapter = BluetoothAdapter.DefaultAdapter;
                if (bluetoothAdapter == null || !bluetoothAdapter.IsEnabled)
                {
                    Console.WriteLine("[Bluetooth] Bluetooth not available or disabled.");
                    return;
                }

                serverSocket = bluetoothAdapter.ListenUsingRfcommWithServiceRecord(serviceName, sppUuid);
                Console.WriteLine("[Bluetooth] Waiting for incoming connection...");

                socket = await Task.Run(() =>
                {
                    var task = Task.Run(() => serverSocket.Accept());
                    if (task.Wait(TimeSpan.FromSeconds(60), cancellationToken))
                        return task.Result;
                    throw new TimeoutException("Bluetooth connection timed out.");
                }, cancellationToken);

                if (socket == null || !socket.IsConnected)
                {
                    Console.WriteLine("[Bluetooth] No client connected.");
                    return;
                }

                Console.WriteLine("[Bluetooth] Client connected.");

                var inputStream = socket.InputStream;
                var outputStream = socket.OutputStream;
                using var writer = new StreamWriter(outputStream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

                // 1. Read first 4 bytes = data length
                byte[] lengthBuffer = new byte[4];
                int readLen = await inputStream.ReadAsync(lengthBuffer, 0, 4, cancellationToken);
                if (readLen < 4)
                {
                    Console.WriteLine("[Bluetooth] Failed to read length prefix.");
                    return;
                }

                int totalLength = BitConverter.ToInt32(lengthBuffer, 0);
                if (totalLength <= 0)
                {
                    Console.WriteLine("[Bluetooth] Invalid data length.");
                    return;
                }

                Console.WriteLine($"[Bluetooth] Expecting {totalLength:N0} bytes...");

                // 2. Read in chunks
                byte[] buffer = new byte[4096];
                int totalRead = 0;
                using var ms = new MemoryStream();

                while (totalRead < totalLength)
                {
                    int toRead = Math.Min(buffer.Length, totalLength - totalRead);
                    int bytesRead = await inputStream.ReadAsync(buffer, 0, toRead, cancellationToken);
                    if (bytesRead == 0)
                        throw new IOException("Stream closed prematurely during read.");

                    await ms.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                    totalRead += bytesRead;

                    Console.WriteLine($"[Bluetooth] Received {totalRead:N0}/{totalLength:N0} bytes...");
                }

                ms.Seek(0, SeekOrigin.Begin);

                // 3. Attempt GZip decompression (optional)
                string jsonData = null!;
                try
                {
                    using var gzip = new GZipStream(ms, CompressionMode.Decompress);
                    using var reader = new StreamReader(gzip);
                    jsonData = await reader.ReadToEndAsync();
                    Console.WriteLine("[Bluetooth] Decompressed GZip JSON received.");
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"[Bluetooth] GZip decompression failed: {ex.Message}");
                    return; // Abort if decompression fails
                }

                Console.WriteLine($"[Bluetooth] Received JSON Length: {jsonData.Length:N0}");

                var dataexchange = new DataExchangeResponse();

                try
                {
                    var households = JsonConvert.DeserializeObject<DataExchangeResponse>(jsonData);

                    if (households?.Household != null)
                    {
                        dataexchange = await _householdservice.ProccesesSharedHousehold(households.Household);
                    }
                    else if (households?.DeclinedHousehold != null)
                    {
                        dataexchange = await _householdservice.ProcesessDeclinedHousehold(households.DeclinedHousehold);
                    }
                    else
                    {
                        dataexchange.Error = "No recognizable household data found.";
                        dataexchange.ErrorDescription = "Please try again with valid data.";
                    }
                }
                catch (Exception ex)
                {
                    dataexchange.Error = "Deserialization error";
                    dataexchange.ErrorDescription = ex.Message;

                    string responseJson = JsonConvert.SerializeObject(dataexchange);
                    if (socket?.IsConnected == true && writer != null)
                    {
                        await writer.WriteLineAsync(responseJson);
                        await writer.FlushAsync();
                        await Task.Delay(150);
                        Console.WriteLine("[Bluetooth] Acknowledgment sent.");
                    }
                    else
                    {
                        Console.WriteLine("[Bluetooth] Socket disconnected before sending acknowledgment.");
                    }
                }

                // 4. Send acknowledgment
                string response = JsonConvert.SerializeObject(dataexchange);
                if (socket != null && socket.IsConnected)
                {
                    await writer.WriteLineAsync(response);
                    await writer.FlushAsync();
                    await Task.Delay(150);
                    Console.WriteLine("[Bluetooth] Acknowledgment sent.");
                }
                else
                {
                    Console.WriteLine("[Bluetooth] Socket disconnected before sending acknowledgment.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BluetoothListener] Error: {ex.Message}");
            }
            finally
            {
                try { socket?.Close(); } catch { }
                try { serverSocket?.Close(); } catch { }
            }
        }

    }
}
