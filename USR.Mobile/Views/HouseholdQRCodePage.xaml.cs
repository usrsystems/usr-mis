using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[XamlCompilation(XamlCompilationOptions.Compile)]
[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdQRCodePage : ContentPage
{
    private HouseholdQRCodePageViewModel vm;
    public HouseholdQRCodePage()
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

            BindingContext = vm = new HouseholdQRCodePageViewModel(int.Parse(Uri.UnescapeDataString(value)));
        }
    }
}