using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{

    public partial class SyncPage : ContentPage
    {
        private SyncViewModel vm;

        public SyncPage()
        {
            InitializeComponent();

            BindingContext = vm = new SyncViewModel(ApiService.Instance);
        }
    }
}