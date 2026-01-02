
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdRegistrationsHousingPage : ContentPage
{
    private HouseholdRegistrationsHousingPageViewModel vm;
    public HouseholdRegistrationsHousingPage()
    {
        InitializeComponent();
  
        BindingContext = vm = new HouseholdRegistrationsHousingPageViewModel();

    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = new HouseholdRegistrationsHousingPageViewModel();
        }
    }

    private void NumberofRooms_Clicked(object sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry)
        { 
            
            // Allow only digits (no decimals or special characters)
            string filteredText = new string(e.NewTextValue.Where(char.IsDigit).ToArray());
            // Prevents the user from entering invalid characters
            if (entry.Text != filteredText)
            {
                entry.Text = filteredText;
            }

            if (int.TryParse(e.NewTextValue, out int numberOfRooms))
            {
                if (numberOfRooms == 0)
                {
                    NumberofRooms.TextColor = Colors.Red;
                    NumberofRooms.Text = string.Empty;
                }
                else
                {

                    NumberofRooms.TextColor = Colors.Black;
                }
            }
            else
            {
                NumberofRooms.TextColor = Colors.Red;
            }
        }
    }

    private void AmountEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry)
        {
            // Allow only digits (no decimals or special characters)
            string filteredText = new string(e.NewTextValue.Where(char.IsDigit).ToArray());

            // Prevents the user from entering invalid characters
            if (entry.Text != filteredText)
            {
                entry.Text = filteredText;
            }
        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdRegistrationsHousingPageViewModel bindingContext)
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
