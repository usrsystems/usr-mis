
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    [QueryProperty(nameof(ApprovalType), nameof(ApprovalType))]
    public partial class SupervisorRegistrationsApprovalsPage : ContentPage
    {
        private RegistrationApprovalsViewModel vm;
        public SupervisorRegistrationsApprovalsPage()
        {
            InitializeComponent();
        }
        private string registrationId { get; set; }

        public string RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;
                NavigateViewModel();
            }
        }

        private async void NavigateViewModel()
        {
            try
            {
                BindingContext = new RegistrationApprovalsViewModel(int.Parse(RegistrationId), null);
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please Try Again!!",
                    message: e.Message,
                    "OK"
                );
            }
        }

        private bool approvaltype { get; set; }

        public bool ApprovalType
        {
            get => approvaltype;
            set
            {
                approvaltype = value;
                NavigateViewModel();
            }
        }
    }
}