using Syncfusion.Maui.Toolkit.TextInputLayout;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Helpers;
using USR.Mobile.Interface;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {

        public LoginPage()
        {
            InitializeComponent();
            // Load saved language from Preferences
            var savedLang = Preferences.Get("AppLanguage", "en");

            // Set the toggle based on saved language
            LanguageSwitch.IsToggled = savedLang == "so";


            this.BindingContext = new LoginViewModel(ApiService.Instance);
        }
        private void OnPasswordVisibilityToggled(object sender, PasswordVisibilityToggledEventArgs e)
        {
            bool passwordVisbility = e.IsPasswordVisible;
        }
        private async void OnAssignLabelTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"{nameof(ScanEnumeratorDevicePage)}");
            //await Navigation.PushAsync(new ScanEnumeratorDevicePage());
        }


        private void OnLanguageSwitchToggled(object sender, ToggledEventArgs e)
        {
            var switchToCulture = e.Value
                ? new CultureInfo("so-SO")  // Somali if ON
                : new CultureInfo("en-US"); // English if OFF

            Preferences.Set("AppLanguage", e.Value ? "so" : "en");

            // Apply culture to current thread
            Thread.CurrentThread.CurrentCulture = switchToCulture;
            Thread.CurrentThread.CurrentUICulture = switchToCulture;

            // Update LocalizationResourceManager so all bound texts update
            LocalizationResourceManager.Instance.Culture = switchToCulture;

        }
       

    }
}