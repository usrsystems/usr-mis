using QA.Mobile.ViewModels;

namespace QA.Mobile.Views.Supervisor;

public partial class SupervisorApprovedDeclinedHouseholdsRegistrationsListPage : ContentPage
{
    private DeclinedHouseholdRegistrationsPageViewModel vm;

    public SupervisorApprovedDeclinedHouseholdsRegistrationsListPage()
    {
        InitializeComponent();
        BindingContext = vm = new DeclinedHouseholdRegistrationsPageViewModel();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DeclinedHouseholdRegistrationsPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.LoadApprovedDeclinedHouseholdsDataAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.ApprovedDeclinedHouseholdRegistrations.Clear();
    }
}

