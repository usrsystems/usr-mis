
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using QA.Mobile.Database;
using QA.Mobile.Views.Supervisor;
using QA.Mobile.Translations;

namespace QA.Mobile.ViewModels
{
    public class VerificationVisitsDetailViewModel:LocalBaseViewModel
    {
        public VerificationVisitsDetailViewModel(int id)
        {

            var visits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "Id", id.ToString());

            VerificationVisitHousehold = (VerificationVisitHousehold)visits;
            
            var PendingVerification = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
            if (VerificationVisitHousehold.StatusId == PendingVerification.Id && !VerificationVisitHousehold.Reassigned)
            {
                IsPendingReassignment = true;
            }
        }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }
        private bool isPendingReassignment;
        public bool IsPendingReassignment
        {
            get => isPendingReassignment;
            set
            {
                SetProperty(ref isPendingReassignment, value);
            }
        }
     
    }
}
