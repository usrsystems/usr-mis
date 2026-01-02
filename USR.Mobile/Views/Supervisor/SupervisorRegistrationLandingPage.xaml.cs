using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorRegistrationLandingPage : ContentPage
{

    private SupervisorRegistrationLandingPageViewModel vm;

    public SupervisorRegistrationLandingPage()
    {
        InitializeComponent();
        BindingContext = vm = new SupervisorRegistrationLandingPageViewModel();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (vm == null)
        {
            vm = new SupervisorRegistrationLandingPageViewModel();
            BindingContext = vm;
        }

        await vm.InitializeAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await vm.UpdateRecordCountsAsync();
    }

}
