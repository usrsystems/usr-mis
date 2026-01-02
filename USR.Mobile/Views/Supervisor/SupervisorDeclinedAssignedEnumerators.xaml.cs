using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorDeclinedAssignedEnumerators : ContentPage
{
    private SupervisorDeclinedAssignedEnumeratorsViewModel vm;
    public SupervisorDeclinedAssignedEnumerators()
    {
        InitializeComponent();
        BindingContext = vm = new SupervisorDeclinedAssignedEnumeratorsViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SupervisorDeclinedAssignedEnumeratorsViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}