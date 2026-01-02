using Acr.UserDialogs;
using AutoMapper.Internal;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System.Collections.ObjectModel;
using System.Linq;
using QA.Mobile.Controls;
using QA.Mobile.Database;
using QA.Mobile.Interface;
using QA.Mobile.Services;

namespace QA.Mobile.ViewModels
{
    public partial class HomeViewModel : LocalBaseViewModel
    {
     private ObservableCollection<ChartDataViewModel> _pieSeriesData = new();
        public ObservableRangeCollection<EnumeratorHouseholdsStatistic> EnumeratorStatistics  { get; set; }= new();
        public ObservableRangeCollection<SupervisorHouseholdsStatistic> SupervisorStatistics { get; set; } = new();
        private readonly IApi _api;

        private readonly MobileAppVersionService _mobileCoreServices;
        public HomeViewModel(IApi api)
        {
            _api = api;
            _mobileCoreServices = new MobileAppVersionService();
        }

        public async Task InitializeAsync()
        {
            IsBusy = true; // show loader

            // Get Enumerator
            Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName);

            if (Enumerator != null)
            {
                var devices = await App.Database.GetTableRowsAsync<EnumeratorDevice>("EnumeratorDevice", "EnumeratorId", Enumerator.Id.ToString());
                AssignedDevices = devices.Count;
            }

            // Get system codes
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "R");
            var awaitingReview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var ongoing = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
            var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");

            // Counts
            HouseholdRegistered = (await App.Database.GetTableRowsAsync<Registration>("Registration")).Count;

            if (rejected != null)
            {
                RejectedHouseholds = (await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", rejected.Id.ToString())).Count;
            }

            if (awaitingReview != null)
            {
                var awaitingList = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingReview.Id.ToString());
                HouseholdPendingReviews = awaitingList.Count;
                HouseholdsRegistrationUpdates = awaitingList.Count(c => c.TypeId == 3);
                HouseholdsVerificationVisits = awaitingList.Count(c => c.TypeId == 2);
                HouseholdCompleteRegistration = awaitingList.Count(c => c.SurveyConsentedId != 0 && c.TypeId == 1);
                HouseholdInProgress = (await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", ongoing.Id.ToString())).Count(c => c.SurveyConsentedId == 0 && c.TypeId == 1);
            }

            if (approved != null)
            {
                ApprovedHouseholds = (await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", approved.Id.ToString())).Count;
            }

            HouseholdRegistered = (await App.Database.GetTableRowsAsync<Registration>("Registration")).Count;
            TotalDeviceDeclinedRegistrations = (await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration")).Count;
            // Pie chart data
            BuildPieChartData();

            // Statistics
            var enumeratorStats = await App.Database.GetTableRowsAsync<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic");
            EnumeratorStatistics.ReplaceRange(enumeratorStats);

            var supervisorStats = await App.Database.GetTableRowsAsync<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic");
            SupervisorStatistics.ReplaceRange(supervisorStats);

            // Build role-based defaults (refactored SetDefaults)
            await LoadRoleBasedStatisticsAsync();

            IsBusy = false;
        }
        private void BuildPieChartData()
        {
            if (Enumerator != null && Enumerator.SupervisorId != null)
            {
                PieSeriesData = new ObservableCollection<ChartDataViewModel>
            {
                new ChartDataViewModel("Inprogress", HouseholdInProgress),
                new ChartDataViewModel("Completed", HouseholdCompleteRegistration),
                new ChartDataViewModel("Rejected", RejectedHouseholds),
                new ChartDataViewModel("Totals", HouseholdRegistered),
            };
            }
            else
            {
                PieSeriesData = new ObservableCollection<ChartDataViewModel>
            {
                new ChartDataViewModel("InReview", HouseholdPendingReviews),
                new ChartDataViewModel("Approved", ApprovedHouseholds),
                new ChartDataViewModel("Rejected", RejectedHouseholds),
                new ChartDataViewModel("Totals", HouseholdRegistered),
            };
            }
        }

        private async Task LoadRoleBasedStatisticsAsync()
        {
            var enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName);

            if (enumerator != null && enumerator.RoleName == "Enumerator")
            {
                // Enumerator-specific stats
                var totalEnumeratorHousehold = await App.Database.GetTableRowsAsync<EnumeratorHouseholdsStatistic>( "EnumeratorHouseholdsStatistic", "EnumeratorId", enumerator.Id.ToString());

                var enumeratorRegistrations = totalEnumeratorHousehold.Where(x => !x.DeclinedRegistration).ToList();
                TotalDeclinedRegistrations = totalEnumeratorHousehold.Count(x => x.DeclinedRegistration);

                if (enumeratorRegistrations.Any())
                {
                    TotalHouseholds = enumeratorRegistrations.Count;
                    TotalPopulation = enumeratorRegistrations.Sum(x => x.HouseholdSize);
                    AverageHouseholdSize = TotalHouseholds > 0 ? (double)TotalPopulation / TotalHouseholds : 0;

                    var grouped = enumeratorRegistrations
                        .GroupBy(r => r.EnumeratorId)
                        .FirstOrDefault();

                    if (grouped != null)
                    {
                        string enumeratorName = (await App.Database.GetTableRowsAsync<Enumerator>("Enumerator"))
                            .FirstOrDefault(e => e.Id == grouped.Key)?.FullName ?? $"Enumerator {grouped.Key}";

                        EnumeratorStatsViews = new EnumeratorStatsView
                        {
                            EnumeratorId = grouped.Key,
                            EnumeratorName = enumeratorName,
                            TotalHouseholds = grouped.Count(),
                            AvgHouseholdSize = grouped.Sum(r => r.HouseholdSize) / (double)grouped.Count()
                        };
                    }
                }
            }
            else 
            {
                // Supervisor-specific stats
                var totalHouseholdsInEA = await App.Database.GetTableRowsAsync<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "SupervisorId", enumerator.EnumeratorId.ToString());

                var supervisorsRegistrations = totalHouseholdsInEA.Where(x => !x.DeclinedRegistration).ToList();
                TotalDeclinedRegistrations = totalHouseholdsInEA.Count(x => x.DeclinedRegistration);

                if (supervisorsRegistrations.Any())
                {
                    TotalHouseholds = supervisorsRegistrations.Count;
                    TotalPopulation = supervisorsRegistrations.Sum(x => x.HouseholdSize);
                    AverageHouseholdSize = TotalHouseholds > 0 ? (double)TotalPopulation / TotalHouseholds : 0;

                    var groups = supervisorsRegistrations.GroupBy(r => r.EnumeratorId);
                    var allenumerators = await App.Database.GetTableRowsAsync<Enumerator>("Enumerator");
                    var enumerators = allenumerators.Where(e => e.RoleName == "Enumerator").ToList();

                    SupervisorStatsViews = groups
                        .Select(g =>
                        {
                            int enumeratorId = g.Key;
                            string enumeratorName = enumerators .FirstOrDefault(e => e.Id == enumeratorId)?.FullName  ?? $"Enumerator {enumeratorId}";

                            return new SupervisorStatsView
                            {
                                EnumeratorId = enumeratorId,
                                EnumeratorName = enumeratorName,
                                TotalHouseholds = g.Count(),
                                AvgHouseholdSize = g.Sum(r => r.HouseholdSize) / (double)g.Count()
                            };
                        })
                        .ToList();
                }
            }
        }
        public ObservableCollection<ChartDataViewModel> PieSeriesData
        {
            get => _pieSeriesData;
            set
            {
                if (_pieSeriesData != value)
                {
                    _pieSeriesData = value;
                    OnPropertyChanged(nameof(PieSeriesData));
                }
            }
        }
        public Enumerator Enumerator { get; set; }

        public List<SupervisorStatsView> SupervisorStatsViews { get; set; }

        public EnumeratorStatsView EnumeratorStatsViews { get; set; }

        private int totalPopulation;
        public int TotalPopulation
        {
            get => totalPopulation;
            set => SetProperty(ref totalPopulation, value);
        }


        private double householdsDistance;
        public double HouseholdsDistance
        {
            get => householdsDistance;
            set => SetProperty(ref householdsDistance, value);
        }


        private double timeSpentOnFieldMinutes;
        public double TimeSpentOnFieldMinutes
        {
            get => timeSpentOnFieldMinutes;
            set => SetProperty(ref timeSpentOnFieldMinutes, value);
        }

        private double avgTimePerHouseholdMinutes;
        public double AvgTimePerHouseholdMinutes
        {
            get => avgTimePerHouseholdMinutes;
            set => SetProperty(ref avgTimePerHouseholdMinutes, value);
        }
        private int totalHouseholds;
        public int TotalHouseholds
        {
            get => totalHouseholds;
            set => SetProperty(ref totalHouseholds, value);
        }

        private double averageHouseholdSize;
        public double AverageHouseholdSize
        {
            get => averageHouseholdSize;
            set => SetProperty(ref averageHouseholdSize, value);
        }

        private int _assignedDistricts;
        public int AssignedDistricts
        {
            get
            {
                return _assignedDistricts;
            }
            set
            {
                SetProperty(ref this._assignedDistricts, value, nameof(AssignedDistricts));
            }
        }
        private int _householdsmembers;

        public int HouseholdsMembers
        {
            get
            {
                return _householdsmembers;
            }
            set
            {
                SetProperty(ref this._householdsmembers, value, nameof(HouseholdsMembers));
            }
        }
        private int _assignedDevices;
        public int AssignedDevices
        {
            get
            {
                return _assignedDevices;
            }
            set
            {
                SetProperty(ref this._assignedDevices, value, nameof(AssignedDevices));
            }
        }

        private int _regions;

        public int AssignedRegions
        {
            get
            {
                return _regions;
            }
            set
            {
                SetProperty(ref this._regions, value, nameof(AssignedRegions));
            }
        }
        private int _approvedHouseholds;

        public int ApprovedHouseholds
        {
            get
            {
                return _approvedHouseholds;
            }
            set
            {
                SetProperty(ref this._approvedHouseholds, value, nameof(ApprovedHouseholds));
            }
        }
        private int _updatesHouseholds;

        public int HouseholdsRegistrationUpdates
        {
            get
            {
                return _updatesHouseholds;
            }
            set
            {
                SetProperty(ref this._updatesHouseholds, value, nameof(HouseholdsRegistrationUpdates));
            }
        }
        private int _verificationvisitsHouseholds;

        public int HouseholdsVerificationVisits
        {
            get
            {
                return _verificationvisitsHouseholds;
            }
            set
            {
                SetProperty(ref this._verificationvisitsHouseholds, value, nameof(HouseholdsVerificationVisits));
            }
        }
        private int _householdinprogress;

    public int HouseholdInProgress
    {
        get
        {
            return _householdinprogress;
        }
        set
        {
            SetProperty(ref this._householdinprogress, value, nameof(HouseholdInProgress));
        }
    }
    private int _rejectedHouseholds;

        public int RejectedHouseholds
        {
            get
            {
                return _rejectedHouseholds;
            }
            set
            {
                SetProperty(ref this._rejectedHouseholds, value, nameof(RejectedHouseholds));
            }
        }
        private int _householdspendingReviews;

        public int HouseholdPendingReviews
        {
            get
            {
                return _householdspendingReviews;
            }
            set
            {
                SetProperty(ref this._householdspendingReviews, value, nameof(HouseholdPendingReviews));
            }
        }
        private int _householdscompleteRegistration;

        public int HouseholdCompleteRegistration
        {
            get
            {
                return _householdscompleteRegistration;
            }
            set
            {
                SetProperty(ref this._householdscompleteRegistration, value, nameof(HouseholdCompleteRegistration));
            }
        }
        private int _householdsRegistered;

        public int HouseholdRegistered
        {
            get
            {
                return _householdsRegistered;
            }
            set
            {
                SetProperty(ref this._householdsRegistered, value, nameof(HouseholdRegistered));
            }
        }

        private int _totaldeclinedRegistrations;

        public int TotalDeclinedRegistrations
        {
            get
            {
                return _totaldeclinedRegistrations;
            }
            set
            {
                SetProperty(ref this._totaldeclinedRegistrations, value, nameof(TotalDeclinedRegistrations));
            }
        }

        private int _totalDevicedeclinedRegistrations;

        public int TotalDeviceDeclinedRegistrations
        {
            get
            {
                return _totalDevicedeclinedRegistrations;
            }
            set
            {
                SetProperty(ref this._totalDevicedeclinedRegistrations, value, nameof(TotalDeviceDeclinedRegistrations));
            }
        }


        private int _towns;

        public int Towns
        {
            get
            {
                return _towns;
            }
            set
            {
                SetProperty(ref this._towns, value, nameof(Towns));
            }
        }
        private int _states;

        public int States
        {
            get
            {
                return _states;
            }
            set
            {
                SetProperty(ref this._states, value, nameof(States));
            }
        }
        private int _counties;

        public int Counties
        {
            get
            {
                return _counties;
            }
            set
            {
                SetProperty(ref this._counties, value, nameof(Counties));
            }
        }
        private int _locations;

        public int Locations
        {
            get
            {
                return _locations;
            }
            set
            {
                SetProperty(ref this._locations, value, nameof(Locations));
            }
        }

        private int _subLocations;

        public int SubLocations
        {
            get
            {
                return _subLocations;
            }
            set
            {
                SetProperty(ref this._subLocations, value, nameof(SubLocations));
            }
        }

        private int _programmes;

        public int Programmes
        {
            get
            {
                return _programmes;
            }
            set
            {
                SetProperty(ref this._programmes, value, nameof(Programmes));
            }
        }

        private int _listings;

        public int Listings
        {
            get
            {
                return _listings;
            }
            set
            {
                SetProperty(ref this._listings, value, nameof(Listings));
            }
        }


        public AppViewModel Profile { get; set; }

        private int _registrationCentres;

        public int RegistrationCentres
        {
            get
            {
                return _registrationCentres;
            }
            set
            {
                SetProperty(ref this._registrationCentres, value, nameof(RegistrationCentres));
            }
        }

        private int _registrations;

        public int Registrations
        {
            get
            {
                return _registrations;
            }
            set
            {
                SetProperty(ref this._registrations, value, nameof(Registrations));
            }
        }

        private int _recertifications;

        public int Recertifications
        {
            get
            {
                return _recertifications;
            }
            set
            {
                SetProperty(ref this._recertifications, value, nameof(Recertifications));
            }
        }



        [RelayCommand]
        private async Task SyncDownloadNewAppVersion()
        {
            AppVersionResponse apiresponse = new();

            if (IsBusy)
                return;

            UserDialogs.Instance.ShowLoading("Please Wait...Downloading and updating the mobile app version.........", MaskType.Gradient);
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: "Sync Failed",
                     message: "Uh Oh, It looks like you have gone offline. Please check your internet connection to get the latest data and enable syncing data.",
                      "OK");
                    UserDialogs.Instance.HideLoading();
                    return;
                }

                IsBusy = true;
                var currentAppVersion = AppInfo.VersionString;
                var serverAppVersion = await _api.GetAppVersion();

                if (Version.TryParse(serverAppVersion, out var serverVer) && Version.TryParse(currentAppVersion, out var currentVer))
                {
                    if (serverVer > currentVer)
                    {
                        apiresponse = await _mobileCoreServices.DownloadAndInstallApk(serverAppVersion);
                        if (apiresponse.Status == true)
                        {

                            await Toast.Make("Mobile App Downloaded and Updated... ...").Show();
                            UserDialogs.Instance.HideLoading();
                            IsBusy = false;
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(
                             title: "Unable to Update App Version",
                            message: $"The app update failed. Please try again later. {apiresponse.ErrorDescription.ToString()}",
                            "OK");
                            UserDialogs.Instance.HideLoading();
                            IsBusy = false;
                        }
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(
                        title: "Updated App Version", message: $"You are on the latest App Version. {serverAppVersion}", "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                    }
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert(
                     title: "Unable to Update App Version",
                    message: $"The app update failed. Please try again later. Unable to determine the app version.",
                    "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;

                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                  title: "Unable to Update App Version",
                message: $"The app update failed. Please try again later. {ex.Message.ToString()}",
                 "OK");
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
            }
        }
    }
}