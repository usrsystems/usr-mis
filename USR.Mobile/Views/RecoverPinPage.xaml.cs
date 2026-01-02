using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class RecoverPinPage : ContentPage
{

    private ResetPasswordViewModel vm;

    public RecoverPinPage()
	{
		InitializeComponent();

		BindingContext = vm = new ResetPasswordViewModel(ApiService.Instance);

	}
}