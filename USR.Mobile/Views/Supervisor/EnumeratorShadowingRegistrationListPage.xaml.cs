using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

public partial class EnumeratorShadowingRegistrationListPage : ContentPage
{
    private EnumeratorShadowingRegistrationListPageViewModel vm;

    public EnumeratorShadowingRegistrationListPage()
    {
        InitializeComponent();
        BindingContext = vm = new EnumeratorShadowingRegistrationListPageViewModel();

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is EnumeratorShadowingRegistrationListPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            vm.GetAllEnumeratorShadowingCheckLists();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

}