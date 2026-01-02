using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

public partial class FingerPrintHouseholdsPage : ContentPage
{
    private FingerPrintHouseholdsViewModel vm;
    public FingerPrintHouseholdsPage()
    {
        InitializeComponent();

        BindingContext = vm = new FingerPrintHouseholdsViewModel();
    }
}