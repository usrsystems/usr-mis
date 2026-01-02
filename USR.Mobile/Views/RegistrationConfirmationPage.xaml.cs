using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    public partial class RegistrationConfirmationPage : ContentPage
    {
        private RegistrationConfirmationViewModel vm;
        public RegistrationConfirmationPage()
        {
            InitializeComponent();
        }

        private string registrationId { get; set; }

        public string RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;

                BindingContext = vm = new RegistrationConfirmationViewModel(int.Parse(Uri.UnescapeDataString(value)));
            }
        }

        private async void CameraBarcodeReaderView_BarcodesDetected(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
        {
            try
            {

                if (e?.Results != null)
                {
                    Dispatcher.Dispatch(async () =>
                    {
                        var scannedValue = e.Results[0].Value;

                        var jsonCompatible = ConvertToValidJson(scannedValue);

                        var trackingDetails = JsonConvert.DeserializeObject<QRTrackingNoViewModel>(jsonCompatible);

                        if (string.IsNullOrEmpty(trackingDetails.TrackingNo))
                        {
                            App.Current.MainPage.DisplayAlert("Error", "No QR code detected. Please try again.", "OK");
                            return;
                        }
                        //if (string.IsNullOrEmpty(trackingDetails.EnumeratorUserName))
                        //{
                        //    App.Current.MainPage.DisplayAlert("Error", "No Specified Enumerator for the Scanned QR Code. Please try again.", "OK");
                        //    return;
                        //}
                        //if (trackingDetails.EnumeratorUserName != Settings.Current.UserName)
                        //{
                        //    App.Current.MainPage.DisplayAlert("Invalid QR Code", "The Scanned QR Code was not assigned to you. Please scan assigned Household Tracking Numbers Code.", "OK");
                        //    return;
                        //}
                        if (!string.IsNullOrWhiteSpace(trackingDetails.TrackingNo))
                        {
                            txtTrackingNo.Text = trackingDetails.TrackingNo;
                            var HouseholdRegistration = await App.Database.GetTableRowAsync<Registration>("Registration", "TrackingNo", trackingDetails.TrackingNo);
                            if (HouseholdRegistration != null)
                            {
                                DisplayAlert("Duplicate Tracking No", "Registration found for the scanned tracking number.", "OK");
                            }
                            else
                            {
                                // Hide the scanner
                                vm.HasNoTrackingNumber = false;
                                ScannerWrapper.IsVisible = false;
                                barcodeReader.IsVisible = false;
                            }
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                App.Current.MainPage.DisplayAlert("Error", "An error occurred while processing the QR code: " + ex.Message, "OK");
                return;
            }
        }

        private string ConvertToValidJson(string input)
        {
            input = input.Trim('{', '}');

            var pairs = input.Split(',')
                             .Select(pair => pair.Split('='))
                             .Select(parts => $"\"{parts[0].Trim()}\": \"{parts[1].Trim()}\"");

            return "{ " + string.Join(", ", pairs) + " }";
        }


        protected override void OnAppearing()
        {
            base.OnAppearing();

            Shell.SetBackButtonBehavior(this, new BackButtonBehavior
            {
                IsEnabled = false,
                IsVisible = false
            });
        }
    }
}