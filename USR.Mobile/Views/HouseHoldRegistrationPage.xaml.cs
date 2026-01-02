
using System.Text.RegularExpressions;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    public partial class HouseHoldRegistrationPage : ContentPage
    {

        private HouseholdRegistrationViewModel vm;
        public HouseHoldRegistrationPage()
        {
            InitializeComponent();
          
             BindingContext = vm = new HouseholdRegistrationViewModel();
        }

        private string registrationId { get; set; }

        public string RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;
                BindingContext = new HouseholdRegistrationViewModel();
            }
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is HouseholdRegistrationViewModel bindingContext)
            {
                bindingContext.OnAppearing();

                BindingContext = vm;

                await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

        }
    }
}