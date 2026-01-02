using USR.Mobile.Interface;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;


[QueryProperty(nameof(MemberId), nameof(MemberId))]
public partial class SupervisorMemberFingerPrintsPage : ContentPage
{
    private FingerPrintHouseholdMemberCaptureViewModel vm;

    private readonly IFingerPrintService _fingerPrintService;

    public SupervisorMemberFingerPrintsPage(IFingerPrintService fingerPrintService)
    {
        InitializeComponent();

        _fingerPrintService = fingerPrintService;

    }

    private string memberId;
    public string MemberId
    {
        get => memberId;
        set
        {
            memberId = value;

            this.BindingContext = vm = new FingerPrintHouseholdMemberCaptureViewModel(_fingerPrintService, Uri.UnescapeDataString(value));

        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is FingerPrintHouseholdMemberCaptureViewModel bindingContext)
        {

            bindingContext.OnAppearing();
        }



    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is FingerPrintHouseholdMemberCaptureViewModel bindingContext)
        {
            bindingContext.OnDisappearing();
        }
    }
}