using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacePassAndroid;

public partial class CameraPagePerview : ContentPage
{
    public CameraPagePerview()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Wire up the navigation event from CameraPreview - try multiple times if needed
        _ = Task.Run(async () =>
        {
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(100); // Wait for handler to be ready

                if (cameraPreview.Handler?.PlatformView is CameraPreviewView nativeView)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        nativeView.OnNavigateAway += OnNavigateAway;
                    });
                    break;
                }
            }
        });

        lblStatus.Text = "🔍 Looking for face...";
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Unwire the event to prevent memory leaks
        if (cameraPreview.Handler?.PlatformView is CameraPreviewView nativeView)
        {
            nativeView.OnNavigateAway -= OnNavigateAway;
        }
    }

    private async void OnNavigateAway()
    {
        // Navigate back to FaceManagerPage after successful enrollment
        await Shell.Current.GoToAsync("..", true); // Go back to previous page (FaceManagerPage)
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", true); // Go back to previous page
    }
}