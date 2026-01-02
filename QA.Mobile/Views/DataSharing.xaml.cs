
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
{
    public partial class DataSharing : ContentPage
    {
        private OfflineDataExchangeViewModel vm;

        public DataSharing()
        {
            InitializeComponent();
            BindingContext = vm = new OfflineDataExchangeViewModel(null, ApiService.Instance);

        }
       
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is OfflineDataExchangeViewModel bindingContext)
            {
            }
        }

    }
}