using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorRecertificationsLandingPage : ContentPage
{
    private SupervisorRecertificationsLandingPageViewModel vm;

    public SupervisorRecertificationsLandingPage()
    {
        InitializeComponent();

        BindingContext = vm = new SupervisorRecertificationsLandingPageViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SupervisorRecertificationsLandingPageViewModel bindingContext)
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
