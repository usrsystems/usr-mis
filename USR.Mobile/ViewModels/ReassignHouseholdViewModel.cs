
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
namespace USR.Mobile.ViewModels
{
    public class ReassignHouseholdViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<SelectableItemWrapper<Enumerator>> _enumerators = new ObservableRangeCollection<SelectableItemWrapper<Enumerator>>();

        public ReassignHouseholdViewModel(int id)
        {

            if (id > 0)
            {
                var data = App.Database.GetTableRow("Registration", "Id", id.ToString());

                Household = (Registration)data;

                var visits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "HouseholdId", id.ToString());

                if(visits != null)
                {
                    VerificationVisitHousehold = (VerificationVisitHousehold)visits;
                }
                else
                {
                    var updatedvisit = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", id.ToString());
                    VerificationVisitHousehold = (VerificationVisitHousehold)updatedvisit;
                }

            }

            // Enumerators
            var supervisor = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());

            if (supervisor != null)
            {
                var supervisorteam = App.Database.GetTableRows<Enumerator>("Enumerator", "SupervisorId", supervisor.Id.ToString());

                var allenumeratorslist = new List<SelectableItemWrapper<Enumerator>>();

                if (supervisorteam.Count > 0)
                {
                    foreach (var item in supervisorteam)
                    {
                        if (Household !=null &&item.Id == Household.EnumeratorId)
                        {
                            allenumeratorslist.Add(new SelectableItemWrapper<Enumerator> { Item = item, IsSelected = true });

                        }
                        else
                        {
                            allenumeratorslist.Add(new SelectableItemWrapper<Enumerator> { Item = item, IsSelected = false });
                        }
                    }
                    LoadedAllEnumerators.AddRange(allenumeratorslist);
                }
            }

        }

        public Registration Household { get; set; }

        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }

        public ObservableRangeCollection<SelectableItemWrapper<Enumerator>> LoadedAllEnumerators
        {
            get { return _enumerators; }
            set => SetProperty(ref _enumerators, value);
        }


        private ObservableCollection<Enumerator> GetSelectedEnumerators()
        {
            var selected = LoadedAllEnumerators
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<Enumerator>(selected);
        }

    }
}
