using System;
using System.Windows.Input;
using QA.Mobile.Database;
using QA.Mobile.Views;
using QA.Mobile.Translations;
using CommunityToolkit.Mvvm.Input;


namespace QA.Mobile.ViewModels
{
    public partial class ConsentConfirmationPageViewModel : LocalBaseViewModel
    {
        public ConsentConfirmationPageViewModel(int registrationId)
        {
            var data = App.Database.GetTableRow<SystemSettings>("SystemSettings", "key", "REGISTRATION.CONSENT");

            ConsentNote = Translate(data.key);

            Household = App.Database.GetTableRows<Registration>("Registration").Where(r => r.ThirdPartySampleDetailId == registrationId).OrderBy(r => r.Id).FirstOrDefault();

           //Household = App.Database.GetTableRow<Registration>("Registration", "ThirdPartySampleDetailId", registrationId.ToString());

        }

        private Registration _household;
        public Registration Household
        {
            get => _household;
            set
            {
                if (_household != value)
                {
                    _household = value;
                    OnPropertyChanged(nameof(Household));
                }
            }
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
                if(Household == null)
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.PleaseTryAgain,
                     message:"The household registration could not be found.",
                     AppResources.OK);
                    return;
                }
                else
                {
                    IsBusy = true;
                    await Shell.Current.GoToAsync($"../{nameof(HouseHoldRegistrationPage)}?{nameof(HouseholdRegistrationViewModel.RegistrationId)}={Household.Id}");
                    return;
                }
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
                if (Household == null)
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.PleaseTryAgain,
                     message: "The household registration could not be found.",
                     AppResources.OK);
                    return;
                }

                IsBusy = true;

                await Shell.Current.GoToAsync($"../{nameof(DeclinedHouseholdRegistrationPage)}?{nameof(DeclinedHouseholdRegistrationPage.RegistrationId)}={Household.ThirdPartySampleDetailId}");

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

