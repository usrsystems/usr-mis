using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class RejectedIncompleteHouseholdsListPage : ContentPage
{
    private HouseholdsRegistrationsRejectedPageViewModel vm;

    public RejectedIncompleteHouseholdsListPage()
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
        vm.AllIncompleteRejectedHouseholds.Clear();
    }
}


