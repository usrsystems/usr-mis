using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class HouseholdsVerificationsLandingPage : ContentPage
{

    private HouseholdsVerificationsLandingPageViewModel vm;


    public HouseholdsVerificationsLandingPage()
    {
        InitializeComponent();
        BindingContext = vm = new HouseholdsVerificationsLandingPageViewModel();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdsVerificationsLandingPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}
