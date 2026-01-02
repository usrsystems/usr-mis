using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class RegistrationLandingPage : ContentPage
{
    private RegistrationLandingPageViewModel vm;

    public RegistrationLandingPage()
	{
		InitializeComponent();
        BindingContext = vm = new RegistrationLandingPageViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (vm == null)
        {
            vm = new RegistrationLandingPageViewModel();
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
