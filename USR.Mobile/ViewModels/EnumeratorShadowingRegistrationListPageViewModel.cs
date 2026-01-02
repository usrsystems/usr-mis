using CommunityToolkit.Mvvm.Input;
using Java.Lang;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public partial class EnumeratorShadowingRegistrationListPageViewModel :LocalBaseViewModel
    {
        private ObservableRangeCollection<EnumeratorShadowingCheckList> _enumeratorShadowingCheckLists = new ObservableRangeCollection<EnumeratorShadowingCheckList>();

        public EnumeratorShadowingRegistrationListPageViewModel()
        {
            GetAllEnumeratorShadowingCheckLists();

        }

        private async void OnSelectedShadowingQuestion(EnumeratorShadowingCheckList item)
        {
            try
            {
                if (item == null)
                    return;

                await Shell.Current.GoToAsync($"{nameof(EnumeratorShadowingRegistrationPage)}?{nameof(EnumeratorShadowingRegistrationPage.RegistrationId)}={item.Id}&{nameof(EnumeratorShadowingRegistrationPage.EnumeratorId)}={item.EnumeratorId}");

            }
            catch (System.Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.Error, message: e.Message, AppResources.OK);
            }
        }

        private EnumeratorShadowingCheckList selectedShadowingForm;

        public EnumeratorShadowingCheckList SelectedShadowingForm
        {
            get { return selectedShadowingForm; }
            set
            {
                selectedShadowingForm = value;
                OnPropertyChanged();
                if (selectedShadowingForm == null)
                {
                    return;
                }

                OnSelectedShadowingQuestion(value);

                return;
            }
        }

        [RelayCommand]
        private async Task LoadNewShadowing()
        {
            try
            {
                //Check Working Hours
                var workinghours = App.Database.GetTableRows<SystemSettings>("SystemSettings", "key", "ENUMERATOR.MAXWORKING.HOURS").FirstOrDefault();
                if (HasExceededNormalWorkingHours! != null && HasExceededNormalWorkingHours() && workinghours != null)
                {
                    await App.Current.MainPage.DisplayAlert("Access Denied", $"Enuemrator have exceeded the required working hours. More than {workinghours.Value} hours have passed since 8:00 a.m.", "OK");
                    return;
                }

                await Shell.Current.GoToAsync($"{nameof(EnumeratorShadowingScanPage)}");
            }
            catch (System.Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                 title: AppResources.PleaseTryAgain,
                 message: ex.Message,
                 AppResources.OK
             );
            }
        }

        [RelayCommand]
        private async Task EnumeratorShadowingSearch()
        {
            ExecuteEnumeratorShadowingRegistrations();
        }


        private void ExecuteEnumeratorShadowingRegistrations()
        {
            IsBusy = true;
            if (!string.IsNullOrEmpty(FilterShadowingParameter))
            {
                var loaded = GetEnumeratorShadowingCheckLists().Where(x => x.Haystack.ToLower().Contains(FilterShadowingParameter.ToLower()));
                LoadAllEnumeratorShadowing.ReplaceRange(loaded);
            }
            else
            {
                LoadAllEnumeratorShadowing.ReplaceRange(GetEnumeratorShadowingCheckLists());
            }

            IsBusy = false;
        }

        private string _filterShadowingParameter;
        public string FilterShadowingParameter
        {
            get { return _filterShadowingParameter; }
            set
            {
                _filterShadowingParameter = value;
                FilterShadowingList();
                OnPropertyChanged();
            }
        }

        private void FilterShadowingList()
        {
            if (!string.IsNullOrEmpty(FilterShadowingParameter))
            {
                var parm = FilterShadowingParameter.ToLower();
                try
                {
                    if (int.TryParse(FilterShadowingParameter, out _))
                    {
                        var loaded = GetEnumeratorShadowingCheckLists().Where(x => x.Haystack.ToLower().Contains(FilterShadowingParameter.ToLower())).ToList();
                        LoadAllEnumeratorShadowing.Clear();
                        LoadAllEnumeratorShadowing.AddRange(loaded);
                    }
                    else
                    {
                        var loaded = GetEnumeratorShadowingCheckLists().Where(i =>
                                                  i.Enumerator.FullName.Trim().ToLower().Contains(parm)
                                             || i.Enumerator.FirstName.Trim().ToLower().Contains(parm)
                                             || i.TrackingNumber.Trim().ToLower().Contains(parm)).ToList();

                        LoadAllEnumeratorShadowing.Clear();
                        LoadAllEnumeratorShadowing.AddRange(loaded);
                    }
                }
                catch (System.Exception ex)
                {
                    Application.Current.MainPage.DisplayAlert("Success", ex.ToString(), "OK");
                }
            }
            else
            {
                var loaded = GetEnumeratorShadowingCheckLists();
                LoadAllEnumeratorShadowing = new ObservableRangeCollection<EnumeratorShadowingCheckList>();
                LoadAllEnumeratorShadowing.Clear();
                LoadAllEnumeratorShadowing.AddRange(loaded);
            }
        }


        public  ObservableCollection<EnumeratorShadowingCheckList> GetEnumeratorShadowingCheckLists()
        {
            var items = App.Database.GetTableRows<EnumeratorShadowingCheckList>("EnumeratorShadowingCheckList");
            var hh = new ObservableCollection<EnumeratorShadowingCheckList>();
            foreach (var item in items)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                hh.Add(item);
            }
            return hh;

        }


        public void  GetAllEnumeratorShadowingCheckLists()
        {
            LoadAllEnumeratorShadowing.Clear();
            var items = App.Database.GetTableRows<EnumeratorShadowingCheckList>("EnumeratorShadowingCheckList");
            var hh = new ObservableCollection<EnumeratorShadowingCheckList>();
            foreach (var item in items)
            {
                item.Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", item.EnumeratorId.ToString());
                LoadAllEnumeratorShadowing.Add(item);
            }
        }
        public ObservableRangeCollection<EnumeratorShadowingCheckList> LoadAllEnumeratorShadowing
        {
            get { return _enumeratorShadowingCheckLists; }
            set { SetProperty(ref _enumeratorShadowingCheckLists, value); }
        }
    }
}
