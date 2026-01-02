using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    public partial class SupervisorHouseholdRegistrationUpdatesListPage : ContentPage
    {
        HouseholdRegistrationUpdatesViewModel ViewModel => vm ?? (vm = BindingContext as HouseholdRegistrationUpdatesViewModel);
        private HouseholdRegistrationUpdatesViewModel vm;

        public SupervisorHouseholdRegistrationUpdatesListPage()
        {
            InitializeComponent();
            BindingContext = vm = new HouseholdRegistrationUpdatesViewModel();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is HouseholdRegistrationUpdatesViewModel bindingContext)
            {
                bindingContext.OnAppearing();
                vm.LoadCompletedHouseholds();
                vm.LoadApprovedHouseholds();
                vm.LoadRejectedHouseholds();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            vm.CompletedHouseholdRegistrations.Clear();
            vm.ApprovedHouseholdRegistrations.Clear();
            vm.RejectedHouseholdRegistrations.Clear();
        }
    }
}
