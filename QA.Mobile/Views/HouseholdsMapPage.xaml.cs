
using BruTile;
using Mapsui;
using Mapsui.Layers;
using Mapsui.Nts;
using Mapsui.Projections;
using Mapsui.Styles;
using NetTopologySuite.Geometries;
using QA.Mobile.Database;
using System.Globalization;

namespace QA.Mobile.Views;
public partial class HouseholdsMapPage : ContentPage
{

    public HouseholdsMapPage()
    {
        Title = "Households Map";
        LoadMap();
    }
    private void LoadMap()
    {
        // Create map
        var map = new Mapsui.Map();

        // Add OpenStreetMap
        map.Layers.Add(Mapsui.Tiling.OpenStreetMap.CreateTileLayer());

        // Generate households
        var households = GenerateHouseholds(100);

        // Add marker layer
        map.Layers.Add(CreateMarkerLayer(households));

        // Add route layer
        var routeLayer = CreateRouteLayer(households);
        map.Layers.Add(routeLayer);

        // **Assign map to MapView**
       // _mapView.Map = map;

    }

    private MemoryLayer CreateMarkerLayer(List<Registration> households)
    {
        var features = new List<IFeature>();

        foreach (var h in households)
        {
            if (double.TryParse(h.GpsLatitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) &&
                double.TryParse(h.GpsLongitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lon))
            {
                var merc = SphericalMercator.FromLonLat(lon, lat);
                var feature = new GeometryFeature
                {
                    Geometry = new NetTopologySuite.Geometries.Point(merc.x, merc.y)
                };
                feature.Styles.Add(new SymbolStyle
                {
                    SymbolType = SymbolType.Ellipse,
                    SymbolScale = 0.8,
                    Fill = new Mapsui.Styles.Brush(Mapsui.Styles.Color.FromString("#0078D7")),
                    Outline = new Pen(Mapsui.Styles.Color.White, 2)
                });
                features.Add(feature);
            }
        }

        return new MemoryLayer
        {
            Name = "Households",
            Features = features 
        };
    }
    private MemoryLayer CreateRouteLayer(List<Registration> households)
    {
        var ordered = OrderByProximity(households);

        var coords = ordered
            .Select(h =>
            {
                if (double.TryParse(h.GpsLatitude, NumberStyles.Any, CultureInfo.InvariantCulture, out double lat) &&
                    double.TryParse(h.GpsLongitude, NumberStyles.Any, CultureInfo.InvariantCulture, out double lon))
                {
                    var merc = SphericalMercator.FromLonLat(lon, lat);
                    return new Coordinate(merc.x, merc.y);
                }
                return null;
            })
            .Where(c => c != null)
            .ToArray();

        if (coords.Length < 2)
            return new MemoryLayer { Name = "Route" }; // not enough points to draw a line

        var feature = new GeometryFeature
        {
            Geometry = new LineString(coords)
        };

        feature.Styles.Add(new VectorStyle
        {
            Line = new Pen(Mapsui.Styles.Color.Red, 3)
        });

        return new MemoryLayer
        {
            Name = "Route",
            Features = new List<IFeature> { feature } // ✅ Mapsui 9 replacement for DataSource
        };
    }


    private List<Registration> GenerateHouseholds(int count)
    {
        var rand = new Random();
        double baseLat = 0.33, baseLon = 36.07; // Sample center (Kenya)

        return Enumerable.Range(1, count)
            .Select(i => new Registration
            {
                FirstName = $"HH-{i}",
                GpsLatitude = (baseLat + rand.NextDouble() * 0.02).ToString(CultureInfo.InvariantCulture),
                GpsLongitude = (baseLon + rand.NextDouble() * 0.02).ToString(CultureInfo.InvariantCulture)
            })
            .ToList();
    }

    private List<Registration> OrderByProximity(List<Registration> households)
    {
        var result = new List<Registration>();
        var remaining = new List<Registration>(households);
        var current = remaining.First();
        result.Add(current);
        remaining.Remove(current);

        while (remaining.Count > 0)
        {
            var next = remaining
                .OrderBy(h => Haversine(current.GpsLatitude, current.GpsLongitude, h.GpsLatitude, h.GpsLongitude))
                .First();

            result.Add(next);
            remaining.Remove(next);
            current = next;
        }

        return result;
    }

    private double Haversine(string lat1, string lon1, string lat2, string lon2)
    {
        if (!double.TryParse(lat1, out double latitude1) ||
            !double.TryParse(lon1, out double longitude1) ||
            !double.TryParse(lat2, out double latitude2) ||
            !double.TryParse(lon2, out double longitude2))
        {
            return 0;
        }

        const double R = 6371; // km
        double dLat = ToRadians(latitude2 - latitude1);
        double dLon = ToRadians(longitude2 - longitude1);

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(ToRadians(latitude1)) * Math.Cos(ToRadians(latitude2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private double ToRadians(double deg) => deg * Math.PI / 180;
}
