using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;


[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class ConsentConfirmationPage : ContentPage
{
    private ConsentConfirmationPageViewModel vm;

    public ConsentConfirmationPage()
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

            BindingContext = vm = new ConsentConfirmationPageViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ConsentConfirmationPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();

            BindingContext = vm = new ConsentConfirmationPageViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}