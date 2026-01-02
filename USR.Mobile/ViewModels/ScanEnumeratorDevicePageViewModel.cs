using Acr.UserDialogs;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using ZXing.Net.Maui;

namespace USR.Mobile.ViewModels
{
    public partial class ScanEnumeratorDevicePageViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;
        private readonly ServiceImei _serviceImei;
        private string _barcodeText;


        public ScanEnumeratorDevicePageViewModel(IApi api)
        {
            _api = api;
            _serviceImei = new ServiceImei();

        }
        public async void HandleBarcodeDetected(object sender, BarcodeDetectionEventArgs args)
        {
            try
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {

                    var enumeratorUserName = args?.Results?.FirstOrDefault()?.Value;

                    if (!string.IsNullOrEmpty(enumeratorUserName))
                    {
                        var EnumeratorUserName = enumeratorUserName;
                        var EnumeratorDeviceIMEI = _serviceImei.GetSerialNumber();

                        //Prompt for IMEI Number
                        if (string.IsNullOrEmpty(EnumeratorDeviceIMEI))
                        {
                            var input = await App.Current.MainPage.DisplayPromptAsync(AppResources.IMEIDescription, AppResources.ConfirmIMEINumber, AppResources.Confirm, AppResources.Cancel, placeholder: "Key serial number here");
                            if (!string.IsNullOrEmpty(input))
                            {

                                UserDialogs.Instance.HideLoading();
                                EnumeratorDeviceIMEI = input ?? string.Empty;
                            }
                            else
                            {
                                UserDialogs.Instance.HideLoading();
                                await App.Current.MainPage.DisplayAlert(
                                title: AppResources.UnableSignin,
                                message: AppResources.UnabletoSigninDevice + "\n " + AppResources.DeviceIMEI + ": " + DeviceIMEI + "\n",
                                AppResources.OK);
                                await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                                return;
                            }
                        }


                        ScannedDeviceResponse result = null;

                        UserDialogs.Instance.HideLoading();

                        UserDialogs.Instance.ShowLoading("Please wait , Linking Device with User.......", MaskType.Gradient);


                        var devicelink = new DeviceLinkageVm
                        {
                            DeviceIMEI = EnumeratorDeviceIMEI,
                            UserName = EnumeratorUserName
                        };

                        result = await _api.LinkDeviceAsync(devicelink);
                        if (result != null && result?.Error == null)
                        {
                            UserDialogs.Instance.HideLoading();
                            await App.Current.MainPage.DisplayAlert(
                            title: "Device Linked Successfully",
                            message: "The device has been linked successfully, proceed to login ",
                            AppResources.OK);
                            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                            return;
                        }
                        else
                        {
                            UserDialogs.Instance.HideLoading();
                            await App.Current.MainPage.DisplayAlert(
                            title: "Issue Linking Device.-" + result.Error,
                            message: "There was an issue linking the device with the user.-" + result.ErrorDescription,
                            AppResources.OK);
                            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                            return;
                        }
                    }
                    else
                    {
                        UserDialogs.Instance.HideLoading();
                        await App.Current.MainPage.DisplayAlert(
                        title: "Invalid QR Code",
                        message: "The QR Code Scanned is invalid.Please scan a valid QR Code",
                        AppResources.OK);
                        await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                        return;
                    }
                });
            }
            catch (Exception ex)
            {
                UserDialogs.Instance.HideLoading();
                await App.Current.MainPage.DisplayAlert(
                title: "Error Linking the Device",
                message: "There was an issue linking the devic with the user" + ex.Message,
                AppResources.OK);
                await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
                return;
            }
        }
        public string BarcodeText
        {
            get => _barcodeText;
            set
            {
                if (_barcodeText != value)
                {
                    _barcodeText = value;
                    OnPropertyChanged();
                }
            }
        }

        public Command StartStopCameraCommand { get; }

    }
}
