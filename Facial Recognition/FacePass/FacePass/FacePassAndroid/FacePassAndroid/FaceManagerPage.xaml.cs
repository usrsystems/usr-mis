using System;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Text;

namespace FacePassAndroid;


public partial class FaceManagerPage : ContentPage
{
    public ObservableCollection<MainActivity.UserModel> RegisteredUsers { get; set; } = new();

    // Binding properties for UI
    public bool HasUsers => RegisteredUsers.Count > 0;
    public string UserCountText => RegisteredUsers.Count == 0 ? "No users registered" :
                                  RegisteredUsers.Count == 1 ? "1 user registered" :
                                  $"{RegisteredUsers.Count} users registered";
    public bool IsRefreshing { get; set; }
    public Command RefreshCommand { get; }

    public FaceManagerPage()
    {
        InitializeComponent();
        RefreshCommand = new Command(async () => await RefreshUsers());
        BindingContext = this;
    }

    private async Task RefreshUsers()
    {
        IsRefreshing = true;
        OnPropertyChanged(nameof(IsRefreshing));

        await Task.Delay(500); // Small delay for smooth animation
        LoadRegisteredUsers();

        IsRefreshing = false;
        OnPropertyChanged(nameof(IsRefreshing));
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadRegisteredUsers(); // Refresh the list every time we come back to this page
    }

    void LoadRegisteredUsers()
    {
        RegisteredUsers.Clear();
        var users = MainActivity.Instance.GetRegisteredUsers();
        foreach (var user in users)
            RegisteredUsers.Add(user);

        // Notify UI of property changes
        OnPropertyChanged(nameof(HasUsers));
        OnPropertyChanged(nameof(UserCountText));
    }

    private async void OnEnrollClicked(object sender, EventArgs e)
    {
        string action = await DisplayActionSheet(
            "Register Face",
            "Cancel",
            null,
            "📷 Use Camera",
            "🖼 Choose from Gallery");

        switch (action)
        {
            case "📷 Use Camera":
                await LaunchCameraEnrollmentAsync();
                break;

            case "🖼 Choose from Gallery":
                await LaunchGalleryEnrollmentAsync();
                break;
        }
    }
    private async Task LaunchCameraEnrollmentAsync()
    {
        await Shell.Current.GoToAsync(nameof(CameraPagePerview));
    }
    private async Task LaunchGalleryEnrollmentAsync()
    {
        await DisplayAlert("Gallery Enrollment", "Launching gallery picker...", "OK");
        // TODO: Let user pick image → bitmap → addFace → bindGroup → save to DB
    }

    private async void OnClearAllClicked(object sender, EventArgs e)
    {
        if (RegisteredUsers.Count == 0)
        {
            await DisplayAlert("No Users", "There are no registered users to clear.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Clear All Faces",
            $"Are you sure you want to delete all {RegisteredUsers.Count} registered users? This action cannot be undone.",
            "Yes, Delete All", "Cancel");

        if (confirm)
        {
            try
            {
                // Implement clear logic directly using MainActivity and DatabaseHelper
                var users = MainActivity.Instance.GetRegisteredUsers();
                var dbHelper = new DatabaseHelper(Platform.CurrentActivity ?? MainActivity.Instance);

                foreach (var user in users)
                {
                    var faceTokenBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(user.FaceToken);

                    // Remove from FacePass SDK
                    MainActivity.FaceHandler?.UnBindGroup("default-group", faceTokenBytes);
                    MainActivity.FaceHandler?.DeleteFace(faceTokenBytes);

                    // Remove from database
                    dbHelper.DeleteUserByFaceToken(user.FaceToken);
                }

                dbHelper.Close();
                LoadRegisteredUsers(); // Refresh the list and update bindings
                await DisplayAlert("Success", $"All {users.Count} users have been cleared successfully.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to clear users: {ex.Message}", "OK");
            }
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is MainActivity.UserModel user)
        {
            bool confirm = await DisplayAlert("Delete", $"Delete user '{user.Name}'?", "Yes", "No");
            if (confirm)
            {
                try
                {
                    var faceTokenBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(user.FaceToken);
                    var dbHelper = new DatabaseHelper(Platform.CurrentActivity ?? MainActivity.Instance);

                    // Remove from FacePass SDK
                    MainActivity.FaceHandler?.UnBindGroup("default-group", faceTokenBytes);
                    MainActivity.FaceHandler?.DeleteFace(faceTokenBytes);

                    // Remove from database
                    dbHelper.DeleteUserByFaceToken(user.FaceToken);
                    dbHelper.Close();

                    // Refresh list and update bindings
                    LoadRegisteredUsers();
                    await DisplayAlert("Success", $"User '{user.Name}' has been deleted successfully.", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Failed to delete user: {ex.Message}", "OK");
                }
            }
        }
    }
}