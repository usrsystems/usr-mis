using QA.Mobile.Interface;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class ApplicantDataPage : ContentPage
{
    private ApplicantDataPageViewModel vm;

    public ApplicantDataPage(IFingerPrintService fingerPrintService)
    {
        InitializeComponent();

        if (string.IsNullOrEmpty(registrationId))
        {
            BindingContext = vm = new ApplicantDataPageViewModel(0);

        }
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = new ApplicantDataPageViewModel(int.Parse(Uri.UnescapeDataString(value)));
        }
    }

}