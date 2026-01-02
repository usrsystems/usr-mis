using System.Diagnostics;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class RegistrationMembersListPage : ContentPage
{
    private RegistrationDetailViewModel vm;

    public RegistrationMembersListPage()
    {
        InitializeComponent();
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;

            this.BindingContext = vm = new RegistrationDetailViewModel();
        }
    }
   
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is RegistrationDetailViewModel bindingContext)
        {
            bindingContext.OnAppearing();

            BindingContext = vm;

            await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}
