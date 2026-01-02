using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class FingerPrintHouseholdMembersPage : ContentPage
{
    private FingerPrintHouseholdMembersViewModel vm;

    public FingerPrintHouseholdMembersPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is FingerPrintHouseholdMembersViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }


    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;

            this.BindingContext = vm = new FingerPrintHouseholdMembersViewModel(int.Parse(Uri.UnescapeDataString(value)));

        }
    }

}
