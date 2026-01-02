using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class RejectedIncorrectHouseholdsListPage : ContentPage
{
   private HouseholdsRegistrationsRejectedPageViewModel vm;

    public RejectedIncorrectHouseholdsListPage()
    {
        InitializeComponent();

        BindingContext = vm = new HouseholdsRegistrationsRejectedPageViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdsRegistrationsRejectedPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.AllIncorectRejectedHouseholds.Clear();
    }


}
