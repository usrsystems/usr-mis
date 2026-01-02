using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views
{
	public partial class ResetPasswordPage : ContentPage
	{
        private ResetPasswordViewModel vm;
        public ResetPasswordPage()
        {
            InitializeComponent();
           BindingContext = vm = new ResetPasswordViewModel(ApiService.Instance);
        }
    }
}