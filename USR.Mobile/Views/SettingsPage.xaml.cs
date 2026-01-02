using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        private SettingsViewModel vm;
        public SettingsPage()
        {
            InitializeComponent();
            BindingContext = vm = new SettingsViewModel(ApiService.Instance);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
        }
    }
}