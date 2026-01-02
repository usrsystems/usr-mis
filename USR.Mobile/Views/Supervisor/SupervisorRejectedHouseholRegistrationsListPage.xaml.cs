using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorRejectedHouseholRegistrationsListPage : ContentPage
{

    private RegisteredHouseholdViewModel vm;

    public SupervisorRejectedHouseholRegistrationsListPage()
    {
        InitializeComponent();
        BindingContext = vm = new RegisteredHouseholdViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is RegisteredHouseholdViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.OngoingHouseholdRegistrations.Clear();
        vm.RejectedHouseholdRegistrations.Clear();
        vm.ApprovedHouseholdRegistrations.Clear();
    }
}
