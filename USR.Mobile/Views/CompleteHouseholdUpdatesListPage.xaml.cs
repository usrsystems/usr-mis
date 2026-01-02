using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class CompleteHouseholdUpdatesListPage : ContentPage
{

    HouseholdRegistrationUpdatesViewModel ViewModel => vm ?? (vm = BindingContext as HouseholdRegistrationUpdatesViewModel);

    private HouseholdRegistrationUpdatesViewModel vm;

    public CompleteHouseholdUpdatesListPage()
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