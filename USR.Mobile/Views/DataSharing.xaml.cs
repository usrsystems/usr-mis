
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Platforms.Android;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    public partial class DataSharing : ContentPage
    {
        private OfflineDataExchangeViewModel vm;

        public DataSharing()
        {
            InitializeComponent();
            BindingContext = vm = new OfflineDataExchangeViewModel(null);

        }
       
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is OfflineDataExchangeViewModel bindingContext)
            {

                //vm.PopulateAllPairedDevices();
            }
        }

    }
}