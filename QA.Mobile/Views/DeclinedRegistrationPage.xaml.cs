using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class DeclinedRegistrationPage : ContentPage
{
    private DeclinedHouseholdRegistrationViewModel vm;

    public DeclinedRegistrationPage()
    {
        InitializeComponent();
        BindingContext = vm = new DeclinedHouseholdRegistrationViewModel(0);
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {

        get => registrationId;
        set
        {
            registrationId = value;

            BindingContext = vm = new DeclinedHouseholdRegistrationViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DeclinedHouseholdRegistrationViewModel bindingContext)
        {
            bindingContext.OnAppearing();

            BindingContext = vm = new DeclinedHouseholdRegistrationViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}