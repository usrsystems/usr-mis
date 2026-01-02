using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class DeclinedRegistrationPage : ContentPage
{
    private DeclinedHouseholdRegistrationViewModel vm;

    public DeclinedRegistrationPage()
    {
        InitializeComponent();
        BindingContext = vm = new DeclinedHouseholdRegistrationViewModel(0);
    }

}