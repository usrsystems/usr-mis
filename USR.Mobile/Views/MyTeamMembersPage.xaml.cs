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
    public partial class MyTeamMembersPage : ContentPage
    {
        public MyTeamMembersViewModel vm;
        public MyTeamMembersPage()
        {
            InitializeComponent();
            BindingContext = vm = new MyTeamMembersViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is MyTeamMembersViewModel bindingContext)
            {
                bindingContext.OnAppearing();
                BindingContext = vm;
                await vm.InitializeAsync();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }
    }
}