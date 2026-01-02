using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;


public partial class DeclinedHouseholdRegistrationsListPage : ContentPage
{
    private DeclinedHouseholdRegistrationsPageViewModel vm;

    public DeclinedHouseholdRegistrationsListPage()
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
            await vm.InitializeDeclinedRegistrationsAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.EnumeratorDeclinedHouseholdRegistrations.Clear();
    }

}
