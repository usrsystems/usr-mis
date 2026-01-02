using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kotlin.Properties;
using Mapsui.UI.Maui;
using QA.Mobile.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static Android.Graphics.ColorSpace;

namespace QA.Mobile.ViewModels
{
    public partial class HouseholdsOnMapViewModel : LocalBaseViewModel
    {
        [ObservableProperty]
        public string title = "Households Map";
        public int householdCount = 0;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasSelectedHousehold))]
        private Pin? _selectedPin;

        public bool HasSelectedHousehold => SelectedPin != null;

        public List<RegistrationGpsRecord> mapHouseholds = new List<RegistrationGpsRecord>();
        
        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader
                mapHouseholds = await App.Database.GetMapHouseholds();
                householdCount = mapHouseholds.Count;
                Title = $"Households Map ({householdCount} households)";
                OnAppearing();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }

        [RelayCommand]

        public async Task ViewInGoogleMaps()
        {
            if (SelectedPin != null)
            {
                var uri = new Uri($"https://www.google.com/maps/dir/?api=1&destination={SelectedPin.Position.Latitude},{SelectedPin.Position.Longitude}");
                await Microsoft.Maui.ApplicationModel.Launcher.OpenAsync(uri);
            }
        }

        [RelayCommand]
        public async Task Call ()
        {
            if (SelectedPin != null)
            {
                var phoneNumber = (SelectedPin.Tag as RegistrationGpsRecord)?.PhoneNumber;
                if (!string.IsNullOrEmpty(phoneNumber))
                {
                    var uri = new Uri($"tel:+{phoneNumber}");
                    await Microsoft.Maui.ApplicationModel.Launcher.OpenAsync(uri);
                }
            }
        }

        [RelayCommand]
        public void CloseBottomSheet ()
        {
            SelectedPin = null;
        }
    }
}
