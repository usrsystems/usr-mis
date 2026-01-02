
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Helpers;
using USR.Mobile.ViewModels;
namespace USR.Mobile.Views;

public partial class CompletedHouseholdRegistrationsPage : ContentPage
{

    RegistrationListViewModel ViewModel => vm ?? (vm = BindingContext as RegistrationListViewModel);

    private RegistrationListViewModel vm;

    public CompletedHouseholdRegistrationsPage()
    {
        InitializeComponent();
        BindingContext = vm = new RegistrationListViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is RegistrationListViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            vm.LoadDownloadedHouseholds();
            vm.LoadOngoingHouseholds();
            vm.LoadCompletedHouseholds();
            vm.LoadRejectedHouseholds();

        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.DownloadedHouseholdRegistrations.Clear();
        vm.OngoingHouseholdRegistrations.Clear();
        vm.CompletedHouseholdRegistrations.Clear();
        vm.RejectedHouseholdRegistrations.Clear();
    }
}

