using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views.Supervisor
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(Device), nameof(Device))]
    public partial class SupervisorDeviceInformationPage : ContentPage
    {
        public OfflineDataExchangeViewModel vm;
        BluetoothService bluetoothService;
        //USRAppForegroundWorkerService _receiver = new();
        ProgressBar progressBar;
        Label progressLabel;
        public SupervisorDeviceInformationPage()
        {
            InitializeComponent();
            this.BindingContext = vm = new OfflineDataExchangeViewModel(null, ApiService.Instance);
            // UI Setup
            progressBar = new ProgressBar
            {
                Progress = 0,
                ProgressColor = Colors.Orange,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HeightRequest = 50,
                IsVisible = false // hidden initially
            };

            progressLabel = new Label
            {
                Text = "Progress: 0%",
                FontSize = 20,
                TextColor = Colors.Gray,
                HorizontalOptions = LayoutOptions.Center,
                IsVisible = false // hidden initially
            };

            MainLayout.Children.Add(progressBar);
            MainLayout.Children.Add(progressLabel);

            // Subscribe to singleton instance
            BluetoothService.Instance.ProgressChanged += OnProgressChanged;

        }

        private void OnProgressChanged(double progress)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Show only when progress starts (> 0 and < 1)
                bool isActive = progress > 0 && progress < 1;

                progressBar.IsVisible = isActive;
                progressLabel.IsVisible = isActive;

                progressBar.Progress = progress;
                progressLabel.Text = $"Progress: {(int)(progress * 100)}%";
            });
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
        }
        private string device { get; set; }
        public string Device
        {
            get => device;
            set
            {
                device = value;
                BindingContext = new OfflineDataExchangeViewModel(Uri.UnescapeDataString(value), ApiService.Instance);
            }
        }
       
    }
}