using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

[XamlCompilation(XamlCompilationOptions.Compile)]
[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class SupervisorRegistrationMembersListPage : ContentPage
{
    private SupervisorRegistrationDetailPageViewModel vm;

    public SupervisorRegistrationMembersListPage()
    {
        InitializeComponent();
    }

    private string registrationId { get; set; }
    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;

            BindingContext = vm = new SupervisorRegistrationDetailPageViewModel();

        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SupervisorRegistrationDetailPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
            vm.HouseholdMembers.Clear();
            vm.HouseholdMembers.AddRange(vm.GetHouseholdMembers(Convert.ToInt32(registrationId)));
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.HouseholdMembers.Clear();
    }
}
