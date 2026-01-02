using MvvmHelpers;
using QA.Mobile.Database;
using QA.Mobile.Models;
using QA.Mobile.ViewModels;
using static System.Net.Mime.MediaTypeNames;

namespace QA.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class HouseholdRegistrationsAssetsPage : ContentPage
{
    private HouseholdRegistrationsAssetsPageViewModel vm;
    public HouseholdRegistrationsAssetsPage()
    {
        InitializeComponent();
        if (string.IsNullOrEmpty(registrationId))
        {
            BindingContext = vm = new HouseholdRegistrationsAssetsPageViewModel();

        }
    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            BindingContext = vm = new HouseholdRegistrationsAssetsPageViewModel();
        }
    }
    private void OnSwitchToggled(object sender, ToggledEventArgs e)
    {
        var switchControl = (Switch)sender;
        var toggledItem = (SelectableItemWrapper<SystemCodeDetail>)switchControl.BindingContext;
        if (toggledItem != null)
        {
            bool isToggled = e.Value;  // Get new toggle value
            vm.SelectedAssetPhoto = vm.GetRandomDurableGood();
            if (vm.SelectedAssetPhoto == null)
            {
                lblAssetPhoto.Text = "No asset photo has been taken";
                AssetsPhotos.IsVisible = false;
            }
            else
            {
                lblAssetPhoto.Text = $"Please take a Photo of {vm.SelectedAssetPhoto.Description} *";
                AssetsPhotos.IsVisible = true;
            }

            if (vm.LoadedAllDurableGoods != null && vm.LoadedAllDurableGoods.Any())
            {
                AssetsPhotos.IsVisible = true;
            }
            else
            {
                AssetsPhotos.IsVisible = false;
            }
        }

        if (vm.LoadedAllDurableGoods != null && vm.LoadedAllDurableGoods.Any())
        {
            if (vm.SelectedAssetPhoto == null)
            {
                AssetsPhotos.IsVisible = false;
            }
            else
            {
                AssetsPhotos.IsVisible = true;
            }
        }
        else
        {
            AssetsPhotos.IsVisible = false;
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

        if (BindingContext is HouseholdRegistrationsAssetsPageViewModel bindingContext)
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

