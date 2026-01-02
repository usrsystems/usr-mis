using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{

    [QueryProperty(nameof(EnumeratoId), nameof(EnumeratoId))]
    public partial class SupervisorRegisteredHouseholdsPage : ContentPage
    {
        private RegisteredHouseholdViewModel vm;
        public SupervisorRegisteredHouseholdsPage()
        {
            InitializeComponent();
            BindingContext = vm = new RegisteredHouseholdViewModel();
        }
        private string enumeratoId { get; set; }
        public string EnumeratoId
        {
            get => enumeratoId;
            set
            {
                enumeratoId = value;

                this.BindingContext = vm = new RegisteredHouseholdViewModel();

            }
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is RegisteredHouseholdViewModel bindingContext)
            {
                bindingContext.OnAppearing();
                BindingContext = vm;
                await vm.InitializePendingReviewsAsync(int.Parse(Uri.UnescapeDataString(EnumeratoId)));
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            vm.OngoingHouseholdRegistrations.Clear();
        }

    }
}
