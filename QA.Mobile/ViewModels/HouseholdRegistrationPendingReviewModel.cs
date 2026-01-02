using System.Collections.Generic;
using System.Text;
using QA.Mobile.Interface;
using QA.Mobile.Database;
using System.Collections.ObjectModel;
using System;
using MvvmHelpers;

namespace QA.Mobile.ViewModels
{
    public class HouseholdRegistrationPendingReviewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<Registration> AllPendingReviews { get; } = new ObservableRangeCollection<Registration>();
        public HouseholdRegistrationPendingReviewModel()
        {
            AllPendingReviews.AddRange(GetRegistrationsPendingReviews());
        }
        private ObservableCollection<Registration> GetRegistrationsPendingReviews()
        {
            var allnumerators = new ObservableCollection<Registration>();
            var awaitingreview= App.Database.SystemCodeDetailGetByCode("AR");
            try
            {
                var items =App.Database.GetTableRows("Registration", "StatusId", awaitingreview.Id.ToString());
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        var castItem = (Registration)item;
                        allnumerators.Add(castItem);
                    }
                }

                return allnumerators;
            }
            catch (Exception e)
            {
                var error = e.Message;

                return allnumerators;
            }
        }
    }
}
