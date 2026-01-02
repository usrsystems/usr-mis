using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class HouseholdRegistrationsCompletedPage : ContentPage
{

    private HouseholdRegistrationsCompletedPageViewModel vm;


    public HouseholdRegistrationsCompletedPage()
	{
		InitializeComponent();

        BindingContext = vm = new HouseholdRegistrationsCompletedPageViewModel();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdRegistrationsCompletedPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.AllCompletedHouseholds.Clear();
    }
}
