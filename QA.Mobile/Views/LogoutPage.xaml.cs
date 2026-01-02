using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Database;
using QA.Mobile.Interface;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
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