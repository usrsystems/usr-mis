
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    [QueryProperty(nameof(MemberId), nameof(MemberId))]
    public partial class SupervisorHouseholdMembersRegistrationPage : ContentPage
    {
        private SupervisorHouseholdMembersRegistrationViewModel vm;
        public SupervisorHouseholdMembersRegistrationPage()
        {
            InitializeComponent();
        }
        private string registrationId { get; set; }

        public string RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;
                NavigateViewModel();
            }
        }

        private async void NavigateViewModel()
        {
            try
            {
                BindingContext = vm = new SupervisorHouseholdMembersRegistrationViewModel(int.Parse(RegistrationId), MemberId);
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please Try Again!!",
                    message: e.Message,
                    "OK"
                );
            }
        }

        private string memberId { get; set; }

        public string MemberId
        {
            get => memberId;
            set
            {
                memberId = value;

                NavigateViewModel();
            }
        }


        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (vm != null)
            {
                vm.OnAppearing();
                await vm.InitializeAsync(MemberId);
            }
        }

    }
}
