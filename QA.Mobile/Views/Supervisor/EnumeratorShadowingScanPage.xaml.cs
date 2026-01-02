using Acr.UserDialogs;
using Java.Lang;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using QA.Mobile.Database;
using QA.Mobile.Models;

namespace QA.Mobile.Views.Supervisor;

public partial class EnumeratorShadowingScanPage : ContentPage
{
    public EnumeratorShadowingScanPage()
    {
        InitializeComponent();
    }

    private async void CameraBarcodeReaderView_BarcodesDetected(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
    {
        try
        {
            Dispatcher.Dispatch(async () =>
            {
                await Task.Delay(300);

                UserDialogs.Instance.ShowLoading("Scanning", MaskType.Gradient);


                var enumeratorQR = $"{e.Results[0].Value}";


                if (string.IsNullOrEmpty(enumeratorQR) && enumeratorQR.Length < 1)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "No QR code detected. Please try again.", "OK");
                    UserDialogs.Instance.HideLoading();
                    return;
                }
                else
                {

                    barcodeReader.IsDetecting = false;
                    // Check if the QR code is valid JSON
                    //var decryptedJson = Decrypt(enumeratorQR, Constants.EncryptionKey);
                    var scanneddetails = JsonConvert.DeserializeObject<QRCodeViewModel>(enumeratorQR);
                    //bool expiredQRCode = (DateTime.Now - scanneddetails.Timestamp).TotalMinutes >1;
                    if (scanneddetails == null)
                    {
                        await App.Current.MainPage.DisplayAlert("Error", "Invalid QR code format. Please scan a valid QR code.The QR Code has Expired, Please ensure you are with the Enumerator", "OK");
                        UserDialogs.Instance.HideLoading();
                        return;
                    }
                    else
                    {
                        var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", scanneddetails.EnumeratorId.ToString());
                        if (Enumerator == null)
                        {
                            await App.Current.MainPage.DisplayAlert("Invalid Enumerator", "The QR Code scanned is from an Enumerator who is not part of your team members. Please scan a valid QR code.", "OK");
                            UserDialogs.Instance.HideLoading();
                            return;
                        }
                        else
                        {
                            await Task.Delay(300);
                            barcodeReader.IsDetecting = false;
                            await Shell.Current.GoToAsync($"{nameof(EnumeratorShadowingRegistrationPage)}?{nameof(EnumeratorShadowingRegistrationPage.EnumeratorId)}={scanneddetails.EnumeratorId}");
                            UserDialogs.Instance.HideLoading();
                        }
                    }
                }
            });

            UserDialogs.Instance.HideLoading();
        }
        catch (JsonException)
        {
            await App.Current.MainPage.DisplayAlert("Error", "Invalid QR code format. Please scan a valid QR code.", "OK");
            UserDialogs.Instance.HideLoading();
            return;
        }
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
    protected override void OnAppearing()
    {
        base.OnAppearing();

        MainThread.BeginInvokeOnMainThread(() =>
        {
            barcodeReader.IsDetecting = true;
            barcodeReader.IsTorchOn = false;
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        barcodeReader.IsDetecting = false;
    }
}