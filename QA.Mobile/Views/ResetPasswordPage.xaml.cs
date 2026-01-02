using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QA.Mobile.Services;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views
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