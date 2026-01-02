
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdRegistrationDisplacementPage : ContentPage
{
    private HouseholdRegistrationDisplacementPageViewModel vm;
    public HouseholdRegistrationDisplacementPage()
    {
        InitializeComponent();

        this.BindingContext = vm = new HouseholdRegistrationDisplacementPageViewModel();
    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = new HouseholdRegistrationDisplacementPageViewModel();
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdRegistrationDisplacementPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}
