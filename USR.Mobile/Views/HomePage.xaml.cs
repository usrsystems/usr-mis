using System.Threading.Tasks;
using USR.Mobile.Controls;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;
using static Android.InputMethodServices.Keyboard;
using static Java.Util.Jar.Attributes;

namespace USR.Mobile.Views
{
    public partial class HomePage : ContentPage
    {

        public HomeViewModel vm;
        public HomePage()
        {
            InitializeComponent();
            //get logged in user
            if (string.IsNullOrEmpty(Settings.Current.UserName) || Settings.Current.LoggedIn == false)
            {
                Shell.Current.GoToAsync($"{nameof(LoginPage)}", true);
                return;
            }
            else
            {
                BindingContext = vm = new HomeViewModel(ApiService.Instance);

                if (vm.SupervisorStatsViews != null && vm.SupervisorStatsViews.Any())
                {
                    int total = vm.SupervisorStatsViews.Sum(e => e.TotalHouseholds);
                    double avg = vm.SupervisorStatsViews.Average(e => e.AvgHouseholdSize);
                    // Add large summary circle
                    var summary = new SupervisorSummaryView
                    {
                        TotalHouseholds = total,
                        AverageHouseholdSize = avg,
                        EnumeratorCount = vm.SupervisorStatsViews.Count
                    };

                    SupervisorStatsContainer.Children.Add(summary);
                    // Add individual stats
                    foreach (var stats in vm.SupervisorStatsViews)
                    {
                        SupervisorStatsContainer.Children.Add(stats);
                    }
                }
                ////Enumerator Analysis
                if (vm.EnumeratorStatsViews != null)
                {
                    int total = vm.EnumeratorStatsViews.TotalHouseholds;
                    double avg = vm.EnumeratorStatsViews.AvgHouseholdSize;
                    // Add large summary circls
                    var summary = new EnumeratorSummaryView
                    {
                        TotalHouseholds = total,
                        AverageHouseholdSize = avg
                    };
                    EnumeratorStatsContainer.Children.Add(summary);
                }
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (vm != null)
            {
                // Run async initialization
                await vm.InitializeAsync();


                // Refresh UI with updated stats
                BuildSupervisorStatsUI();
                BuildEnumeratorStatsUI();

                // Watch for app update flag
                vm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(vm.IsAppUpdated))
                    {
                        UpdateToolbarItemVisibility(vm.IsAppUpdated);
                    }
                };

                UpdateToolbarItemVisibility(vm.IsAppUpdated);
            }
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        private void BuildSupervisorStatsUI()
        {
            SupervisorStatsContainer.Children.Clear();

            if (vm.SupervisorStatsViews != null && vm.SupervisorStatsViews.Any())
            {
                int total = vm.SupervisorStatsViews.Sum(e => e.TotalHouseholds);
                double avg = vm.SupervisorStatsViews.Average(e => e.AvgHouseholdSize);

                var summary = new SupervisorSummaryView
                {
                    TotalHouseholds = total,
                    AverageHouseholdSize = avg,
                    EnumeratorCount = vm.SupervisorStatsViews.Count
                };
                SupervisorStatsContainer.Children.Add(summary);

                foreach (var stats in vm.SupervisorStatsViews)
                {
                    SupervisorStatsContainer.Children.Add(stats);
                    
                }
            }
        }

        private void BuildEnumeratorStatsUI()
        {
            EnumeratorStatsContainer.Children.Clear();

            if (vm.EnumeratorStatsViews != null)
            {
                int total = vm.EnumeratorStatsViews.TotalHouseholds;
                double avg = vm.EnumeratorStatsViews.AvgHouseholdSize;

                var summary = new EnumeratorSummaryView
                {
                    TotalHouseholds = total,
                    AverageHouseholdSize = avg
                };
                EnumeratorStatsContainer.Children.Add(summary);
            }
        }

        private void UpdateToolbarItemVisibility(bool isAppUpdated)
        {
            if (!isAppUpdated)
            {
                if (ToolbarItems.Contains(UpdateNotification))
                    ToolbarItems.Remove(UpdateNotification);
            }
            else
            {
                if (!ToolbarItems.Contains(UpdateNotification))
                    ToolbarItems.Add(UpdateNotification);
            }
        }
    }
}