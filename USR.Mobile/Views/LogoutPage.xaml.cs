using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LogoutPage : ContentPage
    {
         
        public LogoutPage()
        {
            InitializeComponent();
            this.BindingContext = new LogoutPageViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is LogoutPageViewModel vm)
            {
                vm.OnAppearing();
            }
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

    }
}