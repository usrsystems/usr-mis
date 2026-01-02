using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class FingerPrintHouseholdsPage : ContentPage
{
    private FingerPrintHouseholdsViewModel vm;
    public FingerPrintHouseholdsPage()
    {
        InitializeComponent();

        BindingContext = vm = new FingerPrintHouseholdsViewModel();
    }
}