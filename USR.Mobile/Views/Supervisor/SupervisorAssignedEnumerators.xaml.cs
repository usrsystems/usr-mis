using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class SupervisorAssignedEnumerators : ContentPage
{
    private MyTeamMembersViewModel vm;
    public SupervisorAssignedEnumerators()
	{
		InitializeComponent();
        BindingContext = vm = new MyTeamMembersViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is MyTeamMembersViewModel bindingContext)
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