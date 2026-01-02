using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;


[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class DeclinedHouseholdRegistrationPage : ContentPage
{
    public DeclinedHouseholdRegistrationViewModel vm { get; set; }
    public DeclinedHouseholdRegistrationPage()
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