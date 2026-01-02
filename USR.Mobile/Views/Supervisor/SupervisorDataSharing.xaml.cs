
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Platforms.Android;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    public partial class SupervisorDataSharing : ContentPage
    {

        private OfflineDataExchangeViewModel vm;

        public SupervisorDataSharing()
        {
            InitializeComponent();
            BindingContext = vm = new OfflineDataExchangeViewModel(null);

        }

        protected override async void OnAppearing()
        {

            base.OnAppearing();

            //if (BindingContext is OfflineDataExchangeViewModel bindingContext)
            //{
            //    vm.PopulateAllPairedDevices();
            //}
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }
    }
}