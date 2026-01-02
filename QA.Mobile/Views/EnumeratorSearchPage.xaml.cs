using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

public partial class EnumeratorSearchPage : ContentPage
{
    private EnumeratorSearchViewModel vm;
    public EnumeratorSearchPage()
    {
        InitializeComponent();

        BindingContext = vm = new EnumeratorSearchViewModel(ApiService.Instance);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnumeratorSearchViewModel bindingContext)
        {
            bindingContext.OnAppearing();
        }
    }


    protected override void OnDisappearing()
    {

        base.OnDisappearing();


    }


}