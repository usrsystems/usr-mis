using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
{
    public partial class MyProfile : ContentPage
    {

        private MyProfileViewModel vm;

        public MyProfile()
        {
            InitializeComponent();
            BindingContext = vm = new MyProfileViewModel(ApiService.Instance);
        }
    }
}