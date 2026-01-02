
using System;
using System.Collections.Generic;
using USR.Mobile.Helpers;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Views;
using USR.Mobile.Translations;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;

namespace USR.Mobile.ViewModels
{
    public partial class ResetPasswordViewModel : LocalBaseViewModel
    {
        private readonly IApi _api;

        public ResetPasswordViewModel(IApi api)
        {
            _api = api;

        }
        private string oldpin;

        public string OldPin
        {
            get { return oldpin; }
            set { SetProperty(ref oldpin, value); }
        }
        private string newpin;

        public string NewPin
        {
            get { return newpin; }
            set { SetProperty(ref newpin, value); }
        }
        private string email;

        public string Email
        {
            get { return email; }
            set { SetProperty(ref email, value); }
        }
        private string password;

        public string Password
        {
            get { return password; }
            set { SetProperty(ref password, value); }
        }

        [RelayCommand]
        private async Task Login()
        {
            try
            {

                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }

        [RelayCommand]
        private async Task ResetPassword()
        {
            if (IsBusy)
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await App.Current.MainPage.DisplayAlert(AppResources.Offline, AppResources.Error, AppResources.OK);
                return;
            }

            if (string.IsNullOrWhiteSpace(oldpin))
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninInformation,
                message: AppResources.SigninInformationText,
                AppResources.OK
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(newpin))
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninInformation,
                message: AppResources.SigninInformationText,
                AppResources.OK
                );
                return;
            }

            //new password and old password cannot be the same
            if(oldpin.Trim() == newpin.Trim())
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.SigninInformation,
                message: "The Old Pin cannot be the same with the new User Pin",
                AppResources.OK
                );
                return;
            }


            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.Offline,
                    message: AppResources.OfflineText,
                    AppResources.OK
                    );
                    return;
                }
                IsBusy = true;
                ApiStatus enumeratorResult = null;

                    try
                    {
                        var model2 = new ResetPasswordVm
                        {
                            UserId = Settings.Current.UserName,
                            OldPin = oldpin,
                            NewPin = newpin
                        };

                        enumeratorResult = await _api.ResetPasswordsEnumerator(model2, Settings.Current.AccessToken);
                        if (enumeratorResult != null && enumeratorResult.SuccessStatus == true)
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert(
                            title: AppResources.Success,
                            message: "Your Password had been reset. Kindly use the new password to Login",
                            AppResources.OK);
                            await Shell.Current.GoToAsync($"///{nameof(LoginPage)}", true);
                        }
                        else
                        {
                            IsBusy = false;
                            await App.Current.MainPage.DisplayAlert(
                           title: AppResources.ErrorOccured,
                           message: enumeratorResult.ErrorDescription,
                           AppResources.OK);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.ErrorOccured,
                        message: ex.Message,
                        AppResources.OK);
                        return;
                    }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.ErrorOccured,
                message: ex.Message,
                AppResources.OK);
                return;
            }
        }

    }
}
