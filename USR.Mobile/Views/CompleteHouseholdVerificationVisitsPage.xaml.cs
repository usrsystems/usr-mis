using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class CompleteHouseholdVerificationVisitsPage : ContentPage
{
    private CompleteHouseholdVerificationVisitsPageViewModel vm;

    public CompleteHouseholdVerificationVisitsPage()
    {
        InitializeComponent();
        BindingContext = vm = new CompleteHouseholdVerificationVisitsPageViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CompleteHouseholdVerificationVisitsPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}