using CommunityToolkit.Maui.Alerts;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.Tiling;
using Mapsui.UI.Maui;
using Mapsui.Widgets;
using Mapsui.Widgets.InfoWidgets;
using Microsoft.Maui.Controls.Shapes;
using QA.Mobile.ViewModels;
using System.Windows.Input;
using Pin = Mapsui.UI.Maui.Pin;

namespace QA.Mobile.Views;

public partial class HouseholdsOnMapPage : ContentPage
{
    private HouseholdsOnMapViewModel model;
    private Location? UserLocation;
    public MapView mapView;    
    public HouseholdsOnMapPage()
	{
        InitializeComponent();

        // Create map
        mapView = new MapView {
            MyLocationEnabled = true,
            MyLocationFollow = true,
            IsMyLocationButtonVisible = true
        };

        mapView.Map.Layers.Add(OpenStreetMap.CreateTileLayer());
        mapView.PinClicked += onPinClicked;
        mapView.MyLocationLayer.Clicked += (sender, args) =>
        {
            _ = CenterMapOnUser();
        };
        mapView.Map.Performance.IsActive = ActiveMode.No;
        LoggingWidget.ShowLoggingInMap = ActiveMode.No;
        BindingContext = model = new HouseholdsOnMapViewModel();
        _ = InitializeEverythingAsync();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    private async Task InitializeEverythingAsync ()
    {
        await CenterMapOnUser();
        var snackbar = Snackbar.Make("Loading households onto the map. This might take a few minutes...", null, "", TimeSpan.FromSeconds(3), null);
        await snackbar.Show();
        await model.InitializeAsync();
        _ = Task.Run(AddHouseholdsToMap);
    }

    private async Task CenterMapOnUser()
    {
        try
        {
            var permissionStatus = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (permissionStatus != PermissionStatus.Granted)
            {
                await DisplayAlert(
                    "Permision required",
                    "Location permission is required to show your location on the map.",
                    "OK");
                return;
            }
            void centerMap ()
            {
                if (UserLocation != null)
                {
                    mapView.MyLocationLayer.UpdateMyLocation(new Position(UserLocation.Latitude, UserLocation.Longitude), true);
                    mapView.Map.Navigator.CenterOnAndZoomTo(
                        new Mapsui.MPoint(SphericalMercator.FromLonLat(UserLocation.Longitude, UserLocation.Latitude)),
                    100); // resolution (lower value is higher zoom)
                }
            }
            UserLocation = await Geolocation.Default.GetLastKnownLocationAsync();
            centerMap();
            _ = Task.Run(async () => // intentionally not awaiting
            {
                UserLocation = await Geolocation.Default.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium
                });
            });            
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Error", "Geolocation is not supported on this device.", "OK");
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlert("Error", "Location services are not enabled on this device.", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Error", "Location permission was denied.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error reading location: {ex.Message}", "OK");
        }
    }

    private async Task AddHouseholdsToMap ()
    {
        try
        {
            var features = new List<Mapsui.IFeature>();
            foreach (var hh in model.mapHouseholds)
            {
                if (hh.GpsLatitude != null && hh.GpsLongitude != null)
                {
                    var pin = new Pin()
                    {
                        Label = hh.FullName,
                        Type = PinType.Pin,
                        Address = hh.Address,
                        Position = new Position((double)hh.GpsLatitude, (double)hh.GpsLongitude),
                        IsVisible = true,
                        Scale = 0.8F,
                        Tag = hh
                    };
                    pin.Callout.Type = CalloutType.Detail;
                    pin.Callout.Subtitle = $"📞 +{hh.PhoneNumber} 📍 {hh.Address}";
                    mapView.Pins.Add(pin);
                }
            }
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {   
                grid.Children.Insert(0, mapView); // For performance, add mapView to Content after pins are added
                var completionSnackbar = Snackbar.Make(
                    $"Loaded {model.householdCount} households successfully!",
                    null, "OK", TimeSpan.FromSeconds(3), null);
                await completionSnackbar.Show();
            });            
        }
        catch (Exception e)
        {
            await DisplayAlert("Error", $"Error loading households on map: {e}", "OK");
        }
    }

    private void onPinClicked  (object? sender, Mapsui.UI.Maui.PinClickedEventArgs e)
    {
        e.Pin?.ShowCallout();
        model!.SelectedPin = e.Pin!;
        var inactivePins = mapView.Pins.Where(p => p != e.Pin);
        foreach (var pin in inactivePins)
        {
            pin.HideCallout();
        }
        e.Handled = true;
    }
}