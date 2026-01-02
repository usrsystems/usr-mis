
using Android.Net.Wifi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(Device), nameof(Device))]
    public partial class DeviceInformationPage : ContentPage
    {
        public OfflineDataExchangeViewModel vm;
        ProgressBar progressBar;
        Label progressLabel;
        public DeviceInformationPage()
        {
            InitializeComponent();
            this.BindingContext = vm = new OfflineDataExchangeViewModel(null,ApiService.Instance);

            // UI Setup
            progressBar = new ProgressBar
            {
                Progress = 0,
                ProgressColor = Colors.Orange,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HeightRequest = 80,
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
        private string device { get; set; }
        public string Device
        {
            get => device;
            set
            {
                device = value;
                BindingContext = vm = new OfflineDataExchangeViewModel(Uri.UnescapeDataString(value), ApiService.Instance);
            }
        }
    }
}