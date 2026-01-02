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
    public partial class RegistrationUpdatesSearchPage : ContentPage
    {
        private SyncViewModel vm;

        public RegistrationUpdatesSearchPage()
        {
            InitializeComponent();
            BindingContext = vm = new SyncViewModel(ApiService.Instance);
        }
    }
}