using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class HouseholdsRegistrationsInProgressPage : ContentPage
{

    private HouseholdsRegistrationsInProgressPageViewModel vm;

    public HouseholdsRegistrationsInProgressPage()
	{
		InitializeComponent();
        BindingContext = vm = new HouseholdsRegistrationsInProgressPageViewModel();
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdsRegistrationsInProgressPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync(); 
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.AllInProgressHouseholds.Clear();
    }
   
}
