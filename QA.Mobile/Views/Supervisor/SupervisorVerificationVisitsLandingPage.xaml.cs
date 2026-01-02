using QA.Mobile.ViewModels;

namespace QA.Mobile.Views.Supervisor;

public partial class SupervisorVerificationVisitsLandingPage : ContentPage
{

    private SupervisorVerificationsLandingPageViewModel vm;

    public SupervisorVerificationVisitsLandingPage()
    {
        InitializeComponent();
        BindingContext = vm = new SupervisorVerificationsLandingPageViewModel();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SupervisorVerificationsLandingPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}