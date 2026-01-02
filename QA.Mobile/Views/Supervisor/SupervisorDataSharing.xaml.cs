
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Platforms.Android;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views.Supervisor
{
    public partial class SupervisorDataSharing : ContentPage
    {

        private OfflineDataExchangeViewModel vm;

        public SupervisorDataSharing()
        {
            InitializeComponent();
            BindingContext = vm = new OfflineDataExchangeViewModel(null, ApiService.Instance);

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