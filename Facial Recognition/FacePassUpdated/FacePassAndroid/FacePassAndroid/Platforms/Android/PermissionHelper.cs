using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace FacePassAndroid;

public class PermissionHelper
{
    public static async Task<bool> RequestCameraAndStorageAsync()
    {
        var camStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (camStatus != PermissionStatus.Granted)
        {
            if (Permissions.ShouldShowRationale<Permissions.Camera>())
                await Application.Current.MainPage.DisplayAlert("Permission Required", "Camera access is needed for face recognition.", "OK");

            camStatus = await Permissions.RequestAsync<Permissions.Camera>();
        }
        
        // STORAGE (optional: adjust based on Android version if needed)
        var storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
        if (storageStatus != PermissionStatus.Granted)
        {
            if (Permissions.ShouldShowRationale<Permissions.StorageRead>())
                await Application.Current.MainPage.DisplayAlert("Permission Required", "Storage access is needed to load models and save faces.", "OK");

            storageStatus = await Permissions.RequestAsync<Permissions.StorageRead>();
        }
        
        return camStatus == PermissionStatus.Granted && storageStatus == PermissionStatus.Granted;
    }
}