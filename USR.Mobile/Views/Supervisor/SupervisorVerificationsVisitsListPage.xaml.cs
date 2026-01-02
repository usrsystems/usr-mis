using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    public partial class SupervisorVerificationsVisitsListPage : ContentPage
    {

        VerificationVisitsListViewModel ViewModel => vm ?? (vm = BindingContext as VerificationVisitsListViewModel);
        private VerificationVisitsListViewModel vm;

        public SupervisorVerificationsVisitsListPage()
        {
            InitializeComponent();
            BindingContext = vm = new VerificationVisitsListViewModel(Navigation);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is VerificationVisitsListViewModel bindingContext)
            {
                bindingContext.OnAppearing();
                vm.LoadCompleteVerificationVisitsHouseholds();
                vm.LoadVerificationVisitsHouseholds();
                vm.LoadAssignedVerificationVisitsHouseholds();
                vm.LoadUnderWentVerificationVisitsHouseholds();
                vm.LoadReassignedVerificationVisitsHouseholds();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            vm.VerificationVisitsHouseholdRegistrations.Clear();
            vm.VerificationCompleteVisitsHouseholdRegistrations.Clear();
            vm.VerificationAssignedVisitsHouseholdRegistrations.Clear();
            vm.UnderwentVerificationVisitsHouseholdRegistrations.Clear();
            vm.VerificationReassignedVisitsHouseholdRegistrations.Clear();
        }
    }
}
