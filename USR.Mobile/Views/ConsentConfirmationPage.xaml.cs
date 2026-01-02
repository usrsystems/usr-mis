using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class ConsentConfirmationPage : ContentPage
{
    private ConsentConfirmationPageViewModel vm;

    public ConsentConfirmationPage()
	{
		InitializeComponent();
        this.BindingContext  = vm = new ConsentConfirmationPageViewModel();
    }
}