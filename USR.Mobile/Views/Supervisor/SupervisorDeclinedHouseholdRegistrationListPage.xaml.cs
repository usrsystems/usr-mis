using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor;


[QueryProperty(nameof(EnumeratoId), nameof(EnumeratoId))]
public partial class SupervisorDeclinedHouseholdRegistrationListPage : ContentPage
{
    private DeclinedHouseholdRegistrationsPageViewModel vm;

    public SupervisorDeclinedHouseholdRegistrationListPage()
    {
        InitializeComponent();
        BindingContext = vm = new DeclinedHouseholdRegistrationsPageViewModel();
    }

    private string enumeratoId { get; set; }
    public string EnumeratoId
    {
        get => enumeratoId;
        set
        {
            enumeratoId = value;

            this.BindingContext = vm = new DeclinedHouseholdRegistrationsPageViewModel();

        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DeclinedHouseholdRegistrationsPageViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            BindingContext = vm;
            await vm.InitializePendingReviewsAsync(int.Parse(Uri.UnescapeDataString(EnumeratoId)));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        vm.DeclinedHouseholdRegistrations.Clear();
    }
}

