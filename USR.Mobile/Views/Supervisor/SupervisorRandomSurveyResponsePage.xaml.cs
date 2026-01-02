using USR.Mobile.Database;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class SupervisorRandomSurveyResponsePage : ContentPage
{
    private SupervisorRandomSurveyResponsePageViewModel vm;
    public SupervisorRandomSurveyResponsePage()
    {
        InitializeComponent();
        this.BindingContext = vm;
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;

            this.BindingContext = vm = new SupervisorRandomSurveyResponsePageViewModel(int.Parse(Uri.UnescapeDataString(value)));
        }
    }
}