using USR.Mobile.Interface;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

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

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnumeratorFingerPrintCaptureViewModel bindingContext)
        {

            bindingContext.OnAppearing();
           await vm.LoadEnumeratorAsync();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}