using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class RecertificationsLandingPage : ContentPage
{
    private RecertificationsLandingPageViewModel vm;

    public RecertificationsLandingPage()
    {
        InitializeComponent();
        BindingContext = vm = new RecertificationsLandingPageViewModel();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is RecertificationsLandingPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            vm.completedRecordsCount = vm.GetTotalCompletedRegistrationsList();
            vm.rejectedRecordsCount = vm.GetTotalRejectedRegistrationsList();
            vm.pendingRecordsCount = vm.GetTotalPendingReviewRegistrationsList();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.completedRecordsCount = 0;
        vm.rejectedRecordsCount = 0;
        vm.pendingRecordsCount = 0;
    }
}