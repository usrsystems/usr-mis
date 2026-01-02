using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class SupervisorDeclinedHouseholdRegistrationPage : ContentPage
{
    public DeclinedHouseholdRegistrationViewModel vm { get; set; }
    public SupervisorDeclinedHouseholdRegistrationPage()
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
            BindingContext = vm = new DeclinedHouseholdRegistrationViewModel(int.Parse(Uri.UnescapeDataString(value)));
        }
    }

}
