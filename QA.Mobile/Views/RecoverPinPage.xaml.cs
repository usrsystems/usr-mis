using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

public partial class RecoverPinPage : ContentPage
{

    private ResetPasswordViewModel vm;

    public RecoverPinPage()
	{
		InitializeComponent();

		BindingContext = vm = new ResetPasswordViewModel(ApiService.Instance);

	}
}