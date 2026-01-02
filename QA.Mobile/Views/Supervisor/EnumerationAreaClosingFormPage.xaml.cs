using QA.Mobile.ViewModels;

namespace QA.Mobile.Views.Supervisor;

public partial class EnumerationAreaClosingFormPage : ContentPage
{
    private EnumerationAreaClosingFormPageViewModel vm;

    public EnumerationAreaClosingFormPage()
    {
        InitializeComponent();
        BindingContext = vm = new EnumerationAreaClosingFormPageViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnumerationAreaClosingFormPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }
}