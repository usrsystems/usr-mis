using System.Globalization;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;
using USR.Mobile.Views;
namespace USR.Mobile
{
    public partial class App : Application
    {

        private readonly bool _isSupported;

        public App()
        {
            InitializeComponent();
            current = this;

            _isSupported = IsSupportedDevice();

            string lang = Preferences.Get("AppLanguage", "en");
            var culture = lang.Equals("so", StringComparison.InvariantCultureIgnoreCase)
                ? new CultureInfo("so-SO")
                : new CultureInfo("en-US");

            LocalizationResourceManager.Instance.Culture = culture;

            Database = new DataStore();
        }


        public static App current;

        public static Enumerator Enumerator { get; private set; }
        public static DataStore Database { get; private set; }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            string model = DeviceInfo.Current.Model;
            string manufacturer = DeviceInfo.Current.Manufacturer;
            //if (!_isSupported)
            //{
            //    return new Window(new ContentPage
            //    {
            //        Content = new Label
            //        {
            //            Text = $"This app can only be used on HF Security FP08 devices with Fingerprint and Facial Recognition.The device you are using is from {manufacturer} manufacturer and the model is {model}. ",
            //            HorizontalOptions = LayoutOptions.Center,
            //            VerticalOptions = LayoutOptions.Center
            //        }
            //    });
            //}
            return new Window(new AppShell());
        }

        public static bool IsSupportedDevice()
        {
            string manufacturer = DeviceInfo.Current.Manufacturer;
            string model = DeviceInfo.Current.Model;
            string name = DeviceInfo.Current.Name;
            string version = DeviceInfo.Current.VersionString;

            // Check specifically for HFSec FP08
            return manufacturer.Contains("Proline", StringComparison.OrdinalIgnoreCase) && model.Contains("FP08", StringComparison.OrdinalIgnoreCase);
        }
    }
}