using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SupervisorHouseholdsRejectedPage : ContentPage
    {
        RegisteredHouseholdViewModel ViewModel => vm ?? (vm = BindingContext as RegisteredHouseholdViewModel);
        private RegisteredHouseholdViewModel vm;
        public SupervisorHouseholdsRejectedPage()
        {
            InitializeComponent();
            BindingContext = vm = new RegisteredHouseholdViewModel();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is RegisteredHouseholdViewModel bindingContext)
            {
                vm.LoadRejectedHouseholds();
            }

        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            vm.RejectedHouseholdRegistrations.Clear();
        }
    }
}