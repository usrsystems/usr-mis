using USR.Mobile.Database;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;

[XamlCompilation(XamlCompilationOptions.Compile)]

[QueryProperty(nameof(EnumeratorId), nameof(EnumeratorId))]
[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class EnumeratorShadowingRegistrationPage : ContentPage
{
    private EnumeratorShadowingRegistrationPageViewModel vm;
    public EnumeratorShadowingRegistrationPage()
    {
        InitializeComponent();
    }
    private string enumeratorId { get; set; }

    public string EnumeratorId
    {
        get => enumeratorId;
        set
        {
            enumeratorId = value;

            NavigateViewModel();
        }
    }
    private async void NavigateViewModel()
    {
        try
        {
            BindingContext = vm = new EnumeratorShadowingRegistrationPageViewModel(RegistrationId, int.Parse(EnumeratorId));
        }
        catch (Exception e)
        {
            await App.Current.MainPage.DisplayAlert(
                title: "Please Try Again!!!!",
                message: e.Message,
                "OK"
            );
        }
    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;

            NavigateViewModel();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (vm != null)
        {
            vm.OnAppearing();
            await vm.InitializeAsync(RegistrationId, int.Parse(EnumeratorId));
        }
    }
}