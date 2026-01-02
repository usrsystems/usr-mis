using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class HouseholdsRegistrationsRejectedPage : ContentPage
{

    private HouseholdsRegistrationsRejectedPageViewModel vm;

    public HouseholdsRegistrationsRejectedPage()
	{
		InitializeComponent();

        BindingContext = vm = new HouseholdsRegistrationsRejectedPageViewModel();
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdsRegistrationsRejectedPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            vm.LoadHouseholdsRejectedDataAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}
