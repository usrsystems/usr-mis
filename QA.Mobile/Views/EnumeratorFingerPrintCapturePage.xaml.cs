using QA.Mobile.Interface;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

public partial class EnumeratorFingerPrintCapturePage : ContentPage
{
    private EnumeratorFingerPrintCaptureViewModel vm;
    private readonly IFingerPrintService _fingerPrintService;

    public EnumeratorFingerPrintCapturePage(IFingerPrintService fingerPrintService)
    {
        InitializeComponent();
        _fingerPrintService = fingerPrintService;
        this.BindingContext = vm = new EnumeratorFingerPrintCaptureViewModel(_fingerPrintService, ApiService.Instance);

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnumeratorFingerPrintCaptureViewModel bindingContext)
        {

            bindingContext.OnAppearing();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}