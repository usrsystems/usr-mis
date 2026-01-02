using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public class SupervisorDeclinedAssignedEnumeratorsViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<Enumerator> AllEnumerators { get; } = new();

        public SupervisorDeclinedAssignedEnumeratorsViewModel()
        {

        }

        public async Task InitializeAsync()
        {
            try
            {
                IsBusy = true; // show loader

                var items = await App.Database.GetTableRowsAsync<Enumerator>("Enumerator");
                var enumerators = items.Where(x => x.SupervisorId != null);
                var result = new List<Enumerator>();
                foreach (var item in enumerators)
                {
                    var registrations = await App.Database.GetTableRowsAsync<DeclinedRegistration>("DeclinedRegistration", "EnumeratorId", item.Id.ToString());
                    item.TotalHouseholds = registrations.ToList().Count;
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
                await Shell.Current.GoToAsync($"{nameof(SupervisorDeclinedHouseholdRegistrationListPage)}?{nameof(SupervisorDeclinedHouseholdRegistrationListPage.EnumeratoId)}={item.Id}");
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