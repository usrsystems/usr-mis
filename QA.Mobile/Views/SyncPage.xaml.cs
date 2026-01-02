using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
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