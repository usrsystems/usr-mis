using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    public partial class HouseholdUpdatesListPage : ContentPage
    {

        private HouseholdRegistrationUpdatesViewModel vm;

        public HouseholdUpdatesListPage()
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
                vm.PendingReviewHouseholds();
                vm.LoadCompletedHouseholds();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            vm.PendingReviewHouseholdRegistrations.Clear();
            vm.CompletedHouseholdRegistrations.Clear();
        }
    }
}