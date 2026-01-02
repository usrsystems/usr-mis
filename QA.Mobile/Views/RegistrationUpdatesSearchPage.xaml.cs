using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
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