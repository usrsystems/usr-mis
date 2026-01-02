using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    public partial class RegistrationDetailPage : ContentPage
    {
        private RegistrationDetailViewModel vm;
        public RegistrationDetailPage()
        {
            InitializeComponent();
        }
        private string registrationId { get; set; }

        public string RegistrationId
        {

                get => registrationId;
            set
            {
                registrationId = value;

                BindingContext = vm = new RegistrationDetailViewModel();
            }
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is RegistrationDetailViewModel bindingContext)
            {
                bindingContext.OnAppearing();

                BindingContext = vm;

                await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            
        }
    }
}