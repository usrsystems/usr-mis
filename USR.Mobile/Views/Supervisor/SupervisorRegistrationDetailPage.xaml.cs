using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views.Supervisor
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    [QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
    public partial class SupervisorRegistrationDetailPage : ContentPage
    {
        private SupervisorRegistrationDetailPageViewModel vm;

        private readonly HashSet<string> _savedQuestions = new();
        public SupervisorRegistrationDetailPage()
        {
            InitializeComponent();
            this.BindingContext = vm;
        }
        private string registrationId { get; set; }
        public string RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;

                this.BindingContext = vm = new SupervisorRegistrationDetailPageViewModel();

            }
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is SupervisorRegistrationDetailPageViewModel bindingContext)
            {
                bindingContext.OnAppearing();

                BindingContext = vm;

                await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)));
            }
        }


        protected override void OnDisappearing()
        {
            base.OnDisappearing();

        }
        private async void OnQuestionTapped(object sender, TappedEventArgs e)
        {
            if (sender is not Border border || e.Parameter is not string param)
                return;

            string question = param;

            if (_savedQuestions.Contains(question))
                return;

            _savedQuestions.Add(question);

            //Highlight the selected border
            border.Stroke = Colors.Red;
            border.BackgroundColor = Color.FromArgb("#FFF0F0");

            await App.Database.CreateAsync(new HouseholdRejectedQuestion
            {
                QuestionText = question,
                CreatedOn = DateTime.Now
            });
        }
    }
}