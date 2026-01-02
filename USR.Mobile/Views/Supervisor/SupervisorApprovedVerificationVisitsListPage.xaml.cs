using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;
namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorApprovedVerificationVisitsListPage : ContentPage
{
    VerificationVisitsListViewModel ViewModel => vm ?? (vm = BindingContext as VerificationVisitsListViewModel);
    private VerificationVisitsListViewModel vm;

    public SupervisorApprovedVerificationVisitsListPage()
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
            vm.LoadRejectedVerificationVisitsHouseholds();
            vm.LoadReassignedVerificationVisitsHouseholds();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.VerificationReassignedVisitsHouseholdRegistrations.Clear();
        vm.VerificationCompleteVisitsHouseholdRegistrations.Clear();
        vm.VerificationRejectedVisitsHouseholdRegistrations.Clear();
    }
}