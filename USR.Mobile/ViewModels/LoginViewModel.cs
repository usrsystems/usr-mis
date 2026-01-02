
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Extensions;
using USR.Mobile.Translations;
using USR.Mobile.Services;
using CommunityToolkit.Mvvm.Input;
using Acr.UserDialogs;
using Microsoft.Maui.Controls;
using Android.Content;
using Newtonsoft.Json;

namespace USR.Mobile.ViewModels
{
    public partial class LoginViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        private readonly ServiceImei _serviceImei;

        private readonly ErrorLoggerService _logger;

        public AppViewModel _viewModel;

        private readonly FingerPrintService _fingerPrintService;
        public LoginViewModel(IApi api)
        {
            _api = api;

            _fingerPrintService = new FingerPrintService();

            SetDefaults();

            _serviceImei = new ServiceImei();

            _validator = new LoginValidator();

            _viewModel = new AppViewModel();

            ClearPreferences();
        }
        public void ClearPreferences()
        {
            Preferences.Clear();
        }
        public void SetDefaults()
        {
            var fingerprints = App.Database.GetTableRows<EnumeratorFingerPrint>("EnumeratorFingerPrint").ToList();
            if(fingerprints != null && fingerprints.Any())
            {
                Preferences.Set("IsFingerPrintEnrolled", true);
                AllowFingerPrintsLogin = true;
                AllowPasswordLogin = false;
            }
            else
            {
                Preferences.Set("IsFingerPrintEnrolled", false);
                AllowFingerPrintsLogin = false;
                AllowPasswordLogin = true;
            }
        }
     
        private readonly LoginValidator _validator;

        private string email;

        public string Email
        {
            get { return email; }
            set { SetProperty(ref email, value); }
        }

        private string pin;

        public string Pin
        {
            get { return pin; }
            set { SetProperty(ref pin, value); }
        }

        private string password;

        public string Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }

        private string userNameId;

        public string UserNameId
        {
            get { return userNameId; }
            set { SetProperty(ref userNameId, value); }
        }




        [RelayCommand]
        private async Task BiometricLogin()
        {
            if (IsBusy)
                return;

            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    IsBusy = true;

                    var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.Current.UserName.ToString());
                    if (Enumerator != null)
                    {
                        var model = new MyFingerPrintResult();
                        UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
                        IsBusy = true;
                        var initResult = await _fingerPrintService.LaunchAsync();
                        if (initResult.Success)
                        {
                            UserDialogs.Instance.HideLoading();
                            UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                            var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
                            UserDialogs.Instance.HideLoading();
                            if (captureResult.Success == true)
                            {
                                UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

                                if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                                    UserDialogs.Instance.HideLoading();
                                    IsBusy = false;
                                }

                                if (captureResult.Area < 60 || captureResult.Area is null)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                                    UserDialogs.Instance.HideLoading();
                                    IsBusy = false;
                                }

                                if (captureResult.Quality < 60 || captureResult.Quality is null)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                                    UserDialogs.Instance.HideLoading();
                                    IsBusy = false;
                                }

                                //Check if Finger exists on Any saved FMRs on FIle System
                                // Read all Saved FPs
                                var allFingerPrints = App.Database.GetTableRows<EnumeratorFingerPrint>("EnumeratorFingerPrint").ToList();
                                if (allFingerPrints != null && allFingerPrints.Any())
                                {
                                    foreach (var fp in allFingerPrints)
                                    {

                                        var fmrData = await File.ReadAllBytesAsync(fp.Iso!);

                                        var enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", fp.EnumeratorId.ToString());

                                        var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                                        if (score > 60 && enumerator != null && enumerator.UserName == Settings.Current.UserName)
                                        {
                                            var today = DateTime.Now.Date;

                                            SystemSettings offlineSettings = new();

                                            if (Enumerator.IsSupervisor)
                                            {
                                                offlineSettings = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "SUPERVISOR.OFFLINE.DAYS");
                                            }
                                            else
                                            {
                                                offlineSettings = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "ENUMERATOR.OFFLINE.DAYS");
                                            }

                                            if (offlineSettings != null)
                                            {
                                                var ExpiryDate = Enumerator.AppLoginDate.AddDays(Convert.ToInt32(offlineSettings.Value));

                                                if (ExpiryDate > today)
                                                {
                                                    var confirm = await App.Current.MainPage.DisplayAlert("Info !!", $"Your are allowed to login to the USR Mobile App while you are offline for a period not exceeding {offlineSettings.Value} Days after which you will need internet access to login again. Your Offline Login access Expires On:" + " " + ExpiryDate, AppResources.Proceed, AppResources.Cancel);
                                                    if (confirm)
                                                    {
                                                        if (Enumerator.IsSupervisor == false && Enumerator.IsEnumerator == false)
                                                        {
                                                            await App.Current.MainPage.DisplayAlert(
                                                            title: "Missing Profile",
                                                            message: "The User profile with the given credentials could not be found. Kindly login to the APP while connected to the Internet",
                                                            AppResources.OK);
                                                            return;
                                                        }


                                                        if (Enumerator.IsEnumerator == true)
                                                        {
                                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                                            Enumerator.IsActive = true;
                                                            Enumerator.IsLoggedIn = true;
                                                            Settings.Current.EnumerationAreaId = Enumerator.EnumerationAreaId;
                                                            Settings.Current.RegistrationPlanId = Enumerator.RegistrationPlanId;
                                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                                            Settings.Current.EnumerationAreaName = Enumerator.EnumerationAreaName ?? string.Empty;
                                                            DisplayName = $"{Settings.Current.FirstName}";
                                                            EmailAddress = $"{Settings.Current.Email}";
                                                            UserName = $"{Settings.Current.UserName}";
                                                            Supervisor = $"{Settings.Current.Supervisor}";
                                                            AssignedDistrict = $"{Settings.Current.District}";
                                                            AssignedEnumerationArea = Settings.Current.EnumerationAreaName;
                                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                                            Settings.Current.LoggedIn = true;
                                                            Settings.Current.IsSuperVisor = false;
                                                            Settings.Current.IsEnumerator = true;
                                                            IsEnumerator = Settings.Current.IsEnumerator;
                                                            Settings.Current.FirstRun = false;
                                                            await Shell.Current.GoToAsync($"//{nameof(HomePage)}");
                                                            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
                                                            Settings.Current.UserLoginTime = DateTime.Now;

                                                            IsBusy = false;
                                                        }

                                                        if (Enumerator.IsSupervisor == true)
                                                        {
                                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                                            Settings.Current.EnumerationAreaId = Enumerator.EnumerationAreaId;
                                                            Settings.Current.RegistrationPlanId = Enumerator.RegistrationPlanId;
                                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                                            Settings.Current.IsSuperVisor = true;
                                                            Settings.Current.IsEnumerator = false;
                                                            Settings.Current.EnumerationAreaName = Enumerator.EnumerationAreaName ?? string.Empty;
                                                            DisplayName = $"{Settings.Current.FirstName}";
                                                            EmailAddress = $"{Settings.Current.Email}";
                                                            UserName = $"{Settings.Current.UserName}";
                                                            AssignedDistrict = $"{Settings.Current.District}";
                                                            AssignedEnumerationArea = Settings.Current.EnumerationAreaName;
                                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                                            Settings.Current.LoggedIn = true;
                                                            Settings.Current.IsSuperVisor = true;
                                                            Settings.Current.IsEnumerator = false;
                                                            IsSupervisor = Settings.Current.IsSuperVisor;
                                                            IsEnumerator = Settings.Current.IsEnumerator;
                                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                                            Settings.Current.FirstRun = false;

                                                            Settings.Current.UserLoginTime = DateTime.Now;

                                                            await Shell.Current.GoToAsync($"///{nameof(HomePage)}");
                                                            IsBusy = false;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        IsBusy = false;
                                                        UserDialogs.Instance.HideLoading();
                                                        return;
                                                    }
                                                }
                                                else
                                                {
                                                    await App.Current.MainPage.DisplayAlert(
                                                    title: "Offline Access Period Expired",
                                                    message: $"You are only allowed to access USR Mobile app while you are Offline for a period not exceeding {offlineSettings.Value} Days. You are required to Login to the App while connected to the Internet. You Offline access Period Expired on:" + " " + ExpiryDate,
                                                    AppResources.OK);
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                await App.Current.MainPage.DisplayAlert(
                                                title: "Offline Access Period",
                                               message: "You are only allowed to access USR Mobile app while you are Offline for a period not exceeding defined Number of Days. This has not been define in the MIS. Kindly contact the system administrator to setup Enumerator Offline Login Duration",
                                               AppResources.OK);
                                                return;
                                            }

                                        }
                                        else
                                        {
                                            await UserDialogs.Instance.AlertAsync(title: "Invalid Fingerprint", message: $"The finger print provided does not match with the assigned User. Capture correct Fingerprint to acces USR Mobile App ", okText: "OK");
                                            UserDialogs.Instance.HideLoading();
                                        }
                                    }
                                }
                                else
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "No Fingerprint Found", message: $"There are no fingerprints saved for the user. Please ensure your fingerprints are registered with USR MIS for offline login.", okText: "OK");
                                    UserDialogs.Instance.HideLoading();
                                    IsBusy = false;
                                }
                            }
                            else
                            {
                                UserDialogs.Instance.HideLoading();
                                await UserDialogs.Instance.AlertAsync(title: "Missing FingerPrint", message: $"There was an issue detecting the User fingerprint, Please try again", okText: "OK");
                           
                                IsBusy = false;
                            }
                        }
                        else
                        {
                            await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                            UserDialogs.Instance.HideLoading();
                            await _fingerPrintService.ReleaseAsync();
                            IsBusy = false;
                        }
                    }
                    else
                    {
                        //missing logged in user alert them to connect to internet and login
                        UserDialogs.Instance.HideLoading();
                        await App.Current.MainPage.DisplayAlert(
                        title: "Missing User Account",
                        message: "Your account could not be found locally. please connect to the Internet and try to login.",
                        AppResources.OK);
                        IsBusy = false;
                    }
                }
                else
                {
                    IsBusy = true;

                    AccountResponse result = null;

                    EnumeratorLoginResponse enumeratorResult = null;

                    var model = new MyFingerPrintResult();
                    UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
                    IsBusy = true;
                    var initResult = await _fingerPrintService.LaunchAsync();
                    if (initResult.Success)
                    {
                        UserDialogs.Instance.HideLoading();
                        UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                        var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
                        UserDialogs.Instance.HideLoading();
                        if (captureResult.Success == true)
                        {
                            UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

                            if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                            {
                                await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                                UserDialogs.Instance.HideLoading();
                                IsBusy = false;
                            }

                            if (captureResult.Area < 60 || captureResult.Area is null)
                            {
                                await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                                UserDialogs.Instance.HideLoading();
                                IsBusy = false;
                            }

                            if (captureResult.Quality < 60 || captureResult.Quality is null)
                            {
                                await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                                UserDialogs.Instance.HideLoading();
                                IsBusy = false;
                            }

                            var fpBmp = _fingerPrintService.GenerateBmp(captureResult.FpImage);

                            var fpBMPBase64String = Convert.ToBase64String(fpBmp);

                            SerialNumber = _serviceImei.GetSerialNumber();
                            if (String.IsNullOrEmpty(SerialNumber))
                            {
                                DeviceIMEI = Settings.Current.DeviceSerialNumber;
                                SerialNumber = Settings.Current.DeviceSerialNumber;
                            }
                            else
                            {
                                Settings.Current.DeviceSerialNumber = SerialNumber;
                                DeviceIMEI = SerialNumber;
                            }

                            //Prompt for IMEI Number
                            if (String.IsNullOrEmpty(DeviceIMEI))
                            {
                                var input = await App.Current.MainPage.DisplayPromptAsync(AppResources.IMEIDescription, AppResources.ConfirmIMEINumber, AppResources.Confirm, AppResources.Cancel, placeholder: "Key serial number here");
                                if (!string.IsNullOrEmpty(input))
                                {

                                    UserDialogs.Instance.HideLoading();
                                    DeviceIMEI = input ?? string.Empty;
                                    Settings.Current.DeviceSerialNumber = input ?? string.Empty;
                                }
                                else
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSignin,
                                    message: AppResources.UnabletoSigninDevice + "\n " + AppResources.DeviceIMEI + ": " + DeviceIMEI + "\n",
                                    AppResources.OK);
                                    return;
                                }
                            }

                            var loginVm = new LoginVm
                            {
                                Bmp = fpBMPBase64String,
                                SerialNumber = SerialNumber
                            };

                            var json = JsonConvert.SerializeObject(loginVm);

                            UserDialogs.Instance.HideLoading();

                            UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....2%", MaskType.Gradient);

                            enumeratorResult = await _api.LoginEnumerator(loginVm, Settings.Current.AccessToken);
                            if (enumeratorResult != null && enumeratorResult.Enumerator !=null && string.IsNullOrEmpty(enumeratorResult.Error))
                            {

                                Preferences.Clear(); //clear all the settings

                                Settings.Reset();// clear all the settings

                                Settings.Current.AccessToken = "Bearer " + enumeratorResult.Token?.AccessToken;
                                Settings.Current.AccessTokenExpirationDate = enumeratorResult.Token.TokenExpiryDate;
                                Settings.Current.AccessTokenIssuedDate = enumeratorResult.Token.AccessTokenIssuedDate;
                                Settings.Current.AccessTokenType = enumeratorResult.Token.TokenType;

                                //set current logged in user
                                Settings.Current.UserName = enumeratorResult?.Enumerator.UserName ?? string.Empty;

                                // Get password expiry days from system settings
                                var expirySetting = enumeratorResult.SystemSetting.FirstOrDefault(x => x.key == "PASSWORD.EXPIRY.DAYS");
                                if (expirySetting == null || !int.TryParse(expirySetting.Value, out int expiryDays))
                                {
                                    expiryDays = 0;
                                }

                                // Check if the enumerator exists
                                var enumerator = enumeratorResult.Enumerator;
                                if (enumerator != null)
                                {
                                    var lastChanged = enumerator.PasswordChangedOn;

                                    bool shouldReset = lastChanged == null || lastChanged.Value.AddDays(expiryDays) < DateTime.UtcNow;

                                    if (shouldReset)
                                    {
                                        IsBusy = false;
                                        await Shell.Current.GoToAsync($"{nameof(ResetPasswordPage)}");
                                    }
                                }

                                await App.Database.DeleteAllSystemSettingsAsync(); //delete existing settings data

                                if (!string.IsNullOrEmpty(enumeratorResult.Error))
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSignin,
                                    message: enumeratorResult.Error + " " + enumeratorResult.ErrorDescription,
                                    AppResources.OK);
                                    return;
                                }
                                else if (enumeratorResult.EnumeratorDevices == null)
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSigninRegistrationCentre,
                                    message: enumeratorResult.Error,
                                    AppResources.OK);
                                    return;
                                }

                                UserDialogs.Instance.HideLoading();

                                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....35%", MaskType.Gradient);


                                try
                                {
                                    //Processe Downloaded Settings
                                    await ProcessDownloadedSettings(enumeratorResult);

                                    UserDialogs.Instance.HideLoading();

                                    UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....90%", MaskType.Gradient);


                                    var LoggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", enumeratorResult.Enumerator.UserName.ToString());
                                    if (LoggedInEnumerator != null)
                                    {
                                        var EnumeratorRole = App.Database.GetTableRow<Roles>("Roles", "Id", LoggedInEnumerator.RoleId.ToString());
                                        if (EnumeratorRole != null)
                                        {
                                            var RegisteredDistrict = App.Database.GetTableRow<District>("District", "Id", LoggedInEnumerator.DistrictId.ToString());
                                            //Settup the profile
                                            if (EnumeratorRole.Name == "Supervisor")
                                            {
                                                Settings.Current.IsEnumerator = false;
                                                Settings.Current.IsSuperVisor = true;
                                                Settings.Current.EnumeratorId = enumeratorResult?.Enumerator.Id ?? 0;
                                            }
                                            else
                                            {
                                                Settings.Current.IsEnumerator = true;
                                                Settings.Current.IsSuperVisor = false;
                                                Settings.Current.EnumeratorId = enumeratorResult?.Enumerator.Id ?? 0;
                                            }

                                            Settings.Current.EnumerationAreaId = enumeratorResult.Enumerator.EnumerationAreaId;
                                            Settings.Current.RegistrationPlanId = enumeratorResult.Enumerator.RegistrationPlanId;
                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                            Settings.Current.FirstName = enumeratorResult?.Enumerator.FullName ?? string.Empty;
                                            Settings.Current.Email = enumeratorResult?.Enumerator.Email ?? string.Empty;
                                            Settings.Current.UserName = enumeratorResult?.Enumerator.UserName ?? string.Empty;
                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                            Settings.Current.HasSyncedDataDownwards = true;
                                            Settings.Current.District = RegisteredDistrict.Name;
                                            Settings.Current.EnumerationAreaName = enumeratorResult.Enumerator.EnumerationAreaName ?? string.Empty;
                                            DisplayName = Settings.Current.FirstName;
                                            EmailAddress = Settings.Current.Email;
                                            UserName = Settings.Current.UserName;
                                            Supervisor = Settings.Current.Supervisor;
                                            AssignedDistrict = Settings.Current.District;
                                            AssignedEnumerationArea = Settings.Current.EnumerationAreaName;
                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                            Settings.LoggedIn = true;
                                            Settings.EnumeratorId = enumeratorResult?.Enumerator.Id ?? 0;
                                            Settings.FirstRun = false;
                                            Settings.Current.UserLoginTime = DateTime.Now;

                                            UserDialogs.Instance.HideLoading();

                                            await Shell.Current.GoToAsync($"///{nameof(HomePage)}");

                                            IsBusy = false;


                                        }
                                        else
                                        {
                                            UserDialogs.Instance.HideLoading();
                                            await App.current.MainPage.DisplayAlert(
                                            title: "Undefined Profile",
                                            message: "Your assigned profile is not part of the Mobile App Registered Profiles",
                                            AppResources.OK);
                                            IsBusy = false;
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        UserDialogs.Instance.HideLoading();
                                        await App.current.MainPage.DisplayAlert(
                                        title: "Undefined UserName",
                                        message: "Your assigned UserName is not part of the download mobile app users", AppResources.OK);
                                        IsBusy = false;
                                        return;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    IsBusy = false;
                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: enumeratorResult.Error,
                                    message: enumeratorResult.ErrorDescription + "\n" + ex.Message,
                                    AppResources.OK);
                                    return;
                                }
                            }
                            else
                            {
                                IsBusy = false;
                                UserDialogs.Instance.HideLoading();
                                await App.Current.MainPage.DisplayAlert(
                                title: "Missing User Account",
                                message: "The account with the Provided fingerprints is missing.Please enroll your fingerprints and try again \n" + AppResources.KindlyTryAgain,
                                AppResources.OK);
                                return;
                            }

                        }
                        else
                        {
                            UserDialogs.Instance.HideLoading();
                            await UserDialogs.Instance.AlertAsync(title: "Missing Finger", message: $"There was an issue  getting the User finger, Please try again", okText: "OK");
                            UserDialogs.Instance.HideLoading();
                            IsBusy = false;
                        }
                    }
                    else
                    {
                        await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        await _fingerPrintService.ReleaseAsync();
                        IsBusy = false;
                    }
                }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                UserDialogs.Instance.HideLoading();
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.ErrorSigningin,
                    message: ex.Message.ToString(),
                    AppResources.OK);

            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;

            }
        }

        [RelayCommand]
        private async Task Login()
        {
            if (IsBusy)
                return;

            // Verify permission to access the device's location
            var locationinuse = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (locationinuse != PermissionStatus.Granted)
            {
                await App.Current.MainPage.DisplayAlert(AppResources.DeniedPermissions, AppResources.LocationPermissionDescription, AppResources.OK);
                return;
            }

            var validationResult = _validator.Validate(this);

            if (!validationResult.IsValid)
            {
                ValidateMessage = GetErrorListFromValidationResult(validationResult);
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninError,
                message: ValidateMessage,
                AppResources.OK);
                return;
            }

            if (string.IsNullOrWhiteSpace(pin))
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninInformation,
                message: AppResources.SigninInformationText,
                AppResources.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(UserNameId))
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninInformation,
                message: AppResources.EnumeratorSupervisorNumber,
                AppResources.OK);
                return;
            }
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    IsBusy = true;
                    var hashedPassword = EasyMd5.Hash(Pin.ToString());
                    var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", UserNameId.ToString());
                    if (Enumerator != null)
                    {
                        if (Enumerator.PasswordHash == hashedPassword)
                        {
                            var today = DateTime.Now.Date;

                            SystemSettings offlineSettings = new();

                            if (Enumerator.IsSupervisor)
                            {
                                offlineSettings = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "SUPERVISOR.OFFLINE.DAYS");
                            }
                            else
                            {
                                offlineSettings = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "ENUMERATOR.OFFLINE.DAYS");
                            }


                            if (offlineSettings != null)
                            {
                                var ExpiryDate = Enumerator.AppLoginDate.AddDays(Convert.ToInt32(offlineSettings.Value));

                                if (ExpiryDate > today)
                                {
                                    var confirm = await App.Current.MainPage.DisplayAlert("Info !!", $"Your are allowed to login to the USR Mobile App while you are offline for a period not exceeding {offlineSettings.Value} Days after which you will need internet access to login again. Your Offline Login access Expires On:" + " " + ExpiryDate, AppResources.Proceed, AppResources.Cancel);
                                    if (confirm)
                                    {
                                        if (Enumerator.IsSupervisor == false && Enumerator.IsEnumerator == false)
                                        {
                                            await App.Current.MainPage.DisplayAlert(
                                            title: "Missing Profile",
                                            message: "The User profile with the given credentials could not be found. Kindly login to the APP while connected to the Internet",
                                            AppResources.OK);
                                            return;
                                        }

                                        if (Enumerator.IsEnumerator == true)
                                        {
                                            Enumerator.IsActive = true;
                                            Enumerator.IsLoggedIn = true;
                                            Settings.Current.EnumerationAreaId = Enumerator.EnumerationAreaId;
                                            Settings.Current.RegistrationPlanId = Enumerator.RegistrationPlanId;
                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                            Settings.Current.HasSyncedDataDownwards = true;
                                            Settings.Current.EnumerationAreaName = Enumerator.EnumerationAreaName ?? string.Empty;
                                            DisplayName = $"{Settings.Current.FirstName}";
                                            EmailAddress = $"{Settings.Current.Email}";
                                            UserName = $"{Settings.Current.UserName}";
                                            Supervisor = $"{Settings.Current.Supervisor}";
                                            AssignedDistrict = $"{Settings.Current.District}";
                                            AssignedEnumerationArea = Settings.Current.EnumerationAreaName;
                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                            Settings.Current.LoggedIn = true;
                                            Settings.Current.IsSuperVisor = false;
                                            Settings.Current.IsEnumerator = true;
                                            IsEnumerator = Settings.Current.IsEnumerator;
                                            Settings.Current.FirstRun = false;
                                            await Shell.Current.GoToAsync($"//{nameof(HomePage)}");
                                            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
                                            Settings.Current.UserLoginTime = DateTime.Now;

                                            IsBusy = false;
                                        }

                                        if (Enumerator.IsSupervisor == true)
                                        {
                                            Settings.Current.EnumerationAreaId = Enumerator.EnumerationAreaId;
                                            Settings.Current.RegistrationPlanId = Enumerator.RegistrationPlanId;
                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                            Settings.Current.FirstName = Enumerator.FullName ?? string.Empty;
                                            Settings.Current.Email = Enumerator.Email ?? string.Empty;
                                            Settings.Current.UserName = Enumerator.UserName ?? string.Empty;
                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                            Settings.Current.HasSyncedDataDownwards = true;
                                            Settings.Current.IsSuperVisor = true;
                                            Settings.Current.IsEnumerator = false;
                                            Settings.Current.EnumerationAreaName = Enumerator.EnumerationAreaName ?? string.Empty;
                                            DisplayName = Settings.Current.FirstName;
                                            EmailAddress = Settings.Current.Email;
                                            UserName = Settings.Current.UserName;
                                            AssignedDistrict = Settings.Current.District;
                                            AssignedEnumerationArea = Settings.Current.EnumerationAreaName;
                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                            Settings.Current.LoggedIn = true;
                                            Settings.Current.IsSuperVisor = true;
                                            Settings.Current.IsEnumerator = false;
                                            IsSupervisor = Settings.Current.IsSuperVisor;
                                            IsEnumerator = Settings.Current.IsEnumerator;
                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                            Settings.Current.FirstRun = false;
                                            Settings.Current.UserLoginTime = DateTime.Now;

                                            await Shell.Current.GoToAsync($"///{nameof(HomePage)}");
                                            IsBusy = false;
                                        }

                                    }
                                    else
                                    {
                                        IsBusy = false;
                                        UserDialogs.Instance.HideLoading();
                                        return;
                                    }
                                }
                                else
                                {
                                    await App.Current.MainPage.DisplayAlert(
                                    title: "Offline Access Period Expired",
                                    message: $"You are only allowed to access USR Mobile app while you are Offline for a period not exceeding {offlineSettings.Value} Days. You are required to Login to the App while connected to the Internet. You Offline access Period Expired on:" + " " + ExpiryDate,
                                    AppResources.OK);
                                    return;
                                }
                            }
                            else
                            {
                                await App.Current.MainPage.DisplayAlert(
                                title: "Offline Access Period",
                               message: "You are only allowed to access USR Mobile app while you are Offline for a period not exceeding defined Number of Days. This has not been define in the MIS. Kindly contact the system administrator to setup Enumerator Offline Login Duration",
                               AppResources.OK);
                                return;
                            }
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(
                            title: "Invalid Password",
                            message: "The Password Provided is Invalid.Kindly Login using the correct Password",
                            AppResources.OK);
                            return;
                        }
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(
                        title: "Invalid UserName",
                        message: "The UserName Provided is Invalid.Kindly Login using the correct UserName Or You are not assigned to the Device.Kindly liase with your supervisor.",
                        AppResources.OK);
                        return;
                    }
                }
                else
                {
                    IsBusy = true;

                    AccountResponse result = null;

                    EnumeratorLoginResponse enumeratorResult = null;

                    var loginTokenVm = new LoginTokenVm
                    {
                        username = UserNameId,
                        password = Pin,
                        grant_type = "mobile"
                    };

                    UserDialogs.Instance.HideLoading();

                    UserDialogs.Instance.ShowLoading("Please wait , Logging you in.......", MaskType.Gradient);

                    result = await _api.LoginAsync(loginTokenVm);
                    if (result != null && result?.AccessToken != null)
                    {
                        Preferences.Clear(); //clear all the settings
                        Settings.Reset();// clear all the settings

                        Settings.Current.AccessToken = "Bearer " + result.AccessToken;
                        Settings.Current.AccessTokenExpirationDate = DateTime.Now.AddMonths(1);
                        Settings.Current.AccessTokenIssuedDate = DateTime.Now;
                        Settings.Current.AccessTokenType = result.TokenType;
                        try
                        {
                            //Get  the Device Serial
                            SerialNumber = _serviceImei.GetSerialNumber();
                            if (string.IsNullOrEmpty(SerialNumber))
                            {
                                SerialNumber = Settings.Current.DeviceSerialNumber;
                            }
                            else
                            {
                                Settings.Current.DeviceSerialNumber = SerialNumber;
                            }

                            //Prompt for IMEI Number
                            if (string.IsNullOrEmpty(SerialNumber))
                            {
                                var input = await App.Current.MainPage.DisplayPromptAsync(AppResources.IMEIDescription, AppResources.ConfirmIMEINumber, AppResources.Confirm, AppResources.Cancel, placeholder: "Key serial number here");
                                if (!string.IsNullOrEmpty(input))
                                {

                                    UserDialogs.Instance.HideLoading();
                                    SerialNumber = input ?? string.Empty;
                                    Settings.Current.DeviceSerialNumber = input ?? string.Empty;
                                }
                                else
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSignin,
                                    message: AppResources.UnabletoSigninDevice + "\n " + AppResources.DeviceIMEI + ": " + DeviceIMEI + "\n" + AppResources.SoftwareVersion + SoftwareVersion + "\n" + AppResources.SerialNo + SimSerialNumber,
                                    AppResources.OK);
                                    return;
                                }
                            }

                            var model2 = new LoginVm
                            {
                                UserId = UserNameId,
                                Pin = pin,
                                SerialNumber = SerialNumber
                            };


                            UserDialogs.Instance.HideLoading();
                            UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....2%", MaskType.Gradient);

                            enumeratorResult = await _api.LoginEnumerator(model2, Settings.Current.AccessToken);
                            if (enumeratorResult != null && string.IsNullOrEmpty(enumeratorResult.Error))
                            {

                                //set current logged in user
                                Settings.Current.UserName = enumeratorResult?.Enumerator.UserName ?? string.Empty;

                                // Get password expiry days from system settings
                                var expirySetting = enumeratorResult.SystemSetting.FirstOrDefault(x => x.key == "PASSWORD.EXPIRY.DAYS");

                                if (expirySetting == null || !int.TryParse(expirySetting.Value, out int expiryDays))
                                {
                                    // Handle missing or invalid expiry setting (optional)
                                    expiryDays = 0;
                                }

                                // Check if the enumerator exists
                                var enumerator = enumeratorResult.Enumerator;
                                if (enumerator != null)
                                {
                                    var lastChanged = enumerator.PasswordChangedOn;

                                    bool shouldReset = lastChanged == null || lastChanged.Value.AddDays(expiryDays) < DateTime.UtcNow;

                                    if (shouldReset)
                                    {
                                        UserDialogs.Instance.HideLoading();
                                        IsBusy = false;
                                        await Shell.Current.GoToAsync($"{nameof(ResetPasswordPage)}");
                                        return;
                                    }
                                }

                                await App.Database.DeleteAllSystemSettingsAsync(); //delete existing settings data

                                if (!string.IsNullOrEmpty(enumeratorResult.Error))
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSignin,
                                    message: enumeratorResult.Error + " " + enumeratorResult.ErrorDescription,
                                    AppResources.OK);
                                    return;
                                }
                                else if (enumeratorResult.EnumeratorDevices == null)
                                {

                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: AppResources.UnableSigninRegistrationCentre,
                                    message: enumeratorResult.Error,
                                    AppResources.OK);
                                    return;
                                }

                                UserDialogs.Instance.HideLoading();

                                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....35%", MaskType.Gradient);


                                try
                                {
                                    //Processe Downloaded Settings
                                    await ProcessDownloadedSettings(enumeratorResult);

                                    UserDialogs.Instance.HideLoading();

                                    UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....90%", MaskType.Gradient);

                                    var LoggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", enumeratorResult.Enumerator.UserName.ToString());
                                    if (LoggedInEnumerator != null)
                                    {
                                        var EnumeratorRole = App.Database.GetTableRow<Roles>("Roles", "Id", LoggedInEnumerator.RoleId.ToString());
                                        if (EnumeratorRole != null)
                                        {
                                            var RegisteredDistrict = App.Database.GetTableRow<District>("District", "Id", LoggedInEnumerator.DistrictId.ToString());
                                            if (EnumeratorRole.Name == "Supervisor")
                                            {
                                                Settings.Current.IsEnumerator = false;
                                                Settings.Current.IsSuperVisor = true;
                                                Settings.Current.EnumeratorId = enumeratorResult?.Enumerator.EnumeratorId ?? 0;
                                            }
                                            else
                                            {
                                                Settings.Current.IsEnumerator = true;
                                                Settings.Current.IsSuperVisor = false;
                                                Settings.Current.EnumeratorId = enumeratorResult?.Enumerator.EnumeratorId ?? 0;
                                            }

                                            Settings.Current.EnumerationAreaId = enumeratorResult.Enumerator.EnumerationAreaId;
                                            Settings.Current.DeviceSerialNumber = DeviceIMEI;
                                            Settings.Current.FirstName = enumeratorResult?.Enumerator.FullName ?? string.Empty;
                                            Settings.Current.Email = enumeratorResult?.Enumerator.Email ?? string.Empty;
                                            Settings.Current.UserName = enumeratorResult?.Enumerator.UserName ?? string.Empty;
                                            Settings.Current.LastSyncDown = DateTime.UtcNow;
                                            Settings.Current.HasSyncedDataDownwards = true;
                                            Settings.Current.District = RegisteredDistrict.Name;
                                            Settings.Current.EnumerationAreaName = enumeratorResult?.Enumerator.EnumerationAreaName ?? string.Empty;
                                            DisplayName = $"{Settings.Current.FirstName}";
                                            EmailAddress = $"{Settings.Current.Email}";
                                            UserName = $"{Settings.Current.UserName}";
                                            Supervisor = $"{Settings.Current.Supervisor}";
                                            AssignedDistrict = $"{Settings.Current.District}";
                                            AssignedEnumerationArea = enumeratorResult?.Enumerator.EnumerationAreaName ?? string.Empty;
                                            AppVersion = AppResources.Version + AppInfo.VersionString;
                                            Settings.LoggedIn = true;
                                            Settings.FirstRun = false;
                                            Settings.Current.UserLoginTime = DateTime.Now;
                                            UserDialogs.Instance.HideLoading();
                                            await Shell.Current.GoToAsync($"///{nameof(HomePage)}");

                                            IsBusy = false;
                                        }
                                        else
                                        {
                                            UserDialogs.Instance.HideLoading();
                                            await App.current.MainPage.DisplayAlert(
                                            title: "Undefined Profile",
                                            message: "Your assigned profile is not part of the Mobile App Registered Profiles",
                                            AppResources.OK);
                                            IsBusy = false;
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        UserDialogs.Instance.HideLoading();
                                        await App.current.MainPage.DisplayAlert(
                                        title: "Undefined UserName",
                                        message: "Your assigned UserName is not part of the download mobile app users",
                                            AppResources.OK);
                                        IsBusy = false;
                                        return;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    IsBusy = false;
                                    UserDialogs.Instance.HideLoading();
                                    await App.Current.MainPage.DisplayAlert(
                                    title: enumeratorResult.Error,
                                    message: enumeratorResult.ErrorDescription + "\n" + ex.Message,
                                    AppResources.OK);
                                    return;
                                }

                            }
                            else
                            {
                                IsBusy = false;
                                UserDialogs.Instance.HideLoading();
                                await App.Current.MainPage.DisplayAlert(
                                title: enumeratorResult.Error,
                                message: enumeratorResult.ErrorDescription + "\n" + AppResources.KindlyTryAgain,
                                AppResources.OK);
                                return;
                            }
                        }

                        catch (Exception ex)
                        {
                            IsBusy = false;
                            UserDialogs.Instance.HideLoading();
                            await App.Current.MainPage.DisplayAlert(
                            title: AppResources.UnableSignin,
                            message: ex.ToString(),
                            AppResources.OK);
                            return;
                        }
                    }
                    else
                    {
                        IsBusy = false;
                        UserDialogs.Instance.HideLoading();
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.CheckYourUserNamePassword,
                        message: result.ErrorDescription,
                        AppResources.OK);
                    }
                }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                UserDialogs.Instance.HideLoading();
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.ErrorSigningin,
                message: ex.Message.ToString(),
                AppResources.OK);

            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;

            }
        }
        public async Task ProcessDownloadedSettings(EnumeratorLoginResponse vm)
        {
            try
            {

                //Download Biometrics and Save Locally
                if (vm.EnumeratorFingerPrints != null && vm.EnumeratorFingerPrints.Any())
                {
                    foreach (var finger in vm.EnumeratorFingerPrints)
                    {
                        EnumeratorFingerPrint biometric = new();
                        biometric.EnumeratorId = finger.EnumeratorId;
                        if (finger.Bmp != null)
                        {
                            string fileName = Guid.NewGuid() + "_" + vm.Enumerator.UserName + "_BMPPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                            fileName += ".bmp";

                            biometric.Bmp = await LoadPhotoStreamAsync(finger.Bmp, fileName);
                        }

                        if (finger.Wsq != null)
                        {
                            string fileName = Guid.NewGuid() + "_" + vm.Enumerator.UserName + "_WSQPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                            fileName += ".wsq";

                            biometric.Wsq = await LoadPhotoStreamAsync(finger.Wsq, fileName);
                        }

                        if (finger.Iso != null)
                        {
                            string fileName = Guid.NewGuid() + "_" + vm.Enumerator.UserName + "_ISOPhoto_" + DateTime.UtcNow.ToString("yyyyMMddhmmss");
                            fileName += ".fmr";

                            biometric.Iso = await LoadPhotoStreamAsync(finger.Iso, fileName);
                        }

                        //save fingerprint data locally
                        await App.Database.AddOrUpdateAsync(biometric);
                    }
                }
                if (vm.Roles != null)
                {

                    foreach (var item in vm.Roles)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }
                }

                if (vm.MasterNames != null)
                {

                    foreach (var item in vm.MasterNames)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }
                }
                if (vm.SystemSetting != null)
                {

                    foreach (var item in vm.SystemSetting)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }
                }


                UserDialogs.Instance.HideLoading();

                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....40%", MaskType.Gradient);

                if (vm.Enumerator != null)
                {
                    vm.Enumerator.AppLoginDate = DateTime.Now;
                    vm.Enumerator.LastLoginDate = DateTime.Now;
                    vm.Enumerator.LastActivityDate = DateTime.Now;
                    await App.Database.AddOrUpdateAsync(vm.Enumerator);
                }
                if (vm.Supervisor != null)
                {
                    vm.Enumerator.SupervisorUserName = vm.Supervisor.UserName;
                    vm.Enumerator.LastLoginDate = DateTime.Now;
                    vm.Enumerator.AppLoginDate = DateTime.Now;
                    vm.Enumerator.LastActivityDate = DateTime.Now;
                    await App.Database.AddOrUpdateAsync(vm.Supervisor);
                }

                if (vm.CRFQuestions != null)
                {

                    foreach (var item in vm.CRFQuestions)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }
                }


                if (vm.SupervisorMembers != null)
                {

                    foreach (var item in vm.SupervisorMembers)
                    {
                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
                if (vm.SystemCodes != null)
                {

                    foreach (var item in vm.SystemCodes)
                    {
                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
                if (vm.SystemCodeDetails != null)
                {

                    foreach (var item in vm.SystemCodeDetails)
                    {
                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
                if (vm.States != null)
                {

                    foreach (var item in vm.States)
                    {
                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
                if (vm.Roles != null)
                {

                    foreach (var item in vm.Roles)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }

                }

                UserDialogs.Instance.HideLoading();

                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....45%", MaskType.Gradient);



                if (vm.SystemSetting != null)
                {

                    foreach (var item in vm.SystemSetting)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }
                }
                if (vm.Communities != null)
                {

                    foreach (var item in vm.Communities)
                    {

                        await App.Database.AddOrUpdateAsync(item);

                    }

                }

                UserDialogs.Instance.HideLoading();

                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....50%", MaskType.Gradient);


                if (vm.Districts != null)
                {

                    foreach (var item in vm.Districts)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }

                if (vm.Regions != null)
                {

                    foreach (var item in vm.Regions)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }

                if (vm.EnumerationAreaCommunities != null)
                {

                    foreach (var item in vm.EnumerationAreaCommunities)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }

                UserDialogs.Instance.HideLoading();

                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....70%", MaskType.Gradient);

                if (vm.Devices != null)
                {
                    foreach (var item in vm.Devices)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }


                if (vm.EnumeratorDevices != null)
                {
                    foreach (var item in vm.EnumeratorDevices)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
                else
                {

                    UserDialogs.Instance.HideLoading();
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.UnableSignin,
                    message: AppResources.MissingDevice,
                    AppResources.OK);
                    return;
                }

                UserDialogs.Instance.HideLoading();

                UserDialogs.Instance.ShowLoading("Please wait , Setting up mobile app Locally.....80%", MaskType.Gradient);


                if (vm.SupervisorDevices != null)
                {
                    foreach (var item in vm.SupervisorDevices)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }

                if (vm.MembersDevices != null)
                {
                    foreach (var item in vm.MembersDevices)
                    {

                        await App.Database.AddOrUpdateAsync(item);
                    }
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: "Error Signing In",
                message: $"There was an error Signing you in. Please try again later. {ex.Message}",
                AppResources.OK);
                UserDialogs.Instance.HideLoading();
                return;

            }
        }

        [RelayCommand]
        private Task Signup()
        {
            return Browser.OpenAsync("", BrowserLaunchMode.SystemPreferred);
        }

        [RelayCommand]
        private async Task RecoverPin()
        {
            try
            {

                await Shell.Current.GoToAsync($"{nameof(RecoverPinPage)}");

            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: ex.Message,
                    AppResources.OK);
                return;
            }
        }


        [RelayCommand]
        private async Task CancelLogout()
        {
            await Shell.Current.GoToAsync($"///{nameof(HomePage)}", true);
        }

    }
}