using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class EnumerationAreaClosingFormPageViewModel :LocalBaseViewModel
    {
        public EnumerationAreaClosingFormPageViewModel()
        {
            var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
            EnumerationAreaClosure = new EnumerationAreaClosure();
            EnumerationAreaClosure.EnumerationAreaId = Enumerator.EnumerationAreaId;
            EnumerationAreaClosure.EnumerationAreaName = Enumerator.EnumerationAreaName;
            EnumerationAreaClosure.EstimatedPopulation = Enumerator.EstimatedPopulation;
            EnumerationAreaClosure.SupervisorName = Enumerator.FullName;


            //Total Records
            var totalhouseholdsinEA = App.Database.GetTableRows<SupervisorHouseholdsStatistic>("SupervisorHouseholdsStatistic", "SupervisorId", Settings.EnumeratorId.ToString());
            EnumerationAreaClosure.RegisterdPopulation = totalhouseholdsinEA.Where(x => x.DeclinedRegistration == false).Count();
            EnumerationAreaClosure.TotalHouseholdMembersRegistered = totalhouseholdsinEA.Where(x => x.DeclinedRegistration == false).Sum(x => x.HouseholdSize);
            RegisteredPercentage = EnumerationAreaClosure.RegisterdPopulation / EnumerationAreaClosure.EstimatedPopulation;
         
        }
        public float RegisteredPercentage { get; set; }
        public float EstimatedPopulationPercentage { get; set; }
        public EnumerationAreaClosure EnumerationAreaClosure { get; set; }



        [RelayCommand]
        public async Task CloseEnumerationArea()
        {
            try
            {
                var reg = this.EnumerationAreaClosure;
                var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());

                if (string.IsNullOrEmpty(reg.VillageCommitteeHeadFirstName))
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: "Missing First Name!!",
                      message: "Please enter Village Committee Head FirstName",
                      "OK");

                }

                if (string.IsNullOrEmpty(reg.VillageCommitteeHeadSecondName))
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: "Missing Second Name!!",
                      message: "Please enter Village Committee Head SecondName",
                      "OK");

                }

                if (string.IsNullOrEmpty(reg.VillageCommitteeHeadPhoneNumber))
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: "Missing Phone Number!!",
                      message: "Please enter Village Committee Head Phone Number",
                      "OK");

                }
                var closed = App.Database.GetTableRow<EnumerationAreaClosure>("EnumerationAreaClosure", "EnumerationAreaId", reg.EnumerationAreaId.ToString());
                if (closed != null)
                {
                    await App.Current.MainPage.DisplayAlert(
                      title: "Enumeration Area Already Closed!!",
                      message: "This Enumeration Area has already been closed.",
                      "OK");
                    return;
                }
                else
                {
                    await App.Database.CreateAsync(reg);
                    var toast = Toast.Make("Enumeration Area Closed Successfully", CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();
                }

                await Shell.Current.GoToAsync($"../{nameof(HomePage)}", true);

               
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
    }
}
