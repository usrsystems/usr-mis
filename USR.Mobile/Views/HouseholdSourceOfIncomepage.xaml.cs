using MvvmHelpers;
using System.Globalization;
using System.Linq;
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdSourceOfIncomepage : ContentPage
{

    private LanguageConverter languageConverter = new LanguageConverter();

    public CultureInfo CurrentCulture = Thread.CurrentThread.CurrentUICulture;

    private HouseholdSourceOfIncomePageViewModel vm;
    public HouseholdSourceOfIncomepage()
    {
        InitializeComponent();
       BindingContext = vm = new HouseholdSourceOfIncomePageViewModel();
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = new HouseholdSourceOfIncomePageViewModel();
        }
    }
    private void OnSwitchToggled(object sender, ToggledEventArgs e)
    {
        var switchControl = (Switch)sender;
        var toggledItem = (SelectableItemWrapper<SystemCodeDetail>)switchControl.BindingContext;
        //Check if toggled on add to LoadMainIncomes else remove
        if (toggledItem != null)
        {
            bool isToggled = e.Value;  // Get new toggle value
            if(toggledItem.Item.Code=="Other" && toggledItem.IsSelected==true)
            {
                txtOtherIncomeSources.IsVisible =true;
            }
            else
            {
                txtOtherIncomeSources.IsVisible = false;
            }

            

            var mainIncome = App.Database.SystemCodeDetailGetById(toggledItem.Item.Id);

            // Add or remove the item from LoadMainIncomes based on toggle
            if (isToggled)
            {
                mainIncome.Description = Translate(mainIncome.Code);
                if (!vm.LoadMainIncomes.Contains(mainIncome))
                    vm.LoadMainIncomes.Add(mainIncome);
            }
            else
            {
                var existing = vm.LoadMainIncomes.FirstOrDefault(x => x.Id == mainIncome.Id);
                if (existing != null)
                    vm.LoadMainIncomes.Remove(existing);
            }

        }

        var humanitarianAid = vm.LoadMainIncomes.Where(x => x.Code.Contains("HumanitarianAid") || x.Code.Contains("PublicSafety"));
        if (humanitarianAid != null && humanitarianAid.Any())
        {
            HumaniterianAid.IsVisible = true;
            vm.IsReceivingHumaniterianAid = true;
            DayToDayPurchases.IsVisible = false;
        }
        else
        {
            HumaniterianAid.IsVisible = false;
            vm.IsReceivingHumaniterianAid = false;
            DayToDayPurchases.IsVisible = true;
        }
        // Optional force refresh (if needed):
        vm.LoadMainIncomes = new ObservableRangeCollection<SystemCodeDetail>(vm.LoadMainIncomes);
        MainSourcesofIncome.ItemsSource = vm.LoadMainIncomes;
    }

    public string Translate(string curString)
    {
        var translated = curString;
        try
        {
            translated = languageConverter.Convert(curString, CurrentCulture).ToString();
        }
        catch (Exception e)
        {

        }
        return translated;
    }

    private void OnItemTapped(object sender, ItemTappedEventArgs e)
    {
        var tappeditem = e.Item;
       
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdSourceOfIncomePageViewModel bindingContext)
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
