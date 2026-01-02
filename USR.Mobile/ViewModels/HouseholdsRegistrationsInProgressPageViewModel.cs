using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using MvvmHelpers;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
	public partial class HouseholdsRegistrationsInProgressPageViewModel:LocalBaseViewModel
	{
        private ObservableRangeCollection<Registration> _inProgressHouseholds = new ObservableRangeCollection<Registration>();
        public HouseholdsRegistrationsInProgressPageViewModel()
		{

        }
        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader
                await LoadHouseholdsInProgressDataAsync();
            }
            finally
            {
                IsBusy = false; //hide loader
            }
        }


        private Registration selectedRegistration;

        public Registration SelectedRegistration
        {

            get { return selectedRegistration; }
            set
            {
                selectedRegistration = value;
                OnPropertyChanged();
                if (selectedRegistration == null)
                    return;

                OnSelectedReg(value);

                SelectedRegistration = null;
            }
        }
        private async void OnSelectedReg(Registration item)
        {
            try
            {
                // Check Working Hours
                var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                if (HasExceededNormalWorkingHours != null && HasExceededNormalWorkingHours() && workinghours != null)
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                    return;
                }

                //check previous days data
                var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
                var allhouseholds = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
                var previousdayhouseholds = allhouseholds.ToList().Where(x => x.RegistrationEndTime.HasValue && x.RegistrationEndTime.Value < DateTime.Today).ToList();
                if (previousdayhouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied",
                   $"You have {previousdayhouseholds.Count} household(s) pending submission to the supervisor.The data was collected on the previous day. You cannot proceed with any household registration until you share data with the supervisor.",
                    "OK");
                    return;
                }

                if (item == null)
                    return;

                await Shell.Current.GoToAsync($"{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.PleaseTryAgain, message: e.Message,AppResources.OK);
            }
        }

        private string _filterOngoingParameter;
        public string FilterOngoingParameter
        {
            get { return _filterOngoingParameter; }
            set
            {
                _filterOngoingParameter = value;
                FilterOngoingRegistrationList();
                OnPropertyChanged();
            }
        }

        private async Task FilterOngoingRegistrationList()
        {
            try
            {
                var allHouseholds = await GetOngoingRegistrations();

                if (allHouseholds == null)
                {
                    AllInProgressHouseholds.Clear();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(FilterOngoingParameter))
                {
                    var parm = FilterOngoingParameter.Trim().ToLower();
                    List<Registration> loaded;

                    if (int.TryParse(FilterOngoingParameter, out _))
                    {
                        loaded = allHouseholds
                            .Where(x => (x.Haystack ?? string.Empty)
                                .ToLower()
                                .Contains(parm))
                            .ToList();
                    }
                    else
                    {
                        loaded = allHouseholds
                            .Where(i =>
                                (!string.IsNullOrWhiteSpace(i.ApplicantFullName) && i.ApplicantFullName.ToLower().Contains(parm)) ||
                                (!string.IsNullOrWhiteSpace(i.PhoneNumber) && i.PhoneNumber.ToLower().Contains(parm)) ||
                                (!string.IsNullOrWhiteSpace(i.Address) && i.Address.ToLower().Contains(parm)))
                            .ToList();
                    }

                    AllInProgressHouseholds.Clear();
                    AllInProgressHouseholds.AddRange(loaded);
                }
                else
                {
                    AllInProgressHouseholds.Clear();
                    AllInProgressHouseholds.AddRange(allHouseholds);
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public bool HasInProgressHouseholds => AllInProgressHouseholds?.Any() == true;

        [RelayCommand]
        private async Task LoadNewHouseHold()
        {
            try
            {

                IsBusy = true;
                //Check Working Hours
                var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                if (HasExceededNormalWorkingHours! != null && HasExceededNormalWorkingHours() && workinghours != null)
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"You have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                    return;
                }

                //check previous days data
                var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
                var households = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", awaitingreview.Id.ToString());
                var previousdayhouseholds = households.Where(x => x.RegistrationEndTime.HasValue && x.RegistrationEndTime.Value < DateTime.Today).ToList();
                if (previousdayhouseholds.Any())
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied",
                   $"You have {previousdayhouseholds.Count} household(s) pending submission to the supervisor.The data was collected on the previous day. You cannot proceed with any household registration until you share data with the supervisor.",
                    "OK");
                    return;
                }
                await Shell.Current.GoToAsync($"{nameof(ConsentConfirmationPage)}");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                 title: AppResources.PleaseTryAgain,
                 message: ex.Message,
                 AppResources.OK);

                IsBusy = false;
            }
        }



        [ObservableProperty]
        public bool isRefreshing;

        public ObservableRangeCollection<Registration> AllInProgressHouseholds
        {
            get { return _inProgressHouseholds; }
            set { SetProperty(ref _inProgressHouseholds, value); }
        }

        [RelayCommand]
        private async Task OngoingSearch()
        {
             ExecuteOngoingRegistrations();
        }


        private async void ExecuteOngoingRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterOngoingParameter))
            {
                var households = await GetOngoingRegistrations();
                var loaded = households.Where(x => x.Haystack.ToLower().Contains(FilterOngoingParameter.ToLower()));
                AllInProgressHouseholds.ReplaceRange(loaded);
            }
            else
            {
                var households = await GetOngoingRegistrations();
                AllInProgressHouseholds.ReplaceRange(households);
            }

            IsBusy = false;
        }

      

        [RelayCommand]
        public async void OnRefreshing()
        {
            IsRefreshing = true;

            try
            {
                await LoadHouseholdsInProgressDataAsync();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        public async Task LoadHouseholdsInProgressDataAsync()
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            AllInProgressHouseholds = new ObservableRangeCollection<Registration>();
            var ongoingregistrations = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
            var items =  await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", ongoingregistrations.Id.ToString());
             items = items.Where(x => x.TypeId == 1).ToList();
            foreach (var item in items)
            {
                 var hhitem = item;
                var householdMembers = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = householdMembers.FirstOrDefault(c => c.RelationshipId == relationship.Id);
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                var communities = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                hhitem.Community = communities.FirstOrDefault();
                if (hhitem.SurveyConsentedId == 0 )
                {
                    AllInProgressHouseholds.Add(hhitem);
                }
            }
        }

        public async Task<ObservableCollection<Registration>> GetOngoingRegistrations()
        {
            var relationship = await  App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var hh = new ObservableCollection<Registration>();
            var ongoingregistrations = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "Pending");
            var items = await App.Database.GetTableRowsAsync<Registration>("Registration", "StatusId", ongoingregistrations.Id.ToString());
            items = items.Where(x => x.TypeId == 1).ToList();
            foreach (var item in items)
            {
                var communties = await App.Database.GetTableRowsAsync<Community>("Community", "Id", item.CommunityId.ToString());
                item.Community = communties.FirstOrDefault();
                var hhitem = item;
                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    item.HouseholdHead = householdhead;
                }
                if (hhitem.SurveyConsentedId == 0)
                {
                    hh.Add(hhitem);
                }
            }
            return hh;
        }


        [RelayCommand]
        public async void DeleteHousehold(Registration registration)
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var reg = registration;
                var IsRegistration = 1;
                var IsVerificationVisits = 2;
                var IsRegistrationUpdates = 3;
                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.HouseholdMembersDelete, AppResources.Delete, AppResources.Cancel);

                if (confirm)
                {
                    var household = App.Database.GetTableRow<Registration>("Registration", "Id", reg.Id.ToString());
                    App.Database.Delete(household);

                    var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", reg.Id.ToString());
                    var membersCount = members.Count();
                    if (membersCount > 0)
                    {
                        foreach (var member in members)
                        {
                            //delete member
                            App.Database.Delete(member);
                        }
                    }
                    var incomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", reg.Id.ToString());
                    var incomesCount = incomes.Count();
                    if (incomesCount > 0)
                    {
                        foreach (var income in incomes)
                        {
                            //delete member
                            App.Database.Delete(income);
                        }
                    }
                    var assets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", reg.Id.ToString());
                    var assetsCount = assets.Count();
                    if (assetsCount > 0)
                    {
                        foreach (var asset in assets)
                        {
                            //delete member
                            App.Database.Delete(asset);
                        }
                    }
                    var characteristrics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", reg.Id.ToString());
                    var characteristricsCount = characteristrics.Count();
                    if (characteristricsCount > 0)
                    {
                        foreach (var characteristric in characteristrics)
                        {
                            //delete member
                            App.Database.Delete(characteristric);
                        }
                    }
                    var services = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", reg.Id.ToString());
                    var servicesCount = services.Count();
                    if (servicesCount > 0)
                    {
                        foreach (var service in services)
                        {
                            //delete member
                            App.Database.Delete(service);
                        }
                    }

                    var VerificationVisitHousehold = App.Database.GetTableRows<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", reg.Id.ToString());
                    var visitscount = VerificationVisitHousehold.Count();
                    if (visitscount > 0)
                    {
                        var verificationvisists = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");

                        foreach (var visit in VerificationVisitHousehold)
                        {
                            visit.VerifiedHouseholdId = 0;
                            visit.StatusId = verificationvisists.Id;
                            await App.Database.UpdateAsync(visit);
                        }
                    }
                    await App.Current.MainPage.DisplayAlert(
                     title: AppResources.OperationSuccessful,
                     message: AppResources.HouseholdDeleted,
                     AppResources.OK
                 );
                }
                IsBusy = false;
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                IsBusy = false;
                return;
            }
        }

        
    }
}

