using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class CompletedVerificationsVisitsListPage : ContentPage
{
    VerificationVisitsListViewModel ViewModel => vm ?? (vm = BindingContext as VerificationVisitsListViewModel);

    private VerificationVisitsListViewModel vm;

    public CompletedVerificationsVisitsListPage()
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
            vm.LoadUnderWentVerificationVisitsHouseholds();
            vm.LoadVerificationVisitsHouseholds();
            vm.LoadOngoingHouseholdsVerificationVisits();
            vm.LoadAssignedVerificationVisitsHouseholds();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.VerificationVisitsHouseholdRegistrations.Clear();
        vm.UnderwentVerificationVisitsHouseholdRegistrations.Clear();
        vm.VerificationAssignedVisitsHouseholdRegistrations.Clear();
    }
}