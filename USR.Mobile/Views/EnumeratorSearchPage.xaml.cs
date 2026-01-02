using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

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