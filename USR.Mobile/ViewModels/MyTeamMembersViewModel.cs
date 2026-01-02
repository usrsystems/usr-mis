using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Translations;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public partial class MyTeamMembersViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<Enumerator> AllEnumerators { get; } = new();

        public MyTeamMembersViewModel()
        {
            
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader

                var items = await App.Database.GetTableRowsAsync<Enumerator>("Enumerator");
                var enumerators = items.Where(x => x.SupervisorId != null);
                var awaitingreview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
                var result = new List<Enumerator>();
                foreach (var item in enumerators)
                {
                    var registrations = await App.Database.GetTableRowsAsync<Registration>( "Registration", "EnumeratorId", item.Id.ToString());
                    item.TotalHouseholds = registrations.Where(x=>x.StatusId== awaitingreview.Id).ToList().Count;
                    result.Add(item);
                }

                AllEnumerators.ReplaceRange(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading enumerators: {ex}");
            }
            finally
            {
                IsBusy = false; // show loader
            }
        }

        private Enumerator selectedEnumerator;

        public Enumerator SelectedEnumerator
        {
            get { return selectedEnumerator; }
            set
            {
                selectedEnumerator = value;
                OnPropertyChanged();
                if (selectedEnumerator == null)
                    return;

                OnSelectedReg(value);

                SelectedEnumerator = null;
            }
        }


        private async void OnSelectedReg(Enumerator item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(SupervisorRegisteredHouseholdsPage)}?{nameof(SupervisorRegisteredHouseholdsPage.EnumeratoId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
            }
        }
    }
}
