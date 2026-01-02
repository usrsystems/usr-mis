
using Syncfusion.Maui.Toolkit.TextInputLayout;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;


[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdRegistrationServices : ContentPage
{
    private HouseholdRegistrationServicesViewModel vm;

    public HouseholdRegistrationServices()
    {
        InitializeComponent();
        if (string.IsNullOrEmpty(registrationId))
        {
            BindingContext = vm = new HouseholdRegistrationServicesViewModel();

        }
    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = new HouseholdRegistrationServicesViewModel();
        }
    }

    private void NearestFacilityDistance_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry)
        {
            // Allow only digits and a single decimal point
            string filteredText = new string(e.NewTextValue.Where(c => char.IsDigit(c) || c == '.').ToArray());

            // Ensure only one decimal point is allowed
            int decimalCount = filteredText.Count(c => c == '.');
            if (decimalCount > 1)
            {
                filteredText = filteredText.Remove(filteredText.LastIndexOf('.'), 1);
            }

            // Prevent infinite loop by updating text safely
            if (entry.Text != filteredText)
            {
                entry.Dispatcher.Dispatch(() => entry.Text = filteredText);
            }

            if (filteredText != null)
            {
                if (double.TryParse(filteredText, out double distance))
                {
                    if (distance == 0)
                    {
                        HealthFacilityDistanceMobile.TextColor = Colors.Red;
                        HealthFacilityDistanceMobile.Text = string.Empty;
                    }
                    else
                    {
                        HealthFrequencyVisit.IsVisible = distance > 5;
                        HealthFacilityDistanceMobile.TextColor = Colors.Black;
                    }
                }
                else
                {
                    HealthFacilityDistanceMobile.TextColor = Colors.Red;
                }
            }
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdRegistrationServicesViewModel bindingContext)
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
