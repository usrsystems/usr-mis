using System;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Views;
using USR.Mobile.Translations;
using CommunityToolkit.Mvvm.Input;


namespace USR.Mobile.ViewModels
{
    public partial class ConsentConfirmationPageViewModel : LocalBaseViewModel
    {
        public ConsentConfirmationPageViewModel()
        {
            var data = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "REGISTRATION.CONSENT");
           
            ConsentNote = Translate(data.key);
        }

        public string ConsentNote { get; set; }

        private bool _selectedConfirm;
        public bool SelectedConfirm
        {
            get => _selectedConfirm;
            set
            {
                if (_selectedConfirm == value) return;
                _selectedConfirm = value;
                this.OnPropertyChanged();
            }
        }


        [RelayCommand]
        private async Task HouseholdConsent()
        {
            try
            {
                        
                IsBusy = true;
                
                await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseholdRegistrationViewModel.RegistrationId)}={0}");

                return;
            }
            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                 title: AppResources.PleaseTryAgain,
                 message: e.Message,
                 AppResources.OK);
                return;
            }
        }

        [RelayCommand]
        private async Task HouseholdDeclinedConsent()
        {
            try
            {

                IsBusy = true;

                await Shell.Current.GoToAsync($"../{nameof(DeclinedHouseholdRegistrationPage)}?{nameof(DeclinedHouseholdRegistrationPage.RegistrationId)}={0}");

                return;
            }
            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                 title: AppResources.PleaseTryAgain,
                 message: e.Message,
                 AppResources.OK);
                return;
            }
        }
    }
}

