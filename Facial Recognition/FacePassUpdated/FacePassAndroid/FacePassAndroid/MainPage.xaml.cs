using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using FacePassAndroid;

namespace FacePassAndroid;

public partial class MainPage : ContentPage
{
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        bool permissionGranted = await PermissionHelper.RequestCameraAndStorageAsync();
        if (!permissionGranted)
        {
            await DisplayAlert("Permissions Required", "The app cannot function without Camera and Storage access.", "OK");
            return;
        }
        InitializeComponent();
        _ = InitializeSdkAndUpdateFeedback();
    }

    private async Task InitializeSdkAndUpdateFeedback()
    {
        lblFeedback.Text = "Initializing FacePass SDK...";
        lblFeedback.TextColor = Colors.Gray;

        // Call the async SDK initialization
        bool success = await MainActivity.Instance.InitializeSdkAsync(useDualCamera: false);

        if (success)
        {
            lblFeedback.Text = "FacePass SDK initialized successfully.";
            lblFeedback.TextColor = Colors.Green;
        }
        else
        {
            lblFeedback.Text = "Failed to initialize FacePass SDK.";
            lblFeedback.TextColor = Colors.Red;
        }
    }

    private async void OnOpenFaceManagerClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FaceManagerPage));
    }
}