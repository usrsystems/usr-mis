
using CommunityToolkit.Mvvm.ComponentModel;
using FluentValidation.Results;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;

namespace USR.Mobile.ViewModels
{
    public partial class LocalBaseViewModel : BaseViewModel
    {
        protected INavigation Navigation { get; }

        private LanguageConverter languageConverter = new LanguageConverter();

        public CultureInfo CurrentCulture = Thread.CurrentThread.CurrentUICulture;

        public string Translate(string curString)
        {
            var translated = curString;
            try
            {
                translated = languageConverter.Convert(curString, CurrentCulture).ToString();
            }
            catch (Exception e)
            {

            }
            return translated;
        }

        public LocalBaseViewModel(INavigation navigation = null)
        {
            Navigation = navigation;
            AppVersion = $"Software Build {AppInfo.BuildString} - Version. {AppInfo.Version}";
            LastSync = $"{Settings.Current.LastSync:F}";
            LastUploadDate = $"{Settings.Current.LastSyncDown:F}";
            DisplayName = $"{Settings.Current.FirstName} {Settings.Current.LastName}";
            EmailAddress = $"{Settings.Current.Email}";
            UserName = $"{Settings.Current.UserName}";
            AssignedDistrict = $"{Settings.Current.District}";
            AssignedEnumerationArea = $"{Settings.Current.EnumerationAreaName}";
            Supervisor = $"{Settings.Current.Supervisor}";
            IsEnumerator = Settings.Current.IsEnumerator;
            IsSupervisor = Settings.Current.IsSuperVisor;
            DeviceIMEI = $"{Settings.Current.DeviceSerialNumber}";
            DeviceName = GetDeviceInfo().DeviceId;
            AllowFingerPrintsLogin = Preferences.Get("IsFingerPrintEnrolled", true);
            AllowPasswordLogin = Preferences.Get("IsFingerPrintEnrolled", false);
            IsAppUpdated = AppInfo.VersionString != $"{Settings.ServerAppVersion}"; 

        }


        [ObservableProperty]
        private string _validateMessage;

        [ObservableProperty]
        private bool _isSupervisor;

        [ObservableProperty]
        private bool _isEnumerator;

        [ObservableProperty]
        private string _appVersion;

        [ObservableProperty]
        private string _deviceName;

        [ObservableProperty]
        private string _deviceIMEI;

        [ObservableProperty]
        private string _lastSync;


        [ObservableProperty]
        private string _lastUploadDate;

        [ObservableProperty]
        private string _userName;

        [ObservableProperty]
        private string _serialNumber;

        [ObservableProperty]
        private string _initiateScanning;

        [ObservableProperty]
        private string _imei;

        [ObservableProperty]
        private string _softwareVersion;

        [ObservableProperty]
        private string _simSerialNumber;

        [ObservableProperty]
        private string _supervisor;

        [ObservableProperty]
        private string _emailAddress;

        [ObservableProperty]
        private string _displayName;

        [ObservableProperty]
        private string _assignedEnumerationArea;

        [ObservableProperty]
        private string _assignedDistrict;

        [ObservableProperty]
        private bool _allowFingerPrintsLogin;

        [ObservableProperty]
        private bool _allowPasswordLogin;

        [ObservableProperty]
        public bool isAppUpdated;

        public string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : new string(value
                    .ToLowerInvariant()
                    .Where(char.IsLetterOrDigit)
                    .ToArray());
        }


        public static byte[] Compress(string json)
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionLevel.Fastest))
            {
                gzip.Write(bytes, 0, bytes.Length);
            }
            return output.ToArray();
        }
        public double ToDoubleOrZero(string value)
        {
            return double.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result)
                ? result
                : 0;
        }
        public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371e3; // Earth's radius in meters
            double φ1 = lat1 * Math.PI / 180;
            double φ2 = lat2 * Math.PI / 180;
            double Δφ = (lat2 - lat1) * Math.PI / 180;
            double Δλ = (lon2 - lon1) * Math.PI / 180;

            double a = Math.Sin(Δφ / 2) * Math.Sin(Δφ / 2) +
                       Math.Cos(φ1) * Math.Cos(φ2) *
                       Math.Sin(Δλ / 2) * Math.Sin(Δλ / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c; // Distance in meters
        }

        public static string Encrypt(string plainText, string key)
        {
            using var aes = Aes.Create();
            var keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
            aes.Key = keyBytes;
            aes.GenerateIV(); // Random IV per encryption
            var iv = aes.IV;

            using var encryptor = aes.CreateEncryptor();
            using var ms = new MemoryStream();
            using (var cryptoStream = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cryptoStream))
            {
                sw.Write(plainText);
            }

            var cipherBytes = ms.ToArray();
            var result = new byte[iv.Length + cipherBytes.Length];
            Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
            Buffer.BlockCopy(cipherBytes, 0, result, iv.Length, cipherBytes.Length);

            return Convert.ToBase64String(result);
        }


        public static string Decrypt(string cipherText, string key)
        {
            var fullCipher = Convert.FromBase64String(cipherText);
            using var aes = Aes.Create();
            var keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
            aes.Key = keyBytes;

            // Extract IV from start
            var iv = new byte[16];
            Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
            aes.IV = iv;

            var cipherBytes = new byte[fullCipher.Length - iv.Length];
            Buffer.BlockCopy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

            using var decryptor = aes.CreateDecryptor();
            using var ms = new MemoryStream(cipherBytes);
            using var cryptoStream = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cryptoStream);
            return sr.ReadToEnd();
        }

        public bool HasExceededNormalWorkingHours()
        {
            var getworkinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
            if (getworkinghours != null)
            {
                int workinghours = Convert.ToInt32(getworkinghours.Value);

                // Set the base time: today
                var startTime = DateTime.Today.AddHours(workinghours);
                var currentTime = DateTime.Now;

                // Calculate the time lapsed
                var elapsed = currentTime - startTime;

                // Return true if more than between 8:00 a.m. and now hours have passed
                return elapsed.TotalHours > workinghours;
            }
            else
            {
                return false;

            }
        }


        public LocalDeviceInfo GetDeviceInfo()
        {
            var isDevice = (DeviceInfo.DeviceType == DeviceType.Unknown || DeviceInfo.DeviceType == DeviceType.Virtual);
            var model = new LocalDeviceInfo()
            {
                AppBuild = AppInfo.BuildString,
                AppVersion = AppInfo.VersionString,
                DeviceName = DeviceInfo.Name,
                DeviceId = Application.Current.AutomationId,
                Idiom = DeviceInfo.Idiom.ToString(),
                IsDevice = isDevice,
                DeviceManufacturer = DeviceInfo.Manufacturer,
                DeviceModel = DeviceInfo.Model,
                Platform = DeviceInfo.Platform.ToString(),
                Version = DeviceInfo.VersionString,
                VersionNumber = DeviceInfo.Version.ToString()
            };

            return model;
        }


        public static bool IsBase64String(string base64)
        {
            Span<byte> buffer = new Span<byte>(new byte[base64.Length]);

            return Convert.TryFromBase64String(base64, buffer, out int bytesParsed);
        }

        public static byte[] ReadFile(string filePath)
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

        public async Task<string> SaveImageFromBase64Async(string base64String, string fileName)
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                var folderPath = Path.Combine(FileSystem.AppDataDirectory, Constants.FilesFolder);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = Path.Combine(folderPath, fileName);

                await File.WriteAllBytesAsync(filePath, imageBytes);

                Console.WriteLine($"Image saved successfully to: {filePath}");
                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving image: {ex.Message}");
                return null;
            }
        }

        public async Task<string> SaveImageAsync(byte[] imageBytes, string fileName)
        {
            try
            {
                // Create directory if it doesn't exist
                var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, Constants.FilesFolder);
                if (!File.Exists(folderPathDir))
                {
                    Directory.CreateDirectory(folderPathDir);
                }

                // Combine folder path and file name to get full file path
                string filePath = Path.Combine(folderPathDir, fileName);

                // Write the image bytes to the file
                await File.WriteAllBytesAsync(filePath, imageBytes);
                Console.WriteLine($"Image saved successfully to: {filePath}");
                return filePath;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving image: {ex.Message}");
                return null;
            }
        }


        public async Task<string> LoadPhotoAsync(FileResult photo)
        {
            var stream = photo.OpenReadAsync().Result;

            byte[] imageData;

            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                imageData = ms.ToArray();
            }

            var width = Constants.ImageWidth;
            var height = Constants.ImageHeight;

            byte[] resizedImage = ImageResizer.ResizeImageAndroid(imageData, width, height);

            var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, Constants.FilesFolder);
            if (!File.Exists(folderPathDir))
            {
                Directory.CreateDirectory(folderPathDir);
            }
            var newFile = Path.Combine(folderPathDir, photo.FileName);

            // save the file into local storage
            using (var stream2 = new MemoryStream(resizedImage))
            using (var newStream = File.OpenWrite(newFile))
            {
                await stream2.CopyToAsync(newStream);
            }

            return newFile;
        }

        public async Task<string> LoadPhotoStreamAsync(byte[] imageData, string filename)
        {

            var folderPathDir = Path.Combine(FileSystem.AppDataDirectory, Constants.FilesFolder);
            if (!File.Exists(folderPathDir))
            {
                Directory.CreateDirectory(folderPathDir);
            }
            var newFile = Path.Combine(folderPathDir, filename);

            // save the file into local storage
            using (var stream2 = new MemoryStream(imageData))
            using (var newStream = File.OpenWrite(newFile))
            {
                await stream2.CopyToAsync(newStream);
            }

            return newFile;
        }


        protected string GetErrorListFromValidationResult(ValidationResult validationResult)
        {
            var errorList = validationResult.Errors.Select(x => x.ErrorMessage).ToList();
            return String.Join("\n", errorList.ToArray()); ;
        }

        public virtual void Subscribe()
        {
        }

        public virtual void OnAppearing()
        {
        }

        public virtual void OnDisappearing()
        {
        }

        public virtual void OnBackButtonPressed()
        {
        }

        public virtual void OnPopped(Page page)
        {
        }

        [ObservableProperty]
        public string _filter = string.Empty;


        [ObservableProperty]
        public string _message = string.Empty;


        private CancellationTokenSource cts;

        private async Task GetCurrentLocation()
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                cts = new CancellationTokenSource();
                var location = await Geolocation.GetLocationAsync(request, cts.Token);

                if (location != null)
                {
                    Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}");
                }
            }
            catch (FeatureNotSupportedException)
            {
                // Handle not supported on device exception
            }
            catch (FeatureNotEnabledException)
            {
                // Handle not enabled on device exception
            }
            catch (PermissionException)
            {
                // Handle permission exception
            }
            catch (Exception)
            {
                // Unable to get location
            }
        }

        public Settings Settings
        {
            get
            {
                return Settings.Current;
            }
        }

        public static void Init(bool mock = true)
        {
        }
    }

}