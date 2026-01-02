using Microsoft.Maui.Controls;
using FacePassAndroid;
namespace FacePassAndroid;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(FaceManagerPage), typeof(FaceManagerPage));
        Routing.RegisterRoute(nameof(CameraPagePerview), typeof(CameraPagePerview));
    }
}