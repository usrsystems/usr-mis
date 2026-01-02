using Camera.MAUI;
using Camera.MAUI.ZXingHelper;
using CommunityToolkit.Mvvm.Messaging;
using Newtonsoft.Json;
using USR.Mobile.Models;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;
using USR.Mobile.Views.Supervisor;
using static USR.Mobile.ViewModels.ScanEnumeratorDevicePageViewModel;
namespace USR.Mobile.Views;

public partial class ScanEnumeratorDevicePage : ContentPage
{
    private ScanEnumeratorDevicePageViewModel vm;

    private bool _isProcessing = false;
    public ScanEnumeratorDevicePage()
	{
		InitializeComponent();
        this.BindingContext = vm = new ScanEnumeratorDevicePageViewModel(ApiService.Instance);
    }

    private async void CameraBarcodeReaderView_BarcodesDetected(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs args)
    {
        try
        {
            if (_isProcessing) return; // Prevent multiple triggers
            _isProcessing = true;

            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await App.Current.MainPage.DisplayAlert(AppResources.PermissionDenied, AppResources.CameraPermissionRequired, AppResources.OK);
                _isProcessing = false; // Reset
                return;
            }

            Dispatcher.Dispatch(async () =>
            {
                var enumeratorQR = args?.Results?.FirstOrDefault()?.Value;

                if (string.IsNullOrEmpty(enumeratorQR))
                {
                    await App.Current.MainPage.DisplayAlert(AppResources.Error, AppResources.NoQRCodeDetected, AppResources.OK);
                    _isProcessing = false; // Reset
                    return;
                }

                if (string.IsNullOrEmpty(enumeratorQR) && enumeratorQR.Length < 1)
                {
                    await App.Current.MainPage.DisplayAlert(AppResources.Error, AppResources.NoQRCodeDetected, AppResources.OK);
                    _isProcessing = false; // Reset
                    return;
                }
                else
                {
                    if (string.IsNullOrEmpty(enumeratorQR))
                    {

                        await App.Current.MainPage.DisplayAlert(AppResources.Error, AppResources.InvalidQRCode, AppResources.OK);
                        _isProcessing = false; // Reset
                        return;
                    }
                    else
                    {
                        if (BindingContext is ScanEnumeratorDevicePageViewModel viewModel)
                        {
                            // Stop scanning while processing
                            barcodeReader.IsDetecting = false;

                            viewModel.HandleBarcodeDetected(sender, args);
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(AppResources.Error, AppResources.InvalidQRCode, AppResources.OK);
                            _isProcessing = false; // Reset
                        }
                    }
                }
                _isProcessing = false;
            });
        }
        catch (JsonException)
        {
            barcodeReader.IsDetecting = false;
            await App.Current.MainPage.DisplayAlert(AppResources.Error, AppResources.InvalidQRCode, AppResources.OK);
            _isProcessing = false;
            return;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}