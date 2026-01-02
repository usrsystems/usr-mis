using Android.Runtime;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{

    public partial class LogoutPageViewModel :LocalBaseViewModel
    {
        public LogoutPageViewModel()
        {
            
        }

        [RelayCommand]
        public async Task LogOut()
        {
            if (IsBusy)
                return;

            try
            {
              
                IsBusy = true;
                Preferences.Clear();
                Settings.UserName = string.Empty;

                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Logout Error] {ex}");
                await App.Current.MainPage.DisplayAlert(title: AppResources.UnabletoLogout, message: " " + ex?.Message, AppResources.OK);
            }
        }


        [RelayCommand]
        public async Task CancelLogout()
        {
            await Shell.Current.GoToAsync($"///{nameof(HomePage)}", true);
        }
    }
}
